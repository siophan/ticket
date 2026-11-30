using System;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(CharacterController))]
	[RequireComponent(typeof(PlayerPileClimb))]
	public class PlayerMovement : MonoBehaviour, IInjectable
	{
		private CharacterController characterController;

		private PlayerPileClimb pileClimb;

		private bool hasBeenGrounded;

		private bool isAirborne;

		private float highestHeightSinceGrounded;

		private IInputService inputService;

		private IUpgradesService upgradesService;

		private PlayerConfig config;

		private UpgradesConfig upgradesConfig;

		private Vector3 horizontalVelocity;

		private float verticalSpeed;

		private Vector3 scriptedVelocity;

		private bool isPadRunOn;

		[CompilerGenerated]
		private Action<float> m_OnGroundDistanceMoved;

		[CompilerGenerated]
		private Action m_OnJumped;

		[CompilerGenerated]
		private Action m_OnLanded;

		public Vector3 HorizontalVelocity => default;

		public float HorizontalSpeed => 0f;

		public bool IsGrounded => false;

		public bool IsMoveInputEnabled { get; private set; }

		public bool CanRun => false;

		public bool IsRunning => false;

		public float SpeedMultiplier { get; private set; }

		public float TopRunSpeed => 0f;

		public bool IsMoveScripted { get; private set; }

		public bool IsCarried { get; private set; }

		public bool IsWading { get; private set; }

		public float WadingSpeedShare { get; private set; }

		public bool IsJumpingEnabled { get; private set; }

		public float Radius => 0f;

		private float RunSpeed => 0f;

		private float WalkSpeed => 0f;

		private PlayerPileClimb PileClimb => null;

		private float JumpHeight => 0f;

		private float JumpTakeOffSpeed => 0f;

		private float Gravity => 0f;

		private Vector2 MoveAxis => default;

		private bool WasJumpPressedThisFrame => false;

		public event Action<float> OnGroundDistanceMoved
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnJumped
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnLanded
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(IInputService inputService, IUpgradesService upgradesService, IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		public void EnableMoveInput()
		{
		}

		public void DisableMoveInput()
		{
		}

		public void SetSpeedMultiplier(float multiplier)
		{
		}

		public void StartScriptedMove()
		{
		}

		public void SetScriptedVelocity(Vector3 velocity)
		{
		}

		public void StopScriptedMove()
		{
		}

		public void StartWading()
		{
		}

		public void SetWadingSpeedShare(float share)
		{
		}

		public void StopWading()
		{
		}

		public void EnableJumping()
		{
		}

		public void DisableJumping()
		{
		}

		public void StartCarrying()
		{
		}

		public void CarryTo(Vector3 position)
		{
		}

		public void StopCarrying()
		{
		}

		public void Shove(Vector3 displacement)
		{
		}

		public void TeleportTo(Vector3 position, Quaternion rotation)
		{
		}

		private void FollowPadRunClicks()
		{
		}

		private void FollowScriptedVelocity()
		{
		}

		private void AccelerateTowardsMoveInput()
		{
		}

		private void UpdateVerticalSpeed()
		{
		}

		private void MoveCharacter()
		{
		}

		private void FollowGroundContact()
		{
		}
	}
}
