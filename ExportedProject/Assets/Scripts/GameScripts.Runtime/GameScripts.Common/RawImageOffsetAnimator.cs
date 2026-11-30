using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Common
{
	public class RawImageOffsetAnimator : MonoBehaviour
	{
		[SerializeField]
		private Vector2 speed;

		private RawImage rawImage;

		// [recovered]
		private void Awake()
		{
			rawImage = GetComponent<RawImage>();
		}

		// [recovered:inferred] uvRect construction lost; offset uv position by speed * deltaTime (two deltaTime reads)
		private void LateUpdate()
		{
			Rect uvRect = rawImage.uvRect;
			rawImage.uvRect = new Rect(uvRect.x + speed.x * Time.deltaTime, uvRect.y + speed.y * Time.deltaTime, uvRect.width, uvRect.height);
		}
	}
}
