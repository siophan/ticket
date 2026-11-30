using System;
using Cpp2ILInjected;
using GameScripts.BugReports;
using GameScripts.Core.States;
using GameScripts.Services.InputService;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameScripts.UI.Windows.DebugMenu.Common;

public class DebugMenuPopup : OverlayPopup
{
	private TMP_Text buildInfo;

	private SettingsTab reportTab;

	private string buildInfoFormat;

	private string editorName;

	private string developmentBuildName;

	private string releaseBuildName;

	private GameStateMachine gameStateMachine;

	private string BuildKind
	{
		get
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
			object obj = default;
			if (obj != null)
			{
				return editorName;
			}
			if (Debug.isDebugBuild)
			{
				return developmentBuildName;
			}
			return releaseBuildName;
		}
	}

	private void Construct(GameStateMachine gameStateMachine)
	{
		this.gameStateMachine = gameStateMachine;
	}

	protected override void OnShow()
	{
		//IL_0042: Expected I, but got Obj
		//IL_004b: Expected Obj, but got I4
		//IL_008c: Expected I, but got Obj
		//IL_0166: Expected I, but got Obj
		//IL_0176: Expected Obj, but got I
		//IL_00f0: Expected I, but got Obj
		//IL_0116: Expected Obj, but got I
		//IL_014a: Expected Obj, but got I
		//IL_01ec: Expected I, but got Obj
		//IL_02cd: Expected I, but got Obj
		//IL_02dd: Expected Obj, but got I
		//IL_036b: Expected I, but got Obj
		//IL_037b: Expected Obj, but got I
		//IL_0478: Expected I, but got Obj
		//IL_03e9: Expected I, but got Obj
		//IL_03f9: Expected Obj, but got I
		//IL_0498: Expected I, but got Obj
		//IL_04a8: Expected Obj, but got I
		//IL_04fc: Expected I, but got Obj
		//IL_0538: Expected I, but got Obj
		DebugMenuPopup debugMenuPopup = this;
		IInputService inputService = base.inputService;
		object obj4;
		IInputService inputService2;
		nint num;
		if (base.inputService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			inputService = base.inputService;
			bool flag = default;
			base.hadPlayerInput = flag;
			bool flag2 = base.inputService == null;
			num = (nint)typeof(IInputService);
			debugMenuPopup = (DebugMenuPopup)26;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				debugMenuPopup = (DebugMenuPopup)(object)gameStateMachine;
				bool flag3 = (object)gameStateMachine == null;
				num = (nint)typeof(IInputService);
				if (!flag3)
				{
					debugMenuPopup = (DebugMenuPopup)(object)((UIPopup)debugMenuPopup).content;
					if ((object)((UIPopup)debugMenuPopup).content != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_vm_object_is_inst\"");
						object obj = default;
						bool flag4 = obj == null;
						num = (nint)typeof(IInputService);
						if (flag4)
						{
							goto IL_0556;
						}
						object obj2 = obj;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v338 @ rdx_v37+1B0]");
						inputService = (IInputService)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v338 @ rdx_v37+1B0] (should have been resolved before IL gen)");
						object obj3 = default;
						bool flag5 = obj3 != null;
						obj4 = obj3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v338 @ rdx_v37+1B0]");
						inputService2 = (IInputService)0;
						if (flag5)
						{
							goto IL_056c;
						}
					}
					nint num2 = (nint)typeof(string);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v278 @ rax_v61 (Il2CppClass<System.String>)+98]");
					object obj5 = 0;
					obj4 = obj5;
					inputService2 = inputService;
					goto IL_056c;
				}
			}
		}
		goto IL_0556;
		IL_0556:
		throw new NullReferenceException();
		IL_056c:
		TMP_Text tMP_Text = buildInfo;
		object[] array = new object[4];
		string version = Application.version;
		bool flag6 = array == null;
		inputService = inputService2;
		num = 4;
		debugMenuPopup = null;
		if (!flag6)
		{
			if (version != null)
			{
				nint num3 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v402 @ rdx_v34 (Il2CppClass<System.Object[]>)+40]");
				num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj6 = default;
				bool flag7 = obj6 == null;
				inputService = inputService2;
				debugMenuPopup = (DebugMenuPopup)(object)version;
				if (flag7)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					string text = default;
					throw text;
				}
			}
			array[0] = version;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
			object obj7 = default;
			string text2;
			if (obj7 != null)
			{
				text2 = editorName;
			}
			else
			{
				text2 = ((!Debug.isDebugBuild) ? releaseBuildName : developmentBuildName);
			}
			if (text2 != null)
			{
				nint num4 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v673 @ rdx_v32 (Il2CppClass<System.Object[]>)+40]");
				object obj8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj9 = default;
				bool flag8 = obj9 == null;
				inputService = inputService2;
				string text3 = text2;
				if (flag8)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					string text4 = default;
					throw text4;
				}
			}
			array[1] = text2;
			Scene activeScene = SceneManager.GetActiveScene();
			Scene scene = default;
			string text5 = scene.name;
			if (text5 != null)
			{
				nint num5 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v717 @ rdx_v30 (Il2CppClass<System.Object[]>)+40]");
				object obj10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj11 = default;
				bool flag9 = obj11 == null;
				inputService = inputService2;
				string text6 = text5;
				if (flag9)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object obj12 = default;
					throw obj12;
				}
			}
			array[2] = text5;
			if (obj4 != null)
			{
				nint num6 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v28 (Il2CppClass<System.Object[]>)+40]");
				object obj13 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj14 = default;
				bool flag10 = obj14 == null;
				inputService = inputService2;
				object obj15 = obj4;
				if (flag10)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object obj16 = default;
					throw obj16;
				}
			}
			array[3] = obj4;
			string text7 = string.Format(buildInfoFormat, array);
			bool flag11 = (object)buildInfo == null;
			inputService = null;
			num = (nint)array;
			debugMenuPopup = (DebugMenuPopup)(object)buildInfoFormat;
			if (!flag11)
			{
				nint num7 = (nint)tMP_Text;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v758 @ r8_v11 (Il2CppClass<TMPro.TMP_Text>)+538]");
				inputService = (IInputService)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v758 @ r8_v11 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
				if (!LogRecorder.HasUnseenErrors)
				{
					return;
				}
				SettingsTab settingsTab = reportTab;
				bool flag12 = (object)reportTab == null;
				num = (nint)text7;
				debugMenuPopup = null;
				if (!flag12)
				{
					debugMenuPopup = (DebugMenuPopup)(object)settingsTab.button;
					bool flag13 = (object)settingsTab.button == null;
					num = (nint)text7;
					if (!flag13)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18062F3E0");
						return;
					}
				}
			}
		}
		goto IL_0556;
	}

	public DebugMenuPopup()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839293E1]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		buildInfoFormat = "v{0}   {1}   {2}   {3}";
		editorName = "editor";
		developmentBuildName = "development build";
		releaseBuildName = "release build";
		animationDuration = 0.2f;
		((UIPopup)this).scaleAnimationMultiplier = 1.1f;
		((MonoBehaviour)this)._002Ector();
	}
}
