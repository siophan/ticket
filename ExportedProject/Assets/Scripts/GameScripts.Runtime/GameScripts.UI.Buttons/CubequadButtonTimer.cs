using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons
{
	public class CubequadButtonTimer : CubequadButton
	{
		[SerializeField]
		private Image lockIcon;

		[SerializeField]
		private Image fill;

		private bool? isFillActive;

		public void UpdateFill(float progress01, float currentTime)
		{
			// [recovered]
			if (progress01 == 0f)
			{
				TryDeactivateFill();
				return;
			}
			TryActivateFill();
			if (Text != null)
			{
				Text.text = DateTimeExtensions.SecondsToTimeString(currentTime);
			}
			fill.fillAmount = progress01;
		}

		public void TryDeactivateFill()
		{
			// [recovered]
			if (isFillActive.HasValue && !isFillActive.Value)
			{
				return;
			}
			DeactivateFill();
		}

		private void DeactivateFill()
		{
			// [recovered]
			isFillActive = false;
			Activate();
			fill.gameObject.SetActive(false);
			if ((object)Text != null)
			{
				Text.gameObject.SetActive(false);
			}
		}

		public void TryActivateFill()
		{
			// [recovered]
			if (isFillActive.HasValue && isFillActive.Value)
			{
				return;
			}
			ActivateFill();
		}

		private void ActivateFill()
		{
			// [recovered]
			isFillActive = true;
			Deactivate();
			fill.gameObject.SetActive(true);
			if ((object)Text != null)
			{
				Text.gameObject.SetActive(true);
			}
		}

		public void Hide()
		{
			// [recovered]
			gameObject.SetActive(false);
		}

		public void Show()
		{
			// [recovered]
			gameObject.SetActive(true);
		}

		public void ShowLockIcon()
		{
			// [recovered]
			lockIcon.gameObject.SetActive(true);
		}

		public void HideLockIcon()
		{
			// [recovered]
			lockIcon.gameObject.SetActive(false);
		}
	}
}
