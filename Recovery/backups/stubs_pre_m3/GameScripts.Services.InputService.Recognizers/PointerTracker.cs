using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameScripts.Services.InputService.Recognizers
{
	public class PointerTracker
	{
		[CompilerGenerated]
		private Action m_OnPointerDown;

		[CompilerGenerated]
		private Action m_OnPointerUp;

		private readonly EventSystem eventSystem;

		private readonly InputSystemActions actions;

		private readonly List<RaycastResult> uiRaycastResults;

		private PointerEventData uiPointerEventData;

		private int uiCacheFrame;

		private bool uiCacheValue;

		public Vector2 PointerPosition { get; private set; }

		public Vector2 PointerDelta { get; private set; }

		public bool PointerDown { get; private set; }

		public bool PointerUp { get; private set; }

		public bool IsPressed { get; private set; }

		public bool PressStartedOverUI { get; private set; }

		public bool IsOverUI => false;

		public event Action OnPointerDown
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnPointerUp
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public PointerTracker(EventSystem eventSystem, InputSystemActions actions)
		{
		}

		public void Update()
		{
		}
	}
}
