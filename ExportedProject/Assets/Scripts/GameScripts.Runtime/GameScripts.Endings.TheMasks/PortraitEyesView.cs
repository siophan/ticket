using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Endings.TheMasks
{
	[RequireComponent(typeof(VirtualCamera))]
	public class PortraitEyesView : MonoBehaviour, IInjectable
	{
		private ICameraService cameraService;

		private VirtualCamera virtualCamera;

		private PlayerLook look;

		private Quaternion straightOut;

		private float yawLimit;

		private float pitchLimit;

		private float yaw;

		private float pitch;

		public bool IsTaken { get; private set; }

		// [recovered]
		private VirtualCamera VirtualCamera => (bool)virtualCamera ? virtualCamera : (virtualCamera = GetComponent<VirtualCamera>());

		// [recovered]
		[Inject]
		private void Construct(ICameraService cameraService)
		{
			this.cameraService = cameraService;
		}

		// [recovered]
		private void Update()
		{
			if (IsTaken)
			{
				TurnByLookInput();
			}
		}

		// [recovered]
		private void OnDisable()
		{
			GiveBack();
		}

		// [recovered] interface slots mapped via CameraService vtable (6 = GetVirtualCamera, 3 = SelectVirtualCamera(VirtualCamera))
		public void Take(Transform eyes, PlayerLook look, float yawLimit, float pitchLimit)
		{
			this.look = look;
			this.pitchLimit = pitchLimit;
			this.yawLimit = yawLimit;
			yaw = 0f;
			pitch = 0f;
			straightOut = Quaternion.LookRotation(Vector3.ProjectOnPlane(eyes.forward, Vector3.up), Vector3.up);
			transform.SetPositionAndRotation(eyes.position, straightOut);
			VirtualCamera.CinemachineCamera.Lens = cameraService.GetVirtualCamera(VirtualCameraId.Player).CinemachineCamera.Lens;
			cameraService.SelectVirtualCamera(VirtualCamera);
			IsTaken = true;
		}

		// [recovered] slot 4 = SelectVirtualCamera(VirtualCameraId)
		public void GiveBack()
		{
			if (!IsTaken)
			{
				return;
			}
			IsTaken = false;
			cameraService.SelectVirtualCamera(VirtualCameraId.Player);
		}

		// [recovered]
		private void TurnByLookInput()
		{
			Vector2 lookDelta = look.LookDelta;
			yaw = Mathf.Clamp(yaw + lookDelta.x, -yawLimit, yawLimit);
			pitch = Mathf.Clamp(pitch - lookDelta.y, -pitchLimit, pitchLimit);
			transform.rotation = Quaternion.AngleAxis(yaw, Vector3.up) * straightOut * Quaternion.Euler(pitch, 0f, 0f);
		}
	}
}
