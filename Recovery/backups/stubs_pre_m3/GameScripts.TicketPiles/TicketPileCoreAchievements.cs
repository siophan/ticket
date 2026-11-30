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
		private float eyesAboveTip;

		[SerializeField]
		private float topRadius;

		private ICameraService cameraService;

		private IAchievementsService achievementsService;

		private TicketPileCore core;

		private TicketPileCore Core => null;

		private Vector3 EyesPosition => default;

		[Inject]
		private void Construct(ICameraService cameraService, IAchievementsService achievementsService)
		{
		}

		private void Update()
		{
		}

		private bool IsPlayerOnTop()
		{
			return false;
		}
	}
}
