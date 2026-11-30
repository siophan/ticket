using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.UIService;
using GameScripts.UI.Buttons;
using GameScripts.UI.Common;
using UnityEngine;

namespace GameScripts.Levels
{
	public class LevelRestartButtonHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private CubequadButton button;

		private GameStateMachine gameStateMachine;

		private IUIService uiFactory;

		// [recovered]
		[Inject]
		private void Construct(GameStateMachine gameStateMachine, IUIService uiFactory)
		{
			this.uiFactory = uiFactory;
			this.gameStateMachine = gameStateMachine;
		}

		// [recovered]
		private void OnEnable()
		{
			button.OnClickUp += TryRestartLevel;
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= TryRestartLevel;
		}

		// [recovered]
		private void TryRestartLevel()
		{
			RestartLevel(this.GetCancellationTokenOnDestroy()).Forget();
		}

		// [recovered:inferred] unresolved generic extension between GetUIElement and the await read as AttachExternalCancellation
		private async UniTaskVoid RestartLevel(CancellationToken cancellationToken)
		{
			VignetteView vignette = await uiFactory.GetUIElement<VignetteView>(UIElementId.Vignette).AttachExternalCancellation(cancellationToken);
			vignette.HideAll();
			gameStateMachine.GetState<LevelLoadingState>().CurrentLevelLoadingAction = LevelLoadingState.LevelLoadingAction.RestartCurrentLevel;
			gameStateMachine.Enter<LevelLoadingState>();
		}
	}
}
