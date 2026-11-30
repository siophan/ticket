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

		// [recovered]
		public void Execute(int index)
		{
			PaperSheet sheet = Sheets[BatchSheets[index / PaperDrapeGrid.NodeCount]];
			int node = index % PaperDrapeGrid.NodeCount;
			int row = node / PaperDrapeGrid.Columns;
			int column = node - row * PaperDrapeGrid.Columns;
			RaycastCommand command = Template;
			command.from = PaperDrapeMath.NodeOnBackFace(sheet, column, row);
			command.direction = sheet.SinkDirection;
			command.distance = sheet.ColliderBelowBack + Reach;
			Commands[index] = command;
		}
	}
}
