using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class SerializationExtensions
{
	public static byte[] ObjectToByteArray(object obj)
	{
		//IL_0049: Expected I, but got Obj
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		MemoryStream memoryStream = new MemoryStream();
		memoryStream._002Ector();
		if (binaryFormatter != null)
		{
			Stream stream = default;
			binaryFormatter.Serialize(stream, obj);
			nint num = (nint)stream;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v96 @ rdx_v5 (Il2CppClass<System.IO.Stream>)+3D0] (should have been resolved before IL gen)");
			if (stream != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			byte[] result = default;
			return result;
		}
		throw new NullReferenceException();
	}

	public static object ByteArrayToObject(byte[] arrBytes)
	{
		MemoryStream memoryStream = new MemoryStream(arrBytes);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter._002Ector();
		if (binaryFormatter != null)
		{
			Stream stream = default;
			object result = binaryFormatter.Deserialize(stream);
			if (stream != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return result;
		}
		throw new NullReferenceException();
	}

	public static string ToJson(object obj)
	{
		return JsonUtility.ToJson(obj);
	}

	public unsafe static T FromJson<T>(string json)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_006e: Expected Obj, but got I
		//IL_007e: Expected Obj, but got I
		//IL_0094: Expected Obj, but got I
		//IL_00d5: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r8 (System.String)+38]");
		bool flag = (nint)0 != 0;
		string text = json;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			string text2 = default;
			text = text2;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r8 (System.String)+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rax_v2+8]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ r9_v1+F4]");
		object obj5 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ r9_v1+F4]");
		if ((nint)obj5 <= 0)
		{
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		obj = json;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r8 (System.String)+38]");
		object obj6 = 0;
		object obj7 = obj6;
		_ = ref obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v65 @ rdx_v1+10] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		T result = default;
		return result;
	}

	public unsafe static T FromJson<T>(string json, T defaultObj)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0054: Expected Obj, but got I
		//IL_0072: Expected Obj, but got I
		//IL_027a: Expected Obj, but got I
		//IL_00a1: Expected Obj, but got I
		//IL_02be: Expected Obj, but got I
		//IL_01fd: Expected Obj, but got I
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected Obj, but got Unknown
		//IL_0248: Expected Obj, but got I
		//IL_032a: Expected VT, but got Ref
		//IL_00bf: Expected Obj, but got I
		//IL_00ff: Expected Obj, but got I
		//IL_015b: Expected Obj, but got I
		//IL_0180: Expected Obj, but got I
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected Obj, but got Unknown
		//IL_01c3: Expected Obj, but got Ref
		//IL_01d3: Expected Obj, but got I
		//IL_012e: Expected Obj, but got Ref
		//IL_0136: Expected VT, but got Ref
		//IL_0146: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ r9_v2+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ r9_v2+38]");
		object obj3 = 0;
		object obj4 = obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v1+F4]");
		object obj5 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v1+F4]");
		bool flag = default;
		if ((nint)obj5 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v1+F4]");
			object obj6 = (nint)0 + (nint)15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v1+F4]");
			if ((nint)obj6 <= 0)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			_ = ref obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v1+F4]");
			object obj7 = (nint)0 + (nint)15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v1+F4]");
			if ((nint)obj7 <= 0)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
			flag = string.IsNullOrEmpty(json);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ r9_v2+38]");
		object obj8 = 0;
		bool flag2;
		bool flag3;
		T val;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rcx_v5+8]");
			object obj9 = 0;
			obj = json;
			_ = ref obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v133 @ rdx_v8+10] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ r9_v2+38]");
			object obj10 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803206D0");
			object obj11 = default;
			object obj12;
			object obj13;
			if (obj11 != null)
			{
				obj12 = (object)(&obj2);
				val = (T)(&obj2);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v1+F4]");
				obj13 = 0;
				goto IL_0303;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ r9_v2+38]");
			object obj14 = 0;
			object obj15 = obj14;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ rcx_v15+28]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ rcx_v15+28]");
			object obj16 = num ^ 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ rcx_v15+28]");
			object obj17 = 0 & obj16;
			flag2 = (nint)obj17 < 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ rcx_v15+28]");
			flag3 = (nint)0 < (nint)0;
			obj12 = (object)(&obj2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v1+F4]");
			obj13 = 0;
		}
		else
		{
			object obj18 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ rax_v22+28]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ rax_v22+28]");
			object obj19 = num2 ^ 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ rax_v22+28]");
			object obj20 = 0 & obj19;
			flag2 = (nint)obj20 < 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ rax_v22+28]");
			flag3 = (nint)0 < (nint)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v1+F4]");
			object obj13 = 0;
		}
		val = (T)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 88));
		if (flag3 != flag2)
		{
			val = defaultObj;
		}
		goto IL_0303;
		IL_0303:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		T result = default;
		return result;
	}
}
