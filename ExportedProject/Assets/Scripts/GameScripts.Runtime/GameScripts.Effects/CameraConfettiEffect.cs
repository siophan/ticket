using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Effects
{
	public class CameraConfettiEffect : MonoBehaviour, IInjectable
	{
		private ICameraService cameraService;

		[Inject]
		private void Construct(ICameraService cameraService)
		{
			this.cameraService = cameraService; // [recovered]
		}

		// [recovered]
		private void Start()
		{
			SnapToCamera();
		}

		// [recovered] (ICameraService slot 1 = UICamera)
		private void SnapToCamera()
		{
			transform.SetParent(cameraService.UICamera.transform, worldPositionStays: false);
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
		}
	}
}
