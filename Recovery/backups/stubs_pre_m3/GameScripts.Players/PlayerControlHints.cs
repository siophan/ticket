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
		private void Construct(IInputService inputService, IUIService uiService)
		{
		}

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDisable()
		{
		}

		private void ListUsableControls()
		{
		}

		private static void ListOnlyIfUsable(ControlHintsView hints, ControlHintId id, bool isUsable)
		{
		}
	}
}
