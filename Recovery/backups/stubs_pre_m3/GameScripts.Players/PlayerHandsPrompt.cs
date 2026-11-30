using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.UI.Windows;
using UnityEngine;
using UnityEngine.Localization;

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

		[Inject]
		private void Construct(IInputService inputService, IUIService uiService, IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDisable()
		{
		}

		private void FollowNextClick()
		{
		}

		private static void ShowOnCrosshair(CrosshairView crosshair, HandsClick click, bool isAside)
		{
		}

		private void ShowOnPrompt(InteractionPromptView prompt, HandsClick click)
		{
		}

		private LocalizedString GetPromptText(HandsClick click)
		{
			return null;
		}

		private void ShowNextClickInLanguage(Locale language)
		{
		}

		private static void HideNow(HUD hud)
		{
		}
	}
}
