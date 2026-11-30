using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Vaults
{
	public class VaultDoor : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Transform wheel;

		[SerializeField]
		private float wheelTurn = -540f;

		[SerializeField]
		private float wheelTurnDuration = 2.2f;

		[SerializeField]
		private float openAngle = 104f;

		[SerializeField]
		private float swingDuration = 5f;

		[SerializeField]
		private Ease swingEase = Ease.InOutSine;

		[SerializeField]
		private float shutSwingDuration = 3f;

		[SerializeField]
		private Ease shutSwingEase = Ease.InCubic;

		private IAudioService audioService;

		private ICameraService cameraService;

		private Quaternion closedRotation;

		private Quaternion wheelClosedRotation;

		private Sequence opening;

		private Mesh leaf;

		public bool IsOpen { get; private set; }

		public bool IsSwingingOpen { get; private set; }

		public bool IsShutting { get; private set; }

		// [recovered]
		private Quaternion OpenRotation => closedRotation * Quaternion.Euler(0f, openAngle, 0f);

		// [recovered]
		private Mesh Leaf
		{
			get
			{
				if ((bool)leaf)
				{
					return leaf;
				}
				return leaf = GetComponent<MeshFilter>().sharedMesh;
			}
		}

		public event Action OnSwingOpenStarted;

		// [recovered]
		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService)
		{
			this.audioService = audioService;
			this.cameraService = cameraService;
		}

		// [recovered]
		private void Awake()
		{
			closedRotation = transform.localRotation;
			wheelClosedRotation = wheel.localRotation;
		}

		// [recovered]
		private void OnDestroy()
		{
			opening?.Kill();
		}

		// [recovered]
		public void Open()
		{
			IsOpen = true;
			IsSwingingOpen = false;
			IsShutting = false;
			opening?.Kill();
			audioService.PlayAttached(SoundId.VaultWheelTurned, wheel);
			cameraService.PlayShake(CameraShakeId.VaultWheelTurned, wheel.position);
			opening = DOTween.Sequence()
				.Append(wheel.DOLocalRotate(new Vector3(0f, 0f, wheelTurn), wheelTurnDuration, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad))
				.AppendCallback(ShakeLoose)
				.Append(transform.DOLocalRotateQuaternion(OpenRotation, swingDuration).SetEase(swingEase))
				.AppendCallback(StandOpen)
				.SetLink(gameObject);
		}

		// [recovered]
		public void ShowOpen()
		{
			IsOpen = true;
			IsSwingingOpen = false;
			IsShutting = false;
			opening?.Kill();
			wheel.localRotation = wheelClosedRotation * Quaternion.Euler(0f, 0f, wheelTurn);
			transform.localRotation = OpenRotation;
		}

		// [recovered]
		public void Close()
		{
			IsOpen = false;
			IsSwingingOpen = false;
			IsShutting = true;
			opening?.Kill();
			opening = DOTween.Sequence()
				.Append(transform.DOLocalRotateQuaternion(closedRotation, shutSwingDuration).SetEase(shutSwingEase))
				.AppendCallback(Slam)
				.Append(wheel.DOLocalRotate(new Vector3(0f, 0f, -wheelTurn), wheelTurnDuration, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad))
				.SetLink(gameObject);
		}

		// [recovered]
		public async UniTask CloseAsync(CancellationToken cancellationToken)
		{
			Close();
			Sequence closing = opening;
			await UniTask.WaitWhile(() => closing.IsActive(), PlayerLoopTiming.Update, cancellationToken);
		}

		// [recovered]
		public void ShowClosed()
		{
			IsOpen = false;
			IsSwingingOpen = false;
			IsShutting = false;
			opening?.Kill();
			wheel.localRotation = wheelClosedRotation;
			transform.localRotation = closedRotation;
		}

		// [recovered] push-out of a circle (radius) from the swinging leaf's footprint (box from mesh bounds, XZ only)
		public Vector3 GetPushOut(Vector3 position, float radius)
		{
			if (!IsSwingingOpen)
			{
				return Vector3.zero;
			}
			Bounds bounds = Leaf.bounds;
			Vector3 halfWidth = Flat(transform.TransformVector(new Vector3(bounds.extents.x, 0f, 0f)));
			Vector3 halfThickness = Flat(transform.TransformVector(new Vector3(0f, 0f, bounds.extents.z)));
			Vector3 offset = Flat(position - transform.TransformPoint(bounds.center));
			float along = Vector3.Dot(offset, halfWidth.normalized);
			float across = Vector3.Dot(offset, halfThickness.normalized);
			Vector3 closest = halfWidth.normalized * Mathf.Clamp(along, 0f - halfWidth.magnitude, halfWidth.magnitude) + halfThickness.normalized * Mathf.Clamp(across, 0f - halfThickness.magnitude, halfThickness.magnitude);
			Vector3 away = offset - closest;
			if (away.magnitude >= radius)
			{
				return Vector3.zero;
			}
			if (away.sqrMagnitude > 1E-08f)
			{
				return away.normalized * (radius - away.magnitude);
			}
			float side = (across >= 0f) ? 1f : (-1f);
			return halfThickness.normalized * ((halfThickness.magnitude - Mathf.Abs(across) + radius) * side);
		}

		// [recovered]
		private static Vector3 Flat(Vector3 vector)
		{
			return new Vector3(vector.x, 0f, vector.z);
		}

		// [recovered]
		private void ShakeLoose()
		{
			IsSwingingOpen = true;
			PlaySwingStartFeedback();
			OnSwingOpenStarted?.Invoke();
		}

		// [recovered]
		private void StandOpen()
		{
			IsSwingingOpen = false;
		}

		// [recovered]
		private void PlaySwingStartFeedback()
		{
			audioService.PlayAttached(SoundId.VaultDoorOpened, transform);
			cameraService.PlayShake(CameraShakeId.VaultDoorOpened, transform.position);
		}

		// [recovered]
		private void Slam()
		{
			IsShutting = false;
			PlayShutFeedback();
		}

		// [recovered]
		private void PlayShutFeedback()
		{
			audioService.PlayAttached(SoundId.VaultDoorShut, transform);
			cameraService.PlayShake(CameraShakeId.VaultDoorShut, transform.position);
			audioService.PlayAttached(SoundId.VaultWheelTurnedBack, wheel);
			cameraService.PlayShake(CameraShakeId.VaultWheelTurnedBack, wheel.position);
		}
	}
}
