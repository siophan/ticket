using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.VibrationsService;
using GameScripts.UI.Common;
using GameScripts.UI.Windows.FailWindow;

namespace GameScripts.Core.States
{
	public class LevelFailedState : LevelFinishedState
	{
		private IVibrationsService vibrationsService;

		private FailWindow failWindow;

		// [recovered]
		[Inject]
		private void Construct(IVibrationsService vibrationsService)
		{
			this.vibrationsService = vibrationsService;
		}

		// [recovered]
		protected override async UniTask EnterAsync(CancellationToken cancellationToken)
		{
			await base.EnterAsync(cancellationToken);
			await UniTask.Delay(TimeSpan.FromSeconds(0.5), false, PlayerLoopTiming.Update, cancellationToken);
			failWindow = await uiFactory.GetUIElement<FailWindow>(UIElementId.FailWindow).AttachExternalCancellation(cancellationToken);
			failWindow.OnContinueClicked += FailWindowOnContinueClicked;
			failWindow.OpenAnimated();
			vibrationsService.TriggerFailure();
		}

		// [recovered]
		protected override void OnExit()
		{
			UnsubscribeFromFailWindow();
			((ISaveable)playerProgressService).Save();
		}

		// [recovered]
		private void UnsubscribeFromFailWindow()
		{
			if (!(failWindow == null))
			{
				failWindow.OnContinueClicked -= FailWindowOnContinueClicked;
				failWindow = null;
			}
		}

		// [recovered]
		private void FailWindowOnContinueClicked()
		{
			TryRestartLevel();
		}
	}
}
