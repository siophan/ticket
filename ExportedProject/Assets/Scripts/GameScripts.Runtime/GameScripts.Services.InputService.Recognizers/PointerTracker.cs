using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.Services.InputService.Recognizers
{
	public class PointerTracker
	{
		private readonly EventSystem eventSystem;

		private readonly InputSystemActions actions;

		private readonly List<RaycastResult> uiRaycastResults = new List<RaycastResult>();

		private PointerEventData uiPointerEventData;

		private int uiCacheFrame = -1;

		private bool uiCacheValue;

		public Vector2 PointerPosition { get; private set; }

		public Vector2 PointerDelta { get; private set; }

		public bool PointerDown { get; private set; }

		public bool PointerUp { get; private set; }

		public bool IsPressed { get; private set; }

		public bool PressStartedOverUI { get; private set; }

		// [recovered]
		public bool IsOverUI
		{
			get
			{
				if (uiCacheFrame == Time.frameCount)
				{
					return uiCacheValue;
				}
				if (uiPointerEventData == null)
				{
					uiPointerEventData = new PointerEventData(eventSystem);
				}
				uiPointerEventData.position = PointerPosition;
				uiRaycastResults.Clear();
				eventSystem.RaycastAll(uiPointerEventData, uiRaycastResults);
				uiCacheValue = false;
				for (int i = 0; i < uiRaycastResults.Count; i++)
				{
					if (uiRaycastResults[i].module is GraphicRaycaster)
					{
						uiCacheValue = true;
						break;
					}
				}
				uiCacheFrame = Time.frameCount;
				return uiCacheValue;
			}
		}

		public event Action OnPointerDown;

		public event Action OnPointerUp;

		// [recovered]
		public PointerTracker(EventSystem eventSystem, InputSystemActions actions)
		{
			this.eventSystem = eventSystem;
			this.actions = actions;
		}

		// [recovered]
		public void Update()
		{
			PointerPosition = actions.Gameplay.Position.ReadValue<Vector2>();
			PointerDelta = actions.Gameplay.Delta.ReadValue<Vector2>();
			IsPressed = actions.Gameplay.Press.IsPressed();
			PointerDown = actions.Gameplay.Press.WasPressedThisFrame();
			PointerUp = actions.Gameplay.Press.WasReleasedThisFrame();
			if (PointerDown)
			{
				PressStartedOverUI = IsOverUI;
				this.OnPointerDown?.Invoke();
			}
			if (PointerUp)
			{
				this.OnPointerUp?.Invoke();
			}
			if (!IsPressed && !PointerUp)
			{
				PressStartedOverUI = false;
			}
		}
	}
}
