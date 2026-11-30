using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SettingsService;
using TMPro;
using Unity.IL2CPP.Metadata;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.Services.LocalizationService;

public class LocalizationService : ILocalizationService, IService, IInjectable, ISaveable
{
	private ISettingsService settingsService;

	private LocalizationConfig config;

	public int LanguageCount
	{
		get
		{
			//IL_006d: Expected I4, but got Obj
			LocalizationConfig localizationConfig = config;
			if ((object)config != null)
			{
				LocalizationConfig.LanguageConfig[] array = localizationConfig.Languages__BackingField;
				if (localizationConfig.Languages__BackingField != null)
				{
					return array.Length;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public int CurrentLanguage
	{
		get
		{
			//IL_0262: Expected I4, but got Obj
			//IL_028f: Expected I, but got Obj
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Expected Obj, but got Unknown
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected Obj, but got Unknown
			//IL_01fc: Invalid comparison between F8 and I4
			//IL_02a3: Expected I4, but got F8
			if (settingsService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
				nint num = (nint)typeof(Math);
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm6,xmm0\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rcx_v5 (Il2CppClass<System.Math>)+DC]");
				double num2 = default;
				double num3;
				double num4 = default;
				if ((nint)0 >= (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE010");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm1\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001806AC1B5h\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rcx_v5 (Il2CppClass<System.Math>)+DC]");
					if ((nint)0 == 0)
					{
						object obj = num2 & 1;
						bool flag = obj == null;
						num3 = num2;
						if (!flag)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,qword ptr [182F533D0h]\"");
							num3 = num2;
						}
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm6,xmm1\"");
						num3 = Math.Floor(num4);
					}
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE010");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,qword ptr [182F47BF8h]\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001806AC1EDh\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rcx_v5 (Il2CppClass<System.Math>)+DC]");
					if ((nint)0 == 0)
					{
						object obj2 = num2 & 1;
						bool flag2 = obj2 == null;
						num3 = num2;
						if (!flag2)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm0,qword ptr [182F533D0h]\"");
							num3 = num2;
						}
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm6,qword ptr [182F47BC8h]\"");
						num3 = Math.Ceiling(num4);
					}
				}
				LocalizationConfig localizationConfig = config;
				if ((object)config != null)
				{
					LocalizationConfig.LanguageConfig[] array = localizationConfig.Languages__BackingField;
					if (localizationConfig.Languages__BackingField != null)
					{
						if (num3 < 0.0)
						{
							return 0;
						}
						double num5 = (double)array.Length - 1.0;
						if (!(num3 > num5))
						{
							num5 = num3;
						}
						return (int)num5;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	private void Construct(ISettingsService settingsService, IConfigsProvider configsProvider)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00f3: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.settingsService = settingsService;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+v66 @ rax_v12*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+8+v122 @ rdx_v9*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rbx_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v4+8]");
		LocalizationConfig localizationConfig = ((IConfigsProvider)0).GetConfig<LocalizationConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v139 @ rax_v5 (GameScripts.Services.LocalizationService.LocalizationConfig)+8] (should have been resolved before IL gen)");
		LocalizationConfig localizationConfig2 = default;
		config = localizationConfig2;
	}

	public void Load()
	{
		//IL_005f: Expected Obj, but got I4
		//IL_0068: Expected Obj, but got I4
		//IL_0071: Expected Obj, but got I4
		//IL_0147: Expected Obj, but got I4
		//IL_0154: Expected I, but got Obj
		//IL_018c: Expected Obj, but got I
		//IL_0195: Expected Obj, but got I4
		//IL_00c8: Expected Obj, but got I
		//IL_00e2: Expected Obj, but got I
		//IL_020d: Expected Obj, but got I
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected Obj, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null)
		{
			return;
		}
		ISettingsService settingsService = this.settingsService;
		SystemLanguage systemLanguage = Application.systemLanguage;
		LocalizationConfig localizationConfig = config;
		object obj2 = 32;
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			LocalizationConfig.LanguageConfig[] array = localizationConfig.Languages__BackingField;
			if ((nint)obj3 < array.Length)
			{
				LocalizationConfig localizationConfig2 = config;
				LocalizationConfig.LanguageConfig[] array2 = localizationConfig2.Languages__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r14_v6+v84 @ rax_v27 (LanguageConfig[])]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rcx_v18+28]");
				int num = Array.IndexOf((Unity.IL2CPP.Metadata.__Il2CppInt32Enum[])0, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)systemLanguage);
				if (num >= 0)
				{
					break;
				}
				localizationConfig = config;
				obj4++;
				obj2 += 8;
				obj3 = obj4;
				continue;
			}
			obj4 = 0;
			break;
		}
		nint num2 = (nint)settingsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v374 @ r9_v5 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_01cc;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v374 @ r9_v5 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+90]");
		object obj6 = 0;
		object obj7 = 0;
		while (true)
		{
			object obj8 = obj7 + obj7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v388 @ r8_v12+v393 @ rax_v19*8]");
			if (0 == (nint)typeof(ISettingsService))
			{
				break;
			}
			obj7++;
			object obj9 = obj7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v374 @ r9_v5 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
			if ((nint)obj9 < 0)
			{
				continue;
			}
			goto IL_01cc;
		}
		object obj10 = obj7 + obj7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v388 @ r8_v12+8+v447 @ rcx_v17*8]");
		object obj11 = (nint)0 + (nint)13;
		object obj12 = obj11 + 19;
		object obj13 = obj12 << 4;
		object obj14 = obj13 + num2;
		goto IL_01db;
		IL_01cc:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01db;
		IL_01db:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v444 @ rax_v13] (should have been resolved before IL gen)");
	}

	public void Initialize()
	{
		ShowCurrentLanguage();
		Action<SettingId> action = FollowSetting;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action value = PutFontsBack;
		Application.quitting += value;
	}

	public void Save()
	{
	}

	public string GetLanguageName(int language)
	{
		LocalizationConfig localizationConfig = config;
		LocalizationConfig.LanguageConfig[] array = localizationConfig.Languages__BackingField;
		if (language < array.Length)
		{
			LocalizationConfig.LanguageConfig languageConfig = array[language];
			return languageConfig.NativeName__BackingField;
		}
		return (string)(object)new IndexOutOfRangeException();
	}

	private void FollowSetting(SettingId id)
	{
		if (id == SettingId.Language)
		{
			ShowCurrentLanguage();
		}
	}

	private void ShowCurrentLanguage()
	{
		//IL_045c: Expected I, but got Obj
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_01fe: Invalid comparison between F8 and I4
		//IL_021e: Expected F8, but got I4
		//IL_0285: Expected I, but got Obj
		//IL_02bd: Expected Obj, but got I
		//IL_02c6: Expected F8, but got I4
		//IL_03dd: Expected Obj, but got VT
		//IL_0377: Expected Obj, but got I
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Expected Obj, but got Unknown
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Expected Obj, but got Unknown
		//IL_02eb: Invalid comparison between F8 and I
		LocalizationConfig localizationConfig = config;
		LocalizationConfig.LanguageConfig[] array = localizationConfig.Languages__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
		nint num = (nint)typeof(Math);
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm6,xmm0\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rcx_v7 (Il2CppClass<System.Math>)+DC]");
		double num2 = default;
		double num4;
		double num5 = default;
		if ((nint)0 >= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE010");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm1\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001806ABB19h\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rcx_v7 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 == 0)
			{
				object obj = num2 & 1;
				bool flag = obj == null;
				double num3 = 0.5;
				num4 = num2;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,qword ptr [182F533D0h]\"");
					num3 = 0.5;
					num4 = num2;
				}
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm6,xmm1\"");
				num4 = Math.Floor(num5);
				double num3 = 0.5;
			}
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE010");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,qword ptr [182F47BF8h]\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001806ABB51h\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rcx_v7 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 == 0)
			{
				object obj2 = num2 & 1;
				bool flag2 = obj2 == null;
				num4 = num2;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm0,qword ptr [182F533D0h]\"");
					num4 = num2;
				}
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm6,qword ptr [182F47BC8h]\"");
				num4 = Math.Ceiling(num5);
			}
		}
		LocalizationConfig localizationConfig2 = config;
		LocalizationConfig.LanguageConfig[] array2 = localizationConfig2.Languages__BackingField;
		double num6;
		if (num4 < 0.0)
		{
			num6 = 0.0;
		}
		else
		{
			num6 = (double)array2.Length - 1.0;
			if (!(num4 > num6))
			{
				num6 = num4;
			}
		}
		LocalizationConfig.LanguageConfig languageConfig = array[num6];
		ILocalesProvider availableLocales = LocalizationSettings.AvailableLocales;
		nint num7 = (nint)availableLocales;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v462 @ r9_v4 (Il2CppClass<UnityEngine.Localization.Settings.ILocalesProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_02ff;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v462 @ r9_v4 (Il2CppClass<UnityEngine.Localization.Settings.ILocalesProvider>)+90]");
		object obj3 = 0;
		double num8 = 0.0;
		while (true)
		{
			double num9 = num8 + num8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v476 @ r8_v11+v481 @ rax_v39 (System.Double)*8]");
			if (0 == (nint)typeof(ILocalesProvider))
			{
				break;
			}
			num8++;
			double num10 = num8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v462 @ r9_v4 (Il2CppClass<UnityEngine.Localization.Settings.ILocalesProvider>)+126]");
			if (num10 < 0.0)
			{
				continue;
			}
			goto IL_02ff;
		}
		double num11 = num8 + num8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v476 @ r8_v11+8+v536 @ rcx_v30 (System.Double)*8]");
		object obj4 = (nint)0 + (nint)1;
		object obj5 = obj4 + 19;
		object obj6 = obj5 << 4;
		object obj7 = obj6 + num7;
		goto IL_030e;
		IL_030e:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v533 @ rax_v17] (should have been resolved before IL gen)");
		UnityEngine.Object obj8 = default;
		if (!(obj8 == null))
		{
			UseFontsOf(languageConfig);
			LocalizationSettings.SelectedLocale = (Locale)obj8;
			return;
		}
		string message = "The Localization settings have no locale " + (string)languageConfig.Locale__BackingField + " for " + languageConfig.NativeName__BackingField + ".";
		Debug.LogError(message);
		return;
		IL_02ff:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_030e;
	}

	private void UseFontsOf(LocalizationConfig.LanguageConfig language)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_0029: Expected Obj, but got I4
		//IL_0032: Expected Obj, but got I4
		//IL_0099: Expected Obj, but got I
		//IL_00af: Expected Obj, but got I
		//IL_00eb: Expected Obj, but got I
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected Obj, but got Unknown
		//IL_0166: Expected Obj, but got I4
		//IL_0114: Expected Obj, but got I4
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected Obj, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected Obj, but got Unknown
		//IL_018e: Expected Obj, but got I
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected Obj, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected Obj, but got Unknown
		TMP_FontAsset[] array = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
		LocalizationConfig localizationConfig = config;
		object obj = 0;
		object obj2 = 32;
		object obj3 = 32;
		object obj4 = 0;
		object obj5 = 0;
		LocalizationService localizationService = this;
		LocalizationConfig.LanguageConfig languageConfig = language;
		object obj9 = default;
		while (true)
		{
			LocalizationConfig.FontConfig[] array2 = localizationConfig.Fonts__BackingField;
			if ((nint)obj4 >= array2.Length)
			{
				break;
			}
			LocalizationConfig localizationConfig2 = localizationService.config;
			LocalizationConfig.FontConfig[] array3 = localizationConfig2.Fonts__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ r8_v3+v115 @ rax_v8 (FontConfig[])]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ r13_v5+18]");
			List<TMP_FontAsset> list = (List<TMP_FontAsset>)(object)new List<System.__Canon>((IEnumerable<System.__Canon>)0);
			TMP_FontAsset tMP_FontAsset;
			if (languageConfig != null)
			{
				LocalizationConfig.LanguageConfig languageConfig2 = languageConfig;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ r13_v5+10]");
				TMP_FontAsset font = languageConfig2.GetFont((TMP_FontAsset)0);
				tMP_FontAsset = font;
			}
			else
			{
				tMP_FontAsset = null;
			}
			if (obj == null)
			{
				obj = 1;
			}
			if (tMP_FontAsset != null)
			{
				list.Add(tMP_FontAsset);
			}
			LocalizationConfig localizationConfig3 = localizationService.config;
			((List<System.__Canon>)(object)list).AddRange((IEnumerable<System.__Canon>)(object)localizationConfig3.LanguageNameFonts__BackingField);
			object obj7 = array + 32;
			object obj8 = 0;
			while ((nint)obj8 < array.Length)
			{
				string name = ((UnityEngine.Object)obj7).name;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ r13_v5+10]");
				string name2 = ((UnityEngine.Object)0).name;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
				if (obj9 != null)
				{
					UseFallbacks((TMP_FontAsset)obj7, list);
				}
				obj8++;
				obj7 += 8;
			}
			obj5++;
			obj3 = obj2 + 8;
			localizationConfig = config;
			obj2 = obj3;
			obj4 = obj5;
			localizationService = this;
			languageConfig = language;
		}
	}

	private static void UseFallbacks(TMP_FontAsset font, List<TMP_FontAsset> fallbacks)
	{
		List<TMP_FontAsset> fallbackFontAssetTable = (List<TMP_FontAsset>)(object)new List<System.__Canon>((IEnumerable<System.__Canon>)fallbacks);
		font.m_FallbackFontAssetTable = fallbackFontAssetTable;
		font.ReadFontAssetDefinition();
		TMPro_EventManager.ON_FONT_PROPERTY_CHANGED(isChanged: true, font);
	}

	private void PutFontsBack()
	{
		UseFontsOf(null);
	}

	private int FindComputerLanguage()
	{
		//IL_0026: Expected Obj, but got I4
		//IL_0154: Expected I4, but got Obj
		//IL_00b0: Expected Obj, but got I
		//IL_00ca: Expected Obj, but got I
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		SystemLanguage systemLanguage = Application.systemLanguage;
		LocalizationConfig localizationConfig = config;
		object obj = 32;
		int num = 0;
		int num2 = 0;
		while (true)
		{
			LocalizationConfig.LanguageConfig[] array = localizationConfig.Languages__BackingField;
			if (num < array.Length)
			{
				LocalizationConfig localizationConfig2 = config;
				LocalizationConfig.LanguageConfig[] array2 = localizationConfig2.Languages__BackingField;
				if (num2 >= array2.Length)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rdi_v4+v81 @ rax_v12 (LanguageConfig[])]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rcx_v9+28]");
				int num3 = Array.IndexOf((Unity.IL2CPP.Metadata.__Il2CppInt32Enum[])0, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)systemLanguage);
				if (num3 < 0)
				{
					localizationConfig = config;
					num2++;
					obj += 8;
					num = num2;
					continue;
				}
				return num2;
			}
			return 0;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (int)ex;
	}

	public LocalizationService()
	{
		Save();
	}
}
