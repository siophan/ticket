using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using UnityEngine;

namespace GameScripts.Players
{
	public class PlayerFlight : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Transform head;

		[SerializeField]
		private float speed = 8f;

		private IInputService inputService;

		private Player player;

		private CharacterController characterController;

		public bool IsFlying { get; private set; }

		// [recovered]
		private Player Player
		{
			get
			{
				if ((bool)player)
				{
					return player;
				}
				return player = GetComponent<Player>();
			}
		}

		// [recovered]
		private CharacterController CharacterController
		{
			get
			{
				if ((bool)characterController)
				{
					return characterController;
				}
				return characterController = GetComponent<CharacterController>();
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IInputService inputService)
		{
			this.inputService = inputService;
		}

		// [recovered]
		private void Update()
		{
			if (IsFlying)
			{
				FlyByMoveInput();
			}
		}

		// [recovered]
		public void StartFlying()
		{
			IsFlying = true;
			Player.Movement.enabled = false;
			CharacterController.enabled = false;
		}

		// [recovered]
		public void StopFlying()
		{
			IsFlying = false;
			CharacterController.enabled = true;
			Player.Movement.enabled = true;
		}

		// [recovered:inferred] vector math lost; moves along head forward/right by MoveAxis, scaled by
		// speed, the movement SpeedMultiplier and deltaTime
		private void FlyByMoveInput()
		{
			if (Player.Movement.IsMoveInputEnabled)
			{
				Vector2 moveAxis = inputService.MoveAxis;
				Vector3 direction = head.forward * moveAxis.y + head.right * moveAxis.x;
				base.transform.position += direction * (speed * Player.Movement.SpeedMultiplier * Time.deltaTime);
			}
		}
	}
}
