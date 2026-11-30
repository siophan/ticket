using System;
using System.Globalization;
using Cpp2ILInjected;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Tickets;

public class TicketTierLettering : MonoBehaviour
{
	private TMP_Text label;

	private SpriteRenderer ornament;

	private bool uppercase = true;

	private float archHeight;

	private void OnEnable()
	{
		ConnectTextRendering();
	}

	private void OnDisable()
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_002d: Expected Obj, but got I
		while (true)
		{
			TMP_Text tMP_Text = label;
			Action<TMP_TextInfo> action = CurveLettering;
			nint num = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+600]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+608]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v54 @ r9_v2 (should have been resolved before IL gen)");
		}
	}

	private void OnDestroy()
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_002d: Expected Obj, but got I
		while (true)
		{
			TMP_Text tMP_Text = label;
			Action<TMP_TextInfo> action = CurveLettering;
			nint num = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+600]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+608]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v54 @ r9_v2 (should have been resolved before IL gen)");
		}
	}

	public void Fill(string text, Locale language)
	{
		//IL_001e: Expected VT, but got I4
		//IL_00e5: Expected I, but got Obj
		//IL_0106: Expected I, but got Obj
		ConnectTextRendering();
		bool flag = (object)language == null;
		LocaleIdentifier localeIdentifier = (LocaleIdentifier)0;
		CultureInfo cultureInfo;
		LocaleIdentifier identifier;
		if (!flag)
		{
			localeIdentifier = language.m_Identifier;
			LocaleIdentifier localeIdentifier2 = default;
			cultureInfo = localeIdentifier2.CultureInfo;
			bool flag2 = cultureInfo != null;
			identifier = language.m_Identifier;
			if (flag2)
			{
				goto IL_008e;
			}
		}
		cultureInfo = CultureInfo.InvariantCulture;
		identifier = localeIdentifier;
		goto IL_008e;
		IL_008e:
		bool flag3 = !uppercase;
		TMP_Text tMP_Text = label;
		string text2 = text;
		if (!flag3)
		{
			string text3 = text.ToUpper(cultureInfo);
			text2 = text3;
		}
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v176 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v179 @ r9_v1 (Il2CppClass<TMPro.TMP_Text>)+7D0] (should have been resolved before IL gen)");
	}

	public unsafe void SetOpacity(float opacity)
	{
		//IL_0038: Expected VT, but got Ref
		label.alpha = opacity;
		Color color = ornament.color;
		float num = default;
		ornament.color = (Color)(&num);
	}

	private void ConnectTextRendering()
	{
		//IL_000d: Expected I, but got Obj
		//IL_003f: Expected I, but got Obj
		//IL_004f: Expected Obj, but got I
		//IL_005f: Expected Obj, but got I
		while (true)
		{
			TMP_Text tMP_Text = label;
			Action<TMP_TextInfo> action = CurveLettering;
			nint num = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v51 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+600] (should have been resolved before IL gen)");
			TMP_Text tMP_Text2 = label;
			Action<TMP_TextInfo> action2 = CurveLettering;
			nint num2 = (nint)tMP_Text2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+5F0]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+5F8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v102 @ r9_v5 (should have been resolved before IL gen)");
		}
	}

	private unsafe void CurveLettering(TMP_TextInfo textInfo)
	{
		//IL_05fc: Invalid comparison between F4 and I4
		//IL_0066: Expected Obj, but got I4
		//IL_006f: Expected Obj, but got I4
		//IL_0078: Expected Obj, but got I4
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00c8: Expected Obj, but got Ref
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Expected Obj, but got Unknown
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Expected Obj, but got Unknown
		//IL_00fc: Expected I, but got Obj
		//IL_010e: Expected Obj, but got I4
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Expected Obj, but got Unknown
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Expected Obj, but got Unknown
		//IL_0185: Expected Obj, but got Ref
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Expected Obj, but got Unknown
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Expected Obj, but got Unknown
		//IL_0747: Expected Obj, but got I4
		//IL_01b2: Expected I, but got Obj
		//IL_01c4: Expected Obj, but got I4
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected Obj, but got Unknown
		//IL_023e: Expected VT, but got I
		//IL_0257: Expected Obj, but got Ref
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Expected Obj, but got Unknown
		//IL_076c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Expected Obj, but got Unknown
		//IL_028b: Expected I, but got Obj
		//IL_029d: Expected Obj, but got I4
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Expected Obj, but got Unknown
		//IL_02fb: Expected Obj, but got Ref
		//IL_0806: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Expected Obj, but got Unknown
		//IL_0814: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Expected Obj, but got Unknown
		//IL_0328: Expected I, but got Obj
		//IL_033a: Expected Obj, but got I4
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Expected Obj, but got Unknown
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Expected Obj, but got Unknown
		//IL_03ca: Expected Obj, but got I
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Expected Obj, but got Unknown
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Expected Obj, but got Unknown
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Expected Obj, but got Unknown
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Expected Obj, but got Unknown
		//IL_04bf: Expected VT, but got Ref
		//IL_04bf: Expected VT, but got Ref
		//IL_04d2: Expected I, but got Obj
		//IL_04ef: Expected Obj, but got I
		//IL_054f: Expected Obj, but got I4
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Expected Obj, but got Unknown
		//IL_0591: Expected Obj, but got I
		//IL_059a: Expected VT, but got I4
		//IL_05b2: Expected Obj, but got I
		bool flag = archHeight == 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018067B96Ch\"");
		if (flag || textInfo.characterCount == 0)
		{
			return;
		}
		RectTransform rectTransform = label.rectTransform;
		Rect rect = rectTransform.rect;
		object obj = default;
		float num = (float)obj * 0.5f;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		object obj6 = default;
		IntPtr intPtr = default;
		TMP_TextInfo tMP_TextInfo3 = default;
		object obj7 = default;
		object obj10 = default;
		object obj13 = default;
		object obj15 = default;
		object obj16 = default;
		Vector3 euler = default;
		object obj27 = default;
		object obj28 = default;
		object obj30 = default;
		while ((nint)obj4 < textInfo.characterCount)
		{
			TMP_CharacterInfo[] characterInfo = textInfo.characterInfo;
			object obj5 = textInfo.characterInfo + 32;
			TMP_TextInfo tMP_TextInfo = (TMP_TextInfo)(object)(obj5 + obj2);
			nint num2 = 2;
			TMP_TextInfo tMP_TextInfo2 = tMP_TextInfo;
			TicketTierLettering ticketTierLettering = (TicketTierLettering)(&obj6);
			num2 = intPtr;
			tMP_TextInfo2 = tMP_TextInfo3;
			ticketTierLettering = this;
			do
			{
				ticketTierLettering = (TicketTierLettering)(ticketTierLettering + 128);
				tMP_TextInfo2 = (TMP_TextInfo)(tMP_TextInfo2 + 128);
				_ = tMP_TextInfo2.textComponent;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v708 @ rax_v15 (TMPro.TMP_TextInfo)-60]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v708 @ rax_v15 (TMPro.TMP_TextInfo)-50]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v708 @ rax_v15 (TMPro.TMP_TextInfo)-40]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v708 @ rax_v15 (TMPro.TMP_TextInfo)-30]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v708 @ rax_v15 (TMPro.TMP_TextInfo)-20]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v708 @ rax_v15 (TMPro.TMP_TextInfo)-10]");
				_ = 0;
				num2--;
			}
			while ((nint)obj3 != characterInfo.Length);
			ticketTierLettering = (TicketTierLettering)(object)tMP_TextInfo2;
			((UnityEngine.Object)ticketTierLettering).m_CachedPtr = (IntPtr)tMP_TextInfo2.textComponent;
			ticketTierLettering.label = (TMP_Text)tMP_TextInfo2.spaceCount;
			ticketTierLettering.uppercase = (byte)tMP_TextInfo2.pageCount != 0;
			_ = tMP_TextInfo2.wordInfo;
			_ = tMP_TextInfo2.lineInfo;
			_ = tMP_TextInfo2.meshInfo;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v708 @ rax_v15 (TMPro.TMP_TextInfo)+70]");
			_ = 0;
			bool flag2 = (nint)obj7 == num2;
			if (!flag2)
			{
				TMP_MeshInfo[] meshInfo = textInfo.meshInfo;
				TMP_TextInfo tMP_TextInfo4 = tMP_TextInfo;
				TicketTierLettering ticketTierLettering2 = (TicketTierLettering)(&obj6);
				tMP_TextInfo4 = tMP_TextInfo3;
				ticketTierLettering2 = this;
				object obj8;
				do
				{
					ticketTierLettering2 = (TicketTierLettering)(ticketTierLettering2 + 128);
					tMP_TextInfo4 = (TMP_TextInfo)(tMP_TextInfo4 + 128);
					_ = tMP_TextInfo4.textComponent;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v768 @ rax_v21 (TMPro.TMP_TextInfo)-60]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v768 @ rax_v21 (TMPro.TMP_TextInfo)-50]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v768 @ rax_v21 (TMPro.TMP_TextInfo)-40]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v768 @ rax_v21 (TMPro.TMP_TextInfo)-30]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v768 @ rax_v21 (TMPro.TMP_TextInfo)-20]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v768 @ rax_v21 (TMPro.TMP_TextInfo)-10]");
					_ = 0;
					obj8 = !flag2;
				}
				while (obj8 != null);
				ticketTierLettering2 = (TicketTierLettering)(object)tMP_TextInfo4;
				((UnityEngine.Object)ticketTierLettering2).m_CachedPtr = (IntPtr)tMP_TextInfo4.textComponent;
				ticketTierLettering2.label = (TMP_Text)tMP_TextInfo4.spaceCount;
				ticketTierLettering2.uppercase = (byte)tMP_TextInfo4.pageCount != 0;
				_ = tMP_TextInfo4.wordInfo;
				_ = tMP_TextInfo4.lineInfo;
				_ = tMP_TextInfo4.meshInfo;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v768 @ rax_v21 (TMPro.TMP_TextInfo)+70]");
				_ = 0;
				object obj9 = obj10 * 4;
				object obj11 = obj10 + obj9;
				object obj12 = obj11 + obj11;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v278 @ rbp_v8 (TMPro.TMP_MeshInfo[])+30+v787 @ rax_v26*8]");
				TMP_MeshInfo tMP_MeshInfo = (TMP_MeshInfo)0;
				nint num3 = 2;
				TMP_TextInfo tMP_TextInfo5 = tMP_TextInfo;
				TicketTierLettering ticketTierLettering3 = (TicketTierLettering)(&obj13);
				num3 = intPtr;
				tMP_TextInfo5 = tMP_TextInfo3;
				ticketTierLettering3 = this;
				do
				{
					ticketTierLettering3 = (TicketTierLettering)(ticketTierLettering3 + 128);
					tMP_TextInfo5 = (TMP_TextInfo)(tMP_TextInfo5 + 128);
					_ = tMP_TextInfo5.textComponent;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v28 (TMPro.TMP_TextInfo)-60]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v28 (TMPro.TMP_TextInfo)-50]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v28 (TMPro.TMP_TextInfo)-40]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v28 (TMPro.TMP_TextInfo)-30]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v28 (TMPro.TMP_TextInfo)-20]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v28 (TMPro.TMP_TextInfo)-10]");
					_ = 0;
					num3--;
				}
				while ((nint)obj10 != meshInfo.Length);
				ticketTierLettering3 = (TicketTierLettering)(object)tMP_TextInfo5;
				((UnityEngine.Object)ticketTierLettering3).m_CachedPtr = (IntPtr)tMP_TextInfo5.textComponent;
				ticketTierLettering3.label = (TMP_Text)tMP_TextInfo5.spaceCount;
				ticketTierLettering3.uppercase = (byte)tMP_TextInfo5.pageCount != 0;
				_ = tMP_TextInfo5.wordInfo;
				_ = tMP_TextInfo5.lineInfo;
				_ = tMP_TextInfo5.meshInfo;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v28 (TMPro.TMP_TextInfo)+70]");
				_ = 0;
				object obj14 = obj15 + 2;
				TicketTierLettering ticketTierLettering4 = (TicketTierLettering)(&obj16);
				tMP_TextInfo = textInfo;
				ticketTierLettering4 = this;
				do
				{
					ticketTierLettering4 = (TicketTierLettering)(ticketTierLettering4 + 128);
					tMP_TextInfo = (TMP_TextInfo)(tMP_TextInfo + 128);
					_ = tMP_TextInfo.textComponent;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v819 @ rdx_v11 (TMPro.TMP_TextInfo)-60]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v819 @ rdx_v11 (TMPro.TMP_TextInfo)-50]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v819 @ rdx_v11 (TMPro.TMP_TextInfo)-40]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v819 @ rdx_v11 (TMPro.TMP_TextInfo)-30]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v819 @ rdx_v11 (TMPro.TMP_TextInfo)-20]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v819 @ rdx_v11 (TMPro.TMP_TextInfo)-10]");
					_ = 0;
				}
				while (obj14 != tMP_MeshInfo.normals);
				ticketTierLettering4 = (TicketTierLettering)(object)tMP_TextInfo;
				((UnityEngine.Object)ticketTierLettering4).m_CachedPtr = (IntPtr)tMP_TextInfo.textComponent;
				ticketTierLettering4.label = (TMP_Text)tMP_TextInfo.spaceCount;
				ticketTierLettering4.uppercase = (byte)tMP_TextInfo.pageCount != 0;
				_ = tMP_TextInfo.wordInfo;
				object obj17 = obj15 * 2;
				object obj18 = obj15 + obj17;
				_ = tMP_TextInfo.lineInfo;
				_ = tMP_TextInfo.meshInfo;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v819 @ rdx_v11 (TMPro.TMP_TextInfo)+70]");
				_ = 0;
				object obj19 = obj15 * 2;
				object obj20 = obj15 + obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v549 @ rbp_v7 (TMPro.TMP_MeshInfo)+20+v844 @ rcx_v23*4]");
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v549 @ rbp_v7 (TMPro.TMP_MeshInfo)+38+v842 @ rdx_v13*4]");
				object obj21 = num4 + 0;
				float num5 = (float)obj21 * 0.5f;
				float num6 = num5 / num;
				float num7 = num6 * num6;
				float num8 = 1f - num7;
				float num9 = archHeight * -2f;
				float num10 = num8 * archHeight;
				float num11 = num9 * num6;
				float num12 = num11 / num;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C4000");
				Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
				object obj22 = obj15 * 2;
				object obj23 = obj15 + obj22;
				object obj24 = obj23 * 4;
				object obj25 = obj24 + 32;
				object obj26 = obj25 + tMP_MeshInfo;
				bool flag3;
				do
				{
					Vector3 vector = (Quaternion)(&obj27) * (Vector3)(&obj28);
					nint num13 = (nint)typeof(Vector3);
					object obj29 = obj + obj30;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v644 @ rax_v40 (Il2CppClass<UnityEngine.Vector3>)+98]");
					object obj31 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v646 @ rcx_v28+20]");
					float num14 = 0f * num10;
					float num15 = (float)obj * num10;
					float num16 = (float)obj29 + num15;
					float num17 = num14 + vector.z;
					object obj32 = 0 + 1;
					obj26 = obj;
					object obj33 = obj26 + 12;
					flag3 = (nint)obj32 < 4;
					obj28 = obj;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v646 @ rcx_v28+18]");
					obj27 = 0;
					euler = (Vector3)0;
					obj28 = obj;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v646 @ rcx_v28+18]");
					obj27 = 0;
					obj26 = obj33;
				}
				while (flag3);
			}
			obj3++;
			obj2 += 376;
			obj4 = obj3;
		}
	}
}
