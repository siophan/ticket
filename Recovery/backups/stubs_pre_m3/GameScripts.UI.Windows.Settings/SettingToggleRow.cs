using System;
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
			public Color Track { get; private set; }

			[field: SerializeField]
			public Color Frame { get; private set; }

			[field: SerializeField]
			public Color Knob { get; private set; }

			[field: SerializeField]
			public Color KnobHighlight { get; private set; }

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

		[SerializeField]
		private LocalizedString onText;

		[SerializeField]
		private LocalizedString offText;

		[SerializeField]
		private SwitchLook onLook;

		[SerializeField]
		private SwitchLook offLook;

		[SerializeField]
		[Unit(Units.Second)]
		private float switchDuration;

		private Sequence switching;

		private bool IsOn => false;

		private SwitchLook CurrentLook => null;

		private string StateText => null;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Flip()
		{
		}

		public override void StepLeft()
		{
		}

		public override void StepRight()
		{
		}

		public override void Press()
		{
		}

		protected override void ShowValueNow()
		{
		}

		protected override void ShowValue()
		{
		}
	}
}
