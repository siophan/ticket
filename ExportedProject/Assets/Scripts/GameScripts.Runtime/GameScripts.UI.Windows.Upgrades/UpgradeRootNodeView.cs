using System;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Upgrades;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Upgrades
{
	public class UpgradeRootNodeView : MonoBehaviour, IInjectable, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
	{
		[SerializeField]
		private Image icon;

		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private CanvasGroup hoverGlow;

		[SerializeField]
		private float hoverDuration = 0.12f; // [recovered]

		private IInputService inputService;

		private RectTransform rectTransform;

		private Tween hover;

		private UpgradeCardConfig root;

		private bool isHovered;

		private bool isPointerOver;

		private bool isSelected;

		// [recovered]
		public RectTransform RectTransform => rectTransform ? rectTransform : (rectTransform = (RectTransform)transform);

		public event Action<UpgradeRootNodeView> OnHoverStarted; // [recovered]

		public event Action<UpgradeRootNodeView> OnHoverEnded; // [recovered]

		[Inject]
		private void Construct(IConfigsProvider configsProvider, IInputService inputService)
		{
			// [recovered]
			this.inputService = inputService;
			root = configsProvider.GetConfig<UpgradesConfig>().Root;
			ShowPictureAndName();
			LocalizationSettings.SelectedLocaleChanged += ShowNameInLanguage;
		}

		private void OnDestroy()
		{
			// [recovered]
			LocalizationSettings.SelectedLocaleChanged -= ShowNameInLanguage;
		}

		private void ShowPictureAndName()
		{
			// [recovered]
			icon.sprite = root.Icon;
			icon.enabled = root.Icon != null;
			label.text = root.Label.GetLocalizedStringOrEmpty();
		}

		private void ShowNameInLanguage(Locale language)
		{
			// [recovered]
			ShowPictureAndName();
		}

		private void OnEnable()
		{
			// [recovered]
			inputService.OnSchemeChanged += FollowHoverForScheme;
		}

		private void OnDisable()
		{
			// [recovered]
			inputService.OnSchemeChanged -= FollowHoverForScheme;
			if (hover != null)
			{
				hover.Kill();
			}
			isHovered = false;
			isSelected = false;
			hoverGlow.alpha = 0f;
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			// [recovered]
			isPointerOver = true;
			FollowHover();
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			// [recovered]
			isPointerOver = false;
			FollowHover();
		}

		public void OnSelect(BaseEventData eventData)
		{
			// [recovered]
			isSelected = true;
			FollowHover();
		}

		public void OnDeselect(BaseEventData eventData)
		{
			// [recovered]
			isSelected = false;
			FollowHover();
		}

		private void FollowHoverForScheme(ControlScheme scheme)
		{
			// [recovered]
			FollowHover();
		}

		private void FollowHover()
		{
			// [recovered] gamepad follows selection, mouse follows the pointer
			bool shouldHover = inputService.IsUsingGamepad ? isSelected : isPointerOver;
			if (shouldHover == isHovered)
			{
				return;
			}
			if (shouldHover)
			{
				StartHover();
			}
			else
			{
				EndHover();
			}
		}

		private void StartHover()
		{
			// [recovered]
			isHovered = true;
			FadeHoverGlow(1f);
			OnHoverStarted?.Invoke(this);
		}

		private void EndHover()
		{
			// [recovered]
			isHovered = false;
			FadeHoverGlow(0f);
			OnHoverEnded?.Invoke(this);
		}

		private void FadeHoverGlow(float alpha)
		{
			// [recovered]
			if (hover != null)
			{
				hover.Kill();
			}
			hover = hoverGlow.DOFade(alpha, hoverDuration).SetUpdate(true);
		}
	}
}
