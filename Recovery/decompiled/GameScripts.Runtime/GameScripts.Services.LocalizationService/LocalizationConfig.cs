using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Services.LocalizationService;

public class LocalizationConfig : ScriptableObject, IConfig
{
	[Serializable]
	public class LanguageConfig
	{
		private FontFallback[] Fonts__BackingField;

		public unsafe LocaleIdentifier Locale
		{
			get
			{
				//IL_000f: Expected Obj, but got VT
				//IL_000a: Expected native int or pointer, but got VT
				LocaleIdentifier localeIdentifier = default;
				System.Runtime.CompilerServices.Unsafe.Write(&((LocaleIdentifier*)(nint)localeIdentifier)->m_Code, (string)field);
				return localeIdentifier;
			}
			private set
			{
				//IL_000f: Expected VT, but got Obj
				field = (LocaleIdentifier)value.m_Code;
			}
		}

		public string NativeName
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public SystemLanguage[] SystemLanguages
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public FontFallback[] Fonts
		{
			get
			{
				return Fonts__BackingField;
			}
			private set
			{
				Fonts__BackingField = value;
			}
		}

		public TMP_FontAsset GetFont(TMP_FontAsset gameFont)
		{
			//IL_000e: Expected Obj, but got I4
			//IL_0017: Expected Obj, but got I4
			//IL_0020: Expected Obj, but got I4
			//IL_0029: Expected Obj, but got I4
			//IL_006e: Expected Obj, but got I
			//IL_0159: Expected Obj, but got I
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Expected Obj, but got Unknown
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Expected Obj, but got Unknown
			//IL_00a1: Expected Obj, but got I4
			FontFallback[] array = Fonts__BackingField;
			object obj = 0;
			object obj2 = 0;
			object obj3 = 32;
			object obj4 = 0;
			while (true)
			{
				if ((nint)obj4 < array.Length)
				{
					FontFallback[] array2 = Fonts__BackingField;
					if ((nint)obj >= array2.Length)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ rsi_v4+v72 @ rax_v10 (FontFallback[])]");
					object obj5 = 0;
					if (obj2 == null)
					{
						obj2 = 1;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rcx_v6+10]");
					bool flag = (UnityEngine.Object)0 != gameFont;
					array = Fonts__BackingField;
					if (flag)
					{
						obj++;
						obj3 += 8;
						obj4 = obj;
						continue;
					}
					if ((nint)obj >= array.Length)
					{
						break;
					}
					FontFallback fontFallback = array[obj];
					return fontFallback.Fallback__BackingField;
				}
				return null;
			}
			return (TMP_FontAsset)(object)new IndexOutOfRangeException();
		}

		public LanguageConfig()
		{
			//IL_0020: Expected Obj, but got I
			//IL_004a: Expected Obj, but got I
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rcx_v4 (Il2CppClass<System.EmptyArray`1<UnityEngine.SystemLanguage>>)+98]");
			object obj = 0;
			SystemLanguages__BackingField = (SystemLanguage[])obj;
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ rcx_v8 (Il2CppClass<System.EmptyArray`1<GameScripts.Services.LocalizationService.LocalizationConfig+FontFallback>>)+98]");
			object obj2 = 0;
			Fonts__BackingField = (FontFallback[])obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}
	}

	[Serializable]
	public class FontConfig
	{
		public TMP_FontAsset Font
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public TMP_FontAsset[] Fallbacks
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public FontConfig()
		{
			//IL_0020: Expected Obj, but got I
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rcx_v4 (Il2CppClass<System.EmptyArray`1<TMPro.TMP_FontAsset>>)+98]");
			object obj = 0;
			Fallbacks__BackingField = (TMP_FontAsset[])obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}
	}

	[Serializable]
	public class FontFallback
	{
		private TMP_FontAsset Fallback__BackingField;

		public TMP_FontAsset Font
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public TMP_FontAsset Fallback
		{
			get
			{
				return Fallback__BackingField;
			}
			private set
			{
				Fallback__BackingField = value;
			}
		}
	}

	public LanguageConfig[] Languages
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public FontConfig[] Fonts
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public TMP_FontAsset[] LanguageNameFonts
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public LocalizationConfig()
	{
		//IL_0020: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0074: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ rcx_v4 (Il2CppClass<System.EmptyArray`1<GameScripts.Services.LocalizationService.LocalizationConfig+LanguageConfig>>)+98]");
		Languages__BackingField = (LanguageConfig[])0;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rcx_v8 (Il2CppClass<System.EmptyArray`1<GameScripts.Services.LocalizationService.LocalizationConfig+FontConfig>>)+98]");
		Fonts__BackingField = (FontConfig[])0;
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ rcx_v12 (Il2CppClass<System.EmptyArray`1<TMPro.TMP_FontAsset>>)+98]");
		LanguageNameFonts__BackingField = (TMP_FontAsset[])0;
		base._002Ector();
	}
}
