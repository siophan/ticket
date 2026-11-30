using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Buttons
{
	public class QuitGameButtonClickHandler : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CAskToQuit_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public QuitGameButtonClickHandler _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask<GameScripts.UI.Popups.ConfirmPopup>.Awaiter _003C_003Eu__1;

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
		private BaseButton button;

		[SerializeField]
		private LocalizedString questionTitle;

		[SerializeField]
		private LocalizedString questionMessage;

		private IUIService uiService;

		private IAnalyticsService analyticsService;

		private UIElementId questionPopupId;

		[Inject]
		private void Construct(IUIService uiService, IAnalyticsService analyticsService, IConfigsProvider configsProvider)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnClick()
		{
		}

		[AsyncStateMachine(typeof(_003CAskToQuit_003Ed__10))]
		private UniTaskVoid AskToQuit(CancellationToken cancellationToken)
		{
			return default;
		}

		private void Quit()
		{
		}
	}
}
