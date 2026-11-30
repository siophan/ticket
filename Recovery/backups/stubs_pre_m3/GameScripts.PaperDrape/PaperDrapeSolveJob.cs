using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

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

		public void Execute(int batchIndex)
		{
		}

		private void DroopFromSupports(Span<float> sink, Span<float> gaps, PaperSheet sheet)
		{
		}

		private void Relax(Span<float> sink, Span<float> gaps, PaperSheet sheet, float lowest)
		{
		}

		private void LimitSink(Span<float> sink)
		{
		}

		private void WriteNodes(Span<float> sink, int start)
		{
		}
	}
}
