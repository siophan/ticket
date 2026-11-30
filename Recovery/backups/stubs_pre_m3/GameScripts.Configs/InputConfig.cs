using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Configs
{
	[CreateAssetMenu(fileName = "InputConfig", menuName = "Configs/InputConfig")]
	public class InputConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float SwipeMinDistance { get; private set; }

		[field: SerializeField]
		public float DragSpeed { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float DragSmoothness { get; private set; }

		[field: SerializeField]
		public float DragCamZ { get; private set; }

		[field: SerializeField]
		public float JoystickRadius { get; private set; }

		[field: SerializeField]
		public float JoystickCamZ { get; private set; }

		[field: SerializeField]
		public bool JoystickFixedInitialPosition { get; private set; }

		[field: SerializeField]
		public float JoystickSmoothness { get; private set; }

		[field: SerializeField]
		public float ZoomPinchSpeed { get; private set; }

		[field: SerializeField]
		public float ZoomWheelSpeed { get; private set; }

		[field: SerializeField]
		public Vector2 ZoomRange { get; private set; }

		[field: SerializeField]
		public float StickOuterDeadzone { get; private set; }
	}
}
