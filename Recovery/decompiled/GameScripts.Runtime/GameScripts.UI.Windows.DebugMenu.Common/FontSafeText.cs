using System;
using System.Collections.Generic;
using System.Text;
using Cpp2ILInjected;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Common;

public static class FontSafeText
{
	private static readonly Dictionary<TMP_FontAsset, HashSet<uint>> charactersByFont;

	private static readonly StringBuilder text;

	public static string Make(string source, TMP_FontAsset font)
	{
		//IL_0020: Expected I, but got Obj
		//IL_0030: Expected Obj, but got I
		//IL_0066: Expected Obj, but got I
		//IL_01d2: Expected I, but got Obj
		//IL_01e2: Expected Obj, but got I
		//IL_01f2: Expected Obj, but got I
		//IL_00c3: Expected I, but got Obj
		//IL_00df: Expected Obj, but got I4
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected Obj, but got Unknown
		//IL_019b: Expected Obj, but got I
		//IL_01a4: Expected I, but got Obj
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected Obj, but got Unknown
		HashSet<uint> characters = GetCharacters(font);
		nint num = (nint)typeof(FontSafeText);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rcx_v4 (Il2CppClass<GameScripts.UI.Windows.DebugMenu.Common.FontSafeText>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rdx_v2+8]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rdx_v2+8]");
			StringBuilder stringBuilder = ((StringBuilder)0).Clear();
			if (source != null)
			{
				int num2 = 0;
				int num3 = 0;
				while (true)
				{
					if (num3 < source._stringLength)
					{
						char c = source.get_Chars(num2);
						bool flag = c == '\r';
						nint num4 = unchecked((nint)null);
						if (!flag)
						{
							object obj2 = c - 9;
							object obj3;
							char value;
							if ((nint)obj2 > 1)
							{
								if (characters == null)
								{
									break;
								}
								bool flag2 = characters.Contains(c);
								obj3 = typeof(FontSafeText) + 152;
								value = c;
								if (!flag2)
								{
									value = '?';
								}
							}
							else
							{
								obj3 = typeof(FontSafeText) + 152;
								value = c;
							}
							object obj4 = obj3;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rax_v14+8]");
							if ((nint)0 == 0)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rax_v14+8]");
							StringBuilder stringBuilder2 = ((StringBuilder)0).Append(value);
							num4 = unchecked((nint)null);
						}
						num2++;
						num3 = num2;
						continue;
					}
					nint num5 = (nint)typeof(FontSafeText);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rax_v8 (Il2CppClass<GameScripts.UI.Windows.DebugMenu.Common.FontSafeText>)+98]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ rcx_v9+8]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ rcx_v9+8]");
					if ((nint)0 != 0)
					{
						object obj7 = obj6;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v231 @ rdx_v6+160] (should have been resolved before IL gen)");
					}
					break;
				}
			}
		}
		return (string)(object)new NullReferenceException();
	}

	private static HashSet<uint> GetCharacters(TMP_FontAsset font)
	{
		//IL_0287: Expected I, but got Obj
		//IL_02c2: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I4
		//IL_00b5: Expected Obj, but got I4
		//IL_0223: Expected I, but got Obj
		//IL_0233: Expected Obj, but got I
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected Obj, but got Unknown
		//IL_014e: Expected Obj, but got I4
		nint num = (nint)typeof(FontSafeText);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rax_v3 (Il2CppClass<GameScripts.UI.Windows.DebugMenu.Common.FontSafeText>)+98]");
		object obj = 0;
		HashSet<uint> hashSet = default;
		if (obj != null)
		{
			if (((Dictionary<System.__Canon, System.__Canon>)obj).TryGetValue((System.__Canon)(object)font, out System.__Canon _))
			{
				goto IL_0266;
			}
			if ((object)font != null)
			{
				Dictionary<uint, TMP_Character> characterLookupTable = font.characterLookupTable;
				if (characterLookupTable != null)
				{
					Dictionary<uint, TMP_Character>.KeyCollection keys = characterLookupTable.Keys;
					hashSet = new HashSet<uint>(keys);
					bool flag = font.m_FallbackFontAssetTable == null;
					object obj2 = 0;
					object obj3 = 0;
					if (flag)
					{
						goto IL_0215;
					}
					UnityEngine.Object obj4 = default;
					TMP_FontAsset tMP_FontAsset = default;
					while (true)
					{
						List<TMP_FontAsset> fallbackFontAssetTable = font.m_FallbackFontAssetTable;
						if (font.m_FallbackFontAssetTable == null)
						{
							break;
						}
						if ((nint)obj2 < fallbackFontAssetTable._size)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
							if (obj3 == null)
							{
								obj3 = 1;
							}
							if ((bool)obj4)
							{
								if (font.m_FallbackFontAssetTable == null)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
								if ((object)tMP_FontAsset == null)
								{
									break;
								}
								Dictionary<uint, TMP_Character> characterLookupTable2 = tMP_FontAsset.characterLookupTable;
								if (characterLookupTable2 == null)
								{
									break;
								}
								Dictionary<uint, TMP_Character>.KeyCollection keys2 = characterLookupTable2.Keys;
								if (hashSet == null)
								{
									break;
								}
								hashSet.UnionWith(keys2);
							}
							obj2++;
							continue;
						}
						goto IL_0215;
					}
				}
			}
		}
		goto IL_026b;
		IL_0215:
		nint num2 = (nint)typeof(FontSafeText);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rax_v15 (Il2CppClass<GameScripts.UI.Windows.DebugMenu.Common.FontSafeText>)+98]");
		object obj5 = 0;
		if (obj5 != null)
		{
			((Dictionary<System.__Canon, System.__Canon>)obj5).set_Item((System.__Canon)(object)font, (System.__Canon)(object)hashSet);
			goto IL_0266;
		}
		goto IL_026b;
		IL_0266:
		return hashSet;
		IL_026b:
		return (HashSet<uint>)(object)new NullReferenceException();
	}

	static FontSafeText()
	{
		//IL_0050: Expected I, but got Obj
		//IL_0060: Expected Obj, but got I
		//IL_0022: Expected I, but got Obj
		//IL_0032: Expected Obj, but got I
		Dictionary<TMP_FontAsset, HashSet<uint>> dictionary = new Dictionary<TMP_FontAsset, HashSet<uint>>();
		nint num = (nint)typeof(FontSafeText);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v4 (Il2CppClass<GameScripts.UI.Windows.DebugMenu.Common.FontSafeText>)+98]");
		object obj = 0;
		obj = dictionary;
		StringBuilder stringBuilder = new StringBuilder();
		nint num2 = (nint)typeof(FontSafeText);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rcx_v9 (Il2CppClass<GameScripts.UI.Windows.DebugMenu.Common.FontSafeText>)+98]");
		object obj2 = 0;
	}
}
