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
		}

		public void DeactivateTimer()
		{
		}

		public void MakeAvailable()
		{
		}

		public void UpdateTimerText(float seconds)
		{
		}
	}
}
