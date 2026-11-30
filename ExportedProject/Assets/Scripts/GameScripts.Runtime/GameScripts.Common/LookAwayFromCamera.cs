using GameScripts.Core.Services;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Common
{
	public class LookAwayFromCamera : MonoBehaviour
	{
		private ICameraService cameraService;

		// [recovered]
		private void Start()
		{
			cameraService = ServicesProvider.Instance.GetService<ICameraService>();
		}

		// [recovered:inferred] euler arithmetic garbled; yaw-only rotation facing away from the camera on the XZ plane
		private void Update()
		{
			if ((bool)cameraService.MainCamera)
			{
				Vector3 position = transform.position;
				Vector3 cameraPosition = cameraService.MainCamera.transform.position;
				Vector3 direction = new Vector3(position.x - cameraPosition.x, 0f, position.z - cameraPosition.z);
				Quaternion lookRotation = Quaternion.LookRotation(direction, Vector3.up);
				transform.rotation = Quaternion.Euler(0f, lookRotation.eulerAngles.y, 0f);
			}
		}
	}
}
