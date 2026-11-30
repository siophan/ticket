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

		private float ZoomedInFieldOfView => 0f;

		[Inject]
		private void Construct(IInputService inputService, IConfigsProvider configsProvider, IGraphicsSettingsService graphicsSettingsService)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		public void ZoomIn()
		{
		}

		public void ZoomOut()
		{
		}

		public void StartWidening()
		{
		}

		public void SetWidening(float degrees)
		{
		}

		public void StopWidening()
		{
		}

		private void FollowZoomInput()
		{
		}

		private void FollowFieldOfViewSetting()
		{
		}

		private void TweenZoom(float fieldOfView)
		{
		}

		private void FollowZoom(float fieldOfView)
		{
		}

		private void ApplyFieldOfView()
		{
		}
	}
}
