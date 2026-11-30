using System;
using GameScripts.Endings;
using GameScripts.Owners;
using GameScripts.TicketRooms;
using UnityEngine;

namespace GameScripts.Levels
{
	public class Level : MonoBehaviour
	{
		[SerializeField]
		private AmbientParticleField[] ambientParticleFields = Array.Empty<AmbientParticleField>();

		[SerializeField]
		private OwnerPortrait[] portraits = Array.Empty<OwnerPortrait>();

		[field: SerializeField]
		public TicketRoom Room { get; private set; }

		[field: SerializeField]
		public VaultEnding VaultEnding { get; private set; }

		public LevelConfig Config { get; private set; }

		public bool IsInitialized { get; private set; }

		// [recovered]
		public event Action OnInitialized;

		// [recovered]
		public void SetConfig(LevelConfig config)
		{
			Config = config;
		}

		// [recovered] (OwnerPortrait.Owner getter inlined in the original)
		public OwnerPortrait GetPortrait(OwnerId owner)
		{
			for (int i = 0; i < portraits.Length; i++)
			{
				if (portraits[i].Owner == owner)
				{
					return portraits[i];
				}
			}
			Debug.LogError($"{name} has no portrait of the {owner} owner among its portraits.", this);
			return null;
		}

		// [recovered] (AmbientParticleField.Initialize inlined in the original)
		public void Initialize()
		{
			if (IsInitialized)
			{
				return;
			}
			IsInitialized = true;
			for (int i = 0; i < ambientParticleFields.Length; i++)
			{
				ambientParticleFields[i].Initialize();
			}
			OnInitialized?.Invoke();
		}
	}
}
