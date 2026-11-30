using System;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService.Recognizers;
using GameScripts.Services.SettingsService;
using GameScripts.Services.SteamService;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Switch;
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

		private bool isInitialized;

		public ControlScheme CurrentControlScheme { get; private set; }

		// [recovered]
		public bool IsUsingGamepad => CurrentControlScheme == ControlScheme.Gamepad;

		public GamepadStyle CurrentGamepadStyle { get; private set; }

		public PointerTracker Pointer { get; private set; }

		public SwipeRecognizer Swipe { get; private set; }

		public VirtualJoystick Joystick { get; private set; }

		public DragGesture Drag { get; private set; }

		public PinchGesture Pinch { get; private set; }

		public PointerWorldProjector WorldProjector { get; private set; }

		// [recovered] setting id inferred (unresolved interface call): LeftStickDeadzone.
		public Vector2 MoveAxis
		{
			get
			{
				if (IsFromGamepad(inputActions.Player.Move))
				{
					Vector2 stick = inputActions.Player.Move.ReadValue<Vector2>();
					return ShapeStick(stick, settingsService.GetValue(SettingId.LeftStickDeadzone), 1f);
				}
				return inputActions.Player.Move.ReadValue<Vector2>();
			}
		}

		// [recovered]
		public Vector2 LookDelta
		{
			get
			{
				if (IsFromGamepad(inputActions.Player.Look))
				{
					return Vector2.zero;
				}
				return inputActions.Player.Look.ReadValue<Vector2>();
			}
		}

		// [recovered] setting ids inferred (unresolved interface calls): RightStickDeadzone, GamepadResponseCurve.
		public Vector2 LookStick
		{
			get
			{
				if (IsFromGamepad(inputActions.Player.Look))
				{
					Vector2 stick = inputActions.Player.Look.ReadValue<Vector2>();
					return ShapeStick(stick, settingsService.GetValue(SettingId.RightStickDeadzone), settingsService.GetValue(SettingId.GamepadResponseCurve));
				}
				return Vector2.zero;
			}
		}

		// [recovered] setting id inferred (unresolved interface call): RightStickDeadzone.
		public Vector2 CursorStick
		{
			get
			{
				if (IsFromGamepad(inputActions.Player.Look))
				{
					Vector2 stick = inputActions.Player.Look.ReadValue<Vector2>();
					return ShapeStick(stick, settingsService.GetValue(SettingId.RightStickDeadzone), 1f);
				}
				return Vector2.zero;
			}
		}

		// [recovered]
		public bool IsTouchpadTouched => inputActions.Player.enabled && touchpad.IsTouched;

		// [recovered]
		public bool WasTouchpadTouchedThisFrame => inputActions.Player.enabled && touchpad.WasTouchedThisFrame;

		// [recovered]
		public Vector2 TouchpadDelta
		{
			get
			{
				if (!inputActions.Player.enabled)
				{
					return Vector2.zero;
				}
				return touchpad.Delta;
			}
		}

		// [recovered]
		public bool WasJumpPressedThisFrame => inputActions.Player.Jump.WasPressedThisFrame();

		// [recovered]
		public bool IsRunPressed => inputActions.Player.Sprint.IsPressed();

		// [recovered]
		public bool WasRunPressedThisFrame => inputActions.Player.Sprint.WasPressedThisFrame();

		// [recovered]
		public bool WasPrimaryActionPressedThisFrame => inputActions.Player.PrimaryAction.WasPressedThisFrame();

		// [recovered]
		public bool IsPrimaryActionPressed => inputActions.Player.PrimaryAction.IsPressed();

		// [recovered]
		public bool WasDropPressedThisFrame => inputActions.Player.Drop.WasPressedThisFrame();

		// [recovered]
		public bool IsDropPressed => inputActions.Player.Drop.IsPressed();

		// [recovered]
		public bool IsZoomPressed => inputActions.Player.Zoom.IsPressed();

		// [recovered]
		public bool IsPlayerInputEnabled => inputActions.Player.enabled;

		// [recovered]
		public bool WasPausePressedThisFrame => inputActions.Gameplay.Pause.WasPressedThisFrame();

		// [recovered]
		public bool WasUpgradeBoardPressedThisFrame => inputActions.Gameplay.UpgradeBoard.WasPressedThisFrame();

		// [recovered]
		public bool WasBackPressedThisFrame => inputActions.Gameplay.Back.WasPressedThisFrame();

		// [recovered]
		public bool WasPreviousTabPressedThisFrame => inputActions.Gameplay.PreviousTab.WasPressedThisFrame();

		// [recovered]
		public bool WasNextTabPressedThisFrame => inputActions.Gameplay.NextTab.WasPressedThisFrame();

		// [recovered]
		public bool WasDebugMenuPressedThisFrame => inputActions.Gameplay.DebugMenu.WasPressedThisFrame();

		// [recovered]
		public bool IsRebinding => rebinding != null;

		// [recovered]
		private InputAction[] RebindableActions => new InputAction[7]
		{
			inputActions.Player.Move,
			inputActions.Player.Jump,
			inputActions.Player.Sprint,
			inputActions.Player.PrimaryAction,
			inputActions.Player.Zoom,
			inputActions.Player.Drop,
			inputActions.Gameplay.UpgradeBoard
		};

		public event Action<ControlScheme> OnSchemeChanged;

		public event Action OnBindingsChanged;

		// [recovered]
		private void Awake()
		{
			EnsureInputActionsCreated();
		}

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, ICameraService cameraService, ISettingsService settingsService, ISteamService steamService)
		{
			this.settingsService = settingsService;
			this.steamService = steamService;
			config = configsProvider.GetConfig<InputConfig>();
			EnsureInputActionsCreated();
			Pointer = new PointerTracker(eventSystem, inputActions);
			Swipe = new SwipeRecognizer(Pointer, config);
			Joystick = new VirtualJoystick(Pointer, config, cameraService);
			Drag = new DragGesture(Pointer, config, cameraService);
			Pinch = new PinchGesture(config);
			WorldProjector = new PointerWorldProjector(Pointer, cameraService);
			touchpad = new GamepadTouchpad();
		}

		// [recovered]
		private void OnEnable()
		{
			EnsureInputActionsCreated();
			inputActions.Gameplay.Enable();
			InputSystem.onActionChange += FollowActionDevice;
			InputSystem.onDeviceChange += HandBackLostPad;
			if (playerInput != null)
			{
				playerInput.onControlsChanged += HandleControlsChanged;
			}
		}

		// [recovered]
		private void OnDisable()
		{
			inputActions.Gameplay.Disable();
			InputSystem.onActionChange -= FollowActionDevice;
			InputSystem.onDeviceChange -= HandBackLostPad;
			if (playerInput != null)
			{
				playerInput.onControlsChanged -= HandleControlsChanged;
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			rebinding?.Dispose();
			inputActions?.Dispose();
			touchpad?.Dispose();
		}

		// [recovered]
		private void OnApplicationFocus(bool hasFocus)
		{
			if (hasFocus && inputActions.Player.enabled)
			{
				LockCursor();
			}
		}

		// [recovered]
		public void Initialize()
		{
			isInitialized = true;
			CurrentControlScheme = GetStartingScheme();
			SwitchOffBuiltInStickDeadzone();
			LoadBindings();
		}

		// [recovered] steam property inferred (unresolved interface call): IsRunningOnSteamDeck.
		private ControlScheme GetStartingScheme()
		{
			if (playerInput == null)
			{
				return steamService.IsRunningOnSteamDeck ? ControlScheme.Gamepad : ControlScheme.KeyboardMouse;
			}
			return playerInput.currentControlScheme.ToControlScheme();
		}

		// [recovered]
		private static void SwitchOffBuiltInStickDeadzone()
		{
			InputSystem.settings.defaultDeadzoneMin = 0f;
			InputSystem.settings.defaultDeadzoneMax = 1f;
		}

		// [recovered]
		private void Update()
		{
			if (!isInitialized)
			{
				return;
			}
			Pointer.Update();
			Swipe.Update();
			Joystick.Update();
			Drag.Update();
			Pinch.Update();
			touchpad.Update();
			CancelRebindingFromOtherDevice();
		}

		// [recovered] gamepad buttons read by field offset: startButton (+1C0) and buttonEast (+1A8).
		private void CancelRebindingFromOtherDevice()
		{
			if (rebinding == null)
			{
				return;
			}
			bool cancel;
			if (rebindingScheme == ControlScheme.Gamepad)
			{
				if (Keyboard.current == null)
				{
					return;
				}
				cancel = Keyboard.current.escapeKey.wasPressedThisFrame;
			}
			else
			{
				if (Gamepad.current == null)
				{
					return;
				}
				cancel = Gamepad.current.startButton.wasPressedThisFrame || Gamepad.current.buttonEast.wasPressedThisFrame;
			}
			if (cancel)
			{
				rebinding?.Cancel();
			}
		}

		// [recovered]
		private void EnsureInputActionsCreated()
		{
			if (inputActions == null)
			{
				inputActions = new InputSystemActions();
			}
		}

		// [recovered]
		private void HandleControlsChanged(PlayerInput input)
		{
			CurrentControlScheme = input.currentControlScheme.ToControlScheme();
			this.OnSchemeChanged?.Invoke(CurrentControlScheme);
		}

		// [recovered]
		private void FollowActionDevice(object actionOrMap, InputActionChange change)
		{
			if (change != InputActionChange.ActionPerformed || !(actionOrMap is InputAction action))
			{
				return;
			}
			InputControl control = action.activeControl;
			if (control == null)
			{
				return;
			}
			InputDevice device = control.device;
			if (device == null)
			{
				return;
			}
			if (device is Gamepad gamepad)
			{
				if (IsMovedOnPurpose(control, gamepad))
				{
					FollowPad(gamepad);
				}
			}
			else if (device is Keyboard || device is Mouse)
			{
				FollowKeyboardAndMouse();
			}
		}

		// [recovered]
		private void FollowPad(Gamepad gamepad)
		{
			drivingPad = gamepad;
			HideFreeCursor();
			SwitchScheme(ControlScheme.Gamepad, GetStyle(gamepad));
		}

		// [recovered] steam property inferred (unresolved interface call): IsRunningOnSteamDeck.
		private void FollowKeyboardAndMouse()
		{
			drivingPad = null;
			ShowFreeCursor();
			if (!steamService.IsRunningOnSteamDeck && CurrentControlScheme != ControlScheme.KeyboardMouse)
			{
				SwitchScheme(ControlScheme.KeyboardMouse, CurrentGamepadStyle);
			}
		}

		// [recovered]
		private void SwitchScheme(ControlScheme scheme, GamepadStyle style)
		{
			if (scheme != CurrentControlScheme || style != CurrentGamepadStyle)
			{
				CurrentControlScheme = scheme;
				CurrentGamepadStyle = style;
				this.OnSchemeChanged?.Invoke(scheme);
			}
		}

		// [recovered]
		private void HandBackLostPad(InputDevice device, InputDeviceChange change)
		{
			if (device == drivingPad && (change == InputDeviceChange.Removed || change == InputDeviceChange.Disconnected))
			{
				FollowKeyboardAndMouse();
			}
		}

		// [recovered] stick comparison operator (magnitude > deadzone) inferred; setting ids 36/37 visible.
		private bool IsMovedOnPurpose(InputControl control, Gamepad gamepad)
		{
			if (IsPartOf(control, gamepad.leftStick))
			{
				return gamepad.leftStick.ReadValue().magnitude > settingsService.GetValue(SettingId.LeftStickDeadzone);
			}
			if (IsPartOf(control, gamepad.rightStick))
			{
				return gamepad.rightStick.ReadValue().magnitude > settingsService.GetValue(SettingId.RightStickDeadzone);
			}
			if (control is ButtonControl button)
			{
				return button.isPressed;
			}
			return control.magnitude >= InputSystem.settings.defaultButtonPressPoint;
		}

		// [recovered]
		private static bool IsPartOf(InputControl control, InputControl whole)
		{
			for (InputControl current = control; current != null; current = current.parent)
			{
				if (current == whole)
				{
					return true;
				}
			}
			return false;
		}

		// [recovered] steam property inferred (unresolved interface call): IsTranslatingPlayStationPad.
		private GamepadStyle GetStyle(Gamepad gamepad)
		{
			if (gamepad is DualShockGamepad)
			{
				return GamepadStyle.PlayStation;
			}
			if (gamepad is SwitchProController)
			{
				return GamepadStyle.Nintendo;
			}
			if (Gamepad.all.Count == 1 && steamService.IsTranslatingPlayStationPad)
			{
				return GamepadStyle.PlayStation;
			}
			return GamepadStyle.Xbox;
		}

		// [recovered]
		private static bool IsFromGamepad(InputAction action)
		{
			return action.activeControl?.device is Gamepad;
		}

		// [recovered:inferred] magnitude, InverseLerp(deadzone, StickOuterDeadzone) and an unresolved call
		// (taken as Mathf.Pow with curve) are visible; the final scaling of the direction is reconstructed.
		private Vector2 ShapeStick(Vector2 stick, float deadzone, float curve)
		{
			float magnitude = stick.magnitude;
			if (!(deadzone < magnitude))
			{
				return Vector2.zero;
			}
			float t = Mathf.InverseLerp(deadzone, config.StickOuterDeadzone, magnitude);
			return stick / magnitude * Mathf.Pow(t, curve);
		}

		// [recovered]
		public string GetBindingPath(Guid actionId, string compositePart, int slot, ControlScheme scheme)
		{
			InputAction action = FindAction(actionId);
			int index = FindBindingIndex(action, compositePart, slot, GetGroup(scheme));
			if (index < 0)
			{
				return string.Empty;
			}
			return action.bindings[index].effectivePath ?? string.Empty;
		}

		// [recovered]
		public string GetFirstBindingPath(Guid actionId)
		{
			InputAction action = FindAction(actionId);
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (IsInGroup(action.bindings[i], KeyboardAndMouseGroup) && !string.IsNullOrEmpty(action.bindings[i].effectivePath))
				{
					return action.bindings[i].effectivePath;
				}
			}
			return string.Empty;
		}

		// [recovered]
		public string GetGamepadBindingPath(Guid actionId)
		{
			InputAction action = FindAction(actionId);
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (IsInGroup(action.bindings[i], GamepadGroup) && !string.IsNullOrEmpty(action.bindings[i].effectivePath))
				{
					return ToGamepadControlPath(action.bindings[i].effectivePath);
				}
			}
			return string.Empty;
		}

		// [recovered] resolves usage paths like "<Gamepad>/{Submit}" against the current pad.
		private static string ToGamepadControlPath(string path)
		{
			if (path.Contains('{') && Gamepad.current != null)
			{
				InputControl control = InputControlPath.TryFindControl(Gamepad.current, path);
				if (control != null)
				{
					return "<Gamepad>" + control.path.Substring(control.device.path.Length);
				}
			}
			return path;
		}

		// [recovered]
		public bool IsRebound(Guid actionId)
		{
			InputAction action = FindAction(actionId);
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (IsInGroup(action.bindings[i], KeyboardAndMouseGroup) && action.bindings[i].overridePath != null)
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		public void StartRebinding(Guid actionId, string compositePart, int slot, ControlScheme scheme, Action onFinished)
		{
			rebinding?.Cancel();
			InputAction action = FindAction(actionId);
			string group = GetGroup(scheme);
			int bindingIndex = FindBindingIndex(action, compositePart, slot, group);
			bool wasMapEnabled = action.actionMap.enabled;
			action.actionMap.Disable();
			inputActions.Gameplay.Disable();
			rebindingScheme = scheme;
			rebinding = action.PerformInteractiveRebinding(bindingIndex);
			if (scheme != ControlScheme.Gamepad)
			{
				rebinding.WithControlsHavingToMatchPath("<Keyboard>").WithControlsHavingToMatchPath("<Mouse>").WithControlsExcluding("<Mouse>/position")
					.WithControlsExcluding("<Mouse>/delta")
					.WithControlsExcluding("<Mouse>/scroll")
					.WithCancelingThrough("<Keyboard>/escape");
			}
			else
			{
				rebinding.WithControlsHavingToMatchPath("<Gamepad>").WithExpectedControlType("Button").WithControlsExcluding("<Gamepad>/leftStick/*")
					.WithControlsExcluding("<Gamepad>/rightStick/*")
					.WithControlsExcluding("<Gamepad>/start")
					.WithCancelingThrough("<Gamepad>/start");
			}
			rebinding.OnMatchWaitForAnother(0.1f).OnComplete(delegate
			{
				FinishRebinding(action, bindingIndex, group, wasMapEnabled, true, onFinished);
			}).OnCancel(delegate
			{
				FinishRebinding(action, bindingIndex, group, wasMapEnabled, false, onFinished);
			})
				.Start();
		}

		// [recovered]
		public void CancelRebinding()
		{
			rebinding?.Cancel();
		}

		// [recovered]
		private InputAction FindAction(Guid actionId)
		{
			InputAction action = inputActions.asset.FindAction(actionId);
			if (action == null)
			{
				throw new ArgumentException($"No input action with id {actionId}.");
			}
			return action;
		}

		// [recovered]
		public void ResetBindings(ControlScheme scheme)
		{
			rebinding?.Cancel();
			string group = GetGroup(scheme);
			InputAction[] actions = RebindableActions;
			foreach (InputAction action in actions)
			{
				for (int i = 0; i < action.bindings.Count; i++)
				{
					if (IsInGroup(action.bindings[i], group))
					{
						action.RemoveBindingOverride(i);
					}
				}
			}
			SaveBindings();
			this.OnBindingsChanged?.Invoke();
		}

		// [recovered]
		private void FinishRebinding(InputAction action, int bindingIndex, string group, bool wasMapEnabled, bool isBound, Action onFinished)
		{
			rebinding.Dispose();
			rebinding = null;
			if (isBound)
			{
				UnbindElsewhere(action, bindingIndex, group);
			}
			if (wasMapEnabled)
			{
				action.actionMap.Enable();
			}
			inputActions.Gameplay.Enable();
			SaveBindings();
			this.OnBindingsChanged?.Invoke();
			onFinished?.Invoke();
		}

		// [recovered] clears (empty override) every other rebindable binding in the same group that uses the new path.
		private void UnbindElsewhere(InputAction reboundAction, int reboundIndex, string group)
		{
			string path = reboundAction.bindings[reboundIndex].effectivePath;
			InputAction[] actions = RebindableActions;
			foreach (InputAction action in actions)
			{
				for (int i = 0; i < action.bindings.Count; i++)
				{
					if (action == reboundAction && i == reboundIndex)
					{
						continue;
					}
					InputBinding binding = action.bindings[i];
					if (IsInGroup(binding, group) && string.Equals(binding.effectivePath, path, StringComparison.OrdinalIgnoreCase))
					{
						action.ApplyBindingOverride(i, string.Empty);
					}
				}
			}
		}

		// [recovered] the per-match slot counter is inferred (Cpp2IL merged it with the loop index).
		private static int FindBindingIndex(InputAction action, string compositePart, int slot, string group)
		{
			int matchCount = 0;
			for (int i = 0; i < action.bindings.Count; i++)
			{
				InputBinding binding = action.bindings[i];
				if (!IsInGroup(binding, group))
				{
					continue;
				}
				bool matches = string.IsNullOrEmpty(compositePart) ? !binding.isPartOfComposite : (binding.isPartOfComposite && binding.name == compositePart);
				if (matches)
				{
					if (matchCount == slot)
					{
						return i;
					}
					matchCount++;
				}
			}
			return -1;
		}

		// [recovered]
		private static bool IsInGroup(InputBinding binding, string group)
		{
			if (!binding.isComposite && binding.groups != null)
			{
				return binding.groups.Contains(group);
			}
			return false;
		}

		// [recovered]
		private static string GetGroup(ControlScheme scheme)
		{
			return scheme == ControlScheme.Gamepad ? GamepadGroup : KeyboardAndMouseGroup;
		}

		// [recovered]
		private void LoadBindings()
		{
			if (!string.IsNullOrEmpty(settingsService.KeyBindings))
			{
				inputActions.asset.LoadBindingOverridesFromJson(settingsService.KeyBindings);
			}
		}

		// [recovered]
		private void SaveBindings()
		{
			settingsService.SetKeyBindings(inputActions.asset.SaveBindingOverridesAsJson());
		}

		// [recovered]
		public Vector3 ScreenToLocalCameraPosition(Vector3 screenPoint, float zDistance, Camera camera)
		{
			return camera.ScreenToCameraLocalPoint(screenPoint, zDistance);
		}

		// [recovered]
		public void EnableUIInput()
		{
			if ((bool)uiInputModule)
			{
				uiInputModule.enabled = true;
			}
		}

		// [recovered]
		public void DisableUIInput()
		{
			if ((bool)uiInputModule)
			{
				uiInputModule.enabled = false;
			}
		}

		// [recovered]
		public void EnableUINavigation()
		{
			eventSystem.sendNavigationEvents = true;
		}

		// [recovered]
		public void DisableUINavigation()
		{
			eventSystem.sendNavigationEvents = false;
		}

		// [recovered]
		public void EnablePlayerInput()
		{
			inputActions.Player.Enable();
			eventSystem.SetSelectedGameObject(null);
			LockCursor();
		}

		// [recovered]
		public void DisablePlayerInput()
		{
			inputActions.Player.Disable();
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = drivingPad == null;
		}

		// [recovered]
		public void FreezePlayerInput()
		{
			inputActions.Player.Disable();
			LockCursor();
		}

		// [recovered]
		private static void LockCursor()
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}

		// [recovered]
		private static void ShowFreeCursor()
		{
			if (Cursor.lockState != CursorLockMode.Locked)
			{
				Cursor.visible = true;
			}
		}

		// [recovered]
		private static void HideFreeCursor()
		{
			if (Cursor.lockState != CursorLockMode.Locked)
			{
				Cursor.visible = false;
			}
		}
	}
}
