using GameScripts.Core.Common;
using GameScripts.Services.UIService;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	[RequireComponent(typeof(CanvasGroup))]
	public class FocusMenu : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Selectable firstButton;

		private MenuFocus menuFocus;

		private CanvasGroup canvasGroup;

		private GameObject lastButton;

		private CanvasGroup CanvasGroup => null;

		[Inject]
		private void Construct(IUIService uiService)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public bool Holds(GameObject button)
		{
			return false;
		}

		public void SelectFirstButton()
		{
		}

		public void SelectLastButton()
		{
		}

		public void Remember(GameObject button)
		{
		}

		public void Cover(GameObject selected)
		{
		}

		public void Uncover()
		{
		}

		private GameObject GetFirstButton()
		{
			return null;
		}

		private static void Select(GameObject button)
		{
		}
	}
}
