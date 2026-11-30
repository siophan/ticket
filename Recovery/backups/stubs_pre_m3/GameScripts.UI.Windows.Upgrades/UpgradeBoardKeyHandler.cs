using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.UI.Popups;
using UnityEngine;

namespace GameScripts.UI.Windows.Upgrades
{
	public class UpgradeBoardKeyHandler : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COpenBoard_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public UpgradeBoardKeyHandler _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask<UpgradeBoard>.Awaiter _003C_003Eu__1;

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

		private IInputService inputService;

		private IUIService uiService;

		private GameStateMachine gameStateMachine;

		[Inject]
		private void Construct(IInputService inputService, IUIService uiService, GameStateMachine gameStateMachine)
		{
		}

		private void Update()
		{
		}

		private void ToggleBoard()
		{
		}

		private bool IsAnotherMenuOpen()
		{
			return false;
		}

		private bool IsOpen<T>(UIElementId id) where T : UIPopup
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003COpenBoard_003Ed__8))]
		private UniTaskVoid OpenBoard(CancellationToken cancellationToken)
		{
			return default;
		}
	}
}
