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
		private void Construct(ICameraService cameraService)
		{
		}

		public void Initialize()
		{
		}

		public RectTransform GetParent(UIElementParent parentType)
		{
			return null;
		}

		public void ShowBannerPlace(float bannerHeight)
		{
		}

		public void HideBannerPlace()
		{
		}
	}
}
