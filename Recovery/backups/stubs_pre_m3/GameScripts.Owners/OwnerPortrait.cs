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

		public OwnerId Owner => OwnerId.None;

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService)
		{
		}

		private void Start()
		{
		}
	}
}
