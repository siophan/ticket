using System;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SaveGameService;

namespace GameScripts.Services.PlayerProgressService
{
	public class PlayerProgressService : IPlayerProgressService, IService, IInjectable, ISaveable
	{
		private PlayerProgress playerProgress;

		private GameScripts.Services.SaveGameService.SaveGameService saveGameService;

		private IConfigsProvider configsProvider;

		private const string ProgressKey = "progress";

		[CompilerGenerated]
		private Action m_OnSaving;

		public PlayerProgress PlayerProgress
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public RuntimePlayerProgress RuntimePlayerProgress { get; private set; }

		public bool HasGameInProgress => false;

		public event Action OnSaving
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(GameScripts.Services.SaveGameService.SaveGameService saveGameService, IConfigsProvider configsProvider)
		{
		}

		public void Save()
		{
		}

		public void Load()
		{
		}

		private void FixPlayerProgress()
		{
		}

		private void DrawEndingForOpenVault()
		{
		}

		private void MoveSoundAndRumbleSwitchesIntoSettings()
		{
		}

		public void Clear()
		{
		}

		public void ClearGameProgress()
		{
		}

		private void DealVaultCode()
		{
		}
	}
}
