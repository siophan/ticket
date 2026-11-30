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
		public float CursorSensitivity { get; private set; } = 0.0006f;

		[field: SerializeField]
		public float CursorStickSpeed { get; private set; } = 2f;

		[field: SerializeField]
		public float CursorTouchpadSensitivity { get; private set; } = 0.7f;

		[field: SerializeField]
		[field: FormerlySerializedAs("<BrushRadius>k__BackingField")]
		public float CoinBrushRadius { get; private set; } = 0.008f;

		[field: SerializeField]
		[field: FormerlySerializedAs("<BrushStrength>k__BackingField")]
		public float CoinBrushStrength { get; private set; } = 0.5f;

		[field: SerializeField]
		public float ToolBrushStrength { get; private set; } = 1f;

		[field: SerializeField]
		public float SwipeEdgeOvershoot { get; private set; } = 0.35f;

		[field: SerializeField]
		public float SwipeTurnShare { get; private set; } = 0.5f;

		[field: SerializeField]
		public Ease SwipeEase { get; private set; } = Ease.OutCubic;

		[field: SerializeField]
		public float RevealThreshold { get; private set; } = 0.85f;

		[field: SerializeField]
		public float SpotRevealThreshold { get; private set; } = 0.9f;

		[field: SerializeField]
		public float CodeRevealThreshold { get; private set; } = 0.92f;
	}
}
