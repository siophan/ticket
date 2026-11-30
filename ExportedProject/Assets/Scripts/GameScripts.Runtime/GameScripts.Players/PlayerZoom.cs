using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.GraphicsSettingsService;
using GameScripts.Services.InputService;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(CinemachineCamera))]
	public class PlayerZoom : MonoBehaviour, IInjectable
	{
		private CinemachineCamera cinemachineCamera;

		private IInputService inputService;

		private IGraphicsSettingsService graphicsSettingsService;

		private PlayerConfig config;

		private float unzoomedFieldOfView;

		private float zoomFieldOfView;

		private float widening;

		private Tween zoom;

		public bool IsZoomedIn { get; private set; }

		public bool IsWidened { get; private set; }

		// [recovered]
		private float ZoomedInFieldOfView => 2f * Mathf.Atan(Mathf.Tan(unzoomedFieldOfView * 0.5f * Mathf.Deg2Rad) / config.ZoomMagnification) * Mathf.Rad2Deg;

		[Inject]
		private void Construct(IInputService inputService, IConfigsProvider configsProvider, IGraphicsSettingsService graphicsSettingsService) // [recovered]
		{
			this.inputService = inputService;
			this.graphicsSettingsService = graphicsSettingsService;
			config = configsProvider.GetConfig<PlayerConfig>();
		}

		private void Awake() // [recovered]
		{
			cinemachineCamera = GetComponent<CinemachineCamera>();
			unzoomedFieldOfView = cinemachineCamera.Lens.FieldOfView;
			zoomFieldOfView = cinemachineCamera.Lens.FieldOfView;
		}

		// [recovered] (original inlines FollowFieldOfViewSetting, then subscribes it)
		private void Start()
		{
			FollowFieldOfViewSetting();
			graphicsSettingsService.OnVideoSettingsApplied += FollowFieldOfViewSetting;
		}

		private void OnDestroy() // [recovered]
		{
			if (graphicsSettingsService != null)
			{
				graphicsSettingsService.OnVideoSettingsApplied -= FollowFieldOfViewSetting;
			}
		}

		private void Update() // [recovered] (FollowZoomInput inlined)
		{
			if (!IsWidened)
			{
				FollowZoomInput();
			}
		}

		private void OnDisable() // [recovered]
		{
			if (zoom != null)
			{
				zoom.Kill();
			}
			zoomFieldOfView = unzoomedFieldOfView;
			IsZoomedIn = false;
			widening = 0f;
			cinemachineCamera.Lens.FieldOfView = unzoomedFieldOfView;
		}

		public void ZoomIn() // [recovered]
		{
			IsZoomedIn = true;
			TweenZoom(ZoomedInFieldOfView);
		}

		public void ZoomOut() // [recovered]
		{
			IsZoomedIn = false;
			TweenZoom(unzoomedFieldOfView);
		}

		public void StartWidening() // [recovered]
		{
			IsWidened = true;
			if (IsZoomedIn)
			{
				ZoomOut();
			}
		}

		public void SetWidening(float degrees) // [recovered]
		{
			widening = degrees;
			cinemachineCamera.Lens.FieldOfView = degrees + zoomFieldOfView;
		}

		public void StopWidening() // [recovered]
		{
			IsWidened = false;
			widening = 0f;
			cinemachineCamera.Lens.FieldOfView = zoomFieldOfView;
		}

		// [recovered:inferred] the two lost input calls are taken to be IsZoomPressed (hold to zoom)
		private void FollowZoomInput()
		{
			if (inputService.IsZoomPressed != IsZoomedIn)
			{
				if (inputService.IsZoomPressed)
				{
					ZoomIn();
				}
				else
				{
					ZoomOut();
				}
			}
		}

		private void FollowFieldOfViewSetting() // [recovered]
		{
			unzoomedFieldOfView = graphicsSettingsService.FieldOfView;
			if (zoom != null)
			{
				zoom.Kill();
			}
			zoomFieldOfView = IsZoomedIn ? ZoomedInFieldOfView : unzoomedFieldOfView;
			ApplyFieldOfView();
		}

		// [recovered:inferred] the chained call @A69F10 (likely SetEase) lost its constant; OutQuad assumed. SetLink(gameObject) as elsewhere
		private void TweenZoom(float fieldOfView)
		{
			if (zoom != null)
			{
				zoom.Kill();
			}
			zoom = DOTween.To(() => zoomFieldOfView, FollowZoom, fieldOfView, config.ZoomDuration).SetEase(Ease.OutQuad).SetLink(gameObject);
		}

		private void FollowZoom(float fieldOfView) // [recovered]
		{
			zoomFieldOfView = fieldOfView;
			cinemachineCamera.Lens.FieldOfView = fieldOfView + widening;
		}

		private void ApplyFieldOfView() // [recovered]
		{
			cinemachineCamera.Lens.FieldOfView = widening + zoomFieldOfView;
		}
	}
}
