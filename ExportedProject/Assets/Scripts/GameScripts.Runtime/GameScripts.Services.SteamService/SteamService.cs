using System;
using System.Collections.Generic;
using GameScripts.Configs;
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

		private readonly InputHandle_t[] translatedPads = new InputHandle_t[16];

		private readonly HashSet<string> unknownSteamNames = new HashSet<string>();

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

		// [recovered]
		public bool IsRunningOnSteamDeck { get; } = Environment.GetEnvironmentVariable("SteamDeck") == "1";

		// [recovered]
		public bool IsTranslatingPlayStationPad
		{
			get
			{
				if (isSteamInputStarted && Time.unscaledTime >= nextTranslatedPadReadTime)
				{
					ReadTranslatedPad();
				}
				return isTranslatingPlayStationPad;
			}
		}

		public bool AreAchievementsReady { get; private set; }

		// [recovered] GameConfig getter is folded to "return true" (IsDemo constant)
		private bool IsSteamRequired
		{
			get
			{
				if (Debug.isDebugBuild)
				{
					return false;
				}
				return !configsProvider.GetConfig<GameConfig>().IsDemo;
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, IUpdateProvider updateProvider)
		{
			this.configsProvider = configsProvider;
			this.updateProvider = updateProvider;
		}

		// [recovered] catch type not visible in the binary; Exception assumed
		public void Initialize()
		{
			try
			{
				uint appId = GetAppId();
				if (appId == 0)
				{
					Debug.LogWarning("Steam is off: SteamConfig has no app id for this build.");
				}
				else
				{
					StartSteam(appId);
				}
			}
			catch (Exception ex)
			{
				OnStartFailed(ex.Message);
			}
		}

		// [recovered]
		public bool TryOpenStoreOverlay()
		{
			if (!isStarted || IsUnlicensedCopy || !SteamUtils.IsOverlayEnabled())
			{
				return false;
			}
			SteamFriends.ActivateGameOverlayToStore(new AppId_t(configsProvider.GetConfig<SteamConfig>().AppId), EOverlayToStoreFlag.k_EOverlayToStoreFlag_None);
			return true;
		}

		// [recovered]
		public bool TryShowOnScreenKeyboard(RectInt textField)
		{
			if (!isStarted)
			{
				isOnScreenKeyboardShown = false;
				return false;
			}
			isOnScreenKeyboardShown = SteamUtils.ShowFloatingGamepadTextInput(EFloatingGamepadTextInputMode.k_EFloatingGamepadTextInputModeModeMultipleLines, textField.xMin, Screen.height - textField.yMax, textField.width, textField.height);
			return isOnScreenKeyboardShown;
		}

		// [recovered]
		public void HideOnScreenKeyboard()
		{
			if (isOnScreenKeyboardShown)
			{
				isOnScreenKeyboardShown = false;
				SteamUtils.DismissFloatingGamepadTextInput();
			}
		}

		// [recovered]
		public bool IsAchievementUnlocked(string steamName)
		{
			bool achieved = false;
			if (AreAchievementsReady)
			{
				return SteamUserStats.GetAchievement(steamName, out achieved) && achieved;
			}
			return false;
		}

		// [recovered]
		public void UnlockAchievement(string steamName)
		{
			if (AreAchievementsReady && !SteamUserStats.SetAchievement(steamName))
			{
				WarnOfUnknownName("achievement", steamName);
			}
		}

		// [recovered]
		public void SetStat(string steamName, int value)
		{
			if (AreAchievementsReady && !SteamUserStats.SetStat(steamName, value))
			{
				WarnOfUnknownName("whole-number stat", steamName);
			}
		}

		// [recovered]
		public void StoreStats()
		{
			if (AreAchievementsReady)
			{
				SteamUserStats.StoreStats();
			}
		}

		// [recovered]
		private void OnUserStatsReceived(UserStatsReceived_t stats)
		{
			if (stats.m_nGameID == (ulong)new CGameID(SteamUtils.GetAppID()) && !(stats.m_steamIDUser != SteamUser.GetSteamID()))
			{
				AreAchievementsReady = stats.m_eResult == EResult.k_EResultOK;
			}
		}

		// [recovered]
		private void WarnOfUnknownName(string kind, string steamName)
		{
			if (unknownSteamNames.Add(steamName))
			{
				Debug.LogWarning("Steam has no " + kind + " " + steamName + " for this app.");
			}
		}

		// [recovered]
		private void ReadTranslatedPad()
		{
			nextTranslatedPadReadTime = Time.unscaledTime + TranslatedPadReadInterval;
			bool isPlayStationPad = false;
			if (SteamInput.GetConnectedControllers(translatedPads) == 1)
			{
				ESteamInputType inputType = SteamInput.GetInputTypeForHandle(translatedPads[0]);
				isPlayStationPad = inputType == ESteamInputType.k_ESteamInputType_PS4Controller || inputType == ESteamInputType.k_ESteamInputType_PS3Controller || inputType == ESteamInputType.k_ESteamInputType_PS5Controller;
			}
			isTranslatingPlayStationPad = isPlayStationPad;
		}

		// [recovered]
		private uint GetAppId()
		{
			SteamConfig steamConfig = configsProvider.GetConfig<SteamConfig>();
			if (!configsProvider.GetConfig<GameConfig>().IsDemo)
			{
				return steamConfig.AppId;
			}
			return steamConfig.DemoAppId;
		}

		// [recovered]
		private void StartSteam(uint appId)
		{
			if (IsSteamRequired && SteamAPI.RestartAppIfNecessary(new AppId_t(appId)))
			{
				Application.Quit();
				return;
			}
			if (!IsSteamRequired)
			{
				Environment.SetEnvironmentVariable("SteamAppId", appId.ToString());
			}
			if (SteamAPI.InitEx(out string errorMessage) != ESteamAPIInitResult.k_ESteamAPIInitResult_OK)
			{
				OnStartFailed(errorMessage);
				return;
			}
			overlayActivated = Callback<GameOverlayActivated_t>.Create(OnOverlayActivated);
			userStatsReceived = Callback<UserStatsReceived_t>.Create(OnUserStatsReceived);
			updateProvider.OnUpdate += SteamAPI.RunCallbacks;
			Application.quitting += Shutdown;
			isStarted = true;
			isSteamInputStarted = SteamInput.Init(false);
		}

		// [recovered]
		private void OnStartFailed(string reason)
		{
			if (IsSteamRequired)
			{
				Debug.LogError("Steam couldn't confirm the game, so it quits: " + reason);
				Application.Quit();
			}
			else
			{
				Debug.LogWarning("Steam is off: " + reason);
			}
		}

		// [recovered]
		private void OnOverlayActivated(GameOverlayActivated_t overlay)
		{
			IsOverlayOpen = overlay.m_bActive != 0;
		}

		// [recovered]
		private void Shutdown()
		{
			Application.quitting -= Shutdown;
			updateProvider.OnUpdate -= SteamAPI.RunCallbacks;
			overlayActivated.Dispose();
			userStatsReceived.Dispose();
			if (isSteamInputStarted)
			{
				SteamInput.Shutdown();
			}
			SteamAPI.Shutdown();
			isOnScreenKeyboardShown = false;
			AreAchievementsReady = false;
			IsOverlayOpen = false;
			isStarted = false;
			isSteamInputStarted = false;
			isTranslatingPlayStationPad = false;
		}
	}
}
