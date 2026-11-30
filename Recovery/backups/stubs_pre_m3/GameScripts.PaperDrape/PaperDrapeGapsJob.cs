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

		public void Execute(int batchIndex)
		{
		}
	}
}
