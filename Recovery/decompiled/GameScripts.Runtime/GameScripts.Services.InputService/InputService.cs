using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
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
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Switch;
using UnityEngine.InputSystem.UI;
using UnityEngine.InputSystem.Utilities;

namespace GameScripts.Services.InputService;

public class InputService : MonoBehaviour, IInputService, IService, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass130_0
	{
		public InputService _003C_003E4__this;

		public InputAction action;

		public int bindingIndex;

		public string group;

		public bool wasMapEnabled;

		public Action onFinished;

		internal void _003CStartRebinding_003Eb__0(InputActionRebindingExtensions.RebindingOperation _)
		{
			InputService inputService = _003C_003E4__this;
			Action action = onFinished;
			inputService.rebinding.Dispose();
			inputService.rebinding = null;
			inputService.UnbindElsewhere(this.action, bindingIndex, group);
			if (~(wasMapEnabled ? 1u : 0u) == 0)
			{
				InputActionMap actionMap = this.action.actionMap;
				actionMap.Enable();
			}
			InputSystemActions inputActions = inputService.inputActions;
			inputActions.m_Gameplay.Enable();
			inputService.SaveBindings();
			Action onBindingsChanged = inputService.m_OnBindingsChanged;
			if (inputService.m_OnBindingsChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v207.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			if (onFinished != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v18.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}

		internal void _003CStartRebinding_003Eb__1(InputActionRebindingExtensions.RebindingOperation _)
		{
			InputService inputService = _003C_003E4__this;
			Action action = onFinished;
			inputService.rebinding.Dispose();
			inputService.rebinding = null;
			if (~(wasMapEnabled ? 1u : 0u) == 0)
			{
				InputActionMap actionMap = this.action.actionMap;
				actionMap.Enable();
			}
			InputSystemActions inputActions = inputService.inputActions;
			inputActions.m_Gameplay.Enable();
			inputService.SaveBindings();
			Action onBindingsChanged = inputService.m_OnBindingsChanged;
			if (inputService.m_OnBindingsChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v184.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			if (onFinished != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v12.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	private EventSystem eventSystem;

	private InputSystemUIInputModule uiInputModule;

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

	private ControlScheme CurrentControlScheme__BackingField;

	private GamepadStyle CurrentGamepadStyle__BackingField;

	private Action<ControlScheme> m_OnSchemeChanged;

	private Action m_OnBindingsChanged;

	private PointerTracker Pointer__BackingField;

	private SwipeRecognizer Swipe__BackingField;

	private VirtualJoystick Joystick__BackingField;

	private DragGesture Drag__BackingField;

	private PinchGesture Pinch__BackingField;

	private PointerWorldProjector WorldProjector__BackingField;

	private bool isInitialized;

	public ControlScheme CurrentControlScheme
	{
		get
		{
			return CurrentControlScheme__BackingField;
		}
		private set
		{
			CurrentControlScheme__BackingField = value;
		}
	}

	public bool IsUsingGamepad
	{
		get
		{
			//IL_0010: Expected Obj, but got I4
			object obj = CurrentControlScheme__BackingField - 2;
			return obj == null;
		}
	}

	public GamepadStyle CurrentGamepadStyle
	{
		get
		{
			return CurrentGamepadStyle__BackingField;
		}
		private set
		{
			CurrentGamepadStyle__BackingField = value;
		}
	}

	public PointerTracker Pointer
	{
		get
		{
			return Pointer__BackingField;
		}
		private set
		{
			Pointer__BackingField = value;
		}
	}

	public SwipeRecognizer Swipe
	{
		get
		{
			return Swipe__BackingField;
		}
		private set
		{
			Swipe__BackingField = value;
		}
	}

	public VirtualJoystick Joystick
	{
		get
		{
			return Joystick__BackingField;
		}
		private set
		{
			Joystick__BackingField = value;
		}
	}

	public DragGesture Drag
	{
		get
		{
			return Drag__BackingField;
		}
		private set
		{
			Drag__BackingField = value;
		}
	}

	public PinchGesture Pinch
	{
		get
		{
			return Pinch__BackingField;
		}
		private set
		{
			Pinch__BackingField = value;
		}
	}

	public PointerWorldProjector WorldProjector
	{
		get
		{
			return WorldProjector__BackingField;
		}
		private set
		{
			WorldProjector__BackingField = value;
		}
	}

	public Vector2 MoveAxis
	{
		get
		{
			//IL_026f: Expected VT, but got Obj
			//IL_0095: Expected I, but got Obj
			//IL_009d: Expected I, but got Obj
			//IL_00ad: Expected Obj, but got I
			//IL_012d: Expected Obj, but got I4
			//IL_00e9: Expected Obj, but got I
			//IL_011f: Expected Obj, but got I4
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions == null || inputActions == null || inputSystemActions.m_Player_Move == null)
			{
				goto IL_0261;
			}
			InputControl activeControl = inputSystemActions.m_Player_Move.activeControl;
			object obj3;
			if (activeControl != null)
			{
				InputDevice device = activeControl.m_Device;
				if (activeControl.m_Device != null)
				{
					nint num = (nint)typeof(Gamepad);
					nint num2 = (nint)device;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ rdx_v7 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
					object obj = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r9_v3 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+128]");
					nint num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ rdx_v7 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
					if (num3 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r9_v3 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+A8]");
						object obj2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v307 @ rax_v23+FFFFFFF8+v273 @ rax_v12*8]");
						if (0 == (nint)typeof(Gamepad))
						{
							obj3 = 1;
							goto IL_02ba;
						}
					}
					obj3 = 0;
					goto IL_02ba;
				}
			}
			InputSystemActions inputSystemActions2 = inputActions;
			goto IL_02e6;
			IL_02ba:
			inputSystemActions2 = inputActions;
			bool flag = obj3 == null;
			InputDevice inputDevice = null;
			if (!flag)
			{
				inputDevice = activeControl.m_Device;
			}
			if (inputDevice != null)
			{
				if (inputSystemActions2 != null && inputSystemActions2 != null && inputSystemActions2.m_Player_Move != null)
				{
					Vector2 stick = inputSystemActions2.m_Player_Move.ReadValue<Vector2>();
					if (settingsService != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
						float deadzone = default;
						return ShapeStick(stick, deadzone, 1f);
					}
				}
				goto IL_0261;
			}
			goto IL_02e6;
			IL_0261:
			NullReferenceException ex = new NullReferenceException();
			return (Vector2)ex;
			IL_02e6:
			if (inputSystemActions2 != null && inputSystemActions2 != null && inputSystemActions2.m_Player_Move != null)
			{
				return inputSystemActions2.m_Player_Move.ReadValue<Vector2>();
			}
			goto IL_0261;
		}
	}

	public Vector2 LookDelta
	{
		get
		{
			//IL_01aa: Expected VT, but got Obj
			//IL_008f: Expected I, but got Obj
			//IL_009d: Expected I, but got Obj
			//IL_00ad: Expected Obj, but got I
			//IL_00e9: Expected Obj, but got I
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player_Look != null)
			{
				InputControl activeControl = inputSystemActions.m_Player_Look.activeControl;
				if (activeControl != null)
				{
					InputDevice device = activeControl.m_Device;
					if (activeControl.m_Device != null)
					{
						nint num = (nint)device;
						nint num2 = (nint)typeof(Gamepad);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v154 @ rdx_v7 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
						object obj = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ r8_v3 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+128]");
						nint num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v154 @ rdx_v7 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
						if (num3 >= 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ r8_v3 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+A8]");
							object obj2 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ rax_v14+FFFFFFF8+v217 @ rax_v13*8]");
							Vector2 result = default;
							if (0 == (nint)typeof(Gamepad))
							{
								return result;
							}
						}
					}
				}
				InputSystemActions inputSystemActions2 = inputActions;
				if (inputActions != null && inputActions != null && inputSystemActions2.m_Player_Look != null)
				{
					return inputSystemActions2.m_Player_Look.ReadValue<Vector2>();
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector2)ex;
		}
	}

	public Vector2 LookStick
	{
		get
		{
			//IL_021f: Expected VT, but got Obj
			//IL_008f: Expected I, but got Obj
			//IL_009d: Expected I, but got Obj
			//IL_00ad: Expected Obj, but got I
			//IL_00e9: Expected Obj, but got I
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player_Look != null)
			{
				InputControl activeControl = inputSystemActions.m_Player_Look.activeControl;
				if (activeControl != null)
				{
					InputDevice device = activeControl.m_Device;
					if (activeControl.m_Device != null)
					{
						nint num = (nint)device;
						nint num2 = (nint)typeof(Gamepad);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ rdx_v6 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
						object obj = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r8_v4 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+128]");
						nint num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ rdx_v6 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
						if (num3 >= 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r8_v4 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+A8]");
							object obj2 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ rax_v14+FFFFFFF8+v269 @ rax_v13*8]");
							if (0 == (nint)typeof(Gamepad))
							{
								InputSystemActions inputSystemActions2 = inputActions;
								if (inputActions != null && inputActions != null && inputSystemActions2.m_Player_Look != null)
								{
									Vector2 stick = inputSystemActions2.m_Player_Look.ReadValue<Vector2>();
									if (settingsService != null)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
										if (settingsService != null)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
											float num4 = default;
											return ShapeStick(stick, num4, num4);
										}
									}
								}
								goto IL_0211;
							}
						}
					}
				}
				Vector2 result = default;
				return result;
			}
			goto IL_0211;
			IL_0211:
			NullReferenceException ex = new NullReferenceException();
			return (Vector2)ex;
		}
	}

	public Vector2 CursorStick
	{
		get
		{
			//IL_01ef: Expected VT, but got Obj
			//IL_008f: Expected I, but got Obj
			//IL_009d: Expected I, but got Obj
			//IL_00ad: Expected Obj, but got I
			//IL_00e9: Expected Obj, but got I
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player_Look != null)
			{
				InputControl activeControl = inputSystemActions.m_Player_Look.activeControl;
				if (activeControl != null)
				{
					InputDevice device = activeControl.m_Device;
					if (activeControl.m_Device != null)
					{
						nint num = (nint)device;
						nint num2 = (nint)typeof(Gamepad);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ rdx_v5 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
						object obj = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r8_v3 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+128]");
						nint num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ rdx_v5 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
						if (num3 >= 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r8_v3 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+A8]");
							object obj2 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rax_v13+FFFFFFF8+v250 @ rax_v12*8]");
							if (0 == (nint)typeof(Gamepad))
							{
								InputSystemActions inputSystemActions2 = inputActions;
								if (inputActions != null && inputActions != null && inputSystemActions2.m_Player_Look != null)
								{
									Vector2 stick = inputSystemActions2.m_Player_Look.ReadValue<Vector2>();
									if (settingsService != null)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
										float deadzone = default;
										return ShapeStick(stick, deadzone, 1f);
									}
								}
								goto IL_01e1;
							}
						}
					}
				}
				Vector2 result = default;
				return result;
			}
			goto IL_01e1;
			IL_01e1:
			NullReferenceException ex = new NullReferenceException();
			return (Vector2)ex;
		}
	}

	public bool IsTouchpadTouched
	{
		get
		{
			//IL_00d0: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player != null)
			{
				bool flag = inputSystemActions.m_Player.enabled;
				if (!flag)
				{
					return flag;
				}
				GamepadTouchpad gamepadTouchpad = touchpad;
				if (touchpad != null)
				{
					return gamepadTouchpad.IsTouched__BackingField;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool WasTouchpadTouchedThisFrame
	{
		get
		{
			//IL_00d0: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player != null)
			{
				bool flag = inputSystemActions.m_Player.enabled;
				if (!flag)
				{
					return flag;
				}
				GamepadTouchpad gamepadTouchpad = touchpad;
				if (touchpad != null)
				{
					return gamepadTouchpad.WasTouchedThisFrame__BackingField;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public Vector2 TouchpadDelta
	{
		get
		{
			//IL_00cc: Expected VT, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player != null)
			{
				Vector2 result = default;
				if (!inputSystemActions.m_Player.enabled)
				{
					return result;
				}
				if (touchpad != null)
				{
					return result;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector2)ex;
		}
	}

	public bool WasJumpPressedThisFrame
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player_Jump != null)
			{
				return inputSystemActions.m_Player_Jump.WasPressedThisFrame();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsRunPressed
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player_Sprint != null)
			{
				return inputSystemActions.m_Player_Sprint.IsPressed();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool WasRunPressedThisFrame
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player_Sprint != null)
			{
				return inputSystemActions.m_Player_Sprint.WasPressedThisFrame();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool WasPrimaryActionPressedThisFrame
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player_PrimaryAction != null)
			{
				return inputSystemActions.m_Player_PrimaryAction.WasPressedThisFrame();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsPrimaryActionPressed
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player_PrimaryAction != null)
			{
				return inputSystemActions.m_Player_PrimaryAction.IsPressed();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool WasDropPressedThisFrame
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player_Drop != null)
			{
				return inputSystemActions.m_Player_Drop.WasPressedThisFrame();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsDropPressed
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player_Drop != null)
			{
				return inputSystemActions.m_Player_Drop.IsPressed();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsZoomPressed
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player_Zoom != null)
			{
				return inputSystemActions.m_Player_Zoom.IsPressed();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsPlayerInputEnabled
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Player != null)
			{
				return inputSystemActions.m_Player.enabled;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool WasPausePressedThisFrame
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Gameplay_Pause != null)
			{
				return inputSystemActions.m_Gameplay_Pause.WasPressedThisFrame();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool WasUpgradeBoardPressedThisFrame
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Gameplay_UpgradeBoard != null)
			{
				return inputSystemActions.m_Gameplay_UpgradeBoard.WasPressedThisFrame();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool WasBackPressedThisFrame
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Gameplay_Back != null)
			{
				return inputSystemActions.m_Gameplay_Back.WasPressedThisFrame();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool WasPreviousTabPressedThisFrame
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Gameplay_PreviousTab != null)
			{
				return inputSystemActions.m_Gameplay_PreviousTab.WasPressedThisFrame();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool WasNextTabPressedThisFrame
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Gameplay_NextTab != null)
			{
				return inputSystemActions.m_Gameplay_NextTab.WasPressedThisFrame();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool WasDebugMenuPressedThisFrame
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			InputSystemActions inputSystemActions = inputActions;
			if (inputActions != null && inputActions != null && inputSystemActions.m_Gameplay_DebugMenu != null)
			{
				return inputSystemActions.m_Gameplay_DebugMenu.WasPressedThisFrame();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsRebinding
	{
		get
		{
			bool flag = (nint)rebinding < 0;
			bool flag2 = rebinding == null;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
	}

	private InputAction[] RebindableActions
	{
		get
		{
			InputAction[] array = new InputAction[7];
			InputSystemActions inputSystemActions = inputActions;
			if (array.Length > 0)
			{
				array[0] = inputSystemActions.m_Player_Move;
				InputSystemActions inputSystemActions2 = inputActions;
				if (array.Length > 1)
				{
					array[1] = inputSystemActions2.m_Player_Jump;
					InputSystemActions inputSystemActions3 = inputActions;
					if (array.Length > 2)
					{
						array[2] = inputSystemActions3.m_Player_Sprint;
						InputSystemActions inputSystemActions4 = inputActions;
						if (array.Length > 3)
						{
							array[3] = inputSystemActions4.m_Player_PrimaryAction;
							InputSystemActions inputSystemActions5 = inputActions;
							if (array.Length > 4)
							{
								array[4] = inputSystemActions5.m_Player_Zoom;
								InputSystemActions inputSystemActions6 = inputActions;
								if (array.Length > 5)
								{
									array[5] = inputSystemActions6.m_Player_Drop;
									InputSystemActions inputSystemActions7 = inputActions;
									if (array.Length > 6)
									{
										array[6] = inputSystemActions7.m_Gameplay_UpgradeBoard;
										return array;
									}
								}
							}
						}
					}
				}
			}
			return (InputAction[])(object)new IndexOutOfRangeException();
		}
	}

	public event Action<ControlScheme> OnSchemeChanged
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSchemeChanged;
			Action<ControlScheme> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<ControlScheme> onSchemeChanged;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onSchemeChanged = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<ControlScheme>);
					onSchemeChanged = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnSchemeChanged;
				Delegate obj3;
				if ((object)obj == this.m_OnSchemeChanged)
				{
					this.m_OnSchemeChanged = onSchemeChanged;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnSchemeChanged;
				}
				object obj4 = this + 128;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSchemeChanged;
			Action<ControlScheme> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<ControlScheme> onSchemeChanged;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onSchemeChanged = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<ControlScheme>);
					onSchemeChanged = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnSchemeChanged;
				Delegate obj3;
				if ((object)obj == this.m_OnSchemeChanged)
				{
					this.m_OnSchemeChanged = onSchemeChanged;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnSchemeChanged;
				}
				object obj4 = this + 128;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public event Action OnBindingsChanged
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnBindingsChanged;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnBindingsChanged;
				Delegate obj4;
				if ((object)obj == this.m_OnBindingsChanged)
				{
					this.m_OnBindingsChanged = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnBindingsChanged;
				}
				object obj5 = this + 136;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnBindingsChanged;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnBindingsChanged;
				Delegate obj4;
				if ((object)obj == this.m_OnBindingsChanged)
				{
					this.m_OnBindingsChanged = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnBindingsChanged;
				}
				object obj5 = this + 136;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Awake()
	{
		if (inputActions == null)
		{
			InputSystemActions inputSystemActions = new InputSystemActions();
			inputActions = inputSystemActions;
		}
	}

	private void Construct(IConfigsProvider configsProvider, ICameraService cameraService, ISettingsService settingsService, ISteamService steamService)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_030c: Expected Obj, but got I
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Expected Obj, but got Unknown
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_0118: Expected I4, but got I8
		//IL_015d: Expected Obj, but got I
		//IL_01a8: Expected Obj, but got I
		//IL_01a8: Expected Obj, but got I
		//IL_0205: Expected Obj, but got I
		//IL_0205: Expected Obj, but got I
		//IL_028e: Expected Obj, but got I
		this.settingsService = settingsService;
		ISteamService steamService2 = default;
		this.steamService = steamService2;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r8_v5+v88 @ rcx_v58*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r8_v5+8+v143 @ rdx_v42*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rdi_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ rax_v6+8]");
		InputConfig inputConfig = ((IConfigsProvider)0).GetConfig<InputConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v160 @ rax_v7 (GameScripts.Configs.InputConfig)+8] (should have been resolved before IL gen)");
		InputConfig inputConfig2 = default;
		config = inputConfig2;
		if (inputActions == null)
		{
			InputSystemActions inputSystemActions = new InputSystemActions();
			inputActions = inputSystemActions;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ rax_v7 (GameScripts.Configs.InputConfig)+8]");
		PointerTracker pointerTracker = new PointerTracker(null, (InputSystemActions)0);
		List<RaycastResult> uiRaycastResults = new List<RaycastResult>();
		pointerTracker.uiRaycastResults = uiRaycastResults;
		pointerTracker.uiCacheFrame = -1;
		pointerTracker.eventSystem = eventSystem;
		pointerTracker.actions = inputActions;
		Pointer__BackingField = pointerTracker;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ rax_v7 (GameScripts.Configs.InputConfig)+8]");
		SwipeRecognizer swipeRecognizer = new SwipeRecognizer(null, (InputConfig)0);
		swipeRecognizer.pointer = Pointer__BackingField;
		swipeRecognizer.config = config;
		Swipe__BackingField = swipeRecognizer;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ rax_v7 (GameScripts.Configs.InputConfig)+8]");
		VirtualJoystick virtualJoystick = new VirtualJoystick(null, (InputConfig)0, (ICameraService)0);
		virtualJoystick.pointer = Pointer__BackingField;
		virtualJoystick.config = config;
		virtualJoystick.cameraService = cameraService;
		Joystick__BackingField = virtualJoystick;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ rax_v7 (GameScripts.Configs.InputConfig)+8]");
		DragGesture dragGesture = new DragGesture(null, (InputConfig)0, (ICameraService)0);
		dragGesture.pointer = Pointer__BackingField;
		dragGesture.config = config;
		dragGesture.cameraService = cameraService;
		Drag__BackingField = dragGesture;
		PinchGesture pinchGesture = new PinchGesture(null);
		pinchGesture.config = config;
		Pinch__BackingField = pinchGesture;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ rax_v7 (GameScripts.Configs.InputConfig)+8]");
		PointerWorldProjector pointerWorldProjector = new PointerWorldProjector(null, (ICameraService)0);
		pointerWorldProjector.pointer = Pointer__BackingField;
		pointerWorldProjector.cameraService = cameraService;
		WorldProjector__BackingField = pointerWorldProjector;
		GamepadTouchpad gamepadTouchpad = new GamepadTouchpad();
		touchpad = gamepadTouchpad;
	}

	private void OnEnable()
	{
		if (inputActions == null)
		{
			InputSystemActions inputSystemActions = new InputSystemActions();
			inputActions = inputSystemActions;
		}
		InputSystemActions inputSystemActions2 = inputActions;
		inputSystemActions2.m_Gameplay.Enable();
		Action<object, InputActionChange> value = FollowActionDevice;
		InputSystem.onActionChange += value;
		Action<InputDevice, InputDeviceChange> value2 = HandBackLostPad;
		InputSystem.onDeviceChange += value2;
		if (playerInput != null)
		{
			Action<PlayerInput> value3 = HandleControlsChanged;
			playerInput.onControlsChanged += value3;
		}
	}

	private void OnDisable()
	{
		InputSystemActions inputSystemActions = inputActions;
		inputSystemActions.m_Gameplay.Disable();
		Action<object, InputActionChange> value = FollowActionDevice;
		InputSystem.onActionChange -= value;
		Action<InputDevice, InputDeviceChange> value2 = HandBackLostPad;
		InputSystem.onDeviceChange -= value2;
		if (playerInput != null)
		{
			Action<PlayerInput> value3 = HandleControlsChanged;
			playerInput.onControlsChanged -= value3;
		}
	}

	private void OnDestroy()
	{
		//IL_002f: Expected I, but got Obj
		//IL_0075: Expected I, but got Obj
		if (rebinding != null)
		{
			rebinding.Dispose();
			nint num = unchecked((nint)null);
		}
		InputSystemActions inputSystemActions = inputActions;
		if (inputActions != null)
		{
			UnityEngine.Object.Destroy(inputSystemActions.asset__BackingField);
			nint num = unchecked((nint)null);
		}
		if (touchpad != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
			Action<InputEventPtr, InputDevice> action = touchpad.ReadReport;
			InputEventListener inputEventListener2 = default;
			InputEventListener inputEventListener = inputEventListener2 - action;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			Action<InputDevice, InputDeviceChange> value = touchpad.ForgetFingerOfLostPad;
			InputSystem.onDeviceChange -= value;
			InputSystem.RemoveLayout("DualShock4TouchReport");
		}
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		if (hasFocus)
		{
			InputSystemActions inputSystemActions = inputActions;
			if (inputSystemActions.m_Player.enabled)
			{
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
			}
		}
	}

	public void Initialize()
	{
		isInitialized = true;
		ControlScheme controlScheme;
		if (playerInput == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			bool flag = obj == null;
			bool flag2 = !flag;
			controlScheme = (ControlScheme)((flag2 ? 1 : 0) + 1);
		}
		else
		{
			string currentControlScheme = playerInput.currentControlScheme;
			ControlScheme controlScheme2 = ControlSchemeExtensions.ToControlScheme(currentControlScheme);
			controlScheme = controlScheme2;
		}
		CurrentControlScheme__BackingField = controlScheme;
		InputSettings settings = InputSystem.settings;
		settings.defaultDeadzoneMin = 0f;
		InputSettings settings2 = InputSystem.settings;
		settings2.defaultDeadzoneMax = 1f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		string value = default;
		if (!string.IsNullOrEmpty(value))
		{
			InputSystemActions inputSystemActions = inputActions;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			string json = default;
			InputActionRebindingExtensions.LoadBindingOverridesFromJson(inputSystemActions.asset__BackingField, json);
		}
	}

	private ControlScheme GetStartingScheme()
	{
		//IL_00cc: Expected I4, but got Obj
		if (playerInput == null)
		{
			if (steamService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				bool flag = obj == null;
				bool flag2 = !flag;
				return (ControlScheme)((flag2 ? 1 : 0) + 1);
			}
		}
		else if ((object)playerInput != null)
		{
			string currentControlScheme = playerInput.currentControlScheme;
			return ControlSchemeExtensions.ToControlScheme(currentControlScheme);
		}
		NullReferenceException ex = new NullReferenceException();
		return (ControlScheme)ex;
	}

	private static void SwitchOffBuiltInStickDeadzone()
	{
		InputSettings settings = InputSystem.settings;
		settings.defaultDeadzoneMin = 0f;
		InputSettings settings2 = InputSystem.settings;
		settings2.defaultDeadzoneMax = 1f;
	}

	private void Update()
	{
		//IL_0254: Expected I, but got Obj
		//IL_0264: Expected Obj, but got I
		//IL_027e: Expected VT, but got Obj
		//IL_00e6: Expected Obj, but got I
		//IL_00fd: Expected Obj, but got VT
		//IL_012b: Invalid comparison between Obj and F4
		//IL_03fc: Expected I, but got Obj
		//IL_040c: Expected Obj, but got I
		//IL_03ac: Expected I, but got Obj
		//IL_03bc: Expected Obj, but got I
		//IL_02fc: Expected I, but got Obj
		//IL_018f: Expected Obj, but got I
		//IL_0439: Expected Obj, but got I
		//IL_02d2: Expected I, but got Obj
		//IL_0312: Expected Obj, but got I
		//IL_03e9: Expected Obj, but got I
		//IL_0343: Expected Obj, but got I
		if (!isInitialized)
		{
			return;
		}
		Pointer__BackingField.Update();
		SwipeRecognizer swipeRecognizer = Swipe__BackingField;
		PointerTracker pointer = swipeRecognizer.pointer;
		if (pointer.IsPressed__BackingField && !pointer.PressStartedOverUI__BackingField)
		{
			if (!swipeRecognizer.performed)
			{
				InputConfig inputConfig = swipeRecognizer.config;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v281 @ rax_v8 (GameScripts.Services.InputService.Recognizers.PointerTracker)+1C]");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v281 @ rax_v8 (GameScripts.Services.InputService.Recognizers.PointerTracker)+1C]");
				object obj = num * 0;
				object obj2 = pointer.PointerDelta__BackingField * pointer.PointerDelta__BackingField;
				object obj3 = obj2 + obj;
				float num2 = inputConfig.SwipeMinDistance__BackingField * inputConfig.SwipeMinDistance__BackingField;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2))
				{
					Action<Vector2> onSwipe = swipeRecognizer.OnSwipe;
					swipeRecognizer.performed = true;
					if (swipeRecognizer.OnSwipe != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v281 @ rax_v8 (GameScripts.Services.InputService.Recognizers.PointerTracker)+1C]");
						obj3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AE7860");
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v292 @ rdi_v6 (System.Action`1<UnityEngine.Vector2>)+18] (should have been resolved before IL gen)");
					}
				}
			}
		}
		else
		{
			swipeRecognizer.performed = false;
		}
		Joystick__BackingField.Update();
		Drag__BackingField.Update();
		Pinch__BackingField.Update();
		GamepadTouchpad gamepadTouchpad = touchpad;
		gamepadTouchpad.IsTouched__BackingField = gamepadTouchpad.isFingerDown;
		gamepadTouchpad.WasTouchedThisFrame__BackingField = gamepadTouchpad.hasTouchStarted;
		gamepadTouchpad.Delta__BackingField = gamepadTouchpad.movement;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rcx_v9 (GameScripts.Services.InputService.Recognizers.GamepadTouchpad)+3C]");
		_ = 0;
		gamepadTouchpad.hasTouchStarted = false;
		nint num3 = (nint)typeof(Vector2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v418 @ rax_v17 (Il2CppClass<UnityEngine.Vector2>)+98]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v419 @ rax_v18+4]");
		_ = 0;
		gamepadTouchpad.movement = (Vector2)obj4;
		if (rebinding == null)
		{
			return;
		}
		KeyControl keyControl;
		if (rebindingScheme == ControlScheme.Gamepad)
		{
			nint num4 = (nint)typeof(Keyboard);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v453 @ rdx_v19 (Il2CppClass<UnityEngine.InputSystem.Keyboard>)+98]");
			object obj5 = 0;
			if (obj5 == null)
			{
				return;
			}
			nint num5 = (nint)typeof(Keyboard);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rdx_v20 (Il2CppClass<UnityEngine.InputSystem.Keyboard>)+98]");
			object obj6 = 0;
			keyControl = ((Keyboard)obj6).escapeKey;
		}
		else
		{
			nint num6 = (nint)typeof(Gamepad);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v454 @ rdx_v15 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+98]");
			object obj7 = 0;
			if (obj7 == null)
			{
				return;
			}
			nint num7 = (nint)typeof(Gamepad);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v108 @ rdx_v16 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+98]");
			object obj8 = 0;
			object obj9 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rcx_v18+1C0]");
			if (((ButtonControl)0).wasPressedThisFrame)
			{
				goto IL_036e;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18069B6A0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v30+1A8]");
			keyControl = (KeyControl)0;
		}
		if (keyControl.wasPressedThisFrame)
		{
			goto IL_036e;
		}
		return;
		IL_036e:
		if (rebinding != null)
		{
			rebinding.Cancel();
		}
	}

	private void CancelRebindingFromOtherDevice()
	{
		//IL_017a: Expected I, but got Obj
		//IL_018a: Expected Obj, but got I
		//IL_012a: Expected I, but got Obj
		//IL_013a: Expected Obj, but got I
		//IL_007e: Expected I, but got Obj
		//IL_01b7: Expected Obj, but got I
		//IL_0054: Expected I, but got Obj
		//IL_0094: Expected Obj, but got I
		//IL_0167: Expected Obj, but got I
		//IL_00c5: Expected Obj, but got I
		if (rebinding == null)
		{
			return;
		}
		KeyControl keyControl;
		if (rebindingScheme == ControlScheme.Gamepad)
		{
			nint num = (nint)typeof(Keyboard);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r8_v5 (Il2CppClass<UnityEngine.InputSystem.Keyboard>)+98]");
			object obj = 0;
			if (obj == null)
			{
				return;
			}
			nint num2 = (nint)typeof(Keyboard);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v197 @ r8_v6 (Il2CppClass<UnityEngine.InputSystem.Keyboard>)+98]");
			object obj2 = 0;
			keyControl = ((Keyboard)obj2).escapeKey;
		}
		else
		{
			nint num3 = (nint)typeof(Gamepad);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rdx_v7 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+98]");
			object obj3 = 0;
			if (obj3 == null)
			{
				return;
			}
			nint num4 = (nint)typeof(Gamepad);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ rdx_v8 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+98]");
			object obj4 = 0;
			object obj5 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ rcx_v10+1C0]");
			if (((ButtonControl)0).wasPressedThisFrame)
			{
				goto IL_00f0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18069B6A0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ rax_v13+1A8]");
			keyControl = (KeyControl)0;
		}
		if (keyControl.wasPressedThisFrame)
		{
			goto IL_00f0;
		}
		return;
		IL_00f0:
		if (rebinding != null)
		{
			rebinding.Cancel();
		}
	}

	private void EnsureInputActionsCreated()
	{
		if (inputActions == null)
		{
			InputSystemActions inputSystemActions = new InputSystemActions();
			inputActions = inputSystemActions;
		}
	}

	private void HandleControlsChanged(PlayerInput input)
	{
		//IL_0062: Expected Obj, but got I
		//IL_0072: Expected Obj, but got I
		//IL_0082: Expected Obj, but got I
		string currentControlScheme = input.currentControlScheme;
		ControlScheme controlScheme = ControlSchemeExtensions.ToControlScheme(currentControlScheme);
		Action<ControlScheme> onSchemeChanged = this.m_OnSchemeChanged;
		CurrentControlScheme__BackingField = controlScheme;
		if (this.m_OnSchemeChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v3 (System.Action`1<GameScripts.Services.InputService.ControlScheme>)+18]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v3 (System.Action`1<GameScripts.Services.InputService.ControlScheme>)+28]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v3 (System.Action`1<GameScripts.Services.InputService.ControlScheme>)+40]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v43 @ r9_v1 (should have been resolved before IL gen)");
		}
	}

	private void FollowActionDevice(object actionOrMap, InputActionChange change)
	{
		//IL_00d7: Expected I, but got Obj
		//IL_00df: Expected I, but got Obj
		//IL_00ef: Expected Obj, but got I
		//IL_039c: Expected I, but got Obj
		//IL_03a4: Expected I, but got Obj
		//IL_03b4: Expected Obj, but got I
		//IL_0428: Expected I, but got Obj
		//IL_0438: Expected Obj, but got I
		//IL_012b: Expected Obj, but got I
		//IL_03f0: Expected Obj, but got I
		//IL_0474: Expected Obj, but got I
		//IL_04f8: Expected I, but got Obj
		//IL_0500: Expected I, but got Obj
		//IL_0510: Expected Obj, but got I
		//IL_021e: Expected I, but got Obj
		//IL_022e: Expected Obj, but got I
		//IL_02c4: Expected Obj, but got I
		//IL_01e6: Expected Obj, but got I
		//IL_026a: Expected Obj, but got I
		//IL_031e: Expected Obj, but got I4
		//IL_0360: Expected I4, but got Obj
		//IL_02a0: Expected Obj, but got I4
		if (change != InputActionChange.ActionPerformed || actionOrMap == null)
		{
			return;
		}
		bool flag = (object)actionOrMap.GetType() != typeof(InputAction);
		object obj = null;
		if (!flag)
		{
			obj = actionOrMap;
		}
		if (obj == null)
		{
			return;
		}
		InputControl activeControl = ((InputAction)obj).activeControl;
		if (activeControl == null)
		{
			return;
		}
		InputControl activeControl2 = ((InputAction)obj).activeControl;
		InputDevice device = activeControl2.m_Device;
		if (activeControl2.m_Device == null)
		{
			return;
		}
		nint num = (nint)typeof(Gamepad);
		nint num2 = (nint)device;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v289 @ r8_v3 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v290 @ rax_v8 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v289 @ r8_v3 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
		object obj8;
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v290 @ rax_v8 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+A8]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v304 @ rax_v17+FFFFFFF8+v291 @ rcx_v6*8]");
			if (0 == (nint)typeof(Gamepad))
			{
				if (!IsMovedOnPurpose(activeControl2, (Gamepad)activeControl2.m_Device))
				{
					return;
				}
				drivingPad = (Gamepad)activeControl2.m_Device;
				CursorLockMode lockState = Cursor.lockState;
				if (lockState != CursorLockMode.Locked)
				{
					Cursor.visible = false;
				}
				nint num4 = (nint)typeof(DualShockGamepad);
				nint num5 = (nint)device;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v407 @ rdx_v12 (Il2CppClass<UnityEngine.InputSystem.DualShock.DualShockGamepad>)+128]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v408 @ r8_v6 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+128]");
				nint num6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v407 @ rdx_v12 (Il2CppClass<UnityEngine.InputSystem.DualShock.DualShockGamepad>)+128]");
				if (num6 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v408 @ r8_v6 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+A8]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v425 @ rax_v36+FFFFFFF8+v409 @ rax_v23*8]");
					if (0 == (nint)typeof(DualShockGamepad))
					{
						goto IL_0315;
					}
				}
				nint num7 = (nint)typeof(SwitchProController);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v448 @ rdx_v16 (Il2CppClass<UnityEngine.InputSystem.Switch.SwitchProController>)+128]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v408 @ r8_v6 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+128]");
				nint num8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v448 @ rdx_v16 (Il2CppClass<UnityEngine.InputSystem.Switch.SwitchProController>)+128]");
				if (num8 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v408 @ r8_v6 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+A8]");
					object obj7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v492 @ rax_v35+FFFFFFF8+v449 @ rax_v29*8]");
					if (0 == (nint)typeof(SwitchProController))
					{
						obj8 = 2;
						goto IL_053c;
					}
				}
				ReadOnlyArray<Gamepad> all = Gamepad.all;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v518 @ rax_v31 (UnityEngine.InputSystem.Utilities.ReadOnlyArray`1<UnityEngine.InputSystem.Gamepad>)+8]");
				object obj9 = (nint)0 >> 32;
				bool flag2 = (nint)obj9 != 1;
				obj8 = null;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj10 = default;
					bool flag3 = obj10 == null;
					obj8 = null;
					if (!flag3)
					{
						goto IL_0315;
					}
				}
				goto IL_053c;
			}
		}
		nint num9 = (nint)typeof(Keyboard);
		nint num10 = (nint)device;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v329 @ rdx_v6 (Il2CppClass<UnityEngine.InputSystem.Keyboard>)+128]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r8_v4 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+128]");
		nint num11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v329 @ rdx_v6 (Il2CppClass<UnityEngine.InputSystem.Keyboard>)+128]");
		if (num11 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r8_v4 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+A8]");
			object obj12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v344 @ rax_v16+FFFFFFF8+v330 @ rax_v10*8]");
			if (0 == (nint)typeof(Keyboard))
			{
				goto IL_04a1;
			}
		}
		nint num12 = (nint)typeof(Mouse);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rdx_v9 (Il2CppClass<UnityEngine.InputSystem.Mouse>)+128]");
		object obj13 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r8_v4 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+128]");
		nint num13 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rdx_v9 (Il2CppClass<UnityEngine.InputSystem.Mouse>)+128]");
		if (num13 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r8_v4 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+A8]");
			object obj14 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v15+FFFFFFF8+v83 @ rax_v14*8]");
			if (0 == (nint)typeof(Mouse))
			{
				goto IL_04a1;
			}
			return;
		}
		return;
		IL_04a1:
		FollowKeyboardAndMouse();
		return;
		IL_053c:
		if (CurrentControlScheme__BackingField != ControlScheme.Gamepad || (nint)obj8 != (nint)CurrentGamepadStyle__BackingField)
		{
			Action<ControlScheme> onSchemeChanged = this.m_OnSchemeChanged;
			CurrentControlScheme__BackingField = ControlScheme.Gamepad;
			CurrentGamepadStyle__BackingField = (GamepadStyle)obj8;
			if (this.m_OnSchemeChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v93 @ rcx_v20 (System.Action`1<GameScripts.Services.InputService.ControlScheme>)+18] (should have been resolved before IL gen)");
			}
		}
		return;
		IL_0315:
		obj8 = 1;
		goto IL_053c;
	}

	private void FollowPad(Gamepad gamepad)
	{
		//IL_019a: Expected Obj, but got I
		//IL_0057: Expected I, but got Obj
		//IL_005f: Expected I, but got Obj
		//IL_006f: Expected Obj, but got I
		//IL_00f4: Expected I, but got Obj
		//IL_0104: Expected Obj, but got I
		//IL_00ab: Expected Obj, but got I
		//IL_0140: Expected Obj, but got I
		drivingPad = gamepad;
		CursorLockMode lockState = Cursor.lockState;
		if (lockState != CursorLockMode.Locked)
		{
			Cursor.visible = false;
		}
		GamepadStyle gamepadStyle;
		if (gamepad != null)
		{
			nint num = (nint)typeof(DualShockGamepad);
			nint num2 = (nint)gamepad;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rdx_v9 (Il2CppClass<UnityEngine.InputSystem.DualShock.DualShockGamepad>)+128]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v7 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rdx_v9 (Il2CppClass<UnityEngine.InputSystem.DualShock.DualShockGamepad>)+128]");
			if (num3 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v7 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+A8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v23+FFFFFFF8+v64 @ rax_v18*8]");
				if (0 == (nint)typeof(DualShockGamepad))
				{
					gamepadStyle = GamepadStyle.PlayStation;
					goto IL_0285;
				}
			}
			nint num4 = (nint)typeof(SwitchProController);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdx_v10 (Il2CppClass<UnityEngine.InputSystem.Switch.SwitchProController>)+128]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v7 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdx_v10 (Il2CppClass<UnityEngine.InputSystem.Switch.SwitchProController>)+128]");
			if (num5 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v7 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+A8]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rax_v21+FFFFFFF8+v114 @ rax_v20*8]");
				if (0 == (nint)typeof(SwitchProController))
				{
					gamepadStyle = GamepadStyle.Nintendo;
					goto IL_0285;
				}
			}
		}
		ReadOnlyArray<Gamepad> all = Gamepad.all;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rax_v10 (UnityEngine.InputSystem.Utilities.ReadOnlyArray`1<UnityEngine.InputSystem.Gamepad>)+8]");
		object obj5 = (nint)0 >> 32;
		if ((nint)obj5 == 1)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj6 = default;
			if (obj6 != null)
			{
				gamepadStyle = GamepadStyle.PlayStation;
				goto IL_0285;
			}
		}
		gamepadStyle = GamepadStyle.Xbox;
		goto IL_0285;
		IL_0285:
		if (CurrentControlScheme__BackingField != ControlScheme.Gamepad || gamepadStyle != CurrentGamepadStyle__BackingField)
		{
			Action<ControlScheme> onSchemeChanged = this.m_OnSchemeChanged;
			CurrentControlScheme__BackingField = ControlScheme.Gamepad;
			CurrentGamepadStyle__BackingField = gamepadStyle;
			if (this.m_OnSchemeChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v251 @ rcx_v7 (System.Action`1<GameScripts.Services.InputService.ControlScheme>)+18] (should have been resolved before IL gen)");
			}
		}
	}

	private void FollowKeyboardAndMouse()
	{
		//IL_00ad: Expected Obj, but got I
		//IL_00bd: Expected Obj, but got I
		//IL_00cd: Expected Obj, but got I
		drivingPad = null;
		CursorLockMode lockState = Cursor.lockState;
		if (lockState != CursorLockMode.Locked)
		{
			Cursor.visible = true;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null && CurrentControlScheme__BackingField != ControlScheme.KeyboardMouse)
		{
			Action<ControlScheme> onSchemeChanged = this.m_OnSchemeChanged;
			CurrentControlScheme__BackingField = ControlScheme.KeyboardMouse;
			CurrentGamepadStyle__BackingField = CurrentGamepadStyle__BackingField;
			if (this.m_OnSchemeChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rcx_v7 (System.Action`1<GameScripts.Services.InputService.ControlScheme>)+18]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rcx_v7 (System.Action`1<GameScripts.Services.InputService.ControlScheme>)+28]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rcx_v7 (System.Action`1<GameScripts.Services.InputService.ControlScheme>)+40]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v113 @ rax_v9 (should have been resolved before IL gen)");
			}
		}
	}

	private void SwitchScheme(ControlScheme scheme, GamepadStyle style)
	{
		//IL_008c: Expected Obj, but got I
		//IL_009c: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I
		if (scheme != CurrentControlScheme__BackingField || style != CurrentGamepadStyle__BackingField)
		{
			CurrentControlScheme__BackingField = scheme;
			CurrentGamepadStyle__BackingField = style;
			Action<ControlScheme> onSchemeChanged = this.m_OnSchemeChanged;
			if (this.m_OnSchemeChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rcx_v2 (System.Action`1<GameScripts.Services.InputService.ControlScheme>)+18]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rcx_v2 (System.Action`1<GameScripts.Services.InputService.ControlScheme>)+28]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rcx_v2 (System.Action`1<GameScripts.Services.InputService.ControlScheme>)+40]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v56 @ rax_v1 (should have been resolved before IL gen)");
			}
		}
	}

	private void HandBackLostPad(InputDevice device, InputDeviceChange change)
	{
		//IL_0058: Expected Obj, but got I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		object obj = (object)device - (object)drivingPad;
		bool flag = obj == null;
		bool flag2 = !flag;
		if (device == drivingPad)
		{
			object obj2 = change - 1;
			bool flag3 = (nint)obj2 < 1;
			object obj3 = obj2 - 1;
			bool flag4 = obj3 == null;
			bool flag5 = !flag3;
			bool flag6 = !flag4;
			flag2 = flag6 & flag5;
		}
		if (!flag2)
		{
			FollowKeyboardAndMouse();
		}
	}

	private bool IsMovedOnPurpose(InputControl control, Gamepad gamepad)
	{
		//IL_0418: Expected I4, but got Obj
		//IL_0529: Expected Obj, but got VT
		//IL_03b7: Expected Obj, but got I4
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Expected Obj, but got Unknown
		//IL_0405: Expected Obj, but got I4
		//IL_03e5: Expected F8, but got I4
		//IL_04c2: Invalid comparison between I4 and F8
		//IL_04e1: Invalid comparison between F8 and I4
		//IL_0491: Expected Obj, but got VT
		//IL_00e3: Expected I, but got Obj
		//IL_00eb: Expected I, but got Obj
		//IL_00fb: Expected Obj, but got I
		//IL_029b: Expected Obj, but got I4
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected Obj, but got Unknown
		//IL_02ed: Expected Obj, but got I4
		//IL_0137: Expected Obj, but got I
		//IL_02c9: Expected Obj, but got I4
		//IL_02d2: Expected F8, but got I4
		if (gamepad != null)
		{
			bool flag = control == null;
			InputControl inputControl = control;
			if (!flag)
			{
				object obj2 = default;
				while (true)
				{
					double num;
					if (inputControl != gamepad.leftStick__BackingField)
					{
						if (inputControl == null)
						{
							break;
						}
						inputControl = inputControl.m_Parent;
						if (inputControl.m_Parent != null)
						{
							continue;
						}
						InputControl inputControl2 = control;
						while (inputControl2 != gamepad.rightStick__BackingField)
						{
							if (inputControl2 == null)
							{
								goto end_IL_0435;
							}
							inputControl2 = inputControl2.m_Parent;
							if (inputControl2.m_Parent != null)
							{
								continue;
							}
							goto IL_00d5;
						}
						if (gamepad.rightStick__BackingField == null)
						{
							break;
						}
						Vector2 vector = gamepad.rightStick__BackingField.ReadValue();
						object obj = obj2 * obj2;
						object obj3 = vector * vector;
						double d = (double)obj + (double)obj3;
						ISettingsService settingsService = this.settingsService;
						object obj4 = (object)this.settingsService ^ (object)this.settingsService;
						object obj5 = (object)this.settingsService & obj4;
						bool flag2 = (nint)obj5 < 0;
						bool flag3 = (nint)this.settingsService < 0;
						bool flag4 = this.settingsService == null;
						if (flag4)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
						bool flag5 = flag3 == flag2;
						object obj6 = !flag4;
						object obj7 = flag5 & obj6;
						if (obj7 == null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
							object obj8 = 37;
							num = 0.0;
						}
						else
						{
							num = Math.Sqrt(d);
							object obj8 = 37;
						}
					}
					else
					{
						if (gamepad.leftStick__BackingField == null)
						{
							break;
						}
						Vector2 vector2 = gamepad.leftStick__BackingField.ReadValue();
						object obj9 = obj2 * obj2;
						object obj10 = vector2 * vector2;
						double d = (double)obj9 + (double)obj10;
						ISettingsService settingsService = this.settingsService;
						object obj11 = (object)this.settingsService ^ (object)this.settingsService;
						object obj12 = (object)this.settingsService & obj11;
						bool flag6 = (nint)obj12 < 0;
						bool flag7 = (nint)this.settingsService < 0;
						bool flag8 = this.settingsService == null;
						if (flag8)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
						bool flag9 = flag7 == flag6;
						object obj13 = !flag8;
						object obj14 = flag9 & obj13;
						if (obj14 == null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
							num = 0.0;
						}
						else
						{
							num = Math.Sqrt(d);
						}
						object obj8 = 36;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm6,xmm0\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
					bool flag10 = 0.0 < num;
					double num2 = 0.0 - num;
					bool flag11 = num2 == 0.0;
					bool flag12 = !flag10;
					bool flag13 = !flag11;
					return flag13 & flag12;
					IL_00d5:
					nint num3 = (nint)typeof(ButtonControl);
					nint num4 = (nint)control;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v330 @ rdx_v7 (Il2CppClass<UnityEngine.InputSystem.Controls.ButtonControl>)+128]");
					object obj15 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ r8_v4 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+128]");
					nint num5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v330 @ rdx_v7 (Il2CppClass<UnityEngine.InputSystem.Controls.ButtonControl>)+128]");
					if (num5 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ r8_v4 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+A8]");
						object obj16 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v358 @ rax_v31+FFFFFFF8+v331 @ rax_v25*8]");
						if (0 == (nint)typeof(ButtonControl))
						{
							return ((ButtonControl)control).isPressed;
						}
					}
					float magnitude = control.magnitude;
					InputSettings settings = InputSystem.settings;
					if ((object)settings == null)
					{
						break;
					}
					bool flag14 = magnitude < settings.m_DefaultButtonPressPoint;
					return !flag14;
					continue;
					end_IL_0435:
					break;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private static bool IsPartOf(InputControl control, InputControl whole)
	{
		//IL_008b: Expected I4, but got Obj
		InputControl parent = default;
		if (parent != null)
		{
			do
			{
				if (parent.m_Parent != whole)
				{
					if (parent.m_Parent != null)
					{
						parent = parent.m_Parent;
						continue;
					}
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				return true;
			}
			while (parent.m_Parent != null);
		}
		return false;
	}

	private GamepadStyle GetStyle(Gamepad gamepad)
	{
		//IL_013d: Expected Obj, but got I
		//IL_0013: Expected I, but got Obj
		//IL_001b: Expected I, but got Obj
		//IL_002b: Expected Obj, but got I
		//IL_009f: Expected I, but got Obj
		//IL_00af: Expected Obj, but got I
		//IL_01bd: Expected I4, but got Obj
		//IL_0067: Expected Obj, but got I
		//IL_00eb: Expected Obj, but got I
		if (gamepad != null)
		{
			nint num = (nint)typeof(DualShockGamepad);
			nint num2 = (nint)gamepad;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rdx_v6 (Il2CppClass<UnityEngine.InputSystem.DualShock.DualShockGamepad>)+128]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r8_v5 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rdx_v6 (Il2CppClass<UnityEngine.InputSystem.DualShock.DualShockGamepad>)+128]");
			if (num3 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r8_v5 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+A8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rax_v17+FFFFFFF8+v46 @ rax_v12*8]");
				if (0 == (nint)typeof(DualShockGamepad))
				{
					goto IL_01a3;
				}
			}
			nint num4 = (nint)typeof(SwitchProController);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rdx_v7 (Il2CppClass<UnityEngine.InputSystem.Switch.SwitchProController>)+128]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r8_v5 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rdx_v7 (Il2CppClass<UnityEngine.InputSystem.Switch.SwitchProController>)+128]");
			if (num5 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r8_v5 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+A8]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rax_v15+FFFFFFF8+v63 @ rax_v14*8]");
				if (0 == (nint)typeof(SwitchProController))
				{
					return GamepadStyle.Nintendo;
				}
			}
		}
		ReadOnlyArray<Gamepad> all = Gamepad.all;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rax_v5 (UnityEngine.InputSystem.Utilities.ReadOnlyArray`1<UnityEngine.InputSystem.Gamepad>)+8]");
		object obj5 = (nint)0 >> 32;
		if ((nint)obj5 == 1)
		{
			if (steamService == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (GamepadStyle)ex;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj6 = default;
			if (obj6 != null)
			{
				goto IL_01a3;
			}
		}
		return GamepadStyle.Xbox;
		IL_01a3:
		return GamepadStyle.PlayStation;
	}

	private static bool IsFromGamepad(InputAction action)
	{
		//IL_0123: Expected I4, but got Obj
		//IL_006c: Expected I, but got Obj
		//IL_0074: Expected I, but got Obj
		//IL_0084: Expected Obj, but got I
		//IL_00c0: Expected Obj, but got I
		//IL_00e5: Expected Obj, but got I4
		InputControl activeControl;
		InputDevice inputDevice;
		if (action != null)
		{
			activeControl = action.activeControl;
			if (activeControl != null)
			{
				InputDevice device = activeControl.m_Device;
				if (activeControl.m_Device != null)
				{
					nint num = (nint)typeof(Gamepad);
					nint num2 = (nint)device;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r9_v1 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
					object obj = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r10_v1 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+128]");
					nint num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r9_v1 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+128]");
					if (num3 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r10_v1 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+A8]");
						object obj2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v136 @ rax_v10+FFFFFFF8+v123 @ rax_v5*8]");
						bool flag = 0 == (nint)typeof(Gamepad);
						inputDevice = (InputDevice)1;
						if (flag)
						{
							goto IL_0140;
						}
					}
					inputDevice = null;
					goto IL_0140;
				}
			}
			return true;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0140:
		bool flag2 = inputDevice == null;
		InputDevice inputDevice2 = null;
		if (!flag2)
		{
			inputDevice2 = activeControl.m_Device;
		}
		bool flag3 = inputDevice2 == null;
		return !flag3;
	}

	private Vector2 ShapeStick(Vector2 stick, float deadzone, float curve)
	{
		//IL_019c: Expected I, but got Obj
		//IL_01b6: Expected Obj, but got VT
		//IL_0068: Invalid comparison between F4 and I4
		//IL_018e: Expected VT, but got Obj
		//IL_0120: Invalid comparison between I4 and F4
		//IL_012f: Expected F4, but got I4
		//IL_00df: Expected F4, but got I4
		nint num = (nint)typeof(Math);
		object obj2 = default;
		object obj = obj2 * obj2;
		object obj3 = stick * stick;
		double d = (double)obj + (double)obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rcx_v2 (Il2CppClass<System.Math>)+DC]");
		if ((nint)0 <= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
		}
		else
		{
			double num2 = Math.Sqrt(d);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm6,xmm0\"");
		Vector2 result = default;
		if (deadzone < 0f)
		{
			InputConfig inputConfig = config;
			if ((object)config != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001806A69FDh\"");
				if (deadzone == inputConfig.StickOuterDeadzone__BackingField)
				{
					float num3 = 0f;
				}
				else
				{
					float num4 = inputConfig.StickOuterDeadzone__BackingField - deadzone;
					float num5 = 0f - deadzone;
					float num6 = num5 / num4;
					bool flag = 0f > num6;
					float num3 = 0f;
					if (!flag)
					{
						bool flag2 = !(1f > num6);
						num3 = 1f;
						if (!flag2)
						{
							num3 = num6;
						}
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector2)ex;
		}
		return result;
	}

	public unsafe string GetBindingPath(Guid actionId, string compositePart, int slot, ControlScheme scheme)
	{
		//IL_00f3: Expected VT, but got Ref
		//IL_00bd: Expected I, but got Obj
		//IL_00cd: Expected Obj, but got I
		//IL_0044: Expected Obj, but got Ref
		//IL_0092: Expected I, but got Obj
		//IL_00a2: Expected Obj, but got I
		int num = default;
		InputAction inputAction = FindAction((Guid)(&num));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392981D]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		object obj = default;
		bool flag = (nint)obj != 2;
		string text = "Keyboard&Mouse";
		if (!flag)
		{
			text = "Gamepad";
		}
		int num2 = FindBindingIndex(inputAction, compositePart, slot, text);
		string text2;
		if (num2 >= 0)
		{
			if (inputAction == null)
			{
				return (string)(object)new NullReferenceException();
			}
			ReadOnlyArray<InputBinding> bindings = ((InputAction)(&num)).bindings;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180F09DA0");
			InputBinding inputBinding = default;
			text2 = inputBinding.effectivePath;
			if (text2 == null)
			{
				nint num3 = (nint)typeof(string);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ rax_v14 (Il2CppClass<System.String>)+98]");
				object obj2 = 0;
				text2 = (string)obj2;
			}
		}
		else
		{
			nint num4 = (nint)typeof(string);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rax_v7 (Il2CppClass<System.String>)+98]");
			object obj3 = 0;
			text2 = (string)obj3;
		}
		return text2;
	}

	public unsafe string GetFirstBindingPath(Guid actionId)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0258: Expected VT, but got Ref
		//IL_0292: Expected VT, but got I4
		//IL_029b: Expected Obj, but got I4
		//IL_02a4: Expected Obj, but got I4
		//IL_02c0: Expected Obj, but got Ref
		//IL_02e5: Expected Obj, but got VT
		//IL_021f: Expected I, but got Obj
		//IL_022f: Expected Obj, but got I
		//IL_001b: Expected Obj, but got Ref
		//IL_0036: Expected Obj, but got Ref
		//IL_0054: Expected VT, but got Ref
		//IL_009d: Expected Obj, but got I
		//IL_00a6: Expected Ref, but got VT
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		//IL_00f3: Expected Obj, but got I
		//IL_011e: Expected Obj, but got Ref
		//IL_0139: Expected Obj, but got Ref
		//IL_018c: Expected VT, but got Obj
		//IL_01c3: Expected Obj, but got Ref
		//IL_01de: Expected Obj, but got Ref
		object obj2 = default;
		object obj = (object)(&obj2);
		Guid actionId2 = (Guid)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 112));
		_ = 0;
		_ = actionId._a;
		InputAction inputAction = FindAction(actionId2);
		bool flag = inputAction == null;
		InputBinding inputBinding = (InputBinding)0;
		object obj3 = 0;
		object obj4 = 0;
		if (!flag)
		{
			object obj8 = default;
			while (true)
			{
				InputAction inputAction2 = (InputAction)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 112));
				ReadOnlyArray<InputBinding> bindings = inputAction2.bindings;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
				object obj5 = bindings >> 32;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
				{
					break;
				}
				InputAction inputAction3 = (InputAction)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 16));
				ReadOnlyArray<InputBinding> bindings2 = inputAction3.bindings;
				object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180F09DA0");
				InputBinding inputBinding2 = (InputBinding)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 80));
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v13+10]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v13+20]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v13+30]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v13+40]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v13+50]");
				obj = 0;
				if (!((InputBinding*)inputBinding2)->isComposite)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-28]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-28]");
						if (((string)0).Contains("Keyboard&Mouse"))
						{
							InputAction inputAction4 = (InputAction)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 96));
							ReadOnlyArray<InputBinding> bindings3 = inputAction4.bindings;
							object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180F09DA0");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v302 @ rax_v18+50]");
							_ = 0;
							string effectivePath = inputBinding.effectivePath;
							bool flag2 = string.IsNullOrEmpty(effectivePath);
							bool flag3 = !flag2;
							inputBinding = (InputBinding)obj8;
							if (flag3)
							{
								InputAction inputAction5 = (InputAction)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 96));
								ReadOnlyArray<InputBinding> bindings4 = inputAction5.bindings;
								object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180F09DA0");
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ rax_v22+50]");
								_ = 0;
								return inputBinding.effectivePath;
							}
						}
					}
				}
				obj4++;
				obj3 = obj4;
			}
			nint num = (nint)typeof(string);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v203 @ rax_v8 (Il2CppClass<System.String>)+98]");
			return (string)0;
		}
		return (string)(object)new NullReferenceException();
	}

	public unsafe string GetGamepadBindingPath(Guid actionId)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0265: Expected VT, but got Ref
		//IL_029f: Expected VT, but got I4
		//IL_02a8: Expected Obj, but got I4
		//IL_02b1: Expected Obj, but got I4
		//IL_02cd: Expected Obj, but got Ref
		//IL_02f2: Expected Obj, but got VT
		//IL_022c: Expected I, but got Obj
		//IL_023c: Expected Obj, but got I
		//IL_001b: Expected Obj, but got Ref
		//IL_0036: Expected Obj, but got Ref
		//IL_0054: Expected VT, but got Ref
		//IL_009d: Expected Obj, but got I
		//IL_00a6: Expected Ref, but got VT
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		//IL_00f3: Expected Obj, but got I
		//IL_011e: Expected Obj, but got Ref
		//IL_0139: Expected Obj, but got Ref
		//IL_018c: Expected VT, but got Obj
		//IL_01c3: Expected Obj, but got Ref
		//IL_01de: Expected Obj, but got Ref
		object obj2 = default;
		object obj = (object)(&obj2);
		Guid actionId2 = (Guid)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 112));
		_ = 0;
		_ = actionId._a;
		InputAction inputAction = FindAction(actionId2);
		bool flag = inputAction == null;
		InputBinding inputBinding = (InputBinding)0;
		object obj3 = 0;
		object obj4 = 0;
		if (!flag)
		{
			object obj8 = default;
			while (true)
			{
				InputAction inputAction2 = (InputAction)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 112));
				ReadOnlyArray<InputBinding> bindings = inputAction2.bindings;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
				object obj5 = bindings >> 32;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
				{
					break;
				}
				InputAction inputAction3 = (InputAction)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 16));
				ReadOnlyArray<InputBinding> bindings2 = inputAction3.bindings;
				object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180F09DA0");
				InputBinding inputBinding2 = (InputBinding)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 80));
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v13+10]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v13+20]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v13+30]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v13+40]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v13+50]");
				obj = 0;
				if (!((InputBinding*)inputBinding2)->isComposite)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-28]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-28]");
						if (((string)0).Contains("Gamepad"))
						{
							InputAction inputAction4 = (InputAction)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 96));
							ReadOnlyArray<InputBinding> bindings3 = inputAction4.bindings;
							object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180F09DA0");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v302 @ rax_v18+50]");
							_ = 0;
							string effectivePath = inputBinding.effectivePath;
							bool flag2 = string.IsNullOrEmpty(effectivePath);
							bool flag3 = !flag2;
							inputBinding = (InputBinding)obj8;
							if (flag3)
							{
								InputAction inputAction5 = (InputAction)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 96));
								ReadOnlyArray<InputBinding> bindings4 = inputAction5.bindings;
								object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180F09DA0");
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ rax_v22+50]");
								_ = 0;
								string effectivePath2 = inputBinding.effectivePath;
								return ToGamepadControlPath(effectivePath2);
							}
						}
					}
				}
				obj4++;
				obj3 = obj4;
			}
			nint num = (nint)typeof(string);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v203 @ rax_v8 (Il2CppClass<System.String>)+98]");
			return (string)0;
		}
		return (string)(object)new NullReferenceException();
	}

	private static string ToGamepadControlPath(string path)
	{
		//IL_0161: Expected I, but got Obj
		//IL_0171: Expected Obj, but got I
		//IL_0071: Expected I, but got Obj
		//IL_019e: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929817]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		if (path != null)
		{
			if (path.Contains('{'))
			{
				nint num = (nint)typeof(Gamepad);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v129 @ rdx_v4 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+98]");
				object obj = 0;
				if (obj != null)
				{
					nint num2 = (nint)typeof(Gamepad);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ rdx_v5 (Il2CppClass<UnityEngine.InputSystem.Gamepad>)+98]");
					object control = 0;
					InputControl inputControl = InputControlPath.TryFindControl((InputControl)control, path);
					if (inputControl != null)
					{
						string path2 = inputControl.path;
						if (inputControl.m_Device != null)
						{
							string path3 = inputControl.m_Device.path;
							if (path3 != null && path2 != null)
							{
								string text = path2.Substring(path3._stringLength);
								return "<Gamepad>" + text;
							}
						}
						goto IL_0128;
					}
				}
			}
			return path;
		}
		goto IL_0128;
		IL_0128:
		return (string)(object)new NullReferenceException();
	}

	public unsafe bool IsRebound(Guid actionId)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0198: Expected VT, but got Ref
		//IL_01b4: Expected Obj, but got I4
		//IL_01bd: Expected Obj, but got I4
		//IL_018d: Expected I4, but got Obj
		//IL_01d4: Expected Obj, but got Ref
		//IL_01f0: Expected Obj, but got VT
		//IL_001b: Expected Obj, but got Ref
		//IL_0036: Expected Obj, but got Ref
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected Obj, but got Unknown
		//IL_0092: Expected VT, but got Obj
		//IL_00c5: Expected VT, but got Obj
		//IL_00e1: Expected Obj, but got Ref
		//IL_00fc: Expected Obj, but got Ref
		//IL_013a: Expected VT, but got Obj
		object obj2 = default;
		object obj = (object)(&obj2);
		int num = default;
		InputAction inputAction = FindAction((Guid)(&num));
		bool flag = inputAction == null;
		object obj3 = 0;
		object obj4 = 0;
		if (flag)
		{
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		InputBinding inputBinding = default;
		string text = default;
		object obj7 = default;
		object obj9 = default;
		while (true)
		{
			ReadOnlyArray<InputBinding> bindings = ((InputAction)(&num)).bindings;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
			object obj5 = bindings >> 32;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
			{
				break;
			}
			InputAction inputAction2 = (InputAction)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 96));
			ReadOnlyArray<InputBinding> bindings2 = inputAction2.bindings;
			object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 64));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180F09DA0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v205 @ rax_v10+40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v205 @ rax_v10+50]");
			_ = 0;
			if (!inputBinding.isComposite)
			{
				bool flag2 = text == null;
				inputBinding = (InputBinding)obj7;
				if (!flag2)
				{
					bool flag3 = text.Contains("Keyboard&Mouse");
					bool flag4 = !flag3;
					inputBinding = (InputBinding)obj7;
					if (!flag4)
					{
						InputAction inputAction3 = (InputAction)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 80));
						ReadOnlyArray<InputBinding> bindings3 = inputAction3.bindings;
						object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 64));
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180F09DA0");
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v287 @ rax_v15+50]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v287 @ rax_v15+40]");
						bool flag5 = (nint)0 != 0;
						inputBinding = (InputBinding)obj9;
						if (flag5)
						{
							return true;
						}
					}
				}
			}
			obj4++;
			obj3 = obj4;
		}
		return false;
	}

	public unsafe void StartRebinding(Guid actionId, string compositePart, int slot, ControlScheme scheme, Action onFinished)
	{
		//IL_005a: Expected VT, but got Ref
		_003C_003Ec__DisplayClass130_0 CS_0024_003C_003E8__locals25 = new _003C_003Ec__DisplayClass130_0();
		CS_0024_003C_003E8__locals25._003C_003E4__this = this;
		Action onFinished2 = default;
		CS_0024_003C_003E8__locals25.onFinished = onFinished2;
		if (rebinding != null)
		{
			rebinding.Cancel();
		}
		object obj = default;
		InputAction action = FindAction((Guid)(&obj));
		CS_0024_003C_003E8__locals25.action = action;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392981D]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		ControlScheme controlScheme = default;
		bool flag = controlScheme != ControlScheme.Gamepad;
		string text = "Keyboard&Mouse";
		if (!flag)
		{
			text = "Gamepad";
		}
		CS_0024_003C_003E8__locals25.group = text;
		int bindingIndex = FindBindingIndex(CS_0024_003C_003E8__locals25.action, compositePart, slot, CS_0024_003C_003E8__locals25.group);
		CS_0024_003C_003E8__locals25.bindingIndex = bindingIndex;
		InputActionMap actionMap = CS_0024_003C_003E8__locals25.action.actionMap;
		bool wasMapEnabled = actionMap.enabled;
		CS_0024_003C_003E8__locals25.wasMapEnabled = wasMapEnabled;
		InputActionMap actionMap2 = CS_0024_003C_003E8__locals25.action.actionMap;
		actionMap2.Disable();
		InputSystemActions inputSystemActions = inputActions;
		inputSystemActions.m_Gameplay.Disable();
		rebindingScheme = controlScheme;
		InputActionRebindingExtensions.RebindingOperation rebindingOperation = InputActionRebindingExtensions.PerformInteractiveRebinding(CS_0024_003C_003E8__locals25.action, CS_0024_003C_003E8__locals25.bindingIndex);
		rebinding = rebindingOperation;
		InputActionRebindingExtensions.RebindingOperation rebindingOperation6;
		string binding;
		if (controlScheme != ControlScheme.Gamepad)
		{
			InputActionRebindingExtensions.RebindingOperation rebindingOperation2 = rebinding.WithControlsHavingToMatchPath("<Keyboard>");
			InputActionRebindingExtensions.RebindingOperation rebindingOperation3 = rebindingOperation2.WithControlsHavingToMatchPath("<Mouse>");
			InputActionRebindingExtensions.RebindingOperation rebindingOperation4 = rebindingOperation3.WithControlsExcluding("<Mouse>/position");
			InputActionRebindingExtensions.RebindingOperation rebindingOperation5 = rebindingOperation4.WithControlsExcluding("<Mouse>/delta");
			rebindingOperation6 = rebindingOperation5.WithControlsExcluding("<Mouse>/scroll");
			binding = "<Keyboard>/escape";
		}
		else
		{
			InputActionRebindingExtensions.RebindingOperation rebindingOperation7 = rebinding.WithControlsHavingToMatchPath("<Gamepad>");
			InputActionRebindingExtensions.RebindingOperation rebindingOperation8 = rebindingOperation7.WithExpectedControlType("Button");
			InputActionRebindingExtensions.RebindingOperation rebindingOperation9 = rebindingOperation8.WithControlsExcluding("<Gamepad>/leftStick/*");
			InputActionRebindingExtensions.RebindingOperation rebindingOperation10 = rebindingOperation9.WithControlsExcluding("<Gamepad>/rightStick/*");
			rebindingOperation6 = rebindingOperation10.WithControlsExcluding("<Gamepad>/start");
			binding = "<Gamepad>/start";
		}
		InputActionRebindingExtensions.RebindingOperation rebindingOperation11 = rebindingOperation6.WithCancelingThrough(binding);
		InputActionRebindingExtensions.RebindingOperation rebindingOperation12 = rebinding.OnMatchWaitForAnother(0.1f);
		Action<InputActionRebindingExtensions.RebindingOperation> callback = (InputActionRebindingExtensions.RebindingOperation _) =>
		{
			InputService inputService = CS_0024_003C_003E8__locals25._003C_003E4__this;
			Action onFinished3 = CS_0024_003C_003E8__locals25.onFinished;
			inputService.rebinding.Dispose();
			inputService.rebinding = null;
			inputService.UnbindElsewhere(CS_0024_003C_003E8__locals25.action, CS_0024_003C_003E8__locals25.bindingIndex, CS_0024_003C_003E8__locals25.group);
			if (~(CS_0024_003C_003E8__locals25.wasMapEnabled ? 1u : 0u) == 0)
			{
				InputActionMap actionMap3 = CS_0024_003C_003E8__locals25.action.actionMap;
				actionMap3.Enable();
			}
			InputSystemActions inputSystemActions2 = inputService.inputActions;
			inputSystemActions2.m_Gameplay.Enable();
			inputService.SaveBindings();
			Action onBindingsChanged = inputService.m_OnBindingsChanged;
			if (inputService.m_OnBindingsChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v207.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			if (CS_0024_003C_003E8__locals25.onFinished != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v18.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		};
		InputActionRebindingExtensions.RebindingOperation rebindingOperation13 = rebindingOperation12.OnComplete(callback);
		Action<InputActionRebindingExtensions.RebindingOperation> callback2 = (InputActionRebindingExtensions.RebindingOperation _) =>
		{
			InputService inputService = CS_0024_003C_003E8__locals25._003C_003E4__this;
			Action onFinished3 = CS_0024_003C_003E8__locals25.onFinished;
			inputService.rebinding.Dispose();
			inputService.rebinding = null;
			if (~(CS_0024_003C_003E8__locals25.wasMapEnabled ? 1u : 0u) == 0)
			{
				InputActionMap actionMap3 = CS_0024_003C_003E8__locals25.action.actionMap;
				actionMap3.Enable();
			}
			InputSystemActions inputSystemActions2 = inputService.inputActions;
			inputSystemActions2.m_Gameplay.Enable();
			inputService.SaveBindings();
			Action onBindingsChanged = inputService.m_OnBindingsChanged;
			if (inputService.m_OnBindingsChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v184.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			if (CS_0024_003C_003E8__locals25.onFinished != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v12.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		};
		InputActionRebindingExtensions.RebindingOperation rebindingOperation14 = rebindingOperation13.OnCancel(callback2);
		InputActionRebindingExtensions.RebindingOperation rebindingOperation15 = rebindingOperation14.Start();
	}

	public void CancelRebinding()
	{
		if (rebinding != null)
		{
			rebinding.Cancel();
		}
	}

	private unsafe InputAction FindAction(Guid actionId)
	{
		//IL_005e: Expected VT, but got Ref
		//IL_008d: Expected VT, but got I4
		InputSystemActions inputSystemActions = inputActions;
		if (inputActions != null && (object)inputSystemActions.asset__BackingField != null)
		{
			int num = default;
			InputAction inputAction = inputSystemActions.asset__BackingField.FindAction((Guid)(&num));
			if (inputAction != null)
			{
				return inputAction;
			}
			object arg = (Guid)num;
			string message = $"No input action with id {arg}.";
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
			ArgumentException ex = new ArgumentException(message);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
			throw ex;
		}
		return (InputAction)(object)new NullReferenceException();
	}

	public unsafe void ResetBindings(ControlScheme scheme)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_006d: Expected Obj, but got I4
		//IL_0076: Expected Obj, but got I4
		//IL_007f: Expected Obj, but got I4
		//IL_009b: Expected Obj, but got Ref
		//IL_00a7: Expected Obj, but got VT
		//IL_00bf: Expected Obj, but got VT
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected Obj, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected Obj, but got Unknown
		//IL_00e7: Expected Obj, but got Ref
		//IL_0188: Expected VT, but got Obj
		if (rebinding != null)
		{
			rebinding.Cancel();
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392981D]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		bool flag = scheme != ControlScheme.Gamepad;
		string value = "Keyboard&Mouse";
		if (!flag)
		{
			value = "Gamepad";
		}
		InputAction[] rebindableActions = RebindableActions;
		object obj = rebindableActions + 32;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		object obj5 = default;
		object obj7 = default;
		InputBinding inputBinding = default;
		string text = default;
		object obj8 = default;
		while ((nint)obj4 < rebindableActions.Length)
		{
			int num = 0;
			while (true)
			{
				ReadOnlyArray<InputBinding> bindings = ((InputAction)(&obj5)).bindings;
				obj2 = bindings;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
				object obj6 = bindings >> 32;
				if (num >= (nint)obj6)
				{
					break;
				}
				ReadOnlyArray<InputBinding> bindings2 = ((InputAction)(&obj7)).bindings;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180F09DA0");
				if (!inputBinding.isComposite && text != null && text.Contains(value))
				{
					InputActionRebindingExtensions.RemoveBindingOverride((InputAction)obj, num);
				}
				num++;
				inputBinding = (InputBinding)obj8;
			}
			obj3++;
			obj += 8;
			obj4 = obj3;
		}
		SaveBindings();
		Action onBindingsChanged = this.m_OnBindingsChanged;
		if (this.m_OnBindingsChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v339.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private void FinishRebinding(InputAction action, int bindingIndex, string group, bool wasMapEnabled, bool isBound, Action onFinished)
	{
		rebinding.Dispose();
		rebinding = null;
		object obj = default;
		if (obj != null)
		{
			int reboundIndex = default;
			string text = default;
			UnbindElsewhere(action, reboundIndex, text);
		}
		object obj2 = default;
		if (obj2 != null)
		{
			InputActionMap actionMap = action.actionMap;
			actionMap.Enable();
		}
		InputSystemActions inputSystemActions = inputActions;
		inputSystemActions.m_Gameplay.Enable();
		SaveBindings();
		Action onBindingsChanged = this.m_OnBindingsChanged;
		if (this.m_OnBindingsChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v206.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		object obj3 = default;
		if (obj3 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v226 @ stack_38+18] (should have been resolved before IL gen)");
		}
	}

	private unsafe void UnbindElsewhere(InputAction reboundAction, int reboundIndex, string group)
	{
		//IL_0008: Expected VT, but got Ref
		//IL_001b: Expected Obj, but got Ref
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_007d: Expected Obj, but got I4
		//IL_0087: Expected Obj, but got I4
		//IL_00a8: Expected Obj, but got Ref
		//IL_00cd: Expected Obj, but got VT
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Expected Obj, but got Unknown
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Expected Obj, but got Unknown
		//IL_014b: Expected Obj, but got Ref
		//IL_0166: Expected Obj, but got Ref
		//IL_0121: Expected Obj, but got I4
		//IL_01d3: Expected native int or pointer, but got VT
		//IL_01ed: Expected Obj, but got I
		//IL_01e8: Expected native int or pointer, but got VT
		//IL_0202: Expected Obj, but got I
		//IL_01fd: Expected native int or pointer, but got VT
		//IL_0217: Expected Obj, but got I
		//IL_0212: Expected native int or pointer, but got VT
		//IL_022c: Expected Obj, but got I
		//IL_0227: Expected native int or pointer, but got VT
		//IL_0241: Expected Obj, but got I
		//IL_023c: Expected native int or pointer, but got VT
		//IL_029a: Expected Obj, but got I
		//IL_02c6: Expected VT, but got Ref
		//IL_02cf: Expected Ref, but got VT
		//IL_02ed: Expected Obj, but got I
		//IL_031e: Expected I, but got Obj
		//IL_032e: Expected Obj, but got I
		InputBinding inputBinding2 = default;
		InputBinding inputBinding = (InputBinding)(&inputBinding2);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		InputAction inputAction = (InputAction)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref inputBinding2, 16));
		ReadOnlyArray<InputBinding> bindings = inputAction.bindings;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180F09DA0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ rax_v6+50]");
		_ = 0;
		InputBinding inputBinding3 = default;
		string effectivePath = inputBinding3.effectivePath;
		InputAction[] rebindableActions = RebindableActions;
		object obj = rebindableActions + 32;
		object obj2 = 0;
		object obj3 = 0;
		object obj7 = default;
		while ((nint)obj3 < rebindableActions.Length)
		{
			int num = 0;
			while (true)
			{
				InputAction inputAction2 = (InputAction)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref inputBinding2, 16));
				ReadOnlyArray<InputBinding> bindings2 = inputAction2.bindings;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
				object obj4 = bindings2 >> 32;
				if (num >= (nint)obj4)
				{
					break;
				}
				bool flag = obj != reboundAction;
				bool flag2 = false;
				if (!flag)
				{
					object obj5 = num - reboundIndex;
					bool flag3 = obj5 == null;
					flag2 = flag3;
				}
				InputAction inputAction3 = (InputAction)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref inputBinding2, 96));
				ReadOnlyArray<InputBinding> bindings3 = inputAction3.bindings;
				object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref inputBinding2, 112));
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180F09DA0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ rax_v17+10]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ rax_v17+20]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ rax_v17+30]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ rax_v17+40]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ rax_v17+50]");
				_ = 0;
				if (!flag2)
				{
					System.Runtime.CompilerServices.Unsafe.Write(&((InputBinding*)(nint)inputBinding)->m_Name, obj7);
					InputBinding inputBinding4 = inputBinding;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ rax_v17+10]");
					System.Runtime.CompilerServices.Unsafe.Write(&((InputBinding*)(nint)inputBinding4)->m_Path, (string)0);
					InputBinding inputBinding5 = inputBinding;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ rax_v17+20]");
					System.Runtime.CompilerServices.Unsafe.Write(&((InputBinding*)(nint)inputBinding5)->m_Processors, (string)0);
					InputBinding inputBinding6 = inputBinding;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ rax_v17+30]");
					System.Runtime.CompilerServices.Unsafe.Write(&((InputBinding*)(nint)inputBinding6)->m_Action, (string)0);
					InputBinding inputBinding7 = inputBinding;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ rax_v17+40]");
					System.Runtime.CompilerServices.Unsafe.Write(&((InputBinding*)(nint)inputBinding7)->m_OverridePath, (string)0);
					InputBinding inputBinding8 = inputBinding;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ rax_v17+50]");
					System.Runtime.CompilerServices.Unsafe.Write(&((InputBinding*)(nint)inputBinding8)->m_OverrideProcessors, (string)0);
					if (!inputBinding2.isComposite && inputBinding.m_Groups != null)
					{
						string groups = inputBinding.m_Groups;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1 (UnityEngine.InputSystem.InputBinding)+128]");
						if (groups.Contains((string)0))
						{
							InputBinding inputBinding9 = (InputBinding)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref inputBinding2, 112));
							string effectivePath2 = ((InputBinding*)inputBinding9)->effectivePath;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1 (UnityEngine.InputSystem.InputBinding)+118]");
							if (string.Equals(effectivePath2, (string)0, StringComparison.OrdinalIgnoreCase))
							{
								nint num2 = (nint)typeof(string);
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v477 @ rax_v23 (Il2CppClass<System.String>)+98]");
								object path = 0;
								InputActionRebindingExtensions.ApplyBindingOverride((InputAction)obj, num, (string)path);
							}
						}
					}
				}
				num++;
			}
			obj2++;
			obj += 8;
			obj3 = obj2;
		}
	}

	private unsafe static int FindBindingIndex(InputAction action, string compositePart, int slot, string group)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_01eb: Expected I4, but got Obj
		//IL_024b: Expected Obj, but got Ref
		//IL_0270: Expected Obj, but got VT
		//IL_01d8: Expected I4, but got I8
		//IL_0016: Expected Obj, but got Ref
		//IL_0028: Expected Obj, but got Ref
		//IL_0045: Expected VT, but got Ref
		//IL_00a1: Expected Ref, but got VT
		//IL_00ed: Expected Obj, but got I
		//IL_014b: Expected Obj, but got I4
		object obj = default;
		InputAction inputAction = (InputAction)(&obj);
		_ = 0;
		bool flag = action == null;
		int num = 0;
		int num2 = 0;
		if (flag)
		{
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
		InputBinding inputBinding2 = default;
		object obj4 = default;
		while (true)
		{
			InputAction inputAction2 = (InputAction)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj, 16));
			ReadOnlyArray<InputBinding> bindings = inputAction2.bindings;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
			object obj2 = bindings >> 32;
			if (num >= (nint)obj2)
			{
				break;
			}
			ReadOnlyArray<InputBinding> bindings2 = ((InputAction)(&obj)).bindings;
			object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj, 112));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180F09DA0");
			InputBinding inputBinding = (InputBinding)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj, 112));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v10+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v10+20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v10+30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v10+40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v10+50]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v10+50]");
			_ = 0;
			if (!((InputBinding*)inputBinding)->isComposite)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1 (UnityEngine.InputSystem.InputAction)-48]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rbp_v1 (UnityEngine.InputSystem.InputAction)-48]");
					if (((string)0).Contains(group))
					{
						if (string.IsNullOrEmpty(compositePart))
						{
							bool isPartOfComposite = inputBinding2.isPartOfComposite;
							obj4 = (isPartOfComposite ? 1 : 0) ^ 1;
						}
						else
						{
							if (!inputBinding2.isPartOfComposite)
							{
								goto IL_01a3;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
						}
						if (obj4 != null && 0 == slot)
						{
							return num2;
						}
					}
				}
			}
			goto IL_01a3;
			IL_01a3:
			num2++;
			num = num2;
		}
		return -1;
	}

	private unsafe static bool IsInGroup(InputBinding binding, string group)
	{
		//IL_0009: Expected Ref, but got VT
		if (!((InputBinding*)binding)->isComposite && binding.m_Groups != null)
		{
			return binding.m_Groups.Contains(group);
		}
		return false;
	}

	private static string GetGroup(ControlScheme scheme)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392981D]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		bool flag = scheme != ControlScheme.Gamepad;
		string result = "Keyboard&Mouse";
		if (!flag)
		{
			result = "Gamepad";
		}
		return result;
	}

	private void LoadBindings()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		string value = default;
		if (!string.IsNullOrEmpty(value))
		{
			InputSystemActions inputSystemActions = inputActions;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			string json = default;
			InputActionRebindingExtensions.LoadBindingOverridesFromJson(inputSystemActions.asset__BackingField, json);
		}
	}

	private void SaveBindings()
	{
		//IL_0024: Expected I, but got Obj
		//IL_00c3: Expected Obj, but got I
		//IL_005c: Expected Obj, but got I
		//IL_0065: Expected Obj, but got I4
		//IL_00f0: Expected Obj, but got I
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		InputSystemActions inputSystemActions = inputActions;
		ISettingsService settingsService = this.settingsService;
		string text = InputActionRebindingExtensions.SaveBindingOverridesAsJson(inputSystemActions.asset__BackingField);
		nint num = (nint)settingsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v1 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_009c;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v1 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ r8_v5+v126 @ rax_v10*8]");
			if (0 == (nint)typeof(ISettingsService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v1 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_009c;
		}
		goto IL_00cd;
		IL_009c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00ab;
		IL_00ab:
		object obj6 = default;
		object obj5 = obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rax_v5+8]");
		object obj7 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v90 @ r9_v2 (should have been resolved before IL gen)");
		goto IL_00cd;
		IL_00cd:
		object obj8 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ r8_v5+8+v183 @ rcx_v12*8]");
		object obj9 = (nint)0 + (nint)18;
		object obj10 = obj9 + 19;
		object obj11 = obj10 << 4;
		obj6 = obj11 + num;
		goto IL_00ab;
	}

	public unsafe Vector3 ScreenToLocalCameraPosition(Vector3 screenPoint, float zDistance, Camera camera)
	{
		//IL_0011: Expected VT, but got Ref
		//IL_0022: Expected native int or pointer, but got VT
		//IL_0034: Expected native int or pointer, but got VT
		Camera camera2 = default;
		object obj = default;
		Vector3 vector = CameraExtensions.ScreenToCameraLocalPoint(camera2, (Vector3)(&obj), zDistance);
		Vector3 vector2 = default;
		((Vector3*)(nint)vector2)->x = vector.x;
		((Vector3*)(nint)vector2)->z = vector.z;
		return vector2;
	}

	public void EnableUIInput()
	{
		if ((bool)uiInputModule)
		{
			uiInputModule.enabled = true;
		}
	}

	public void DisableUIInput()
	{
		if ((bool)uiInputModule)
		{
			uiInputModule.enabled = false;
		}
	}

	public void EnableUINavigation()
	{
		EventSystem eventSystem = this.eventSystem;
		eventSystem.m_sendNavigationEvents = true;
	}

	public void DisableUINavigation()
	{
		EventSystem eventSystem = this.eventSystem;
		eventSystem.m_sendNavigationEvents = false;
	}

	public void EnablePlayerInput()
	{
		InputSystemActions inputSystemActions = inputActions;
		inputSystemActions.m_Player.Enable();
		eventSystem.SetSelectedGameObject(null);
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}

	public void DisablePlayerInput()
	{
		InputSystemActions inputSystemActions = inputActions;
		inputSystemActions.m_Player.Disable();
		Cursor.lockState = CursorLockMode.None;
		bool visible = drivingPad == null;
		Cursor.visible = visible;
	}

	public void FreezePlayerInput()
	{
		InputSystemActions inputSystemActions = inputActions;
		inputSystemActions.m_Player.Disable();
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}

	private static void LockCursor()
	{
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}

	private static void ShowFreeCursor()
	{
		CursorLockMode lockState = Cursor.lockState;
		if (lockState != CursorLockMode.Locked)
		{
			Cursor.visible = true;
		}
	}

	private static void HideFreeCursor()
	{
		CursorLockMode lockState = Cursor.lockState;
		if (lockState != CursorLockMode.Locked)
		{
			Cursor.visible = false;
		}
	}
}
