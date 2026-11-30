using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using UnityEngine;

namespace GameScripts.Cameras
{
	public class CameraZoomController : MonoBehaviour, IInjectable
	{
		private IInputService inputService;

		private ICameraService cameraService;

		private InputConfig config;

		// [recovered]
		[Inject]
		private void Construct(IInputService inputService, ICameraService cameraService, IConfigsProvider configsProvider)
		{
			this.inputService = inputService;
			this.cameraService = cameraService;
			config = configsProvider.GetConfig<InputConfig>();
		}

		// [recovered:inferred] pinch delta, Approximately early-out and the MainCamera lookup are readable; the move along the camera
		// forward and the ZoomRange check on one coordinate are reconstructed from garbled arithmetic (component unknown, y assumed).
		// The component is not used by any scene or prefab.
		private void Update()
		{
			float zoom = inputService.Pinch.ScaleDelta;
			if (Mathf.Approximately(zoom, 0f))
			{
				return;
			}
			CameraAgent mainCamera = cameraService.MainCamera;
			if (mainCamera == null)
			{
				return;
			}
			Transform cameraTransform = mainCamera.Camera.transform;
			Vector3 position = cameraTransform.position + cameraTransform.forward * zoom;
			if (position.y >= config.ZoomRange.x && position.y <= config.ZoomRange.y)
			{
				cameraTransform.position = position;
			}
		}
	}
}
