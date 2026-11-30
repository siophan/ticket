using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client;

public static class CubequadAnalyticsEnvironment
{
	public unsafe static Dictionary<string, object> Collect()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_005b: Expected Obj, but got Ref
		//IL_0069: Expected I4, but got Obj
		//IL_009b: Expected Obj, but got Ref
		//IL_00a9: Expected I4, but got Obj
		//IL_0120: Expected Obj, but got Ref
		//IL_012e: Expected I4, but got Obj
		//IL_016b: Expected Obj, but got Ref
		//IL_01b6: Expected Obj, but got Ref
		//IL_01c4: Expected I4, but got Obj
		//IL_01f6: Expected Obj, but got Ref
		//IL_0204: Expected I4, but got Obj
		//IL_027a: Expected Obj, but got Ref
		//IL_0288: Expected F8, but got Obj
		//IL_02ca: Expected Obj, but got Ref
		//IL_0373: Expected Obj, but got Ref
		//IL_0458: Expected Obj, but got Ref
		//IL_0466: Expected I4, but got Obj
		object obj2 = default;
		object obj = (object)(&obj2);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		string operatingSystem = SystemInfo.operatingSystem;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"os", (System.__Canon)(object)operatingSystem);
		string processorType = SystemInfo.processorType;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"cpu", (System.__Canon)(object)processorType);
		int processorCount = SystemInfo.processorCount;
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 119));
		System.__Canon value = (System.__Canon)(object)(int)obj3;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"cores", value);
		int systemMemorySize = SystemInfo.systemMemorySize;
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 127));
		System.__Canon value2 = (System.__Canon)(object)(int)obj4;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"ramMb", value2);
		string graphicsDeviceName = SystemInfo.graphicsDeviceName;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"gpu", (System.__Canon)(object)graphicsDeviceName);
		string graphicsDeviceVendor = SystemInfo.graphicsDeviceVendor;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"gpuVendor", (System.__Canon)(object)graphicsDeviceVendor);
		int graphicsMemorySize = SystemInfo.graphicsMemorySize;
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 57));
		System.__Canon value3 = (System.__Canon)(object)(int)obj5;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"gpuMemMb", value3);
		GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
		_ = typeof(GraphicsDeviceType);
		Enum obj6 = (Enum)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 17));
		_ = -1;
		string value4 = obj6.ToString();
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"gfxApi", (System.__Canon)(object)value4);
		int width = Screen.width;
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 53));
		System.__Canon value5 = (System.__Canon)(object)(int)obj7;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"screenW", value5);
		int height = Screen.height;
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 49));
		System.__Canon value6 = (System.__Canon)(object)(int)obj8;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"screenH", value6);
		_ = Screen.currentResolution.m_Width;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm6,rcx\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm1,rax\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"divsd xmm6,xmm1\"");
		double num = Math.Round(0.0);
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 41));
		System.__Canon value7 = (System.__Canon)(object)(double)obj9;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"refreshHz", value7);
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		_ = typeof(FullScreenMode);
		Enum obj10 = (Enum)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 7));
		_ = -1;
		string value8 = obj10.ToString();
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"windowMode", (System.__Canon)(object)value8);
		string[] names = QualitySettings.names;
		int qualityLevel = QualitySettings.GetQualityLevel();
		if (qualityLevel < names.Length)
		{
			((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"quality", (System.__Canon)(object)names[qualityLevel]);
			SystemLanguage systemLanguage = Application.systemLanguage;
			_ = typeof(SystemLanguage);
			Enum obj11 = (Enum)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 31));
			_ = -1;
			string value9 = obj11.ToString();
			((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"language", (System.__Canon)(object)value9);
			string value10 = RegionCountry();
			((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"country", (System.__Canon)(object)value10);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929920]");
			if ((nint)0 == 0)
			{
				_ = 1;
			}
			string environmentVariable = Environment.GetEnvironmentVariable("SteamDeck");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
			object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 111));
			System.__Canon value11 = (System.__Canon)(object)((byte)(int)obj12 != 0);
			((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"steamDeck", value11);
			return dictionary;
		}
		return (Dictionary<string, object>)(object)new IndexOutOfRangeException();
	}

	public static string BuildKind()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
		object obj = default;
		if (obj != null)
		{
			return "editor";
		}
		bool isDebugBuild = Debug.isDebugBuild;
		bool flag = !isDebugBuild;
		string result = "release";
		if (!flag)
		{
			result = "development";
		}
		return result;
	}

	public static string BuildId()
	{
		//IL_0066: Expected I, but got Obj
		//IL_0076: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
		object obj = default;
		string text;
		if (obj == null)
		{
			text = Application.buildGUID;
			if (text != null)
			{
				goto IL_009b;
			}
		}
		nint num = (nint)typeof(string);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rax_v7 (Il2CppClass<System.String>)+98]");
		object obj2 = 0;
		text = (string)obj2;
		if (obj2 != null)
		{
			goto IL_009b;
		}
		return (string)(object)new NullReferenceException();
		IL_009b:
		if (text._stringLength > 8)
		{
			return text.Substring(0, 8);
		}
		return text;
	}

	private static string RegionCountry()
	{
		//IL_002e: Expected I, but got Obj
		RegionInfo currentRegion = RegionInfo.CurrentRegion;
		if (currentRegion != null)
		{
			nint num = (nint)currentRegion;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v12 @ rdx_v1 (Il2CppClass<System.Globalization.RegionInfo>)+230] (should have been resolved before IL gen)");
			string result = default;
			return result;
		}
		return (string)(object)new NullReferenceException();
	}

	private static bool IsSteamDeck()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929920]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		string environmentVariable = Environment.GetEnvironmentVariable("SteamDeck");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
		bool result = default;
		return result;
	}
}
