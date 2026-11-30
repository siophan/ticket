using GameScripts.Achievements;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.TicketPiles
{
	[RequireComponent(typeof(TicketPileCore))]
	public class TicketPileCoreAchievements : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private float eyesAboveTip = 1f; // [recovered]

		[SerializeField]
		private float topRadius = 1.5f; // [recovered]

		private ICameraService cameraService;

		private IAchievementsService achievementsService;

		private TicketPileCore core;

		// [recovered]
		private TicketPileCore Core
		{
			get
			{
				if ((bool)core)
				{
					return core;
				}
				return core = GetComponent<TicketPileCore>();
			}
		}

		// [recovered] (the y component was not visible in Cpp2IL; full camera position used)
		private Vector3 EyesPosition => cameraService.MainCamera.Camera.transform.position;

		[Inject]
		// [recovered]
		private void Construct(ICameraService cameraService, IAchievementsService achievementsService)
		{
			this.cameraService = cameraService;
			this.achievementsService = achievementsService;
		}

		// [recovered]
		private void Update()
		{
			if (IsPlayerOnTop())
			{
				achievementsService.ReportMoment(AchievementCondition.PileTopReached);
			}
		}

		// [recovered] eyes at least eyesAboveTip over the pile tip and within topRadius of it horizontally.
		private bool IsPlayerOnTop()
		{
			Vector3 eyes = EyesPosition;
			Vector3 tip = Core.Tip;
			if (eyes.y < tip.y + eyesAboveTip)
			{
				return false;
			}
			float dx = eyes.x - tip.x;
			float dz = eyes.z - tip.z;
			return dx * dx + dz * dz <= topRadius * topRadius;
		}
	}
}
