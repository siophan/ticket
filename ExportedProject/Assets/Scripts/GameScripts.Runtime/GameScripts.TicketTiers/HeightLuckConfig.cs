using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.TicketTiers
{
	[CreateAssetMenu(fileName = "HeightLuckConfig", menuName = "Configs/HeightLuckConfig")]
	public class HeightLuckConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float StartHeight { get; private set; } = 4f;

		[field: SerializeField]
		public float TopHeight { get; private set; } = 25f;

		[field: SerializeField]
		public float LuckAtTop { get; private set; } = 5f;

		// [recovered]
		public float GetLuck(float height)
		{
			if (StartHeight == TopHeight)
			{
				return 0f * LuckAtTop;
			}
			float t = (height - StartHeight) / (TopHeight - StartHeight);
			float clamped = 0f;
			if (!(0f > t))
			{
				clamped = (1f > t) ? t : 1f;
			}
			return clamped * LuckAtTop;
		}
	}
}
