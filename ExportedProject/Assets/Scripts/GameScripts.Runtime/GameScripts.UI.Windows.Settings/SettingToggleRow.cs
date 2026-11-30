using System;
using GameScripts.Services.SettingsService;
using DG.Tweening;
using GameScripts.UI.Buttons;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingToggleRow : SettingRow
	{
		[Serializable]
		private class SwitchLook
		{
			[field: SerializeField]
			public Color Track { get; private set; } = Color.white; // [recovered] ctor initializer

			[field: SerializeField]
			public Color Frame { get; private set; } = Color.white; // [recovered] ctor initializer

			[field: SerializeField]
			public Color Knob { get; private set; } = Color.white; // [recovered] ctor initializer

			[field: SerializeField]
			public Color KnobHighlight { get; private set; } = Color.white; // [recovered] ctor initializer

			[field: SerializeField]
			public float HandleX { get; private set; }
		}

		[SerializeField]
		private BaseButton switchButton;

		[SerializeField]
		private RectTransform handle;

		[SerializeField]
		private Graphic track;

		[SerializeField]
		private Graphic frame;

		[SerializeField]
		private Graphic knob;

		[SerializeField]
		private Graphic knobHighlight;

		[SerializeField]
		private TMP_Text stateLabel;

		// [recovered] ctor initializers (onText..switchDuration)
		[SerializeField]
		private LocalizedString onText = new LocalizedString();

		[SerializeField]
		private LocalizedString offText = new LocalizedString();

		[SerializeField]
		private SwitchLook onLook = new SwitchLook();

		[SerializeField]
		private SwitchLook offLook = new SwitchLook();

		[SerializeField]
		[Unit(Units.Second)]
		private float switchDuration = 0.15f;

		private Sequence switching;

		// [recovered]
		private bool IsOn
		{
			get
			{
				if (TracksAvailability && !IsAvailable)
				{
					return false;
				}
				return SettingsService.IsOn(Id);
			}
		}

		// [recovered]
		private SwitchLook CurrentLook => IsOn ? onLook : offLook;

		// [recovered]
		private string StateText
		{
			get
			{
				if (TracksAvailability && !IsAvailable)
				{
					return "-";
				}
				return (IsOn ? onText : offText).GetLocalizedString();
			}
		}

		// [recovered]
		private void OnEnable()
		{
			switchButton.OnClickUp += Flip;
		}

		// [recovered]
		private void OnDisable()
		{
			switchButton.OnClickUp -= Flip;
		}

		// [recovered]
		private void Flip()
		{
			if (IsAvailable)
			{
				SettingsService.SelectChoice(Id, SettingsService.IsOn(Id) ? 0 : 1);
			}
		}

		// [recovered]
		public override void StepLeft()
		{
			if (IsAvailable)
			{
				SettingsService.SelectChoice(Id, 0);
			}
		}

		// [recovered]
		public override void StepRight()
		{
			if (IsAvailable)
			{
				SettingsService.SelectChoice(Id, 1);
			}
		}

		// [recovered]
		public override void Press()
		{
			if (IsAvailable)
			{
				SettingsService.SelectChoice(Id, SettingsService.IsOn(Id) ? 0 : 1);
			}
		}

		// [recovered]
		protected override void ShowValueNow()
		{
			switching?.Kill();
			SwitchLook look = CurrentLook;
			handle.anchoredPosition = new Vector2(look.HandleX, handle.anchoredPosition.y);
			track.color = look.Track;
			frame.color = look.Frame;
			knob.color = look.Knob;
			knobHighlight.color = look.KnobHighlight;
			stateLabel.text = StateText;
		}

		// [recovered] (ease 9 = OutCubic on the handle move)
		protected override void ShowValue()
		{
			switching?.Kill();
			SwitchLook look = CurrentLook;
			stateLabel.text = StateText;
			switching = DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
				.Join(handle.DOAnchorPosX(look.HandleX, switchDuration).SetEase(Ease.OutCubic))
				.Join(track.DOColor(look.Track, switchDuration))
				.Join(frame.DOColor(look.Frame, switchDuration))
				.Join(knob.DOColor(look.Knob, switchDuration))
				.Join(knobHighlight.DOColor(look.KnobHighlight, switchDuration));
		}
	}
}
