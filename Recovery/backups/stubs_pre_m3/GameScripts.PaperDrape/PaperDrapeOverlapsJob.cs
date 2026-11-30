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

		public void Execute(int settledIndex)
		{
		}

		private void Hold(PaperSheet sheet, float3 backCenter, PaperSheet under, NativeArray<float> nodes, int nodesStart, float2 underPoint, int capsStart)
		{
		}
	}
}
