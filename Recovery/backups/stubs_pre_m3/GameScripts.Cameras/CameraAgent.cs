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
		private float occluderClearance;

		private Coroutine action;

		private Camera ownCamera;

		private CameraDepthOfField depthOfField;

		private CameraForeground foreground;

		[field: SerializeField]
		public CameraOutline Outline { get; private set; }

		[field: SerializeField]
		public CameraOutline Highlight { get; private set; }

		public Camera Camera => null;

		public CinemachineBrain CinemachineBrain => null;

		public CameraDepthOfField DepthOfField => null;

		public CameraForeground Foreground => null;

		private void Awake()
		{
		}

		public Vector3 GetCenterPoint(float forwardOffset)
		{
			return default;
		}

		public bool CanSee(Vector3 worldPoint)
		{
			return false;
		}

		public bool SetCurrentVirtualCameraPriority(int priority)
		{
			return false;
		}

		public void FinishBlendInstantly()
		{
		}

		private void SetCameraDepthTextureMode()
		{
		}
	}
}
