using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace GameScripts.PaperDrape
{
	[BurstCompile]
	public struct PaperDrapeSolveJob : IJobParallelFor
	{
		private const float GravityAcceleration = 9.81f;

		private const float MinGravity = 0.05f;

		private const float MaxLift = 0.03f;

		private const float Overrelaxation = 1.5f;

		[ReadOnly]
		public NativeArray<PaperSheet> Sheets;

		[ReadOnly]
		public NativeArray<int> BatchSheets;

		[ReadOnly]
		public NativeArray<byte> BatchSettled;

		[ReadOnly]
		public NativeArray<float> Gaps;

		public byte Settled;

		public float Stiffness;

		public float MaxSink;

		public int Iterations;

		[NativeDisableParallelForRestriction]
		public NativeArray<float> BatchNodes;

		// [recovered]
		public void Execute(int batchIndex)
		{
			if (BatchSettled[batchIndex] != Settled)
			{
				return;
			}
			PaperSheet sheet = Sheets[BatchSheets[batchIndex]];
			Span<float> sink = stackalloc float[PaperDrapeGrid.NodeCount];
			Span<float> gaps = stackalloc float[PaperDrapeGrid.NodeCount];
			for (int i = 0; i < gaps.Length; i++)
			{
				gaps[i] = Gaps[batchIndex * PaperDrapeGrid.NodeCount + i];
			}
			float lowest = Settled == 1 ? -MaxLift : 0f;
			if (sheet.Gravity < MinGravity)
			{
				sink.Clear();
			}
			else
			{
				DroopFromSupports(sink, gaps, sheet);
				Relax(sink, gaps, sheet, lowest);
			}
			LimitSink(sink);
			WriteNodes(sink, batchIndex * PaperDrapeGrid.SlotStride);
		}

		// [recovered] initial guess: every node hangs from its best support with a quartic droop
		private void DroopFromSupports(Span<float> sink, Span<float> gaps, PaperSheet sheet)
		{
			float droop = sheet.Gravity * GravityAcceleration / (Stiffness * 8f);
			for (int i = 0; i < PaperDrapeGrid.NodeCount; i++)
			{
				float best = gaps[i];
				int row = i / PaperDrapeGrid.Columns;
				int column = i % PaperDrapeGrid.Columns;
				for (int j = 0; j < PaperDrapeGrid.NodeCount; j++)
				{
					float dx = (float)(column - j % PaperDrapeGrid.Columns) * sheet.NodeSpacing.x;
					float dy = (float)(row - j / PaperDrapeGrid.Columns) * sheet.NodeSpacing.y;
					float distanceSq = dx * dx + dy * dy;
					best = math.min(best, distanceSq * droop * distanceSq + gaps[j]);
				}
				sink[i] = best;
			}
		}

		// [recovered] over-relaxed Gauss-Seidel on the bending energy (x/y second differences, curl as the
		// rest curvature along y, twist term), pulled by gravity, clamped to [lowest, gap]
		private void Relax(Span<float> sink, Span<float> gaps, PaperSheet sheet, float lowest)
		{
			float invXX = 1f / (sheet.NodeSpacing.x * sheet.NodeSpacing.x);
			float invYY = 1f / (sheet.NodeSpacing.y * sheet.NodeSpacing.y);
			float invXY = 1f / (sheet.NodeSpacing.y * sheet.NodeSpacing.x);
			float load = sheet.Gravity * GravityAcceleration / Stiffness;
			const int columns = PaperDrapeGrid.Columns;
			const int rows = PaperDrapeGrid.Rows;
			for (int iteration = 0; iteration < Iterations; iteration++)
			{
				for (int row = 0; row < rows; row++)
				{
					for (int column = 0; column < columns; column++)
					{
						float gradient = 0f;
						float diagonal = 0f;
						for (int k = column - 1; k <= column + 1; k++)
						{
							if (k < 1 || k > columns - 2)
							{
								continue;
							}
							int c = row * columns + k;
							float bend = (sink[c - 1] - (sink[c] + sink[c]) + sink[c + 1]) * invXX;
							float weight = (k == column ? -2f : 1f) * invXX;
							diagonal += weight * weight;
							gradient += weight * bend;
						}
						for (int k = row - 1; k <= row + 1; k++)
						{
							if (k < 1 || k > rows - 2)
							{
								continue;
							}
							int c = k * columns + column;
							float bend = (sink[c - columns] - (sink[c] + sink[c]) + sink[c + columns]) * invYY + sheet.Curl;
							float weight = (k == row ? -2f : 1f) * invYY;
							diagonal += weight * weight;
							gradient += weight * bend;
						}
						for (int kr = row - 1; kr <= row; kr++)
						{
							for (int kc = column - 1; kc <= column; kc++)
							{
								if (kr < 0 || kr > rows - 2 || kc < 0 || kc > columns - 2)
								{
									continue;
								}
								int c = kr * columns + kc;
								float twist = (sink[c + columns + 1] - sink[c + columns] - sink[c + 1] + sink[c]) * invXY;
								float weight = invXY;
								if ((kc == column) != (kr == row))
								{
									weight = -weight;
								}
								gradient += (weight + weight) * twist;
								diagonal += (weight + weight) * weight;
							}
						}
						float edgeX = (column == 0 || column == columns - 1) ? 0.5f : 1f;
						float edgeY = (row == 0 || row == rows - 1) ? 0.5f : 1f;
						diagonal = math.max(diagonal, 1E-06f);
						gradient -= edgeY * edgeX * load;
						int index = row * columns + column;
						float value = sink[index] - gradient / diagonal * Overrelaxation;
						value = math.min(value, gaps[index]);
						sink[index] = math.max(lowest, value);
					}
				}
			}
		}

		// [recovered] soft limit: positive sink saturates at MaxSink
		private void LimitSink(Span<float> sink)
		{
			for (int i = 0; i < PaperDrapeGrid.NodeCount; i++)
			{
				if (sink[i] > 0f)
				{
					sink[i] = math.tanh(sink[i] / MaxSink) * MaxSink;
				}
			}
		}

		// [recovered] node = (sink, d/dcolumn, d/drow) with central differences (one-sided at the edges)
		private void WriteNodes(Span<float> sink, int start)
		{
			for (int row = 0; row < PaperDrapeGrid.Rows; row++)
			{
				for (int column = 0; column < PaperDrapeGrid.Columns; column++)
				{
					int rowStart = row * PaperDrapeGrid.Columns;
					float left = sink[rowStart + math.max(column - 1, 0)];
					float right = sink[rowStart + math.min(column + 1, PaperDrapeGrid.Columns - 1)];
					float down = sink[math.max(row - 1, 0) * PaperDrapeGrid.Columns + column];
					float up = sink[math.min(row + 1, PaperDrapeGrid.Rows - 1) * PaperDrapeGrid.Columns + column];
					float spanX = (column == 0 || column == PaperDrapeGrid.Columns - 1) ? 1f : 2f;
					float spanY = (row == 0 || row == PaperDrapeGrid.Rows - 1) ? 1f : 2f;
					int node = start + (rowStart + column) * PaperDrapeGrid.NodeStride;
					BatchNodes[node] = sink[rowStart + column];
					BatchNodes[node + 1] = (right - left) / spanX;
					BatchNodes[node + 2] = (up - down) / spanY;
				}
			}
		}
	}
}
