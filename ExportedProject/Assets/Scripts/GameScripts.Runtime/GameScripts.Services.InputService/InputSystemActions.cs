using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace GameScripts.Services.InputService
{
	// [recovered] Unity Input System generated wrapper for InputSystemActions; JSON copied verbatim from Cpp2IL.
	public class InputSystemActions : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
	{
		public struct PlayerActions
		{
			private InputSystemActions m_Wrapper;

			public PlayerActions(InputSystemActions wrapper)
			{
				m_Wrapper = wrapper;
			}

			public InputAction Move => m_Wrapper.m_Player_Move;

			public InputAction Look => m_Wrapper.m_Player_Look;

			public InputAction PrimaryAction => m_Wrapper.m_Player_PrimaryAction;

			public InputAction Zoom => m_Wrapper.m_Player_Zoom;

			public InputAction Drop => m_Wrapper.m_Player_Drop;

			public InputAction Interact => m_Wrapper.m_Player_Interact;

			public InputAction Crouch => m_Wrapper.m_Player_Crouch;

			public InputAction Jump => m_Wrapper.m_Player_Jump;

			public InputAction Previous => m_Wrapper.m_Player_Previous;

			public InputAction Next => m_Wrapper.m_Player_Next;

			public InputAction Sprint => m_Wrapper.m_Player_Sprint;

			public InputActionMap Get()
			{
				return m_Wrapper.m_Player;
			}

			public void Enable()
			{
				Get().Enable();
			}

			public void Disable()
			{
				Get().Disable();
			}

			public bool enabled => Get().enabled;

			public static implicit operator InputActionMap(PlayerActions set)
			{
				return set.Get();
			}

			public void AddCallbacks(IPlayerActions instance)
			{
				if (instance == null || m_Wrapper.m_PlayerActionsCallbackInterfaces.Contains(instance))
				{
					return;
				}
				m_Wrapper.m_PlayerActionsCallbackInterfaces.Add(instance);
				m_Wrapper.m_Player_Move.started += instance.OnMove;
				m_Wrapper.m_Player_Move.performed += instance.OnMove;
				m_Wrapper.m_Player_Move.canceled += instance.OnMove;
				m_Wrapper.m_Player_Look.started += instance.OnLook;
				m_Wrapper.m_Player_Look.performed += instance.OnLook;
				m_Wrapper.m_Player_Look.canceled += instance.OnLook;
				m_Wrapper.m_Player_PrimaryAction.started += instance.OnPrimaryAction;
				m_Wrapper.m_Player_PrimaryAction.performed += instance.OnPrimaryAction;
				m_Wrapper.m_Player_PrimaryAction.canceled += instance.OnPrimaryAction;
				m_Wrapper.m_Player_Zoom.started += instance.OnZoom;
				m_Wrapper.m_Player_Zoom.performed += instance.OnZoom;
				m_Wrapper.m_Player_Zoom.canceled += instance.OnZoom;
				m_Wrapper.m_Player_Drop.started += instance.OnDrop;
				m_Wrapper.m_Player_Drop.performed += instance.OnDrop;
				m_Wrapper.m_Player_Drop.canceled += instance.OnDrop;
				m_Wrapper.m_Player_Interact.started += instance.OnInteract;
				m_Wrapper.m_Player_Interact.performed += instance.OnInteract;
				m_Wrapper.m_Player_Interact.canceled += instance.OnInteract;
				m_Wrapper.m_Player_Crouch.started += instance.OnCrouch;
				m_Wrapper.m_Player_Crouch.performed += instance.OnCrouch;
				m_Wrapper.m_Player_Crouch.canceled += instance.OnCrouch;
				m_Wrapper.m_Player_Jump.started += instance.OnJump;
				m_Wrapper.m_Player_Jump.performed += instance.OnJump;
				m_Wrapper.m_Player_Jump.canceled += instance.OnJump;
				m_Wrapper.m_Player_Previous.started += instance.OnPrevious;
				m_Wrapper.m_Player_Previous.performed += instance.OnPrevious;
				m_Wrapper.m_Player_Previous.canceled += instance.OnPrevious;
				m_Wrapper.m_Player_Next.started += instance.OnNext;
				m_Wrapper.m_Player_Next.performed += instance.OnNext;
				m_Wrapper.m_Player_Next.canceled += instance.OnNext;
				m_Wrapper.m_Player_Sprint.started += instance.OnSprint;
				m_Wrapper.m_Player_Sprint.performed += instance.OnSprint;
				m_Wrapper.m_Player_Sprint.canceled += instance.OnSprint;
			}

			private void UnregisterCallbacks(IPlayerActions instance)
			{
				m_Wrapper.m_Player_Move.started -= instance.OnMove;
				m_Wrapper.m_Player_Move.performed -= instance.OnMove;
				m_Wrapper.m_Player_Move.canceled -= instance.OnMove;
				m_Wrapper.m_Player_Look.started -= instance.OnLook;
				m_Wrapper.m_Player_Look.performed -= instance.OnLook;
				m_Wrapper.m_Player_Look.canceled -= instance.OnLook;
				m_Wrapper.m_Player_PrimaryAction.started -= instance.OnPrimaryAction;
				m_Wrapper.m_Player_PrimaryAction.performed -= instance.OnPrimaryAction;
				m_Wrapper.m_Player_PrimaryAction.canceled -= instance.OnPrimaryAction;
				m_Wrapper.m_Player_Zoom.started -= instance.OnZoom;
				m_Wrapper.m_Player_Zoom.performed -= instance.OnZoom;
				m_Wrapper.m_Player_Zoom.canceled -= instance.OnZoom;
				m_Wrapper.m_Player_Drop.started -= instance.OnDrop;
				m_Wrapper.m_Player_Drop.performed -= instance.OnDrop;
				m_Wrapper.m_Player_Drop.canceled -= instance.OnDrop;
				m_Wrapper.m_Player_Interact.started -= instance.OnInteract;
				m_Wrapper.m_Player_Interact.performed -= instance.OnInteract;
				m_Wrapper.m_Player_Interact.canceled -= instance.OnInteract;
				m_Wrapper.m_Player_Crouch.started -= instance.OnCrouch;
				m_Wrapper.m_Player_Crouch.performed -= instance.OnCrouch;
				m_Wrapper.m_Player_Crouch.canceled -= instance.OnCrouch;
				m_Wrapper.m_Player_Jump.started -= instance.OnJump;
				m_Wrapper.m_Player_Jump.performed -= instance.OnJump;
				m_Wrapper.m_Player_Jump.canceled -= instance.OnJump;
				m_Wrapper.m_Player_Previous.started -= instance.OnPrevious;
				m_Wrapper.m_Player_Previous.performed -= instance.OnPrevious;
				m_Wrapper.m_Player_Previous.canceled -= instance.OnPrevious;
				m_Wrapper.m_Player_Next.started -= instance.OnNext;
				m_Wrapper.m_Player_Next.performed -= instance.OnNext;
				m_Wrapper.m_Player_Next.canceled -= instance.OnNext;
				m_Wrapper.m_Player_Sprint.started -= instance.OnSprint;
				m_Wrapper.m_Player_Sprint.performed -= instance.OnSprint;
				m_Wrapper.m_Player_Sprint.canceled -= instance.OnSprint;
			}

			public void RemoveCallbacks(IPlayerActions instance)
			{
				if (m_Wrapper.m_PlayerActionsCallbackInterfaces.Remove(instance))
				{
					UnregisterCallbacks(instance);
				}
			}

			public void SetCallbacks(IPlayerActions instance)
			{
				foreach (IPlayerActions item in m_Wrapper.m_PlayerActionsCallbackInterfaces)
				{
					UnregisterCallbacks(item);
				}
				m_Wrapper.m_PlayerActionsCallbackInterfaces.Clear();
				AddCallbacks(instance);
			}
		}

		public struct UIActions
		{
			private InputSystemActions m_Wrapper;

			public UIActions(InputSystemActions wrapper)
			{
				m_Wrapper = wrapper;
			}

			public InputAction Navigate => m_Wrapper.m_UI_Navigate;

			public InputAction Submit => m_Wrapper.m_UI_Submit;

			public InputAction Cancel => m_Wrapper.m_UI_Cancel;

			public InputAction Point => m_Wrapper.m_UI_Point;

			public InputAction Click => m_Wrapper.m_UI_Click;

			public InputAction RightClick => m_Wrapper.m_UI_RightClick;

			public InputAction MiddleClick => m_Wrapper.m_UI_MiddleClick;

			public InputAction ScrollWheel => m_Wrapper.m_UI_ScrollWheel;

			public InputAction TrackedDevicePosition => m_Wrapper.m_UI_TrackedDevicePosition;

			public InputAction TrackedDeviceOrientation => m_Wrapper.m_UI_TrackedDeviceOrientation;

			public InputActionMap Get()
			{
				return m_Wrapper.m_UI;
			}

			public void Enable()
			{
				Get().Enable();
			}

			public void Disable()
			{
				Get().Disable();
			}

			public bool enabled => Get().enabled;

			public static implicit operator InputActionMap(UIActions set)
			{
				return set.Get();
			}

			public void AddCallbacks(IUIActions instance)
			{
				if (instance == null || m_Wrapper.m_UIActionsCallbackInterfaces.Contains(instance))
				{
					return;
				}
				m_Wrapper.m_UIActionsCallbackInterfaces.Add(instance);
				m_Wrapper.m_UI_Navigate.started += instance.OnNavigate;
				m_Wrapper.m_UI_Navigate.performed += instance.OnNavigate;
				m_Wrapper.m_UI_Navigate.canceled += instance.OnNavigate;
				m_Wrapper.m_UI_Submit.started += instance.OnSubmit;
				m_Wrapper.m_UI_Submit.performed += instance.OnSubmit;
				m_Wrapper.m_UI_Submit.canceled += instance.OnSubmit;
				m_Wrapper.m_UI_Cancel.started += instance.OnCancel;
				m_Wrapper.m_UI_Cancel.performed += instance.OnCancel;
				m_Wrapper.m_UI_Cancel.canceled += instance.OnCancel;
				m_Wrapper.m_UI_Point.started += instance.OnPoint;
				m_Wrapper.m_UI_Point.performed += instance.OnPoint;
				m_Wrapper.m_UI_Point.canceled += instance.OnPoint;
				m_Wrapper.m_UI_Click.started += instance.OnClick;
				m_Wrapper.m_UI_Click.performed += instance.OnClick;
				m_Wrapper.m_UI_Click.canceled += instance.OnClick;
				m_Wrapper.m_UI_RightClick.started += instance.OnRightClick;
				m_Wrapper.m_UI_RightClick.performed += instance.OnRightClick;
				m_Wrapper.m_UI_RightClick.canceled += instance.OnRightClick;
				m_Wrapper.m_UI_MiddleClick.started += instance.OnMiddleClick;
				m_Wrapper.m_UI_MiddleClick.performed += instance.OnMiddleClick;
				m_Wrapper.m_UI_MiddleClick.canceled += instance.OnMiddleClick;
				m_Wrapper.m_UI_ScrollWheel.started += instance.OnScrollWheel;
				m_Wrapper.m_UI_ScrollWheel.performed += instance.OnScrollWheel;
				m_Wrapper.m_UI_ScrollWheel.canceled += instance.OnScrollWheel;
				m_Wrapper.m_UI_TrackedDevicePosition.started += instance.OnTrackedDevicePosition;
				m_Wrapper.m_UI_TrackedDevicePosition.performed += instance.OnTrackedDevicePosition;
				m_Wrapper.m_UI_TrackedDevicePosition.canceled += instance.OnTrackedDevicePosition;
				m_Wrapper.m_UI_TrackedDeviceOrientation.started += instance.OnTrackedDeviceOrientation;
				m_Wrapper.m_UI_TrackedDeviceOrientation.performed += instance.OnTrackedDeviceOrientation;
				m_Wrapper.m_UI_TrackedDeviceOrientation.canceled += instance.OnTrackedDeviceOrientation;
			}

			private void UnregisterCallbacks(IUIActions instance)
			{
				m_Wrapper.m_UI_Navigate.started -= instance.OnNavigate;
				m_Wrapper.m_UI_Navigate.performed -= instance.OnNavigate;
				m_Wrapper.m_UI_Navigate.canceled -= instance.OnNavigate;
				m_Wrapper.m_UI_Submit.started -= instance.OnSubmit;
				m_Wrapper.m_UI_Submit.performed -= instance.OnSubmit;
				m_Wrapper.m_UI_Submit.canceled -= instance.OnSubmit;
				m_Wrapper.m_UI_Cancel.started -= instance.OnCancel;
				m_Wrapper.m_UI_Cancel.performed -= instance.OnCancel;
				m_Wrapper.m_UI_Cancel.canceled -= instance.OnCancel;
				m_Wrapper.m_UI_Point.started -= instance.OnPoint;
				m_Wrapper.m_UI_Point.performed -= instance.OnPoint;
				m_Wrapper.m_UI_Point.canceled -= instance.OnPoint;
				m_Wrapper.m_UI_Click.started -= instance.OnClick;
				m_Wrapper.m_UI_Click.performed -= instance.OnClick;
				m_Wrapper.m_UI_Click.canceled -= instance.OnClick;
				m_Wrapper.m_UI_RightClick.started -= instance.OnRightClick;
				m_Wrapper.m_UI_RightClick.performed -= instance.OnRightClick;
				m_Wrapper.m_UI_RightClick.canceled -= instance.OnRightClick;
				m_Wrapper.m_UI_MiddleClick.started -= instance.OnMiddleClick;
				m_Wrapper.m_UI_MiddleClick.performed -= instance.OnMiddleClick;
				m_Wrapper.m_UI_MiddleClick.canceled -= instance.OnMiddleClick;
				m_Wrapper.m_UI_ScrollWheel.started -= instance.OnScrollWheel;
				m_Wrapper.m_UI_ScrollWheel.performed -= instance.OnScrollWheel;
				m_Wrapper.m_UI_ScrollWheel.canceled -= instance.OnScrollWheel;
				m_Wrapper.m_UI_TrackedDevicePosition.started -= instance.OnTrackedDevicePosition;
				m_Wrapper.m_UI_TrackedDevicePosition.performed -= instance.OnTrackedDevicePosition;
				m_Wrapper.m_UI_TrackedDevicePosition.canceled -= instance.OnTrackedDevicePosition;
				m_Wrapper.m_UI_TrackedDeviceOrientation.started -= instance.OnTrackedDeviceOrientation;
				m_Wrapper.m_UI_TrackedDeviceOrientation.performed -= instance.OnTrackedDeviceOrientation;
				m_Wrapper.m_UI_TrackedDeviceOrientation.canceled -= instance.OnTrackedDeviceOrientation;
			}

			public void RemoveCallbacks(IUIActions instance)
			{
				if (m_Wrapper.m_UIActionsCallbackInterfaces.Remove(instance))
				{
					UnregisterCallbacks(instance);
				}
			}

			public void SetCallbacks(IUIActions instance)
			{
				foreach (IUIActions item in m_Wrapper.m_UIActionsCallbackInterfaces)
				{
					UnregisterCallbacks(item);
				}
				m_Wrapper.m_UIActionsCallbackInterfaces.Clear();
				AddCallbacks(instance);
			}
		}

		public struct GameplayActions
		{
			private InputSystemActions m_Wrapper;

			public GameplayActions(InputSystemActions wrapper)
			{
				m_Wrapper = wrapper;
			}

			public InputAction Position => m_Wrapper.m_Gameplay_Position;

			public InputAction Press => m_Wrapper.m_Gameplay_Press;

			public InputAction Delta => m_Wrapper.m_Gameplay_Delta;

			public InputAction Pause => m_Wrapper.m_Gameplay_Pause;

			public InputAction UpgradeBoard => m_Wrapper.m_Gameplay_UpgradeBoard;

			public InputAction Back => m_Wrapper.m_Gameplay_Back;

			public InputAction PreviousTab => m_Wrapper.m_Gameplay_PreviousTab;

			public InputAction NextTab => m_Wrapper.m_Gameplay_NextTab;

			public InputAction DebugMenu => m_Wrapper.m_Gameplay_DebugMenu;

			public InputActionMap Get()
			{
				return m_Wrapper.m_Gameplay;
			}

			public void Enable()
			{
				Get().Enable();
			}

			public void Disable()
			{
				Get().Disable();
			}

			public bool enabled => Get().enabled;

			public static implicit operator InputActionMap(GameplayActions set)
			{
				return set.Get();
			}

			public void AddCallbacks(IGameplayActions instance)
			{
				if (instance == null || m_Wrapper.m_GameplayActionsCallbackInterfaces.Contains(instance))
				{
					return;
				}
				m_Wrapper.m_GameplayActionsCallbackInterfaces.Add(instance);
				m_Wrapper.m_Gameplay_Position.started += instance.OnPosition;
				m_Wrapper.m_Gameplay_Position.performed += instance.OnPosition;
				m_Wrapper.m_Gameplay_Position.canceled += instance.OnPosition;
				m_Wrapper.m_Gameplay_Press.started += instance.OnPress;
				m_Wrapper.m_Gameplay_Press.performed += instance.OnPress;
				m_Wrapper.m_Gameplay_Press.canceled += instance.OnPress;
				m_Wrapper.m_Gameplay_Delta.started += instance.OnDelta;
				m_Wrapper.m_Gameplay_Delta.performed += instance.OnDelta;
				m_Wrapper.m_Gameplay_Delta.canceled += instance.OnDelta;
				m_Wrapper.m_Gameplay_Pause.started += instance.OnPause;
				m_Wrapper.m_Gameplay_Pause.performed += instance.OnPause;
				m_Wrapper.m_Gameplay_Pause.canceled += instance.OnPause;
				m_Wrapper.m_Gameplay_UpgradeBoard.started += instance.OnUpgradeBoard;
				m_Wrapper.m_Gameplay_UpgradeBoard.performed += instance.OnUpgradeBoard;
				m_Wrapper.m_Gameplay_UpgradeBoard.canceled += instance.OnUpgradeBoard;
				m_Wrapper.m_Gameplay_Back.started += instance.OnBack;
				m_Wrapper.m_Gameplay_Back.performed += instance.OnBack;
				m_Wrapper.m_Gameplay_Back.canceled += instance.OnBack;
				m_Wrapper.m_Gameplay_PreviousTab.started += instance.OnPreviousTab;
				m_Wrapper.m_Gameplay_PreviousTab.performed += instance.OnPreviousTab;
				m_Wrapper.m_Gameplay_PreviousTab.canceled += instance.OnPreviousTab;
				m_Wrapper.m_Gameplay_NextTab.started += instance.OnNextTab;
				m_Wrapper.m_Gameplay_NextTab.performed += instance.OnNextTab;
				m_Wrapper.m_Gameplay_NextTab.canceled += instance.OnNextTab;
				m_Wrapper.m_Gameplay_DebugMenu.started += instance.OnDebugMenu;
				m_Wrapper.m_Gameplay_DebugMenu.performed += instance.OnDebugMenu;
				m_Wrapper.m_Gameplay_DebugMenu.canceled += instance.OnDebugMenu;
			}

			private void UnregisterCallbacks(IGameplayActions instance)
			{
				m_Wrapper.m_Gameplay_Position.started -= instance.OnPosition;
				m_Wrapper.m_Gameplay_Position.performed -= instance.OnPosition;
				m_Wrapper.m_Gameplay_Position.canceled -= instance.OnPosition;
				m_Wrapper.m_Gameplay_Press.started -= instance.OnPress;
				m_Wrapper.m_Gameplay_Press.performed -= instance.OnPress;
				m_Wrapper.m_Gameplay_Press.canceled -= instance.OnPress;
				m_Wrapper.m_Gameplay_Delta.started -= instance.OnDelta;
				m_Wrapper.m_Gameplay_Delta.performed -= instance.OnDelta;
				m_Wrapper.m_Gameplay_Delta.canceled -= instance.OnDelta;
				m_Wrapper.m_Gameplay_Pause.started -= instance.OnPause;
				m_Wrapper.m_Gameplay_Pause.performed -= instance.OnPause;
				m_Wrapper.m_Gameplay_Pause.canceled -= instance.OnPause;
				m_Wrapper.m_Gameplay_UpgradeBoard.started -= instance.OnUpgradeBoard;
				m_Wrapper.m_Gameplay_UpgradeBoard.performed -= instance.OnUpgradeBoard;
				m_Wrapper.m_Gameplay_UpgradeBoard.canceled -= instance.OnUpgradeBoard;
				m_Wrapper.m_Gameplay_Back.started -= instance.OnBack;
				m_Wrapper.m_Gameplay_Back.performed -= instance.OnBack;
				m_Wrapper.m_Gameplay_Back.canceled -= instance.OnBack;
				m_Wrapper.m_Gameplay_PreviousTab.started -= instance.OnPreviousTab;
				m_Wrapper.m_Gameplay_PreviousTab.performed -= instance.OnPreviousTab;
				m_Wrapper.m_Gameplay_PreviousTab.canceled -= instance.OnPreviousTab;
				m_Wrapper.m_Gameplay_NextTab.started -= instance.OnNextTab;
				m_Wrapper.m_Gameplay_NextTab.performed -= instance.OnNextTab;
				m_Wrapper.m_Gameplay_NextTab.canceled -= instance.OnNextTab;
				m_Wrapper.m_Gameplay_DebugMenu.started -= instance.OnDebugMenu;
				m_Wrapper.m_Gameplay_DebugMenu.performed -= instance.OnDebugMenu;
				m_Wrapper.m_Gameplay_DebugMenu.canceled -= instance.OnDebugMenu;
			}

			public void RemoveCallbacks(IGameplayActions instance)
			{
				if (m_Wrapper.m_GameplayActionsCallbackInterfaces.Remove(instance))
				{
					UnregisterCallbacks(instance);
				}
			}

			public void SetCallbacks(IGameplayActions instance)
			{
				foreach (IGameplayActions item in m_Wrapper.m_GameplayActionsCallbackInterfaces)
				{
					UnregisterCallbacks(item);
				}
				m_Wrapper.m_GameplayActionsCallbackInterfaces.Clear();
				AddCallbacks(instance);
			}
		}

		public interface IPlayerActions
		{
			void OnMove(InputAction.CallbackContext context);

			void OnLook(InputAction.CallbackContext context);

			void OnPrimaryAction(InputAction.CallbackContext context);

			void OnZoom(InputAction.CallbackContext context);

			void OnDrop(InputAction.CallbackContext context);

			void OnInteract(InputAction.CallbackContext context);

			void OnCrouch(InputAction.CallbackContext context);

			void OnJump(InputAction.CallbackContext context);

			void OnPrevious(InputAction.CallbackContext context);

			void OnNext(InputAction.CallbackContext context);

			void OnSprint(InputAction.CallbackContext context);
		}

		public interface IUIActions
		{
			void OnNavigate(InputAction.CallbackContext context);

			void OnSubmit(InputAction.CallbackContext context);

			void OnCancel(InputAction.CallbackContext context);

			void OnPoint(InputAction.CallbackContext context);

			void OnClick(InputAction.CallbackContext context);

			void OnRightClick(InputAction.CallbackContext context);

			void OnMiddleClick(InputAction.CallbackContext context);

			void OnScrollWheel(InputAction.CallbackContext context);

			void OnTrackedDevicePosition(InputAction.CallbackContext context);

			void OnTrackedDeviceOrientation(InputAction.CallbackContext context);
		}

		public interface IGameplayActions
		{
			void OnPosition(InputAction.CallbackContext context);

			void OnPress(InputAction.CallbackContext context);

			void OnDelta(InputAction.CallbackContext context);

			void OnPause(InputAction.CallbackContext context);

			void OnUpgradeBoard(InputAction.CallbackContext context);

			void OnBack(InputAction.CallbackContext context);

			void OnPreviousTab(InputAction.CallbackContext context);

			void OnNextTab(InputAction.CallbackContext context);

			void OnDebugMenu(InputAction.CallbackContext context);
		}

		private readonly InputActionMap m_Player;

		private List<IPlayerActions> m_PlayerActionsCallbackInterfaces = new List<IPlayerActions>();

		private readonly InputAction m_Player_Move;

		private readonly InputAction m_Player_Look;

		private readonly InputAction m_Player_PrimaryAction;

		private readonly InputAction m_Player_Zoom;

		private readonly InputAction m_Player_Drop;

		private readonly InputAction m_Player_Interact;

		private readonly InputAction m_Player_Crouch;

		private readonly InputAction m_Player_Jump;

		private readonly InputAction m_Player_Previous;

		private readonly InputAction m_Player_Next;

		private readonly InputAction m_Player_Sprint;

		private readonly InputActionMap m_UI;

		private List<IUIActions> m_UIActionsCallbackInterfaces = new List<IUIActions>();

		private readonly InputAction m_UI_Navigate;

		private readonly InputAction m_UI_Submit;

		private readonly InputAction m_UI_Cancel;

		private readonly InputAction m_UI_Point;

		private readonly InputAction m_UI_Click;

		private readonly InputAction m_UI_RightClick;

		private readonly InputAction m_UI_MiddleClick;

		private readonly InputAction m_UI_ScrollWheel;

		private readonly InputAction m_UI_TrackedDevicePosition;

		private readonly InputAction m_UI_TrackedDeviceOrientation;

		private readonly InputActionMap m_Gameplay;

		private List<IGameplayActions> m_GameplayActionsCallbackInterfaces = new List<IGameplayActions>();

		private readonly InputAction m_Gameplay_Position;

		private readonly InputAction m_Gameplay_Press;

		private readonly InputAction m_Gameplay_Delta;

		private readonly InputAction m_Gameplay_Pause;

		private readonly InputAction m_Gameplay_UpgradeBoard;

		private readonly InputAction m_Gameplay_Back;

		private readonly InputAction m_Gameplay_PreviousTab;

		private readonly InputAction m_Gameplay_NextTab;

		private readonly InputAction m_Gameplay_DebugMenu;

		private int m_KeyboardMouseSchemeIndex = -1;

		private int m_GamepadSchemeIndex = -1;

		private int m_TouchSchemeIndex = -1;

		private int m_JoystickSchemeIndex = -1;

		private int m_XRSchemeIndex = -1;

		public InputActionAsset asset { get; }

		public InputBinding? bindingMask
		{
			get => asset.bindingMask;
			set => asset.bindingMask = value;
		}

		public ReadOnlyArray<InputDevice>? devices
		{
			get => asset.devices;
			set => asset.devices = value;
		}

		public ReadOnlyArray<InputControlScheme> controlSchemes => asset.controlSchemes;

		public IEnumerable<InputBinding> bindings => asset.bindings;

		public PlayerActions Player => new PlayerActions(this);

		public UIActions UI => new UIActions(this);

		public GameplayActions Gameplay => new GameplayActions(this);

		public InputControlScheme KeyboardMouseScheme
		{
			get
			{
				if (m_KeyboardMouseSchemeIndex == -1)
				{
					m_KeyboardMouseSchemeIndex = asset.FindControlSchemeIndex("Keyboard&Mouse");
				}
				return asset.controlSchemes[m_KeyboardMouseSchemeIndex];
			}
		}

		public InputControlScheme GamepadScheme
		{
			get
			{
				if (m_GamepadSchemeIndex == -1)
				{
					m_GamepadSchemeIndex = asset.FindControlSchemeIndex("Gamepad");
				}
				return asset.controlSchemes[m_GamepadSchemeIndex];
			}
		}

		public InputControlScheme TouchScheme
		{
			get
			{
				if (m_TouchSchemeIndex == -1)
				{
					m_TouchSchemeIndex = asset.FindControlSchemeIndex("Touch");
				}
				return asset.controlSchemes[m_TouchSchemeIndex];
			}
		}

		public InputControlScheme JoystickScheme
		{
			get
			{
				if (m_JoystickSchemeIndex == -1)
				{
					m_JoystickSchemeIndex = asset.FindControlSchemeIndex("Joystick");
				}
				return asset.controlSchemes[m_JoystickSchemeIndex];
			}
		}

		public InputControlScheme XRScheme
		{
			get
			{
				if (m_XRSchemeIndex == -1)
				{
					m_XRSchemeIndex = asset.FindControlSchemeIndex("XR");
				}
				return asset.controlSchemes[m_XRSchemeIndex];
			}
		}

		public InputSystemActions()
		{
			asset = InputActionAsset.FromJson("{\r\n    \"version\": 1,\r\n    \"name\": \"InputSystemActions\",\r\n    \"maps\": [\r\n        {\r\n            \"name\": \"Player\",\r\n            \"id\": \"df70fa95-8a34-4494-b137-73ab6b9c7d37\",\r\n            \"actions\": [\r\n                {\r\n                    \"name\": \"Move\",\r\n                    \"type\": \"Value\",\r\n                    \"id\": \"351f2ccd-1f9f-44bf-9bec-d62ac5c5f408\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": true,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Look\",\r\n                    \"type\": \"Value\",\r\n                    \"id\": \"6b444451-8a00-4d00-a97e-f47457f736a8\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": true,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"PrimaryAction\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"6c2ab1b8-8984-453a-af3d-a3c78ae1679a\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Zoom\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"a3b40743-852b-470f-bbe9-02bd6e349907\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Drop\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"f7c532f1-a2be-4d83-bd7e-66eae6ada228\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Interact\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"852140f2-7766-474d-8707-702459ba45f3\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"Hold\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Crouch\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"27c5f898-bc57-4ee1-8800-db469aca5fe3\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Jump\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"f1ba0d36-48eb-4cd5-b651-1c94a6531f70\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Previous\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"2776c80d-3c14-4091-8c56-d04ced07a2b0\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Next\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"b7230bb6-fc9b-4f52-8b25-f5e19cb2c2ba\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Sprint\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"641cd816-40e6-41b4-8c3d-04687c349290\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                }\r\n            ],\r\n            \"bindings\": [\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"978bfe49-cc26-4a3d-ab7b-7d7a29327403\",\r\n                    \"path\": \"<Gamepad>/leftStick\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"WASD\",\r\n                    \"id\": \"00ca640b-d935-4593-8157-c05846ea39b3\",\r\n                    \"path\": \"Dpad\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": true,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"e2062cb9-1b15-46a2-838c-2f8d72a0bdd9\",\r\n                    \"path\": \"<Keyboard>/w\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"8180e8bd-4097-4f4e-ab88-4523101a6ce9\",\r\n                    \"path\": \"<Keyboard>/upArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"320bffee-a40b-4347-ac70-c210eb8bc73a\",\r\n                    \"path\": \"<Keyboard>/s\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"1c5327b5-f71c-4f60-99c7-4e737386f1d1\",\r\n                    \"path\": \"<Keyboard>/downArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"d2581a9b-1d11-4566-b27d-b92aff5fabbc\",\r\n                    \"path\": \"<Keyboard>/a\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"2e46982e-44cc-431b-9f0b-c11910bf467a\",\r\n                    \"path\": \"<Keyboard>/leftArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"fcfe95b8-67b9-4526-84b5-5d0bc98d6400\",\r\n                    \"path\": \"<Keyboard>/d\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"77bff152-3580-4b21-b6de-dcd0c7e41164\",\r\n                    \"path\": \"<Keyboard>/rightArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"1635d3fe-58b6-4ba9-a4e2-f4b964f6b5c8\",\r\n                    \"path\": \"<XRController>/{Primary2DAxis}\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"XR\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"3ea4d645-4504-4529-b061-ab81934c3752\",\r\n                    \"path\": \"<Joystick>/stick\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Joystick\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"c1f7a91b-d0fd-4a62-997e-7fb9b69bf235\",\r\n                    \"path\": \"<Gamepad>/rightStick\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Look\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"8c8e490b-c610-4785-884f-f04217b23ca4\",\r\n                    \"path\": \"<Pointer>/delta\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse;Touch\",\r\n                    \"action\": \"Look\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"3e5f5442-8668-4b27-a940-df99bad7e831\",\r\n                    \"path\": \"<Joystick>/{Hatswitch}\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Joystick\",\r\n                    \"action\": \"Look\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"143bb1cd-cc10-4eca-a2f0-a3664166fe91\",\r\n                    \"path\": \"<Gamepad>/rightTrigger\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"PrimaryAction\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"05f6913d-c316-48b2-a6bb-e225f14c7960\",\r\n                    \"path\": \"<Mouse>/leftButton\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"PrimaryAction\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"886e731e-7071-4ae4-95c0-e61739dad6fd\",\r\n                    \"path\": \"<Touchscreen>/primaryTouch/tap\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Touch\",\r\n                    \"action\": \"PrimaryAction\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"ee3d0cd2-254e-47a7-a8cb-bc94d9658c54\",\r\n                    \"path\": \"<Joystick>/trigger\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Joystick\",\r\n                    \"action\": \"PrimaryAction\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"8255d333-5683-4943-a58a-ccb207ff1dce\",\r\n                    \"path\": \"<XRController>/{PrimaryAction}\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"XR\",\r\n                    \"action\": \"PrimaryAction\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"b3c1c7f0-bd20-4ee7-a0f1-899b24bca6d7\",\r\n                    \"path\": \"<Keyboard>/enter\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"PrimaryAction\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"9e0ab97f-52db-47ea-81b0-ec597bf61b3e\",\r\n                    \"path\": \"<Mouse>/rightButton\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Zoom\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"ef17a228-f7f2-44d1-bf36-858697deacfe\",\r\n                    \"path\": \"<Keyboard>/r\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Drop\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"4cac2b78-3b1f-41c7-847a-3f6fe2d10c7c\",\r\n                    \"path\": \"<Gamepad>/buttonEast\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Drop\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"cbac6039-9c09-46a1-b5f2-4e5124ccb5ed\",\r\n                    \"path\": \"<Keyboard>/2\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Next\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"e15ca19d-e649-4852-97d5-7fe8ccc44e94\",\r\n                    \"path\": \"<Gamepad>/dpad/right\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Next\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"f2e9ba44-c423-42a7-ad56-f20975884794\",\r\n                    \"path\": \"<Keyboard>/leftShift\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Sprint\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"8cbb2f4b-a784-49cc-8d5e-c010b8c7f4e6\",\r\n                    \"path\": \"<Gamepad>/leftStickPress\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Sprint\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"d8bf24bf-3f2f-4160-a97c-38ec1eb520ba\",\r\n                    \"path\": \"<XRController>/trigger\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"XR\",\r\n                    \"action\": \"Sprint\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"eb40bb66-4559-4dfa-9a2f-820438abb426\",\r\n                    \"path\": \"<Keyboard>/space\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Jump\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"daba33a1-ad0c-4742-a909-43ad1cdfbeb6\",\r\n                    \"path\": \"<Gamepad>/buttonSouth\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Jump\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"603f3daf-40bd-4854-8724-93e8017f59e3\",\r\n                    \"path\": \"<XRController>/secondaryButton\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"XR\",\r\n                    \"action\": \"Jump\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"1534dc16-a6aa-499d-9c3a-22b47347b52a\",\r\n                    \"path\": \"<Keyboard>/1\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Previous\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"25060bbd-a3a6-476e-8fba-45ae484aad05\",\r\n                    \"path\": \"<Gamepad>/dpad/left\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Previous\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"1c04ea5f-b012-41d1-a6f7-02e963b52893\",\r\n                    \"path\": \"<Keyboard>/e\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Interact\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"b3f66d0b-7751-423f-908b-a11c5bd95930\",\r\n                    \"path\": \"<Gamepad>/buttonNorth\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Interact\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"36e52cba-0905-478e-a818-f4bfcb9f3b9a\",\r\n                    \"path\": \"<Keyboard>/c\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Crouch\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"fab8446a-6e18-42ba-b5d5-16d6240e4d59\",\r\n                    \"path\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Jump\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"1a11cc86-6572-435c-b1fd-d9efa330605a\",\r\n                    \"path\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Sprint\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"3054927b-6ea2-46d5-b14d-236844b0da7a\",\r\n                    \"path\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Zoom\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"88856564-0a5a-4b01-a2da-aeccb2fe22b6\",\r\n                    \"path\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Drop\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"80bac984-aa5a-4487-a30b-72374d3466b4\",\r\n                    \"path\": \"<Gamepad>/leftTrigger\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Zoom\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"UI\",\r\n            \"id\": \"272f6d14-89ba-496f-b7ff-215263d3219f\",\r\n            \"actions\": [\r\n                {\r\n                    \"name\": \"Navigate\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"c95b2375-e6d9-4b88-9c4c-c5e76515df4b\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Submit\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"7607c7b6-cd76-4816-beef-bd0341cfe950\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Cancel\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"15cef263-9014-4fd5-94d9-4e4a6234a6ef\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Point\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"32b35790-4ed0-4e9a-aa41-69ac6d629449\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": true,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Click\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"3c7022bf-7922-4f7c-a998-c437916075ad\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": true,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"RightClick\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"44b200b1-1557-4083-816c-b22cbdf77ddf\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"MiddleClick\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"dad70c86-b58c-4b17-88ad-f5e53adf419e\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"ScrollWheel\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"0489e84a-4833-4c40-bfae-cea84b696689\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"TrackedDevicePosition\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"24908448-c609-4bc3-a128-ea258674378a\",\r\n                    \"expectedControlType\": \"Vector3\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"TrackedDeviceOrientation\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"9caa3d8a-6b2f-4e8e-8bad-6ede561bd9be\",\r\n                    \"expectedControlType\": \"Quaternion\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                }\r\n            ],\r\n            \"bindings\": [\r\n                {\r\n                    \"name\": \"Gamepad\",\r\n                    \"id\": \"809f371f-c5e2-4e7a-83a1-d867598f40dd\",\r\n                    \"path\": \"2DVector\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": true,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"14a5d6e8-4aaf-4119-a9ef-34b8c2c548bf\",\r\n                    \"path\": \"<Gamepad>/leftStick/up\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"9144cbe6-05e1-4687-a6d7-24f99d23dd81\",\r\n                    \"path\": \"<Gamepad>/rightStick/up\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"2db08d65-c5fb-421b-983f-c71163608d67\",\r\n                    \"path\": \"<Gamepad>/leftStick/down\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"58748904-2ea9-4a80-8579-b500e6a76df8\",\r\n                    \"path\": \"<Gamepad>/rightStick/down\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"8ba04515-75aa-45de-966d-393d9bbd1c14\",\r\n                    \"path\": \"<Gamepad>/leftStick/left\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"712e721c-bdfb-4b23-a86c-a0d9fcfea921\",\r\n                    \"path\": \"<Gamepad>/rightStick/left\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"fcd248ae-a788-4676-a12e-f4d81205600b\",\r\n                    \"path\": \"<Gamepad>/leftStick/right\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"1f04d9bc-c50b-41a1-bfcc-afb75475ec20\",\r\n                    \"path\": \"<Gamepad>/rightStick/right\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"fb8277d4-c5cd-4663-9dc7-ee3f0b506d90\",\r\n                    \"path\": \"<Gamepad>/dpad\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"Joystick\",\r\n                    \"id\": \"e25d9774-381c-4a61-b47c-7b6b299ad9f9\",\r\n                    \"path\": \"2DVector\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": true,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"3db53b26-6601-41be-9887-63ac74e79d19\",\r\n                    \"path\": \"<Joystick>/stick/up\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Joystick\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"0cb3e13e-3d90-4178-8ae6-d9c5501d653f\",\r\n                    \"path\": \"<Joystick>/stick/down\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Joystick\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"0392d399-f6dd-4c82-8062-c1e9c0d34835\",\r\n                    \"path\": \"<Joystick>/stick/left\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Joystick\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"942a66d9-d42f-43d6-8d70-ecb4ba5363bc\",\r\n                    \"path\": \"<Joystick>/stick/right\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Joystick\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"Keyboard\",\r\n                    \"id\": \"ff527021-f211-4c02-933e-5976594c46ed\",\r\n                    \"path\": \"2DVector\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": true,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"563fbfdd-0f09-408d-aa75-8642c4f08ef0\",\r\n                    \"path\": \"<Keyboard>/w\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"eb480147-c587-4a33-85ed-eb0ab9942c43\",\r\n                    \"path\": \"<Keyboard>/upArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"2bf42165-60bc-42ca-8072-8c13ab40239b\",\r\n                    \"path\": \"<Keyboard>/s\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"85d264ad-e0a0-4565-b7ff-1a37edde51ac\",\r\n                    \"path\": \"<Keyboard>/downArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"74214943-c580-44e4-98eb-ad7eebe17902\",\r\n                    \"path\": \"<Keyboard>/a\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"cea9b045-a000-445b-95b8-0c171af70a3b\",\r\n                    \"path\": \"<Keyboard>/leftArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"8607c725-d935-4808-84b1-8354e29bab63\",\r\n                    \"path\": \"<Keyboard>/d\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"4cda81dc-9edd-4e03-9d7c-a71a14345d0b\",\r\n                    \"path\": \"<Keyboard>/rightArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"9e92bb26-7e3b-4ec4-b06b-3c8f8e498ddc\",\r\n                    \"path\": \"*/{Submit}\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse;Gamepad;Touch;Joystick;XR\",\r\n                    \"action\": \"Submit\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"82627dcc-3b13-4ba9-841d-e4b746d6553e\",\r\n                    \"path\": \"*/{Cancel}\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse;Gamepad;Touch;Joystick;XR\",\r\n                    \"action\": \"Cancel\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"c52c8e0b-8179-41d3-b8a1-d149033bbe86\",\r\n                    \"path\": \"<Mouse>/position\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Point\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"e1394cbc-336e-44ce-9ea8-6007ed6193f7\",\r\n                    \"path\": \"<Pen>/position\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Point\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"5693e57a-238a-46ed-b5ae-e64e6e574302\",\r\n                    \"path\": \"<Touchscreen>/touch*/position\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Touch\",\r\n                    \"action\": \"Point\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"4faf7dc9-b979-4210-aa8c-e808e1ef89f5\",\r\n                    \"path\": \"<Mouse>/leftButton\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Click\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"8d66d5ba-88d7-48e6-b1cd-198bbfef7ace\",\r\n                    \"path\": \"<Pen>/tip\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Click\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"47c2a644-3ebc-4dae-a106-589b7ca75b59\",\r\n                    \"path\": \"<Touchscreen>/touch*/press\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Touch\",\r\n                    \"action\": \"Click\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"bb9e6b34-44bf-4381-ac63-5aa15d19f677\",\r\n                    \"path\": \"<XRController>/trigger\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"XR\",\r\n                    \"action\": \"Click\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"38c99815-14ea-4617-8627-164d27641299\",\r\n                    \"path\": \"<Mouse>/scroll\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"ScrollWheel\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"4c191405-5738-4d4b-a523-c6a301dbf754\",\r\n                    \"path\": \"<Mouse>/rightButton\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"RightClick\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"24066f69-da47-44f3-a07e-0015fb02eb2e\",\r\n                    \"path\": \"<Mouse>/middleButton\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"MiddleClick\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"7236c0d9-6ca3-47cf-a6ee-a97f5b59ea77\",\r\n                    \"path\": \"<XRController>/devicePosition\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"XR\",\r\n                    \"action\": \"TrackedDevicePosition\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"23e01e3a-f935-4948-8d8b-9bcac77714fb\",\r\n                    \"path\": \"<XRController>/deviceRotation\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"XR\",\r\n                    \"action\": \"TrackedDeviceOrientation\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"Gameplay\",\r\n            \"id\": \"a1000000-0000-4000-8000-000000000001\",\r\n            \"actions\": [\r\n                {\r\n                    \"name\": \"Position\",\r\n                    \"type\": \"Value\",\r\n                    \"id\": \"a1000000-0000-4000-8000-000000000002\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": true,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Press\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"a1000000-0000-4000-8000-000000000003\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Delta\",\r\n                    \"type\": \"Value\",\r\n                    \"id\": \"a1000000-0000-4000-8000-000000000004\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": true,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Pause\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"8e6325f1-28ce-4b24-9889-2fa4bc258163\",\r\n                    \"expectedControlType\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"UpgradeBoard\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"8777d090-eb1a-4e3b-b3ea-ab191b8b4074\",\r\n                    \"expectedControlType\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Back\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"fa499f6e-4707-4c77-99e1-cde98f107d74\",\r\n                    \"expectedControlType\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"PreviousTab\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"f44dc94d-f3fd-4067-a224-fe36e81c56fa\",\r\n                    \"expectedControlType\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"NextTab\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"edd7f6fc-9027-43ca-b55d-0734f9cb7b7c\",\r\n                    \"expectedControlType\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"DebugMenu\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"c75c0ab2-d8e1-4e9b-9bcf-0914544af8d4\",\r\n                    \"expectedControlType\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                }\r\n            ],\r\n            \"bindings\": [\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"a1000000-0000-4000-8000-000000000005\",\r\n                    \"path\": \"<Pointer>/position\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Position\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"a1000000-0000-4000-8000-000000000006\",\r\n                    \"path\": \"<Pointer>/press\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Press\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"a1000000-0000-4000-8000-000000000007\",\r\n                    \"path\": \"<Pointer>/delta\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Delta\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"8d38be51-a4c7-4ede-90e7-4be6265249f2\",\r\n                    \"path\": \"<Keyboard>/escape\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Pause\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"4b9e2818-4b3e-4922-8714-7cd10b8b2463\",\r\n                    \"path\": \"<Keyboard>/tab\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"UpgradeBoard\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"44541903-adf6-4bd5-9aa4-efef58b093e7\",\r\n                    \"path\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"UpgradeBoard\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"5aee77ab-3c31-4ec1-9f77-fbd5beaede1e\",\r\n                    \"path\": \"<Gamepad>/start\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Pause\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"fbd21c15-d494-4d0c-9df2-07ac7cd5d9a4\",\r\n                    \"path\": \"<Gamepad>/select\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"UpgradeBoard\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"be804f14-c5fd-4d59-9806-3ed034cd7f82\",\r\n                    \"path\": \"<Gamepad>/buttonEast\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Back\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"79d4bc2a-b415-4eda-8f4a-27c930e415b6\",\r\n                    \"path\": \"<Gamepad>/leftShoulder\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"PreviousTab\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"a091d4b4-169f-4df6-b627-39dea45606dc\",\r\n                    \"path\": \"<Gamepad>/rightShoulder\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"NextTab\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"Q+F+J\",\r\n                    \"id\": \"537c38de-5de5-4616-86b8-cd1593791dbb\",\r\n                    \"path\": \"ButtonWithTwoModifiers(modifiersOrder=2)\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"DebugMenu\",\r\n                    \"isComposite\": true,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"modifier1\",\r\n                    \"id\": \"a9aaa120-72be-4a52-9691-d77e3d25440d\",\r\n                    \"path\": \"<Keyboard>/q\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"DebugMenu\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"modifier2\",\r\n                    \"id\": \"6d74f03c-57fb-43ad-8bde-85f7add5d5ee\",\r\n                    \"path\": \"<Keyboard>/f\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"DebugMenu\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"button\",\r\n                    \"id\": \"5f21e49b-b018-446e-ac9a-90b3c7400b53\",\r\n                    \"path\": \"<Keyboard>/j\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"DebugMenu\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                }\r\n            ]\r\n        }\r\n    ],\r\n    \"controlSchemes\": [\r\n        {\r\n            \"name\": \"Keyboard&Mouse\",\r\n            \"bindingGroup\": \"Keyboard&Mouse\",\r\n            \"devices\": [\r\n                {\r\n                    \"devicePath\": \"<Keyboard>\",\r\n                    \"isOptional\": false,\r\n                    \"isOR\": false\r\n                },\r\n                {\r\n                    \"devicePath\": \"<Mouse>\",\r\n                    \"isOptional\": false,\r\n                    \"isOR\": false\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"Gamepad\",\r\n            \"bindingGroup\": \"Gamepad\",\r\n            \"devices\": [\r\n                {\r\n                    \"devicePath\": \"<Gamepad>\",\r\n                    \"isOptional\": false,\r\n                    \"isOR\": false\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"Touch\",\r\n            \"bindingGroup\": \"Touch\",\r\n            \"devices\": [\r\n                {\r\n                    \"devicePath\": \"<Touchscreen>\",\r\n                    \"isOptional\": false,\r\n                    \"isOR\": false\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"Joystick\",\r\n            \"bindingGroup\": \"Joystick\",\r\n            \"devices\": [\r\n                {\r\n                    \"devicePath\": \"<Joystick>\",\r\n                    \"isOptional\": false,\r\n                    \"isOR\": false\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"XR\",\r\n            \"bindingGroup\": \"XR\",\r\n            \"devices\": [\r\n                {\r\n                    \"devicePath\": \"<XRController>\",\r\n                    \"isOptional\": false,\r\n                    \"isOR\": false\r\n                }\r\n            ]\r\n        }\r\n    ]\r\n}");
			m_Player = asset.FindActionMap("Player", throwIfNotFound: true);
			m_Player_Move = m_Player.FindAction("Move", throwIfNotFound: true);
			m_Player_Look = m_Player.FindAction("Look", throwIfNotFound: true);
			m_Player_PrimaryAction = m_Player.FindAction("PrimaryAction", throwIfNotFound: true);
			m_Player_Zoom = m_Player.FindAction("Zoom", throwIfNotFound: true);
			m_Player_Drop = m_Player.FindAction("Drop", throwIfNotFound: true);
			m_Player_Interact = m_Player.FindAction("Interact", throwIfNotFound: true);
			m_Player_Crouch = m_Player.FindAction("Crouch", throwIfNotFound: true);
			m_Player_Jump = m_Player.FindAction("Jump", throwIfNotFound: true);
			m_Player_Previous = m_Player.FindAction("Previous", throwIfNotFound: true);
			m_Player_Next = m_Player.FindAction("Next", throwIfNotFound: true);
			m_Player_Sprint = m_Player.FindAction("Sprint", throwIfNotFound: true);
			m_UI = asset.FindActionMap("UI", throwIfNotFound: true);
			m_UI_Navigate = m_UI.FindAction("Navigate", throwIfNotFound: true);
			m_UI_Submit = m_UI.FindAction("Submit", throwIfNotFound: true);
			m_UI_Cancel = m_UI.FindAction("Cancel", throwIfNotFound: true);
			m_UI_Point = m_UI.FindAction("Point", throwIfNotFound: true);
			m_UI_Click = m_UI.FindAction("Click", throwIfNotFound: true);
			m_UI_RightClick = m_UI.FindAction("RightClick", throwIfNotFound: true);
			m_UI_MiddleClick = m_UI.FindAction("MiddleClick", throwIfNotFound: true);
			m_UI_ScrollWheel = m_UI.FindAction("ScrollWheel", throwIfNotFound: true);
			m_UI_TrackedDevicePosition = m_UI.FindAction("TrackedDevicePosition", throwIfNotFound: true);
			m_UI_TrackedDeviceOrientation = m_UI.FindAction("TrackedDeviceOrientation", throwIfNotFound: true);
			m_Gameplay = asset.FindActionMap("Gameplay", throwIfNotFound: true);
			m_Gameplay_Position = m_Gameplay.FindAction("Position", throwIfNotFound: true);
			m_Gameplay_Press = m_Gameplay.FindAction("Press", throwIfNotFound: true);
			m_Gameplay_Delta = m_Gameplay.FindAction("Delta", throwIfNotFound: true);
			m_Gameplay_Pause = m_Gameplay.FindAction("Pause", throwIfNotFound: true);
			m_Gameplay_UpgradeBoard = m_Gameplay.FindAction("UpgradeBoard", throwIfNotFound: true);
			m_Gameplay_Back = m_Gameplay.FindAction("Back", throwIfNotFound: true);
			m_Gameplay_PreviousTab = m_Gameplay.FindAction("PreviousTab", throwIfNotFound: true);
			m_Gameplay_NextTab = m_Gameplay.FindAction("NextTab", throwIfNotFound: true);
			m_Gameplay_DebugMenu = m_Gameplay.FindAction("DebugMenu", throwIfNotFound: true);
		}

		~InputSystemActions()
		{
		}

		public void Dispose()
		{
			UnityEngine.Object.Destroy(asset);
		}

		public bool Contains(InputAction action)
		{
			return asset.Contains(action);
		}

		public IEnumerator<InputAction> GetEnumerator()
		{
			return asset.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void Enable()
		{
			asset.Enable();
		}

		public void Disable()
		{
			asset.Disable();
		}

		public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
		{
			return asset.FindAction(actionNameOrId, throwIfNotFound);
		}

		public int FindBinding(InputBinding bindingMask, out InputAction action)
		{
			return asset.FindBinding(bindingMask, out action);
		}
	}
}
