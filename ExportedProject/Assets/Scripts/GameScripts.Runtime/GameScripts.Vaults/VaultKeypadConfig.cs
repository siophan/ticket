using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Vaults
{
	[CreateAssetMenu(fileName = "VaultKeypadConfig", menuName = "Configs/VaultKeypadConfig")]
	public class VaultKeypadConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public int MaxDigits { get; private set; } = 8; // [recovered]

		[field: SerializeField]
		public float VerdictDuration { get; private set; } = 1f; // [recovered]
	}
}
