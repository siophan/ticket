using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Audio;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Endings.ThePress
{
	public class ThePressEnding : VaultEndingContent, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CPlayAsync_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public ThePressEnding _003C_003E4__this;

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
		private TicketPress press;

		[SerializeField]
		private TicketFlood flood;

		[SerializeField]
		private CardsOverEyes cardsOverEyes;

		private ThePressConfig config;

		private IAudioService audioService;

		private ICameraService cameraService;

		private SoundHandle pressRunning;

		private SoundHandle pouring;

		private Player buried;

		[Inject]
		private void Construct(IConfigsProvider configsProvider, IAudioService audioService, ICameraService cameraService)
		{
		}

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__13))]
		public override UniTask PlayAsync(Player player, CancellationToken cancellationToken)
		{
			return default;
		}

		private void StartPress()
		{
		}

		private void CloseOverEyes(Player player)
		{
		}
	}
}
