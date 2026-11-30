using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using GameScripts.Configs;
using GameScripts.Core.Services;
using GameScripts.Currency.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.AnalyticsService.CubequadAnalytics.Client;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.InputService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SettingsService;
using GameScripts.TicketTiers;
using GameScripts.UI.Buttons;
using GameScripts.Upgrades;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics;

public class CubequadAnalyticsManager : IAnalyticsManager
{
	private const int ChangedSettingsMaxLength = 200;

	private readonly CubequadAnalyticsClient client;

	private IConfigsProvider configsProvider;

	private IPlayerProgressService playerProgressService;

	private ICurrencyService currencyService;

	private IInputService inputService;

	private ISettingsService settingsService;

	private bool isSessionStarted;

	private string state;

	private int paidTicketCount;

	public bool IsReady
	{
		get
		{
			//IL_0041: Expected I4, but got Obj
			CubequadAnalyticsClient cubequadAnalyticsClient = client;
			if (client != null)
			{
				return cubequadAnalyticsClient.IsReady__BackingField;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public string PlayerId
	{
		get
		{
			//IL_0098: Expected I, but got Obj
			//IL_00a8: Expected Obj, but got I
			CubequadAnalyticsClient cubequadAnalyticsClient = client;
			string result;
			if (client != null)
			{
				CubequadPlayerRecord playerRecord = cubequadAnalyticsClient.playerRecord;
				if (cubequadAnalyticsClient.playerRecord != null)
				{
					result = playerRecord.PlayerId;
					if (playerRecord.PlayerId != null)
					{
						goto IL_00c3;
					}
				}
				nint num = (nint)typeof(string);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v6 (Il2CppClass<System.String>)+98]");
				object obj = 0;
				result = (string)obj;
				goto IL_00c3;
			}
			return (string)(object)new NullReferenceException();
			IL_00c3:
			return result;
		}
	}

	public float RunPlaytimeSeconds
	{
		get
		{
			//IL_004e: Expected F4, but got I4
			CubequadAnalyticsClient cubequadAnalyticsClient = client;
			CubequadPlayerRecord playerRecord = cubequadAnalyticsClient.playerRecord;
			if (cubequadAnalyticsClient.playerRecord != null)
			{
				return playerRecord.RunPlaytimeSeconds;
			}
			return 0f;
		}
	}

	private void Construct(IConfigsProvider configsProvider, IPlayerProgressService playerProgressService, ICurrencyService currencyService, IInputService inputService, ISettingsService settingsService)
	{
		this.configsProvider = configsProvider;
		this.playerProgressService = playerProgressService;
		this.currencyService = currencyService;
		IInputService inputService2 = default;
		this.inputService = inputService2;
		ISettingsService settingsService2 = default;
		this.settingsService = settingsService2;
		ServicesInjector.Inject(client, InjectionMethod.ClassHierarchy);
	}

	public void Initialize(Action onInitialized = null)
	{
		//IL_0020: Expected I, but got Obj
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Expected Obj, but got Unknown
		//IL_04b6: Expected I, but got Obj
		//IL_04bb: Expected I, but got Obj
		//IL_0134: Expected I, but got Obj
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Expected Obj, but got Unknown
		//IL_054e: Expected I, but got Obj
		//IL_0553: Expected I, but got Obj
		//IL_023b: Expected I, but got Obj
		//IL_0240: Expected I, but got Obj
		//IL_025c: Expected I, but got Obj
		//IL_02f0: Expected Obj, but got I
		//IL_0294: Expected Obj, but got I
		//IL_0411: Expected Obj, but got I
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Expected Obj, but got Unknown
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Expected Obj, but got Unknown
		//IL_05f3: Expected I, but got Obj
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Expected Obj, but got Unknown
		int num = CountPaidTicketsInSave();
		CubequadAnalyticsClient cubequadAnalyticsClient = client;
		paidTicketCount = num;
		Action value = SetHeartbeatGauges;
		bool flag = client == null;
		object obj = this;
		nint num2 = unchecked((nint)null);
		nint num3 = 0;
		if (flag)
		{
			goto IL_043f;
		}
		Delegate obj2 = cubequadAnalyticsClient.OnHeartbeatDue;
		while (true)
		{
			Delegate obj3 = Delegate.Remove(obj2, value);
			bool flag2 = (object)obj3 == null;
			Delegate obj4 = null;
			if (!flag2)
			{
				bool flag3 = (object)obj3.GetType() != typeof(Action);
				obj4 = null;
				if (!flag3)
				{
					obj4 = obj3;
				}
				bool flag4 = (object)obj4 == null;
				obj = typeof(Action);
				num2 = unchecked((nint)null);
				num3 = unchecked((nint)null);
				if (flag4)
				{
					break;
				}
			}
			bool flag5 = (object)obj2 == cubequadAnalyticsClient.OnHeartbeatDue;
			Delegate obj5;
			if ((object)obj2 == cubequadAnalyticsClient.OnHeartbeatDue)
			{
				cubequadAnalyticsClient.OnHeartbeatDue = (Action)obj4;
				obj5 = obj2;
			}
			else
			{
				obj5 = cubequadAnalyticsClient.OnHeartbeatDue;
			}
			object obj6 = client + 288;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj2 = obj5;
				continue;
			}
			goto IL_00ef;
		}
		goto IL_0618;
		IL_043f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0623;
		IL_00ef:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		CubequadAnalyticsClient cubequadAnalyticsClient2 = client;
		Action b = SetHeartbeatGauges;
		bool flag6 = client == null;
		obj = this;
		num2 = unchecked((nint)null);
		num3 = 0;
		if (flag6)
		{
			goto IL_043f;
		}
		Delegate obj7 = cubequadAnalyticsClient2.OnHeartbeatDue;
		while (true)
		{
			Delegate obj8 = Delegate.Combine(obj7, b);
			bool flag7 = (object)obj8 == null;
			Delegate obj9 = null;
			if (!flag7)
			{
				bool flag8 = (object)obj8.GetType() != typeof(Action);
				obj9 = null;
				if (!flag8)
				{
					obj9 = obj8;
				}
				bool flag9 = (object)obj9 == null;
				obj = typeof(Action);
				num2 = unchecked((nint)null);
				num3 = unchecked((nint)null);
				ex = (NullReferenceException)(object)obj8;
				if (flag9)
				{
					break;
				}
			}
			bool flag10 = (object)obj7 == cubequadAnalyticsClient2.OnHeartbeatDue;
			Delegate obj10;
			if ((object)obj7 == cubequadAnalyticsClient2.OnHeartbeatDue)
			{
				cubequadAnalyticsClient2.OnHeartbeatDue = (Action)obj9;
				obj10 = obj7;
			}
			else
			{
				obj10 = cubequadAnalyticsClient2.OnHeartbeatDue;
			}
			object obj11 = client + 288;
			if (!flag10)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj7 = obj10;
				continue;
			}
			goto IL_0203;
		}
		goto IL_0623;
		IL_0623:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_0618;
		IL_0618:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		return;
		IL_02df:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v535 @ rax_v25+8]");
		object config = ((IConfigsProvider)0).GetConfig<GameConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v550 @ rax_v26 (System.Object)+8]");
		num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v550 @ rax_v26 (System.Object)+8] (should have been resolved before IL gen)");
		object obj12 = default;
		bool flag11 = obj12 == null;
		obj = config;
		if (!flag11)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
			object obj13 = default;
			bool flag12 = obj13 == null;
			string edition = "full";
			if (!flag12)
			{
				edition = "demo";
			}
			num3 = (nint)playerProgressService;
			bool flag13 = playerProgressService == null;
			obj = null;
			if (!flag13)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				bool flag14 = client == null;
				obj = typeof(IPlayerProgressService);
				if (!flag14)
				{
					bool hasProgress = default;
					client.Initialize(edition, hasProgress);
					if (onInitialized != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: onInitialized.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
					}
					return;
				}
			}
		}
		goto IL_043f;
		IL_02d0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_02df;
		IL_0203:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		IConfigsProvider configsProvider = this.configsProvider;
		bool flag15 = this.configsProvider == null;
		obj = typeof(Action);
		num2 = unchecked((nint)null);
		num3 = unchecked((nint)null);
		if (!flag15)
		{
			nint num4 = 0;
			num2 = (nint)configsProvider;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v314 @ r9_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_02d0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v314 @ r9_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
			object obj14 = 0;
			Delegate obj15 = null;
			while (true)
			{
				object obj16 = (object)obj15 + (object)obj15;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v477 @ r8_v16+v482 @ rax_v38*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				obj15 = (Delegate)(obj15 + 1);
				Delegate obj17 = obj15;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v314 @ r9_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
				if ((nint)obj17 < 0)
				{
					continue;
				}
				goto IL_02d0;
			}
			object obj18 = (object)obj15 + (object)obj15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v477 @ r8_v16+8+v533 @ rdx_v23*8]");
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rbp_v6 (Il2CppMethodInfo)+50]");
			object obj19 = num5 + 0;
			object obj20 = obj19 + 19;
			object obj21 = obj20 << 4;
			object obj22 = obj21 + num2;
			goto IL_02df;
		}
		goto IL_043f;
	}

	public unsafe void EnableSending()
	{
		//IL_00f0: Expected VT, but got Ref
		CubequadAnalyticsClient cubequadAnalyticsClient = client;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929900]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		if (cubequadAnalyticsClient.isSendingEnabled)
		{
			return;
		}
		bool flag = cubequadAnalyticsClient.sessionStartWaiting == null;
		cubequadAnalyticsClient.isSendingEnabled = true;
		if (!flag)
		{
			cubequadAnalyticsClient.sessionStartWaiting = null;
			cubequadAnalyticsClient.Track("SessionStarted", cubequadAnalyticsClient.sessionStartWaiting);
			if (cubequadAnalyticsClient.loopCancellation != null)
			{
				CancellationToken token = cubequadAnalyticsClient.loopCancellation.Token;
				UniTask uniTask = cubequadAnalyticsClient.SendWaiting(false, token);
				object obj = default;
				UniTaskExtensions.Forget((UniTask)(&obj));
			}
		}
	}

	public void DisableSending()
	{
		CubequadAnalyticsClient cubequadAnalyticsClient = client;
		bool flag = cubequadAnalyticsClient.queue == null;
		cubequadAnalyticsClient.isSendingEnabled = false;
		if (!flag)
		{
			cubequadAnalyticsClient.ForgetQueue();
		}
	}

	public void SendMainMenuShown(bool hasGameInProgress)
	{
		//IL_0017: Expected I4, but got Obj
		StartSessionOnce();
		state = "menu";
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary._002Ector();
		object obj = default;
		System.__Canon value = (System.__Canon)(object)((byte)(int)obj != 0);
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"hasGame", value);
		client.Track("MainMenuShown", dictionary);
	}

	public void SendNewGameStarted()
	{
		//IL_0226: Expected I8, but got Obj
		//IL_005e: Expected I4, but got Obj
		//IL_008c: Expected I4, but got Obj
		//IL_00d0: Expected Obj, but got I4
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		CubequadAnalyticsClient cubequadAnalyticsClient = client;
		if (cubequadAnalyticsClient.playerRecord != null)
		{
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si rax,xmm0\"");
		object obj = default;
		System.__Canon value = (System.__Canon)(object)(long)obj;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"prevRunS", value);
		int num = CountPaidTicketsInSave();
		object obj2 = default;
		System.__Canon value2 = (System.__Canon)(object)(int)obj2;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"prevPaidTickets", value2);
		int num2 = CountOwnedTiles();
		object obj3 = default;
		System.__Canon value3 = (System.__Canon)(object)(int)obj3;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"prevTilesOwned", value3);
		CubequadAnalyticsClient cubequadAnalyticsClient2 = client;
		((Dictionary<string, object>)4).Add((string)(object)typeof(IPlayerProgressService), playerProgressService);
		object obj4 = default;
		if (obj4 != null)
		{
			CubequadPlayerRecord playerRecord = cubequadAnalyticsClient2.playerRecord;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929917]");
			if ((nint)0 == 0)
			{
				_ = 1;
			}
			Guid guid = Guid.NewGuid();
			Guid guid2 = default;
			string runId = guid2.ToString("N");
			playerRecord.RunId = runId;
		}
		CubequadPlayerRecord playerRecord2 = cubequadAnalyticsClient2.playerRecord;
		playerRecord2.RunPlaytimeSeconds = 0f;
		playerRecord2.RunStartedBeforeAnalytics = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818FF890");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929907]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		cubequadAnalyticsClient2.saveGameService.Save("analytics", cubequadAnalyticsClient2.playerRecord);
		paidTicketCount = 0;
		client.Track("NewGameStarted", dictionary);
	}

	public void SendGameContinued()
	{
		//IL_00b0: Expected I8, but got Obj
		//IL_004f: Expected I4, but got Obj
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		CubequadAnalyticsClient cubequadAnalyticsClient = client;
		if (cubequadAnalyticsClient.playerRecord != null)
		{
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si rax,xmm0\"");
		object obj = default;
		System.__Canon value = (System.__Canon)(object)(long)obj;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"runS", value);
		object obj2 = default;
		System.__Canon value2 = (System.__Canon)(object)(int)obj2;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"paidTickets", value2);
		client.Track("GameContinued", dictionary);
	}

	public void SendLevelEntered()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839298E6]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		StartSessionOnce();
		state = "casino";
		CubequadAnalyticsClient cubequadAnalyticsClient = client;
		cubequadAnalyticsClient.isPlaying = true;
		client.Track("LevelEntered");
	}

	public void SendLevelExited()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839298E7]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		state = "other";
		CubequadAnalyticsClient cubequadAnalyticsClient = client;
		cubequadAnalyticsClient.isPlaying = false;
		client.Track("LevelExited");
	}

	public void SendTicketTaken()
	{
		//IL_0048: Expected I8, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839298E8]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		client.Count("takes", 1L);
		client.TrackOncePerRun("TicketTaken");
	}

	public void SendScratchStarted()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839298E9]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		client.TrackOncePerRun("ScratchStarted");
	}

	public unsafe void SendTicketRevealed(TicketTierId tier)
	{
		//IL_001a: Expected I8, but got I4
		//IL_0032: Expected Obj, but got Ref
		client.Count("reveals", 1L);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		IntPtr intPtr = default;
		string value = ((Enum)(&intPtr)).ToString();
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"tier", (System.__Canon)(object)value);
		client.TrackOncePerRun("TicketRevealed", dictionary);
	}

	public void SendTicketsSent(int count)
	{
		//IL_0019: Expected I8, but got I4
		//IL_0031: Expected I4, but got Obj
		client.Count("sent", count);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		object obj = default;
		System.__Canon value = (System.__Canon)(object)(int)obj;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"count", value);
		client.TrackOncePerRun("TicketSent", dictionary);
	}

	public unsafe void SendTicketPaid(TicketTierId tier, int multiplier, ulong bills)
	{
		//IL_001a: Expected I8, but got I4
		//IL_0032: Expected Obj, but got Ref
		//IL_0056: Expected I4, but got Obj
		//IL_007a: Expected I8, but got Obj
		client.Count("payouts", 1L);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		IntPtr intPtr = default;
		string value = ((Enum)(&intPtr)).ToString();
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"tier", (System.__Canon)(object)value);
		object obj = default;
		System.__Canon value2 = (System.__Canon)(object)(int)obj;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"multiplier", value2);
		object obj2 = default;
		System.__Canon value3 = (System.__Canon)(object)(long)obj2;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"bills", value3);
		client.TrackOncePerRun("TicketPaid", dictionary);
	}

	public void SendPaidTicketCount(int count)
	{
		paidTicketCount = count;
	}

	public void SendBoardOpened()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839298ED]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		client.TrackOncePerRun("BoardOpened");
	}

	public void SendUpgradeBought(UpgradeRank rank)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_0232: Expected Obj, but got I
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Expected Obj, but got Unknown
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_015e: Expected I8, but got Obj
		//IL_0191: Expected I8, but got Obj
		//IL_01b5: Expected I4, but got Obj
		//IL_02e8: Expected I8, but got Obj
		IConfigsProvider configsProvider = this.configsProvider;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ r8_v16+v153 @ rax_v36*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ r8_v16+8+v210 @ rdx_v28*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rsi_v3 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ rax_v6+8]");
		UpgradesConfig config = ((IConfigsProvider)0).GetConfig<UpgradesConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v226 @ rax_v7 (GameScripts.Upgrades.UpgradesConfig)+8] (should have been resolved before IL gen)");
		UpgradesConfig upgradesConfig = default;
		UpgradeRankConfig rank2 = upgradesConfig.GetRank(rank);
		if (rank2.Price__BackingField.TryGet(CurrencyId.Bills, out var thisCurrency))
		{
			ulong amount = thisCurrency.Amount;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		UpgradeRank upgradeRank = default;
		string value = upgradeRank.ToString();
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"tile", (System.__Canon)(object)value);
		string value2 = InEnglish(((UpgradeCardConfig)rank2).Title__BackingField);
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"title", (System.__Canon)(object)value2);
		object obj10 = default;
		System.__Canon value3 = (System.__Canon)(object)(long)obj10;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"price", value3);
		ulong num4 = Bills();
		object obj11 = default;
		System.__Canon value4 = (System.__Canon)(object)(long)obj11;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"billsAfter", value4);
		object obj12 = default;
		System.__Canon value5 = (System.__Canon)(object)(int)obj12;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"paidTickets", value5);
		CubequadAnalyticsClient cubequadAnalyticsClient = client;
		if (cubequadAnalyticsClient.playerRecord != null)
		{
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si rax,xmm0\"");
		object obj13 = default;
		System.__Canon value6 = (System.__Canon)(object)(long)obj13;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"runS", value6);
		client.Track("UpgradeBought", dictionary);
	}

	private static string InEnglish(LocalizedString text)
	{
		//IL_0039: Expected I, but got Obj
		//IL_0049: Expected Obj, but got I
		//IL_00a2: Expected I, but got Obj
		//IL_00db: Expected Obj, but got I
		//IL_00e4: Expected Obj, but got I4
		//IL_01cc: Expected Obj, but got I
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected Obj, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		if (text != null)
		{
			if (text.IsEmpty)
			{
				nint num = (nint)typeof(string);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ rax_v31 (Il2CppClass<System.String>)+98]");
				return (string)0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1826001B0");
			ILocalesProvider availableLocales = LocalizationSettings.AvailableLocales;
			LocaleIdentifier localeIdentifier = "en";
			if (availableLocales != null)
			{
				nint num2 = (nint)availableLocales;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r10_v3 (Il2CppClass<UnityEngine.Localization.Settings.ILocalesProvider>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_011b;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r10_v3 (Il2CppClass<UnityEngine.Localization.Settings.ILocalesProvider>)+90]");
				object obj = 0;
				object obj2 = 0;
				while (true)
				{
					object obj3 = obj2 + obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ r9_v6+v264 @ rax_v24*8]");
					if (0 == (nint)typeof(ILocalesProvider))
					{
						break;
					}
					obj2++;
					object obj4 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r10_v3 (Il2CppClass<UnityEngine.Localization.Settings.ILocalesProvider>)+126]");
					if ((nint)obj4 < 0)
					{
						continue;
					}
					goto IL_011b;
				}
				object obj5 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ r9_v6+8+v321 @ rcx_v21*8]");
				object obj6 = (nint)0 + (nint)1;
				object obj7 = obj6 + 19;
				object obj8 = obj7 << 4;
				object obj9 = obj8 + num2;
				goto IL_012a;
			}
		}
		goto IL_01fa;
		IL_011b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_012a;
		IL_01fa:
		return (string)(object)new NullReferenceException();
		IL_012a:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v318 @ rax_v9] (should have been resolved before IL gen)");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rbx_v6 (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
			object[] array = Array.Empty<object>();
		}
		object obj10 = default;
		if (obj10 != null)
		{
			object obj11 = obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v373 @ rax_v15+270] (should have been resolved before IL gen)");
			string result = default;
			return result;
		}
		goto IL_01fa;
	}

	public void SendQuitChosen()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839298F0]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		CubequadAnalyticsClient cubequadAnalyticsClient = client;
		cubequadAnalyticsClient.quitReason = "QuitButton";
	}

	public unsafe void SendWishlistOpened(WishlistSource source)
	{
		//IL_00a1: Expected Obj, but got Ref
		//IL_0020: Expected I4, but got Obj
		//IL_00bd: Expected I8, but got Obj
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		IntPtr intPtr = default;
		string value = ((Enum)(&intPtr)).ToString();
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"from", (System.__Canon)(object)value);
		object obj = default;
		System.__Canon value2 = (System.__Canon)(object)(int)obj;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"paidTickets", value2);
		CubequadAnalyticsClient cubequadAnalyticsClient = client;
		if (cubequadAnalyticsClient.playerRecord != null)
		{
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si rax,xmm0\"");
		object obj2 = default;
		System.__Canon value3 = (System.__Canon)(object)(long)obj2;
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"runS", value3);
		client.Track("WishlistOpened", dictionary);
	}

	public void SendCheatUsed(string cheat)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"cheat", (System.__Canon)(object)cheat);
		client.Track("CheatUsed", dictionary);
	}

	public void SendEvent(string eventName, Dictionary<string, object> properties)
	{
		client.Track(eventName, properties);
	}

	private void StartSessionOnce()
	{
		//IL_0032: Expected I4, but got Obj
		//IL_0065: Expected I8, but got Obj
		//IL_0089: Expected I4, but got Obj
		//IL_00b7: Expected I4, but got Obj
		if (!isSessionStarted)
		{
			isSessionStarted = true;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			System.__Canon value = (System.__Canon)(object)((byte)(int)obj != 0);
			((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"hasGame", value);
			ulong num = Bills();
			object obj2 = default;
			System.__Canon value2 = (System.__Canon)(object)(long)obj2;
			((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"bills", value2);
			object obj3 = default;
			System.__Canon value3 = (System.__Canon)(object)(int)obj3;
			((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"paidTickets", value3);
			int num2 = CountOwnedTiles();
			object obj4 = default;
			System.__Canon value4 = (System.__Canon)(object)(int)obj4;
			((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"tilesOwned", value4);
			string value5 = InputName();
			((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"input", (System.__Canon)(object)value5);
			string value6 = ChangedSettings();
			((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)(object)"changedSettings", (System.__Canon)(object)value6);
			client.StartSession(dictionary);
		}
	}

	private void SetHeartbeatGauges()
	{
		//IL_0073: Expected I8, but got Obj
		//IL_00ab: Expected I4, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839298F4]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		CubequadAnalyticsClient cubequadAnalyticsClient = client;
		((Dictionary<System.__Canon, System.__Canon>)(object)cubequadAnalyticsClient.gauges).set_Item((System.__Canon)(object)"state", (System.__Canon)(object)state);
		CubequadAnalyticsClient cubequadAnalyticsClient2 = client;
		ulong num = Bills();
		object obj = default;
		System.__Canon value = (System.__Canon)(object)(long)obj;
		((Dictionary<System.__Canon, System.__Canon>)(object)cubequadAnalyticsClient2.gauges).set_Item((System.__Canon)(object)"bills", value);
		CubequadAnalyticsClient cubequadAnalyticsClient3 = client;
		object obj2 = default;
		System.__Canon value2 = (System.__Canon)(object)(int)obj2;
		((Dictionary<System.__Canon, System.__Canon>)(object)cubequadAnalyticsClient3.gauges).set_Item((System.__Canon)(object)"paidTickets", value2);
		CubequadAnalyticsClient cubequadAnalyticsClient4 = client;
		string value3 = InputName();
		((Dictionary<System.__Canon, System.__Canon>)(object)cubequadAnalyticsClient4.gauges).set_Item((System.__Canon)(object)"input", (System.__Canon)(object)value3);
	}

	private ulong Bills()
	{
		//IL_014c: Expected I8, but got Obj
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_013e: Expected I8, but got I4
		//IL_010a: Expected Obj, but got I
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected Obj, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		ICurrencyService currencyService = this.currencyService;
		if (this.currencyService != null)
		{
			nint num = (nint)currencyService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ r8_v6+v97 @ rax_v12*8]");
				if (0 == (nint)typeof(ICurrencyService))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ r8_v6+8+v153 @ rcx_v9*8]");
			object obj6 = (nint)0 + (nint)3;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_0094;
		}
		goto IL_013e;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v150 @ rax_v4] (should have been resolved before IL gen)");
		object obj10 = default;
		if (obj10 != null)
		{
			object obj11 = default;
			if (obj11 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805D99E0");
				ulong result = default;
				return result;
			}
			goto IL_013e;
		}
		return 0uL;
		IL_013e:
		NullReferenceException ex = new NullReferenceException();
		return (ulong)(long)ex;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
	}

	private int CountPaidTicketsInSave()
	{
		//IL_0142: Expected I4, but got Obj
		//IL_003c: Expected Obj, but got I
		//IL_0071: Expected Obj, but got I
		if (playerProgressService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v4+38]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v4+38]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rsi_v2+10]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rsi_v2+10]");
					bool flag = (nint)0 == 0;
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					if (!flag)
					{
						object obj4 = default;
						while (true)
						{
							int num4 = num2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rsi_v3+18]");
							if ((nint)num4 < (nint)0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
								if (obj4 == null)
								{
									break;
								}
								int num5 = num;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rax_v8+14]");
								num = (int)((nint)num5 + (nint)0);
								num3++;
								num2 = num3;
								continue;
							}
							return num;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	private int CountOwnedTiles()
	{
		//IL_0142: Expected I4, but got Obj
		//IL_003c: Expected Obj, but got I
		//IL_0071: Expected Obj, but got I
		if (playerProgressService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v4+30]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v4+30]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rsi_v2+10]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rsi_v2+10]");
					bool flag = (nint)0 == 0;
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					if (!flag)
					{
						object obj4 = default;
						while (true)
						{
							int num4 = num2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rsi_v3+18]");
							if ((nint)num4 < (nint)0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
								if (obj4 == null)
								{
									break;
								}
								int num5 = num;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rax_v8+14]");
								num = (int)((nint)num5 + (nint)0);
								num3++;
								num2 = num3;
								continue;
							}
							return num;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	private string InputName()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00e7: Expected Obj, but got I
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		IInputService inputService = this.inputService;
		if (this.inputService != null)
		{
			nint num = (nint)inputService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v1 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v1 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r8_v5+v63 @ rax_v13*8]");
				if (0 == (nint)typeof(IInputService))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v1 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r8_v5+8+v121 @ rcx_v10*8]");
			object obj6 = (nint)0 + (nint)19;
			object obj7 = obj6 << 4;
			object obj8 = obj7 + num;
			goto IL_0094;
		}
		return (string)(object)new NullReferenceException();
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v118 @ rax_v3] (should have been resolved before IL gen)");
		object obj9 = default;
		if ((nint)obj9 == 1)
		{
			return "keyboard";
		}
		bool flag = (nint)obj9 != 2;
		string result = "other";
		if (!flag)
		{
			result = "pad";
		}
		return result;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
	}

	private unsafe string ChangedSettings()
	{
		//IL_002f: Expected VT, but got I
		//IL_0077: Expected Obj, but got Ref
		//IL_0475: Expected Obj, but got Ref
		//IL_00d5: Expected I, but got Obj
		//IL_0160: Expected Obj, but got I4
		//IL_051e: Expected I, but got Obj
		//IL_066c: Expected I, but got Obj
		//IL_010d: Expected Obj, but got I
		//IL_0116: Expected Obj, but got I4
		//IL_0175: Expected I, but got Obj
		//IL_0185: Expected Obj, but got I
		//IL_01b4: Expected I, but got Obj
		//IL_01c2: Expected I, but got Obj
		//IL_043f: Expected Obj, but got I
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Expected Obj, but got Unknown
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Expected Obj, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		//IL_01f2: Expected I, but got Obj
		//IL_020a: Expected I, but got Obj
		//IL_0229: Expected I, but got Obj
		//IL_025d: Expected I, but got Obj
		//IL_0266: Expected Obj, but got I4
		//IL_0299: Expected I, but got Obj
		//IL_02a6: Expected I, but got Obj
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected Obj, but got Unknown
		//IL_0319: Expected Obj, but got I
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Expected Obj, but got Unknown
		//IL_05fd: Expected I, but got Obj
		//IL_060d: Expected Obj, but got I
		//IL_062d: Invalid comparison between F4 and I
		//IL_06c8: Invalid comparison between F4 and Obj
		//IL_06db: Expected I, but got Obj
		//IL_0367: Expected F4, but got I
		//IL_0388: Expected I, but got Obj
		//IL_0649: Expected I, but got Obj
		//IL_040f: Expected I, but got Obj
		StringBuilder stringBuilder = new StringBuilder();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183674060]");
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		Array values = Enum.GetValues(typeFromHandle);
		if (values != null)
		{
			IEnumerator enumerator = values.GetEnumerator();
			object obj2 = default;
			object obj = (object)(&obj2);
			Array array = values;
			Array array2 = default;
			object obj3 = default;
			object obj13 = default;
			SettingsConfig.SettingConfig settingConfig = default;
			IntPtr intPtr = default;
			NullReferenceException ex = default;
			ISettingsService settingsService;
			while (true)
			{
				object obj4;
				object obj12;
				if (array2 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					if (obj3 == null)
					{
						break;
					}
					bool flag = array2 == null;
					array = null;
					if (!flag)
					{
						nint num = (nint)array2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v192 @ r10_v10 (Il2CppClass<System.Array>)+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_014d;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v192 @ r10_v10 (Il2CppClass<System.Array>)+90]");
						obj4 = 0;
						object obj5 = 0;
						while (true)
						{
							object obj6 = obj5 + obj5;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v750 @ r8_v15+v640 @ rax_v54*8]");
							if (0 == (nint)typeof(IEnumerator))
							{
								break;
							}
							obj5++;
							object obj7 = obj5;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v192 @ r10_v10 (Il2CppClass<System.Array>)+126]");
							if ((nint)obj7 < 0)
							{
								continue;
							}
							goto IL_014d;
						}
						object obj8 = obj5 + obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v750 @ r8_v15+8+v743 @ rcx_v43*8]");
						object obj9 = (nint)0 + (nint)1;
						object obj10 = obj9 + 19;
						object obj11 = obj10 << 4;
						obj12 = obj11 + num;
						goto IL_0654;
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
				IL_014d:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				obj4 = 1;
				obj12 = obj13;
				goto IL_0654;
				IL_0654:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v751 @ rdx_v25] (should have been resolved before IL gen)");
				nint num2 = (nint)typeof(SettingId);
				bool flag2 = ex == null;
				array = array2;
				if (!flag2)
				{
					nint num3 = (nint)ex;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r8_v16 (Il2CppClass<GameScripts.Services.SettingsService.SettingId>)+40]");
					array = (Array)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ rdx_v27 (Il2CppClass<System.NullReferenceException>)+40]");
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r8_v16 (Il2CppClass<GameScripts.Services.SettingsService.SettingId>)+40]");
					bool flag3 = num4 != 0;
					nint num5 = (nint)typeof(SettingId);
					nint num6 = (nint)typeof(IEnumerator);
					if (!flag3)
					{
						bool flag4 = ((Exception)ex)._className == null;
						num6 = (nint)typeof(IEnumerator);
						if (flag4)
						{
							continue;
						}
						num5 = (nint)this.settingsService;
						bool flag5 = this.settingsService == null;
						num6 = (nint)typeof(IEnumerator);
						if (!flag5)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
							bool flag6 = settingConfig == null;
							num6 = (nint)((Exception)ex)._className;
							array = (Array)12;
							if (flag6)
							{
								continue;
							}
							settingsService = this.settingsService;
							bool flag7 = this.settingsService == null;
							num5 = (nint)this.settingsService;
							num6 = (nint)((Exception)ex)._className;
							if (!flag7)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
								float defaultValue = settingConfig.DefaultValue;
								float num7 = defaultValue;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v402 @ rcx_v10 (System.Array)+4]");
								float num8 = num7 - 0f;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
								object obj14 = num8 & 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v402 @ rcx_v10 (System.Array)+4]");
								nint num9 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
								object obj15 = num9 & 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
								object obj16 = defaultValue & 0;
								if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16))
								{
									obj15 = obj16;
								}
								nint num10 = (nint)typeof(Mathf);
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ rax_v44 (Il2CppClass<UnityEngine.Mathf>)+98]");
								array = (Array)0;
								float num11 = (float)obj15 * 1E-06f;
								float num12 = num11;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v402 @ rcx_v10 (System.Array)+4]");
								if (!(num12 > 0f))
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v402 @ rcx_v10 (System.Array)+4]");
									num11 = 0f;
								}
								bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num11) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14);
								num6 = (nint)((Exception)ex)._className;
								if (!flag8)
								{
									bool flag9 = stringBuilder == null;
									num6 = (nint)((Exception)ex)._className;
									if (flag9)
									{
										num5 = (nint)settingsService;
										throw new NullReferenceException();
									}
									int length = stringBuilder.Length;
									if (length > 0)
									{
										StringBuilder stringBuilder2 = stringBuilder.Append(',');
										settingsService = null;
									}
									object value = (SettingId)(nint)intPtr;
									StringBuilder stringBuilder3 = stringBuilder.Append(value);
									num6 = (nint)((Exception)ex)._className;
									array = (Array)(object)stringBuilder;
								}
								continue;
							}
							throw new NullReferenceException();
						}
						ex = new NullReferenceException();
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				}
				throw new NullReferenceException();
			}
			object obj17 = (object)(&array2);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
			Array array3 = default;
			obj = array3;
			bool flag10 = array3 == null;
			Array array4 = array2;
			if (!flag10)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				array4 = array3;
			}
			bool flag11 = stringBuilder == null;
			settingsService = (ISettingsService)array4;
			if (!flag11)
			{
				int length2 = stringBuilder.Length;
				if (length2 > 200)
				{
					return stringBuilder.ToString(0, 200);
				}
				nint num13 = (nint)stringBuilder;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v774 @ rdx_v19 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)");
				string result = default;
				return result;
			}
		}
		throw new NullReferenceException();
	}

	public CubequadAnalyticsManager()
	{
		//IL_00ad: Expected I8, but got I4
		CubequadAnalyticsClient cubequadAnalyticsClient = new CubequadAnalyticsClient();
		Dictionary<string, long> counters = new Dictionary<string, long>();
		cubequadAnalyticsClient.counters = counters;
		cubequadAnalyticsClient.gauges = new Dictionary<string, object>();
		cubequadAnalyticsClient.trackedThisRun = (HashSet<string>)(object)new HashSet<System.__Canon>();
		cubequadAnalyticsClient.reportedErrors = (HashSet<string>)(object)new HashSet<System.__Canon>();
		cubequadAnalyticsClient.loggedErrors = new ConcurrentQueue<CubequadAnalyticsClient.LoggedError>();
		cubequadAnalyticsClient.fpsHistogram = new int[13];
		cubequadAnalyticsClient.nextSeq = 1L;
		cubequadAnalyticsClient.heartbeatFocusedSeconds = -1f;
		cubequadAnalyticsClient._002Ector();
		client = cubequadAnalyticsClient;
		state = "other";
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
