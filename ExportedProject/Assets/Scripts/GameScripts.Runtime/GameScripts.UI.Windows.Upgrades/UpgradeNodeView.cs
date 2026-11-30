using System;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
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
	public class UpgradeNodeView : MonoBehaviour, IInjectable, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
	{
		[Serializable]
		private class NodeLook
		{
			[field: SerializeField]
			public Color Fill { get; private set; } = Color.white; // [recovered]

			[field: SerializeField]
			public Color Sheen { get; private set; } = new Color(0f, 0f, 0f, 0f); // [recovered]

			[field: SerializeField]
			public Color Rim { get; private set; } = Color.white; // [recovered]

			[field: SerializeField]
			public Color Inset { get; private set; } = Color.white; // [recovered]

			[field: SerializeField]
			public Color Icon { get; private set; } = Color.white; // [recovered]

			[field: SerializeField]
			public Color Label { get; private set; } = Color.white; // [recovered]

			[field: SerializeField]
			public float WindowAlpha { get; private set; }

			[field: SerializeField]
			public float CheckAlpha { get; private set; }

			[field: SerializeField]
			public float LockAlpha { get; private set; }

			[field: SerializeField]
			public float BadgeAlpha { get; private set; } = 1f; // [recovered]
		}

		[SerializeField]
		private Image icon;

		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private CanvasGroup window;

		[SerializeField]
		private CanvasGroup check;

		[SerializeField]
		private CanvasGroup lockMark;

		[SerializeField]
		private TMP_Text priceLabel;

		[SerializeField]
		private CanvasGroup priceBadge;

		[SerializeField]
		private Graphic fill;

		[SerializeField]
		private Graphic sheen;

		[SerializeField]
		private Graphic rim;

		[SerializeField]
		private Graphic inset;

		[SerializeField]
		private CanvasGroup hoverGlow;

		[SerializeField]
		private ulong shortPriceFrom = 1000uL; // [recovered]

		[SerializeField]
		private Color priceColor = Color.white; // [recovered]

		[SerializeField]
		private Color shortPriceColor = Color.red; // [recovered]

		[SerializeField]
		private float affordableGlow = 0.75f; // [recovered]

		[SerializeField]
		private NodeLook ownedLook = new NodeLook(); // [recovered]

		[SerializeField]
		private NodeLook onSaleLook = new NodeLook(); // [recovered]

		[SerializeField]
		private NodeLook outOfReachLook = new NodeLook(); // [recovered]

		[SerializeField]
		private NodeLook fullGameLook = new NodeLook(); // [recovered]

		[SerializeField]
		private float lookDuration = 0.25f; // [recovered]

		[SerializeField]
		private float hoverDuration = 0.12f; // [recovered]

		[SerializeField]
		private float purchasePunch = 0.18f; // [recovered]

		[SerializeField]
		private float refusalShake = 5f; // [recovered]

		private IUpgradesService upgradesService;

		private IInputService inputService;

		private RectTransform rectTransform;

		private Selectable selectable;

		private Navigation releasedNavigation;

		private Sequence lookChange;

		private Tween hover;

		private Tween motion;

		private bool isRefreshed;

		private bool isHovered;

		private bool isPointerOver;

		private bool isSelected;

		private bool isFocusHeld;

		[field: SerializeField]
		public UpgradeRank Rank { get; private set; }

		public UpgradeRankState State { get; private set; }

		public bool IsAffordableOnSale { get; private set; }

		public UpgradeRankConfig Config { get; private set; }

		// [recovered]
		public RectTransform RectTransform => rectTransform ? rectTransform : (rectTransform = (RectTransform)transform);

		// [recovered]
		private Selectable Selectable => selectable ? selectable : (selectable = GetComponent<Selectable>());

		// [recovered]
		private float RestingGlow => IsAffordableOnSale ? affordableGlow : 0f;

		public event Action<UpgradeNodeView> OnHoverStarted; // [recovered]

		public event Action<UpgradeNodeView> OnHoverEnded; // [recovered]

		[Inject]
		private void Construct(IUpgradesService upgradesService, IInputService inputService, IConfigsProvider configsProvider)
		{
			// [recovered]
			this.upgradesService = upgradesService;
			this.inputService = inputService;
			Config = configsProvider.GetConfig<UpgradesConfig>().GetRank(Rank);
			ShowPictureOrName();
			priceLabel.text = GetShortPrice(Config.Price);
			LocalizationSettings.SelectedLocaleChanged += ShowInLanguage;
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
			CompleteMotion();
		}

		private void OnDestroy()
		{
			// [recovered]
			LocalizationSettings.SelectedLocaleChanged -= ShowInLanguage;
			if (lookChange != null)
			{
				lookChange.Kill();
			}
			if (motion != null)
			{
				motion.Kill();
			}
		}

		public void HoldFocus()
		{
			// [recovered] navigation is switched off (all-zero Navigation = Mode.None) while the focus is held
			if (!isFocusHeld)
			{
				isFocusHeld = true;
				releasedNavigation = Selectable.navigation;
				Selectable.navigation = default(Navigation);
			}
		}

		public void ReleaseFocus()
		{
			// [recovered]
			if (isFocusHeld)
			{
				isFocusHeld = false;
				Selectable.navigation = releasedNavigation;
			}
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
			FadeHoverGlow(RestingGlow);
			OnHoverEnded?.Invoke(this);
		}

		public void Refresh()
		{
			// [recovered]
			UpgradeRankState state = upgradesService.GetState(Rank);
			bool changed = isRefreshed && state != State;
			State = state;
			IsAffordableOnSale = state == UpgradeRankState.OnSale && upgradesService.IsAffordable(Rank);
			isRefreshed = true;
			if (!changed)
			{
				ShowLookNow(GetLook(state));
				ShowAffordability();
				return;
			}
			ChangeLook(GetLook(state));
			ShowAffordability();
			if (state == UpgradeRankState.Owned)
			{
				PunchOnPurchase();
			}
		}

		public void RefreshAffordability()
		{
			// [recovered]
			bool affordable = State == UpgradeRankState.OnSale && upgradesService.IsAffordable(Rank);
			if (isRefreshed && affordable != IsAffordableOnSale)
			{
				IsAffordableOnSale = affordable;
				ShowAffordability();
			}
		}

		private void ShowAffordability()
		{
			// [recovered] an on-sale node the player cannot afford shows its price in shortPriceColor
			priceLabel.color = State == UpgradeRankState.OnSale && !IsAffordableOnSale ? shortPriceColor : priceColor;
			if (!isHovered)
			{
				FadeHoverGlow(RestingGlow);
			}
		}

		private void ShowPictureOrName()
		{
			// [recovered]
			bool hasIcon = Config.Icon != null;
			icon.sprite = Config.Icon;
			icon.enabled = hasIcon;
			label.text = Config.Label.GetLocalizedStringOrEmpty();
			label.enabled = !hasIcon;
		}

		private void ShowInLanguage(Locale language)
		{
			// [recovered]
			ShowPictureOrName();
			priceLabel.text = GetShortPrice(Config.Price);
		}

		public void PlayRefusal()
		{
			// [recovered]
			CompleteMotion();
			motion = RectTransform.DOPunchAnchorPos(new Vector2(refusalShake, 0f), 0.3f, 14, 1f).SetUpdate(true);
		}

		private NodeLook GetLook(UpgradeRankState state)
		{
			// [recovered]
			switch (state)
			{
				case UpgradeRankState.Owned:
					return ownedLook;
				case UpgradeRankState.OnSale:
					return onSaleLook;
				case UpgradeRankState.FullGame:
					return fullGameLook;
				default:
					return outOfReachLook;
			}
		}

		private void ShowLookNow(NodeLook look)
		{
			// [recovered]
			if (lookChange != null)
			{
				lookChange.Kill();
			}
			fill.color = look.Fill;
			sheen.color = look.Sheen;
			rim.color = look.Rim;
			inset.color = look.Inset;
			icon.color = look.Icon;
			label.color = look.Label;
			window.alpha = look.WindowAlpha;
			check.alpha = look.CheckAlpha;
			lockMark.gameObject.SetActive(true);
			lockMark.alpha = look.LockAlpha;
			priceBadge.alpha = look.BadgeAlpha;
		}

		private void ChangeLook(NodeLook look)
		{
			// [recovered]
			if (lookChange != null)
			{
				lookChange.Kill();
			}
			lookChange = DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
				.Join(fill.DOColor(look.Fill, lookDuration))
				.Join(sheen.DOColor(look.Sheen, lookDuration))
				.Join(rim.DOColor(look.Rim, lookDuration))
				.Join(inset.DOColor(look.Inset, lookDuration))
				.Join(icon.DOColor(look.Icon, lookDuration))
				.Join(label.DOColor(look.Label, lookDuration))
				.Join(window.DOFade(look.WindowAlpha, lookDuration))
				.Join(check.DOFade(look.CheckAlpha, lookDuration))
				.Join(lockMark.DOFade(look.LockAlpha, lookDuration))
				.Join(priceBadge.DOFade(look.BadgeAlpha, lookDuration));
		}

		private void PunchOnPurchase()
		{
			// [recovered]
			CompleteMotion();
			motion = RectTransform.DOPunchScale(Vector3.one * purchasePunch, 0.35f, 6, 0.6f).SetUpdate(true);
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

		private void CompleteMotion()
		{
			// [recovered]
			if (motion != null)
			{
				motion.Complete();
				motion = null;
			}
		}

		private string GetShortPrice(Price price)
		{
			// [recovered]
			if (!price.TryGet(CurrencyId.Bills, out GameScripts.Currency.Common.Currency currency))
			{
				return string.Empty;
			}
			return TextExtensions.GetNumberWithAbbreviation(currency.Amount, shortPriceFrom);
		}
	}
}
