using System.Collections.Generic;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.TimeService;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Services.CameraService
{
	public class CameraService : ICameraService, IService, IInjectable
	{
		private readonly Dictionary<VirtualCameraId, VirtualCamera> virtualCameras = new Dictionary<VirtualCameraId, VirtualCamera>();

		private readonly Dictionary<CameraShakeId, float> nextShakeTimes = new Dictionary<CameraShakeId, float>();

		private readonly HashSet<object> viewCovers = new HashSet<object>();

		private CameraShakesConfig shakesConfig;

		private ITimeService timeService;

		private CameraShakeListener shakeListener;

		public CameraAgent MainCamera { get; private set; }

		public Camera UICamera { get; private set; }

		// [recovered]
		public bool IsViewCovered => viewCovers.Count > 0;

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, ITimeService timeService)
		{
			shakesConfig = configsProvider.GetConfig<CameraShakesConfig>();
			this.timeService = timeService;
		}

		// [recovered] (trailing unresolved call is a Dictionary<enum, ref>.Clear; virtualCameras is the only such field here)
		public void Initialize()
		{
			MainCamera = Camera.main.GetComponent<CameraAgent>();
			UICamera = MainCamera.transform.GetChild(0).GetComponent<Camera>();
			virtualCameras.Clear();
		}

		// [recovered]
		public void PlayShake(CameraShakeId moment)
		{
			PlayShake(moment, MainCamera.transform.position);
		}

		// [recovered] (IsOutOfReach inlined in the original; the unresolved bool is ITimeService.IsPaused)
		public void PlayShake(CameraShakeId moment, Vector3 position)
		{
			if (moment == CameraShakeId.None || shakeListener == null)
			{
				return;
			}
			CameraShakesConfig.ShakeConfig config = shakesConfig.GetConfig(moment);
			if (!config.Enabled || !(config.Strength > 0f))
			{
				return;
			}
			if (IsOutOfReach(config.Impulse, position))
			{
				return;
			}
			if (!config.IgnoreTimeScale && (timeService.IsPaused || viewCovers.Count > 0))
			{
				return;
			}
			float time = config.IgnoreTimeScale ? Time.unscaledTime : Time.time;
			if (nextShakeTimes.TryGetValue(moment, out float nextTime) && nextTime > time)
			{
				return;
			}
			nextShakeTimes[moment] = time + config.Cooldown;
			shakeListener.Play(config, position);
		}

		// [recovered]
		public void CoverView(object source)
		{
			viewCovers.Add(source);
		}

		// [recovered]
		public void UncoverView(object source)
		{
			viewCovers.Remove(source);
		}

		// [recovered]
		public void AddShakeListener(CameraShakeListener listener)
		{
			shakeListener = listener;
		}

		// [recovered]
		public void RemoveShakeListener(CameraShakeListener listener)
		{
			if (shakeListener == listener)
			{
				shakeListener = null;
			}
		}

		// [recovered]
		private bool IsOutOfReach(CinemachineImpulseDefinition impulse, Vector3 position)
		{
			if (impulse.ImpulseType != CinemachineImpulseDefinition.ImpulseTypes.Dissipating
				&& impulse.ImpulseType != CinemachineImpulseDefinition.ImpulseTypes.Propagating)
			{
				return false;
			}
			float distance = Vector3.Distance(MainCamera.transform.position, position);
			return !(distance < impulse.DissipationDistance);
		}

		// [recovered]
		public VirtualCamera GetVirtualCamera(VirtualCameraId id)
		{
			return virtualCameras[id];
		}

		// [recovered]
		public VirtualCamera TryGetVirtualCamera(VirtualCameraId id)
		{
			return virtualCameras.GetValueOrDefault(id);
		}

		// [recovered]
		public void AddVirtualCamera(VirtualCamera virtualCamera)
		{
			if (virtualCameras.TryGetValue(virtualCamera.Id, out VirtualCamera existing) && existing != null && existing != virtualCamera)
			{
				Debug.LogError($"CameraService already holds a virtual camera for {virtualCamera.Id}; replacing {existing.name} with {virtualCamera.name}.", virtualCamera);
			}
			virtualCameras[virtualCamera.Id] = virtualCamera;
		}

		// [recovered]
		public void RemoveVirtualCamera(VirtualCamera virtualCamera)
		{
			if (virtualCameras.TryGetValue(virtualCamera.Id, out VirtualCamera existing) && existing == virtualCamera)
			{
				virtualCameras.Remove(virtualCamera.Id);
			}
		}

		// [recovered]
		public void SelectVirtualCamera(VirtualCamera virtualCamera)
		{
			MainCamera.SetCurrentVirtualCameraPriority(4);
			foreach (VirtualCamera camera in virtualCameras.Values)
			{
				camera.SetPriority(0);
			}
			virtualCamera.SetPriority(1);
		}

		// [recovered]
		public void SelectVirtualCamera(VirtualCameraId cameraId)
		{
			foreach (VirtualCamera camera in virtualCameras.Values)
			{
				camera.SetPriority(camera.Id == cameraId ? 1 : 0);
			}
		}
	}
}
