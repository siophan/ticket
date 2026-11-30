using UnityEngine;

namespace GameScripts.Utilities.Transform
{
	public class PositionYRandomizer : MonoBehaviour
	{
		[SerializeField]
		private Vector2 range = new Vector2(-0.01f, 0.01f);

		// [recovered] adds a random offset in [range.x, range.y] to position.y
		private void Randomize()
		{
			Vector3 position = transform.position;
			float y = Random.Range(range.x, range.y) + transform.position.y;
			transform.position = new Vector3(position.x, y, transform.position.z);
		}
	}
}
