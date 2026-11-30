using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.UIService;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.Levels
{
	public class LevelRestartButtonHandler : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRestartLevel_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public LevelRestartButtonHandler _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask<GameScripts.UI.Common.VignetteView>.Awaiter _003C_003Eu__1;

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
		private CubequadButton button;

		private GameStateMachine gameStateMachine;

		private IUIService uiFactory;

		[Inject]
		private void Construct(GameStateMachine gameStateMachine, IUIService uiFactory)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void TryRestartLevel()
		{
		}

		[AsyncStateMachine(typeof(_003CRestartLevel_003Ed__7))]
		private UniTaskVoid RestartLevel(CancellationToken cancellationToken)
		{
			return default;
		}
	}
}
