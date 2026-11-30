using GameScripts.Players;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.Endings.EndlessVaults
{
	public class EndlessVault : MonoBehaviour
	{
		[SerializeField]
		private VaultDoor door;

		[SerializeField]
		private float doorwayDepth;

		private bool isDoorInUse;

		private Light[] lights;

		private float[] lightIntensities;

		private ReflectionProbe[] reflectionProbes;

		private float lightStrength;

		private void Awake()
		{
		}

		public float GetDepth(Vector3 point)
		{
			return 0f;
		}

		public bool IsEntered(Vector3 point)
		{
			return false;
		}

		public void ShowDoorShut()
		{
		}

		public void ShowDoorOpen()
		{
		}

		public void OpenDoor()
		{
		}

		public void KeepDoorBehind(Player player, float shutDistance)
		{
		}

		public void SetLightStrength(float strength)
		{
		}
	}
}
