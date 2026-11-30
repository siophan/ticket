using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Services.SteamService
{
	public interface ISteamService : IService, IInjectable
	{
		bool IsOverlayOpen { get; }

		bool IsUnlicensedCopy { get; }

		bool IsRunningOnSteamDeck { get; }

		bool IsTranslatingPlayStationPad { get; }

		bool AreAchievementsReady { get; }

		void Initialize();

		bool IsAchievementUnlocked(string steamName);

		void UnlockAchievement(string steamName);

		void SetStat(string steamName, int value);

		void StoreStats();

		bool TryOpenStoreOverlay();

		bool TryShowOnScreenKeyboard(RectInt textField);

		void HideOnScreenKeyboard();
	}
}
