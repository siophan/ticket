using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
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
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CPlayAsync_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public EndlessVaultsEnding _003C_003E4__this;

			public Player player;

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
		private EndlessVault[] vaults;

		[SerializeField]
		private Transform rowEnd;

		[SerializeField]
		[Unit(Units.Meter)]
		private float lightsFullWithin;

		[SerializeField]
		[Unit(Units.Meter)]
		private float lightsOffBeyond;

		[SerializeField]
		[Unit(Units.Meter)]
		private float viewDistance;

		private EndlessVaultsConfig config;

		private EndlessVaultsRun run;

		private Player viewer;

		private Vector3 vaultStep;

		private int rearVault;

		private EndlessVault RunFromVault => null;

		private EndlessVault SelfStartVault => null;

		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__19))]
		public override UniTask PlayAsync(Player player, CancellationToken cancellationToken)
		{
			return default;
		}

		private bool IsRunDue(Player player)
		{
			return false;
		}

		private bool IsRunningFlatOut(PlayerMovement movement)
		{
			return false;
		}

		private void KeepDoorsBehind(Player player)
		{
		}

		private void MoveVaultBehindAhead(Transform runner)
		{
		}

		private void LightVaultsAround(Vector3 viewerPosition)
		{
		}
	}
}
