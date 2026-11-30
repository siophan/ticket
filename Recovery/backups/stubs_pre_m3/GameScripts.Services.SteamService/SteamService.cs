using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.UpdateProvider;
using Steamworks;
using UnityEngine;

namespace GameScripts.Services.SteamService
{
	public class SteamService : ISteamService, IService, IInjectable
	{
		private const float TranslatedPadReadInterval = 1f;

		private readonly InputHandle_t[] translatedPads;

		private readonly HashSet<string> unknownSteamNames;

		private IConfigsProvider configsProvider;

		private IUpdateProvider updateProvider;

		private Callback<GameOverlayActivated_t> overlayActivated;

		private Callback<UserStatsReceived_t> userStatsReceived;

		private float nextTranslatedPadReadTime;

		private bool isStarted;

		private bool isSteamInputStarted;

		private bool isTranslatingPlayStationPad;

		private bool isOnScreenKeyboardShown;

		public bool IsOverlayOpen { get; private set; }

		public bool IsUnlicensedCopy { get; private set; }

		public bool IsRunningOnSteamDeck { get; }

		public bool IsTranslatingPlayStationPad => false;

		public bool AreAchievementsReady { get; private set; }

		private bool IsSteamRequired => false;

		[Inject]
		private void Construct(IConfigsProvider configsProvider, IUpdateProvider updateProvider)
		{
		}

		public void Initialize()
		{
		}

		public bool TryOpenStoreOverlay()
		{
			return false;
		}

		public bool TryShowOnScreenKeyboard(RectInt textField)
		{
			return false;
		}

		public void HideOnScreenKeyboard()
		{
		}

		public bool IsAchievementUnlocked(string steamName)
		{
			return false;
		}

		public void UnlockAchievement(string steamName)
		{
		}

		public void SetStat(string steamName, int value)
		{
		}

		public void StoreStats()
		{
		}

		private void OnUserStatsReceived(UserStatsReceived_t stats)
		{
		}

		private void WarnOfUnknownName(string kind, string steamName)
		{
		}

		private void ReadTranslatedPad()
		{
		}

		private uint GetAppId()
		{
			return 0u;
		}

		private void StartSteam(uint appId)
		{
		}

		private void OnStartFailed(string reason)
		{
		}

		private void OnOverlayActivated(GameOverlayActivated_t overlay)
		{
		}

		private void Shutdown()
		{
		}
	}
}
