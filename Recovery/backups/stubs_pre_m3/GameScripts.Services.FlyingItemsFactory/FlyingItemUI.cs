using GameScripts.Core.Common;
using GameScripts.Currency.AdaptivePriceView;
using GameScripts.Currency.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.UIService;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Services.FlyingItemsFactory
{
	public sealed class FlyingItemUI : FlyingItem, IInjectable
	{
		[Header("UI Settings")]
		[SerializeField]
		private CanvasGroup canvasGroup;

		[SerializeField]
		private AdaptivePriceView adaptivePriceView;

		[SerializeField]
		private bool showPriceIcons;

		[SerializeField]
		private Image icon;

		private IUIService uiFactory;

		private ICameraService cameraService;

		[Inject]
		private void Construct(IUIService uiFactory, ICameraService cameraService)
		{
		}

		private void Awake()
		{
		}

		protected override void SetText(string text)
		{
		}

		protected override void SetTextColor(Color color)
		{
		}

		protected override void SetPrice(Price price)
		{
		}

		public override void SetIcon(Sprite icon)
		{
		}

		public override void Play(Vector3 position)
		{
		}

		public override void Play(Vector3 fromPosition, Vector3 toPosition)
		{
		}

		private bool IsInSight(Vector3 position)
		{
			return false;
		}

		private Vector2 WorldToCanvasPosition(Vector3 position)
		{
			return default;
		}
	}
}
