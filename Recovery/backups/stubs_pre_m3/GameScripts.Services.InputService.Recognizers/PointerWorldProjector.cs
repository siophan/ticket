using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Services.InputService.Recognizers
{
	public class PointerWorldProjector
	{
		private readonly PointerTracker pointer;

		private readonly ICameraService cameraService;

		public PointerWorldProjector(PointerTracker pointer, ICameraService cameraService)
		{
		}

		public Vector3 GetWorldPoint()
		{
			return default;
		}

		public Vector3 GetWorldPoint(Plane plane)
		{
			return default;
		}
	}
}
