using UnityEngine;

namespace GameScripts.UI.Windows.MainMenu
{
	public class MainMenu : UIWindow
	{
		[SerializeField]
		private ContinueButtonAvailability continueButton;

		protected override void OnOpen() // [recovered] (ContinueButtonAvailability.Refresh inlined by IL2CPP)
		{
			continueButton.Refresh();
		}
	}
}
