using UnityEngine;

namespace GameScripts.Utilities.Transform
{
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
		private float radius;

		[SerializeField]
		private CirclePlane plane;

		[SerializeField]
		private float startAngle;

		[SerializeField]
		private float sweepAngle;

		[SerializeField]
		private bool clockwise;

		[SerializeField]
		private bool includeInactive;

		[SerializeField]
		private Facing facing;
	}
}
