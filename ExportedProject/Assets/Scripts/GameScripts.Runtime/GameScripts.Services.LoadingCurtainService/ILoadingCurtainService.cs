using GameScripts.Core.Common;
using GameScripts.Core.Services;

namespace GameScripts.Services.LoadingCurtainService
{
	public interface ILoadingCurtainService : IService, IInjectable
	{
		void Show();

		void Hide();
	}
}
