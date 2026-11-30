using System;
using GameScripts.Core.Common;
using GameScripts.Core.Services;

namespace GameScripts.Services.PlayerProgressService
{
	public interface IPlayerProgressService : IService, IInjectable, ISaveable
	{
		PlayerProgress PlayerProgress { get; }

		RuntimePlayerProgress RuntimePlayerProgress { get; }

		bool HasGameInProgress { get; }

		event Action OnSaving;

		void Clear();

		void ClearGameProgress();
	}
}
