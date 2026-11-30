using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Cameras
{
	public class VirtualCamera : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private bool autoRegister = true;

		[SerializeField]
		private CinemachineCamera cinemachineCamera;

		private ICameraService cameraService;

		[field: SerializeField]
		public VirtualCameraId Id { get; private set; }

		public CinemachineFollow Follow { get; private set; }

		public CinemachinePositionComposer FramingTransposer { get; private set; }

		// [recovered]
		public CinemachineCamera CinemachineCamera => cinemachineCamera;

		// [recovered]
		[Inject]
		private void Construct(ICameraService cameraService)
		{
			this.cameraService = cameraService;
			Follow = GetComponent<CinemachineFollow>();
			if (autoRegister && isActiveAndEnabled)
			{
				cameraService.AddVirtualCamera(this);
			}
		}

		// [recovered]
		private void OnEnable()
		{
			if (autoRegister && cameraService != null)
			{
				cameraService.AddVirtualCamera(this);
			}
		}

		// [recovered]
		private void OnDisable()
		{
			if (autoRegister && cameraService != null)
			{
				cameraService.RemoveVirtualCamera(this);
			}
		}

		// [recovered]
		public void SetPriority(int priority)
		{
			cinemachineCamera.Priority = priority;
		}

		// [recovered:inferred] virtual setter call on CinemachineCamera, read as Follow (tracking target)
		public void SetTarget(Transform target)
		{
			cinemachineCamera.Follow = target;
		}

		// [recovered] (tween duration register read as `duration`; unresolved generic call read as SetTarget(this))
		public void SetCameraDistance(float distance = 10f, float duration = 0.3f, float smoothness = 1f)
		{
			if (!FramingTransposer)
			{
				FramingTransposer = cinemachineCamera.GetComponent<CinemachinePositionComposer>();
			}
			DOTween.Kill(this);
			if (!(duration > 0f))
			{
				SetDistance(distance);
				return;
			}
			DOVirtual.Float(FramingTransposer.CameraDistance, distance, duration, SetDistance).SetTarget(this);

			void SetDistance(float value)
			{
				if (!(smoothness < 1f))
				{
					FramingTransposer.CameraDistance = value;
					return;
				}
				float t = Mathf.Clamp01(Time.deltaTime * smoothness * 50f);
				FramingTransposer.CameraDistance = (value - FramingTransposer.CameraDistance) * t + FramingTransposer.CameraDistance;
			}
		}

		// [recovered:inferred] the guard is a virtual getter on CinemachineCamera, read as Follow
		public void SnapToTarget()
		{
			if ((bool)cinemachineCamera.Follow)
			{
				cinemachineCamera.enabled = false;
				cinemachineCamera.enabled = true;
				CinemachinePositionComposer composer = cinemachineCamera.GetComponent<CinemachinePositionComposer>();
				if ((bool)composer)
				{
					SetCameraDistance(composer.CameraDistance, 0f);
				}
			}
		}

		// [recovered]
		public void SetPathPosition(float position)
		{
			cinemachineCamera.GetComponent<CinemachineSplineDolly>().CameraPosition = position;
		}

		// [recovered]
		public void SetConfinerBounds(Collider2D bounds)
		{
			cinemachineCamera.GetComponent<CinemachineConfiner2D>().BoundingShape2D = bounds;
		}
	}
}
