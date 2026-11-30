using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketRooms;
using UnityEngine;

namespace GameScripts.Endings
{
	[RequireComponent(typeof(TicketRoom))]
	public class DemoEndDetector : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CEndAsync_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public DemoEndDetector _003C_003E4__this;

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

		private GameStateMachine gameStateMachine;

		private ICameraService cameraService;

		private IAudioService audioService;

		private EndingConfig config;

		private bool isDemo;

		private TicketRoom room;

		private bool isEnding;

		[Inject]
		private void Construct(GameStateMachine gameStateMachine, ICameraService cameraService, IAudioService audioService, IConfigsProvider configsProvider)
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

		private void StartWatching()
		{
		}

		private void EndIfCleared()
		{
		}

		[AsyncStateMachine(typeof(_003CEndAsync_003Ed__13))]
		private UniTaskVoid EndAsync(CancellationToken cancellationToken)
		{
			return default;
		}
	}
}
