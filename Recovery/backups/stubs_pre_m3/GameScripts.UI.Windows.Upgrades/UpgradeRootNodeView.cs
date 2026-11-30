using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using GameScripts.Core.Common;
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
	public class UpgradeRootNodeView : MonoBehaviour, IInjectable, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
	{
		[SerializeField]
		private Image icon;

		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private CanvasGroup hoverGlow;

		[SerializeField]
		private float hoverDuration;

		private IInputService inputService;

		private RectTransform rectTransform;

		private Tween hover;

		private UpgradeCardConfig root;

		private bool isHovered;

		private bool isPointerOver;

		private bool isSelected;

		[CompilerGenerated]
		private Action<UpgradeRootNodeView> m_OnHoverStarted;

		[CompilerGenerated]
		private Action<UpgradeRootNodeView> m_OnHoverEnded;

		public RectTransform RectTransform => null;

		public event Action<UpgradeRootNodeView> OnHoverStarted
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

		public event Action<UpgradeRootNodeView> OnHoverEnded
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
		private void Construct(IConfigsProvider configsProvider, IInputService inputService)
		{
		}

		private void OnDestroy()
		{
		}

		private void ShowPictureAndName()
		{
		}

		private void ShowNameInLanguage(Locale language)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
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

		private void FadeHoverGlow(float alpha)
		{
		}
	}
}
