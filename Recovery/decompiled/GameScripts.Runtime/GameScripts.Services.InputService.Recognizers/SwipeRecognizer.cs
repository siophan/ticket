using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Configs;
using UnityEngine;

namespace GameScripts.Services.InputService.Recognizers;

public class SwipeRecognizer
{
	private Action<Vector2> m_OnSwipe;

	private readonly PointerTracker pointer;

	private readonly InputConfig config;

	private bool performed;

	public event Action<Vector2> OnSwipe
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSwipe;
			Action<Vector2> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<Vector2> onSwipe;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onSwipe = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<Vector2>);
					onSwipe = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnSwipe;
				Delegate obj3;
				if ((object)obj == this.m_OnSwipe)
				{
					this.m_OnSwipe = onSwipe;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnSwipe;
				}
				object obj4 = this + 16;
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
			Delegate obj = this.m_OnSwipe;
			Action<Vector2> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<Vector2> onSwipe;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onSwipe = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<Vector2>);
					onSwipe = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnSwipe;
				Delegate obj3;
				if ((object)obj == this.m_OnSwipe)
				{
					this.m_OnSwipe = onSwipe;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnSwipe;
				}
				object obj4 = this + 16;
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

	public SwipeRecognizer(PointerTracker pointer, InputConfig config)
	{
		this.pointer = pointer;
		this.config = config;
	}

	public void Update()
	{
		//IL_00a4: Expected Obj, but got I
		//IL_00bb: Expected Obj, but got VT
		//IL_00e9: Invalid comparison between Obj and F4
		PointerTracker pointerTracker = pointer;
		if (pointerTracker.IsPressed__BackingField && !pointerTracker.PressStartedOverUI__BackingField)
		{
			if (performed)
			{
				return;
			}
			InputConfig inputConfig = config;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rax_v2 (GameScripts.Services.InputService.Recognizers.PointerTracker)+1C]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rax_v2 (GameScripts.Services.InputService.Recognizers.PointerTracker)+1C]");
			object obj = num * 0;
			object obj2 = pointerTracker.PointerDelta__BackingField * pointerTracker.PointerDelta__BackingField;
			object obj3 = obj2 + obj;
			float num2 = inputConfig.SwipeMinDistance__BackingField * inputConfig.SwipeMinDistance__BackingField;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2))
			{
				Action<Vector2> onSwipe = this.m_OnSwipe;
				performed = true;
				if (this.m_OnSwipe != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AE7860");
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v27 @ rbx_v5 (System.Action`1<UnityEngine.Vector2>)+18] (should have been resolved before IL gen)");
				}
			}
		}
		else
		{
			performed = false;
		}
	}
}
