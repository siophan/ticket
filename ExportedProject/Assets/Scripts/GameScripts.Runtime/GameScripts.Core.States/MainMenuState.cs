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

		// [recovered]
		[Inject]
		private void Construct(IUIService uiFactory, ILevelsService levelsService, ITutorialService tutorialService, IAudioService audioService)
		{
			this.uiFactory = uiFactory;
			this.levelsService = levelsService;
			this.tutorialService = tutorialService;
			this.audioService = audioService;
		}

		// [recovered]
		public void Enter()
		{
			audioService.Stop(SoundId.RoomAmbience);
			audioService.PlayMusic(SoundId.MainMenuMusic);
			uiFactory.MainMenu.OpenAnimated();
			levelsService.DestroyCurrentLevel();
			tutorialService.TryStartAllUncompletedTutorials();
		}

		public void Exit()
		{
		}
	}
}
