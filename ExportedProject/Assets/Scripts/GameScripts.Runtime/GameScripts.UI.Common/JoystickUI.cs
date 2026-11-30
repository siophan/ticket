using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.InputService;
using GameScripts.Services.InputService.Recognizers;
using GameScripts.Utilities.Extensions;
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
		private float radius = 1f;

		[SerializeField]
		private bool alwaysVisible;

		[SerializeField]
		private float popupScale = 1.02f;

		[SerializeField]
		private float popupDuration = 0.3f;

		private IUIService uiFactory;

		private IInputService inputService;

		private Tween popTween;

		private bool isFirstClickOnScene;

		private ICameraService cameraService;

		[Inject]
		private void Construct(IUIService uiFactory, IInputService inputService, ICameraService cameraService) // [recovered]
		{
			this.cameraService = cameraService;
			this.uiFactory = uiFactory;
			this.inputService = inputService;
		}

		private void Start() // [recovered]
		{
			if (alwaysVisible)
			{
				outline.gameObject.SetActive(true);
				point.gameObject.SetActive(true);
			}
		}

		private void OnEnable() // [recovered]
		{
			if (!alwaysVisible)
			{
				outline.gameObject.SetActive(false);
				point.gameObject.SetActive(false);
			}
		}

		private void OnDisable() // [recovered]
		{
			if (alwaysVisible)
			{
				ResetPosition();
			}
		}

		private void Update() // [recovered] (IInputService slot 5 = Pointer)
		{
			TryRegisterFirstClickOnScene();
			if (isFirstClickOnScene)
			{
				PointerTracker pointer = inputService.Pointer;
				if (pointer.PointerDown && !pointer.PressStartedOverUI)
				{
					if (!alwaysVisible)
					{
						Show();
					}
					else
					{
						SetTouchPosition();
					}
					PopAnimation();
					return;
				}
			}
			if (inputService.Pointer.PointerUp)
			{
				if (!alwaysVisible)
				{
					Hide();
					RemoveFirstClickOnScene();
				}
				else
				{
					ResetPosition();
					PopAnimation();
					RemoveFirstClickOnScene();
				}
			}
		}

		private void FixedUpdate() // [recovered]
		{
			if (isFirstClickOnScene && inputService.Pointer.IsPressed)
			{
				Transform pointTransform = point.transform;
				Vector3 center = outline.transform.position;
				pointTransform.position = GeometryExtensions.ClosestPointOnSphere(center, GetTouchPosition(), radius);
			}
		}

		private void Show() // [recovered]
		{
			outline.gameObject.SetActive(true);
			point.gameObject.SetActive(true);
		}

		private void Hide() // [recovered]
		{
			outline.gameObject.SetActive(false);
			point.gameObject.SetActive(false);
		}

		private void SetTouchPosition() // [recovered]
		{
			Transform outlineTransform = outline.transform;
			Transform pointTransform = point.transform;
			Vector3 touchPosition = GetTouchPosition();
			pointTransform.position = touchPosition;
			outlineTransform.position = touchPosition;
		}

		private void ResetPosition() // [recovered]
		{
			point.anchoredPosition = Vector2.zero;
			outline.anchoredPosition = Vector2.zero;
		}

		private Vector3 GetTouchPosition() // [recovered] (ICameraService slot 1 = UICamera, IUIService slot 6 = UI)
		{
			Transform cameraTransform = cameraService.UICamera.transform;
			Vector2 pointerPosition = inputService.Pointer.PointerPosition;
			float planeDistance = uiFactory.UI.Canvas.planeDistance;
			Vector3 local = inputService.ScreenToLocalCameraPosition(pointerPosition, planeDistance, cameraService.UICamera);
			return cameraTransform.TransformPoint(local);
		}

		private void TryRegisterFirstClickOnScene() // [recovered]
		{
			if (!isFirstClickOnScene)
			{
				PointerTracker pointer = inputService.Pointer;
				if (pointer.PointerDown && !pointer.PressStartedOverUI)
				{
					isFirstClickOnScene = true;
				}
			}
		}

		private void RemoveFirstClickOnScene() // [recovered]
		{
			isFirstClickOnScene = false;
		}

		private void PopAnimation() // [recovered]
		{
			float duration = popupDuration * 0.5f;
			if (popTween != null)
			{
				popTween.Kill();
			}
			popTween = DOTween.Sequence()
				.Append(outline.DOScale(popupScale, duration))
				.Join(point.DOScale(popupScale, duration))
				.Append(outline.DOScale(1f, duration))
				.Join(point.DOScale(1f, duration));
		}
	}
}
