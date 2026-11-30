using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class JoystickUI : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private RectTransform outline;

		[SerializeField]
		private RectTransform point;

		[SerializeField]
		private float radius;

		[SerializeField]
		private bool alwaysVisible;

		[SerializeField]
		private float popupScale;

		[SerializeField]
		private float popupDuration;

		private IUIService uiFactory;

		private IInputService inputService;

		private Tween popTween;

		private bool isFirstClickOnScene;

		private ICameraService cameraService;

		[Inject]
		private void Construct(IUIService uiFactory, IInputService inputService, ICameraService cameraService)
		{
		}

		private void Start()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void FixedUpdate()
		{
		}

		private void Show()
		{
		}

		private void Hide()
		{
		}

		private void SetTouchPosition()
		{
		}

		private void ResetPosition()
		{
		}

		private Vector3 GetTouchPosition()
		{
			return default;
		}

		private void TryRegisterFirstClickOnScene()
		{
		}

		private void RemoveFirstClickOnScene()
		{
		}

		private void PopAnimation()
		{
		}
	}
}
