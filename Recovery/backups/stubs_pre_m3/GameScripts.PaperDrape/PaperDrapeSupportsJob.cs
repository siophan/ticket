using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace GameScripts.PaperDrape
{
	[BurstCompile]
	public struct PaperDrapeSupportsJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<RaycastHit> Hits;

		public int MaxHits;

		[ReadOnly]
		public NativeArray<PaperSheet> Sheets;

		[ReadOnly]
		public NativeArray<int> BatchSheets;

		[ReadOnly]
		public NativeHashMap<ulong, int> ColliderSheets;

		public float Reach;

		public float TouchDistance;

		[NativeDisableParallelForRestriction]
		public NativeArray<float> ColliderGaps;

		[NativeDisableParallelForRestriction]
		public NativeArray<float> PaperDistances;

		[NativeDisableParallelForRestriction]
		public NativeArray<int> PaperSheets;

		[NativeDisableParallelForRestriction]
		public NativeArray<float2> PaperPoints;

		[NativeDisableParallelForRestriction]
		public NativeArray<int> TouchedSheets;

		public void Execute(int batchIndex)
		{
		}
	}
}
