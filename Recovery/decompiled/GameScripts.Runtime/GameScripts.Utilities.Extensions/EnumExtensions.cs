using System;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class EnumExtensions
{
	public static T GetRandomValue<T>() where T : Enum
	{
		//IL_0047: Expected Obj, but got I
		//IL_0057: Expected Obj, but got I
		//IL_0065: Expected VT, but got Obj
		//IL_00e0: Expected Obj, but got I4
		//IL_00fe: Expected Obj, but got I
		//IL_0106: Expected I, but got Obj
		//IL_0116: Expected Obj, but got I
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rdx+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rdx+38]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v2+8]");
		object obj2 = 0;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj);
		Array values = Enum.GetValues(typeFromHandle);
		NullReferenceException ex;
		if (values != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rax_v6 (System.Array)+18]");
			int index = UnityEngine.Random.Range(0, 0);
			object value = values.GetValue(index);
			bool flag = value == null;
			obj2 = 0;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rdx+38]");
				object obj3 = 0;
				nint num = (nint)value;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rcx_v11+8]");
				obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ rdx_v8 (Il2CppClass<System.Object>)+40]");
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v119 @ r8_v2+40]");
				bool flag2 = num2 != 0;
				ex = (NullReferenceException)value;
				if (!flag2)
				{
					object obj4 = value + 16;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
					T result = default;
					return result;
				}
				goto IL_0179;
			}
		}
		ex = new NullReferenceException();
		goto IL_0179;
		IL_0179:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		T result2 = default;
		return result2;
	}

	public static T[] GetValues<T>() where T : Enum
	{
		//IL_0011: Expected VT, but got I
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		Array values = Enum.GetValues(typeFromHandle);
		bool flag = values != null;
		T[] array = (T[])values;
		if (flag)
		{
			bool flag2 = (object)values.GetType() != null;
			array = null;
			if (!flag2)
			{
				array = (T[])values;
			}
			if (array == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				T[] result = default;
				return result;
			}
		}
		return array;
	}
}
