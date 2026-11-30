using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Endings.EndlessVaults
{
	[RequireComponent(typeof(EndlessVaultsRun))]
	public class EndlessVaultsEnding : VaultEndingContent, IInjectable
	{
		[SerializeField]
		private EndlessVault[] vaults;

		[SerializeField]
		private Transform rowEnd;

		[SerializeField]
		[Unit(Units.Meter)]
		private float lightsFullWithin = 90f;

		[SerializeField]
		[Unit(Units.Meter)]
		private float lightsOffBeyond = 120f;

		[SerializeField]
		[Unit(Units.Meter)]
		private float viewDistance = 240f;

		private EndlessVaultsConfig config;

		private EndlessVaultsRun run;

		private Player viewer;

		private Vector3 vaultStep;

		private int rearVault;

		// [recovered]
		private EndlessVault RunFromVault => vaults[Mathf.Clamp(config.RunFromVault, 1, vaults.Length) - 1];

		// [recovered]
		private EndlessVault SelfStartVault => vaults[Mathf.Clamp(config.SelfStartVault, 1, vaults.Length) - 1];

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
			config = configsProvider.GetConfig<EndlessVaultsConfig>();
		}

		// [recovered]
		private void Awake()
		{
			run = GetComponent<EndlessVaultsRun>();
		}

		// [recovered]
		private void Start()
		{
			vaultStep = vaults[1].transform.position - vaults[0].transform.position;
			vaults[0].ShowDoorShut();
			for (int i = 1; i < vaults.Length; i++)
			{
				vaults[i].ShowDoorOpen();
			}
			for (int i = 0; i < vaults.Length; i++)
			{
				vaults[i].SetLightStrength(0f);
			}
		}

		// [recovered]
		private void Update()
		{
			if (viewer == null)
			{
				return;
			}
			if (run.IsStarted)
			{
				MoveVaultBehindAhead(viewer.transform);
			}
			LightVaultsAround(viewer.transform.position);
		}

		// [recovered]
		private void OnDestroy()
		{
			if ((bool)viewer)
			{
				viewer.ViewDistance.RestoreViewDistance();
			}
		}

		// [recovered]
		public override async UniTask PlayAsync(Player player, CancellationToken cancellationToken)
		{
			viewer = player;
			player.ViewDistance.ExtendViewDistance(viewDistance);
			await UniTask.Delay(TimeSpan.FromSeconds(config.BackDoorDelay), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
			vaults[0].OpenDoor();
			while (!IsRunDue(player))
			{
				KeepDoorsBehind(player);
				await UniTask.NextFrame(cancellationToken);
			}
			run.StartRun(player, vaults[0].transform.position, transform.forward);
			await UniTask.Delay(TimeSpan.FromSeconds(config.RunDuration), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
		}

		// [recovered]
		private bool IsRunDue(Player player)
		{
			Vector3 position = player.transform.position;
			if (SelfStartVault.IsEntered(position))
			{
				return true;
			}
			if (!RunFromVault.IsEntered(position))
			{
				return false;
			}
			return IsRunningFlatOut(player.Movement);
		}

		// [recovered] original reads the raw horizontalVelocity field (x,y,z) via HorizontalVelocity
		private bool IsRunningFlatOut(PlayerMovement movement)
		{
			if (!movement.IsRunning)
			{
				return false;
			}
			return Vector3.Dot(movement.HorizontalVelocity, transform.forward) >= movement.TopRunSpeed * config.RunTriggerSpeed;
		}

		// [recovered]
		private void KeepDoorsBehind(Player player)
		{
			for (int i = 0; i < vaults.Length; i++)
			{
				vaults[i].KeepDoorBehind(player, config.DoorShutClearance);
			}
		}

		// [recovered] moves the rear vault to the front of the row once the runner is two steps past it
		private void MoveVaultBehindAhead(Transform runner)
		{
			EndlessVault rear = vaults[rearVault];
			if (Vector3.Dot(runner.forward, transform.forward) <= 0f)
			{
				return;
			}
			if (rear.GetDepth(runner.position) < vaultStep.magnitude * 2f)
			{
				return;
			}
			EndlessVault front = vaults[(rearVault - 1 + vaults.Length) % vaults.Length];
			rear.transform.position = front.transform.position + vaultStep;
			rear.ShowDoorOpen();
			rowEnd.position += vaultStep;
			rearVault = (rearVault + 1) % vaults.Length;
		}

		// [recovered]
		private void LightVaultsAround(Vector3 viewerPosition)
		{
			float halfStep = vaultStep.magnitude * 0.5f;
			for (int i = 0; i < vaults.Length; i++)
			{
				float distance = Mathf.Abs(vaults[i].transform.InverseTransformPoint(viewerPosition).z - halfStep);
				vaults[i].SetLightStrength(Mathf.InverseLerp(lightsOffBeyond, lightsFullWithin, distance));
			}
		}
	}
}
