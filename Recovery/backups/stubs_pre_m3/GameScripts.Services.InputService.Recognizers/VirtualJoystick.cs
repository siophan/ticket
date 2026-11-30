using GameScripts.Configs;
using GameScripts.Services.CameraService;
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

		public VirtualJoystick(PointerTracker pointer, InputConfig config, ICameraService cameraService)
		{
		}

		public void Update()
		{
		}

		public Vector2 GetAxis()
		{
			return default;
		}

		public void ResetAxis()
		{
		}
	}
}
