using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameScripts.UI.Windows.Settings;

public class SettingsTabs : MonoBehaviour, IInjectable
{
	[Serializable]
	private class TabPage
	{
		private SettingsTab Tab__BackingField;

		public SettingsTab Tab
		{
			get
			{
				return Tab__BackingField;
			}
			private set
			{
				Tab__BackingField = value;
			}
		}

		public SettingsPage Page
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}
	}

	private TabPage[] tabPages;

	private IInputService inputService;

	private void Construct(IInputService inputService)
	{
		this.inputService = inputService;
	}

	private void OnEnable()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I
		//IL_0074: Expected Obj, but got I
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		TabPage[] array = tabPages;
		object obj = 0;
		object obj2 = 32;
		object obj3 = 0;
		while ((nint)obj3 < array.Length)
		{
			TabPage[] array2 = tabPages;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rsi_v4+v75 @ rax_v8 (TabPage[])]");
			object obj4 = 0;
			Action<SettingsTab> value = Select;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rcx_v6+10]");
			((SettingsTab)0).OnClicked += value;
			array = tabPages;
			obj++;
			obj2 += 8;
			obj3 = obj;
		}
	}

	private void OnDisable()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I
		//IL_0074: Expected Obj, but got I
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		TabPage[] array = tabPages;
		object obj = 0;
		object obj2 = 32;
		object obj3 = 0;
		while ((nint)obj3 < array.Length)
		{
			TabPage[] array2 = tabPages;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rsi_v4+v75 @ rax_v8 (TabPage[])]");
			object obj4 = 0;
			Action<SettingsTab> value = Select;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rcx_v6+10]");
			((SettingsTab)0).OnClicked -= value;
			array = tabPages;
			obj++;
			obj2 += 8;
			obj3 = obj;
		}
	}

	private void Start()
	{
		TabPage[] array = tabPages;
		TabPage tabPage = array[0];
		Select(tabPage.Tab__BackingField);
	}

	private void Update()
	{
		//IL_0072: Expected I4, but got I8
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj2 = default;
			if (obj2 != null)
			{
				PressNeighbour(1);
			}
		}
		else
		{
			PressNeighbour(-1);
		}
	}

	private void PressNeighbour(int step)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_0029: Expected Obj, but got I4
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_003e: Expected Obj, but got I
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		TabPage[] array = tabPages;
		object obj = 0;
		object obj2 = 32;
		object obj3 = 0;
		object obj4 = 0;
		TabPage[] array2;
		while (true)
		{
			array2 = tabPages;
			if ((nint)obj3 >= array.Length)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ r9_v4+v78 @ rax_v8 (TabPage[])]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rdx_v13+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r8_v3 (Il2CppMethodInfo)+68]");
			bool flag = (nint)0 != 0;
			object obj6 = obj4;
			if (!flag)
			{
				obj6 = obj;
			}
			obj4++;
			obj2 += 8;
			obj = obj6;
			obj3 = obj4;
		}
		object obj7 = array2.Length + obj;
		object obj8 = obj7 + step;
		object obj9 = obj8 % array2.Length;
		TabPage tabPage = array2[obj9];
		SettingsTab settingsTab = tabPage.Tab__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18062F3E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj10 = default;
		if (obj10 != null)
		{
			EventSystem current = EventSystem.current;
			if ((bool)current)
			{
				EventSystem current2 = EventSystem.current;
				GameObject selectedGameObject = settingsTab.button.gameObject;
				current2.SetSelectedGameObject(selectedGameObject);
			}
		}
	}

	private unsafe void Select(SettingsTab tab)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_0029: Expected Obj, but got I4
		//IL_004d: Expected Obj, but got I
		//IL_0203: Expected Obj, but got I
		//IL_0125: Expected Obj, but got I
		//IL_013a: Expected Obj, but got I
		//IL_0095: Expected Obj, but got I
		//IL_0080: Expected Obj, but got I4
		//IL_015f: Expected VT, but got Ref
		//IL_00aa: Expected Obj, but got I
		//IL_017e: Expected Obj, but got I
		//IL_00ce: Expected VT, but got Ref
		//IL_0194: Expected Obj, but got I
		//IL_00ed: Expected Obj, but got I
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected Obj, but got Unknown
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected Obj, but got Unknown
		//IL_0103: Expected Obj, but got I
		TabPage[] array = tabPages;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 32;
		Color color = default;
		while ((nint)obj2 < array.Length)
		{
			TabPage[] array2 = tabPages;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rsi_v4+v101 @ rax_v8 (TabPage[])]");
			object obj5 = 0;
			if (obj3 == null)
			{
				obj3 = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v108 @ rcx_v5+10]");
			bool flag = (UnityEngine.Object)0 == tab;
			TabPage[] array3 = tabPages;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rsi_v4+v109 @ rcx_v8 (TabPage[])]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ rcx_v14+10]");
				SettingsTab settingsTab = (SettingsTab)0;
				settingsTab.IsSelected__BackingField = flag;
				settingsTab.TweenLook(0f, (Color)(&color));
				TabPage[] array4 = tabPages;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rsi_v4+v103 @ rax_v17 (TabPage[])]");
				object obj7 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ rcx_v16+18]");
				((SettingsPage)0).Hide();
				color = settingsTab.labelColor;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rsi_v4+v109 @ rcx_v8 (TabPage[])]");
				object obj8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v10+10]");
				SettingsTab settingsTab2 = (SettingsTab)0;
				settingsTab2.IsSelected__BackingField = true;
				settingsTab2.TweenLook(1f, (Color)(&color));
				TabPage[] array5 = tabPages;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rsi_v4+v104 @ rax_v14 (TabPage[])]");
				object obj9 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rcx_v12+18]");
				((SettingsPage)0).Show();
				color = settingsTab2.selectedLabelColor;
			}
			array = tabPages;
			obj++;
			obj4 += 8;
			obj2 = obj;
		}
	}
}
