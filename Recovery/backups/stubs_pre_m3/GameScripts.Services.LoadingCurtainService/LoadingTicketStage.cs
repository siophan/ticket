using DG.Tweening;
using UnityEngine;

namespace GameScripts.Services.LoadingCurtainService
{
	public class LoadingTicketStage : MonoBehaviour
	{
		[SerializeField]
		private Transform turntable;

		[SerializeField]
		private float turnDuration;

		private Tween turn;

		public bool IsVisible { get; private set; }

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		private void StartTurning()
		{
		}

		private void StopTurning()
		{
		}
	}
}
