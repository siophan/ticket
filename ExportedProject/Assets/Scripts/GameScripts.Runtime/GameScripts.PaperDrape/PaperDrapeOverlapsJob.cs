using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace GameScripts.PaperDrape
{
	[BurstCompile]
	public struct PaperDrapeOverlapsJob : IJobParallelFor
	{
		private const int EdgeSamples = 24;

		private const float AboveTolerance = 0.001f;

		[ReadOnly]
		public NativeArray<ColliderHit> Overlaps;

		public int MaxOverlaps;

		[ReadOnly]
		public NativeArray<PaperSheet> Sheets;

		[ReadOnly]
		public NativeArray<int> SettledSheets;

		[ReadOnly]
		public NativeArray<int> SheetBatchIndices;

		[ReadOnly]
		public NativeHashMap<ulong, int> ColliderSheets;

		[ReadOnly]
		public NativeArray<float> SlotNodes;

		[ReadOnly]
		public NativeArray<float> BatchNodes;

		public float Reach;

		public float Clearance;

		[NativeDisableParallelForRestriction]
		public NativeArray<float> NodeCaps;

		// [recovered] for every other sheet overlapping this settled sheet, sample the other sheet's front face at
		// its grid nodes and along its edges, and cap this sheet's node gaps so it stays above it.
		public void Execute(int settledIndex)
		{
			int sheetIndex = SettledSheets[settledIndex];
			int capsStart = SheetBatchIndices[sheetIndex] * PaperDrapeGrid.NodeCount;
			PaperSheet sheet = Sheets[sheetIndex];
			float3 backCenter = math.transform(sheet.ModelToWorld, new float3(0f, 0f, PaperDrapeGrid.BackFaceZ));
			int other = 0;
			for (int k = 0; k < MaxOverlaps; k++)
			{
				ColliderHit hit = Overlaps[settledIndex * MaxOverlaps + k];
				if (hit.entityId == EntityId.None || !ColliderSheets.TryGetValue(EntityId.ToULong(hit.entityId), out other) || other == sheetIndex)
				{
					continue;
				}
				PaperSheet under = Sheets[other];
				int underBatch = SheetBatchIndices[other];
				NativeArray<float> nodes = underBatch >= 0 ? BatchNodes : SlotNodes;
				int nodesStart = (underBatch >= 0 ? underBatch : under.Slot) * PaperDrapeGrid.SlotStride;
				for (int row = 0; row < PaperDrapeGrid.Rows; row++)
				{
					float y = (float)row * PaperDrapeGrid.CellLength - PaperDrapeGrid.GridHalfLength;
					for (int column = 0; column < PaperDrapeGrid.Columns; column++)
					{
						float x = (float)column * PaperDrapeGrid.CellWidth - PaperDrapeGrid.GridHalfWidth;
						Hold(sheet, backCenter, under, nodes, nodesStart, new float2(x, y), capsStart);
					}
				}
				for (int i = 0; i <= EdgeSamples; i++)
				{
					float t = (float)i / (float)EdgeSamples * 2f - 1f;
					Hold(sheet, backCenter, under, nodes, nodesStart, new float2(t * PaperDrapeGrid.MeshHalfWidth, -PaperDrapeGrid.MeshHalfLength), capsStart);
					Hold(sheet, backCenter, under, nodes, nodesStart, new float2(t * PaperDrapeGrid.MeshHalfWidth, PaperDrapeGrid.MeshHalfLength), capsStart);
					Hold(sheet, backCenter, under, nodes, nodesStart, new float2(-PaperDrapeGrid.MeshHalfWidth, t * PaperDrapeGrid.MeshHalfLength), capsStart);
					Hold(sheet, backCenter, under, nodes, nodesStart, new float2(PaperDrapeGrid.MeshHalfWidth, t * PaperDrapeGrid.MeshHalfLength), capsStart);
				}
			}
		}

		// [recovered]
		private void Hold(PaperSheet sheet, float3 backCenter, PaperSheet under, NativeArray<float> nodes, int nodesStart, float2 underPoint, int capsStart)
		{
			float sink = PaperDrapeMath.SampleSink(nodes, nodesStart, underPoint);
			float3 world = math.transform(under.ModelToWorld, new float3(underPoint, PaperDrapeGrid.FrontFaceZ)) + under.SinkDirection * sink;
			float2 local = math.transform(sheet.WorldToModel, world).xy;
			if (math.any(math.abs(local) > PaperDrapeMath.MeshHalfSize))
			{
				return;
			}
			float height = math.dot(world - backCenter, sheet.SinkDirection);
			if (height < -AboveTolerance || height > Reach)
			{
				return;
			}
			float2 grid = (local + new float2(PaperDrapeGrid.GridHalfWidth, PaperDrapeGrid.GridHalfLength)) / new float2(PaperDrapeGrid.CellWidth, PaperDrapeGrid.CellLength);
			int2 cell = (int2)math.clamp(math.floor(grid), float2.zero, new float2(PaperDrapeGrid.Columns - 2, PaperDrapeGrid.Rows - 2));
			float cap = math.max(0f, height - Clearance);
			int start = capsStart + cell.y * PaperDrapeGrid.Columns + cell.x;
			NodeCaps[start] = math.min(NodeCaps[start], cap);
			NodeCaps[start + 1] = math.min(NodeCaps[start + 1], cap);
			NodeCaps[start + PaperDrapeGrid.Columns] = math.min(NodeCaps[start + PaperDrapeGrid.Columns], cap);
			NodeCaps[start + PaperDrapeGrid.Columns + 1] = math.min(NodeCaps[start + PaperDrapeGrid.Columns + 1], cap);
		}
	}
}
