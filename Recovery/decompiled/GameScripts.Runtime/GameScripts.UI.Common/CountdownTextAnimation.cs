using System;
using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.AttractAttentionAnimations;
using TMPro;

namespace GameScripts.UI.Common;

public class CountdownTextAnimation : AttractAnimation
{
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public int value;

		public CountdownTextAnimation _003C_003E4__this;

		internal void _003CStartAnimation_003Eb__0()
		{
			//IL_0049: Expected I4, but got Obj
			//IL_006c: Expected I, but got Obj
			//IL_009f: Expected I, but got Obj
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392942F]");
			if ((nint)0 == 0)
			{
				_ = 1;
			}
			CountdownTextAnimation countdownTextAnimation = _003C_003E4__this;
			TMP_Text text = countdownTextAnimation.text;
			object obj = default;
			object arg = (int)obj;
			string text2 = $"{arg}";
			nint num = (nint)text;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v127 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
			CountdownTextAnimation countdownTextAnimation2 = _003C_003E4__this;
			AttractAnimationPopup popupAnimation = countdownTextAnimation2.popupAnimation;
			nint num2 = (nint)popupAnimation;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v129 @ rdx_v5 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationPopup>)+180] (should have been resolved before IL gen)");
		}
	}

	private TMP_Text text;

	private AttractAnimationPopup popupAnimation;

	public override void StartAnimation()
	{
		//IL_005d: Invalid comparison between F8 and I4
		//IL_010d: Expected I, but got Obj
		//IL_0099: Expected I4, but got F8
		//IL_00f3: Invalid comparison between F8 and I4
		base.StartAnimation();
		int num = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		double num2 = Math.Ceiling(duration);
		if (num2 > 0.0)
		{
			double num3 = num2;
			Sequence s2 = default;
			do
			{
				_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass2_0();
				CS_0024_003C_003E8__locals4._003C_003E4__this = this;
				CS_0024_003C_003E8__locals4.value = (int)num3;
				TweenCallback callback = () =>
				{
					//IL_0049: Expected I4, but got Obj
					//IL_006c: Expected I, but got Obj
					//IL_009f: Expected I, but got Obj
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392942F]");
					if ((nint)0 == 0)
					{
						_ = 1;
					}
					CountdownTextAnimation countdownTextAnimation = CS_0024_003C_003E8__locals4._003C_003E4__this;
					TMP_Text tMP_Text = countdownTextAnimation.text;
					object obj = default;
					object arg = (int)obj;
					string text = $"{arg}";
					nint num5 = (nint)tMP_Text;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v127 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
					CountdownTextAnimation countdownTextAnimation2 = CS_0024_003C_003E8__locals4._003C_003E4__this;
					AttractAnimationPopup attractAnimationPopup = countdownTextAnimation2.popupAnimation;
					nint num6 = (nint)attractAnimationPopup;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v129 @ rdx_v5 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationPopup>)+180] (should have been resolved before IL gen)");
				};
				Sequence s = TweenSettingsExtensions.AppendCallback(s2, callback);
				Sequence sequence2 = TweenSettingsExtensions.AppendInterval(s, 1f);
				num3--;
			}
			while (num3 > 0.0);
		}
		nint num4 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v165 @ rax_v11 (Il2CppClass<GameScripts.UI.Common.CountdownTextAnimation>)+198]");
		TweenCallback tweenCallback = new TweenCallback(this, (IntPtr)0);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public override void StopAnimation()
	{
		//IL_0030: Expected I, but got Obj
		//IL_0040: Expected Obj, but got I
		//IL_0050: Expected Obj, but got I
		while (true)
		{
			base.StopAnimation();
			int num = DOTween.Kill(tweenId);
			TMP_Text tMP_Text = text;
			nint num2 = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+538]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v66 @ rax_v6 (should have been resolved before IL gen)");
		}
	}
}
