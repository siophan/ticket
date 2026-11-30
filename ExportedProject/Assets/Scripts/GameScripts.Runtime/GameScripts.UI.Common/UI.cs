using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class UI : MonoBehaviour, IInjectable
	{
		private ICameraService cameraService;

		[field: SerializeField]
		public Canvas Canvas { get; private set; }

		[field: SerializeField]
		public RectTransform Content { get; private set; }

		[field: SerializeField]
		public MenuFocus MenuFocus { get; private set; }

		[field: SerializeField]
		public RectTransform Overlay { get; private set; }

		public RectTransform CanvasRectTransform { get; private set; }

		[Inject]
		private void Construct(ICameraService cameraService) // [recovered]
		{
			this.cameraService = cameraService;
		}

		public void Initialize() // [recovered] (interface slot 1 = UICamera)
		{
			CanvasRectTransform = Canvas.GetComponent<RectTransform>();
			Canvas.worldCamera = cameraService.UICamera;
		}

		public RectTransform GetParent(UIElementParent parentType) // [recovered]
		{
			switch (parentType)
			{
				case UIElementParent.Canvas:
					return CanvasRectTransform;
				case UIElementParent.Content:
					return Content;
				case UIElementParent.Overlay:
					return Overlay;
				default:
					return null;
			}
		}

		public void ShowBannerPlace(float bannerHeight) // [recovered]
		{
			Content.offsetMin = new Vector2(Content.offsetMin.x, bannerHeight);
			Content.offsetMax = new Vector2(Content.offsetMax.x, 0f);
		}

		public void HideBannerPlace() // [recovered]
		{
			Content.offsetMin = new Vector2(Content.offsetMin.x, 0f);
			Content.offsetMax = new Vector2(Content.offsetMax.x, 0f);
		}
	}
}
