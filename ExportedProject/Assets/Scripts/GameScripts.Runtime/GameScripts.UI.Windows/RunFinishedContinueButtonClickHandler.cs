using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows
{
	public class RunFinishedContinueButtonClickHandler : MonoBehaviour
	{
		[SerializeField]
		private BaseButton button;

		[SerializeField]
		private RunFinishedWindow runFinishedWindow;

		private void OnEnable() // [recovered]
		{
			button.OnClickUp += Continue;
		}

		private void OnDisable() // [recovered]
		{
			button.OnClickUp -= Continue;
		}

		private void Continue() // [recovered] (original invokes the window's OnContinueClicked field directly; done via Continue())
		{
			button.OnClickUp -= Continue;
			runFinishedWindow.Continue();
		}
	}
}
