using System;
using System.Reflection;
using Cpp2ILInjected;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

public static class ScreenSpaceAmbientOcclusionExtensions
{
	private static readonly FieldInfo SettingsField;

	private static readonly FieldInfo IntensityField;

	public static float GetIntensity(ScreenSpaceAmbientOcclusion occlusion)
	{
		//IL_0103: Expected I, but got Obj
		//IL_0127: Expected Obj, but got I
		//IL_013f: Expected Obj, but got I
		//IL_006c: Expected I, but got Obj
		//IL_0089: Expected I, but got Obj
		//IL_009f: Expected I, but got Obj
		//IL_00ce: Expected I, but got Obj
		//IL_00e6: Expected F4, but got Obj
		nint num = (nint)typeof(ScreenSpaceAmbientOcclusionExtensions);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rcx_v3 (Il2CppClass<GameScripts.Rendering.ScreenSpaceAmbientOcclusionExtensions>)+98]");
		object obj = 0;
		object obj2 = obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rax_v3+8]");
		object obj3 = 0;
		NullReferenceException ex = default;
		if (obj != null)
		{
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ r8_v3+2E8]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v58 @ r8_v3+2E0] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rax_v3+8]");
			if ((nint)0 != 0)
			{
				object obj5 = obj3;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v104 @ r8_v5+2E0] (should have been resolved before IL gen)");
				nint num3 = (nint)typeof(float);
				bool flag = ex == null;
				num2 = (nint)typeof(float);
				if (!flag)
				{
					nint num4 = (nint)ex;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rdx_v6 (Il2CppClass<System.NullReferenceException>)+40]");
					nint num5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r8_v7 (Il2CppClass<System.Single>)+40]");
					bool flag2 = num5 != 0;
					num2 = (nint)typeof(float);
					if (!flag2)
					{
						return (float)((Exception)ex)._className;
					}
					goto IL_0108;
				}
			}
		}
		ex = new NullReferenceException();
		goto IL_0108;
		IL_0108:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		float result = default;
		return result;
	}

	public static void SetIntensity(ScreenSpaceAmbientOcclusion occlusion, float intensity)
	{
		//IL_0051: Expected I, but got Obj
		//IL_0066: Expected Obj, but got I
		//IL_0020: Expected F4, but got Obj
		//IL_0042: Expected Obj, but got I
		nint num = (nint)typeof(ScreenSpaceAmbientOcclusionExtensions);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v3 (Il2CppClass<GameScripts.Rendering.ScreenSpaceAmbientOcclusionExtensions>)+98]");
		object obj = 0;
		object obj2 = obj;
		object obj3 = obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v61 @ r8_v2+2E0] (should have been resolved before IL gen)");
		object obj4 = default;
		object value = (float)obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v3+8]");
		object obj5 = default;
		((FieldInfo)0).SetValue(obj5, value);
	}

	static ScreenSpaceAmbientOcclusionExtensions()
	{
		//IL_0016: Expected VT, but got I
		//IL_0027: Expected I, but got Obj
		//IL_003f: Expected I, but got Obj
		//IL_004f: Expected Obj, but got I
		//IL_0065: Expected I, but got Obj
		//IL_0075: Expected Obj, but got I
		//IL_00b9: Expected I, but got Obj
		//IL_00c9: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183672FF8]");
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		nint num = (nint)typeFromHandle;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v58 @ r9_v2 (Il2CppClass<System.Type>)+6D0] (should have been resolved before IL gen)");
		nint num2 = (nint)typeof(ScreenSpaceAmbientOcclusionExtensions);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ rcx_v6 (Il2CppClass<GameScripts.Rendering.ScreenSpaceAmbientOcclusionExtensions>)+98]");
		object obj = 0;
		object obj2 = default;
		obj = obj2;
		nint num3 = (nint)typeof(ScreenSpaceAmbientOcclusionExtensions);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v8 (Il2CppClass<GameScripts.Rendering.ScreenSpaceAmbientOcclusionExtensions>)+98]");
		object obj3 = 0;
		object obj4 = obj3;
		object obj5 = obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v113 @ rdx_v6+250] (should have been resolved before IL gen)");
		object obj7 = default;
		object obj6 = obj7;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v139 @ r9_v4+6D0] (should have been resolved before IL gen)");
		nint num4 = (nint)typeof(ScreenSpaceAmbientOcclusionExtensions);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rcx_v12 (Il2CppClass<GameScripts.Rendering.ScreenSpaceAmbientOcclusionExtensions>)+98]");
		object obj8 = 0;
	}
}
