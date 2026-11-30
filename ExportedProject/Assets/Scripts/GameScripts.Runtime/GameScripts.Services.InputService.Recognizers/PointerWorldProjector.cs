using GameScripts.Services.CameraService;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.Services.InputService.Recognizers
{
	public class PointerWorldProjector
	{
		private readonly PointerTracker pointer;

		private readonly ICameraService cameraService;

		// [recovered]
		public PointerWorldProjector(PointerTracker pointer, ICameraService cameraService)
		{
			this.pointer = pointer;
			this.cameraService = cameraService;
		}

		// [recovered]
		public Vector3 GetWorldPoint()
		{
			return cameraService.MainCamera.Camera.GetGroundPlanePoint(pointer.PointerPosition);
		}

		// [recovered]
		public Vector3 GetWorldPoint(Plane plane)
		{
			return cameraService.MainCamera.Camera.GetPlanePoint(plane, pointer.PointerPosition);
		}
	}
}
