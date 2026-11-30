using UnityEngine;

namespace GameScripts.Common
{
	public class TextureOffsetAnimator : MonoBehaviour
	{
		[SerializeField]
		private Vector2 speed;

		[SerializeField]
		private int materialIndex;

		[SerializeField]
		private string textureName;

		private Material material;

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
