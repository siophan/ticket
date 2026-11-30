using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Endings.WallsAreATicket
{
	[RequireComponent(typeof(WallHolePull))]
	public class WallsAreATicketEnding : VaultEndingContent, IInjectable
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass9_0
		{
			public WallsAreATicketEnding _003C_003E4__this;

			public WallHole pullingHole;

			internal bool _003CPlayAsync_003Eb__0()
			{
				return false;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CPlayAsync_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public WallsAreATicketEnding _003C_003E4__this;

			public Player player;

			public CancellationToken cancellationToken;

			private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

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
		private WallHole[] holes;

		private readonly List<WallHole> openedHoles;

		private WallsAreATicketConfig config;

		private AssetReferenceGameObject herCoin;

		private WallHolePull pull;

		private PlayerScratchTool playerTool;

		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__9))]
		public override UniTask PlayAsync(Player player, CancellationToken cancellationToken)
		{
			return default;
		}

		private void EnableScratching()
		{
		}

		private void DisableScratching()
		{
		}

		private bool TryFindPullingHole(out WallHole pullingHole)
		{
			pullingHole = null;
			return false;
		}
	}
}
