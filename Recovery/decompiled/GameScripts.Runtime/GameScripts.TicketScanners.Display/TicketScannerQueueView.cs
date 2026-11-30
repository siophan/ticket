using Cpp2ILInjected;
using GameScripts.AttractAttentionAnimations;
using TMPro;
using UnityEngine;

namespace GameScripts.TicketScanners.Display;

public class TicketScannerQueueView : MonoBehaviour
{
	private TMP_Text fillText;

	private AttractAnimation pulse;

	private string format;

	private Color fullColor;

	private Color? roomColor;

	public void Fill(int taken, int capacity)
	{
		//IL_000b: Invalid comparison between VT and I4
		//IL_00fb: Expected I4, but got Obj
		//IL_0108: Expected I4, but got Obj
		//IL_0074: Expected I, but got Obj
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00d0: Expected VT, but got Obj
		//IL_0039: Expected I, but got Obj
		//IL_0058: Expected VT, but got I4
		//IL_00dd: Expected I, but got Obj
		if ((Color)roomColor == (Color)(object)0)
		{
			TMP_Text tMP_Text = fillText;
			nint num = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v84 @ r8_v11 (Il2CppClass<TMPro.TMP_Text>)+290] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DBE0");
			roomColor = (Color?)(object)0;
			_ = 0;
			object obj2 = default;
			object obj = obj2;
		}
		TMP_Text tMP_Text2 = fillText;
		object obj3 = default;
		object arg = (int)obj3;
		object obj4 = default;
		object arg2 = (int)obj4;
		string text = string.Format(format, arg, arg2);
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v194 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text3 = fillText;
		if (taken >= capacity)
		{
			Color color = fullColor;
		}
		else
		{
			object obj5 = this + 72;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
			object obj6 = default;
			Color color = (Color)obj6;
		}
		nint num3 = (nint)tMP_Text3;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v258 @ r8_v8 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
	}

	public void Pulse()
	{
		//IL_0017: Expected I, but got Obj
		//IL_0027: Expected Obj, but got I
		//IL_0037: Expected Obj, but got I
		AttractAnimation attractAnimation = pulse;
		nint num = (nint)attractAnimation;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+180]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+188]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public TicketScannerQueueView()
	{
		//IL_0050: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392960F]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		format = "{0}/{1}";
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53990]");
		fullColor = (Color)0;
		base._002Ector();
	}
}
