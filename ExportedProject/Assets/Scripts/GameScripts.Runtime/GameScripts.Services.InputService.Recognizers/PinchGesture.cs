using GameScripts.Configs;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace GameScripts.Services.InputService.Recognizers
{
	public class PinchGesture
	{
		private readonly InputConfig config;

		public float ScaleDelta { get; private set; }

		// [recovered]
		public PinchGesture(InputConfig config)
		{
			this.config = config;
		}

		// [recovered] sign of the pinch delta (current - previous distance) inferred; subtraction lost in Cpp2IL.
		public void Update()
		{
			ScaleDelta = 0f;
			if (TryGetTwoTouches(out TouchControl first, out TouchControl second))
			{
				Vector2 firstPosition = first.position.ReadValue();
				Vector2 secondPosition = second.position.ReadValue();
				Vector2 firstPrevious = firstPosition - first.delta.ReadValue();
				Vector2 secondPrevious = secondPosition - second.delta.ReadValue();
				float previousDistance = Vector2.Distance(firstPrevious, secondPrevious);
				float currentDistance = Vector2.Distance(firstPosition, secondPosition);
				ScaleDelta = (currentDistance - previousDistance) * config.ZoomPinchSpeed;
				return;
			}
			if (Mouse.current != null)
			{
				float scroll = Mouse.current.scroll.ReadValue().y;
				if (Mathf.Abs(scroll) > 0.01f)
				{
					ScaleDelta = scroll * 0.01f * config.ZoomWheelSpeed;
				}
			}
		}

		// [recovered]
		private static bool TryGetTwoTouches(out TouchControl first, out TouchControl second)
		{
			first = null;
			second = null;
			Touchscreen touchscreen = Touchscreen.current;
			if (touchscreen == null)
			{
				return false;
			}
			foreach (TouchControl touch in touchscreen.touches)
			{
				if (!touch.isInProgress)
				{
					continue;
				}
				if (first != null)
				{
					second = touch;
					return true;
				}
				first = touch;
			}
			return false;
		}
	}
}
