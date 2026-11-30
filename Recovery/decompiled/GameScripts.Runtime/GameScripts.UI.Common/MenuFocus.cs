using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameScripts.UI.Common;

public class MenuFocus : MonoBehaviour, IInjectable
{
	private readonly List<FocusMenu> menus;

	private IInputService inputService;

	private FocusMenu Top
	{
		get
		{
			//IL_0061: Expected Obj, but got I4
			List<FocusMenu> list = menus;
			if (menus != null)
			{
				if (list._size > 0)
				{
					object obj = list._size - 1;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					FocusMenu result = default;
					return result;
				}
				return null;
			}
			return (FocusMenu)(object)new NullReferenceException();
		}
	}

	private static GameObject Selected
	{
		get
		{
			EventSystem current = EventSystem.current;
			if ((bool)current)
			{
				EventSystem current2 = EventSystem.current;
				if ((object)current2 != null)
				{
					return current2.m_CurrentSelected;
				}
				return (GameObject)(object)new NullReferenceException();
			}
			return null;
		}
	}

	private void Construct(IInputService inputService)
	{
		this.inputService = inputService;
	}

	private void Start()
	{
		Action<ControlScheme> action = FollowScheme;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void OnDestroy()
	{
		if (inputService != null)
		{
			Action<ControlScheme> action = FollowScheme;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void Update()
	{
		//IL_0073: Expected Obj, but got I4
		//IL_0101: Expected Obj, but got I4
		//IL_017f: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			return;
		}
		List<FocusMenu> list = menus;
		UnityEngine.Object obj3;
		if (list._size > 0)
		{
			object obj2 = list._size - 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			UnityEngine.Object obj4 = default;
			obj3 = obj4;
		}
		else
		{
			obj3 = null;
		}
		if (!obj3)
		{
			return;
		}
		List<FocusMenu> list2 = menus;
		if (list2._size > 0)
		{
			object obj5 = list2._size - 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			GameObject selected = Selected;
			FocusMenu focusMenu = default;
			if (focusMenu.Holds(selected))
			{
				return;
			}
			List<FocusMenu> list3 = menus;
			if (list3._size > 0)
			{
				object obj6 = list3._size - 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				FocusMenu focusMenu2 = default;
				GameObject button = ((!focusMenu2.Holds(focusMenu2.lastButton)) ? focusMenu2.GetFirstButton() : focusMenu2.lastButton);
				FocusMenu.Select(button);
				return;
			}
		}
		else
		{
			GameObject selected2 = Selected;
		}
		throw new NullReferenceException();
	}

	public void Open(FocusMenu menu)
	{
		//IL_003d: Expected Obj, but got I4
		//IL_00d0: Expected Obj, but got I4
		//IL_012e: Expected Obj, but got I4
		List<FocusMenu> list = menus;
		UnityEngine.Object obj2;
		if (list._size > 0)
		{
			object obj = list._size - 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			UnityEngine.Object obj3 = default;
			obj2 = obj3;
		}
		else
		{
			obj2 = null;
		}
		if ((bool)obj2)
		{
			List<FocusMenu> list2 = menus;
			bool flag = list2._size <= 0;
			UnityEngine.Object obj4 = null;
			if (!flag)
			{
				object obj5 = list2._size - 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				UnityEngine.Object obj6 = default;
				obj4 = obj6;
			}
			if (obj4 != menu)
			{
				List<FocusMenu> list3 = menus;
				if (list3._size <= 0)
				{
					GameObject selected = Selected;
					throw new NullReferenceException();
				}
				object obj7 = list3._size - 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				GameObject selected2 = Selected;
				FocusMenu focusMenu = default;
				if (focusMenu.Holds(selected2))
				{
					focusMenu.lastButton = selected2;
				}
				CanvasGroup canvasGroup = focusMenu.CanvasGroup;
				canvasGroup.interactable = false;
			}
		}
		bool flag2 = ((List<System.__Canon>)(object)menus).Remove((System.__Canon)(object)menu);
		List<System.__Canon> list4 = (List<System.__Canon>)(object)menus;
		int version = list4._version + 1;
		list4._version = version;
		System.__Canon[] items = list4._items;
		if (list4._size >= items.Length)
		{
			list4.AddWithResize((System.__Canon)(object)menu);
		}
		else
		{
			int size = list4._size + 1;
			list4._size = size;
			int num = default;
			items[num] = (System.__Canon)(object)menu;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj8 = default;
		if (obj8 != null)
		{
			GameObject firstButton = menu.GetFirstButton();
			FocusMenu.Select(firstButton);
		}
	}

	public void Close(FocusMenu menu)
	{
		//IL_003d: Expected Obj, but got I4
		//IL_00ec: Expected Obj, but got I4
		//IL_01a1: Expected Obj, but got I4
		//IL_0243: Expected Obj, but got I4
		List<FocusMenu> list = menus;
		UnityEngine.Object obj2;
		if (list._size > 0)
		{
			object obj = list._size - 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			UnityEngine.Object obj3 = default;
			obj2 = obj3;
		}
		else
		{
			obj2 = null;
		}
		bool flag = menu == obj2;
		bool flag2 = ((List<System.__Canon>)(object)menus).Remove((System.__Canon)(object)menu);
		if (!flag)
		{
			return;
		}
		List<FocusMenu> list2 = menus;
		bool flag3 = list2._size <= 0;
		UnityEngine.Object obj4 = null;
		if (!flag3)
		{
			object obj5 = list2._size - 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			UnityEngine.Object obj6 = default;
			obj4 = obj6;
		}
		if (!obj4)
		{
			EventSystem current = EventSystem.current;
			if ((bool)current)
			{
				EventSystem current2 = EventSystem.current;
				current2.SetSelectedGameObject(null);
			}
			return;
		}
		List<FocusMenu> list3 = menus;
		if (list3._size > 0)
		{
			object obj7 = list3._size - 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			FocusMenu focusMenu = default;
			CanvasGroup canvasGroup = focusMenu.CanvasGroup;
			canvasGroup.interactable = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj8 = default;
			if (obj8 == null)
			{
				return;
			}
			List<FocusMenu> list4 = menus;
			if (list4._size > 0)
			{
				object obj9 = list4._size - 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				FocusMenu focusMenu2 = default;
				if (focusMenu2.Holds(focusMenu2.lastButton))
				{
					FocusMenu.Select(focusMenu2.lastButton);
					return;
				}
				GameObject firstButton = focusMenu2.GetFirstButton();
				FocusMenu.Select(firstButton);
				return;
			}
		}
		throw new NullReferenceException();
	}

	private void FollowScheme(ControlScheme scheme)
	{
		//IL_003d: Expected Obj, but got I4
		//IL_01a4: Expected Obj, but got I4
		//IL_00f5: Expected Obj, but got I4
		List<FocusMenu> list = menus;
		UnityEngine.Object obj2;
		if (list._size > 0)
		{
			object obj = list._size - 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			UnityEngine.Object obj3 = default;
			obj2 = obj3;
		}
		else
		{
			obj2 = null;
		}
		if (!obj2)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		List<FocusMenu> list2 = menus;
		object obj4 = default;
		if (obj4 == null)
		{
			if (list2._size > 0)
			{
				object obj5 = list2._size - 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				GameObject selected = Selected;
				FocusMenu focusMenu = default;
				if (focusMenu.Holds(selected))
				{
					focusMenu.lastButton = selected;
				}
				EventSystem current = EventSystem.current;
				current.SetSelectedGameObject(null);
				return;
			}
			GameObject selected2 = Selected;
		}
		else if (list2._size > 0)
		{
			object obj6 = list2._size - 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			FocusMenu focusMenu2 = default;
			if (focusMenu2.Holds(focusMenu2.lastButton))
			{
				FocusMenu.Select(focusMenu2.lastButton);
				return;
			}
			GameObject firstButton = focusMenu2.GetFirstButton();
			FocusMenu.Select(firstButton);
			return;
		}
		throw new NullReferenceException();
	}

	public MenuFocus()
	{
		List<FocusMenu> list = new List<FocusMenu>();
		menus = list;
		base._002Ector();
	}
}
