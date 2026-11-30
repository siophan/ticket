using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.UIService;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.UI.Common;

public class FocusMenu : MonoBehaviour, IInjectable
{
	private Selectable firstButton;

	private MenuFocus menuFocus;

	private CanvasGroup canvasGroup;

	private GameObject lastButton;

	private CanvasGroup CanvasGroup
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

	private void Construct(IUIService uiService)
	{
		//IL_0026: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+30]");
		menuFocus = (MenuFocus)0;
	}

	private void OnEnable()
	{
		menuFocus.Open(this);
	}

	private void OnDisable()
	{
		menuFocus.Close(this);
	}

	public bool Holds(GameObject button)
	{
		//IL_0143: Expected I4, but got Obj
		//IL_0120: Expected I, but got Obj
		if ((bool)button)
		{
			if ((object)button != null)
			{
				if (!button.activeInHierarchy)
				{
					goto IL_012f;
				}
				Transform transform = button.transform;
				Transform parent = base.transform;
				if ((object)transform != null)
				{
					if (!transform.IsChildOf(parent) || !button.TryGetComponent<Selectable>(out var component))
					{
						goto IL_012f;
					}
					if ((object)component != null)
					{
						nint num = (nint)component;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v202 @ rdx_v9 (Il2CppClass<UnityEngine.UI.Selectable>)+2B0] (should have been resolved before IL gen)");
						bool result = default;
						return result;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_012f;
		IL_012f:
		return false;
	}

	public void SelectFirstButton()
	{
		GameObject button = GetFirstButton();
		Select(button);
	}

	public void SelectLastButton()
	{
		bool flag = Holds(lastButton);
		bool flag2 = !flag;
		FocusMenu focusMenu = this;
		if (!flag2)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 24 Invalid \"Jump target not found in method: 0x180638EE0\"");
			FocusMenu focusMenu2 = default;
			focusMenu = focusMenu2;
		}
		GameObject gameObject = focusMenu.GetFirstButton();
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 33 Invalid \"Jump target not found in method: 0x180638EE0\"");
	}

	public void Remember(GameObject button)
	{
		if (Holds(button))
		{
			lastButton = button;
		}
	}

	public void Cover(GameObject selected)
	{
		if (Holds(selected))
		{
			lastButton = selected;
		}
		CanvasGroup canvasGroup = CanvasGroup;
		canvasGroup.interactable = false;
	}

	public void Uncover()
	{
		CanvasGroup canvasGroup = CanvasGroup;
		canvasGroup.interactable = true;
	}

	private GameObject GetFirstButton()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		//IL_00b4: Expected Obj, but got I4
		//IL_00bd: Expected Obj, but got I4
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected Obj, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		Component component;
		if ((bool)firstButton)
		{
			GameObject button = firstButton.gameObject;
			if (Holds(button))
			{
				component = firstButton;
				goto IL_0077;
			}
		}
		Selectable[] componentsInChildren = GetComponentsInChildren<Selectable>();
		object obj = componentsInChildren + 32;
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			if ((nint)obj3 < componentsInChildren.Length)
			{
				if ((nint)obj2 < componentsInChildren.Length)
				{
					GameObject button2 = ((Component)obj).gameObject;
					if (!Holds(button2))
					{
						obj2++;
						obj += 8;
						obj3 = obj2;
						continue;
					}
					if ((nint)obj2 < componentsInChildren.Length)
					{
						break;
					}
				}
				return (GameObject)(object)new IndexOutOfRangeException();
			}
			return null;
		}
		component = componentsInChildren[obj2];
		goto IL_0077;
		IL_0077:
		return component.gameObject;
	}

	private static void Select(GameObject button)
	{
		EventSystem current = EventSystem.current;
		if ((bool)current)
		{
			EventSystem current2 = EventSystem.current;
			current2.SetSelectedGameObject(button);
		}
	}
}
