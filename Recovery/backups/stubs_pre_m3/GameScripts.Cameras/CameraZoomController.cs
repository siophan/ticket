using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using UnityEngine;

namespace GameScripts.Cameras
{
	public class CameraZoomController : MonoBehaviour, IInjectable
	{
		private IInputService inputService;

		private ICameraService cameraService;

		private InputConfig config;

		[Inject]
		private void Construct(IInputService inputService, ICameraService cameraService, IConfigsProvider configsProvider)
		{
		}

		private void Update()
		{
		}
	}
}
