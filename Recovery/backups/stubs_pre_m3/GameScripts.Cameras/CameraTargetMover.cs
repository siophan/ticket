using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.InputService;
using UnityEngine;

namespace GameScripts.Cameras
{
	public class CameraTargetMover : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Rigidbody rigidbody;

		private ICameraService cameraService;

		private IInputService inputService;

		private Coroutine movement;

		public bool IsActive { get; private set; }

		[Inject]
		private void Construct(ICameraService cameraService, IInputService inputService)
		{
		}

		private void Update()
		{
		}

		public void MoveToWithTime(Vector3 targetPosition, float duration)
		{
		}

		public void MoveToWithSpeed(Vector3 targetPosition, float speed)
		{
		}

		private void StopMoveTo()
		{
		}

		public void Activate()
		{
		}

		public void Deactivate()
		{
		}
	}
}
