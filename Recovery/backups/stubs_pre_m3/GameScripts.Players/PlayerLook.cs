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

		public bool IsLookInputEnabled { get; private set; }

		public Vector3 EyePosition => default;

		public Quaternion EyeRotation => default;

		public Vector2 LookDelta => default;

		[Inject]
		private void Construct(IInputService inputService, IConfigsProvider configsProvider, ISettingsService settingsService)
		{
		}

		private void Update()
		{
		}

		public void EnableLookInput()
		{
		}

		public void DisableLookInput()
		{
		}

		public void LookStraightAhead()
		{
		}

		public void TurnToward(Vector3 direction, float share)
		{
		}

		private void RotateByLookInput()
		{
		}

		private Vector2 GetMouseLookDelta()
		{
			return default;
		}

		private Vector2 GetStickLookDelta()
		{
			return default;
		}
	}
}
