using System;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.InputService.Recognizers;
using UnityEngine;

namespace GameScripts.Services.InputService
{
	public interface IInputService : IService, IInjectable
	{
		ControlScheme CurrentControlScheme { get; }

		bool IsUsingGamepad { get; }

		GamepadStyle CurrentGamepadStyle { get; }

		PointerTracker Pointer { get; }

		SwipeRecognizer Swipe { get; }

		VirtualJoystick Joystick { get; }

		DragGesture Drag { get; }

		PinchGesture Pinch { get; }

		PointerWorldProjector WorldProjector { get; }

		Vector2 MoveAxis { get; }

		Vector2 LookDelta { get; }

		Vector2 LookStick { get; }

		Vector2 CursorStick { get; }

		bool IsTouchpadTouched { get; }

		bool WasTouchpadTouchedThisFrame { get; }

		Vector2 TouchpadDelta { get; }

		bool WasJumpPressedThisFrame { get; }

		bool IsRunPressed { get; }

		bool WasRunPressedThisFrame { get; }

		bool WasPrimaryActionPressedThisFrame { get; }

		bool IsPrimaryActionPressed { get; }

		bool WasDropPressedThisFrame { get; }

		bool IsDropPressed { get; }

		bool IsZoomPressed { get; }

		bool IsPlayerInputEnabled { get; }

		bool WasPausePressedThisFrame { get; }

		bool WasUpgradeBoardPressedThisFrame { get; }

		bool WasBackPressedThisFrame { get; }

		bool WasPreviousTabPressedThisFrame { get; }

		bool WasNextTabPressedThisFrame { get; }

		bool WasDebugMenuPressedThisFrame { get; }

		bool IsRebinding { get; }

		event Action<ControlScheme> OnSchemeChanged;

		event Action OnBindingsChanged;

		string GetBindingPath(Guid actionId, string compositePart, int slot, ControlScheme scheme);

		string GetFirstBindingPath(Guid actionId);

		string GetGamepadBindingPath(Guid actionId);

		bool IsRebound(Guid actionId);

		void StartRebinding(Guid actionId, string compositePart, int slot, ControlScheme scheme, Action onFinished);

		void CancelRebinding();

		void ResetBindings(ControlScheme scheme);

		void Initialize();

		void EnableUIInput();

		void DisableUIInput();

		void EnableUINavigation();

		void DisableUINavigation();

		void EnablePlayerInput();

		void DisablePlayerInput();

		void FreezePlayerInput();

		Vector3 ScreenToLocalCameraPosition(Vector3 screenPoint, float zDistance, Camera camera);
	}
}
