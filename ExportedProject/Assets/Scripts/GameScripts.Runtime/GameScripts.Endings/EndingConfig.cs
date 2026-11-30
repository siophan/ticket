using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Endings
{
	[CreateAssetMenu(fileName = "EndingConfig", menuName = "Configs/EndingConfig")]
	public class EndingConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public int DemoClearedTicketCount { get; private set; } = 250; // [recovered]

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float DemoEndDelay { get; private set; } = 1.5f; // [recovered]
	}
}
