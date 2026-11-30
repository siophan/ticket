using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Tools;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Endings.WallsAreATicket
{
	[RequireComponent(typeof(WallHolePull))]
	public class WallsAreATicketEnding : VaultEndingContent, IInjectable
	{
		[SerializeField]
		private WallHole[] holes;

		private readonly List<WallHole> openedHoles = new List<WallHole>();

		private WallsAreATicketConfig config;

		private AssetReferenceGameObject herCoin;

		private WallHolePull pull;

		private PlayerScratchTool playerTool;

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
			config = configsProvider.GetConfig<WallsAreATicketConfig>();
			herCoin = configsProvider.GetConfig<ScratchToolsConfig>().HerCoin;
		}

		// [recovered]
		private void Awake()
		{
			pull = GetComponent<WallHolePull>();
			for (int i = 0; i < holes.Length; i++)
			{
				holes[i].Show();
			}
		}

		// [recovered]
		private void OnDisable()
		{
			if ((bool)playerTool)
			{
				playerTool.StopScriptedTool();
			}
		}

		// [recovered]
		public override async UniTask PlayAsync(Player player, CancellationToken cancellationToken)
		{
			WallHole pullingHole = null;
			openedHoles.Clear();
			playerTool = player.ScratchTool;
			playerTool.StartScriptedTool(herCoin);
			EnableScratching();
			await UniTask.WaitUntil(() => TryFindPullingHole(out pullingHole), PlayerLoopTiming.Update, cancellationToken);
			DisableScratching();
			pull.StartPull(player, pullingHole.EyesEnd);
			await UniTask.Delay(TimeSpan.FromSeconds(config.DarkDuration + config.PullDuration), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
		}

		// [recovered]
		private void EnableScratching()
		{
			for (int i = 0; i < holes.Length; i++)
			{
				holes[i].Foil.EnableScratching(config.StrokeWidth);
			}
		}

		// [recovered]
		private void DisableScratching()
		{
			for (int i = 0; i < holes.Length; i++)
			{
				holes[i].Foil.DisableScratching();
			}
		}

		// [recovered] the PullingHole-th hole opened (clamped to 1..holes.Length) pulls the player in
		private bool TryFindPullingHole(out WallHole pullingHole)
		{
			for (int i = 0; i < holes.Length; i++)
			{
				if (holes[i].Foil.IsScratchedOpen && !openedHoles.Contains(holes[i]))
				{
					openedHoles.Add(holes[i]);
				}
			}
			int index = Mathf.Clamp(config.PullingHole, 1, holes.Length) - 1;
			pullingHole = openedHoles.Count > index ? openedHoles[index] : null;
			return pullingHole != null;
		}
	}
}
