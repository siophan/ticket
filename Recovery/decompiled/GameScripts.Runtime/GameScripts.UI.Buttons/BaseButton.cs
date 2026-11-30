using System;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons;

public abstract class BaseButton : Selectable, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, ISubmitHandler
{
	public ScrollRect parentScrollRect;

	public bool isInteractive = true;

	public bool dragCheck;

	private bool isInitialized;

	protected bool isHovered;

	protected bool isDragged;

	private bool IsClicked__BackingField;

	private Action m_OnClickUp;

	private Action m_OnClickDown;

	private Action m_OnClickUpInactive;

	private Action<bool> m_OnIntractabilityChanged;

	public bool IsClicked
	{
		get
		{
			return IsClicked__BackingField;
		}
		protected set
		{
			IsClicked__BackingField = value;
		}
	}

	public event Action OnClickUp
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnClickUp;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnClickUp;
				Delegate obj4;
				if ((object)obj == this.m_OnClickUp)
				{
					this.m_OnClickUp = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnClickUp;
				}
				object obj5 = this + 272;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnClickUp;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnClickUp;
				Delegate obj4;
				if ((object)obj == this.m_OnClickUp)
				{
					this.m_OnClickUp = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnClickUp;
				}
				object obj5 = this + 272;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public event Action OnClickDown
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnClickDown;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnClickDown;
				Delegate obj4;
				if ((object)obj == this.m_OnClickDown)
				{
					this.m_OnClickDown = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnClickDown;
				}
				object obj5 = this + 280;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnClickDown;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnClickDown;
				Delegate obj4;
				if ((object)obj == this.m_OnClickDown)
				{
					this.m_OnClickDown = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnClickDown;
				}
				object obj5 = this + 280;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public event Action OnClickUpInactive
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnClickUpInactive;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnClickUpInactive;
				Delegate obj4;
				if ((object)obj == this.m_OnClickUpInactive)
				{
					this.m_OnClickUpInactive = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnClickUpInactive;
				}
				object obj5 = this + 288;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnClickUpInactive;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnClickUpInactive;
				Delegate obj4;
				if ((object)obj == this.m_OnClickUpInactive)
				{
					this.m_OnClickUpInactive = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnClickUpInactive;
				}
				object obj5 = this + 288;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public event Action<bool> OnIntractabilityChanged
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnIntractabilityChanged;
			Action<bool> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<bool> onIntractabilityChanged;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onIntractabilityChanged = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<bool>);
					onIntractabilityChanged = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnIntractabilityChanged;
				Delegate obj3;
				if ((object)obj == this.m_OnIntractabilityChanged)
				{
					this.m_OnIntractabilityChanged = onIntractabilityChanged;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnIntractabilityChanged;
				}
				object obj4 = this + 296;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnIntractabilityChanged;
			Action<bool> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<bool> onIntractabilityChanged;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onIntractabilityChanged = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<bool>);
					onIntractabilityChanged = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnIntractabilityChanged;
				Delegate obj3;
				if ((object)obj == this.m_OnIntractabilityChanged)
				{
					this.m_OnIntractabilityChanged = onIntractabilityChanged;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnIntractabilityChanged;
				}
				object obj4 = this + 296;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	protected override void Awake()
	{
		//IL_000a: Expected I, but got Obj
		base.Awake();
		if (!isInitialized)
		{
			nint num = (nint)this;
			isInitialized = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v40 @ rdx_v5 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+3E0] (should have been resolved before IL gen)");
		}
		if (Application.isPlaying)
		{
			enabled = true;
		}
	}

	private void TryInitialize()
	{
		//IL_0027: Expected I, but got Obj
		//IL_0042: Expected Obj, but got I
		//IL_0052: Expected Obj, but got I
		if (!isInitialized)
		{
			nint num = (nint)this;
			isInitialized = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+3E0]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+3E8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v1 (should have been resolved before IL gen)");
		}
	}

	protected virtual void OnInitialize()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0077: Expected Obj, but got I
		//IL_0087: Expected Obj, but got I
		//IL_0042: Expected Obj, but got I
		//IL_0052: Expected Obj, but got I
		nint num = (nint)this;
		if (!isInteractive)
		{
			isInteractive = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+460]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+468]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
		}
		isInteractive = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+450]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+458]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v21 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private void InitializeInteractivity()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0077: Expected Obj, but got I
		//IL_0087: Expected Obj, but got I
		//IL_0042: Expected Obj, but got I
		//IL_0052: Expected Obj, but got I
		nint num = (nint)this;
		if (!isInteractive)
		{
			isInteractive = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+460]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+468]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
		}
		isInteractive = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+450]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+458]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v21 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void SetScrollRect(ScrollRect scrollRect)
	{
		parentScrollRect = scrollRect;
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+400]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+408]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		isHovered = false;
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+3F0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+3F8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void OnSubmit(BaseEventData eventData)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0014: Expected I, but got Obj
		//IL_0024: Expected Obj, but got I
		//IL_0034: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+400] (should have been resolved before IL gen)");
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rdx_v3 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+3F0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rdx_v3 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+3F8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v16 @ rax_v3 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void Press()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0014: Expected I, but got Obj
		//IL_0024: Expected Obj, but got I
		//IL_0034: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+400] (should have been resolved before IL gen)");
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rdx_v3 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+3F0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rdx_v3 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+3F8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v16 @ rax_v3 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void Release()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+410]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+418]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	protected override void DoStateTransition(SelectionState state, bool instant)
	{
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		//IL_007f: Expected I, but got Obj
		if (parentScrollRect != null)
		{
			GameObject gameObject = parentScrollRect.gameObject;
			if (gameObject.activeInHierarchy)
			{
				ScrollRect scrollRect = parentScrollRect;
				nint num = (nint)scrollRect;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v159 @ r8_v3 (Il2CppClass<UnityEngine.UI.ScrollRect>)+410] (should have been resolved before IL gen)");
			}
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		//IL_008f: Expected I, but got Obj
		if (dragCheck)
		{
			isDragged = true;
		}
		if (parentScrollRect != null)
		{
			GameObject gameObject = parentScrollRect.gameObject;
			if (gameObject.activeInHierarchy)
			{
				ScrollRect scrollRect = parentScrollRect;
				nint num = (nint)scrollRect;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v169 @ r8_v3 (Il2CppClass<UnityEngine.UI.ScrollRect>)+430] (should have been resolved before IL gen)");
			}
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		//IL_007f: Expected I, but got Obj
		if (parentScrollRect != null)
		{
			GameObject gameObject = parentScrollRect.gameObject;
			if (gameObject.activeInHierarchy)
			{
				ScrollRect scrollRect = parentScrollRect;
				nint num = (nint)scrollRect;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v159 @ r8_v3 (Il2CppClass<UnityEngine.UI.ScrollRect>)+420] (should have been resolved before IL gen)");
			}
		}
	}

	private void InvokeUpEvent()
	{
		IsClicked__BackingField = true;
		Action onClickUp = this.m_OnClickUp;
		if (this.m_OnClickUp != null)
		{
			IntPtr invoke_impl = ((Delegate)onClickUp).invoke_impl;
			IntPtr method = ((Delegate)onClickUp).method;
			IntPtr method_code = ((Delegate)onClickUp).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	protected virtual void PointerDown()
	{
		//IL_003a: Expected I, but got Obj
		bool flag = !isInteractive;
		isHovered = true;
		IsClicked__BackingField = false;
		if (!flag)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v14 @ rdx_v2 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+420] (should have been resolved before IL gen)");
			Action onClickDown = this.m_OnClickDown;
			if (this.m_OnClickDown != null)
			{
				IntPtr invoke_impl = ((Delegate)onClickDown).invoke_impl;
				IntPtr method = ((Delegate)onClickDown).method;
				IntPtr method_code = ((Delegate)onClickDown).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v51 @ rax_v4 (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	protected virtual void PointerUp()
	{
		//IL_0112: Expected I, but got Obj
		//IL_0122: Expected Obj, but got I
		//IL_0132: Expected Obj, but got I
		//IL_00e9: Expected I, but got Obj
		Action action;
		if (!isInteractive)
		{
			if (!isHovered)
			{
				goto IL_010d;
			}
			if (!isDragged)
			{
				action = this.m_OnClickUpInactive;
				goto IL_013d;
			}
		}
		goto IL_00a3;
		IL_013d:
		if (action != null)
		{
			IntPtr invoke_impl = ((Delegate)action).invoke_impl;
			IntPtr method = ((Delegate)action).method;
			IntPtr method_code = ((Delegate)action).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v94 @ rax_v2 (System.IntPtr) (should have been resolved before IL gen)");
			goto IL_00a3;
		}
		return;
		IL_010d:
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdx_v3 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+440]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdx_v3 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+448]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v80 @ rax_v3 (should have been resolved before IL gen)");
		return;
		IL_00a3:
		if (!isHovered || isDragged)
		{
			goto IL_010d;
		}
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v124 @ rdx_v5 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+430] (should have been resolved before IL gen)");
		action = this.m_OnClickUp;
		IsClicked__BackingField = true;
		goto IL_013d;
	}

	protected abstract void Down();

	protected abstract void Up();

	protected abstract void FailedUp();

	protected virtual void ToInteractive()
	{
		//IL_0027: Expected I, but got Obj
		//IL_0051: Expected Obj, but got I
		//IL_0061: Expected Obj, but got I
		//IL_0071: Expected Obj, but got I
		if (!isInitialized)
		{
			nint num = (nint)this;
			isInitialized = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v15 @ rdx_v4 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+3E0] (should have been resolved before IL gen)");
		}
		Action<bool> onIntractabilityChanged = this.m_OnIntractabilityChanged;
		isInteractive = true;
		if (this.m_OnIntractabilityChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v1 (System.Action`1<System.Boolean>)+18]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v1 (System.Action`1<System.Boolean>)+28]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v1 (System.Action`1<System.Boolean>)+40]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v40 @ rax_v2 (should have been resolved before IL gen)");
		}
	}

	protected virtual void ToNonInteractive()
	{
		//IL_0027: Expected I, but got Obj
		//IL_0051: Expected Obj, but got I
		//IL_0061: Expected Obj, but got I
		//IL_0071: Expected Obj, but got I
		if (!isInitialized)
		{
			nint num = (nint)this;
			isInitialized = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v15 @ rdx_v4 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+3E0] (should have been resolved before IL gen)");
		}
		Action<bool> onIntractabilityChanged = this.m_OnIntractabilityChanged;
		isInteractive = false;
		if (this.m_OnIntractabilityChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v1 (System.Action`1<System.Boolean>)+18]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v1 (System.Action`1<System.Boolean>)+28]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v1 (System.Action`1<System.Boolean>)+40]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v40 @ rax_v2 (should have been resolved before IL gen)");
		}
	}
}
