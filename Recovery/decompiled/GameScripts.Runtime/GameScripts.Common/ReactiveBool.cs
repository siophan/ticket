using System;
using Cpp2ILInjected;

namespace GameScripts.Common;

[Serializable]
public class ReactiveBool : ReactiveProperty<bool>
{
	public ReactiveBool(bool value)
		: base(value)
	{
	}

	public static implicit operator bool(ReactiveBool reactiveBool)
	{
		//IL_0038: Expected I4, but got Obj
		if (reactiveBool != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [reactiveBool @ rcx (GameScripts.Common.ReactiveBool)+10]");
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public override string ToString()
	{
		bool flag = default;
		return flag.ToString();
	}
}
