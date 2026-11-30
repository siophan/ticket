using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.SettingsService;
using UnityEngine;

namespace GameScripts.Players
{
	public class PlayerLook : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Transform head;

		private IInputService inputService;

		private ISettingsService settingsService;

		private PlayerConfig config;

		private float pitch;

		public bool IsLookInputEnabled { get; private set; } = true; // [recovered]

		public Vector3 EyePosition => head.position; // [recovered]

		public Quaternion EyeRotation => head.rotation; // [recovered]

		// [recovered] mouse + stick delta in degrees this frame (GetMouseLookDelta inlined)
		public Vector2 LookDelta => GetMouseLookDelta() + GetStickLookDelta();

		[Inject]
		private void Construct(IInputService inputService, IConfigsProvider configsProvider, ISettingsService settingsService) // [recovered]
		{
			this.inputService = inputService;
			this.settingsService = settingsService;
			config = configsProvider.GetConfig<PlayerConfig>();
		}

		private void Update() // [recovered]
		{
			if (IsLookInputEnabled)
			{
				RotateByLookInput();
			}
		}

		public void EnableLookInput() // [recovered]
		{
			IsLookInputEnabled = true;
		}

		public void DisableLookInput() // [recovered]
		{
			IsLookInputEnabled = false;
		}

		public void LookStraightAhead() // [recovered]
		{
			pitch = 0f;
			head.localRotation = Quaternion.identity;
		}

		// [recovered] yaw the body toward the flattened direction, pitch the head toward it, both by share
		public void TurnToward(Vector3 direction, float share)
		{
			Vector3 flat = Vector3.ProjectOnPlane(direction, Vector3.up);
			Quaternion yaw = Quaternion.LookRotation(flat, Vector3.up);
			transform.rotation = Quaternion.Slerp(transform.rotation, yaw, share);
			Vector3 normalized = direction.normalized;
			float targetPitch = Mathf.Clamp(-Mathf.Asin(normalized.y) * Mathf.Rad2Deg, -config.PitchLimit, config.PitchLimit);
			pitch += (targetPitch - pitch) * Mathf.Clamp01(share);
			head.localRotation = Quaternion.Euler(pitch, 0f, 0f);
		}

		// [recovered] (GetMouseLookDelta inlined in the original)
		private void RotateByLookInput()
		{
			Vector2 delta = GetMouseLookDelta() + GetStickLookDelta();
			transform.Rotate(0f, delta.x, 0f);
			pitch = Mathf.Clamp(pitch - delta.y, -config.PitchLimit, config.PitchLimit);
			head.localRotation = Quaternion.Euler(pitch, 0f, 0f);
		}

		// [recovered:inferred] lost interface calls: inputService.LookDelta, GetValue(LookSensitivity), IsOn(InvertLookX), IsOn(InvertLookY) (order of the two inverts assumed)
		private Vector2 GetMouseLookDelta()
		{
			Vector2 delta = inputService.LookDelta * (config.LookSensitivity * settingsService.GetValue(SettingId.LookSensitivity));
			if (settingsService.IsOn(SettingId.InvertLookX))
			{
				delta.x = -delta.x;
			}
			if (settingsService.IsOn(SettingId.InvertLookY))
			{
				delta.y = -delta.y;
			}
			return delta;
		}

		// [recovered:inferred] lost calls: inputService.LookStick, GetValue(GamepadLookSensitivityX/Y) (deg/s), IsOn(InvertGamepadLookX/Y)
		private Vector2 GetStickLookDelta()
		{
			Vector2 stick = inputService.LookStick;
			if (stick == Vector2.zero)
			{
				return Vector2.zero;
			}
			float sensitivityX = settingsService.GetValue(SettingId.GamepadLookSensitivityX);
			float sensitivityY = settingsService.GetValue(SettingId.GamepadLookSensitivityY);
			float deltaTime = Time.deltaTime;
			Vector2 delta = new Vector2(stick.x * sensitivityX * deltaTime, stick.y * sensitivityY * deltaTime);
			if (settingsService.IsOn(SettingId.InvertGamepadLookX))
			{
				delta.x = -delta.x;
			}
			if (settingsService.IsOn(SettingId.InvertGamepadLookY))
			{
				delta.y = -delta.y;
			}
			return delta;
		}
	}
}
