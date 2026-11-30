using System;
using Cpp2ILInjected;

namespace GameScripts.Common;

[Serializable]
public class ReactiveUlong : ReactiveProperty<ulong>
{
	public ReactiveUlong(ulong value)
		: base(value)
	{
	}

	public void Increment()
	{
		//IL_0016: Expected I8, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveUlong)+10]");
		ulong num = (ulong)(nint)((nuint)0u + (nuint)1u);
		Value = num;
	}

	public void Decrement()
	{
		//IL_003b: Expected I8, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveUlong)+10]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			ulong num = (ulong)(-1);
			Value = num;
		}
	}

	public static ReactiveUlong operator +(ReactiveUlong a, ReactiveUlong b)
	{
		//IL_004c: Expected I8, but got I
		if ((object)a != null && (object)b != null)
		{
			ulong num = default;
			ReactiveUlong result = new ReactiveUlong(num);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveUlong)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			num = (ulong)(num2 + 0);
			return result;
		}
		return (ReactiveUlong)(object)new NullReferenceException();
	}

	public static ReactiveUlong operator -(ReactiveUlong a, ReactiveUlong b)
	{
		//IL_004c: Expected I8, but got I
		if ((object)a != null && (object)b != null)
		{
			ulong num = default;
			ReactiveUlong result = new ReactiveUlong(num);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveUlong)+10]");
			num = (ulong)(num2 - 0);
			return result;
		}
		return (ReactiveUlong)(object)new NullReferenceException();
	}

	public static ReactiveUlong operator *(ReactiveUlong a, ReactiveUlong b)
	{
		//IL_004c: Expected I8, but got I
		if ((object)a != null && (object)b != null)
		{
			ulong num = default;
			ReactiveUlong result = new ReactiveUlong(num);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveUlong)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			num = (ulong)(num2 * 0);
			return result;
		}
		return (ReactiveUlong)(object)new NullReferenceException();
	}

	public static ReactiveUlong operator /(ReactiveUlong a, ReactiveUlong b)
	{
		//IL_004c: Expected I8, but got I
		if ((object)a != null && (object)b != null)
		{
			ulong num = default;
			ReactiveUlong result = new ReactiveUlong(num);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveUlong)+10]");
			num = (ulong)(num2 / 0);
			return result;
		}
		return (ReactiveUlong)(object)new NullReferenceException();
	}

	public static bool operator >(ReactiveUlong a, ReactiveUlong b)
	{
		//IL_00ba: Expected I4, but got Obj
		//IL_0075: Expected Obj, but got I
		if ((object)a != null && (object)b != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveUlong)+10]");
			bool flag = num < 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveUlong)+10]");
			object obj = num2 - 0;
			bool flag2 = obj == null;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator >=(ReactiveUlong a, ReactiveUlong b)
	{
		//IL_0076: Expected I4, but got Obj
		if ((object)a != null && (object)b != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveUlong)+10]");
			bool flag = num < 0;
			return !flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator <(ReactiveUlong a, ReactiveUlong b)
	{
		//IL_006b: Expected I4, but got Obj
		if ((object)a != null && (object)b != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveUlong)+10]");
			return num < 0;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator <=(ReactiveUlong a, ReactiveUlong b)
	{
		//IL_00a4: Expected I4, but got Obj
		//IL_0075: Expected Obj, but got I
		if ((object)a != null && (object)b != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveUlong)+10]");
			bool flag = num < 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveUlong)+10]");
			object obj = num2 - 0;
			bool flag2 = obj == null;
			return flag | flag2;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator ==(ReactiveUlong a, ReactiveUlong b)
	{
		//IL_0079: Expected I4, but got Obj
		//IL_0057: Expected Obj, but got I
		if ((object)a != null && (object)b != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveUlong)+10]");
			object obj = num - 0;
			return obj == null;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator !=(ReactiveUlong a, ReactiveUlong b)
	{
		//IL_0084: Expected I4, but got Obj
		//IL_0057: Expected Obj, but got I
		if ((object)a != null && (object)b != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveUlong)+10]");
			object obj = num - 0;
			bool flag = obj == null;
			return !flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public override bool Equals(object obj)
	{
		//IL_0013: Expected I, but got Obj
		//IL_001b: Expected I, but got Obj
		//IL_002b: Expected Obj, but got I
		//IL_0067: Expected Obj, but got I
		//IL_00b1: Expected Obj, but got I
		if (obj != null)
		{
			nint num = (nint)typeof(ReactiveUlong);
			nint num2 = (nint)obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rdx_v2 (Il2CppClass<GameScripts.Common.ReactiveUlong>)+128]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r8_v2 (Il2CppClass<System.Object>)+128]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rdx_v2 (Il2CppClass<GameScripts.Common.ReactiveUlong>)+128]");
			if (num3 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r8_v2 (Il2CppClass<System.Object>)+A8]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v5+FFFFFFF8+v42 @ rax_v4*8]");
				if (0 == (nint)typeof(ReactiveUlong))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveUlong)+10]");
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [obj @ rdx (System.Object)+10]");
					object obj4 = num4 - 0;
					return obj4 == null;
				}
			}
		}
		return false;
	}

	public override int GetHashCode()
	{
		ulong num = default;
		return num.GetHashCode();
	}

	public static implicit operator ulong(ReactiveUlong reactiveUlong)
	{
		//IL_0038: Expected I8, but got Obj
		//IL_002a: Expected I8, but got I
		if ((object)reactiveUlong != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [reactiveUlong @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			return 0uL;
		}
		NullReferenceException ex = new NullReferenceException();
		return (ulong)(long)ex;
	}

	public static ReactiveUlong operator ++(ReactiveUlong a)
	{
		//IL_0033: Expected I8, but got I
		if ((object)a != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			ulong num = (ulong)(nint)((nuint)0u + (nuint)1u);
			a.Value = num;
			return a;
		}
		return (ReactiveUlong)(object)new NullReferenceException();
	}

	public static ReactiveUlong operator --(ReactiveUlong a)
	{
		//IL_0058: Expected I8, but got I
		if ((object)a != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveUlong)+10]");
				ulong num = (ulong)(-1);
				a.Value = num;
			}
			return a;
		}
		return (ReactiveUlong)(object)new NullReferenceException();
	}
}
