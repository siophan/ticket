using System;
using System.Runtime.CompilerServices;
using GameScripts.Endings;
using GameScripts.Owners;
using GameScripts.TicketRooms;
using UnityEngine;

namespace GameScripts.Levels
{
	public class Level : MonoBehaviour
	{
		[SerializeField]
		private AmbientParticleField[] ambientParticleFields;

		[SerializeField]
		private OwnerPortrait[] portraits;

		[CompilerGenerated]
		private Action m_OnInitialized;

		[field: SerializeField]
		public TicketRoom Room { get; private set; }

		[field: SerializeField]
		public VaultEnding VaultEnding { get; private set; }

		public LevelConfig Config { get; private set; }

		public bool IsInitialized { get; private set; }

		public event Action OnInitialized
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void SetConfig(LevelConfig config)
		{
		}

		public OwnerPortrait GetPortrait(OwnerId owner)
		{
			return null;
		}

		public void Initialize()
		{
		}
	}
}
