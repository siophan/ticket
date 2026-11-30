using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.UpdateProvider;
using Steamworks;
using UnityEngine;

namespace GameScripts.Services.SteamService;

public class SteamService : ISteamService, IService, IInjectable
{
	private bool IsOverlayOpen__BackingField;

	private bool IsUnlicensedCopy__BackingField;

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

	private bool AreAchievementsReady__BackingField;

	public bool IsOverlayOpen
	{
		get
		{
			return IsOverlayOpen__BackingField;
		}
		private set
		{
			IsOverlayOpen__BackingField = value;
		}
	}

	public bool IsUnlicensedCopy
	{
		get
		{
			return IsUnlicensedCopy__BackingField;
		}
		private set
		{
			IsUnlicensedCopy__BackingField = value;
		}
	}

	public bool IsRunningOnSteamDeck => field;

	public unsafe bool IsTranslatingPlayStationPad
	{
		get
		{
			//IL_008b: Expected Obj, but got I4
			//IL_0198: Expected I4, but got Obj
			//IL_0106: Expected VT, but got Ref
			//IL_0135: Expected Obj, but got I4
			bool flag3;
			if (isSteamInputStarted)
			{
				float unscaledTime = Time.unscaledTime;
				if (!(unscaledTime < nextTranslatedPadReadTime))
				{
					float unscaledTime2 = Time.unscaledTime;
					float num = unscaledTime2 + 1f;
					nextTranslatedPadReadTime = num;
					int connectedControllers = SteamInput.GetConnectedControllers(translatedPads);
					object obj = connectedControllers - 1;
					bool flag = obj == null;
					bool flag2 = connectedControllers != 1;
					flag3 = flag;
					if (!flag2)
					{
						InputHandle_t[] array = translatedPads;
						if (array.Length > 0)
						{
							ESteamInputType inputTypeForHandle = SteamInput.GetInputTypeForHandle((InputHandle_t)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array[0]));
							if (inputTypeForHandle != ESteamInputType.k_ESteamInputType_PS4Controller)
							{
								object obj2 = inputTypeForHandle + -12;
								if ((nint)obj2 > 1)
								{
									flag3 = false;
									goto IL_017b;
								}
							}
							isTranslatingPlayStationPad = true;
							return true;
						}
						IndexOutOfRangeException ex = new IndexOutOfRangeException();
						return (byte)(int)ex != 0;
					}
					goto IL_017b;
				}
			}
			goto IL_0174;
			IL_017b:
			isTranslatingPlayStationPad = flag3;
			goto IL_0174;
			IL_0174:
			return isTranslatingPlayStationPad;
		}
	}

	public bool AreAchievementsReady
	{
		get
		{
			return AreAchievementsReady__BackingField;
		}
		private set
		{
			AreAchievementsReady__BackingField = value;
		}
	}

	private bool IsSteamRequired
	{
		get
		{
			//IL_009e: Expected I4, but got Obj
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Expected I4, but got Unknown
			if (Debug.isDebugBuild)
			{
				return false;
			}
			if (configsProvider != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
					object obj2 = default;
					return (byte)(obj2 ^ 1) != 0;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private void Construct(IConfigsProvider configsProvider, IUpdateProvider updateProvider)
	{
		this.configsProvider = configsProvider;
		this.updateProvider = updateProvider;
	}

	public void Initialize()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
		object obj = default;
		uint num;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rax_v5+1C]");
			num = 0u;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rax_v5+18]");
			num = 0u;
		}
		if (num != 0)
		{
			StartSteam(num);
		}
		else
		{
			Debug.LogWarning("Steam is off: SteamConfig has no app id for this build.");
		}
	}

	public bool TryOpenStoreOverlay()
	{
		//IL_00bf: Expected I4, but got Obj
		//IL_00a5: Expected VT, but got I
		if (isStarted && !IsUnlicensedCopy__BackingField && SteamUtils.IsOverlayEnabled())
		{
			if (configsProvider != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v130 @ rax_v7+18]");
					SteamFriends.ActivateGameOverlayToStore((AppId_t)0, EOverlayToStoreFlag.k_EOverlayToStoreFlag_None);
					return true;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	public bool TryShowOnScreenKeyboard(RectInt textField)
	{
		if (!isStarted)
		{
			isOnScreenKeyboardShown = false;
			return false;
		}
		int num = textField.m_XMin;
		int num2 = textField.m_Width + textField.m_XMin;
		int height = Screen.height;
		int num3 = textField.m_YMin;
		int num4 = textField.m_Height + textField.m_YMin;
		if (textField.m_YMin <= num4)
		{
			num3 = num4;
		}
		int nTextFieldYPosition = height - num3;
		if (num >= num2)
		{
			num = num2;
		}
		int nTextFieldHeight = default;
		return isOnScreenKeyboardShown = SteamUtils.ShowFloatingGamepadTextInput(EFloatingGamepadTextInputMode.k_EFloatingGamepadTextInputModeModeMultipleLines, num, nTextFieldYPosition, textField.m_Width, nTextFieldHeight);
	}

	public void HideOnScreenKeyboard()
	{
		if (isOnScreenKeyboardShown)
		{
			isOnScreenKeyboardShown = false;
			bool flag = SteamUtils.DismissFloatingGamepadTextInput();
		}
	}

	public bool IsAchievementUnlocked(string steamName)
	{
		if (!AreAchievementsReady__BackingField)
		{
			return false;
		}
		bool achievement = SteamUserStats.GetAchievement(steamName, out var pbAchieved);
		return achievement & pbAchieved;
	}

	public void UnlockAchievement(string steamName)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929784]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		if (AreAchievementsReady__BackingField && !SteamUserStats.SetAchievement(steamName))
		{
			WarnOfUnknownName("achievement", steamName);
		}
	}

	public void SetStat(string steamName, int value)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929785]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		if (AreAchievementsReady__BackingField && !SteamUserStats.SetStat(steamName, value))
		{
			WarnOfUnknownName("whole-number stat", steamName);
		}
	}

	public void StoreStats()
	{
		if (AreAchievementsReady__BackingField)
		{
			bool flag = SteamUserStats.StoreStats();
		}
	}

	private void OnUserStatsReceived(UserStatsReceived_t stats)
	{
		//IL_0086: Invalid comparison between I8 and VT
		//IL_0045: Expected Obj, but got I4
		AppId_t appID = SteamUtils.GetAppID();
		CGameID cGameID = new CGameID(appID);
		if ((object)stats.m_nGameID == (object)cGameID)
		{
			CSteamID steamID = SteamUser.GetSteamID();
			CSteamID cSteamID = default;
			if (cSteamID == steamID)
			{
				object obj = stats.m_eResult - 1;
				bool flag = obj == null;
				AreAchievementsReady__BackingField = flag;
			}
		}
	}

	private void WarnOfUnknownName(string kind, string steamName)
	{
		if (unknownSteamNames.Add(steamName))
		{
			string message = "Steam has no " + kind + " " + steamName + " for this app.";
			Debug.LogWarning(message);
		}
	}

	private unsafe void ReadTranslatedPad()
	{
		//IL_0045: Expected Obj, but got I4
		//IL_009e: Expected VT, but got Ref
		//IL_00cd: Expected Obj, but got I4
		float unscaledTime = Time.unscaledTime;
		float num = unscaledTime + 1f;
		nextTranslatedPadReadTime = num;
		int connectedControllers = SteamInput.GetConnectedControllers(translatedPads);
		object obj = connectedControllers - 1;
		bool flag = obj == null;
		bool flag2 = connectedControllers != 1;
		bool flag3 = flag;
		if (!flag2)
		{
			InputHandle_t[] array = translatedPads;
			ESteamInputType inputTypeForHandle = SteamInput.GetInputTypeForHandle((InputHandle_t)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array[0]));
			if (inputTypeForHandle != ESteamInputType.k_ESteamInputType_PS4Controller)
			{
				object obj2 = inputTypeForHandle + -12;
				if ((nint)obj2 > 1)
				{
					flag3 = false;
					goto IL_0107;
				}
			}
			isTranslatingPlayStationPad = true;
			return;
		}
		goto IL_0107;
		IL_0107:
		isTranslatingPlayStationPad = flag3;
	}

	private uint GetAppId()
	{
		//IL_00c1: Expected I4, but got Obj
		if (configsProvider != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
			if (configsProvider != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
					object obj2 = default;
					if (obj2 != null)
					{
						object obj3 = default;
						if (obj3 != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+1C]");
							return 0u;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+18]");
						return 0u;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	private void StartSteam(uint appId)
	{
		if (IsSteamRequired)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18042F580");
			object obj = default;
			if (obj != null)
			{
				Application.Quit();
				return;
			}
		}
		if (!IsSteamRequired)
		{
			uint num = default;
			string value = num.ToString();
			Environment.SetEnvironmentVariable("SteamAppId", value);
		}
		if (SteamAPI.InitEx(out var OutSteamErrMsg) == ESteamAPIInitResult.k_ESteamAPIInitResult_OK)
		{
			Callback<GameOverlayActivated_t>.DispatchDelegate func = OnOverlayActivated;
			Callback<GameOverlayActivated_t> callback = Callback<GameOverlayActivated_t>.Create(func);
			overlayActivated = callback;
			Callback<UserStatsReceived_t>.DispatchDelegate func2 = OnUserStatsReceived;
			Callback<UserStatsReceived_t> callback2 = Callback<UserStatsReceived_t>.Create(func2);
			userStatsReceived = callback2;
			Action action = SteamAPI.RunCallbacks;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			Action value2 = Shutdown;
			Application.quitting += value2;
			isStarted = true;
			bool flag = SteamInput.Init(bExplicitlyCallRunFrame: false);
			isSteamInputStarted = flag;
		}
		else
		{
			OnStartFailed(OutSteamErrMsg);
		}
	}

	private void OnStartFailed(string reason)
	{
		if (IsSteamRequired)
		{
			string message = "Steam couldn't confirm the game, so it quits: " + reason;
			Debug.LogError(message);
			Application.Quit();
		}
		else
		{
			string message2 = "Steam is off: " + reason;
			Debug.LogWarning(message2);
		}
	}

	private void OnOverlayActivated(GameOverlayActivated_t overlay)
	{
		bool flag = overlay.m_bActive < 0;
		bool flag2 = overlay.m_bActive == 0;
		bool flag3 = !flag;
		bool flag4 = !flag2;
		bool flag5 = flag4 & flag3;
		IsOverlayOpen__BackingField = flag5;
	}

	private void Shutdown()
	{
		Action value = Shutdown;
		Application.quitting -= value;
		Action action = SteamAPI.RunCallbacks;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		overlayActivated.Dispose();
		userStatsReceived.Dispose();
		if (isSteamInputStarted)
		{
			bool flag = SteamInput.Shutdown();
		}
		SteamAPI.Shutdown();
		isOnScreenKeyboardShown = false;
		IsOverlayOpen__BackingField = false;
		isStarted = false;
		isTranslatingPlayStationPad = false;
	}

	public SteamService()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("SteamDeck");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
		bool flag = default;
		IsRunningOnSteamDeck = flag;
		InputHandle_t[] array = new InputHandle_t[16];
		translatedPads = array;
		HashSet<string> hashSet = (HashSet<string>)(object)new HashSet<System.__Canon>();
		unknownSteamNames = hashSet;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
