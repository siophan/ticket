using System;
using Cpp2ILInjected;
using DG.Tweening;
using UnityEngine;

namespace GameScripts.Common;

public abstract class ShowerHider : MonoBehaviour
{
	protected bool hideOnAwake;

	protected bool showAlwaysFromInitialValue;

	protected float defaultDuration = 0.2f;

	protected string tweenId;

	private bool isInitialized;

	private bool IsShown__BackingField;

	private Action m_OnShown;

	private Action m_OnHidden;

	public bool IsShown
	{
		get
		{
			return IsShown__BackingField;
		}
		private set
		{
			IsShown__BackingField = value;
		}
	}

	public float Duration => defaultDuration;

	public event Action OnShown
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnShown;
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
				bool flag3 = (object)obj == this.m_OnShown;
				Delegate obj4;
				if ((object)obj == this.m_OnShown)
				{
					this.m_OnShown = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnShown;
				}
				object obj5 = this + 56;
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
			Delegate obj = this.m_OnShown;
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
				bool flag3 = (object)obj == this.m_OnShown;
				Delegate obj4;
				if ((object)obj == this.m_OnShown)
				{
					this.m_OnShown = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnShown;
				}
				object obj5 = this + 56;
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

	public event Action OnHidden
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnHidden;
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
				bool flag3 = (object)obj == this.m_OnHidden;
				Delegate obj4;
				if ((object)obj == this.m_OnHidden)
				{
					this.m_OnHidden = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnHidden;
				}
				object obj5 = this + 64;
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
			Delegate obj = this.m_OnHidden;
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
				bool flag3 = (object)obj == this.m_OnHidden;
				Delegate obj4;
				if ((object)obj == this.m_OnHidden)
				{
					this.m_OnHidden = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnHidden;
				}
				object obj5 = this + 64;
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

	protected virtual void Awake()
	{
		//IL_0027: Expected I, but got Obj
		//IL_0037: Expected Obj, but got I
		//IL_0047: Expected Obj, but got I
		if (!isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.Common.ShowerHider>)+190]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.Common.ShowerHider>)+198]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v1 (should have been resolved before IL gen)");
		}
	}

	protected virtual void OnDestroy()
	{
		int num = DOTween.Kill(tweenId);
	}

	protected virtual void Initialize()
	{
		//IL_0055: Expected I, but got Obj
		isInitialized = true;
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
		if (hideOnAwake)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v23 @ rdx_v5 (Il2CppClass<GameScripts.Common.ShowerHider>)+1D0] (should have been resolved before IL gen)");
		}
	}

	public void TryInitialize()
	{
		//IL_0027: Expected I, but got Obj
		//IL_0037: Expected Obj, but got I
		//IL_0047: Expected Obj, but got I
		if (!isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.Common.ShowerHider>)+190]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.Common.ShowerHider>)+198]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v1 (should have been resolved before IL gen)");
		}
	}

	public void Show()
	{
		//IL_0005: Expected I, but got Obj
		//IL_001f: Expected Obj, but got I
		//IL_002f: Expected Obj, but got I
		nint num = (nint)this;
		float num2 = defaultDuration;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ r8_v1 (Il2CppClass<GameScripts.Common.ShowerHider>)+1A0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ r8_v1 (Il2CppClass<GameScripts.Common.ShowerHider>)+1A8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v3 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void Hide()
	{
		//IL_0005: Expected I, but got Obj
		//IL_001f: Expected Obj, but got I
		//IL_002f: Expected Obj, but got I
		nint num = (nint)this;
		float num2 = defaultDuration;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ r8_v1 (Il2CppClass<GameScripts.Common.ShowerHider>)+1B0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ r8_v1 (Il2CppClass<GameScripts.Common.ShowerHider>)+1B8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v3 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public virtual void Show(float duration)
	{
		//IL_0027: Expected I, but got Obj
		if (!isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v15 @ rdx_v4 (Il2CppClass<GameScripts.Common.ShowerHider>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = this.m_OnShown;
		IsShown__BackingField = true;
		if (this.m_OnShown != null)
		{
			IntPtr invoke_impl = ((Delegate)onShown).invoke_impl;
			IntPtr method = ((Delegate)onShown).method;
			IntPtr method_code = ((Delegate)onShown).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v40 @ rax_v2 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	public virtual void Hide(float duration)
	{
		//IL_0027: Expected I, but got Obj
		if (!isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v15 @ rdx_v4 (Il2CppClass<GameScripts.Common.ShowerHider>)+190] (should have been resolved before IL gen)");
		}
		Action onHidden = this.m_OnHidden;
		IsShown__BackingField = false;
		if (this.m_OnHidden != null)
		{
			IntPtr invoke_impl = ((Delegate)onHidden).invoke_impl;
			IntPtr method = ((Delegate)onHidden).method;
			IntPtr method_code = ((Delegate)onHidden).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v40 @ rax_v2 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	public virtual void ShowNow()
	{
		//IL_0027: Expected I, but got Obj
		if (!isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v15 @ rdx_v4 (Il2CppClass<GameScripts.Common.ShowerHider>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = this.m_OnShown;
		IsShown__BackingField = true;
		if (this.m_OnShown != null)
		{
			IntPtr invoke_impl = ((Delegate)onShown).invoke_impl;
			IntPtr method = ((Delegate)onShown).method;
			IntPtr method_code = ((Delegate)onShown).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v40 @ rax_v2 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	public virtual void HideNow()
	{
		//IL_0027: Expected I, but got Obj
		if (!isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v15 @ rdx_v4 (Il2CppClass<GameScripts.Common.ShowerHider>)+190] (should have been resolved before IL gen)");
		}
		Action onHidden = this.m_OnHidden;
		IsShown__BackingField = false;
		if (this.m_OnHidden != null)
		{
			IntPtr invoke_impl = ((Delegate)onHidden).invoke_impl;
			IntPtr method = ((Delegate)onHidden).method;
			IntPtr method_code = ((Delegate)onHidden).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v40 @ rax_v2 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}
}
