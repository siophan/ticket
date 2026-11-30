using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Tickets;
using GameScripts.Tools;
using GameScripts.Upgrades;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Players
{
	[RequireComponent(typeof(PlayerScratchToolSwap))]
	public class PlayerScratchTool : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Transform toolHolder;

		private IAssetsProvider assetsProvider;

		private IUpgradesService upgradesService;

		private ICameraService cameraService;

		private ScratchToolsConfig config;

		private UpgradesConfig upgradesConfig;

		private PlayerScratchToolSwap swap;

		private AssetReferenceGameObject toolPrefab;

		private AssetReferenceGameObject loadingToolPrefab;

		private ScratchTool tool;

		private ScratchTool waitingTool;

		private AssetReferenceGameObject waitingToolPrefab;

		private ScratchSurface surfaceWaitingForTool;

		private AssetReferenceGameObject scriptedToolPrefab;

		private Transform aim;

		private float aimBrushRadius;

		public bool IsToolScripted => scriptedToolPrefab != null; // [recovered]

		// [recovered]
		private PlayerScratchToolSwap Swap
		{
			get
			{
				if ((bool)swap)
				{
					return swap;
				}
				return swap = GetComponent<PlayerScratchToolSwap>();
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IAssetsProvider assetsProvider, IUpgradesService upgradesService, ICameraService cameraService, IConfigsProvider configsProvider)
		{
			this.assetsProvider = assetsProvider;
			this.upgradesService = upgradesService;
			this.cameraService = cameraService;
			config = configsProvider.GetConfig<ScratchToolsConfig>();
			upgradesConfig = configsProvider.GetConfig<UpgradesConfig>();
		}

		// [recovered]
		private void Start()
		{
			upgradesService.OnPurchased += TakeToolAfterPurchase;
			TakeToolToHold();
		}

		// [recovered]
		private void OnDestroy()
		{
			if (upgradesService != null)
			{
				upgradesService.OnPurchased -= TakeToolAfterPurchase;
			}
			if (toolPrefab != null)
			{
				assetsProvider.Release(toolPrefab);
			}
			if (waitingToolPrefab != null)
			{
				assetsProvider.Release(waitingToolPrefab);
			}
		}

		// [recovered]
		public void StartScratching(ScratchSurface surface)
		{
			aim = null;
			RaiseToolOver(surface);
		}

		// [recovered]
		public void StartScratchingAtAim(ScratchSurface surface, Transform aim, float brushRadius)
		{
			this.aim = aim;
			aimBrushRadius = brushRadius;
			RaiseToolOver(surface);
		}

		// [recovered]
		public void StartScriptedTool(AssetReferenceGameObject toolPrefab)
		{
			scriptedToolPrefab = toolPrefab;
			TakeToolToHold();
		}

		// [recovered]
		public void StopScriptedTool()
		{
			if (scriptedToolPrefab != null)
			{
				scriptedToolPrefab = null;
				TakeToolToHold();
			}
		}

		// [recovered]
		public void StopScratching()
		{
			surfaceWaitingForTool = null;
			if (tool != null)
			{
				tool.StopScratching();
			}
		}

		// [recovered]
		private void RaiseToolOver(ScratchSurface surface)
		{
			Swap.CutShort();
			if (tool != null)
			{
				StartToolOn(surface);
			}
			else
			{
				surfaceWaitingForTool = surface;
			}
		}

		// [recovered]
		private void StartToolOn(ScratchSurface surface)
		{
			if (aim != null)
			{
				tool.StartScratchingAtAim(surface, aim, aimBrushRadius);
			}
			else
			{
				tool.StartScratching(surface);
			}
		}

		// [recovered]
		private void TakeToolAfterPurchase(UpgradeRank rank)
		{
			TakeToolToHold(isBought: true);
		}

		// [recovered] (original inlines FindBestToolPrefab; the "swap in sight" flag is inferred as isBought && a tool is already held)
		private void TakeToolToHold(bool isBought = false)
		{
			AssetReferenceGameObject prefab = scriptedToolPrefab ?? FindBestToolPrefab();
			AssetReferenceGameObject current = loadingToolPrefab ?? waitingToolPrefab ?? toolPrefab;
			if (prefab != current)
			{
				bool isSwappedInSight = isBought && tool != null;
				LoadTool(prefab, isSwappedInSight, destroyCancellationToken).Forget();
			}
		}

		// [recovered] (owned check inferred: GetLevel(rank.Id) >= rank.Level, walking bought tools from the best one down)
		private AssetReferenceGameObject FindBestToolPrefab()
		{
			var boughtTools = config.BoughtTools;
			for (int i = boughtTools.Count - 1; i >= 0; i--)
			{
				ScratchToolsConfig.BoughtToolConfig boughtTool = boughtTools[i];
				if (upgradesService.GetLevel(boughtTool.Rank.Id) >= boughtTool.Rank.Level)
				{
					return boughtTool.Prefab;
				}
			}
			return config.HerCoin;
		}

		// [recovered]
		private async UniTaskVoid LoadTool(AssetReferenceGameObject prefab, bool isSwappedInSight, CancellationToken cancellationToken)
		{
			loadingToolPrefab = prefab;
			ScratchTool newTool = await assetsProvider.InstantiateAsync<ScratchTool>(prefab);
			if (!cancellationToken.IsCancellationRequested && loadingToolPrefab == prefab)
			{
				loadingToolPrefab = null;
				newTool.transform.SetParent(toolHolder, worldPositionStays: false);
				if (isSwappedInSight)
				{
					SwapInSightOnceViewIsClear(prefab, newTool, cancellationToken).Forget();
				}
				else
				{
					ReplaceTool(prefab, newTool);
				}
			}
			else
			{
				Destroy(newTool.gameObject);
				assetsProvider.Release(prefab);
			}
		}

		// [recovered]
		private async UniTaskVoid SwapInSightOnceViewIsClear(AssetReferenceGameObject prefab, ScratchTool boughtTool, CancellationToken cancellationToken)
		{
			DropWaitingTool();
			waitingTool = boughtTool;
			waitingToolPrefab = prefab;
			await UniTask.WaitWhile(() => cameraService.IsViewCovered, PlayerLoopTiming.Update, cancellationToken);
			if (waitingTool == boughtTool)
			{
				waitingTool = null;
				waitingToolPrefab = null;
				SwapInSight(prefab, boughtTool);
			}
		}

		// [recovered]
		private void SwapInSight(AssetReferenceGameObject prefab, ScratchTool boughtTool)
		{
			AssetReferenceGameObject oldPrefab = toolPrefab;
			ScratchTool oldTool = tool;
			ScratchSurface surface = oldTool.IsScratching ? oldTool.Surface : null;
			tool = boughtTool;
			toolPrefab = prefab;
			string pocketLine = config.FindPocketLine(oldPrefab)?.GetLocalizedStringOrEmpty() ?? string.Empty;
			string gainLine = GetGainLine(prefab);
			if (surface != null)
			{
				Swap.PlayOffFoil(oldTool, pocketLine, gainLine, releasedTool => ReleaseTool(releasedTool, oldPrefab));
				StartToolOn(surface);
			}
			else
			{
				Swap.PlayInHand(oldTool, boughtTool, pocketLine, gainLine, releasedTool => ReleaseTool(releasedTool, oldPrefab));
			}
		}

		// [recovered] (format argument inferred as the rank's Value)
		private string GetGainLine(AssetReferenceGameObject prefab)
		{
			ScratchToolsConfig.BoughtToolConfig boughtTool = config.FindBoughtTool(prefab);
			if (boughtTool == null)
			{
				return string.Empty;
			}
			UpgradeRankConfig rank = upgradesConfig.GetRank(boughtTool.Rank);
			return boughtTool.GainLine.GetLocalizedStringOrEmpty(rank.Value);
		}

		// [recovered]
		private void ReplaceTool(AssetReferenceGameObject prefab, ScratchTool newTool)
		{
			Swap.CutShort();
			DropWaitingTool();
			ScratchSurface surface = surfaceWaitingForTool;
			if (tool != null)
			{
				surface = tool.IsScratching ? tool.Surface : surfaceWaitingForTool;
				tool.gameObject.SetActive(false);
				ReleaseTool(tool, toolPrefab);
			}
			tool = newTool;
			toolPrefab = prefab;
			surfaceWaitingForTool = null;
			if (surface != null)
			{
				StartToolOn(surface);
			}
		}

		// [recovered]
		private void DropWaitingTool()
		{
			if (waitingTool != null)
			{
				ReleaseTool(waitingTool, waitingToolPrefab);
				waitingTool = null;
				waitingToolPrefab = null;
			}
		}

		// [recovered]
		private void ReleaseTool(ScratchTool releasedTool, AssetReferenceGameObject prefab)
		{
			if ((bool)releasedTool)
			{
				Destroy(releasedTool.gameObject);
			}
			assetsProvider.Release(prefab);
		}
	}
}
