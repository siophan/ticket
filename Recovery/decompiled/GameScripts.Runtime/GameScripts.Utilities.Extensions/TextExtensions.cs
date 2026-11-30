using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.Utilities.Extensions;

public static class TextExtensions
{
	private static readonly string[] BigNumberSuffixes;

	private static IFormatProvider Language
	{
		get
		{
			//IL_005a: Expected I, but got Obj
			//IL_006a: Expected Obj, but got I
			//IL_007a: Expected Obj, but got I
			Locale selectedLocale = LocalizationSettings.SelectedLocale;
			if (selectedLocale != null)
			{
				Locale selectedLocale2 = LocalizationSettings.SelectedLocale;
				if ((object)selectedLocale2 == null)
				{
					return (IFormatProvider)new NullReferenceException();
				}
				nint num = (nint)selectedLocale2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rdx_v2 (Il2CppClass<UnityEngine.Localization.Locale>)+1D0]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rdx_v2 (Il2CppClass<UnityEngine.Localization.Locale>)+1D8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v88 @ r8_v2 (should have been resolved before IL gen)");
			}
			return CultureInfo.InvariantCulture;
		}
	}

	public static string GetNumberWithAbbreviation(float value)
	{
		//IL_003c: Expected Obj, but got I4
		//IL_0045: Expected Obj, but got I4
		//IL_0155: Invalid comparison between F4 and I4
		//IL_01f4: Expected F4, but got Obj
		//IL_0218: Expected I, but got Obj
		//IL_005c: Expected Obj, but got I4
		//IL_0065: Expected Obj, but got I4
		//IL_0073: Expected I, but got Obj
		//IL_031f: Expected Obj, but got I
		//IL_017f: Expected I4, but got Obj
		//IL_01a3: Expected I, but got Obj
		//IL_0234: Expected I, but got Obj
		//IL_0302: Expected Obj, but got I
		//IL_02b7: Expected Obj, but got I
		//IL_01d4: Expected Obj, but got I
		//IL_01bf: Expected I, but got Obj
		//IL_009b: Expected Obj, but got I
		//IL_0270: Expected Obj, but got I
		//IL_02cd: Expected Obj, but got I4
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected Obj, but got Unknown
		float num = value;
		float num2 = default;
		if (value < 10000f)
		{
			return num2.ToString("0");
		}
		bool flag = value < 1000f;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = 0;
			object obj4 = 0;
			nint num3 = (nint)typeof(TextExtensions);
			float num4 = value;
			bool flag3;
			do
			{
				if (obj4 == null)
				{
					obj4 = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v256 @ rcx_v21 (Il2CppClass<GameScripts.Utilities.Extensions.TextExtensions>)+98]");
				object obj5 = 0;
				object obj6 = obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v270 @ rax_v30+18]");
				object obj7 = -1;
				bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7);
				obj = obj3;
				obj2 = obj4;
				IntPtr intPtr = num3;
				num = num4;
				if (flag2)
				{
					break;
				}
				num = num4 / 1000f;
				obj = obj3 + 1;
				flag3 = !(num < 1000f);
				obj2 = obj4;
				intPtr = num3;
				obj3 = obj;
				num4 = num;
			}
			while (flag3);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BF1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp near ptr 00000001805ADB4Ch\"");
		object obj9 = default;
		object arg;
		object arg2;
		string format;
		if (num == 0f)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm6\"");
			object obj8 = (int)obj9;
			bool flag4 = obj2 != null;
			nint num5 = (nint)typeof(TextExtensions);
			if (!flag4)
			{
				num5 = (nint)typeof(TextExtensions);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v370 @ rax_v23 (Il2CppClass<GameScripts.Utilities.Extensions.TextExtensions>)+98]");
			object obj10 = 0;
			object obj11 = obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v386 @ rcx_v15+20+v76 @ rdi_v5*8]");
			arg = 0;
			arg2 = obj8;
			format = "{0}{1}";
		}
		else
		{
			object obj12 = (float)obj9;
			bool flag5 = obj2 != null;
			nint num6 = (nint)typeof(TextExtensions);
			if (!flag5)
			{
				num6 = (nint)typeof(TextExtensions);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v408 @ rax_v16 (Il2CppClass<GameScripts.Utilities.Extensions.TextExtensions>)+98]");
			object obj13 = 0;
			object obj14 = obj13;
			object obj15 = obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v424 @ rcx_v10+18]");
			if ((nint)obj15 >= 0)
			{
				return (string)(object)new IndexOutOfRangeException();
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v424 @ rcx_v10+20+v76 @ rdi_v5*8]");
			arg = 0;
			arg2 = obj12;
			format = "{0:0.#}{1}";
		}
		return string.Format(format, arg2, arg);
	}

	public static string GetNumberWithAbbreviation(ulong value)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 39 Invalid \"Jump target not found in method: 0x1805ADC30\"");
		string result = default;
		return result;
	}

	public static string GetNumberWithAbbreviation(ulong value, ulong abbreviateFrom)
	{
		//IL_007c: Expected F8, but got I4
		//IL_0085: Expected Obj, but got I4
		//IL_008e: Expected F8, but got I4
		//IL_0097: Expected Obj, but got I4
		//IL_00a5: Expected I, but got Obj
		//IL_00ae: Expected Obj, but got I4
		//IL_01c0: Expected I, but got Obj
		//IL_01d0: Expected Obj, but got I
		//IL_026e: Expected Obj, but got I
		//IL_00d7: Expected Obj, but got I
		//IL_0284: Expected Obj, but got I4
		//IL_0219: Expected Obj, but got I
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		//IL_013a: Expected F8, but got I4
		//IL_0143: Expected F8, but got I4
		if ((long)value >= 0L)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,r8\"");
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rdx\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,xmm0\"");
		}
		if ((long)value < (long)abbreviateFrom)
		{
			IFormatProvider language = Language;
			ulong num = default;
			return num.ToString("0", language);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm6\"");
		bool flag = (long)value < (long)abbreviateFrom;
		double num2 = 0.0;
		object obj = 0;
		num2 = 0.0;
		object obj2 = 0;
		nint num3 = (nint)typeof(TextExtensions);
		object obj3 = 0;
		object obj7;
		if (!flag)
		{
			bool flag3;
			do
			{
				if (obj3 == null)
				{
					obj3 = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ rdx_v6 (Il2CppClass<GameScripts.Utilities.Extensions.TextExtensions>)+98]");
				object obj4 = 0;
				object obj5 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ rcx_v7+18]");
				object obj6 = -1;
				bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
				obj = obj2;
				if (flag2)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"divsd xmm0,xmm6\"");
				obj = obj2 + 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm6\"");
				flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
				num2 = 0.0;
				num2 = 0.0;
				obj2 = obj;
			}
			while (flag3);
			bool flag4 = obj3 != null;
			obj7 = obj;
			if (flag4)
			{
				goto IL_018e;
			}
		}
		obj7 = obj;
		goto IL_018e;
		IL_018e:
		IFormatProvider language2 = Language;
		string text = num2.ToString("0.#", language2);
		nint num4 = (nint)typeof(TextExtensions);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v345 @ rcx_v16 (Il2CppClass<GameScripts.Utilities.Extensions.TextExtensions>)+98]");
		object obj8 = 0;
		object obj9 = obj8;
		object obj10 = obj7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ rcx_v17+18]");
		if ((nint)obj10 < 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ rcx_v17+20+v186 @ rbx_v7*8]");
			return text + (string)0;
		}
		return (string)(object)new IndexOutOfRangeException();
	}

	public static string RoundToOneDigit(float value)
	{
		//IL_0093: Invalid comparison between F4 and I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183928FD1]");
		bool flag = (nint)0 != 0;
		float num = value;
		if (!flag)
		{
			_ = 1;
			num = value;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BF1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805AE00Ch\"");
		if (num == 0f)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm6\"");
			int num2 = default;
			return num2.ToString();
		}
		float num3 = default;
		return num3.ToString("F1");
	}

	public static string ReplaceColorTagsWithColor(string text, Color color)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182ADC760");
		string text2 = default;
		string replacement = "<color=#" + text2 + ">";
		return Regex.Replace(text, "<color(?!#)[^>]*?>", replacement);
	}

	public static string RemoveWhitespace(string input)
	{
		//IL_000e: Expected I, but got Obj
		//IL_001e: Expected Obj, but got I
		//IL_004c: Expected Obj, but got I4
		//IL_00ab: Expected Obj, but got I4
		//IL_00ef: Expected Obj, but got I4
		nint num = (nint)typeof(string);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rax_v1 (Il2CppClass<System.String>)+98]");
		object obj = 0;
		string text = (string)obj;
		if (input != null)
		{
			object obj2 = 0;
			char c = '\0';
			int num2 = 0;
			string text3 = default;
			for (int num3 = 0; num3 < input._stringLength; num3 = num2)
			{
				char c2 = input.get_Chars(num2);
				if (obj2 == null)
				{
					obj2 = 1;
				}
				if (!char.IsWhiteSpace(c2))
				{
					char c3 = input.get_Chars(num2);
					if (obj2 == null)
					{
						obj2 = 1;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181C1D6C0");
					string text2 = text + text3;
					text = text2;
				}
				num2++;
			}
			return text;
		}
		return (string)(object)new NullReferenceException();
	}

	public static string ToSnakeCase(string input)
	{
		//IL_0039: Expected Obj, but got I4
		//IL_0190: Expected I, but got Obj
		//IL_01a0: Expected Obj, but got I
		//IL_01b0: Expected Obj, but got I
		//IL_00aa: Expected Obj, but got I4
		//IL_015e: Expected Obj, but got I4
		//IL_0131: Expected Obj, but got I4
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = input == null;
		int num = 0;
		int num2 = 0;
		object obj = 0;
		if (!flag)
		{
			while (true)
			{
				if (num2 < input._stringLength)
				{
					char c = input.get_Chars(num);
					if (obj == null)
					{
						obj = 1;
					}
					bool flag2 = char.IsUpper(c);
					bool flag3 = !flag2;
					char value = c;
					if (!flag3)
					{
						if (num > 0)
						{
							if (stringBuilder == null)
							{
								break;
							}
							StringBuilder stringBuilder2 = stringBuilder.Append('_');
						}
						if (obj == null)
						{
							obj = 1;
						}
						char c2 = char.ToLower(c);
						value = c2;
					}
					if (stringBuilder == null)
					{
						break;
					}
					StringBuilder stringBuilder3 = stringBuilder.Append(value);
					num++;
					object obj2 = 0;
					num2 = num;
					continue;
				}
				if (stringBuilder != null)
				{
					nint num3 = (nint)stringBuilder;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v4 (Il2CppClass<System.Text.StringBuilder>)+160]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v4 (Il2CppClass<System.Text.StringBuilder>)+168]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v151 @ rax_v7 (should have been resolved before IL gen)");
				}
				break;
			}
		}
		return (string)(object)new NullReferenceException();
	}

	static TextExtensions()
	{
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		nint num = (nint)typeof(TextExtensions);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ rax_v13 (Il2CppClass<GameScripts.Utilities.Extensions.TextExtensions>)+98]");
		object obj = 0;
		obj = new string[7] { "", "K", "M", "B", "T", "P", "E" };
	}
}
