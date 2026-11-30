using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Settings;

public class SettingToggleRow : SettingRow
{
	[Serializable]
	private class SwitchLook
	{
		private Color Track__BackingField;

		private Color Frame__BackingField;

		private Color Knob__BackingField;

		private Color KnobHighlight__BackingField;

		public unsafe Color Track
		{
			get
			{
				//IL_000f: Expected F4, but got VT
				//IL_000a: Expected native int or pointer, but got VT
				Color color = default;
				((Color*)(nint)color)->r = (float)Track__BackingField;
				return color;
			}
			private set
			{
				//IL_000f: Expected VT, but got F4
				Track__BackingField = (Color)value.r;
			}
		}

		public unsafe Color Frame
		{
			get
			{
				//IL_000f: Expected F4, but got VT
				//IL_000a: Expected native int or pointer, but got VT
				Color color = default;
				((Color*)(nint)color)->r = (float)Frame__BackingField;
				return color;
			}
			private set
			{
				//IL_000f: Expected VT, but got F4
				Frame__BackingField = (Color)value.r;
			}
		}

		public unsafe Color Knob
		{
			get
			{
				//IL_000f: Expected F4, but got VT
				//IL_000a: Expected native int or pointer, but got VT
				Color color = default;
				((Color*)(nint)color)->r = (float)Knob__BackingField;
				return color;
			}
			private set
			{
				//IL_000f: Expected VT, but got F4
				Knob__BackingField = (Color)value.r;
			}
		}

		public unsafe Color KnobHighlight
		{
			get
			{
				//IL_000f: Expected F4, but got VT
				//IL_000a: Expected native int or pointer, but got VT
				Color color = default;
				((Color*)(nint)color)->r = (float)KnobHighlight__BackingField;
				return color;
			}
			private set
			{
				//IL_000f: Expected VT, but got F4
				KnobHighlight__BackingField = (Color)value.r;
			}
		}

		public float HandleX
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

		public SwitchLook()
		{
			//IL_0012: Expected VT, but got I
			//IL_0024: Expected VT, but got I
			//IL_0036: Expected VT, but got I
			//IL_0048: Expected VT, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
			Track__BackingField = (Color)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
			Frame__BackingField = (Color)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
			Knob__BackingField = (Color)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
			KnobHighlight__BackingField = (Color)0;
			base._002Ector();
		}
	}

	private BaseButton switchButton;

	private RectTransform handle;

	private Graphic track;

	private Graphic frame;

	private Graphic knob;

	private Graphic knobHighlight;

	private TMP_Text stateLabel;

	private LocalizedString onText;

	private LocalizedString offText;

	private SwitchLook onLook;

	private SwitchLook offLook;

	private float switchDuration;

	private Sequence switching;

