using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Cameras
{
	[RequireComponent(typeof(Camera))]
	[RequireComponent(typeof(CameraDepthOfField))]
	[RequireComponent(typeof(CameraOutline))]
	[RequireComponent(typeof(CameraForeground))]
	public class CameraAgent : MonoBehaviour
	{
		[SerializeField]
		private CinemachineBrain cinemachineBrain;

		[SerializeField]
		private DepthTextureMode depthTextureMode;

		[SerializeField]
		private LayerMask occluders;

		[SerializeField]
		private float occluderClearance = 0.6f;

		private Coroutine action;

		private Camera ownCamera;

		private CameraDepthOfField depthOfField;

		private CameraForeground foreground;

		[field: SerializeField]
		public CameraOutline Outline { get; private set; }

		[field: SerializeField]
		public CameraOutline Highlight { get; private set; }

		// [recovered]
		public Camera Camera
		{
			get
			{
				if ((bool)ownCamera)
				{
					return ownCamera;
				}
				return ownCamera = GetComponent<Camera>();
			}
		}

		// [recovered]
		public CinemachineBrain CinemachineBrain => cinemachineBrain;

		// [recovered]
		public CameraDepthOfField DepthOfField
		{
			get
			{
				if ((bool)depthOfField)
				{
					return depthOfField;
				}
				return depthOfField = GetComponent<CameraDepthOfField>();
			}
		}

		// [recovered]
		public CameraForeground Foreground
		{
			get
			{
				if ((bool)foreground)
				{
					return foreground;
				}
				return foreground = GetComponent<CameraForeground>();
			}
		}

		// [recovered]
		private void Awake()
		{
			Camera.depthTextureMode = depthTextureMode;
		}

		// [recovered:inferred] viewport argument and returned y were lost; screen centre at forwardOffset depth (no callers in the game)
		public Vector3 GetCenterPoint(float forwardOffset)
		{
			Vector3 point = Camera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, forwardOffset));
			return point;
		}

		// [recovered] (QueryTriggerInteraction value unreadable; Ignore assumed)
		public bool CanSee(Vector3 worldPoint)
		{
			Vector3 viewport = Camera.WorldToViewportPoint(worldPoint);
			if (!(viewport.z > 0f) || viewport.x < 0f || viewport.x > 1f || viewport.y < 0f || viewport.y > 1f)
			{
				return false;
			}
			Vector3 origin = transform.position;
			float distance = Vector3.Distance(origin, worldPoint) - occluderClearance;
			if (!(distance > 0f))
			{
				return true;
			}
			return !Physics.Raycast(transform.position, worldPoint - origin, distance, occluders, QueryTriggerInteraction.Ignore);
		}

		// [recovered]
		public bool SetCurrentVirtualCameraPriority(int priority)
		{
			if (cinemachineBrain.ActiveVirtualCamera is CinemachineCamera camera)
			{
				camera.Priority = priority;
				return true;
			}
			return false;
		}

		// [recovered]
		public void FinishBlendInstantly()
		{
			if (action != null)
			{
				StopCoroutine(action);
			}
			action = StartCoroutine(Action());

			IEnumerator Action()
			{
				yield return new WaitUntil(() => cinemachineBrain.IsBlending);
				if (cinemachineBrain != null)
				{
					cinemachineBrain.ActiveBlend = null;
				}
			}
		}

		// [recovered]
		private void SetCameraDepthTextureMode()
		{
			Camera.depthTextureMode = depthTextureMode;
		}
	}
}
