using System;
using Cpp2ILInjected;

namespace GameScripts.Common;

[Serializable]
public class ReactiveFloat : ReactiveProperty<float>
{
	public ReactiveFloat(float value)
		: base(value)
	{
	}

	public static ReactiveFloat operator +(ReactiveFloat a, ReactiveFloat b)
	{
		if ((object)a != null && (object)b != null)
		{
			float num = default;
			ReactiveFloat result = new ReactiveFloat(num);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveFloat)+10]");
			float num2 = 0f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveFloat)+10]");
			num = num2 + 0f;
			return result;
		}
		return (ReactiveFloat)(object)new NullReferenceException();
	}

	public static ReactiveFloat operator -(ReactiveFloat a, ReactiveFloat b)
	{
		if ((object)a != null && (object)b != null)
		{
			float num = default;
			ReactiveFloat result = new ReactiveFloat(num);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveFloat)+10]");
			float num2 = 0f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveFloat)+10]");
			num = num2 - 0f;
			return result;
		}
		return (ReactiveFloat)(object)new NullReferenceException();
	}

	public static ReactiveFloat operator *(ReactiveFloat a, ReactiveFloat b)
	{
		if ((object)a != null && (object)b != null)
		{
			float num = default;
			ReactiveFloat result = new ReactiveFloat(num);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveFloat)+10]");
			float num2 = 0f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveFloat)+10]");
			num = num2 * 0f;
			return result;
		}
		return (ReactiveFloat)(object)new NullReferenceException();
	}

	public static ReactiveFloat operator /(ReactiveFloat a, ReactiveFloat b)
	{
		if ((object)a != null && (object)b != null)
		{
			float num = default;
			ReactiveFloat result = new ReactiveFloat(num);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveFloat)+10]");
			float num2 = 0f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveFloat)+10]");
			num = num2 / 0f;
			return result;
		}
		return (ReactiveFloat)(object)new NullReferenceException();
	}

	public static bool operator >(ReactiveFloat a, ReactiveFloat b)
	{
		//IL_00ba: Expected I4, but got Obj
		//IL_0075: Expected Obj, but got I
		if ((object)a != null && (object)b != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveFloat)+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveFloat)+10]");
			bool flag = num < 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveFloat)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveFloat)+10]");
			object obj = num2 - 0;
			bool flag2 = obj == null;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator >=(ReactiveFloat a, ReactiveFloat b)
	{
		//IL_0076: Expected I4, but got Obj
		if ((object)a != null && (object)b != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveFloat)+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveFloat)+10]");
			bool flag = num < 0;
			return !flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator <(ReactiveFloat a, ReactiveFloat b)
	{
		//IL_00ba: Expected I4, but got Obj
		//IL_0075: Expected Obj, but got I
		if ((object)a != null && (object)b != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveFloat)+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveFloat)+10]");
			bool flag = num < 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveFloat)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveFloat)+10]");
			object obj = num2 - 0;
			bool flag2 = obj == null;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator <=(ReactiveFloat a, ReactiveFloat b)
	{
		//IL_0076: Expected I4, but got Obj
		if ((object)a != null && (object)b != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveFloat)+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveFloat)+10]");
			bool flag = num < 0;
			return !flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator ==(ReactiveFloat a, ReactiveFloat b)
	{
		if ((object)a != b)
		{
			if ((object)a != null && (object)b != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveFloat)+10]");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveFloat)+10]");
				bool flag = num == 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805FE1CCh\"");
				if (flag)
				{
					goto IL_0092;
				}
			}
			return false;
		}
		goto IL_0092;
		IL_0092:
		return true;
	}

	public static bool operator !=(ReactiveFloat a, ReactiveFloat b)
	{
		if ((object)a != b)
		{
			if ((object)a != null && (object)b != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveFloat)+10]");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveFloat)+10]");
				bool flag = num == 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805FE2BCh\"");
				if (flag)
				{
					goto IL_0092;
				}
			}
			return true;
		}
		goto IL_0092;
		IL_0092:
		return false;
	}

	public override bool Equals(object obj)
	{
		//IL_0013: Expected I, but got Obj
		//IL_001b: Expected I, but got Obj
		//IL_002b: Expected Obj, but got I
		//IL_0067: Expected Obj, but got I
		if (obj != null)
		{
			nint num = (nint)typeof(ReactiveFloat);
			nint num2 = (nint)obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rdx_v2 (Il2CppClass<GameScripts.Common.ReactiveFloat>)+128]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r8_v2 (Il2CppClass<System.Object>)+128]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rdx_v2 (Il2CppClass<GameScripts.Common.ReactiveFloat>)+128]");
			if (num3 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r8_v2 (Il2CppClass<System.Object>)+A8]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rax_v5+FFFFFFF8+v42 @ rax_v4*8]");
				if (0 == (nint)typeof(ReactiveFloat))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805FDFE6h\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveFloat)+10]");
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [obj @ rdx (System.Object)+10]");
					if (num4 == 0)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public override int GetHashCode()
	{
		float num = default;
		return num.GetHashCode();
	}

	public static implicit operator float(ReactiveFloat reactiveInt)
	{
		//IL_000d: Expected F4, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [reactiveInt @ rcx (GameScripts.Common.ReactiveFloat)+10]");
		return 0f;
	}

	public static ReactiveFloat operator ++(ReactiveFloat a)
	{
		if ((object)a != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveFloat)+10]");
			float num = 0f + 1f;
			a.Value = num;
			return a;
		}
		return (ReactiveFloat)(object)new NullReferenceException();
	}

	public static ReactiveFloat operator --(ReactiveFloat a)
	{
		if ((object)a != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveFloat)+10]");
			float num = 0f - 1f;
			a.Value = num;
			return a;
		}
		return (ReactiveFloat)(object)new NullReferenceException();
	}

	public override string ToString()
	{
		float num = default;
		return num.ToString();
	}
}