	private bool IsOn
	{
		get
		{
			//IL_0063: Expected I4, but got Obj
			if (base.trackAvailability)
			{
				if (base.SettingsService__BackingField == null)
				{
					goto IL_0055;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				bool flag = default;
				if (!flag)
				{
					return flag;
				}
			}
			if (base.SettingsService__BackingField != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				bool result = default;
				return result;
			}
			goto IL_0055;
			IL_0055:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private SwitchLook CurrentLook
	{
		get
		{
			if (IsOn)
			{
				return onLook;
			}
			return offLook;
		}
	}

	private string StateText
	{
		get
		{
			//IL_0080: Expected Obj, but got I4
			//IL_00b6: Expected Obj, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929367]");
			if ((nint)0 == 0)
			{
				_ = 1;
			}
			if (base.trackAvailability)
			{
				if (base.SettingsService__BackingField == null)
				{
					goto IL_00bf;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj = default;
				if (obj == null)
				{
					return "-";
				}
			}
			bool isOn = IsOn;
			object obj2 = (isOn ? 1 : 0) ^ 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Windows.Settings.SettingToggleRow)+80+v98 @ rax_v7*8]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Windows.Settings.SettingToggleRow)+80+v98 @ rax_v7*8]");
				return ((LocalizedString)0).GetLocalizedString();
			}
			goto IL_00bf;
			IL_00bf:
			return (string)(object)new NullReferenceException();
		}
	}

	private void OnEnable()
	{
		Action value = Flip;
		switchButton.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = Flip;
		switchButton.OnClickUp -= value;
	}

	private void Flip()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015BC0");
		}
	}

	public override void StepLeft()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015BC0");
		}
	}

	public override void StepRight()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015BC0");
		}
	}

	public override void Press()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015BC0");
		}
	}

	protected override void ShowValueNow()
	{
		//IL_004c: Expected Obj, but got I4
		//IL_005c: Expected Obj, but got I
		//IL_009b: Expected I, but got Obj
		//IL_00bc: Expected I, but got Obj
		//IL_00dd: Expected I, but got Obj
		//IL_00fe: Expected I, but got Obj
		//IL_0129: Expected I, but got Obj
		if (switching != null)
		{
			TweenExtensions.Kill(switching);
		}
		bool isOn = IsOn;
		object obj = (isOn ? 1 : 0) ^ 1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Windows.Settings.SettingToggleRow)+90+v35 @ rax_v4*8]");
		object obj2 = 0;
		Vector2 anchoredPosition = handle.anchoredPosition;
		Vector2 anchoredPosition2 = default;
		handle.anchoredPosition = anchoredPosition2;
		Graphic graphic = track;
		nint num = (nint)graphic;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v225 @ r8_v4 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
		Graphic graphic2 = frame;
		nint num2 = (nint)graphic2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v227 @ r8_v6 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
		Graphic graphic3 = knob;
		nint num3 = (nint)graphic3;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v229 @ r8_v8 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
		Graphic graphic4 = knobHighlight;
		nint num4 = (nint)graphic4;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v231 @ r8_v10 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
		TMP_Text tMP_Text = stateLabel;
		string stateText = StateText;
		nint num5 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v235 @ r8_v12 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	protected unsafe override void ShowValue()
	{
		//IL_003c: Expected Obj, but got I4
		//IL_004c: Expected Obj, but got I
		//IL_0063: Expected I, but got Obj
		//IL_00c5: Expected F4, but got I
		//IL_00ff: Expected VT, but got Ref
		//IL_012f: Expected VT, but got Ref
		//IL_015f: Expected VT, but got Ref
		//IL_018e: Expected VT, but got Ref
		if (switching != null)
		{
			TweenExtensions.Kill(switching);
		}
		bool isOn = IsOn;
		TMP_Text tMP_Text = stateLabel;
		object obj = (isOn ? 1 : 0) ^ 1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Windows.Settings.SettingToggleRow)+90+v55 @ rax_v5*8]");
		object obj2 = 0;
		string stateText = StateText;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v68 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		RectTransform target = handle;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rsi_v1+50]");
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTweenModuleUI.DOAnchorPosX(target, 0f, switchDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Sequence s2 = default;
		Tween t = default;
		Sequence s = TweenSettingsExtensions.Join(s2, t);
		object obj3 = default;
		TweenerCore<Color, Color, ColorOptions> t2 = DOTweenModuleUI.DOColor(track, (Color)(&obj3), switchDuration);
		Sequence s3 = TweenSettingsExtensions.Join(s, t2);
		TweenerCore<Color, Color, ColorOptions> t3 = DOTweenModuleUI.DOColor(frame, (Color)(&obj3), switchDuration);
		Sequence s4 = TweenSettingsExtensions.Join(s3, t3);
		TweenerCore<Color, Color, ColorOptions> t4 = DOTweenModuleUI.DOColor(knob, (Color)(&obj3), switchDuration);
		Sequence s5 = TweenSettingsExtensions.Join(s4, t4);
		TweenerCore<Color, Color, ColorOptions> t5 = DOTweenModuleUI.DOColor(knobHighlight, (Color)(&obj3), switchDuration);
		Sequence sequence2 = TweenSettingsExtensions.Join(s5, t5);
		switching = sequence2;
	}

	public SettingToggleRow()
	{
		//IL_0041: Expected VT, but got I
		//IL_0056: Expected VT, but got I
		//IL_006b: Expected VT, but got I
		//IL_0080: Expected VT, but got I
		//IL_00ae: Expected VT, but got I
		//IL_00c3: Expected VT, but got I
		//IL_00d8: Expected VT, but got I
		//IL_00ed: Expected VT, but got I
		LocalizedString localizedString = new LocalizedString();
		onText = localizedString;
		offText = new LocalizedString();
		SwitchLook switchLook = new SwitchLook();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		switchLook.Track__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		switchLook.Frame__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		switchLook.Knob__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		switchLook.KnobHighlight__BackingField = (Color)0;
		onLook = switchLook;
		SwitchLook switchLook2 = new SwitchLook();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		switchLook2.Track__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		switchLook2.Frame__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		switchLook2.Knob__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		switchLook2.KnobHighlight__BackingField = (Color)0;
		offLook = switchLook2;
		switchDuration = 0.15f;
		base.unavailableAlpha = 0.35f;
		base.availabilityFadeDuration = 0.15f;
		((MonoBehaviour)this)._002Ector();
	}
}
