using GameScripts.Configs;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Services.InputService.Recognizers
{
	public class DragGesture
	{
		private readonly PointerTracker pointer;

		private readonly InputConfig config;

		private readonly ICameraService cameraService;

		private Vector3 lastPosition;

		public Vector3 Axis { get; private set; }

		public DragGesture(PointerTracker pointer, InputConfig config, ICameraService cameraService)
		{
		}

		public void Update()
		{
		}

		private static int ActiveTouchCount()
		{
			return 0;
		}
	}
}
