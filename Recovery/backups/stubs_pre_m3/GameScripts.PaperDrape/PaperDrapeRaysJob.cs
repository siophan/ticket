using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GameScripts.PaperDrape
{
	[BurstCompile]
	public struct PaperDrapeRaysJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<PaperSheet> Sheets;

		[ReadOnly]
		public NativeArray<int> BatchSheets;

		public RaycastCommand Template;

		public float Reach;

		[WriteOnly]
		public NativeArray<RaycastCommand> Commands;

		public void Execute(int index)
		{
		}
	}
}
