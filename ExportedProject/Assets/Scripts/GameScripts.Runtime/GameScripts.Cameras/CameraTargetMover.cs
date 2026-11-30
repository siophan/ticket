using System.Collections;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.InputService;
using GameScripts.Utilities.Easing;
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

		public bool IsActive { get; private set; } = true;

		// [recovered]
		[Inject]
		private void Construct(ICameraService cameraService, IInputService inputService)
		{
			this.inputService = inputService;
			this.cameraService = cameraService;
		}

		// [recovered:inferred] two IInputService getters (slots 5 and 8) feed an early-out and the force; read as
		// Pointer.PressStartedOverUI and Drag.Axis. The component is not used by any scene or prefab.
		private void Update()
		{
			if (!IsActive)
			{
				return;
			}
			if (inputService.Pointer.PressStartedOverUI)
			{
				return;
			}
			rigidbody.AddForce(inputService.Drag.Axis);
		}

		// [recovered]
		public void MoveToWithTime(Vector3 targetPosition, float duration)
		{
			if (0f < duration)
			{
				if (movement != null)
				{
					StopCoroutine(movement);
				}
				movement = StartCoroutine(Movement());
			}
			else
			{
				transform.position = targetPosition;
			}

			IEnumerator Movement()
			{
				bool wasActive = IsActive;
				IsActive = false;
				rigidbody.isKinematic = true;
				rigidbody.linearVelocity = Vector3.zero;
				targetPosition.y = rigidbody.position.y;
				Vector3 from = transform.position;
				float currentTime = 0f;
				while (duration > currentTime)
				{
					currentTime += Time.deltaTime;
					float t = EasingFunctionsSingle.EaseInOutSine(currentTime / duration);
					transform.position = Vector3.Lerp(from, targetPosition, t);
					yield return null;
				}
				rigidbody.isKinematic = false;
				IsActive = wasActive;
			}
		}

		// [recovered]
		public void MoveToWithSpeed(Vector3 targetPosition, float speed)
		{
			if (movement != null)
			{
				StopCoroutine(movement);
			}
			movement = StartCoroutine(Movement());

			IEnumerator Movement()
			{
				bool wasActive = IsActive;
				IsActive = false;
				rigidbody.isKinematic = true;
				rigidbody.linearVelocity = Vector3.zero;
				targetPosition.y = rigidbody.position.y;
				while ((transform.position - targetPosition).sqrMagnitude > 0.001f)
				{
					transform.position = Vector3.MoveTowards(transform.position, targetPosition, Time.deltaTime * speed);
					yield return null;
				}
				rigidbody.isKinematic = false;
				IsActive = wasActive;
			}
		}

		// [recovered]
		private void StopMoveTo()
		{
			if (movement != null)
			{
				StopCoroutine(movement);
			}
		}

		// [recovered]
		public void Activate()
		{
			IsActive = true;
		}

		// [recovered]
		public void Deactivate()
		{
			IsActive = false;
		}
	}
}
