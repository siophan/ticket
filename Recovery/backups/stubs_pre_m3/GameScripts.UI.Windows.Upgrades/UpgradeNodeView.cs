using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Upgrades
{
	public class UpgradeNodeView : MonoBehaviour, IInjectable, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
	{
		[Serializable]
		private class NodeLook
		{
			[field: SerializeField]
			public Color Fill { get; private set; }

			[field: SerializeField]
			public Color Sheen { get; private set; }

			[field: SerializeField]
			public Color Rim { get; private set; }

			[field: SerializeField]
			public Color Inset { get; private set; }

			[field: SerializeField]
			public Color Icon { get; private set; }

			[field: SerializeField]
			public Color Label { get; private set; }

			[field: SerializeField]
			public float WindowAlpha { get; private set; }

			[field: SerializeField]
			public float CheckAlpha { get; private set; }

			[field: SerializeField]
			public float LockAlpha { get; private set; }

			[field: SerializeField]
			public float BadgeAlpha { get; private set; }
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
		private ulong shortPriceFrom;

		[SerializeField]
		private Color priceColor;

		[SerializeField]
		private Color shortPriceColor;

		[SerializeField]
		private float affordableGlow;

		[SerializeField]
		private NodeLook ownedLook;

		[SerializeField]
		private NodeLook onSaleLook;

		[SerializeField]
		private NodeLook outOfReachLook;

		[SerializeField]
		private NodeLook fullGameLook;

		[SerializeField]
		private float lookDuration;

		[SerializeField]
		private float hoverDuration;

		[SerializeField]
		private float purchasePunch;

		[SerializeField]
		private float refusalShake;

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

		[CompilerGenerated]
		private Action<UpgradeNodeView> m_OnHoverStarted;

		[CompilerGenerated]
		private Action<UpgradeNodeView> m_OnHoverEnded;

		[field: SerializeField]
		public UpgradeRank Rank { get; private set; }

		public UpgradeRankState State { get; private set; }

		public bool IsAffordableOnSale { get; private set; }

		public UpgradeRankConfig Config { get; private set; }

		public RectTransform RectTransform => null;

		private Selectable Selectable => null;

		private float RestingGlow => 0f;

		public event Action<UpgradeNodeView> OnHoverStarted
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<UpgradeNodeView> OnHoverEnded
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(IUpgradesService upgradesService, IInputService inputService, IConfigsProvider configsProvider)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		public void HoldFocus()
		{
		}

		public void ReleaseFocus()
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		public void OnSelect(BaseEventData eventData)
		{
		}

		public void OnDeselect(BaseEventData eventData)
		{
		}

		private void FollowHoverForScheme(ControlScheme scheme)
		{
		}

		private void FollowHover()
		{
		}

		private void StartHover()
		{
		}

		private void EndHover()
		{
		}

		public void Refresh()
		{
		}

		public void RefreshAffordability()
		{
		}

		private void ShowAffordability()
		{
		}

		private void ShowPictureOrName()
		{
		}

		private void ShowInLanguage(Locale language)
		{
		}

		public void PlayRefusal()
		{
		}

		private NodeLook GetLook(UpgradeRankState state)
		{
			return null;
		}

		private void ShowLookNow(NodeLook look)
		{
		}

		private void ChangeLook(NodeLook look)
		{
		}

		private void PunchOnPurchase()
		{
		}

		private void FadeHoverGlow(float alpha)
		{
		}

		private void CompleteMotion()
		{
		}

		private string GetShortPrice(Price price)
		{
			return null;
		}
	}
}
