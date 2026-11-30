using GameScripts.Core.Common;
using GameScripts.Core.Services;

namespace GameScripts.Achievements
{
	public interface IAchievementsService : IService, IInjectable
	{
		void Initialize();

		void ReportMoment(AchievementCondition moment);
	}
}
