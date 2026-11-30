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

		// [recovered] per node: walk the ray hits nearest-first; the first hit gives the collider gap (and a
		// touched sheet), the first hit that is not a sheet or lands inside a sheet's mesh gives the paper distance.
		public void Execute(int batchIndex)
		{
			PaperSheet sheet = Sheets[BatchSheets[batchIndex]];
			float belowBack = sheet.ColliderBelowBack;
			int under = 0;
			for (int node = 0; node < PaperDrapeGrid.NodeCount; node++)
			{
				int i = batchIndex * PaperDrapeGrid.NodeCount + node;
				float colliderGap = Reach;
				float paperDistance = belowBack + Reach;
				int paperSheet = -1;
				float2 paperPoint = float2.zero;
				int touched = -1;
				bool resolved = false;
				float previous = -1f;
				for (int k = 0; k < MaxHits; k++)
				{
					int nearest = -1;
					float nearestDistance = float.MaxValue;
					for (int j = 0; j < MaxHits; j++)
					{
						RaycastHit candidate = Hits[i * MaxHits + j];
						if (candidate.colliderEntityId != EntityId.None && candidate.distance > previous && candidate.distance < nearestDistance)
						{
							nearest = j;
							nearestDistance = candidate.distance;
						}
					}
					if (nearest < 0)
					{
						break;
					}
					RaycastHit hit = Hits[i * MaxHits + nearest];
					float distance = hit.distance;
					previous = distance;
					bool isSheet = ColliderSheets.TryGetValue(EntityId.ToULong(hit.colliderEntityId), out under);
					if (k == 0)
					{
						colliderGap = math.max(0f, distance - belowBack);
						if (isSheet && TouchDistance > colliderGap)
						{
							touched = under;
						}
					}
					if (resolved)
					{
						continue;
					}
					if (!isSheet)
					{
						paperDistance = distance;
						resolved = true;
						continue;
					}
					PaperSheet underSheet = Sheets[under];
					float2 local = math.transform(underSheet.WorldToModel, hit.point).xy;
					if (math.all(PaperDrapeMath.MeshHalfSize >= math.abs(local)))
					{
						paperSheet = under;
						paperDistance = distance + underSheet.ColliderAboveFront;
						paperPoint = local;
						resolved = true;
					}
				}
				ColliderGaps[i] = colliderGap;
				PaperDistances[i] = paperDistance;
				PaperSheets[i] = paperSheet;
				PaperPoints[i] = paperPoint;
				TouchedSheets[i] = touched;
			}
		}
	}
}
