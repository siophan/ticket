using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.UI.ControlHints;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(Player))]
	[RequireComponent(typeof(PlayerHands))]
	[RequireComponent(typeof(PlayerMovement))]
	public class PlayerControlHints : MonoBehaviour, IInjectable
	{
		private IInputService inputService;

		private IUIService uiService;

		private Player player;

		private PlayerHands hands;

		private PlayerMovement movement;

		[Inject]
		private void Construct(IInputService inputService, IUIService uiService) // [recovered]
		{
			this.inputService = inputService;
			this.uiService = uiService;
		}

		private void Awake() // [recovered]
		{
			player = GetComponent<Player>();
			hands = GetComponent<PlayerHands>();
			movement = GetComponent<PlayerMovement>();
		}

		private void LateUpdate() // [recovered]
		{
			ListUsableControls();
		}

		private void OnDisable() // [recovered]
		{
			if (uiService.HUD != null)
			{
				uiService.HUD.ControlHints.HideAllNow();
			}
		}

		// [recovered:inferred] the gating bool (lost call @1E50 at the start) is taken to be IsPlayerInputEnabled
		private void ListUsableControls()
		{
			ControlHintsView hints = uiService.HUD.ControlHints;
			bool isInputEnabled = inputService.IsPlayerInputEnabled;
			ListOnlyIfUsable(hints, ControlHintId.Zoom, isInputEnabled && !player.Zoom.IsWidened);
			ListOnlyIfUsable(hints, ControlHintId.Run, isInputEnabled && movement.IsMoveInputEnabled && movement.CanRun);
			ListOnlyIfUsable(hints, ControlHintId.Drop, isInputEnabled && hands.CanDropTicket);
			ListOnlyIfUsable(hints, ControlHintId.UpgradeBoard, isInputEnabled);
		}

		private static void ListOnlyIfUsable(ControlHintsView hints, ControlHintId id, bool isUsable) // [recovered]
		{
			if (!isUsable)
			{
				hints.HideHint(id);
			}
			else
			{
				hints.ShowHint(id);
			}
		}
	}
}
