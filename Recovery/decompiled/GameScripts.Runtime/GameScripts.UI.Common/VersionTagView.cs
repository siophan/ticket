using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Common;

public class VersionTagView : MonoBehaviour, IInjectable
{
	private TMP_Text label;

	private string format = "v{0}";

	private LocalizedString demoFormat;

	private bool isDemo;

	private void Construct(IConfigsProvider configsProvider)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
		bool flag = default;
		isDemo = flag;
	}

	private void OnEnable()
	{
		//IL_0043: Expected Obj, but got I4
		//IL_01db: Expected I, but got Obj
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_007b: Expected I, but got Obj
		//IL_008b: Expected Obj, but got I
		//IL_00a0: Expected Obj, but got I
		if (isDemo)
		{
			LocalizedString localizedString = demoFormat;
			object[] array = new object[1];
			string version = Application.version;
			bool flag = array == null;
			object obj = 1;
			LocalizedString.ChangeHandler changeHandler = null;
			if (!flag)
			{
				if (version != null)
				{
					nint num = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v181 @ rdx_v14 (Il2CppClass<System.Collections.Generic.IList`1<System.Object>>)+40]");
					obj = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v181 @ rdx_v14 (Il2CppClass<System.Collections.Generic.IList`1<System.Object>>)+40]");
					((VersionTagView)(object)version).ShowTag((string)0);
					object obj2 = default;
					bool flag2 = obj2 == null;
					changeHandler = (LocalizedString.ChangeHandler)(object)version;
					if (flag2)
					{
						((VersionTagView)(object)changeHandler).ShowTag((string)obj);
						object obj3 = default;
						throw obj3;
					}
				}
				changeHandler = (LocalizedString.ChangeHandler)(array + 32);
				array[0] = version;
				bool flag3 = demoFormat == null;
				obj = version;
				if (!flag3)
				{
					localizedString.Arguments__BackingField = array;
					LocalizedString.ChangeHandler changeHandler2 = ShowTag;
					bool flag4 = demoFormat == null;
					obj = this;
					changeHandler = changeHandler2;
					if (!flag4)
					{
						demoFormat.StringChanged += changeHandler2;
						return;
					}
				}
			}
		}
		else
		{
			TMP_Text tMP_Text = label;
			string version2 = Application.version;
			string text = string.Format(format, version2);
			bool flag5 = (object)label == null;
			object obj = version2;
			LocalizedString.ChangeHandler changeHandler = (LocalizedString.ChangeHandler)(object)format;
			if (!flag5)
			{
				nint num2 = (nint)tMP_Text;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v175 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
				return;
			}
		}
		throw new NullReferenceException();
	}

	private void OnDisable()
	{
		LocalizedString.ChangeHandler value = ShowTag;
		demoFormat.StringChanged -= value;
	}

	private void ShowTag(string tag)
	{
		//IL_0017: Expected I, but got Obj
		//IL_0027: Expected Obj, but got I
		//IL_0037: Expected Obj, but got I
		TMP_Text tMP_Text = label;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+530]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+538]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public VersionTagView()
	{
		LocalizedString localizedString = new LocalizedString();
		demoFormat = localizedString;
		base._002Ector();
	}
}
