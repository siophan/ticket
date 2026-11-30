using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Cameras
{
	public class VirtualCamera : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private bool autoRegister;

		[SerializeField]
		private CinemachineCamera cinemachineCamera;

		private ICameraService cameraService;

		[field: SerializeField]
		public VirtualCameraId Id { get; private set; }

		public CinemachineFollow Follow { get; private set; }

		public CinemachinePositionComposer FramingTransposer { get; private set; }

		public CinemachineCamera CinemachineCamera => null;

		[Inject]
		private void Construct(ICameraService cameraService)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void SetPriority(int priority)
		{
		}

		public void SetTarget(Transform target)
		{
		}

		public void SetCameraDistance(float distance = 10f, float duration = 0.3f, float smoothness = 1f)
		{
		}

		public void SnapToTarget()
		{
		}

		public void SetPathPosition(float position)
		{
		}

		public void SetConfinerBounds(Collider2D bounds)
		{
		}
	}
}
