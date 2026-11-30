using UnityEngine;

namespace GameScripts.Utilities.Transform;

public class ChildrenCircleArranger : MonoBehaviour
{
	private enum CirclePlane
	{
		XY,
		XZ,
		YZ
	}

	private enum Facing
	{
		None,
		Center,
		Outward
	}

	private float radius = 2f;

	private CirclePlane plane;

	private float startAngle;

	private float sweepAngle = 360f;

	private bool clockwise = true;

	private bool includeInactive;

	private Facing facing;
}
