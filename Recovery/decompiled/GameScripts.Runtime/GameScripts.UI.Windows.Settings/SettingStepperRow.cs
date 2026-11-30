using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings;

public abstract class SettingStepperRow : SettingRow
{
	private CubequadButton previousButton;

	private CubequadButton nextButton;

	private TMP_Text valueLabel;

	private RectTransform choiceMarker;

	private float markerMoveDuration = 0.15f;

	private Tween markerMove;

	protected abstract int ChoiceCount { get; }

	protected abstract int CurrentChoice { get; }

	protected virtual string CurrentLabel
	{
		get
		{
			//IL_0005: Expected I, but got Obj
			//IL_0014: Expected I, but got Obj
			//IL_0024: Expected Obj, but got I
			//IL_0034: Expected Obj, but got I
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+220] (should have been resolved before IL gen)");
			nint num2 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ r8_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+240]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ r8_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+248]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v17 @ r9_v1 (should have been resolved before IL gen)");
			/*Error: End of method reached without returning.*/;
		}
	}

	private bool CanStep
	{
		get
		{
			//IL_00cd: Expected I4, but got Obj
			//IL_0027: Expected I, but got Obj
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected Obj, but got Unknown
			if (base.SettingsService__BackingField != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				bool flag = default;
				if (!flag)
				{
					return flag;
				}
				nint num = (nint)this;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v55 @ rdx_v2 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
				object obj2 = default;
				object obj = obj2 - 1;
				object obj3 = obj2 ^ 1;
				object obj4 = obj2 ^ obj;
				object obj5 = obj3 & obj4;
				bool flag2 = (nint)obj5 < 0;
				bool flag3 = (nint)obj < 0;
				bool flag4 = obj == null;
				bool flag5 = flag3 == flag2;
				bool flag6 = !flag4;
				return flag6 & flag5;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	protected abstract string GetChoiceLabel(int choice);

	protected abstract void Select(int choice);

	protected override void Start()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0043: Expected I, but got Obj
		//IL_0064: Expected I, but got Obj
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
		object obj = default;
		if ((nint)obj <= 1)
		{
			CubequadButton cubequadButton = previousButton;
			nint num2 = (nint)cubequadButton;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v67 @ rdx_v6 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480] (should have been resolved before IL gen)");
			CubequadButton cubequadButton2 = nextButton;
			nint num3 = (nint)cubequadButton2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v85 @ rdx_v8 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480] (should have been resolved before IL gen)");
		}
		base.Start();
	}

	private void OnEnable()
	{
		Action value = SelectPrevious;
		previousButton.OnClickUp += value;
		Action value2 = SelectNext;
		nextButton.OnClickUp += value2;
	}

	private void OnDisable()
	{
		Action value = SelectPrevious;
		previousButton.OnClickUp -= value;
		Action value2 = SelectNext;
		nextButton.OnClickUp -= value2;
	}

	private void SelectPrevious()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0014: Expected I, but got Obj
		//IL_0023: Expected I, but got Obj
		//IL_0032: Expected I, but got Obj
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_006a: Expected Obj, but got I
		//IL_007a: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v6 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+220] (should have been resolved before IL gen)");
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v18 @ rdx_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
		nint num3 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v24 @ rdx_v5 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
		nint num4 = (nint)this;
		object obj2 = default;
		object obj = obj2 - 1;
		object obj4 = default;
		object obj3 = obj + obj4;
		object obj6 = default;
		object obj5 = obj3 % obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ r8_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+250]");
		object obj7 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ r8_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+258]");
		object obj8 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v39 @ rax_v8 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private void SelectNext()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0014: Expected I, but got Obj
		//IL_0023: Expected I, but got Obj
		//IL_0032: Expected I, but got Obj
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_006a: Expected Obj, but got I
		//IL_007a: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v6 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+220] (should have been resolved before IL gen)");
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v18 @ rdx_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
		nint num3 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v24 @ rdx_v5 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
		nint num4 = (nint)this;
		object obj2 = default;
		object obj = obj2 + 1;
		object obj4 = default;
		object obj3 = obj + obj4;
		object obj6 = default;
		object obj5 = obj3 % obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ r8_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+250]");
		object obj7 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ r8_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+258]");
		object obj8 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v39 @ rax_v8 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public override void StepLeft()
	{
		//IL_0028: Expected I, but got Obj
		//IL_0037: Expected I, but got Obj
		//IL_0046: Expected I, but got Obj
		//IL_0055: Expected I, but got Obj
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		if (CanStep)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v16 @ rdx_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+220] (should have been resolved before IL gen)");
			nint num2 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v31 @ rdx_v5 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
			nint num3 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v37 @ rdx_v7 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
			nint num4 = (nint)this;
			object obj2 = default;
			object obj = obj2 - 1;
			object obj4 = default;
			object obj3 = obj + obj4;
			object obj6 = default;
			object obj5 = obj3 % obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v43 @ r8_v4 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+250] (should have been resolved before IL gen)");
		}
	}

	public override void StepRight()
	{
		//IL_0028: Expected I, but got Obj
		//IL_0037: Expected I, but got Obj
		//IL_0046: Expected I, but got Obj
		//IL_0055: Expected I, but got Obj
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		if (CanStep)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v16 @ rdx_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+220] (should have been resolved before IL gen)");
			nint num2 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v31 @ rdx_v5 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
			nint num3 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v37 @ rdx_v7 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
			nint num4 = (nint)this;
			object obj2 = default;
			object obj = obj2 + 1;
			object obj4 = default;
			object obj3 = obj + obj4;
			object obj6 = default;
			object obj5 = obj3 % obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v43 @ r8_v4 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+250] (should have been resolved before IL gen)");
		}
	}

	public override void Press()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+1C0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+1C8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private int Wrap(int choice)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0014: Expected I, but got Obj
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0038: Expected I4, but got Obj
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v10 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v20 @ rdx_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
		object obj2 = default;
		object obj = obj2 + choice;
		object obj3 = default;
		return obj % obj3;
	}

	private void DeactivateArrowsWithNothingToStepTo()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0043: Expected I, but got Obj
		//IL_0064: Expected I, but got Obj
		//IL_0074: Expected Obj, but got I
		//IL_0084: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
		object obj = default;
		if ((nint)obj <= 1)
		{
			CubequadButton cubequadButton = previousButton;
			nint num2 = (nint)cubequadButton;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v39 @ rdx_v4 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480] (should have been resolved before IL gen)");
			CubequadButton cubequadButton2 = nextButton;
			nint num3 = (nint)cubequadButton2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rdx_v6 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rdx_v6 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+488]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v80 @ rax_v7 (should have been resolved before IL gen)");
		}
	}

	protected override void ShowValueNow()
	{
		//IL_0039: Expected I, but got Obj
		//IL_005a: Expected I, but got Obj
		//IL_0069: Expected I, but got Obj
		//IL_009a: Expected I, but got Obj
		if (markerMove != null)
		{
			TweenExtensions.Kill(markerMove);
		}
		nint num = (nint)this;
		TMP_Text tMP_Text = valueLabel;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v26 @ rdx_v2 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+230] (should have been resolved before IL gen)");
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v49 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		nint num3 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v55 @ rdx_v6 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+220] (should have been resolved before IL gen)");
		int choice = default;
		float markerStart = GetMarkerStart(choice);
		Vector2 vector = default;
		choiceMarker.anchorMin = vector;
		nint num4 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v177 @ rdx_v10 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
		object obj = default;
		if ((nint)obj > 1)
		{
		}
		choiceMarker.anchorMax = vector;
	}

	protected override void ShowValue()
	{
		//IL_001f: Expected I, but got Obj
		//IL_0040: Expected I, but got Obj
		//IL_007b: Expected I, but got Obj
		if (markerMove != null)
		{
			TweenExtensions.Kill(markerMove);
		}
		nint num = (nint)this;
		TMP_Text tMP_Text = valueLabel;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v50 @ rdx_v2 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+230] (should have been resolved before IL gen)");
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v68 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		DOGetter<float> getter = () =>
		{
			//IL_0014: Expected F4, but got VT
			Vector2 anchorMin = choiceMarker.anchorMin;
			return (float)anchorMin;
		};
		DOSetter<float> setter = PlaceMarker;
		nint num3 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v153 @ rdx_v7 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+220] (should have been resolved before IL gen)");
		int choice = default;
		float markerStart = GetMarkerStart(choice);
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(getter, setter, markerStart, markerMoveDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		markerMove = tween;
	}

	private float GetMarkerStart(int choice)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0056: Expected F4, but got I4
		//IL_0034: Expected I, but got Obj
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected I4, but got Unknown
		//IL_0050: Expected F4, but got I4
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v8 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
		object obj = default;
		if ((nint)obj > 0)
		{
			nint num2 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v33 @ rdx_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
			object obj2 = default;
			int num3 = choice / obj2;
			return num3;
		}
		return 0f;
	}

	private void PlaceMarker(float start)
	{
		//IL_0014: Expected I, but got Obj
		Vector2 vector = default;
		choiceMarker.anchorMin = vector;
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v89 @ rdx_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.SettingStepperRow>)+210] (should have been resolved before IL gen)");
		object obj = default;
		if ((nint)obj > 1)
		{
		}
		choiceMarker.anchorMax = vector;
	}

	protected SettingStepperRow()
	{
		base.unavailableAlpha = 0.35f;
		base.availabilityFadeDuration = 0.15f;
		((MonoBehaviour)this)._002Ector();
	}

	private float _003CShowValue_003Eb__27_0()
	{
		//IL_0014: Expected F4, but got VT
		Vector2 anchorMin = choiceMarker.anchorMin;
		return (float)anchorMin;
	}
}
