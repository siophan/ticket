using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Endings;
using GameScripts.Services.TimeService;
using GameScripts.TicketRooms;
using GameScripts.UI.Common;
using GameScripts.Vaults;

namespace GameScripts.Core.States
{
	public class LevelCompletedState : LevelFinishedState
	{
		private ITimeService timeService;

		private DemoEndPopup demoEndPopup;

		private bool isTimePaused;

		// [recovered]
		[Inject]
		private void Construct(ITimeService timeService)
		{
			this.timeService = timeService;
		}

		// [recovered] demo build: shows the demo-end popup unless the ending was already played; no state transition here.
		protected override async UniTask EnterAsync(CancellationToken cancellationToken)
		{
			await base.EnterAsync(cancellationToken);
			if (configsProvider.GetConfig<GameConfig>().IsDemo && !playerProgressService.PlayerProgress.Vault.IsEndingPlayed)
			{
				await ShowDemoEnd(cancellationToken);
			}
		}

		// [recovered]
		protected override void OnExit()
		{
			HideDemoEnd();
			ResumeTime();
			((ISaveable)playerProgressService).Save();
		}

		// [recovered]
		private async UniTask ShowDemoEnd(CancellationToken cancellationToken)
		{
			TicketRoom room = levelsService.CurrentLevel.Room;
			int leftCount = room.GetComponent<CodeTicketDealer>().PrizeTicketCount - room.PaidTicketCount;
			demoEndPopup = await uiFactory.GetUIElement<DemoEndPopup>(UIElementId.DemoEndPopup).AttachExternalCancellation(cancellationToken);
			demoEndPopup.Show(room.PaidTicketCount, leftCount);
		}

		// [recovered]
		private void HideDemoEnd()
		{
			if (!(demoEndPopup == null))
			{
				demoEndPopup.Hide();
				demoEndPopup = null;
			}
		}

		// [recovered]
		private void ResumeTime()
		{
			if (isTimePaused)
			{
				timeService.PlayNormalTime();
				isTimePaused = false;
			}
		}
	}
}
