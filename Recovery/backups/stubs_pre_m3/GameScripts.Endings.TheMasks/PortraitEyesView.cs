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

		private VirtualCamera VirtualCamera => null;

		[Inject]
		private void Construct(ICameraService cameraService)
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		public void Take(Transform eyes, PlayerLook look, float yawLimit, float pitchLimit)
		{
		}

		public void GiveBack()
		{
		}

		private void TurnByLookInput()
		{
		}
	}
}
