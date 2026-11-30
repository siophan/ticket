using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.AttractableParticlesUI
{
	[RequireComponent(typeof(Image))]
	public class AttractableParticleUI : MonoBehaviour
	{
		private Image image;

		// [recovered]
		private Image Image => (bool)image ? image : (image = GetComponent<Image>());

		// [recovered]
		public RectTransform RectTransform => Image.rectTransform;

		// [recovered]
		public bool IsActive => gameObject.activeSelf;

		public void SetSprite(Sprite sprite)
		{
			// [recovered]
			Image.sprite = sprite;
		}

		public void Activate()
		{
			// [recovered]
			gameObject.SetActive(true);
		}

		public void Deactivate()
		{
			// [recovered]
			gameObject.SetActive(false);
		}
	}
}
