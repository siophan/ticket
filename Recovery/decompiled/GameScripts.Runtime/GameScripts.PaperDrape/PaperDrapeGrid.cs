using UnityEngine;

namespace GameScripts.PaperDrape;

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

	public unsafe static Vector3 NodeOnBackFace(int column, int row)
	{
		//IL_0009: Expected native int or pointer, but got VT
		//IL_0056: Expected native int or pointer, but got VT
		//IL_0063: Expected native int or pointer, but got VT
		Vector3 vector = default;
		((Vector3*)(nint)vector)->z = 0.0006f;
		float num = (float)column * 0.01453f;
		float x = num - 0.04359f;
		float num2 = (float)row * 0.015195555f;
		float y = num2 - 0.06838f;
		((Vector3*)(nint)vector)->x = x;
		((Vector3*)(nint)vector)->y = y;
		return vector;
	}
}
