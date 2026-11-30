using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.UIService;
using UnityEngine;

namespace GameScripts.UI.Buttons
{
	[RequireComponent(typeof(CubequadButton))]
	public class SettingsButtonClickHandler : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COpenSettings_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public SettingsButtonClickHandler _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask<GameScripts.UI.Windows.Settings.SettingsPopup>.Awaiter _003C_003Eu__1;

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

		private CubequadButton button;

		private IUIService uiFactory;

		[Inject]
		private void Construct(IUIService uiFactory)
		{
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void ButtonOnOnClickUp()
		{
		}

		[AsyncStateMachine(typeof(_003COpenSettings_003Ed__6))]
		private UniTaskVoid OpenSettings(CancellationToken cancellationToken)
		{
			return default;
		}
	}
}
