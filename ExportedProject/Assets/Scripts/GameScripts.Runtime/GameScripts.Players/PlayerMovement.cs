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

		// [recovered]
		public Vector3 HorizontalVelocity => horizontalVelocity;

		// [recovered]
		public float HorizontalSpeed => horizontalVelocity.magnitude;

		// [recovered]
		public bool IsGrounded => !isAirborne;

		public bool IsMoveInputEnabled { get; private set; } = true;

		// [recovered:inferred] interface call lost; int > 0 test on the RunSpeed upgrade level
		public bool CanRun => upgradesService.GetLevel(UpgradeId.RunSpeed) > 0;

		// [recovered:inferred] the run-button interface call is assumed to be IsRunPressed
		public bool IsRunning
		{
			get
			{
				if (IsMoveInputEnabled && CanRun)
				{
					if (inputService.IsRunPressed)
					{
						return true;
					}
					return isPadRunOn;
				}
				return false;
			}
		}

		public float SpeedMultiplier { get; private set; } = 1f;

		// [recovered]
		public float TopRunSpeed => RunSpeed * SpeedMultiplier;

		public bool IsMoveScripted { get; private set; }

		public bool IsCarried { get; private set; }

		public bool IsWading { get; private set; }

		public float WadingSpeedShare { get; private set; } = 1f;

		public bool IsJumpingEnabled { get; private set; } = true;

		// [recovered]
		public float Radius => characterController.radius;

		// [recovered:inferred] upgrade value call lost; base value assumed 0 (no config read in the getter)
		private float RunSpeed => upgradesService.GetValue(UpgradeId.RunSpeed, 0f);

		// [recovered]
		private float WalkSpeed
		{
			get
			{
				int level = upgradesService.GetLevel(UpgradeId.RunSpeed);
				if (level > 0)
				{
					UpgradeRankConfig rank = upgradesConfig.GetConfig(UpgradeId.RunSpeed).GetRank(level);
					if (rank.WalkSpeed > 0f)
					{
						return rank.WalkSpeed;
					}
				}
				return config.WalkSpeed;
			}
		}

		// [recovered]
		private PlayerPileClimb PileClimb
		{
			get
			{
				if ((bool)pileClimb)
				{
					return pileClimb;
				}
				return pileClimb = GetComponent<PlayerPileClimb>();
			}
		}

		// [recovered]
		private float JumpHeight => upgradesService.GetValue(UpgradeId.JumpHeight, config.JumpHeight);

		// [recovered]
		private float JumpTakeOffSpeed => Mathf.Sqrt(2f * JumpHeight * config.Gravity);

		// [recovered]
		private float Gravity
		{
			get
			{
				if (verticalSpeed > 0f)
				{
					return config.Gravity;
				}
				return config.FallGravityMultiplier * config.Gravity;
			}
		}

		// [recovered]
		private Vector2 MoveAxis
		{
			get
			{
				if (IsMoveInputEnabled)
				{
					return inputService.MoveAxis;
				}
				return default;
			}
		}

		// [recovered]
		private bool WasJumpPressedThisFrame
		{
			get
			{
				if (IsMoveInputEnabled && IsJumpingEnabled && !IsMoveScripted)
				{
					return inputService.WasJumpPressedThisFrame;
				}
				return false;
			}
		}

		public event Action<float> OnGroundDistanceMoved
		{
			[CompilerGenerated]
			add
			{
				m_OnGroundDistanceMoved = (Action<float>)Delegate.Combine(m_OnGroundDistanceMoved, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnGroundDistanceMoved = (Action<float>)Delegate.Remove(m_OnGroundDistanceMoved, value);
			}
		}

		public event Action OnJumped
		{
			[CompilerGenerated]
			add
			{
				m_OnJumped = (Action)Delegate.Combine(m_OnJumped, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnJumped = (Action)Delegate.Remove(m_OnJumped, value);
			}
		}

		public event Action OnLanded
		{
			[CompilerGenerated]
			add
			{
				m_OnLanded = (Action)Delegate.Combine(m_OnLanded, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnLanded = (Action)Delegate.Remove(m_OnLanded, value);
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IInputService inputService, IUpgradesService upgradesService, IConfigsProvider configsProvider)
		{
			this.inputService = inputService;
			this.upgradesService = upgradesService;
			config = configsProvider.GetConfig<PlayerConfig>();
			upgradesConfig = configsProvider.GetConfig<UpgradesConfig>();
		}

		// [recovered]
		private void Awake()
		{
			characterController = GetComponent<CharacterController>();
		}

		// [recovered:inferred] inlined delegate invoke; argument assumed 0 (resets footstep stride)
		private void OnDisable()
		{
			m_OnGroundDistanceMoved?.Invoke(0f);
		}

		// [recovered]
		private void Update()
		{
			if (IsCarried)
			{
				return;
			}
			FollowPadRunClicks();
			if (!IsMoveScripted)
			{
				AccelerateTowardsMoveInput();
			}
			else
			{
				FollowScriptedVelocity();
			}
			UpdateVerticalSpeed();
			MoveCharacter();
		}

		// [recovered]
		public void EnableMoveInput()
		{
			IsMoveInputEnabled = true;
		}

		// [recovered]
		public void DisableMoveInput()
		{
			IsMoveInputEnabled = false;
		}

		// [recovered]
		public void SetSpeedMultiplier(float multiplier)
		{
			SpeedMultiplier = multiplier;
		}

		// [recovered]
		public void StartScriptedMove()
		{
			scriptedVelocity = horizontalVelocity;
			IsMoveScripted = true;
		}

		// [recovered] inlined Vector3.ProjectOnPlane(velocity, Vector3.up)
		public void SetScriptedVelocity(Vector3 velocity)
		{
			scriptedVelocity = Vector3.ProjectOnPlane(velocity, Vector3.up);
		}

		// [recovered]
		public void StopScriptedMove()
		{
			IsMoveScripted = false;
		}

		// [recovered]
		public void StartWading()
		{
			IsWading = true;
			WadingSpeedShare = 1f;
		}

		// [recovered]
		public void SetWadingSpeedShare(float share)
		{
			WadingSpeedShare = Mathf.Clamp01(share);
		}

		// [recovered]
		public void StopWading()
		{
			IsWading = false;
			WadingSpeedShare = 1f;
		}

		// [recovered]
		public void EnableJumping()
		{
			IsJumpingEnabled = true;
		}

		// [recovered]
		public void DisableJumping()
		{
			IsJumpingEnabled = false;
		}

		// [recovered] (event argument inferred as 0 = reset stride)
		public void StartCarrying()
		{
			IsCarried = true;
			characterController.enabled = false;
			horizontalVelocity = Vector3.zero;
			verticalSpeed = 0f;
			m_OnGroundDistanceMoved?.Invoke(0f);
		}

		// [recovered]
		public void CarryTo(Vector3 position)
		{
			base.transform.position = position;
		}

		// [recovered]
		public void StopCarrying()
		{
			IsCarried = false;
			characterController.enabled = true;
			hasBeenGrounded = false;
		}

		// [recovered]
		public void Shove(Vector3 displacement)
		{
			characterController.Move(displacement);
		}

		// [recovered] keeps only the yaw of the rotation (euler y)
		public void TeleportTo(Vector3 position, Quaternion rotation)
		{
			bool wasEnabled = characterController.enabled;
			characterController.enabled = false;
			base.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, rotation.eulerAngles.y, 0f));
			characterController.enabled = wasEnabled;
			horizontalVelocity = Vector3.zero;
			verticalSpeed = 0f;
			hasBeenGrounded = false;
			m_OnGroundDistanceMoved?.Invoke(0f);
		}

		// [recovered:inferred] the two input calls are assumed IsUsingGamepad and WasRunPressedThisFrame (pad run = click-to-toggle)
		private void FollowPadRunClicks()
		{
			Vector2 moveAxis = MoveAxis;
			if (moveAxis != Vector2.zero && !IsMoveScripted)
			{
				if (inputService.IsUsingGamepad && inputService.WasRunPressedThisFrame && CanRun)
				{
					isPadRunOn = !isPadRunOn;
				}
			}
			else
			{
				isPadRunOn = false;
			}
		}

		// [recovered]
		private void FollowScriptedVelocity()
		{
			horizontalVelocity = scriptedVelocity;
		}

		// [recovered]
		private void AccelerateTowardsMoveInput()
		{
			Vector2 moveAxis = MoveAxis;
			float speed = IsRunning ? RunSpeed : WalkSpeed;
			float wading = IsWading ? WadingSpeedShare : 1f;
			float targetSpeed = speed * SpeedMultiplier * wading;
			Vector3 right = base.transform.right;
			Vector3 forward = base.transform.forward;
			Vector3 target = (forward * moveAxis.y + right * moveAxis.x) * targetSpeed;
			float maxDelta = Time.deltaTime * (SpeedMultiplier * config.Acceleration);
			horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, target, maxDelta);
		}

		// [recovered] (pile-climb argument inferred as horizontalVelocity)
		private void UpdateVerticalSpeed()
		{
			if (characterController.isGrounded)
			{
				if (WasJumpPressedThisFrame)
				{
					verticalSpeed = JumpTakeOffSpeed;
					isAirborne = true;
					m_OnJumped?.Invoke();
				}
				else
				{
					verticalSpeed = 0f;
				}
			}
			if (IsMoveInputEnabled && PileClimb.CanClimbInto(horizontalVelocity))
			{
				verticalSpeed = Mathf.Max(verticalSpeed, config.PileClimbSpeed);
				return;
			}
			verticalSpeed -= Time.deltaTime * Gravity;
		}

		// [recovered]
		private void MoveCharacter()
		{
			Vector3 before = base.transform.position;
			characterController.Move((horizontalVelocity + Vector3.up * verticalSpeed) * Time.deltaTime);
			if (Time.deltaTime > 0f)
			{
				FollowGroundContact();
			}
			Vector3 after = base.transform.position;
			if (m_OnGroundDistanceMoved != null)
			{
				float distance = 0f;
				if (!isAirborne)
				{
					distance = new Vector3(after.x - before.x, 0f, after.z - before.z).magnitude;
				}
				m_OnGroundDistanceMoved(distance);
			}
		}

		// [recovered:inferred] `isAirborne = false` on landing and the hasBeenGrounded gate were lost in
		// the decompile (OnLanded would otherwise fire every grounded frame; hasBeenGrounded is never read elsewhere)
		private void FollowGroundContact()
		{
			Vector3 position = base.transform.position;
			if (characterController.isGrounded)
			{
				if (isAirborne)
				{
					isAirborne = false;
					m_OnLanded?.Invoke();
				}
				highestHeightSinceGrounded = position.y;
				hasBeenGrounded = true;
				return;
			}
			highestHeightSinceGrounded = Mathf.Max(highestHeightSinceGrounded, position.y);
			if (hasBeenGrounded && highestHeightSinceGrounded - position.y > config.LandingFallHeight)
			{
				isAirborne = true;
			}
		}
	}
}
