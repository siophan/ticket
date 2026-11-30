using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Currency.Common;
using GameScripts.Endings;
using GameScripts.Owners;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SaveGameService;
using GameScripts.Services.SettingsService;
using GameScripts.Services.TutorialService;
using GameScripts.Stats;
using GameScripts.StoryNotes;
using GameScripts.TicketRooms;
using GameScripts.Tutorials;
using GameScripts.Upgrades;
using GameScripts.Vaults;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace GameScripts.Services.PlayerProgressService;

public class PlayerProgressService : IPlayerProgressService, IService, IInjectable, ISaveable
{
	private PlayerProgress playerProgress;

	private GameScripts.Services.SaveGameService.SaveGameService saveGameService;

	private IConfigsProvider configsProvider;

	private const string ProgressKey = "progress";

	private Action m_OnSaving;

	public PlayerProgress PlayerProgress
	{
		get
		{
			return playerProgress;
		}
		private set
		{
			playerProgress = value;
		}
	}

	public RuntimePlayerProgress RuntimePlayerProgress
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public bool HasGameInProgress
	{
		get
		{
			//IL_0120: Expected I4, but got Obj
			PlayerProgress playerProgress = this.playerProgress;
			if (this.playerProgress != null)
			{
				TicketRoomsData ticketRoomsData = playerProgress.TicketRooms__BackingField;
				if (playerProgress.TicketRooms__BackingField != null)
				{
					List<TicketRoomData> list = ticketRoomsData.Rooms__BackingField;
					if (ticketRoomsData.Rooms__BackingField != null)
					{
						int num = list._size ^ list._size;
						int num2 = list._size & num;
						bool flag = num2 < 0;
						bool flag2 = list._size < 0;
						bool flag3 = list._size == 0;
						bool flag4 = flag2 == flag;
						bool flag5 = !flag3;
						return flag5 & flag4;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public event Action OnSaving
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSaving;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnSaving;
				Delegate obj4;
				if ((object)obj == this.m_OnSaving)
				{
					this.m_OnSaving = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnSaving;
				}
				object obj5 = this + 48;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSaving;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnSaving;
				Delegate obj4;
				if ((object)obj == this.m_OnSaving)
				{
					this.m_OnSaving = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnSaving;
				}
				object obj5 = this + 48;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Construct(GameScripts.Services.SaveGameService.SaveGameService saveGameService, IConfigsProvider configsProvider)
	{
		this.saveGameService = saveGameService;
		this.configsProvider = configsProvider;
	}

	public void Save()
	{
		if (playerProgress != null)
		{
			Action onSaving = this.m_OnSaving;
			if (this.m_OnSaving != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v41.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			GameScripts.Services.SaveGameService.SaveGameService saveGameService = this.saveGameService;
			ES3.Save("progress", (object)playerProgress, saveGameService.saveFile);
		}
		else
		{
			Debug.LogError("The progress isn't saved: it failed to load.");
		}
	}

	public void Load()
	{
		PlayerProgress defaultValue = new PlayerProgress();
		PlayerProgress playerProgress = saveGameService.Load("progress", defaultValue);
		this.playerProgress = playerProgress;
		FixPlayerProgress();
	}

	private void FixPlayerProgress()
	{
		//IL_039f: Expected F4, but got I4
		//IL_0407: Expected F4, but got I4
		//IL_04b2: Expected I, but got Obj
		//IL_054a: Expected Obj, but got I
		//IL_04ea: Expected Obj, but got I
		//IL_04f3: Expected Obj, but got I4
		//IL_05e5: Expected Obj, but got I
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Expected Obj, but got Unknown
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Expected Obj, but got Unknown
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Expected Obj, but got Unknown
		PlayerProgress playerProgress = this.playerProgress;
		if (playerProgress.Currencies__BackingField == null)
		{
			CurrenciesData currenciesData = new CurrenciesData();
			playerProgress.Currencies__BackingField = currenciesData;
		}
		PlayerProgress playerProgress2 = this.playerProgress;
		if (playerProgress2.Tutorials__BackingField == null)
		{
			TutorialsData tutorialsData = new TutorialsData();
			playerProgress2.Tutorials__BackingField = tutorialsData;
		}
		PlayerProgress playerProgress3 = this.playerProgress;
		if (playerProgress3.Upgrades__BackingField == null)
		{
			UpgradesData upgradesData = new UpgradesData();
			playerProgress3.Upgrades__BackingField = upgradesData;
		}
		PlayerProgress playerProgress4 = this.playerProgress;
		if (playerProgress4.TicketRooms__BackingField == null)
		{
			TicketRoomsData ticketRoomsData = new TicketRoomsData();
			playerProgress4.TicketRooms__BackingField = ticketRoomsData;
		}
		PlayerProgress playerProgress5 = this.playerProgress;
		if (playerProgress5.Settings__BackingField == null)
		{
			SettingsData settingsData = new SettingsData();
			playerProgress5.Settings__BackingField = settingsData;
		}
		PlayerProgress playerProgress6 = this.playerProgress;
		if (playerProgress6.Vault__BackingField == null)
		{
			VaultData vaultData = new VaultData();
			playerProgress6.Vault__BackingField = vaultData;
		}
		PlayerProgress playerProgress7 = this.playerProgress;
		if (playerProgress7.StoryNotes__BackingField == null)
		{
			StoryNotesData storyNotesData = new StoryNotesData();
			playerProgress7.StoryNotes__BackingField = storyNotesData;
		}
		PlayerProgress playerProgress8 = this.playerProgress;
		playerProgress8.StoryNotes__BackingField.AddMissingLists();
		PlayerProgress playerProgress9 = this.playerProgress;
		if (playerProgress9.Stats__BackingField == null)
		{
			StatsData statsData = new StatsData();
			playerProgress9.Stats__BackingField = statsData;
		}
		PlayerProgress playerProgress10 = this.playerProgress;
		if (playerProgress10.Endings__BackingField == null)
		{
			EndingsData endingsData = new EndingsData();
			playerProgress10.Endings__BackingField = endingsData;
		}
		PlayerProgress playerProgress11 = this.playerProgress;
		playerProgress11.Endings__BackingField.AddMissingLists();
		PlayerProgress playerProgress12 = this.playerProgress;
		if (!playerProgress12.IsSoundEnabled__BackingField)
		{
			playerProgress12.Settings__BackingField.SetValue(SettingId.MasterVolume, 0f);
			PlayerProgress playerProgress13 = this.playerProgress;
			playerProgress13.IsSoundEnabled__BackingField = true;
			float num = 0f;
		}
		PlayerProgress playerProgress14 = this.playerProgress;
		if (!playerProgress14.IsVibroEnabled__BackingField)
		{
			playerProgress14.Settings__BackingField.SetValue(SettingId.Rumble, 0f);
			PlayerProgress playerProgress15 = this.playerProgress;
			playerProgress15.IsVibroEnabled__BackingField = true;
			float num = 0f;
		}
		PlayerProgress playerProgress16 = this.playerProgress;
		if (!playerProgress16.Vault__BackingField.IsCodeDealt)
		{
			DealVaultCode();
		}
		PlayerProgress playerProgress17 = this.playerProgress;
		VaultData vaultData2 = playerProgress17.Vault__BackingField;
		if (!vaultData2.IsOpen__BackingField || vaultData2.Ending__BackingField != EndingId.None)
		{
			return;
		}
		IConfigsProvider configsProvider = this.configsProvider;
		nint num2 = 0;
		nint num3 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r10_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_052a;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r10_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v778 @ r8_v9+v781 @ rax_v37*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r10_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_052a;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v778 @ r8_v9+8+v836 @ rdx_v27*8]");
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rsi_v13 (Il2CppMethodInfo)+50]");
		object obj6 = num4 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num3;
		goto IL_0539;
		IL_052a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0539;
		IL_0539:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v837 @ rax_v27+8]");
		EndingsConfig config = ((IConfigsProvider)0).GetConfig<EndingsConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v852 @ rax_v28 (GameScripts.Endings.EndingsConfig)+8] (should have been resolved before IL gen)");
		EndingsConfig endingsConfig = default;
		List<EndingId> endings = endingsConfig.Endings;
		PlayerProgress playerProgress18 = this.playerProgress;
		PlayerProgress playerProgress19 = this.playerProgress;
		EndingId ending = playerProgress19.Endings__BackingField.Draw(endings);
		playerProgress18.Vault__BackingField.Open(ending);
	}

	private void DrawEndingForOpenVault()
	{
		//IL_000d: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_0141: Expected Obj, but got I
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected Obj, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		IConfigsProvider configsProvider = this.configsProvider;
		nint num = (nint)configsProvider;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v8+v142 @ rax_v14*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v8+8+v197 @ rdx_v11*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rsi_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ rax_v4+8]");
		EndingsConfig config = ((IConfigsProvider)0).GetConfig<EndingsConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v213 @ rax_v5 (GameScripts.Endings.EndingsConfig)+8] (should have been resolved before IL gen)");
		EndingsConfig endingsConfig = default;
		List<EndingId> endings = endingsConfig.Endings;
		PlayerProgress playerProgress = this.playerProgress;
		PlayerProgress playerProgress2 = this.playerProgress;
		EndingId ending = playerProgress2.Endings__BackingField.Draw(endings);
		playerProgress.Vault__BackingField.Open(ending);
	}

