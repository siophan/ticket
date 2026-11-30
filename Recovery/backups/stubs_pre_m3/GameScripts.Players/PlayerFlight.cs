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
		private float speed;

		private IInputService inputService;

		private Player player;

		private CharacterController characterController;

		public bool IsFlying { get; private set; }

		private Player Player => null;

		private CharacterController CharacterController => null;

		[Inject]
		private void Construct(IInputService inputService)
		{
		}

		private void Update()
		{
		}

		public void StartFlying()
		{
		}

		public void StopFlying()
		{
		}

		private void FlyByMoveInput()
		{
		}
	}
}
