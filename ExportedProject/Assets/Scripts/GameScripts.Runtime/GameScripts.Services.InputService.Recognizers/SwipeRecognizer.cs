using System;
using GameScripts.Configs;
using UnityEngine;

namespace GameScripts.Services.InputService.Recognizers
{
	public class SwipeRecognizer
	{
		private readonly PointerTracker pointer;

		private readonly InputConfig config;

		private bool performed;

		public event Action<Vector2> OnSwipe;

		// [recovered]
		public SwipeRecognizer(PointerTracker pointer, InputConfig config)
		{
			this.pointer = pointer;
			this.config = config;
		}

		// [recovered] invoke argument inferred as PointerDelta.normalized (inlined sqrt before the call).
		public void Update()
		{
			if (pointer.IsPressed && !pointer.PressStartedOverUI)
			{
				if (performed)
				{
					return;
				}
				Vector2 delta = pointer.PointerDelta;
				if (delta.sqrMagnitude > config.SwipeMinDistance * config.SwipeMinDistance)
				{
					performed = true;
					this.OnSwipe?.Invoke(delta.normalized);
				}
			}
			else
			{
				performed = false;
			}
		}
	}
}
