using System;
using System.Runtime.CompilerServices;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService.Recognizers;
using GameScripts.Services.SettingsService;
using GameScripts.Services.SteamService;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace GameScripts.Services.InputService
{
	public class InputService : MonoBehaviour, IInputService, IService, IInjectable
	{
		[SerializeField]
		private EventSystem eventSystem;

		[SerializeField]
		private InputSystemUIInputModule uiInputModule;

		[SerializeField]
		private PlayerInput playerInput;

		private InputSystemActions inputActions;

		private InputConfig config;

		private ISettingsService settingsService;

		private ISteamService steamService;

		private InputActionRebindingExtensions.RebindingOperation rebinding;

		private ControlScheme rebindingScheme;

		private GamepadTouchpad touchpad;

		private Gamepad drivingPad;

		private const string KeyboardAndMouseGroup = "Keyboard&Mouse";

		private const string GamepadGroup = "Gamepad";

		[CompilerGenerated]
		private Action<ControlScheme> m_OnSchemeChanged;

		[CompilerGenerated]
		private Action m_OnBindingsChanged;

		private bool isInitialized;

		public ControlScheme CurrentControlScheme { get; private set; }

		public bool IsUsingGamepad => false;

		public GamepadStyle CurrentGamepadStyle { get; private set; }

		public PointerTracker Pointer { get; private set; }

		public SwipeRecognizer Swipe { get; private set; }

		public VirtualJoystick Joystick { get; private set; }

		public DragGesture Drag { get; private set; }

		public PinchGesture Pinch { get; private set; }

		public PointerWorldProjector WorldProjector { get; private set; }

		public Vector2 MoveAxis => default;

		public Vector2 LookDelta => default;

		public Vector2 LookStick => default;

		public Vector2 CursorStick => default;

		public bool IsTouchpadTouched => false;

		public bool WasTouchpadTouchedThisFrame => false;

		public Vector2 TouchpadDelta => default;

		public bool WasJumpPressedThisFrame => false;

		public bool IsRunPressed => false;

		public bool WasRunPressedThisFrame => false;

		public bool WasPrimaryActionPressedThisFrame => false;

		public bool IsPrimaryActionPressed => false;

		public bool WasDropPressedThisFrame => false;

		public bool IsDropPressed => false;

		public bool IsZoomPressed => false;

		public bool IsPlayerInputEnabled => false;

		public bool WasPausePressedThisFrame => false;

		public bool WasUpgradeBoardPressedThisFrame => false;

		public bool WasBackPressedThisFrame => false;

		public bool WasPreviousTabPressedThisFrame => false;

		public bool WasNextTabPressedThisFrame => false;

		public bool WasDebugMenuPressedThisFrame => false;

		public bool IsRebinding => false;

		private InputAction[] RebindableActions => null;

		public event Action<ControlScheme> OnSchemeChanged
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

		public event Action OnBindingsChanged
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

		private void Awake()
		{
		}

		[Inject]
		private void Construct(IConfigsProvider configsProvider, ICameraService cameraService, ISettingsService settingsService, ISteamService steamService)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnApplicationFocus(bool hasFocus)
		{
		}

		public void Initialize()
		{
		}

		private ControlScheme GetStartingScheme()
		{
			return ControlScheme.None;
		}

		private static void SwitchOffBuiltInStickDeadzone()
		{
		}

		private void Update()
		{
		}

		private void CancelRebindingFromOtherDevice()
		{
		}

		private void EnsureInputActionsCreated()
		{
		}

		private void HandleControlsChanged(PlayerInput input)
		{
		}

		private void FollowActionDevice(object actionOrMap, InputActionChange change)
		{
		}

		private void FollowPad(Gamepad gamepad)
		{
		}

		private void FollowKeyboardAndMouse()
		{
		}

		private void SwitchScheme(ControlScheme scheme, GamepadStyle style)
		{
		}

		private void HandBackLostPad(InputDevice device, InputDeviceChange change)
		{
		}

		private bool IsMovedOnPurpose(InputControl control, Gamepad gamepad)
		{
			return false;
		}

		private static bool IsPartOf(InputControl control, InputControl whole)
		{
			return false;
		}

		private GamepadStyle GetStyle(Gamepad gamepad)
		{
			return GamepadStyle.Xbox;
		}

		private static bool IsFromGamepad(InputAction action)
		{
			return false;
		}

		private Vector2 ShapeStick(Vector2 stick, float deadzone, float curve)
		{
			return default;
		}

		public string GetBindingPath(Guid actionId, string compositePart, int slot, ControlScheme scheme)
		{
			return null;
		}

		public string GetFirstBindingPath(Guid actionId)
		{
			return null;
		}

		public string GetGamepadBindingPath(Guid actionId)
		{
			return null;
		}

		private static string ToGamepadControlPath(string path)
		{
			return null;
		}

		public bool IsRebound(Guid actionId)
		{
			return false;
		}

		public void StartRebinding(Guid actionId, string compositePart, int slot, ControlScheme scheme, Action onFinished)
		{
		}

		public void CancelRebinding()
		{
		}

		private InputAction FindAction(Guid actionId)
		{
			return null;
		}

		public void ResetBindings(ControlScheme scheme)
		{
		}

		private void FinishRebinding(InputAction action, int bindingIndex, string group, bool wasMapEnabled, bool isBound, Action onFinished)
		{
		}

		private void UnbindElsewhere(InputAction reboundAction, int reboundIndex, string group)
		{
		}

		private static int FindBindingIndex(InputAction action, string compositePart, int slot, string group)
		{
			return 0;
		}

		private static bool IsInGroup(InputBinding binding, string group)
		{
			return false;
		}

		private static string GetGroup(ControlScheme scheme)
		{
			return null;
		}

		private void LoadBindings()
		{
		}

		private void SaveBindings()
		{
		}

		public Vector3 ScreenToLocalCameraPosition(Vector3 screenPoint, float zDistance, Camera camera)
		{
			return default;
		}

		public void EnableUIInput()
		{
		}

		public void DisableUIInput()
		{
		}

		public void EnableUINavigation()
		{
		}

		public void DisableUINavigation()
		{
		}

		public void EnablePlayerInput()
		{
		}

		public void DisablePlayerInput()
		{
		}

		public void FreezePlayerInput()
		{
		}

		private static void LockCursor()
		{
		}

		private static void ShowFreeCursor()
		{
		}

		private static void HideFreeCursor()
		{
		}
	}
}
