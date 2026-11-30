using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(CinemachineCamera))]
	public class PlayerViewDistance : MonoBehaviour
	{
		private CinemachineCamera cinemachineCamera;

		private float roomViewDistance;

		public bool IsExtended { get; private set; }

		// [recovered]
		private CinemachineCamera CinemachineCamera
		{
			get
			{
				if ((bool)cinemachineCamera)
				{
					return cinemachineCamera;
				}
				return cinemachineCamera = GetComponent<CinemachineCamera>();
			}
		}

		// [recovered] (+C4 of CinemachineCamera = Lens.FarClipPlane)
		public void ExtendViewDistance(float metres)
		{
			if (!IsExtended)
			{
				roomViewDistance = CinemachineCamera.Lens.FarClipPlane;
			}
			IsExtended = true;
			CinemachineCamera.Lens.FarClipPlane = Mathf.Max(metres, roomViewDistance);
		}

		// [recovered]
		public void RestoreViewDistance()
		{
			if (IsExtended)
			{
				IsExtended = false;
				CinemachineCamera.Lens.FarClipPlane = roomViewDistance;
			}
		}
	}
}
