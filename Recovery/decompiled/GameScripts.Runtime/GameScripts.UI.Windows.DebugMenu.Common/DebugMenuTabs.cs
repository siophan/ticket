using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.UI.Common;
using GameScripts.UI.Windows.Settings;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Common;

public class DebugMenuTabs : MonoBehaviour, IInjectable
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

		public DebugMenuPage Page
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
		//IL_0022: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_003d: Expected Obj, but got I4
		//IL_00b2: Expected Obj, but got I4
		//IL_00bb: Expected Obj, but got I4
		//IL_0052: Expected Obj, but got I
		//IL_0067: Expected Obj, but got I
		//IL_00de: Expected Obj, but got I4
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Obj, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected Obj, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected Obj, but got Unknown
		TabPage[] array = tabPages;
		TabPage[] array2 = tabPages;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r10_v3+v75 @ r8_v4 (TabPage[])]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ rax_v21+10]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rcx_v10+68]");
			bool flag = (nint)0 != 0;
			object obj7 = obj3;
			if (!flag)
			{
				obj7 = obj4;
			}
			obj3++;
			obj += 8;
			obj2 = obj3;
			obj4 = obj7;
		}
		object obj8 = 1;
		object obj9 = 1;
		while ((nint)obj9 < array2.Length)
		{
			TabPage[] array3 = tabPages;
			object obj10 = array3.Length + step;
			object obj11 = obj10 * obj8;
			object obj12 = obj11 + obj4;
			object obj13 = obj12 % array3.Length;
			TabPage tabPage = array3[obj13];
			Component component = tabPage.Tab__BackingField;
			GameObject gameObject = tabPage.Tab__BackingField.gameObject;
			if (!gameObject.activeSelf)
			{
				array2 = tabPages;
				obj8++;
				obj9 = obj8;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18062F3E0");
			break;
		}
	}

	private unsafe void Select(SettingsTab tab)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_0029: Expected Obj, but got I4
		//IL_004d: Expected Obj, but got I
		//IL_02a0: Expected Obj, but got I
		//IL_0189: Expected Obj, but got I
		//IL_019e: Expected Obj, but got I
		//IL_0095: Expected Obj, but got I
		//IL_0080: Expected Obj, but got I4
		//IL_01d0: Expected VT, but got Ref
		//IL_00aa: Expected Obj, but got I
		//IL_01ef: Expected Obj, but got I
		//IL_00db: Expected VT, but got Ref
		//IL_0204: Expected Obj, but got I
		//IL_00fa: Expected Obj, but got I
		//IL_021a: Expected Obj, but got I
		//IL_0222: Expected I, but got Obj
		//IL_0232: Expected Obj, but got I
		//IL_0242: Expected Obj, but got I
		//IL_0260: Expected VT, but got Ref
		//IL_0269: Expected Obj, but got I4
		//IL_010f: Expected Obj, but got I
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Expected Obj, but got Unknown
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Expected Obj, but got Unknown
		//IL_0125: Expected Obj, but got I
		//IL_012d: Expected I, but got Obj
		//IL_013d: Expected Obj, but got I
		//IL_014d: Expected Obj, but got I
		//IL_0163: Expected F4, but got I4
		//IL_016b: Expected VT, but got Ref
		//IL_0174: Expected Obj, but got I4
		TabPage[] array = tabPages;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 32;
		Color color = default;
		while ((nint)obj2 < array.Length)
		{
			TabPage[] array2 = tabPages;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rsi_v4+v110 @ rax_v8 (TabPage[])]");
			object obj5 = 0;
			if (obj3 == null)
			{
				obj3 = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v117 @ rcx_v5+10]");
			bool flag = (UnityEngine.Object)0 == tab;
			TabPage[] array3 = tabPages;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rsi_v4+v118 @ rcx_v8 (TabPage[])]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v119 @ rcx_v14+10]");
				SettingsTab settingsTab = (SettingsTab)0;
				Color labelColor = settingsTab.labelColor;
				settingsTab.IsSelected__BackingField = flag;
				settingsTab.TweenLook(0f, (Color)(&color));
				TabPage[] array4 = tabPages;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rsi_v4+v112 @ rax_v19 (TabPage[])]");
				object obj7 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r14_v8+18]");
				UIPanel uIPanel = (UIPanel)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r14_v8+18]");
				((UIPanel)0).HideRoot();
				nint num = (nint)uIPanel;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v481 @ rdx_v10 (Il2CppClass<GameScripts.UI.Common.UIPanel>)+190]");
				object obj8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v481 @ rdx_v10 (Il2CppClass<GameScripts.UI.Common.UIPanel>)+198]");
				object obj9 = 0;
				color = settingsTab.labelColor;
				float num2 = 0f;
				Color color2 = (Color)(&color);
				object obj10 = 0;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rsi_v4+v118 @ rcx_v8 (TabPage[])]");
				object obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rcx_v11+10]");
				SettingsTab settingsTab2 = (SettingsTab)0;
				Color labelColor = settingsTab2.selectedLabelColor;
				settingsTab2.IsSelected__BackingField = true;
				settingsTab2.TweenLook(1f, (Color)(&color));
				TabPage[] array5 = tabPages;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rsi_v4+v113 @ rax_v15 (TabPage[])]");
				object obj12 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ r14_v6+18]");
				UIPanel uIPanel = (UIPanel)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ r14_v6+18]");
				((UIPanel)0).ShowRoot();
				nint num3 = (nint)uIPanel;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v484 @ rdx_v7 (Il2CppClass<GameScripts.UI.Common.UIPanel>)+180]");
				object obj8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v484 @ rdx_v7 (Il2CppClass<GameScripts.UI.Common.UIPanel>)+188]");
				object obj9 = 0;
				color = settingsTab2.selectedLabelColor;
				float num2 = 1f;
				Color color2 = (Color)(&color);
				object obj10 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v488 @ rax_v11 (should have been resolved before IL gen)");
			array = tabPages;
			obj++;
			obj4 += 8;
			obj2 = obj;
		}
	}
}
