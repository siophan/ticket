using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	public class Dimmer : MonoBehaviour
	{
		[SerializeField]
		private Image bg;

		private float initialDimmerAlpha;

		public bool IsShown => bg.color.a > 0f; // [recovered]

		private void Start() // [recovered]
		{
			Initialize();
		}

		private void Initialize() // [recovered]
		{
			initialDimmerAlpha = bg.color.a;
			gameObject.SetActive(false);
		}

		public void Show() // [recovered]
		{
			DOTween.Kill(bg);
			gameObject.SetActive(true);
			Color color = bg.color;
			color.a = 0f;
			bg.color = color;
			// [recovered] SetRecyclable() then SetRecyclable(true): the two calls @180A6A530 / @180A6A510 as in the binary
			bg.DOFade(initialDimmerAlpha, 0.2f).SetId(bg).SetRecyclable().SetRecyclable(true);
		}

		public void Hide() // [recovered]
		{
			DOTween.Kill(bg);
			bg.DOFade(0f, 0.2f).SetId(bg).SetRecyclable().SetRecyclable(true)
				.OnComplete(() => gameObject.SetActive(false));
		}
	}
}
