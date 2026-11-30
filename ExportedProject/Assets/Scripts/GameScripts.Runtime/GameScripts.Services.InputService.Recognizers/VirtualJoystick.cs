using GameScripts.Configs;
using GameScripts.Services.CameraService;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.Services.InputService.Recognizers
{
	public class VirtualJoystick
	{
		private readonly PointerTracker pointer;

		private readonly InputConfig config;

		private readonly ICameraService cameraService;

		private Vector3 startCamLocalPosition;

		private Vector3 dragLocalCamDirection;

		private Vector3 targetDragLocalCamDirection;

		// [recovered]
		public VirtualJoystick(PointerTracker pointer, InputConfig config, ICameraService cameraService)
		{
			this.pointer = pointer;
			this.config = config;
			this.cameraService = cameraService;
		}

		// [recovered]
		public void Update()
		{
			Camera camera = cameraService.MainCamera.Camera;
			if (pointer.PointerDown)
			{
				startCamLocalPosition = camera.ScreenToCameraLocalPoint(pointer.PointerPosition, config.JoystickCamZ);
			}
			else if (pointer.IsPressed)
			{
				Vector3 current = camera.ScreenToCameraLocalPoint(pointer.PointerPosition, config.JoystickCamZ);
				targetDragLocalCamDirection = current - startCamLocalPosition;
				float magnitude = targetDragLocalCamDirection.magnitude;
				if (!config.JoystickFixedInitialPosition && magnitude > config.JoystickRadius)
				{
					startCamLocalPosition += targetDragLocalCamDirection.normalized * (magnitude - config.JoystickRadius);
				}
			}
			else if (pointer.PointerUp)
			{
				targetDragLocalCamDirection = Vector2.zero;
			}
			if (!(config.JoystickSmoothness > 0f))
			{
				dragLocalCamDirection = targetDragLocalCamDirection;
				return;
			}
			dragLocalCamDirection = Vector3.Lerp(dragLocalCamDirection, targetDragLocalCamDirection, Time.deltaTime * config.JoystickSmoothness * 50f);
		}

		// [recovered:inferred] Cpp2IL shows magnitude, normalize and a 0..1 clamp against JoystickRadius only.
		public Vector2 GetAxis()
		{
			float magnitude = dragLocalCamDirection.magnitude;
			Vector3 direction = dragLocalCamDirection.normalized;
			float strength = Mathf.Clamp01(magnitude / config.JoystickRadius);
			return (Vector2)direction * strength;
		}

		// [recovered]
		public void ResetAxis()
		{
			targetDragLocalCamDirection = Vector3.zero;
			dragLocalCamDirection = Vector3.zero;
		}
	}
}
