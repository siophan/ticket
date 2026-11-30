using System;
using Cpp2ILInjected;
using UnityEngine.Localization;

namespace GameScripts.Utilities.Extensions;

public static class LocalizedStringExtensions
{
	public static string GetLocalizedStringOrEmpty(LocalizedString text, object[] arguments)
	{
		//IL_0051: Expected I, but got Obj
		//IL_0061: Expected Obj, but got I
		if (text != null)
		{
			if (text.IsEmpty)
			{
				nint num = (nint)typeof(string);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rax_v4 (Il2CppClass<System.String>)+98]");
				return (string)0;
			}
			return text.GetLocalizedString(arguments);
		}
		return (string)(object)new NullReferenceException();
	}
}
