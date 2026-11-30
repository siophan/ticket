using GameScripts.UI.Windows;
using UnityEngine;

namespace GameScripts.UI.Buttons
{
	public class UIWindowCloseButtonClickHandler : MonoBehaviour
	{
		[SerializeField]
		private BaseButton button;

		[SerializeField]
		private UIWindow window;

		private void OnEnable()
		{
			// [recovered]
			button.OnClickUp += Close;
		}

		private void OnDisable()
		{
			// [recovered]
			button.OnClickUp -= Close;
		}

		private void Close()
		{
			// [recovered]
			window.CloseAnimated();
		}
	}
}
