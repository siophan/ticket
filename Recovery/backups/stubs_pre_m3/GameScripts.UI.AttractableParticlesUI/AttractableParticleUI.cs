using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.AttractableParticlesUI
{
	[RequireComponent(typeof(Image))]
	public class AttractableParticleUI : MonoBehaviour
	{
		private Image image;

		private Image Image => null;

		public RectTransform RectTransform => null;

		public bool IsActive => false;

		public void SetSprite(Sprite sprite)
		{
		}

		public void Activate()
		{
		}

		public void Deactivate()
		{
		}
	}
}
