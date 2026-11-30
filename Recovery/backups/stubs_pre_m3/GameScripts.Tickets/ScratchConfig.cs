using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameScripts.Tickets
{
	[CreateAssetMenu(fileName = "ScratchConfig", menuName = "Configs/ScratchConfig")]
	public class ScratchConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float CursorSensitivity { get; private set; }

		[field: SerializeField]
		public float CursorStickSpeed { get; private set; }

		[field: SerializeField]
		public float CursorTouchpadSensitivity { get; private set; }

		[field: SerializeField]
		[field: FormerlySerializedAs("<BrushRadius>k__BackingField")]
		public float CoinBrushRadius { get; private set; }

		[field: SerializeField]
		[field: FormerlySerializedAs("<BrushStrength>k__BackingField")]
		public float CoinBrushStrength { get; private set; }

		[field: SerializeField]
		public float ToolBrushStrength { get; private set; }

		[field: SerializeField]
		public float SwipeEdgeOvershoot { get; private set; }

		[field: SerializeField]
		public float SwipeTurnShare { get; private set; }

		[field: SerializeField]
		public Ease SwipeEase { get; private set; }

		[field: SerializeField]
		public float RevealThreshold { get; private set; }

		[field: SerializeField]
		public float SpotRevealThreshold { get; private set; }

		[field: SerializeField]
		public float CodeRevealThreshold { get; private set; }
	}
}
