using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameScripts.UI.Common
{
	public class MenuFocus : MonoBehaviour, IInjectable
	{
		private readonly List<FocusMenu> menus = new List<FocusMenu>();

		private IInputService inputService;

		private FocusMenu Top => menus.Count > 0 ? menus[menus.Count - 1] : null; // [recovered]

		private static GameObject Selected => (bool)EventSystem.current ? EventSystem.current.currentSelectedGameObject : null; // [recovered]

		[Inject]
		private void Construct(IInputService inputService) // [recovered]
		{
			this.inputService = inputService;
		}

		private void Start() // [recovered] (IInputService slot 3 = add_OnSchemeChanged)
		{
			inputService.OnSchemeChanged += FollowScheme;
		}

		private void OnDestroy() // [recovered]
		{
			if (inputService != null)
			{
				inputService.OnSchemeChanged -= FollowScheme;
			}
		}

		// [recovered] (FocusMenu private members inlined by IL2CPP; written through its public wrappers)
		private void Update()
		{
			if (!inputService.IsUsingGamepad || !Top)
			{
				return;
			}
			if (!Top.Holds(Selected))
			{
				Top.SelectLastButton();
			}
		}

		public void Open(FocusMenu menu) // [recovered]
		{
			if ((bool)Top && Top != menu)
			{
				Top.Cover(Selected);
			}
			menus.Remove(menu);
			menus.Add(menu);
			if (inputService.IsUsingGamepad)
			{
				menu.SelectFirstButton();
			}
		}

		public void Close(FocusMenu menu) // [recovered]
		{
			bool wasTop = menu == Top;
			menus.Remove(menu);
			if (!wasTop)
			{
				return;
			}
			if (!Top)
			{
				if ((bool)EventSystem.current)
				{
					EventSystem.current.SetSelectedGameObject(null);
				}
				return;
			}
			Top.Uncover();
			if (inputService.IsUsingGamepad)
			{
				Top.SelectLastButton();
			}
		}

		private void FollowScheme(ControlScheme scheme) // [recovered]
		{
			if (!Top)
			{
				return;
			}
			if (!inputService.IsUsingGamepad)
			{
				Top.Remember(Selected);
				EventSystem.current.SetSelectedGameObject(null);
			}
			else
			{
				Top.SelectLastButton();
			}
		}
	}
}
