using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.AttractAttentionAnimations;
using TMPro;

namespace GameScripts.UI.Common;

public class LoadingTextAnimation : AttractAnimation
{
	private TMP_Text text;

	private string loadingText;

	public override void StartAnimation()
	{
		base.StartAnimation();
		int num = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		TweenCallback callback = () =>
		{
			//IL_0017: Expected I, but got Obj
			//IL_0031: Expected Obj, but got I
			//IL_0041: Expected Obj, but got I
			TMP_Text tMP_Text = this.text;
			nint num2 = (nint)tMP_Text;
			string text = loadingText;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+530]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+538]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v15 @ rax_v2 (should have been resolved before IL gen)");
			/*Error: End of method reached without returning.*/;
		};
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.AppendCallback(s2, callback);
		Sequence s3 = TweenSettingsExtensions.AppendInterval(s, delay);
		TweenCallback callback2 = () =>
		{
			//IL_003b: Expected I, but got Obj
			//IL_004b: Expected Obj, but got I
			//IL_005b: Expected Obj, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929458]");
			if ((nint)0 == 0)
			{
				_ = 1;
			}
			while (true)
			{
				TMP_Text tMP_Text = this.text;
				string text = loadingText + ".";
				nint num2 = (nint)tMP_Text;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+538]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v47 @ r9_v1 (should have been resolved before IL gen)");
			}
		};
		Sequence s4 = TweenSettingsExtensions.AppendCallback(s3, callback2);
		Sequence s5 = TweenSettingsExtensions.AppendInterval(s4, delay);
		TweenCallback callback3 = () =>
		{
			//IL_003b: Expected I, but got Obj
			//IL_004b: Expected Obj, but got I
			//IL_005b: Expected Obj, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929459]");
			if ((nint)0 == 0)
			{
				_ = 1;
			}
			while (true)
			{
				TMP_Text tMP_Text = this.text;
				string text = loadingText + "..";
				nint num2 = (nint)tMP_Text;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+538]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v47 @ r9_v1 (should have been resolved before IL gen)");
			}
		};
		Sequence s6 = TweenSettingsExtensions.AppendCallback(s5, callback3);
		Sequence s7 = TweenSettingsExtensions.AppendInterval(s6, delay);
		TweenCallback callback4 = () =>
		{
			//IL_003b: Expected I, but got Obj
			//IL_004b: Expected Obj, but got I
			//IL_005b: Expected Obj, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392945A]");
			if ((nint)0 == 0)
			{
				_ = 1;
			}
			while (true)
			{
				TMP_Text tMP_Text = this.text;
				string text = loadingText + "...";
				nint num2 = (nint)tMP_Text;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+538]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v47 @ r9_v1 (should have been resolved before IL gen)");
			}
		};
		Sequence s8 = TweenSettingsExtensions.AppendCallback(s7, callback4);
		Sequence sequence2 = TweenSettingsExtensions.AppendInterval(s8, delay);
	}

	public override void StopAnimation()
	{
		//IL_0030: Expected I, but got Obj
		//IL_004a: Expected Obj, but got I
		//IL_005a: Expected Obj, but got I
		while (true)
		{
			base.StopAnimation();
			int num = DOTween.Kill(tweenId);
			TMP_Text tMP_Text = this.text;
			nint num2 = (nint)tMP_Text;
			string text = loadingText;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+538]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v64 @ rax_v6 (should have been resolved before IL gen)");
		}
	}

	public LoadingTextAnimation()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929457]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		loadingText = "Loading";
		base._002Ector();
	}

	private void _003CStartAnimation_003Eb__2_0()
	{
		//IL_0017: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		//IL_0041: Expected Obj, but got I
		TMP_Text tMP_Text = this.text;
		nint num = (nint)tMP_Text;
		string text = loadingText;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+530]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+538]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v15 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private void _003CStartAnimation_003Eb__2_1()
	{
		//IL_003b: Expected I, but got Obj
		//IL_004b: Expected Obj, but got I
		//IL_005b: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929458]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		while (true)
		{
			TMP_Text tMP_Text = this.text;
			string text = loadingText + ".";
			nint num = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+538]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v47 @ r9_v1 (should have been resolved before IL gen)");
		}
	}

	private void _003CStartAnimation_003Eb__2_2()
	{
		//IL_003b: Expected I, but got Obj
		//IL_004b: Expected Obj, but got I
		//IL_005b: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929459]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		while (true)
		{
			TMP_Text tMP_Text = this.text;
			string text = loadingText + "..";
			nint num = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+538]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v47 @ r9_v1 (should have been resolved before IL gen)");
		}
	}

	private void _003CStartAnimation_003Eb__2_3()
	{
		//IL_003b: Expected I, but got Obj
		//IL_004b: Expected Obj, but got I
		//IL_005b: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392945A]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		while (true)
		{
			TMP_Text tMP_Text = this.text;
			string text = loadingText + "...";
			nint num = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+538]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v47 @ r9_v1 (should have been resolved before IL gen)");
		}
	}
}
