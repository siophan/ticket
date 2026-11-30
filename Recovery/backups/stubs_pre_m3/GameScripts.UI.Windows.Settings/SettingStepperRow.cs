using DG.Tweening;
using GameScripts.UI.Buttons;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	public abstract class SettingStepperRow : SettingRow
	{
		[SerializeField]
		private CubequadButton previousButton;

		[SerializeField]
		private CubequadButton nextButton;

		[SerializeField]
		private TMP_Text valueLabel;

		[SerializeField]
		private RectTransform choiceMarker;

		[SerializeField]
		[Unit(Units.Second)]
		private float markerMoveDuration;

		private Tween markerMove;

		protected abstract int ChoiceCount { get; }

		protected abstract int CurrentChoice { get; }

		protected virtual string CurrentLabel => null;

		private bool CanStep => false;

		protected abstract string GetChoiceLabel(int choice);

		protected abstract void Select(int choice);

		protected override void Start()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void SelectPrevious()
		{
		}

		private void SelectNext()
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

		private int Wrap(int choice)
		{
			return 0;
		}

		private void DeactivateArrowsWithNothingToStepTo()
		{
		}

		protected override void ShowValueNow()
		{
		}

		protected override void ShowValue()
		{
		}

		private float GetMarkerStart(int choice)
		{
			return 0f;
		}

		private void PlaceMarker(float start)
		{
		}
	}
}
