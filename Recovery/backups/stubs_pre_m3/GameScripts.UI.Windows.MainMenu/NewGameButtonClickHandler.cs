using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;
using GameScripts.UI.Buttons;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.MainMenu
{
	public class NewGameButtonClickHandler : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CAskToClear_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public NewGameButtonClickHandler _003C_003E4__this;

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

		private GameStateMachine gameStateMachine;

		private IPlayerProgressService playerProgressService;

		private ICurrencyService currencyService;

		private IUIService uiService;

		private IAnalyticsService analyticsService;

		[Inject]
		private void Construct(GameStateMachine gameStateMachine, IPlayerProgressService playerProgressService, ICurrencyService currencyService, IUIService uiService, IAnalyticsService analyticsService)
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

		[AsyncStateMachine(typeof(_003CAskToClear_003Ed__12))]
		private UniTaskVoid AskToClear(CancellationToken cancellationToken)
		{
			return default;
		}

		private void StartNewGame()
		{
		}
	}
}
