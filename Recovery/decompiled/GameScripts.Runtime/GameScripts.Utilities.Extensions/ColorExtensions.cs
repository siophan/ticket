using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class ColorExtensions
{
	public static readonly Color Gold;

	public static readonly Color Orange;

	public static readonly Color Crimson;

	public unsafe static Color SetA(Color color, float alpha)
	{
		//IL_0008: Expected native int or pointer, but got VT
		Color color2 = default;
		float r = default;
		((Color*)(nint)color2)->r = r;
		return color2;
	}

	public static bool AreColorsMatch(Color a, Color b, float tolerance)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_0036: Invalid comparison between F4 and Obj
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_0080: Invalid comparison between F4 and Obj
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_00ca: Invalid comparison between F4 and Obj
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_0114: Invalid comparison between F4 and Obj
		float num = a.r - b.r;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj = num & 0;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)tolerance) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
		{
			float num2 = a.g - b.g;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj2 = num2 & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)tolerance) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
			{
				float num3 = a.b - b.b;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj3 = num3 & 0;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)tolerance) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
				{
					float num4 = a.a - b.a;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj4 = num4 & 0;
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)tolerance) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
					return !flag;
				}
			}
		}
		return false;
	}

	public static bool AreColorsMatch(Color32 a, Color32 b)
	{
		//IL_002d: Expected Obj, but got VT
		//IL_003b: Expected Obj, but got VT
		//IL_0068: Expected Obj, but got VT
		//IL_0076: Expected Obj, but got VT
		//IL_00a3: Expected Obj, but got VT
		//IL_00b1: Expected Obj, but got VT
		if (a == b)
		{
			object obj = a >> 8;
			object obj2 = b >> 8;
			if (obj == obj2)
			{
				object obj3 = a >> 16;
				object obj4 = b >> 16;
				if (obj3 == obj4)
				{
					object obj5 = a >> 24;
					object obj6 = b >> 24;
					object obj7 = obj5 - obj6;
					return obj7 == null;
				}
			}
		}
		return false;
	}

	public unsafe static Color MultiplyBrightnessValue(Color color, float vMultiplier = 0.5f)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Ref, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Ref, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Ref, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected VT, but got Unknown
		//IL_00ae: Expected native int or pointer, but got VT
		object obj = default;
		ref float v = ref *(float*)(obj + 24);
		ref float s = ref *(float*)(obj + 8);
		ref float h = ref *(float*)(obj + 16);
		_ = color.r;
		Color rgbColor = (Color)(obj - 40);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		Color.RGBToHSV(rgbColor, out h, out s, out v);
		object obj2 = default;
		float v2 = (float)obj2 * vMultiplier;
		Color color2 = default;
		float h2 = default;
		float s2 = default;
		bool hdr = default;
		((Color*)(nint)color2)->r = Color.HSVToRGB(h2, s2, v2, hdr).r;
		return color2;
	}

	public static string ToHex(Color color)
	{
		//IL_018f: Invalid comparison between I4 and F4
		//IL_003f: Expected VT, but got Obj
		//IL_01d3: Invalid comparison between I4 and F4
		//IL_004d: Expected F4, but got I4
		//IL_0217: Invalid comparison between I4 and F4
		//IL_009b: Expected F4, but got I4
		//IL_025b: Invalid comparison between I4 and F4
		//IL_026a: Expected F4, but got I4
		//IL_00df: Expected F4, but got I4
		//IL_029b: Expected I4, but got Obj
		//IL_02a8: Expected I4, but got Obj
		//IL_0159: Expected I4, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183928F5B]");
		bool flag = (nint)0 != 0;
		Color color2 = color;
		if (!flag)
		{
			_ = 1;
			color2 = (Color)"#{0:X2}{1:X2}{2:X2}";
		}
		float num;
		if (0f > color.r)
		{
			num = 0f;
		}
		else
		{
			bool flag2 = !(1f > color.r);
			num = 1f;
			if (!flag2)
			{
				num = color.r;
			}
		}
		float num2 = num * 255f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si edi,xmm0\"");
		float num3 = default;
		float num4;
		if (0f > num3)
		{
			num4 = 0f;
		}
		else
		{
			bool flag3 = !(1f > num3);
			num4 = 1f;
			if (!flag3)
			{
				num4 = num3;
			}
		}
		float num5 = num4 * 255f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si ebx,xmm0\"");
		float num6;
		if (0f > num3)
		{
			num6 = 0f;
		}
		else
		{
			bool flag4 = !(1f > num3);
			num6 = 1f;
			if (!flag4)
			{
				num6 = num3;
			}
		}
		float num7 = num6 * 255f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si esi,xmm0\"");
		bool flag5 = 0f > num3;
		float num8 = 0f;
		if (!flag5)
		{
			bool flag6 = !(1f > num3);
			num8 = 1f;
			if (!flag6)
			{
				num8 = num3;
			}
		}
		float num9 = num8 * 255f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
		object obj = default;
		object arg = (byte)(int)obj;
		object obj2 = default;
		object arg2 = (byte)(int)obj2;
		object obj3 = default;
		object arg3 = (byte)(int)obj3;
		return $"#{arg:X2}{arg2:X2}{arg3:X2}";
	}

	public unsafe static Color SaturateToMaxValue(Color color)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Ref, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Ref, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Ref, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected VT, but got Unknown
		//IL_009b: Expected native int or pointer, but got VT
		_ = 0;
		object obj = default;
		ref float v = ref *(float*)(obj + 8);
		_ = 0;
		ref float s = ref *(float*)(obj + 16);
		_ = color.r;
		ref float h = ref *(float*)(obj + 32);
		_ = 0;
		Color rgbColor = (Color)(obj - 24);
		_ = 0;
		Color.RGBToHSV(rgbColor, out h, out s, out v);
		Color color2 = default;
		float h2 = default;
		float s2 = default;
		bool hdr = default;
		((Color*)(nint)color2)->r = Color.HSVToRGB(h2, s2, 1f, hdr).r;
		return color2;
	}

	static ColorExtensions()
	{
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		//IL_0033: Expected Obj, but got I
		//IL_0041: Expected I, but got Obj
		//IL_0051: Expected Obj, but got I
		//IL_006c: Expected I, but got Obj
		//IL_007c: Expected Obj, but got I
		nint num = (nint)typeof(ColorExtensions);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v24 @ rax_v2 (Il2CppClass<GameScripts.Utilities.Extensions.ColorExtensions>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F535F0]");
		obj = 0;
		nint num2 = (nint)typeof(ColorExtensions);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v28 @ rax_v3 (Il2CppClass<GameScripts.Utilities.Extensions.ColorExtensions>)+98]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F535E0]");
		_ = 0;
		nint num3 = (nint)typeof(ColorExtensions);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rax_v4 (Il2CppClass<GameScripts.Utilities.Extensions.ColorExtensions>)+98]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53620]");
		_ = 0;
	}
}
