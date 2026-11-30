using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.UI.Windows;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.Players
{
	[RequireComponent(typeof(PlayerHands))]
	[RequireComponent(typeof(PlayerMovement))]
	public class PlayerHandsPrompt : MonoBehaviour, IInjectable
	{
		private IInputService inputService;

		private IUIService uiService;

		private PlayerConfig config;

		private PlayerHands hands;

		private PlayerMovement movement;

		private HandsClick? shownClick;

		private bool isShownCrosshairAside;

		// [recovered]
		[Inject]
		private void Construct(IInputService inputService, IUIService uiService, IConfigsProvider configsProvider)
		{
			this.inputService = inputService;
			this.uiService = uiService;
			config = configsProvider.GetConfig<PlayerConfig>();
		}

		// [recovered]
		private void Awake()
		{
			hands = GetComponent<PlayerHands>();
			movement = GetComponent<PlayerMovement>();
		}

		// [recovered]
		private void OnEnable()
		{
			LocalizationSettings.SelectedLocaleChanged += ShowNextClickInLanguage;
		}

		// [recovered]
		private void LateUpdate()
		{
			FollowNextClick();
		}

		// [recovered]
		private void OnDisable()
		{
			LocalizationSettings.SelectedLocaleChanged -= ShowNextClickInLanguage;
			HUD hud = uiService.HUD;
			if (hud != null)
			{
				HideNow(hud);
			}
			shownClick = null;
		}

		// [recovered:inferred] the unresolved input-service getter is assumed to be IsPlayerInputEnabled
		private void FollowNextClick()
		{
			HandsClick click = inputService.IsPlayerInputEnabled ? hands.NextClick : HandsClick.None;
			bool isAside = hands.IsHoldingTicket || hands.IsHoldingNote || hands.IsScratchingFoilPanel || movement.IsCarried;
			if (shownClick == click && isAside == isShownCrosshairAside)
			{
				return;
			}
			HUD hud = uiService.HUD;
			ShowOnCrosshair(hud.Crosshair, click, isAside);
			ShowOnPrompt(hud.InteractionPrompt, click);
			shownClick = click;
			isShownCrosshairAside = isAside;
		}

		// [recovered]
		private static void ShowOnCrosshair(CrosshairView crosshair, HandsClick click, bool isAside)
		{
			if (isAside)
			{
				crosshair.Hide();
			}
			else if (click.IsRefusal())
			{
				crosshair.ShowRefusedHand();
			}
			else if (click == HandsClick.None)
			{
				crosshair.ShowDot();
			}
			else
			{
				crosshair.ShowHand();
			}
		}

		// [recovered]
		private void ShowOnPrompt(InteractionPromptView prompt, HandsClick click)
		{
			LocalizedString promptText = GetPromptText(click);
			string text = promptText?.GetLocalizedStringOrEmpty();
			if (string.IsNullOrEmpty(text))
			{
				prompt.Hide();
			}
			else if (click.IsRefusal())
			{
				prompt.ShowRefusal(text);
			}
			else
			{
				prompt.Show(text);
			}
		}

		// [recovered:inferred] jump table over clicks 1..20 not resolved by Cpp2IL; mapped by matching names
		private LocalizedString GetPromptText(HandsClick click)
		{
			switch (click)
			{
			case HandsClick.PickUp: return config.PickUpPrompt;
			case HandsClick.Scratch: return config.ScratchPrompt;
			case HandsClick.Stash: return config.StashPrompt;
			case HandsClick.Send: return config.SendPrompt;
			case HandsClick.RefusedHandsFull: return config.HandsFullPrompt;
			case HandsClick.RefusedNoTickets: return config.NoTicketsPrompt;
			case HandsClick.RefusedScannerFull: return config.ScannerFullPrompt;
			case HandsClick.PressKey: return config.EnterCodePrompt;
			case HandsClick.Place: return config.PlacePrompt;
			case HandsClick.Lift: return config.LiftPrompt;
			case HandsClick.MoveHere: return config.MoveHerePrompt;
			case HandsClick.Swap: return config.SwapPrompt;
			case HandsClick.PutBack: return config.PutBackPrompt;
			case HandsClick.RefusedNotAPrize: return config.NotAPrizePrompt;
			case HandsClick.RefusedNoCodeTicket: return config.NoCodeTicketPrompt;
			case HandsClick.SendStack: return config.SendStackPrompt;
			case HandsClick.ClearFoil: return config.ClearFoilPrompt;
			case HandsClick.PutAway: return config.PutAwayPrompt;
			case HandsClick.ReadNote: return config.ReadNotePrompt;
			case HandsClick.PutOn: return config.PutOnPrompt;
			default: return null;
			}
		}

		// [recovered]
		private void ShowNextClickInLanguage(Locale language)
		{
			shownClick = null;
		}

		// [recovered]
		private static void HideNow(HUD hud)
		{
			hud.Crosshair.HideNow();
			hud.InteractionPrompt.HideNow();
		}
	}
}
