using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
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

		private static readonly RaycastHit[] SlopeHits;

		private CharacterController characterController;

		private IUpgradesService upgradesService;

		private PlayerConfig config;

		private UpgradesConfig upgradesConfig;

		private int stepTouchFrame;

		private Vector3 stepNormal;

		private CharacterController CharacterController => null;

		private float ClimbSlope => 0f;

		[Inject]
		private void Construct(IUpgradesService upgradesService, IConfigsProvider configsProvider)
		{
		}

		public bool CanClimbInto(Vector3 horizontalVelocity)
		{
			return false;
		}

		private bool TryReadSlopeAhead(Vector3 direction, out float slope)
		{
			slope = default;
			return false;
		}

		private void OnControllerColliderHit(ControllerColliderHit hit)
		{
		}
	}
}
