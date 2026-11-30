using UnityEngine;
using UnityEngine.InputSystem;

namespace GameScripts.Utilities.Extensions
{
	public static class CameraExtensions
	{
		// [recovered] Plane.Raycast inlined in the original
		public static bool PointerRayAndPlaneIntersection(this Camera camera, Vector3 planeNormal, Vector3 planePoint, out Vector3 result)
		{
			Vector2 pointerPosition = default(Vector2);
			if (Pointer.current != null)
			{
				pointerPosition = Pointer.current.position.ReadValue();
			}
			Ray ray = camera.ScreenPointToRay(pointerPosition);
			Plane plane = new Plane(planeNormal, planePoint);
			if (plane.Raycast(ray, out float enter) && enter > 0f)
			{
				result = ray.GetPoint(enter);
				return true;
			}
			result = default(Vector3);
			return false;
		}

		// [recovered]
		public static float CameraWidthInWorldSpace(this Camera camera, float cameraPositionZ)
		{
			float distance = Mathf.Abs(cameraPositionZ);
			Vector3 bottomLeft = camera.ViewportToWorldPoint(new Vector3(0f, 0f, distance));
			return camera.ViewportToWorldPoint(new Vector3(1f, 1f, distance)).x - bottomLeft.x;
		}

		// [recovered] frustum size (width, height) at the given world depth
		public static Vector2 GetCameraPlane(this Camera camera, float depth)
		{
			float distance = Mathf.Abs(camera.transform.position.z - depth);
			float height = 2f * distance * Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
			return new Vector2(height * camera.aspect, height);
		}

		// [recovered]
		public static bool IsVisibleIn(this Camera camera, Vector3 point)
		{
			Vector3 viewportPoint = camera.WorldToViewportPoint(point);
			if (viewportPoint.x < 0f || viewportPoint.x > 1f || viewportPoint.y < 0f || viewportPoint.y > 1f)
			{
				return false;
			}
			return !(viewportPoint.z < 0f);
		}

		// [recovered] ground = y=0 plane; hits behind the ray further than 1 unit are mirrored, as in the original
		public static Vector3 GetGroundPlanePoint(this Camera camera, Vector3 pointerPosition)
		{
			Ray ray = camera.ScreenPointToRay(pointerPosition);
			Plane plane = new Plane(Vector3.up, Vector3.zero);
			if (plane.Raycast(ray, out float enter))
			{
				return ray.GetPoint(enter);
			}
			if (enter < -1f)
			{
				return ray.GetPoint(-enter);
			}
			return Vector3.zero;
		}

		// [recovered]
		public static Vector3 GetPlanePoint(this Camera camera, Plane plane, Vector3 pointerPosition)
		{
			Ray ray = camera.ScreenPointToRay(pointerPosition);
			if (plane.Raycast(ray, out float enter))
			{
				return ray.GetPoint(enter);
			}
			if (enter < -1f)
			{
				return ray.GetPoint(-enter);
			}
			return Vector3.zero;
		}

		// [recovered]
		public static Vector3 GetScreenToWorldPoint(this Camera camera, Vector3 position)
		{
			return camera.ScreenToWorldPoint(position);
		}

		// [recovered]
		public static Vector3 GetWorldToScreenPoint(this Camera camera, Vector3 position)
		{
			return camera.WorldToScreenPoint(position);
		}

		// [recovered]
		public static Ray GetScreenPointerRay(this Camera camera, Vector3 pointerPosition)
		{
			return camera.ScreenPointToRay(pointerPosition);
		}

		// [recovered]
		public static Ray GetScreenCenterRay(this Camera camera)
		{
			return camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0.5f));
		}

		// [recovered]
		public static Vector3 ScreenToCameraLocalPoint(this Camera camera, Vector3 screenPoint, float zDistance)
		{
			screenPoint.z = zDistance;
			Vector3 worldPoint = camera.ScreenToWorldPoint(screenPoint);
			return camera.transform.InverseTransformPoint(worldPoint);
		}
	}
}
