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
		}

		public void TryDeactivateFill()
		{
		}

		private void DeactivateFill()
		{
		}

		public void TryActivateFill()
		{
		}

		private void ActivateFill()
		{
		}

		public void Hide()
		{
		}

		public void Show()
		{
		}

		public void ShowLockIcon()
		{
		}

		public void HideLockIcon()
		{
		}
	}
}
