using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketPiles;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(CharacterController))]
	public class PlayerPileClimb : MonoBehaviour, IInjectable
	{
		private const float SlopeReadDistance = 0.75f;

		private const float SlopeReadHeight = 3f;

		private const float MinPushIntoStep = 0.5f;

		private static readonly RaycastHit[] SlopeHits = new RaycastHit[16];

		private CharacterController characterController;

		private IUpgradesService upgradesService;

		private PlayerConfig config;

		private UpgradesConfig upgradesConfig;

		private int stepTouchFrame = -1;

		private Vector3 stepNormal;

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

		// [recovered] climb slope comes from the JumpHeight upgrade rank
		private float ClimbSlope
		{
			get
			{
				int level = upgradesService.GetLevel(UpgradeId.JumpHeight);
				if (level > 0)
				{
					return upgradesConfig.GetConfig(UpgradeId.JumpHeight).GetRank(level).ClimbSlope;
				}
				return 0f;
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IUpgradesService upgradesService, IConfigsProvider configsProvider)
		{
			this.upgradesService = upgradesService;
			config = configsProvider.GetConfig<PlayerConfig>();
			upgradesConfig = configsProvider.GetConfig<UpgradesConfig>();
		}

		// [recovered] (push test = Dot(-stepNormal, moveDirection) >= MinPushIntoStep, vector math partly inferred)
		public bool CanClimbInto(Vector3 horizontalVelocity)
		{
			if (stepTouchFrame < Time.frameCount - 1)
			{
				return false;
			}
			if (horizontalVelocity.sqrMagnitude < 0.01f)
			{
				return false;
			}
			float climbSlope = ClimbSlope;
			if (!(0f < climbSlope))
			{
				return false;
			}
			if ((CharacterController.collisionFlags & CollisionFlags.Above) != 0)
			{
				return false;
			}
			Vector3 direction = horizontalVelocity.normalized;
			float push = Vector3.Dot(-stepNormal, direction);
			if (!(MinPushIntoStep > push) && TryReadSlopeAhead(direction, out var slope))
			{
				return !(climbSlope < slope);
			}
			return false;
		}

		// [recovered:inferred] ray origin (ahead by SlopeReadDistance, up by SlopeReadHeight) and the
		// nearest-hit selection were reconstructed; constants 0.05 sphere, 4 ray length and 90 default are literal
		private bool TryReadSlopeAhead(Vector3 direction, out float slope)
		{
			slope = 90f;
			Vector3 origin = base.transform.position + direction * SlopeReadDistance + Vector3.up * SlopeReadHeight;
			if (Physics.CheckSphere(origin, 0.05f, config.PileClimbMask, QueryTriggerInteraction.Ignore))
			{
				return false;
			}
			int count = Physics.RaycastNonAlloc(origin, Vector3.down, SlopeHits, 4f, config.PileClimbMask, QueryTriggerInteraction.Ignore);
			if (count <= 0)
			{
				return false;
			}
			int nearest = -1;
			float nearestDistance = float.MaxValue;
			for (int i = 0; i < count; i++)
			{
				if (SlopeHits[i].distance > 0f && SlopeHits[i].distance < nearestDistance)
				{
					nearestDistance = SlopeHits[i].distance;
					nearest = i;
				}
			}
			if (nearest < 0)
			{
				return false;
			}
			RaycastHit hit = SlopeHits[nearest];
			if (!hit.collider.TryGetComponent<PileTicket>(out _))
			{
				return false;
			}
			slope = Mathf.Acos(Mathf.Clamp(hit.normal.y, -1f, 1f)) * 57.29578f;
			return true;
		}

		// [recovered:inferred] the slope-angle test direction was garbled; only contacts steeper than the
		// controller's slope limit on pile tickets are recorded (otherwise climbing could never trigger)
		private void OnControllerColliderHit(ControllerColliderHit hit)
		{
			float slopeLimit = CharacterController.slopeLimit * ((float)System.Math.PI / 180f);
			float angle = Mathf.Acos(Mathf.Clamp(hit.normal.y, -1f, 1f));
			if (angle <= slopeLimit || !hit.collider.TryGetComponent<PileTicket>(out _))
			{
				return;
			}
			Vector3 flatNormal = new Vector3(hit.normal.x, 0f, hit.normal.z);
			if (flatNormal.sqrMagnitude >= 0.0001f)
			{
				stepTouchFrame = Time.frameCount;
				stepNormal = flatNormal.normalized;
			}
		}
	}
}
