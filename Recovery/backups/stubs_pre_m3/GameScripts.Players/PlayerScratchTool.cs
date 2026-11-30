using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Tickets;
using GameScripts.Tools;
using GameScripts.Upgrades;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Players
{
	[RequireComponent(typeof(PlayerScratchToolSwap))]
	public class PlayerScratchTool : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadTool_003Ed__33 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public PlayerScratchTool _003C_003E4__this;

			public AssetReferenceGameObject prefab;

			public CancellationToken cancellationToken;

			public bool isSwappedInSight;

			private UniTask<ScratchTool>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSwapInSightOnceViewIsClear_003Ed__34 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public PlayerScratchTool _003C_003E4__this;

			public ScratchTool boughtTool;

			public AssetReferenceGameObject prefab;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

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

		public bool IsToolScripted => false;

		private PlayerScratchToolSwap Swap => null;

		[Inject]
		private void Construct(IAssetsProvider assetsProvider, IUpgradesService upgradesService, ICameraService cameraService, IConfigsProvider configsProvider)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void StartScratching(ScratchSurface surface)
		{
		}

		public void StartScratchingAtAim(ScratchSurface surface, Transform aim, float brushRadius)
		{
		}

		public void StartScriptedTool(AssetReferenceGameObject toolPrefab)
		{
		}

		public void StopScriptedTool()
		{
		}

		public void StopScratching()
		{
		}

		private void RaiseToolOver(ScratchSurface surface)
		{
		}

		private void StartToolOn(ScratchSurface surface)
		{
		}

		private void TakeToolAfterPurchase(UpgradeRank rank)
		{
		}

		private void TakeToolToHold(bool isBought = false)
		{
		}

		private AssetReferenceGameObject FindBestToolPrefab()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CLoadTool_003Ed__33))]
		private UniTaskVoid LoadTool(AssetReferenceGameObject prefab, bool isSwappedInSight, CancellationToken cancellationToken)
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CSwapInSightOnceViewIsClear_003Ed__34))]
		private UniTaskVoid SwapInSightOnceViewIsClear(AssetReferenceGameObject prefab, ScratchTool boughtTool, CancellationToken cancellationToken)
		{
			return default;
		}

		private void SwapInSight(AssetReferenceGameObject prefab, ScratchTool boughtTool)
		{
		}

		private string GetGainLine(AssetReferenceGameObject prefab)
		{
			return null;
		}

		private void ReplaceTool(AssetReferenceGameObject prefab, ScratchTool newTool)
		{
		}

		private void DropWaitingTool()
		{
		}

		private void ReleaseTool(ScratchTool releasedTool, AssetReferenceGameObject prefab)
		{
		}
	}
}
