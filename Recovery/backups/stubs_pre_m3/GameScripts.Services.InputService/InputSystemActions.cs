using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace GameScripts.Services.InputService
{
	public class InputSystemActions : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
	{
		public struct PlayerActions
		{
			private InputSystemActions m_Wrapper;

			public InputAction Move => null;

			public InputAction Look => null;

			public InputAction PrimaryAction => null;

			public InputAction Zoom => null;

			public InputAction Drop => null;

			public InputAction Interact => null;

			public InputAction Crouch => null;

			public InputAction Jump => null;

			public InputAction Previous => null;

			public InputAction Next => null;

			public InputAction Sprint => null;

			public bool enabled => false;

			public PlayerActions(InputSystemActions wrapper)
			{
				m_Wrapper = null;
			}

			public InputActionMap Get()
			{
				return null;
			}

			public void Enable()
			{
			}

			public void Disable()
			{
			}

			public static implicit operator InputActionMap(PlayerActions set)
			{
				return null;
			}

			public void AddCallbacks(IPlayerActions instance)
			{
			}

			private void UnregisterCallbacks(IPlayerActions instance)
			{
			}

			public void RemoveCallbacks(IPlayerActions instance)
			{
			}

			public void SetCallbacks(IPlayerActions instance)
			{
			}
		}

		public struct UIActions
		{
			private InputSystemActions m_Wrapper;

			public InputAction Navigate => null;

			public InputAction Submit => null;

			public InputAction Cancel => null;

			public InputAction Point => null;

			public InputAction Click => null;

			public InputAction RightClick => null;

			public InputAction MiddleClick => null;

			public InputAction ScrollWheel => null;

			public InputAction TrackedDevicePosition => null;

			public InputAction TrackedDeviceOrientation => null;

			public bool enabled => false;

			public UIActions(InputSystemActions wrapper)
			{
				m_Wrapper = null;
			}

			public InputActionMap Get()
			{
				return null;
			}

			public void Enable()
			{
			}

			public void Disable()
			{
			}

			public static implicit operator InputActionMap(UIActions set)
			{
				return null;
			}

			public void AddCallbacks(IUIActions instance)
			{
			}

			private void UnregisterCallbacks(IUIActions instance)
			{
			}

			public void RemoveCallbacks(IUIActions instance)
			{
			}

			public void SetCallbacks(IUIActions instance)
			{
			}
		}

		public struct GameplayActions
		{
			private InputSystemActions m_Wrapper;

			public InputAction Position => null;

			public InputAction Press => null;

			public InputAction Delta => null;

			public InputAction Pause => null;

			public InputAction UpgradeBoard => null;

			public InputAction Back => null;

			public InputAction PreviousTab => null;

			public InputAction NextTab => null;

			public InputAction DebugMenu => null;

			public bool enabled => false;

			public GameplayActions(InputSystemActions wrapper)
			{
				m_Wrapper = null;
			}

			public InputActionMap Get()
			{
				return null;
			}

			public void Enable()
			{
			}

			public void Disable()
			{
			}

			public static implicit operator InputActionMap(GameplayActions set)
			{
				return null;
			}

			public void AddCallbacks(IGameplayActions instance)
			{
			}

			private void UnregisterCallbacks(IGameplayActions instance)
			{
			}

			public void RemoveCallbacks(IGameplayActions instance)
			{
			}

			public void SetCallbacks(IGameplayActions instance)
			{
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

		private List<IPlayerActions> m_PlayerActionsCallbackInterfaces;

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

		private List<IUIActions> m_UIActionsCallbackInterfaces;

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

		private List<IGameplayActions> m_GameplayActionsCallbackInterfaces;

		private readonly InputAction m_Gameplay_Position;

		private readonly InputAction m_Gameplay_Press;

		private readonly InputAction m_Gameplay_Delta;

		private readonly InputAction m_Gameplay_Pause;

		private readonly InputAction m_Gameplay_UpgradeBoard;

		private readonly InputAction m_Gameplay_Back;

		private readonly InputAction m_Gameplay_PreviousTab;

		private readonly InputAction m_Gameplay_NextTab;

		private readonly InputAction m_Gameplay_DebugMenu;

		private int m_KeyboardMouseSchemeIndex;

		private int m_GamepadSchemeIndex;

		private int m_TouchSchemeIndex;

		private int m_JoystickSchemeIndex;

		private int m_XRSchemeIndex;

		public InputActionAsset asset { get; }

		public InputBinding? bindingMask
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ReadOnlyArray<InputDevice>? devices
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ReadOnlyArray<InputControlScheme> controlSchemes => default;

		public IEnumerable<InputBinding> bindings => null;

		public PlayerActions Player => default;

		public UIActions UI => default;

		public GameplayActions Gameplay => default;

		public InputControlScheme KeyboardMouseScheme => default;

		public InputControlScheme GamepadScheme => default;

		public InputControlScheme TouchScheme => default;

		public InputControlScheme JoystickScheme => default;

		public InputControlScheme XRScheme => default;

		~InputSystemActions()
		{
		}

		public void Dispose()
		{
		}

		public bool Contains(InputAction action)
		{
			return false;
		}

		public IEnumerator<InputAction> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public void Enable()
		{
		}

		public void Disable()
		{
		}

		public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
		{
			return null;
		}

		public int FindBinding(InputBinding bindingMask, out InputAction action)
		{
			action = null;
			return 0;
		}
	}
}
