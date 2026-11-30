using System;
using System.Text;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Settings;

public class AnalyticsIdLabel : MonoBehaviour, IInjectable
{
	private TMP_Text label;

	private LocalizedString format;

	private IAnalyticsService analyticsService;

	private void Construct(IAnalyticsService analyticsService)
	{
		this.analyticsService = analyticsService;
	}

	private void Start()
	{
		//IL_03b6: Expected I, but got Obj
		//IL_03de: Expected I, but got Obj
		//IL_0032: Expected I, but got Obj
		//IL_0037: Expected I, but got Obj
		//IL_0085: Expected Obj, but got I4
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected I4, but got Unknown
		//IL_00bd: Expected Obj, but got I4
		//IL_00ca: Expected I, but got Obj
		//IL_00d2: Expected I, but got Obj
		//IL_022e: Expected I, but got Obj
		//IL_025f: Expected I, but got Obj
		//IL_042d: Expected I, but got Obj
		//IL_0432: Expected I, but got Obj
		//IL_0109: Expected I4, but got I8
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Expected I, but got Unknown
		//IL_02fc: Expected Obj, but got I
		//IL_01fc: Expected I, but got Obj
		//IL_0204: Expected I, but got Obj
		//IL_01cb: Expected Obj, but got I4
		//IL_0137: Expected Obj, but got I4
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected I4, but got Unknown
		//IL_0292: Expected I, but got Obj
		//IL_02b7: Expected Obj, but got I
		//IL_02b7: Expected Obj, but got I
		//IL_0479: Expected Obj, but got I
		//IL_0479: Expected Obj, but got I
		//IL_035c: Expected I, but got Obj
		//IL_036a: Expected I, but got Obj
		LocalizedString localizedString = format;
		object[] array = new object[1];
		nint num = (nint)analyticsService;
		bool flag = analyticsService == null;
		nint num2 = 1;
		nint num3 = (nint)typeof(object[]);
		if (!flag)
		{
			((AnalyticsIdLabel)null).ShowLabel((string)(object)typeof(IAnalyticsService));
			string text = default;
			bool flag2 = text == null;
			num2 = (nint)typeof(IAnalyticsService);
			num3 = unchecked((nint)null);
			if (!flag2)
			{
				int capacity = default;
				StringBuilder stringBuilder = new StringBuilder(capacity);
				int num4 = text._stringLength >> 31;
				int num5 = num4 & 3;
				object obj = num5 + text._stringLength;
				object obj2 = obj >> 2;
				capacity = obj2 + text._stringLength;
				int num6 = 0;
				object obj3 = 0;
				num2 = capacity;
				num = unchecked((nint)null);
				num3 = (nint)stringBuilder;
				IntPtr intPtr = default;
				object obj6 = default;
				object obj7 = default;
				while (true)
				{
					if (num6 < text._stringLength)
					{
						if (num6 > 0)
						{
							int num7 = (int)(num6 & 0x80000003L);
							if (num6 < 0)
							{
								object obj4 = num7 - 1;
								object obj5 = obj4 | -4;
								num7 = obj5 + 1;
							}
							if (num7 == 0)
							{
								if (stringBuilder == null)
								{
									break;
								}
								StringBuilder stringBuilder2 = stringBuilder.Append(' ');
							}
						}
						char c = text.get_Chars(num6);
						if (obj3 == null)
						{
							obj3 = 1;
						}
						char c2 = char.ToUpperInvariant(c);
						bool flag3 = stringBuilder == null;
						num2 = unchecked((nint)null);
						num = unchecked((nint)null);
						num3 = (int)c;
						if (flag3)
						{
							break;
						}
						StringBuilder stringBuilder3 = stringBuilder.Append(c2);
						num6++;
						num2 = (int)c2;
						num = unchecked((nint)null);
						num3 = (nint)stringBuilder;
						continue;
					}
					if (stringBuilder == null)
					{
						break;
					}
					nint num8 = (nint)stringBuilder;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ rdx_v13 (Il2CppClass<System.Text.StringBuilder>)+168]");
					num2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v353 @ rdx_v13 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)");
					bool flag4 = array == null;
					num3 = (nint)stringBuilder;
					if (flag4)
					{
						break;
					}
					if (intPtr != (IntPtr)0)
					{
						nint num9 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v441 @ rdx_v20 (Il2CppClass<System.Collections.Generic.IList`1<System.Object>>)+40]");
						num2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v441 @ rdx_v20 (Il2CppClass<System.Collections.Generic.IList`1<System.Object>>)+40]");
						((AnalyticsIdLabel)(nint)intPtr).ShowLabel((string)0);
						bool flag5 = obj6 == null;
						num3 = intPtr;
						if (flag5)
						{
							((AnalyticsIdLabel)num3).ShowLabel((string)num2);
							throw obj7;
						}
					}
					num3 = (nint)(array + 32);
					array[0] = (nint)intPtr;
					bool flag6 = format == null;
					num2 = intPtr;
					if (flag6)
					{
						break;
					}
					localizedString.Arguments__BackingField = array;
					LocalizedString.ChangeHandler changeHandler = ShowLabel;
					bool flag7 = format == null;
					num2 = (nint)this;
					num = 0;
					num3 = (nint)changeHandler;
					if (flag7)
					{
						break;
					}
					format.StringChanged += changeHandler;
					return;
				}
			}
		}
		throw new NullReferenceException();
	}

	private void OnDestroy()
	{
		LocalizedString.ChangeHandler value = ShowLabel;
		format.StringChanged -= value;
	}

	private void ShowLabel(string text)
	{
		//IL_0017: Expected I, but got Obj
		//IL_0027: Expected Obj, but got I
		//IL_0037: Expected Obj, but got I
		TMP_Text tMP_Text = label;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+530]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+538]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private static string Grouped(string id)
	{
		//IL_005d: Expected Obj, but got I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected I4, but got Unknown
		//IL_0095: Expected Obj, but got I4
		//IL_009e: Expected Obj, but got I4
		//IL_01ee: Expected I, but got Obj
		//IL_01fe: Expected Obj, but got I
		//IL_020e: Expected Obj, but got I
		//IL_00d5: Expected I4, but got I8
		//IL_01c4: Expected Obj, but got I4
		//IL_0197: Expected Obj, but got I4
		//IL_0103: Expected Obj, but got I4
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected Obj, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected I4, but got Unknown
		if (id != null)
		{
			int capacity = default;
			StringBuilder stringBuilder = new StringBuilder(capacity);
			int num = id._stringLength >> 31;
			int num2 = num & 3;
			object obj = num2 + id._stringLength;
			object obj2 = obj >> 2;
			capacity = obj2 + id._stringLength;
			int num3 = 0;
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				if (num3 < id._stringLength)
				{
					if (num3 > 0)
					{
						int num4 = (int)(num3 & 0x80000003L);
						if (num3 < 0)
						{
							object obj5 = num4 - 1;
							object obj6 = obj5 | -4;
							num4 = obj6 + 1;
						}
						if (num4 == 0)
						{
							if (stringBuilder == null)
							{
								break;
							}
							StringBuilder stringBuilder2 = stringBuilder.Append(' ');
						}
					}
					char c = id.get_Chars(num3);
					if (obj4 == null)
					{
						obj4 = 1;
					}
					char value = char.ToUpperInvariant(c);
					if (stringBuilder == null)
					{
						break;
					}
					StringBuilder stringBuilder3 = stringBuilder.Append(value);
					num3++;
					obj3 = 0;
					continue;
				}
				if (stringBuilder != null)
				{
					nint num5 = (nint)stringBuilder;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ rdx_v8 (Il2CppClass<System.Text.StringBuilder>)+160]");
					object obj7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ rdx_v8 (Il2CppClass<System.Text.StringBuilder>)+168]");
					object obj8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v121 @ rax_v8 (should have been resolved before IL gen)");
				}
				break;
			}
		}
		return (string)(object)new NullReferenceException();
	}

	public AnalyticsIdLabel()
	{
		LocalizedString localizedString = new LocalizedString();
		format = localizedString;
		base._002Ector();
	}
}
