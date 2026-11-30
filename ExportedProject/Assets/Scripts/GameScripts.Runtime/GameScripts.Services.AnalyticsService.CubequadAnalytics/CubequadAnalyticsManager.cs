using System;
using System.Collections.Generic;
using System.Text;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Currency.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.AnalyticsService.CubequadAnalytics.Client;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.InputService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SettingsService;
using GameScripts.TicketRooms;
using GameScripts.TicketTiers;
using GameScripts.UI.Buttons;
using GameScripts.Upgrades;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics
{
	public class CubequadAnalyticsManager : IAnalyticsManager
	{
		private const int ChangedSettingsMaxLength = 200;

		private readonly CubequadAnalyticsClient client = new CubequadAnalyticsClient(); // [recovered]

		private IConfigsProvider configsProvider;

		private IPlayerProgressService playerProgressService;

		private ICurrencyService currencyService;

		private IInputService inputService;

		private ISettingsService settingsService;

		private bool isSessionStarted;

		private string state = "other"; // [recovered]

		private int paidTicketCount;

		// [recovered]
		public bool IsReady => client.IsReady;

		// [recovered]
		public string PlayerId => client.PlayerId;

		// [recovered]
		public float RunPlaytimeSeconds => client.RunPlaytimeSeconds;

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, IPlayerProgressService playerProgressService, ICurrencyService currencyService, IInputService inputService, ISettingsService settingsService)
		{
			this.configsProvider = configsProvider;
			this.playerProgressService = playerProgressService;
			this.currencyService = currencyService;
			this.inputService = inputService;
			this.settingsService = settingsService;
			ServicesInjector.Inject(client, InjectionMethod.ClassHierarchy);
		}

		// [recovered] (interface slot 4 of IPlayerProgressService = HasGameInProgress; @180403D80 = GameConfig.IsDemo)
		public void Initialize(Action onInitialized = null)
		{
			paidTicketCount = CountPaidTicketsInSave();
			client.OnHeartbeatDue -= SetHeartbeatGauges;
			client.OnHeartbeatDue += SetHeartbeatGauges;
			string edition = (configsProvider.GetConfig<GameConfig>().IsDemo ? "demo" : "full");
			client.Initialize(edition, playerProgressService.HasGameInProgress);
			onInitialized?.Invoke();
		}

		// [recovered] (client.EnableSending inlined in the original)
		public void EnableSending()
		{
			client.EnableSending();
		}

		// [recovered] (client.DisableSending inlined in the original)
		public void DisableSending()
		{
			client.DisableSending();
		}

		// [recovered]
		public void SendMainMenuShown(bool hasGameInProgress)
		{
			StartSessionOnce();
			state = "menu";
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("hasGame", hasGameInProgress);
			client.Track("MainMenuShown", dictionary);
		}

		// [recovered] (client.StartNewRun inlined in the original)
		public void SendNewGameStarted()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("prevRunS", (long)client.RunPlaytimeSeconds);
			dictionary.Add("prevPaidTickets", CountPaidTicketsInSave());
			dictionary.Add("prevTilesOwned", CountOwnedTiles());
			client.StartNewRun(playerProgressService.HasGameInProgress);
			paidTicketCount = 0;
			client.Track("NewGameStarted", dictionary);
		}

		// [recovered]
		public void SendGameContinued()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("runS", (long)client.RunPlaytimeSeconds);
			dictionary.Add("paidTickets", paidTicketCount);
			client.Track("GameContinued", dictionary);
		}

		// [recovered]
		public void SendLevelEntered()
		{
			StartSessionOnce();
			state = "casino";
			client.StartPlayTime();
			client.Track("LevelEntered");
		}

		// [recovered]
		public void SendLevelExited()
		{
			state = "other";
			client.StopPlayTime();
			client.Track("LevelExited");
		}

		// [recovered]
		public void SendTicketTaken()
		{
			client.Count("takes");
			client.TrackOncePerRun("TicketTaken");
		}

		// [recovered]
		public void SendScratchStarted()
		{
			client.TrackOncePerRun("ScratchStarted");
		}

		// [recovered]
		public void SendTicketRevealed(TicketTierId tier)
		{
			client.Count("reveals");
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("tier", tier.ToString());
			client.TrackOncePerRun("TicketRevealed", dictionary);
		}

		// [recovered]
		public void SendTicketsSent(int count)
		{
			client.Count("sent", count);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("count", count);
			client.TrackOncePerRun("TicketSent", dictionary);
		}

		// [recovered]
		public void SendTicketPaid(TicketTierId tier, int multiplier, ulong bills)
		{
			client.Count("payouts");
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("tier", tier.ToString());
			dictionary.Add("multiplier", multiplier);
			dictionary.Add("bills", (long)bills);
			client.TrackOncePerRun("TicketPaid", dictionary);
		}

		// [recovered]
		public void SendPaidTicketCount(int count)
		{
			paidTicketCount = count;
		}

		// [recovered]
		public void SendBoardOpened()
		{
			client.TrackOncePerRun("BoardOpened");
		}

		// [recovered]
		public void SendUpgradeBought(UpgradeRank rank)
		{
			UpgradeRankConfig upgradeRankConfig = configsProvider.GetConfig<UpgradesConfig>().GetRank(rank);
			ulong num = (upgradeRankConfig.Price.TryGet(CurrencyId.Bills, out var thisCurrency) ? thisCurrency.Amount : 0uL);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("tile", rank.ToString());
			dictionary.Add("title", InEnglish(upgradeRankConfig.Title));
			dictionary.Add("price", (long)num);
			dictionary.Add("billsAfter", (long)Bills());
			dictionary.Add("paidTickets", paidTicketCount);
			dictionary.Add("runS", (long)client.RunPlaytimeSeconds);
			client.Track("UpgradeBought", dictionary);
		}

		// [recovered] (StringDatabase vtable +0x270 = GetLocalizedString(TableReference, TableEntryReference, Locale, FallbackBehavior, params object[]))
		private static string InEnglish(LocalizedString text)
		{
			if (text.IsEmpty)
			{
				return string.Empty;
			}
			LocalizedStringDatabase stringDatabase = LocalizationSettings.StringDatabase;
			Locale locale = LocalizationSettings.AvailableLocales.GetLocale("en");
			return stringDatabase.GetLocalizedString(text.TableReference, text.TableEntryReference, locale, FallbackBehavior.UseProjectSettings, Array.Empty<object>());
		}

		// [recovered] (client.NoteQuitReason inlined in the original)
		public void SendQuitChosen()
		{
			client.NoteQuitReason("QuitButton");
		}

		// [recovered]
		public void SendWishlistOpened(WishlistSource source)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("from", source.ToString());
			dictionary.Add("paidTickets", paidTicketCount);
			dictionary.Add("runS", (long)client.RunPlaytimeSeconds);
			client.Track("WishlistOpened", dictionary);
		}

		// [recovered]
		public void SendCheatUsed(string cheat)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("cheat", cheat);
			client.Track("CheatUsed", dictionary);
		}

		// [recovered]
		public void SendEvent(string eventName, Dictionary<string, object> properties)
		{
			client.Track(eventName, properties);
		}

		// [recovered]
		private void StartSessionOnce()
		{
			if (!isSessionStarted)
			{
				isSessionStarted = true;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("hasGame", playerProgressService.HasGameInProgress);
				dictionary.Add("bills", (long)Bills());
				dictionary.Add("paidTickets", paidTicketCount);
				dictionary.Add("tilesOwned", CountOwnedTiles());
				dictionary.Add("input", InputName());
				dictionary.Add("changedSettings", ChangedSettings());
				client.StartSession(dictionary);
			}
		}

		// [recovered] (client.SetGauge inlined in the original)
		private void SetHeartbeatGauges()
		{
			client.SetGauge("state", state);
			client.SetGauge("bills", (long)Bills());
			client.SetGauge("paidTickets", paidTicketCount);
			client.SetGauge("input", InputName());
		}

		// [recovered] (interface slot 3 of ICurrencyService = TryGetCurrency)
		private ulong Bills()
		{
			if (currencyService.TryGetCurrency(CurrencyId.Bills, out var currency))
			{
				return currency.Amount;
			}
			return 0uL;
		}

		// [recovered] (interface slot 2 of IPlayerProgressService = PlayerProgress)
		private int CountPaidTicketsInSave()
		{
			List<TicketRoomData> rooms = playerProgressService.PlayerProgress.TicketRooms.Rooms;
			int num = 0;
			for (int i = 0; i < rooms.Count; i++)
			{
				num += rooms[i].PaidTicketCount;
			}
			return num;
		}

		// [recovered]
		private int CountOwnedTiles()
		{
			List<UpgradesData.UpgradeData> levels = playerProgressService.PlayerProgress.Upgrades.Levels;
			int num = 0;
			for (int i = 0; i < levels.Count; i++)
			{
				num += levels[i].Level;
			}
			return num;
		}

		// [recovered] (interface slot 0 of IInputService = CurrentControlScheme)
		private string InputName()
		{
			ControlScheme currentControlScheme = inputService.CurrentControlScheme;
			if (currentControlScheme == ControlScheme.KeyboardMouse)
			{
				return "keyboard";
			}
			return (currentControlScheme == ControlScheme.Gamepad) ? "pad" : "other";
		}

		// [recovered] (ISettingsService slots 12 = GetConfig, 5 = GetValue; compare is an inlined Mathf.Approximately)
		private string ChangedSettings()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SettingId value in Enum.GetValues(typeof(SettingId)))
			{
				if (value == SettingId.None)
				{
					continue;
				}
				SettingsConfig.SettingConfig config = settingsService.GetConfig(value);
				if (config != null && !Mathf.Approximately(settingsService.GetValue(value), config.DefaultValue))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(',');
					}
					stringBuilder.Append(value);
				}
			}
			if (stringBuilder.Length > ChangedSettingsMaxLength)
			{
				return stringBuilder.ToString(0, ChangedSettingsMaxLength);
			}
			return stringBuilder.ToString();
		}
	}
}
