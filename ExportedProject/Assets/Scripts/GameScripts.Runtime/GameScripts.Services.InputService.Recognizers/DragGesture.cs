using GameScripts.Configs;
using GameScripts.Services.CameraService;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameScripts.Services.InputService.Recognizers
{
	public class DragGesture
	{
		private readonly PointerTracker pointer;

		private readonly InputConfig config;

		private readonly ICameraService cameraService;

		private Vector3 lastPosition;

		public Vector3 Axis { get; private set; }

		// [recovered]
		public DragGesture(PointerTracker pointer, InputConfig config, ICameraService cameraService)
		{
			this.pointer = pointer;
			this.config = config;
			this.cameraService = cameraService;
		}

		// [recovered]
		public void Update()
		{
			if (ActiveTouchCount() >= 2 || pointer.PressStartedOverUI)
			{
				Axis = Vector3.zero;
				lastPosition = Vector3.zero;
				return;
			}
			Camera camera = cameraService.MainCamera.Camera;
			if (pointer.PointerDown)
			{
				lastPosition = camera.ScreenToCameraLocalPoint(pointer.PointerPosition, config.DragCamZ);
			}
			if (pointer.IsPressed)
			{
				Vector3 current = camera.ScreenToCameraLocalPoint(pointer.PointerPosition, config.DragCamZ);
				if (lastPosition == Vector3.zero)
				{
					lastPosition = current;
					return;
				}
				Vector3 delta = current - lastPosition;
				if (delta.sqrMagnitude > 1f)
				{
					lastPosition = current;
					return;
				}
				lastPosition = current;
				Axis = Vector3.Lerp(Axis, delta * config.DragSpeed, config.DragSmoothness);
			}
			if (pointer.PointerUp)
			{
				Axis = Vector3.zero;
				lastPosition = Vector3.zero;
			}
		}

		// [recovered]
		private static int ActiveTouchCount()
		{
			Touchscreen touchscreen = Touchscreen.current;
			if (touchscreen == null)
			{
				return 0;
			}
			int count = 0;
			foreach (var touch in touchscreen.touches)
			{
				if (touch.isInProgress)
				{
					count++;
				}
			}
			return count;
		}
	}
}
