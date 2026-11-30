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
		private readonly Dictionary<VirtualCameraId, VirtualCamera> virtualCameras;

		private readonly Dictionary<CameraShakeId, float> nextShakeTimes;

		private readonly HashSet<object> viewCovers;

		private CameraShakesConfig shakesConfig;

		private ITimeService timeService;

		private CameraShakeListener shakeListener;

		public CameraAgent MainCamera { get; private set; }

		public Camera UICamera { get; private set; }

		public bool IsViewCovered => false;

		[Inject]
		private void Construct(IConfigsProvider configsProvider, ITimeService timeService)
		{
		}

		public void Initialize()
		{
		}

		public void PlayShake(CameraShakeId moment)
		{
		}

		public void PlayShake(CameraShakeId moment, Vector3 position)
		{
		}

		public void CoverView(object source)
		{
		}

		public void UncoverView(object source)
		{
		}

		public void AddShakeListener(CameraShakeListener listener)
		{
		}

		public void RemoveShakeListener(CameraShakeListener listener)
		{
		}

		private bool IsOutOfReach(CinemachineImpulseDefinition impulse, Vector3 position)
		{
			return false;
		}

		public VirtualCamera GetVirtualCamera(VirtualCameraId id)
		{
			return null;
		}

		public VirtualCamera TryGetVirtualCamera(VirtualCameraId id)
		{
			return null;
		}

		public void AddVirtualCamera(VirtualCamera virtualCamera)
		{
		}

		public void RemoveVirtualCamera(VirtualCamera virtualCamera)
		{
		}

		public void SelectVirtualCamera(VirtualCamera virtualCamera)
		{
		}

		public void SelectVirtualCamera(VirtualCameraId cameraId)
		{
		}
	}
}
