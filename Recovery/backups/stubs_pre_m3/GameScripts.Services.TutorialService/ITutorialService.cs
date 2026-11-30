using GameScripts.Core.Common;
using GameScripts.Core.Services;

namespace GameScripts.Services.TutorialService
{
	public interface ITutorialService : IService, IInjectable
	{
		void StartTutorial(TutorialId id);

		void StopTutorial(TutorialId id);

		void TryStartAllUncompletedTutorials();
	}
}
