using GameScripts.Core.Services;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Common
{
	public class LookAtCamera : MonoBehaviour
	{
		private ICameraService cameraService;

		// [recovered]
		private void Start()
		{
			cameraService = ServicesProvider.Instance.GetService<ICameraService>();
		}

		// [recovered:inferred] direction sign lost; faces the camera (camera position minus own position)
		private void Update()
		{
			Vector3 cameraPosition = cameraService.MainCamera.transform.position;
			Vector3 position = transform.position;
			transform.rotation = Quaternion.LookRotation(cameraPosition - position, Vector3.up);
		}
	}
}
