using GameScripts.Core.Common;
using GameScripts.Core.Services;

namespace GameScripts.Services.AnalyticsService.Common
{
	public interface IAnalyticsService : IAnalyticsManager, IService, IInjectable
	{
		string PlayerId { get; }

		float RunPlaytimeSeconds { get; }
	}
}
