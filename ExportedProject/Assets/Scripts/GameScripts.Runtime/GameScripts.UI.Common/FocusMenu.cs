using GameScripts.Core.Common;
using GameScripts.Services.UIService;
using UnityEngine;
using UnityEngine.EventSystems;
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

		private CanvasGroup CanvasGroup // [recovered]
		{
			get
			{
				if ((bool)canvasGroup)
				{
					return canvasGroup;
				}
				return canvasGroup = GetComponent<CanvasGroup>();
			}
		}

		[Inject]
		private void Construct(IUIService uiService) // [recovered] (IUIService slot 6 = UI)
		{
			menuFocus = uiService.UI.MenuFocus;
		}

		private void OnEnable() // [recovered]
		{
			menuFocus.Open(this);
		}

		private void OnDisable() // [recovered]
		{
			menuFocus.Close(this);
		}

		public bool Holds(GameObject button) // [recovered]
		{
			if (!button || !button.activeInHierarchy)
			{
				return false;
			}
			if (!button.transform.IsChildOf(transform) || !button.TryGetComponent<Selectable>(out var selectable))
			{
				return false;
			}
			return selectable.IsInteractable();
		}

		public void SelectFirstButton() // [recovered]
		{
			Select(GetFirstButton());
		}

		public void SelectLastButton() // [recovered]
		{
			Select(Holds(lastButton) ? lastButton : GetFirstButton());
		}

		public void Remember(GameObject button) // [recovered]
		{
			if (Holds(button))
			{
				lastButton = button;
			}
		}

		public void Cover(GameObject selected) // [recovered]
		{
			Remember(selected);
			CanvasGroup.interactable = false;
		}

		public void Uncover() // [recovered]
		{
			CanvasGroup.interactable = true;
		}

		private GameObject GetFirstButton() // [recovered]
		{
			if ((bool)firstButton && Holds(firstButton.gameObject))
			{
				return firstButton.gameObject;
			}
			Selectable[] selectables = GetComponentsInChildren<Selectable>();
			for (int i = 0; i < selectables.Length; i++)
			{
				if (Holds(selectables[i].gameObject))
				{
					return selectables[i].gameObject;
				}
			}
			return null;
		}

		private static void Select(GameObject button) // [recovered]
		{
			if ((bool)EventSystem.current)
			{
				EventSystem.current.SetSelectedGameObject(button);
			}
		}
	}
}
