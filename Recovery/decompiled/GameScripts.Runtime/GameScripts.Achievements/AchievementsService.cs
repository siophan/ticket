using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SteamService;
using GameScripts.Services.UpdateProvider;
using GameScripts.StoryNotes;
using GameScripts.TicketRooms;
using GameScripts.Upgrades;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.Achievements;

public class AchievementsService : IAchievementsService, IService, IInjectable
{
	private readonly List<AchievementConfig> waiting;

	private readonly Dictionary<string, int> sentStats;

	private IConfigsProvider configsProvider;

	private IPlayerProgressService playerProgressService;

	private IUpdateProvider updateProvider;

	private ISteamService steamService;

	private IUpgradesService upgradesService;

	private ILevelsService levelsService;

	private AchievementsConfig config;

	private float nextCheckTime;

	private bool isWatching;

	private bool isWaitingListRead;

	private bool hasUnstoredChanges;

	private PlayerProgress Progress
	{
		get
		{
			//IL_000d: Expected I, but got Obj
			//IL_00bc: Expected Obj, but got I
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Expected Obj, but got Unknown
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Expected Obj, but got Unknown
			//IL_0045: Expected Obj, but got I
			//IL_004e: Expected Obj, but got I4
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected Obj, but got Unknown
			IPlayerProgressService playerProgressService = this.playerProgressService;
			nint num;
			object obj2 = default;
			if (this.playerProgressService != null)
			{
				num = (nint)playerProgressService;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r10_v1 (Il2CppClass<GameScripts.Services.PlayerProgressService.IPlayerProgressService>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0085;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r10_v1 (Il2CppClass<GameScripts.Services.PlayerProgressService.IPlayerProgressService>)+90]");
				object obj = 0;
				obj2 = 0;
				while (true)
				{
					object obj3 = obj2 + obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r8_v4+v57 @ rax_v7*8]");
					if (0 == (nint)typeof(IPlayerProgressService))
					{
						break;
					}
					obj2++;
					object obj4 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r10_v1 (Il2CppClass<GameScripts.Services.PlayerProgressService.IPlayerProgressService>)+126]");
					if ((nint)obj4 < 0)
					{
						continue;
					}
					goto IL_0085;
				}
				goto IL_0099;
			}
			goto IL_00ef;
			IL_00ef:
			return (PlayerProgress)(object)new NullReferenceException();
			IL_0085:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v85 @ rax_v4] (should have been resolved before IL gen)");
			goto IL_0099;
			IL_0099:
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r8_v4+8+v140 @ rcx_v8*8]");
			object obj6 = (nint)0 + (nint)2;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v122 @ rax_v13] (should have been resolved before IL gen)");
			goto IL_00ef;
		}
	}

	private void Construct(IConfigsProvider configsProvider, IPlayerProgressService playerProgressService, IUpdateProvider updateProvider, ISteamService steamService, IUpgradesService upgradesService, ILevelsService levelsService)
	{
		this.configsProvider = configsProvider;
		this.playerProgressService = playerProgressService;
		this.updateProvider = updateProvider;
		ISteamService steamService2 = default;
		this.steamService = steamService2;
		IUpgradesService upgradesService2 = default;
		this.upgradesService = upgradesService2;
		ILevelsService levelsService2 = default;
		this.levelsService = levelsService2;
	}

	public void Initialize()
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_023a: Expected Obj, but got I
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Expected Obj, but got Unknown
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_0105: Expected I, but got Obj
		//IL_019d: Expected Obj, but got I
		//IL_013d: Expected Obj, but got I
		//IL_0146: Expected Obj, but got I4
		//IL_0292: Expected Obj, but got I
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected Obj, but got Unknown
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Expected Obj, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected Obj, but got Unknown
		IConfigsProvider configsProvider = this.configsProvider;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v159 @ r8_v16+v162 @ rax_v34*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v159 @ r8_v16+8+v219 @ rdx_v21*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rbp_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ rax_v4+8]");
		GameConfig gameConfig = ((IConfigsProvider)0).GetConfig<GameConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v235 @ rax_v5 (GameScripts.Configs.GameConfig)+8] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
		object obj10 = default;
		if (obj10 != null)
		{
			return;
		}
		IConfigsProvider configsProvider2 = this.configsProvider;
		nint num4 = 0;
		nint num5 = (nint)configsProvider2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v310 @ r9_v4 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_017d;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v310 @ r9_v4 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj11 = 0;
		object obj12 = 0;
		while (true)
		{
			object obj13 = obj12 + obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v324 @ r8_v13+v329 @ rax_v23*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj12++;
			object obj14 = obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v310 @ r9_v4 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj14 < 0)
			{
				continue;
			}
			goto IL_017d;
		}
		object obj15 = obj12 + obj12;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v324 @ r8_v13+8+v381 @ rdx_v18*8]");
		nint num6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rbp_v5 (Il2CppMethodInfo)+50]");
		object obj16 = num6 + 0;
		object obj17 = obj16 + 19;
		object obj18 = obj17 << 4;
		object obj19 = obj18 + num5;
		goto IL_018c;
		IL_018c:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v383 @ rax_v9+8]");
		AchievementsConfig achievementsConfig = ((IConfigsProvider)0).GetConfig<AchievementsConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v398 @ rax_v10 (GameScripts.Achievements.AchievementsConfig)+8] (should have been resolved before IL gen)");
		AchievementsConfig achievementsConfig2 = default;
		config = achievementsConfig2;
		isWatching = true;
		Action action = Update;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action action2 = StoreChanges;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		return;
		IL_017d:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_018c;
	}

	public void ReportMoment(AchievementCondition moment)
	{
		if (!isWatching)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			return;
		}
		if (!isWaitingListRead)
		{
			ReadWaitingList();
		}
		List<AchievementConfig> list = waiting;
		bool flag = (nint)waiting < 0;
		int num = list._size - 1;
		if (!flag)
		{
			do
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v108 @ rax_v13+18]");
				if ((nint)0 == (nint)moment)
				{
					Unlock(num);
				}
				num--;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v108 @ rax_v13+18]");
			}
			while ((nint)0 >= (nint)moment);
		}
		if (hasUnstoredChanges)
		{
			hasUnstoredChanges = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private void Update()
	{
		//IL_00f2: Expected Obj, but got I4
		//IL_016e: Expected Obj, but got I4
		float unscaledTime = Time.unscaledTime;
		if (nextCheckTime > unscaledTime)
		{
			return;
		}
		float unscaledTime2 = Time.unscaledTime;
		AchievementsConfig achievementsConfig = config;
		float num = unscaledTime2 + achievementsConfig.CheckInterval__BackingField;
		nextCheckTime = num;
		if (!isWatching)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			return;
		}
		if (!isWaitingListRead)
		{
			ReadWaitingList();
		}
		List<AchievementConfig> list = waiting;
		bool flag = (nint)waiting < 0;
		int num2 = list._size - 1;
		object obj2 = 0;
		if (flag)
		{
			return;
		}
		AchievementConfig achievement = default;
		bool flag2;
		do
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			long count = GetCount(achievement);
			SendProgress(achievement, count);
			flag2 = IsEarned(achievement, count);
			if (flag2)
			{
				Unlock(num2);
				obj2 = 1;
			}
			num2--;
		}
		while ((flag2 ? 1 : 0) >= (false ? 1 : 0));
		if (obj2 != null && hasUnstoredChanges)
		{
			hasUnstoredChanges = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private void CheckAchievements()
	{
		//IL_0095: Expected Obj, but got I4
		//IL_0111: Expected Obj, but got I4
		if (!isWatching)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			return;
		}
		if (!isWaitingListRead)
		{
			ReadWaitingList();
		}
		List<AchievementConfig> list = waiting;
		bool flag = (nint)waiting < 0;
		int num = list._size - 1;
		object obj2 = 0;
		if (flag)
		{
			return;
		}
		AchievementConfig achievement = default;
		bool flag2;
		do
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			long count = GetCount(achievement);
			SendProgress(achievement, count);
			flag2 = IsEarned(achievement, count);
			if (flag2)
			{
				Unlock(num);
				obj2 = 1;
			}
			num--;
		}
		while ((flag2 ? 1 : 0) >= (false ? 1 : 0));
		if (obj2 != null && hasUnstoredChanges)
		{
			hasUnstoredChanges = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private bool IsReady()
	{
		//IL_0092: Expected I4, but got Obj
		if (isWatching)
		{
			if (steamService == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null)
			{
				if (!isWaitingListRead)
				{
					ReadWaitingList();
				}
				return true;
			}
		}
		return false;
	}

	private void ReadWaitingList()
	{
		//IL_01d6: Expected Obj, but got I4
		//IL_01df: Expected Obj, but got I4
		//IL_0059: Expected I, but got Obj
		//IL_0091: Expected Obj, but got I
		//IL_009a: Expected Obj, but got I4
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		//IL_0189: Expected Obj, but got I
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected Obj, but got Unknown
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		AchievementsConfig achievementsConfig = config;
		isWaitingListRead = true;
		object obj = 0;
		object obj2 = 0;
		object obj12 = default;
		AchievementConfig item = default;
		while (true)
		{
			List<AchievementConfig> list = achievementsConfig.Achievements__BackingField;
			if ((nint)obj2 >= list._size)
			{
				break;
			}
			AchievementsConfig achievementsConfig2 = config;
			ISteamService steamService = this.steamService;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			nint num = (nint)steamService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r10_v2 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00d1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r10_v2 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ r8_v10+v266 @ rcx_v14*8]");
				if (0 == (nint)typeof(ISteamService))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r10_v2 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_00d1;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ r8_v10+8+v322 @ rcx_v16*8]");
			object obj8 = (nint)0 + (nint)6;
			object obj9 = obj8 + 19;
			object obj10 = obj9 << 4;
			object obj11 = obj10 + num;
			goto IL_00e0;
			IL_00d1:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00e0;
			IL_00e0:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v319 @ rax_v7] (should have been resolved before IL gen)");
			if (obj12 == null)
			{
				AchievementsConfig achievementsConfig3 = config;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				waiting.Add(item);
			}
			achievementsConfig = config;
			obj++;
			obj2 = obj;
		}
	}

	private long GetCount(AchievementConfig achievement)
	{
		//IL_006b: Expected I8, but got I4
		//IL_0041: Expected Obj, but got I8
		//IL_005b: Expected Obj, but got I8
		AchievementCondition achievementCondition = achievement.Condition__BackingField;
		if (achievement.Condition__BackingField <= AchievementCondition.VaultOpened)
		{
			object obj = 6442450944L;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rdx_v1+60A258+v42 @ rax_v4 (GameScripts.Achievements.AchievementCondition)*4]");
			object obj2 = 0 + 6442450944L;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v59 @ rcx_v3 (should have been resolved before IL gen)");
		}
		return 0L;
	}

	private bool IsEarned(AchievementConfig achievement, long count)
	{
		//IL_00f4: Expected Obj, but got I4
		//IL_025e: Expected I, but got Obj
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		//IL_01e4: Expected Obj, but got I8
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected I8, but got Unknown
		//IL_02f6: Expected Obj, but got I
		//IL_0296: Expected Obj, but got I
		//IL_029f: Expected Obj, but got I4
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_0319: Expected Obj, but got I
		//IL_0420: Expected I4, but got Obj
		//IL_0333: Expected Obj, but got I8
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Expected I8, but got Unknown
		//IL_03bd: Expected Obj, but got I
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Expected Obj, but got Unknown
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Expected Obj, but got Unknown
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Expected Obj, but got Unknown
		bool flag = achievement.Condition__BackingField == AchievementCondition.RoomCleared;
		if (achievement.Condition__BackingField != AchievementCondition.RoomCleared)
		{
			object obj = achievement.Condition__BackingField + -9;
			if (!flag)
			{
				object obj2 = obj - 1;
				if (!flag)
				{
					object obj3 = obj2 - 1;
					if (flag)
					{
						long num = count ^ count;
						long num2 = count & num;
						bool flag2 = num2 < 0;
						bool flag3 = count < 0;
						bool flag4 = count == 0;
						bool flag5 = flag3 == flag2;
						bool flag6 = !flag4;
						return flag6 & flag5;
					}
					if ((nint)obj3 == 1)
					{
						goto IL_015a;
					}
				}
				object obj4 = count - achievement.Threshold__BackingField;
				long num3 = count ^ achievement.Threshold__BackingField;
				long num4 = count ^ obj4;
				long num5 = num3 & num4;
				bool flag7 = num5 < 0;
				bool flag8 = (nint)obj4 < 0;
				return flag8 == flag7;
			}
			IConfigsProvider configsProvider = this.configsProvider;
			nint num6 = 0;
			nint num7 = (nint)configsProvider;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_02d6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
			object obj5 = 0;
			object obj6 = 0;
			while (true)
			{
				object obj7 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v337 @ r8_v8+v340 @ rax_v18*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				obj6++;
				object obj8 = obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
				if ((nint)obj8 < 0)
				{
					continue;
				}
				goto IL_02d6;
			}
			object obj9 = obj6 + obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v337 @ r8_v8+8+v395 @ rdx_v10*8]");
			nint num8 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rsi_v5 (Il2CppMethodInfo)+50]");
			object obj10 = num8 + 0;
			object obj11 = obj10 + 19;
			object obj12 = obj11 << 4;
			object obj13 = obj12 + num7;
			goto IL_02e5;
		}
		if (TryGetRestoredRoom(out var _))
		{
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_015a;
		IL_015a:
		return false;
		IL_02e5:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v396 @ rax_v8+8]");
		StoryNotesConfig storyNotesConfig = ((IConfigsProvider)0).GetConfig<StoryNotesConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v411 @ rax_v9 (GameScripts.StoryNotes.StoryNotesConfig)+8] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rax_v10+18]");
		object obj14 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ rax_v11+18]");
		object obj15 = count - 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ rax_v11+18]");
		long num9 = count ^ 0;
		long num10 = count ^ obj15;
		long num11 = num9 & num10;
		bool flag9 = num11 < 0;
		bool flag10 = (nint)obj15 < 0;
		return flag10 == flag9;
		IL_02d6:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_02e5;
	}

	private long GetClearedTicketCount()
	{
		//IL_00bc: Expected I8, but got Obj
		//IL_004e: Expected I8, but got I4
		//IL_00ae: Expected I8, but got I4
		if (TryGetRestoredRoom(out var room))
		{
			if ((object)room != null)
			{
				return room.PaidTicketCount__BackingField;
			}
		}
		else
		{
			PlayerProgress progress = Progress;
			if (progress != null && progress.TicketRooms__BackingField != null)
			{
				int paidTicketCount = progress.TicketRooms__BackingField.PaidTicketCount;
				return paidTicketCount;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (long)ex;
	}

	private bool IsRoomCleared(long clearedCount)
	{
		//IL_00d1: Expected I4, but got Obj
		//IL_006b: Expected Obj, but got I8
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected I8, but got Unknown
		bool flag = TryGetRestoredRoom(out var room);
		if (!flag)
		{
			return flag;
		}
		if ((object)room != null)
		{
			CodeTicketDealer component = room.GetComponent<CodeTicketDealer>();
			if ((object)component != null)
			{
				int prizeTicketCount = component.PrizeTicketCount;
				object obj = clearedCount - prizeTicketCount;
				long num = clearedCount ^ prizeTicketCount;
				long num2 = clearedCount ^ obj;
				long num3 = num & num2;
				bool flag2 = num3 < 0;
				bool flag3 = (nint)obj < 0;
				return flag3 == flag2;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe bool TryGetRestoredRoom(out TicketRoom room)
	{
		//IL_01b1: Expected I4, but got Obj
		//IL_005d: Expected I, but got Obj
		//IL_0095: Expected Obj, but got I
		//IL_009e: Expected Obj, but got I4
		//IL_016f: Expected Obj, but got I
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected Obj, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		ref TicketRoom reference = ref *(TicketRoom*)null;
		if (this.levelsService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj == null)
			{
				return false;
			}
			ILevelsService levelsService = this.levelsService;
			if (this.levelsService != null)
			{
				nint num = (nint)levelsService;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r9_v2 (Il2CppClass<GameScripts.Services.LevelsFactory.ILevelsService>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_00d5;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r9_v2 (Il2CppClass<GameScripts.Services.LevelsFactory.ILevelsService>)+90]");
				object obj2 = 0;
				object obj3 = 0;
				while (true)
				{
					object obj4 = obj3 + obj3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ r8_v7+v165 @ rax_v16*8]");
					if (0 == (nint)typeof(ILevelsService))
					{
						break;
					}
					obj3++;
					object obj5 = obj3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r9_v2 (Il2CppClass<GameScripts.Services.LevelsFactory.ILevelsService>)+126]");
					if ((nint)obj5 < 0)
					{
						continue;
					}
					goto IL_00d5;
				}
				object obj6 = obj3 + obj3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ r8_v7+8+v219 @ rcx_v11*8]");
				object obj7 = (nint)0 + (nint)10;
				object obj8 = obj7 + 19;
				object obj9 = obj8 << 4;
				object obj10 = obj9 + num;
				goto IL_00e4;
			}
		}
		goto IL_01a3;
		IL_00e4:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v216 @ rax_v7] (should have been resolved before IL gen)");
		object obj11 = default;
		if (obj11 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rax_v8+28]");
			reference = ref *(TicketRoom*)null;
			TicketRoom ticketRoom = room;
			if ((object)room != null)
			{
				return ticketRoom.IsRestored__BackingField;
			}
		}
		goto IL_01a3;
		IL_00d5:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00e4;
		IL_01a3:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private int CountFoundCodePieces()
	{
		//IL_014f: Expected I4, but got Obj
		PlayerProgress progress = Progress;
		if (progress != null)
		{
			VaultData vaultData = progress.Vault__BackingField;
			if (progress.Vault__BackingField != null)
			{
				List<CodeFragmentData> list = vaultData.Fragments__BackingField;
				bool flag = vaultData.Fragments__BackingField == null;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				if (!flag)
				{
					object obj = default;
					while (true)
					{
						if (num < list._size)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
							if (obj == null)
							{
								break;
							}
							num2++;
							int num4 = num3 + 1;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rax_v6+29]");
							if ((nint)0 == 0)
							{
								num4 = num3;
							}
							num = num2;
							num3 = num4;
							continue;
						}
						return num3;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	private void SendProgress(AchievementConfig achievement, long count)
	{
		//IL_0038: Expected I8, but got I4
		//IL_00aa: Expected I4, but got I8
		//IL_00c1: Expected I, but got Obj
		//IL_00f9: Expected Obj, but got I
		//IL_0102: Expected Obj, but got I4
		//IL_0185: Expected Obj, but got I
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected Obj, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Obj, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		if (string.IsNullOrEmpty(achievement.ProgressStat__BackingField))
		{
			return;
		}
		long num = Math.Min(count, 2147483647L);
		if (sentStats.TryGetValue(achievement.ProgressStat__BackingField, out var value) && value == num)
		{
			return;
		}
		((Dictionary<System.__Canon, int>)(object)sentStats).set_Item((System.__Canon)(object)achievement.ProgressStat__BackingField, (int)num);
		ISteamService steamService = this.steamService;
		nint num2 = (nint)steamService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ r9_v5 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0139;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ r9_v5 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v265 @ r8_v10+v270 @ rax_v16*8]");
			if (0 == (nint)typeof(ISteamService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ r9_v5 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0139;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v265 @ r8_v10+8+v324 @ rcx_v14*8]");
		object obj6 = (nint)0 + (nint)8;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_0148;
		IL_0139:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0148;
		IL_0148:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v321 @ rax_v10] (should have been resolved before IL gen)");
		hasUnstoredChanges = true;
	}

	private void Unlock(int waitingIndex)
	{
		//IL_001c: Expected I, but got Obj
		//IL_0054: Expected Obj, but got I
		//IL_005d: Expected Obj, but got I4
		//IL_00eb: Expected Obj, but got I
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected Obj, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		ISteamService steamService = this.steamService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
		nint num = (nint)steamService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v2 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0094;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v2 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ r8_v8+v152 @ rax_v12*8]");
			if (0 == (nint)typeof(ISteamService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v2 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0094;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ r8_v8+8+v210 @ rcx_v12*8]");
		object obj6 = (nint)0 + (nint)7;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00a3;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00a3;
		IL_00a3:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v207 @ rax_v5] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
		hasUnstoredChanges = true;
	}

	private void StoreChanges()
	{
		if (hasUnstoredChanges)
		{
			hasUnstoredChanges = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	public AchievementsService()
	{
		List<AchievementConfig> list = new List<AchievementConfig>();
		waiting = list;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		sentStats = dictionary;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
