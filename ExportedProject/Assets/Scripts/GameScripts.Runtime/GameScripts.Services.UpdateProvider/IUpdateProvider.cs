using System;
using GameScripts.Core.Common;
using GameScripts.Core.Services;

namespace GameScripts.Services.UpdateProvider
{
	public interface IUpdateProvider : IService, IInjectable
	{
		event Action OnUpdate;

		event Action OnAppFocusLost;

		event Action OnAppFocusEnter;
	}
}