	private void MoveSoundAndRumbleSwitchesIntoSettings()
	{
		PlayerProgress playerProgress = this.playerProgress;
		if (!playerProgress.IsSoundEnabled__BackingField)
		{
			playerProgress.Settings__BackingField.SetValue(SettingId.MasterVolume, 0f);
			PlayerProgress playerProgress2 = this.playerProgress;
			playerProgress2.IsSoundEnabled__BackingField = true;
		}
		PlayerProgress playerProgress3 = this.playerProgress;
		if (!playerProgress3.IsVibroEnabled__BackingField)
		{
			playerProgress3.Settings__BackingField.SetValue(SettingId.Rumble, 0f);
			PlayerProgress playerProgress4 = this.playerProgress;
			playerProgress4.IsVibroEnabled__BackingField = true;
		}
	}

	public void Clear()
	{
		PlayerProgress playerProgress = new PlayerProgress();
		this.playerProgress = playerProgress;
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 36 Invalid \"Jump target not found in method: 0x1806B1800\"");
	}

	public void ClearGameProgress()
	{
		PlayerProgress playerProgress = this.playerProgress;
		TicketRoomsData ticketRoomsData = playerProgress.TicketRooms__BackingField;
		List<TicketRoomData> list = ticketRoomsData.Rooms__BackingField;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		PlayerProgress playerProgress2 = this.playerProgress;
		UpgradesData upgradesData = playerProgress2.Upgrades__BackingField;
		List<UpgradesData.UpgradeData> list2 = upgradesData.Levels__BackingField;
		int version2 = list2._version + 1;
		list2._version = version2;
		list2._size = 0;
		if (list2._size > 0)
		{
			Array.Clear(list2._items, 0, list2._size);
		}
		PlayerProgress playerProgress3 = this.playerProgress;
		TutorialsData tutorialsData = playerProgress3.Tutorials__BackingField;
		List<TutorialId> list3 = tutorialsData.CompletedTutorials__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rcx_v10 (System.Collections.Generic.List`1<GameScripts.Services.TutorialService.TutorialId>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		PlayerProgress playerProgress4 = this.playerProgress;
		playerProgress4.StoryNotes__BackingField.Clear();
		PlayerProgress playerProgress5 = this.playerProgress;
		playerProgress5.Stats__BackingField.Clear();
		PlayerProgress playerProgress6 = this.playerProgress;
		playerProgress6.IsPlayedFirstTime__BackingField = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 226 Invalid \"Jump target not found in method: 0x1806B1800\"");
		throw new NullReferenceException();
	}

	private void DealVaultCode()
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00cf: Expected Obj, but got I
		//IL_0210: Expected Obj, but got I
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected Obj, but got Unknown
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_0112: Expected I, but got Obj
		//IL_01aa: Expected Obj, but got I
		//IL_014a: Expected Obj, but got I
		//IL_0153: Expected Obj, but got I4
		//IL_0268: Expected Obj, but got I
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Expected Obj, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Expected Obj, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected Obj, but got Unknown
		IConfigsProvider configsProvider = this.configsProvider;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ r8_v14+v186 @ rax_v30*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ r8_v14+8+v243 @ rdx_v18*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rbp_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ rax_v4+8]");
		OwnersConfig config = ((IConfigsProvider)0).GetConfig<OwnersConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v259 @ rax_v5 (GameScripts.Owners.OwnersConfig)+8] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v6+18]");
		Dictionary<OwnerId, OwnersConfig.OwnerConfig>.KeyCollection keys = ((Dictionary<OwnerId, OwnersConfig.OwnerConfig>)0).Keys;
		List<OwnerId> owners = (List<OwnerId>)(object)new List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>((IEnumerable<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)keys);
		PlayerProgress playerProgress = this.playerProgress;
		IConfigsProvider configsProvider2 = this.configsProvider;
		nint num4 = 0;
		nint num5 = (nint)configsProvider2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ r9_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_018a;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ r9_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ r8_v11+v322 @ rax_v19*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ r9_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_018a;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ r8_v11+8+v374 @ rdx_v15*8]");
		nint num6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rsi_v3 (Il2CppMethodInfo)+50]");
		object obj15 = num6 + 0;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num5;
		goto IL_0199;
		IL_0199:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v375 @ rax_v10+8]");
		VaultCodeConfig config2 = ((IConfigsProvider)0).GetConfig<VaultCodeConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v390 @ rax_v11 (GameScripts.Vaults.VaultCodeConfig)+8] (should have been resolved before IL gen)");
		VaultCodeConfig vaultCodeConfig = default;
		List<CodeFragmentData> fragments = vaultCodeConfig.DealCode(owners);
		playerProgress.Vault__BackingField.DealCode(fragments);
		return;
		IL_018a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0199;
	}

	public PlayerProgressService()
	{
		RuntimePlayerProgress runtimePlayerProgress = new RuntimePlayerProgress();
		RuntimePlayerProgress__BackingField = runtimePlayerProgress;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
