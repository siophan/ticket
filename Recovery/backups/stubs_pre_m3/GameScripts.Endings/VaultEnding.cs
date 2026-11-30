using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Vaults;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Endings
{
	[RequireComponent(typeof(Vault))]
	public class VaultEnding : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadAsync_003Ed__26 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public VaultEnding _003C_003E4__this;

			public EndingsConfig.EndingConfig ending;

			public int number;

			private UniTask<VaultEndingContent>.Awaiter _003C_003Eu__1;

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
		private struct _003CPlayAsync_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public VaultEnding _003C_003E4__this;

			public CancellationToken cancellationToken;

			public Player player;

			private CancellationToken _003Ctoken_003E5__2;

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
		private Transform contentAnchor;

		[SerializeField]
		private Transform restartPoint;

		[SerializeField]
		private GameObject backWall;

		[SerializeField]
		private Transform body;

		private IAssetsProvider assetsProvider;

		private IPlayerProgressService playerProgressService;

		private EndingsConfig config;

		private Vault vault;

		private VaultEndingContent content;

		private AssetReferenceGameObject contentPrefab;

		private CancellationTokenSource playing;

		private int loadNumber;

		private bool isLoading;

		private bool isBodyMoved;

		private Vector3 bodyRestPosition;

		private Quaternion bodyRestRotation;

		public bool CanPlay => false;

		[Inject]
		private void Construct(IAssetsProvider assetsProvider, IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__22))]
		public UniTask PlayAsync(Player player, CancellationToken cancellationToken)
		{
			return default;
		}

		public UniTask PlayAgainAsync(Player player, CancellationToken cancellationToken)
		{
			return default;
		}

		private void FinishEnding()
		{
		}

		private void LoadDrawnEnding()
		{
		}

		[AsyncStateMachine(typeof(_003CLoadAsync_003Ed__26))]
		private UniTaskVoid LoadAsync(EndingsConfig.EndingConfig ending, int number)
		{
			return default;
		}

		private void MoveBody(Transform pose)
		{
		}

		private void ReturnBody()
		{
		}

		private void UnloadContent()
		{
		}

		private void StopPlaying()
		{
		}
	}
}
