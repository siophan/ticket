using UnityEngine;

namespace GameScripts.Utilities.Common
{
	[RequireComponent(typeof(Camera))]
	public class CameraFovSnapper : MonoBehaviour
	{
		[SerializeField]
		private Camera sourceCamera;

		private Camera currentCamera;

		// [recovered]
		private void Awake()
		{
			currentCamera = GetComponent<Camera>();
		}

		// [recovered]
		private void Update()
		{
			currentCamera.fieldOfView = sourceCamera.fieldOfView;
		}
	}
}
