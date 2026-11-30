using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Common
{
	public class TextureOffsetAnimator : MonoBehaviour
	{
		[SerializeField]
		private Vector2 speed;

		[SerializeField]
		private int materialIndex;

		[SerializeField]
		private string textureName = "_MainTex";

		private Material material;

		// [recovered]
		private void Awake()
		{
			if (TryGetComponent<Renderer>(out var renderer))
			{
				material = renderer.materials[materialIndex];
			}
			else if (TryGetComponent<Graphic>(out var graphic))
			{
				material = new Material(graphic.material);
				graphic.material = material;
			}
		}

		// [recovered]
		private void LateUpdate()
		{
			material.SetTextureOffset(textureName, speed * Time.unscaledTime);
		}
	}
}
