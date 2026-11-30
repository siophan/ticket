using UnityEngine;

namespace GameScripts.Utilities.Common;

public class CameraFovSnapper : MonoBehaviour
{
	private Camera sourceCamera;

	private Camera currentCamera;

	private void Awake()
	{
		Camera component = GetComponent<Camera>();
		currentCamera = component;
	}

	private void Update()
	{
		float fieldOfView = sourceCamera.fieldOfView;
		currentCamera.fieldOfView = fieldOfView;
	}
}
