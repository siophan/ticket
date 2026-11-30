using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerFlight : MonoBehaviour, IInjectable
{
	private Transform head;

	private float speed = 8f;

	private IInputService inputService;

	private Player player;

	private CharacterController characterController;

	private bool IsFlying__BackingField;

	public bool IsFlying
	{
		get
		{
			return IsFlying__BackingField;
		}
		private set
		{
			IsFlying__BackingField = value;
		}
	}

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

	private void Construct(IInputService inputService)
	{
		this.inputService = inputService;
	}

	private void Update()
	{
		if (IsFlying__BackingField)
		{
			FlyByMoveInput();
		}
	}

	public void StartFlying()
	{
		IsFlying__BackingField = true;
		Player player = Player;
		PlayerMovement movement = player.Movement;
		movement.enabled = false;
		CharacterController characterController = CharacterController;
		characterController.enabled = false;
	}

	public void StopFlying()
	{
		IsFlying__BackingField = false;
		CharacterController characterController = CharacterController;
		characterController.enabled = true;
		Player player = Player;
		PlayerMovement movement = player.Movement;
		movement.enabled = true;
	}

	private unsafe void FlyByMoveInput()
	{
		//IL_00be: Expected VT, but got Ref
		Player player = Player;
		PlayerMovement movement = player.Movement;
		if (movement.IsMoveInputEnabled__BackingField)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Vector3 forward = head.forward;
			Vector3 right = head.right;
			Transform transform = base.transform;
			Vector3 position = transform.position;
			Player player2 = Player;
			PlayerMovement movement2 = player2.Movement;
			float deltaTime = Time.deltaTime;
			object obj = default;
			transform.position = (Vector3)(&obj);
		}
	}
}
