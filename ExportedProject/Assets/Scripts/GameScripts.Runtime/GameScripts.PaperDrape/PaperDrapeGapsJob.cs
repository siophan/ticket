using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace GameScripts.PaperDrape
{
	[BurstCompile]
	public struct PaperDrapeGapsJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<PaperSheet> Sheets;

		[ReadOnly]
		public NativeArray<int> BatchSheets;

		[ReadOnly]
		public NativeArray<byte> BatchSettled;

		[ReadOnly]
		public NativeArray<int> SheetBatchIndices;

		[ReadOnly]
		public NativeArray<float> ColliderGaps;

		[ReadOnly]
		public NativeArray<float> PaperDistances;

		[ReadOnly]
		public NativeArray<int> PaperSheets;

		[ReadOnly]
		public NativeArray<float2> PaperPoints;

		[ReadOnly]
		public NativeArray<float> SlotNodes;

		[ReadOnly]
		public NativeArray<float> BatchNodes;

		[ReadOnly]
		public NativeArray<float> NodeCaps;

		public byte Settled;

		public float Clearance;

		[NativeDisableParallelForRestriction]
		public NativeArray<float> Gaps;

		// [recovered]
		public void Execute(int batchIndex)
		{
			if (BatchSettled[batchIndex] != Settled)
			{
				return;
			}
			int start = batchIndex * PaperDrapeGrid.NodeCount;
			for (int node = 0; node < PaperDrapeGrid.NodeCount; node++)
			{
				int i = start + node;
				if (Settled == 0)
				{
					Gaps[i] = ColliderGaps[i];
					continue;
				}
				float gap = PaperDistances[i] - Clearance;
				int under = PaperSheets[i];
				if (under >= 0)
				{
					int underBatch = SheetBatchIndices[under];
					if (underBatch >= 0)
					{
						gap += PaperDrapeMath.SampleSink(BatchNodes, underBatch * PaperDrapeGrid.SlotStride, PaperPoints[i]);
					}
					else
					{
						gap += PaperDrapeMath.SampleSink(SlotNodes, Sheets[under].Slot * PaperDrapeGrid.SlotStride, PaperPoints[i]);
					}
				}
				gap = math.max(0f, gap);
				Gaps[i] = math.min(NodeCaps[i], gap);
			}
		}
	}
}
