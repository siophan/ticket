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
		private float markerMoveDuration = 0.15f; // [recovered] ctor initializer

		private Tween markerMove;

		protected abstract int ChoiceCount { get; }

		protected abstract int CurrentChoice { get; }

		// [recovered]
		protected virtual string CurrentLabel => GetChoiceLabel(CurrentChoice);

		// [recovered]
		private bool CanStep => IsAvailable && ChoiceCount > 1;

		protected abstract string GetChoiceLabel(int choice);

		protected abstract void Select(int choice);

		// [recovered]
		protected override void Start()
		{
			DeactivateArrowsWithNothingToStepTo();
			base.Start();
		}

		// [recovered]
		private void OnEnable()
		{
			previousButton.OnClickUp += SelectPrevious;
			nextButton.OnClickUp += SelectNext;
		}

		// [recovered]
		private void OnDisable()
		{
			previousButton.OnClickUp -= SelectPrevious;
			nextButton.OnClickUp -= SelectNext;
		}

		// [recovered]
		private void SelectPrevious()
		{
			Select(Wrap(CurrentChoice - 1));
		}

		// [recovered]
		private void SelectNext()
		{
			Select(Wrap(CurrentChoice + 1));
		}

		// [recovered]
		public override void StepLeft()
		{
			if (CanStep)
			{
				Select(Wrap(CurrentChoice - 1));
			}
		}

		// [recovered]
		public override void StepRight()
		{
			if (CanStep)
			{
				Select(Wrap(CurrentChoice + 1));
			}
		}

		// [recovered]
		public override void Press()
		{
			StepRight();
		}

		// [recovered]
		private int Wrap(int choice)
		{
			return (choice + ChoiceCount) % ChoiceCount;
		}

		// [recovered]
		private void DeactivateArrowsWithNothingToStepTo()
		{
			if (ChoiceCount <= 1)
			{
				previousButton.Deactivate();
				nextButton.Deactivate();
			}
		}

		// [recovered]
		protected override void ShowValueNow()
		{
			markerMove?.Kill();
			valueLabel.text = CurrentLabel;
			PlaceMarker(GetMarkerStart(CurrentChoice));
		}

		// [recovered] (ease 9 = OutCubic)
		protected override void ShowValue()
		{
			markerMove?.Kill();
			valueLabel.text = CurrentLabel;
			markerMove = DOTween.To(() => choiceMarker.anchorMin.x, PlaceMarker, GetMarkerStart(CurrentChoice), markerMoveDuration).SetEase(Ease.OutCubic).SetUpdate(true).SetLink(gameObject);
		}

		// [recovered]
		private float GetMarkerStart(int choice)
		{
			if (ChoiceCount > 0)
			{
				return (float)choice / (float)ChoiceCount;
			}
			return 0f;
		}

		// [recovered]
		private void PlaceMarker(float start)
		{
			choiceMarker.anchorMin = new Vector2(start, 0f);
			choiceMarker.anchorMax = new Vector2(start + 1f / (float)Mathf.Max(ChoiceCount, 1), 1f);
		}
	}
}
