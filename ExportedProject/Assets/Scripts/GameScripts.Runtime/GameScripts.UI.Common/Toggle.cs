using DG.Tweening;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	public class Toggle : CubequadButton
	{
		[Header("Settings")]
		[SerializeField]
		private Image fill;

		[SerializeField]
		private RectTransform handle;

		[SerializeField]
		private TMP_Text handleText;

		private float handleOffPosition;

		public bool IsOn { get; private set; }

		protected override void OnInitialize() // [recovered]
		{
			handleOffPosition = handle.anchoredPosition.x;
			base.OnInitialize();
		}

		public void ToggleOpposite() // [recovered]
		{
			if (!IsOn)
			{
				ToggleOn();
			}
			else
			{
				ToggleOff();
			}
		}

		public void ToggleOff() // [recovered]
		{
			IsOn = false;
			handleText.text = "OFF";
			string id = $"{this}_toggle";
			DOTween.Kill(id);
			DOTween.Sequence().SetId(id)
				.Append(handle.DOAnchorPosX(handleOffPosition, 0.2f).SetEase(Ease.OutBack))
				.Join(fill.transform.DOScaleX(0f, 0.2f).SetEase(Ease.OutExpo))
				.OnComplete(() => fill.gameObject.SetActive(false));
		}

		public void ToggleOn() // [recovered]
		{
			IsOn = true;
			handleText.text = "ON";
			fill.gameObject.SetActive(true);
			string id = $"{this}_toggle";
			DOTween.Kill(id);
			DOTween.Sequence().SetId(id)
				.Append(handle.DOAnchorPosX(-handleOffPosition, 0.2f).SetEase(Ease.OutBack))
				.Join(fill.transform.DOScaleX(1f, 0.2f).SetEase(Ease.OutExpo));
		}

		public void ToggleOffNow() // [recovered]
		{
			IsOn = false;
			handleText.text = "OFF";
			handle.anchoredPosition = new Vector2(handleOffPosition, handle.anchoredPosition.y);
			fill.gameObject.SetActive(false);
			fill.transform.localScale = new Vector3(0f, 1f, 1f);
		}

		public void ToggleOnNow() // [recovered]
		{
			IsOn = true;
			handleText.text = "ON";
			handle.anchoredPosition = new Vector2(-handleOffPosition, handle.anchoredPosition.y);
			fill.gameObject.SetActive(true);
			fill.transform.localScale = Vector3.one;
		}
	}
}
