using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons
{
	public abstract class BaseButton : Selectable, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, ISubmitHandler
	{
		[SerializeField]
		public ScrollRect parentScrollRect;

		public bool isInteractive;

		public bool dragCheck;

		private bool isInitialized;

		protected bool isHovered;

		protected bool isDragged;

		[CompilerGenerated]
		private Action m_OnClickUp;

		[CompilerGenerated]
		private Action m_OnClickDown;

		[CompilerGenerated]
		private Action m_OnClickUpInactive;

		[CompilerGenerated]
		private Action<bool> m_OnIntractabilityChanged;

		public bool IsClicked { get; protected set; }

		public event Action OnClickUp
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

		public event Action OnClickDown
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

		public event Action OnClickUpInactive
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

		public event Action<bool> OnIntractabilityChanged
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

		protected override void Awake()
		{
		}

		private void TryInitialize()
		{
		}

		protected virtual void OnInitialize()
		{
		}

		private void InitializeInteractivity()
		{
		}

		public void SetScrollRect(ScrollRect scrollRect)
		{
		}

		public override void OnPointerDown(PointerEventData eventData)
		{
		}

		public override void OnPointerExit(PointerEventData eventData)
		{
		}

		public override void OnPointerUp(PointerEventData eventData)
		{
		}

		public void OnSubmit(BaseEventData eventData)
		{
		}

		public void Press()
		{
		}

		protected virtual void Release()
		{
		}

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
		}

		public void OnDrag(PointerEventData eventData)
		{
		}

		public void OnEndDrag(PointerEventData eventData)
		{
		}

		private void InvokeUpEvent()
		{
		}

		protected virtual void PointerDown()
		{
		}

		protected virtual void PointerUp()
		{
		}

		protected abstract void Down();

		protected abstract void Up();

		protected abstract void FailedUp();

		protected virtual void ToInteractive()
		{
		}

		protected virtual void ToNonInteractive()
		{
		}
	}
}
