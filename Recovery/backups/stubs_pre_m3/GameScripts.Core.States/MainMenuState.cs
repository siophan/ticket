using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.TutorialService;
using GameScripts.Services.UIService;

namespace GameScripts.Core.States
{
	public class MainMenuState : IState, IInjectable
	{
		private IUIService uiFactory;

		private ILevelsService levelsService;

		private ITutorialService tutorialService;

		private IAudioService audioService;

		[Inject]
		private void Construct(IUIService uiFactory, ILevelsService levelsService, ITutorialService tutorialService, IAudioService audioService)
		{
		}

		public void Enter()
		{
		}

		public void Exit()
		{
		}
	}
}
