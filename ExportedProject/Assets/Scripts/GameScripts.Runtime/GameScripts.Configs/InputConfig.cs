using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Configs
{
	[CreateAssetMenu(fileName = "InputConfig", menuName = "Configs/InputConfig")]
	// [recovered] property initializers from .ctor
	public class InputConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float SwipeMinDistance { get; private set; } = 10f;

		[field: SerializeField]
		public float DragSpeed { get; private set; } = 3f;

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float DragSmoothness { get; private set; } = 0.25f;

		[field: SerializeField]
		public float DragCamZ { get; private set; } = 5f;

		[field: SerializeField]
		public float JoystickRadius { get; private set; } = 0.1f;

		[field: SerializeField]
		public float JoystickCamZ { get; private set; } = 2f;

		[field: SerializeField]
		public bool JoystickFixedInitialPosition { get; private set; }

		[field: SerializeField]
		public float JoystickSmoothness { get; private set; }

		[field: SerializeField]
		public float ZoomPinchSpeed { get; private set; } = 0.1f;

		[field: SerializeField]
		public float ZoomWheelSpeed { get; private set; } = 10f;

		[field: SerializeField]
		public Vector2 ZoomRange { get; private set; } = new Vector2(60f, 120f);

		[field: SerializeField]
		public float StickOuterDeadzone { get; private set; } = 0.925f;
	}
}
