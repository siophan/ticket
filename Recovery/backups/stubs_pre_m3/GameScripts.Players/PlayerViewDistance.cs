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

		private CinemachineCamera CinemachineCamera => null;

		public void ExtendViewDistance(float metres)
		{
		}

		public void RestoreViewDistance()
		{
		}
	}
}
