using System;
using Cpp2ILInjected;

namespace GameScripts.Common;

[Serializable]
public class ReactiveInt : ReactiveProperty<int>
{
	public ReactiveInt(int value)
		: base(value)
	{
	}

	public static ReactiveInt operator +(ReactiveInt a, ReactiveInt b)
	{
		if ((object)a != null && (object)b != null)
		{
			int num = default;
			ReactiveInt result = new ReactiveInt(num);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveInt)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			num = (int)(num2 + 0);
			return result;
		}
		return (ReactiveInt)(object)new NullReferenceException();
	}

	public static ReactiveInt operator -(ReactiveInt a, ReactiveInt b)
	{
		if ((object)a != null && (object)b != null)
		{
			int num = default;
			ReactiveInt result = new ReactiveInt(num);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveInt)+10]");
			num = (int)(num2 - 0);
			return result;
		}
		return (ReactiveInt)(object)new NullReferenceException();
	}

	public static ReactiveInt operator *(ReactiveInt a, ReactiveInt b)
	{
		if ((object)a != null && (object)b != null)
		{
			int num = default;
			ReactiveInt result = new ReactiveInt(num);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveInt)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			num = (int)(num2 * 0);
			return result;
		}
		return (ReactiveInt)(object)new NullReferenceException();
	}

	public static ReactiveInt operator /(ReactiveInt a, ReactiveInt b)
	{
		if ((object)a != null && (object)b != null)
		{
			int num = default;
			ReactiveInt result = new ReactiveInt(num);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveInt)+10]");
			num = (int)(num2 / 0);
			return result;
		}
		return (ReactiveInt)(object)new NullReferenceException();
	}

	public static bool operator >(ReactiveInt a, ReactiveInt b)
	{
		//IL_00fc: Expected I4, but got Obj
		//IL_0057: Expected Obj, but got I
		//IL_0074: Expected Obj, but got I
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		if ((object)a != null && (object)b != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveInt)+10]");
			object obj = num - 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveInt)+10]");
			object obj2 = num2 ^ 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			object obj3 = 0 ^ obj;
			object obj4 = obj2 & obj3;
			bool flag = (nint)obj4 < 0;
			bool flag2 = (nint)obj < 0;
			bool flag3 = obj == null;
			bool flag4 = flag2 == flag;
			bool flag5 = !flag3;
			return flag5 & flag4;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator >=(ReactiveInt a, ReactiveInt b)
	{
		//IL_00d5: Expected I4, but got Obj
		//IL_0057: Expected Obj, but got I
		//IL_0074: Expected Obj, but got I
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		if ((object)a != null && (object)b != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveInt)+10]");
			object obj = num - 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveInt)+10]");
			object obj2 = num2 ^ 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			object obj3 = 0 ^ obj;
			object obj4 = obj2 & obj3;
			bool flag = (nint)obj4 < 0;
			bool flag2 = (nint)obj < 0;
			return flag2 == flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator <(ReactiveInt a, ReactiveInt b)
	{
		//IL_00d8: Expected I4, but got Obj
		//IL_0057: Expected Obj, but got I
		//IL_0074: Expected Obj, but got I
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		if ((object)a != null && (object)b != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveInt)+10]");
			object obj = num - 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveInt)+10]");
			object obj2 = num2 ^ 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			object obj3 = 0 ^ obj;
			object obj4 = obj2 & obj3;
			bool flag = (nint)obj4 < 0;
			bool flag2 = (nint)obj < 0;
			return flag2 != flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator <=(ReactiveInt a, ReactiveInt b)
	{
		//IL_00f4: Expected I4, but got Obj
		//IL_0057: Expected Obj, but got I
		//IL_0074: Expected Obj, but got I
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		if ((object)a != null && (object)b != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveInt)+10]");
			object obj = num - 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveInt)+10]");
			object obj2 = num2 ^ 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			object obj3 = 0 ^ obj;
			object obj4 = obj2 & obj3;
			bool flag = (nint)obj4 < 0;
			bool flag2 = (nint)obj < 0;
			bool flag3 = obj == null;
			bool flag4 = flag2 != flag;
			return flag4 | flag3;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator ==(ReactiveInt a, ReactiveInt b)
	{
		//IL_0073: Expected Obj, but got I
		if ((object)a != b)
		{
			if ((object)a != null && (object)b != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveInt)+10]");
				object obj = num - 0;
				return obj == null;
			}
			return false;
		}
		return true;
	}

	public static bool operator !=(ReactiveInt a, ReactiveInt b)
	{
		//IL_0073: Expected Obj, but got I
		if ((object)a != b)
		{
			if ((object)a != null && (object)b != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [b @ rdx (GameScripts.Common.ReactiveInt)+10]");
				object obj = num - 0;
				bool flag = obj == null;
				return !flag;
			}
			return true;
		}
		return false;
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
			nint num = (nint)typeof(ReactiveInt);
			nint num2 = (nint)obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rdx_v2 (Il2CppClass<GameScripts.Common.ReactiveInt>)+128]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r8_v2 (Il2CppClass<System.Object>)+128]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rdx_v2 (Il2CppClass<GameScripts.Common.ReactiveInt>)+128]");
			if (num3 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r8_v2 (Il2CppClass<System.Object>)+A8]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v5+FFFFFFF8+v42 @ rax_v4*8]");
				if (0 == (nint)typeof(ReactiveInt))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ReactiveInt)+10]");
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
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180459480");
		int result = default;
		return result;
	}

	public static implicit operator int(ReactiveInt reactiveInt)
	{
		//IL_0038: Expected I4, but got Obj
		if ((object)reactiveInt != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [reactiveInt @ rcx (GameScripts.Common.ReactiveInt)+10]");
			return 0;
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	public static ReactiveInt operator ++(ReactiveInt a)
	{
		if ((object)a != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			int num = (int)((nint)0 + (nint)1);
			a.Value = num;
			return a;
		}
		return (ReactiveInt)(object)new NullReferenceException();
	}

	public static ReactiveInt operator --(ReactiveInt a)
	{
		if ((object)a != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [a @ rcx (GameScripts.Common.ReactiveInt)+10]");
			int num = (int)(-1);
			a.Value = num;
			return a;
		}
		return (ReactiveInt)(object)new NullReferenceException();
	}

	public override string ToString()
	{
		int num = default;
		return num.ToString();
	}
}
