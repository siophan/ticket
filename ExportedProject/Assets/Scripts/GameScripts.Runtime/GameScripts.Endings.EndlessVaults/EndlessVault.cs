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
		private float doorwayDepth = 1.2f;

		private bool isDoorInUse;

		private Light[] lights;

		private float[] lightIntensities;

		private ReflectionProbe[] reflectionProbes;

		private float lightStrength = -1f;

		// [recovered]
		private void Awake()
		{
			lights = GetComponentsInChildren<Light>();
			lightIntensities = new float[lights.Length];
			for (int i = 0; i < lights.Length; i++)
			{
				lightIntensities[i] = lights[i].intensity;
			}
			reflectionProbes = GetComponentsInChildren<ReflectionProbe>();
		}

		// [recovered]
		public float GetDepth(Vector3 point)
		{
			return transform.InverseTransformPoint(point).z;
		}

		// [recovered]
		public bool IsEntered(Vector3 point)
		{
			return transform.InverseTransformPoint(point).z > doorwayDepth;
		}

		// [recovered]
		public void ShowDoorShut()
		{
			isDoorInUse = false;
			door.ShowClosed();
		}

		// [recovered]
		public void ShowDoorOpen()
		{
			isDoorInUse = true;
			door.ShowOpen();
		}

		// [recovered]
		public void OpenDoor()
		{
			isDoorInUse = true;
			door.Open();
		}

		// [recovered]
		public void KeepDoorBehind(Player player, float shutDistance)
		{
			if (!isDoorInUse)
			{
				return;
			}
			Vector3 position = player.transform.position;
			Vector3 pushOut = door.GetPushOut(position, player.Movement.Radius);
			if (pushOut != Vector3.zero)
			{
				player.Movement.Shove(pushOut);
			}
			Vector3 local = transform.InverseTransformPoint(position);
			if (door.IsOpen && local.z > shutDistance)
			{
				door.Close();
			}
			else if (door.IsShutting && doorwayDepth > local.z)
			{
				door.Open();
			}
		}

		// [recovered]
		public void SetLightStrength(float strength)
		{
			if (strength == lightStrength)
			{
				return;
			}
			lightStrength = strength;
			for (int i = 0; i < lights.Length; i++)
			{
				lights[i].intensity = strength * lightIntensities[i];
				lights[i].enabled = strength > 0f;
			}
			for (int i = 0; i < reflectionProbes.Length; i++)
			{
				reflectionProbes[i].enabled = strength > 0f;
			}
		}
	}
}
