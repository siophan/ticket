using UnityEngine;

namespace GameScripts.Common
{
	public class WorldPositionOffset : MonoBehaviour
	{
		[SerializeField]
		private Transform pivot;

		[SerializeField]
		private Vector3 offset;

		// [recovered]
		private void Update()
		{
			transform.position = pivot.position + offset;
		}
	}
}
