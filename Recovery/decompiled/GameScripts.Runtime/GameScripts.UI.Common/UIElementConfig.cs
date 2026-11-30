using System;
using Cpp2ILInjected;
using UnityEngine.AddressableAssets;

namespace GameScripts.UI.Common;

[Serializable]
public class UIElementConfig
{
	private string script;

	public UIElementId Id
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

	public UIElementParent Parent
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

	public AssetReferenceGameObject Prefab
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

	public int Order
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

	public bool Prewarm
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

	public bool PauseTimeOnOpen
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

	public bool IsFullGameOnly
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

	private Type ScriptType
	{
		get
		{
			return ((UIElementConfig)(object)script).Script;
		}
		set
		{
			//IL_0025: Expected I, but got Obj
			string text = default;
			if ((object)value != null)
			{
				nint num = (nint)value;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v16 @ rdx_v4 (Il2CppClass<System.Type>)+2D0] (should have been resolved before IL gen)");
			}
			else
			{
				text = null;
			}
			script = text;
		}
	}

	public Type Script
	{
		get
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FFE0");
			Type result = default;
			return result;
		}
	}

	public UIElementConfig()
	{
		//IL_000e: Expected I, but got Obj
		//IL_001e: Expected Obj, but got I
		nint num = (nint)typeof(string);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rax_v1 (Il2CppClass<System.String>)+98]");
		object obj = 0;
		script = (string)obj;
		Parent__BackingField = UIElementParent.Content;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
