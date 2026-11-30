using Unity.Collections;
using Unity.Mathematics;

namespace GameScripts.PaperDrape
{
	public static class PaperDrapeMath
	{
		// [recovered]
		public static float2 MeshHalfSize => new float2(PaperDrapeGrid.MeshHalfWidth, PaperDrapeGrid.MeshHalfLength);

		// [recovered]
		public static float3 NodeOnBackFace(PaperSheet sheet, int column, int row)
		{
			float3 local = new float3((float)column * PaperDrapeGrid.CellWidth - PaperDrapeGrid.GridHalfWidth, (float)row * PaperDrapeGrid.CellLength - PaperDrapeGrid.GridHalfLength, PaperDrapeGrid.BackFaceZ);
			return math.transform(sheet.ModelToWorld, local);
		}

		// [recovered] bilinear sample of the node sink (component 0 of each 3-float node) at a mesh-space point
		public static float SampleSink(NativeArray<float> nodes, int start, float2 meshPoint)
		{
			float2 grid = (meshPoint + new float2(PaperDrapeGrid.GridHalfWidth, PaperDrapeGrid.GridHalfLength)) / new float2(PaperDrapeGrid.CellWidth, PaperDrapeGrid.CellLength);
			grid = math.clamp(grid, float2.zero, new float2(PaperDrapeGrid.Columns - 1, PaperDrapeGrid.Rows - 1));
			int2 cell = (int2)math.min(math.floor(grid), new float2(PaperDrapeGrid.Columns - 2, PaperDrapeGrid.Rows - 2));
			float2 t = grid - (float2)cell;
			int rowStart = start + cell.y * PaperDrapeGrid.Columns * PaperDrapeGrid.NodeStride;
			int column = cell.x * PaperDrapeGrid.NodeStride;
			int nextRow = rowStart + PaperDrapeGrid.Columns * PaperDrapeGrid.NodeStride;
			float a = nodes[column + rowStart];
			float bottom = (nodes[column + rowStart + PaperDrapeGrid.NodeStride] - a) * t.x + a;
			float b = nodes[column + nextRow];
			float top = (nodes[column + nextRow + PaperDrapeGrid.NodeStride] - b) * t.x + b;
			return (top - bottom) * t.y + bottom;
		}
	}
}
