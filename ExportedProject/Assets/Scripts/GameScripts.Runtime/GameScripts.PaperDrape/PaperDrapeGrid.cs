using UnityEngine;

namespace GameScripts.PaperDrape
{
	public static class PaperDrapeGrid
	{
		public const int Columns = 7;

		public const int Rows = 10;

		public const int NodeCount = 70;

		public const int NodeStride = 3;

		public const int SlotStride = 210;

		public const float GridHalfWidth = 0.04359f;

		public const float GridHalfLength = 0.06838f;

		public const float MeshHalfWidth = 0.04389f;

		public const float MeshHalfLength = 0.06867f;

		public const float BackFaceZ = 0.0006f;

		public const float FrontFaceZ = -0.00332f;

		public const float CellWidth = 0.01453f;

		public const float CellLength = 0.015195555f;

		// [recovered]
		public static Vector3 NodeOnBackFace(int column, int row)
		{
			return new Vector3((float)column * CellWidth - GridHalfWidth, (float)row * CellLength - GridHalfLength, BackFaceZ);
		}
	}
}
