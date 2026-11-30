using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Report
{
	public class CrashReportOffer : MonoBehaviour, IInjectable
	{
		private IBugReportService bugReportService;

		private IUIService uiService;

		private GameStateMachine gameStateMachine;

		private bool isOffered;

		// [recovered]
		[Inject]
		private void Construct(IBugReportService bugReportService, IUIService uiService, GameStateMachine gameStateMachine)
		{
			this.bugReportService = bugReportService;
			this.uiService = uiService;
			this.gameStateMachine = gameStateMachine;
		}

		// [recovered] IsTimeToOffer inlined
		private void Update()
		{
			if (!isOffered && IsTimeToOffer())
			{
				Offer(this.GetCancellationTokenOnDestroy()).Forget();
			}
		}

		// [recovered] interface slot 1 = DidLastSessionEndUnexpectedly; offered only in main menu or level loop
		private bool IsTimeToOffer()
		{
			if (!bugReportService.DidLastSessionEndUnexpectedly)
			{
				return false;
			}
			IState currentState = gameStateMachine.CurrentState;
			if (currentState != null)
			{
				if (!(currentState is MainMenuState))
				{
					return currentState is LevelLoopState;
				}
				return true;
			}
			return false;
		}

		// [recovered]
		private async UniTaskVoid Offer(CancellationToken cancellationToken)
		{
			isOffered = true;
			(await uiService.GetUIElement<CrashReportPopup>(UIElementId.CrashReportPopup).AttachExternalCancellation(cancellationToken)).Show();
		}
	}
}
