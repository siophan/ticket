using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Services.CameraService
{
	public interface ICameraService : IService, IInjectable
	{
		CameraAgent MainCamera { get; }

		Camera UICamera { get; }

		bool IsViewCovered { get; }

		void AddVirtualCamera(VirtualCamera virtualCamera);

		void SelectVirtualCamera(VirtualCamera virtualCamera);

		void SelectVirtualCamera(VirtualCameraId cameraId);

		void Initialize();

		VirtualCamera GetVirtualCamera(VirtualCameraId id);

		VirtualCamera TryGetVirtualCamera(VirtualCameraId id);

		void RemoveVirtualCamera(VirtualCamera virtualCamera);

		void PlayShake(CameraShakeId moment);

		void PlayShake(CameraShakeId moment, Vector3 position);

		void AddShakeListener(CameraShakeListener listener);

		void RemoveShakeListener(CameraShakeListener listener);

		void CoverView(object source);

		void UncoverView(object source);
	}
}
