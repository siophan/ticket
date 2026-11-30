using GameScripts.Core.Services;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Common
{
	public class LookAsCamera : MonoBehaviour
	{
		private ICameraService cameraService;

		// [recovered]
		private void Start()
		{
			cameraService = ServicesProvider.Instance.GetService<ICameraService>();
		}

		// [recovered]
		private void Update()
		{
			Transform cameraTransform = cameraService.MainCamera.transform;
			transform.rotation = Quaternion.LookRotation(cameraTransform.forward, Vector3.up);
		}
	}
}
