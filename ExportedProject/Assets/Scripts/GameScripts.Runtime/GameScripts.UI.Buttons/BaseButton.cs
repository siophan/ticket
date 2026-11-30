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

		public bool isInteractive = true;

		public bool dragCheck = true; // [recovered] ctor sets isInteractive and dragCheck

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
				// [recovered]
				m_OnClickUp = (Action)Delegate.Combine(m_OnClickUp, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnClickUp = (Action)Delegate.Remove(m_OnClickUp, value);
			}
		}

		public event Action OnClickDown
		{
			[CompilerGenerated]
			add
			{
				// [recovered]
				m_OnClickDown = (Action)Delegate.Combine(m_OnClickDown, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnClickDown = (Action)Delegate.Remove(m_OnClickDown, value);
			}
		}

		public event Action OnClickUpInactive
		{
			[CompilerGenerated]
			add
			{
				// [recovered]
				m_OnClickUpInactive = (Action)Delegate.Combine(m_OnClickUpInactive, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnClickUpInactive = (Action)Delegate.Remove(m_OnClickUpInactive, value);
			}
		}

		public event Action<bool> OnIntractabilityChanged
		{
			[CompilerGenerated]
			add
			{
				// [recovered]
				m_OnIntractabilityChanged = (Action<bool>)Delegate.Combine(m_OnIntractabilityChanged, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnIntractabilityChanged = (Action<bool>)Delegate.Remove(m_OnIntractabilityChanged, value);
			}
		}

		protected override void Awake()
		{
			// [recovered]
			base.Awake();
			if (!isInitialized)
			{
				isInitialized = true;
				OnInitialize();
			}
			if (Application.isPlaying)
			{
				enabled = true;
			}
		}

		private void TryInitialize()
		{
			// [recovered]
			if (!isInitialized)
			{
				isInitialized = true;
				OnInitialize();
			}
		}

		protected virtual void OnInitialize()
		{
			// [recovered] (flips the flag first; the To* overrides apply the visual state)
			if (isInteractive)
			{
				isInteractive = false;
				ToInteractive();
			}
			else
			{
				isInteractive = true;
				ToNonInteractive();
			}
		}

		private void InitializeInteractivity()
		{
			// [recovered]
			if (isInteractive)
			{
				isInteractive = false;
				ToInteractive();
			}
			else
			{
				isInteractive = true;
				ToNonInteractive();
			}
		}

		public void SetScrollRect(ScrollRect scrollRect)
		{
			// [recovered]
			parentScrollRect = scrollRect;
		}

		public override void OnPointerDown(PointerEventData eventData)
		{
			// [recovered]
			PointerDown();
		}

		public override void OnPointerExit(PointerEventData eventData)
		{
			// [recovered]
			isHovered = false;
		}

		public override void OnPointerUp(PointerEventData eventData)
		{
			// [recovered]
			Release();
		}

		public void OnSubmit(BaseEventData eventData)
		{
			// [recovered]
			PointerDown();
			Release();
		}

		public void Press()
		{
			// [recovered]
			PointerDown();
			Release();
		}

		protected virtual void Release()
		{
			// [recovered]
			PointerUp();
		}

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
			// [recovered] intentionally empty (suppresses Selectable transitions)
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			// [recovered]
			if (parentScrollRect != null && parentScrollRect.gameObject.activeInHierarchy)
			{
				parentScrollRect.OnBeginDrag(eventData);
			}
		}

		public void OnDrag(PointerEventData eventData)
		{
			// [recovered]
			if (dragCheck)
			{
				isDragged = true;
			}
			if (parentScrollRect != null && parentScrollRect.gameObject.activeInHierarchy)
			{
				parentScrollRect.OnDrag(eventData);
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			// [recovered]
			if (parentScrollRect != null && parentScrollRect.gameObject.activeInHierarchy)
			{
				parentScrollRect.OnEndDrag(eventData);
			}
		}

		private void InvokeUpEvent()
		{
			// [recovered]
			IsClicked = true;
			m_OnClickUp?.Invoke();
		}

		protected virtual void PointerDown()
		{
			// [recovered]
			isHovered = true;
			IsClicked = false;
			if (isInteractive)
			{
				Down();
				m_OnClickDown?.Invoke();
			}
		}

		protected virtual void PointerUp()
		{
			// [recovered]
			if (!isInteractive)
			{
				if (!isHovered)
				{
					FailedUp();
					return;
				}
				if (!isDragged)
				{
					m_OnClickUpInactive?.Invoke();
					return;
				}
			}
			if (!isHovered || isDragged)
			{
				FailedUp();
				return;
			}
			Up();
			IsClicked = true;
			m_OnClickUp?.Invoke();
		}

		protected abstract void Down();

		protected abstract void Up();

		protected abstract void FailedUp();

		protected virtual void ToInteractive()
		{
			// [recovered]
			if (!isInitialized)
			{
				isInitialized = true;
				OnInitialize();
			}
			isInteractive = true;
			m_OnIntractabilityChanged?.Invoke(true);
		}

		protected virtual void ToNonInteractive()
		{
			// [recovered]
			if (!isInitialized)
			{
				isInitialized = true;
				OnInitialize();
			}
			isInteractive = false;
			m_OnIntractabilityChanged?.Invoke(false);
		}
	}
}
