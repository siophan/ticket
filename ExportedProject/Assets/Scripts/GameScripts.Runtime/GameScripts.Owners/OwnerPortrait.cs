using GameScripts.Core.Common;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.Owners
{
	public class OwnerPortrait : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private OwnerId owner;

		[SerializeField]
		private NumeralPlate plate;

		private IPlayerProgressService playerProgressService;

		[field: SerializeField]
		public Transform Eyes { get; private set; }

		public OwnerId Owner => owner;

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService)
		{
			this.playerProgressService = playerProgressService;
		}

		// [recovered]
		private void Start()
		{
			plate.Engrave(playerProgressService.PlayerProgress.Vault.GetNumeral(owner));
		}
	}
}
