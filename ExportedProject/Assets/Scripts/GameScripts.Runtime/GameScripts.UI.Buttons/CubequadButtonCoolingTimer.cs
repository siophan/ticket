using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons
{
	public class CubequadButtonCoolingTimer : CubequadButton
	{
		[SerializeField]
		private TMP_Text activeText;

		[SerializeField]
		private TMP_Text timerText;

		[SerializeField]
		private Image timerBg;

		[SerializeField]
		private Sprite timerActiveBg;

		[SerializeField]
		private Sprite timerInactiveBg;

		public void ActivateTimer()
		{
			// [recovered]
			activeText.gameObject.SetActive(true);
			timerBg.gameObject.SetActive(true);
			timerBg.sprite = timerActiveBg;
			Deactivate();
		}

		public void DeactivateTimer()
		{
			// [recovered]
			activeText.gameObject.SetActive(false);
			timerBg.gameObject.SetActive(true);
			timerBg.sprite = timerInactiveBg;
			Deactivate();
		}

		public void MakeAvailable()
		{
			// [recovered]
			activeText.gameObject.SetActive(false);
			timerBg.gameObject.SetActive(false);
			Activate();
		}

		public void UpdateTimerText(float seconds)
		{
			// [recovered]
			timerText.text = DateTimeExtensions.SecondsToTimeString(seconds);
		}
	}
}
