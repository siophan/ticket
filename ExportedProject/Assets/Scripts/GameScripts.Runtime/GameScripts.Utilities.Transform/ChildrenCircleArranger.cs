using UnityEngine;

namespace GameScripts.Utilities.Transform
{
	// [recovered] field initializers from .ctor (no methods in the build)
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

		[SerializeField]
		private float radius = 2f;

		[SerializeField]
		private CirclePlane plane;

		[SerializeField]
		private float startAngle;

		[SerializeField]
		private float sweepAngle = 360f;

		[SerializeField]
		private bool clockwise = true;

		[SerializeField]
		private bool includeInactive;

		[SerializeField]
		private Facing facing;
	}
}
