using Cpp2ILInjected;
using GameScripts.AttractAttentionAnimations;
using GameScripts.UI.Common;
using TMPro;

namespace GameScripts.Tickets;

public class TicketStackCounterView : UIPanel
{
	private TMP_Text countText;

	private AttractAnimation pulse;

	private string format;

	private string waitingFormat;

	public void Show(int count, int capacity, int waiting)
	{
		//IL_0016: Expected I4, but got Obj
		//IL_00b3: Expected I, but got Obj
		//IL_0071: Expected I4, but got Obj
		int num = default;
		object arg = num;
		object obj = default;
		object arg2 = (int)obj;
		string text = string.Format(format, arg, arg2);
		TMP_Text tMP_Text = countText;
		bool flag = waiting <= 0;
		string text2 = text;
		if (!flag)
		{
			object obj2 = default;
			object arg3 = (int)obj2;
			string text3 = string.Format(waitingFormat, arg3);
			string text4 = text + text3;
			text2 = text4;
		}
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v84 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		ShowRoot();
	}

	public void HideNow()
	{
		HideRootNow();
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

	public TicketStackCounterView()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839295E1]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		format = "{0}/{1}";
		waitingFormat = " +{0}";
		base._002Ector();
	}
}
