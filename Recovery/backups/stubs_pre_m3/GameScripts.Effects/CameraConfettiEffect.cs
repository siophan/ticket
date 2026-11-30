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
		}

		private void Start()
		{
		}

		private void SnapToCamera()
		{
		}
	}
}
