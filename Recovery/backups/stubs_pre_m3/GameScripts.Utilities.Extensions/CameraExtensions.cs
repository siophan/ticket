using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class CameraExtensions
	{
		public static bool PointerRayAndPlaneIntersection(this Camera camera, Vector3 planeNormal, Vector3 planePoint, out Vector3 result)
		{
			result = default;
			return false;
		}

		public static float CameraWidthInWorldSpace(this Camera camera, float cameraPositionZ)
		{
			return 0f;
		}

		public static Vector2 GetCameraPlane(this Camera camera, float depth)
		{
			return default;
		}

		public static bool IsVisibleIn(this Camera camera, Vector3 point)
		{
			return false;
		}

		public static Vector3 GetGroundPlanePoint(this Camera camera, Vector3 pointerPosition)
		{
			return default;
		}

		public static Vector3 GetPlanePoint(this Camera camera, Plane plane, Vector3 pointerPosition)
		{
			return default;
		}

		public static Vector3 GetScreenToWorldPoint(this Camera camera, Vector3 position)
		{
			return default;
		}

		public static Vector3 GetWorldToScreenPoint(this Camera camera, Vector3 position)
		{
			return default;
		}

		public static Ray GetScreenPointerRay(this Camera camera, Vector3 pointerPosition)
		{
			return default;
		}

		public static Ray GetScreenCenterRay(this Camera camera)
		{
			return default;
		}

		public static Vector3 ScreenToCameraLocalPoint(this Camera camera, Vector3 screenPoint, float zDistance)
		{
			return default;
		}
	}
}
