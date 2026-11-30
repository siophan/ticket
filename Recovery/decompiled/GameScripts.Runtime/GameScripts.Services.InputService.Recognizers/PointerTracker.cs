using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.Services.InputService.Recognizers;

public class PointerTracker
{
	private Vector2 PointerPosition__BackingField;

	private Vector2 PointerDelta__BackingField;

	private bool PointerDown__BackingField;

	private bool PointerUp__BackingField;

	private bool IsPressed__BackingField;

	private bool PressStartedOverUI__BackingField;

	private Action m_OnPointerDown;

	private Action m_OnPointerUp;

	private readonly EventSystem eventSystem;

	private readonly InputSystemActions actions;

	private readonly List<RaycastResult> uiRaycastResults;

	private PointerEventData uiPointerEventData;

	private int uiCacheFrame;

	private bool uiCacheValue;

	public Vector2 PointerPosition
	{
		get
		{
			Vector2 result = default;
			return result;
		}
		private set
		{
			PointerPosition__BackingField = value;
		}
	}

	public Vector2 PointerDelta
	{
		get
		{
			Vector2 result = default;
			return result;
		}
		private set
		{
			PointerDelta__BackingField = value;
		}
	}

	public bool PointerDown
	{
		get
		{
			return PointerDown__BackingField;
		}
		private set
		{
			PointerDown__BackingField = value;
		}
	}

	public bool PointerUp
	{
		get
		{
			return PointerUp__BackingField;
		}
		private set
		{
			PointerUp__BackingField = value;
		}
	}

	public bool IsPressed
	{
		get
		{
			return IsPressed__BackingField;
		}
		private set
		{
			IsPressed__BackingField = value;
		}
	}

	public bool PressStartedOverUI
	{
		get
		{
			return PressStartedOverUI__BackingField;
		}
		private set
		{
			PressStartedOverUI__BackingField = value;
		}
	}

	public bool IsOverUI
	{
		get
		{
			//IL_031b: Expected I4, but got Obj
			//IL_011c: Expected Obj, but got I
			//IL_020c: Expected I, but got Obj
			//IL_0214: Expected I, but got Obj
			//IL_0224: Expected Obj, but got I
			//IL_0260: Expected Obj, but got I
			int frameCount = Time.frameCount;
			if (uiCacheFrame != frameCount)
			{
				if (uiPointerEventData == null)
				{
					PointerEventData pointerEventData = new PointerEventData(eventSystem);
					uiPointerEventData = pointerEventData;
				}
				PointerEventData pointerEventData2 = uiPointerEventData;
				if (uiPointerEventData != null)
				{
					pointerEventData2.position__BackingField = PointerPosition__BackingField;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.InputService.Recognizers.PointerTracker)+14]");
					_ = 0;
					List<RaycastResult> list = uiRaycastResults;
					if (uiRaycastResults != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rcx_v5 (System.Collections.Generic.List`1<UnityEngine.EventSystems.RaycastResult>)+1C]");
						_ = (nint)0 + (nint)1;
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rcx_v5 (System.Collections.Generic.List`1<UnityEngine.EventSystems.RaycastResult>)+18]");
						if ((nint)0 > (nint)0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rcx_v5 (System.Collections.Generic.List`1<UnityEngine.EventSystems.RaycastResult>)+10]");
							nint num = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rcx_v5 (System.Collections.Generic.List`1<UnityEngine.EventSystems.RaycastResult>)+18]");
							Array.Clear((Array)num, 0, 0);
						}
						if ((object)eventSystem != null)
						{
							eventSystem.RaycastAll(uiPointerEventData, uiRaycastResults);
							List<RaycastResult> list2 = uiRaycastResults;
							uiCacheValue = false;
							bool flag = uiRaycastResults == null;
							bool flag2 = false;
							bool flag3 = false;
							if (!flag)
							{
								while (true)
								{
									bool flag4 = flag3;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ rax_v11 (System.Collections.Generic.List`1<UnityEngine.EventSystems.RaycastResult>)+18]");
									if ((nint)(flag4 ? 1 : 0) < (nint)0)
									{
										if (uiRaycastResults == null)
										{
											break;
										}
										RaycastResult raycastResult = uiRaycastResults.get_Item(flag2 ? 1 : 0);
										BaseRaycaster module = raycastResult.module;
										if ((object)raycastResult.module != null)
										{
											nint num2 = (nint)typeof(GraphicRaycaster);
											nint num3 = (nint)module;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ rdx_v9 (Il2CppClass<UnityEngine.UI.GraphicRaycaster>)+128]");
											object obj = 0;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ r8_v9 (Il2CppClass<UnityEngine.EventSystems.BaseRaycaster>)+128]");
											nint num4 = 0;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ rdx_v9 (Il2CppClass<UnityEngine.UI.GraphicRaycaster>)+128]");
											if (num4 >= 0)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ r8_v9 (Il2CppClass<UnityEngine.EventSystems.BaseRaycaster>)+A8]");
												object obj2 = 0;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v270 @ rax_v19+FFFFFFF8+v300 @ rax_v18*8]");
												if (0 == (nint)typeof(GraphicRaycaster) && (object)raycastResult.module != null)
												{
													uiCacheValue = true;
													goto IL_0342;
												}
											}
										}
										list2 = uiRaycastResults;
										flag2 = (byte)((flag2 ? 1u : 0u) + 1u) != 0;
										if (uiRaycastResults == null)
										{
											break;
										}
										flag3 = flag2;
										continue;
									}
									goto IL_0342;
									IL_0342:
									int frameCount2 = Time.frameCount;
									uiCacheFrame = frameCount2;
									return uiCacheValue;
								}
							}
						}
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return uiCacheValue;
		}
	}

	public event Action OnPointerDown
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPointerDown;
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
				bool flag3 = (object)obj == this.m_OnPointerDown;
				Delegate obj4;
				if ((object)obj == this.m_OnPointerDown)
				{
					this.m_OnPointerDown = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPointerDown;
				}
				object obj5 = this + 40;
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
			Delegate obj = this.m_OnPointerDown;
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
				bool flag3 = (object)obj == this.m_OnPointerDown;
				Delegate obj4;
				if ((object)obj == this.m_OnPointerDown)
				{
					this.m_OnPointerDown = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPointerDown;
				}
				object obj5 = this + 40;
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

	public event Action OnPointerUp
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPointerUp;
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
				bool flag3 = (object)obj == this.m_OnPointerUp;
				Delegate obj4;
				if ((object)obj == this.m_OnPointerUp)
				{
					this.m_OnPointerUp = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPointerUp;
				}
				object obj5 = this + 48;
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
			Delegate obj = this.m_OnPointerUp;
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
				bool flag3 = (object)obj == this.m_OnPointerUp;
				Delegate obj4;
				if ((object)obj == this.m_OnPointerUp)
				{
					this.m_OnPointerUp = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPointerUp;
				}
				object obj5 = this + 48;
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

	public PointerTracker(EventSystem eventSystem, InputSystemActions actions)
	{
		//IL_0014: Expected I4, but got I8
		List<RaycastResult> list = new List<RaycastResult>();
		uiRaycastResults = list;
		uiCacheFrame = -1;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		this.eventSystem = eventSystem;
		this.actions = actions;
	}

	public void Update()
	{
		InputSystemActions inputSystemActions = actions;
		Vector2 vector = inputSystemActions.m_Gameplay_Position.ReadValue<Vector2>();
		InputSystemActions inputSystemActions2 = actions;
		PointerPosition__BackingField = vector;
		Vector2 vector2 = inputSystemActions2.m_Gameplay_Delta.ReadValue<Vector2>();
		InputSystemActions inputSystemActions3 = actions;
		PointerDelta__BackingField = vector2;
		bool flag = inputSystemActions3.m_Gameplay_Press.IsPressed();
		InputSystemActions inputSystemActions4 = actions;
		IsPressed__BackingField = flag;
		bool flag2 = inputSystemActions4.m_Gameplay_Press.WasPressedThisFrame();
		InputSystemActions inputSystemActions5 = actions;
		PointerDown__BackingField = flag2;
		bool flag3 = inputSystemActions5.m_Gameplay_Press.WasReleasedThisFrame();
		bool flag4 = !PointerDown__BackingField;
		PointerUp__BackingField = flag3;
		if (!flag4)
		{
			bool isOverUI = IsOverUI;
			Action onPointerDown = this.m_OnPointerDown;
			PressStartedOverUI__BackingField = isOverUI;
			if (this.m_OnPointerDown != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v289.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
		if (PointerUp__BackingField)
		{
			Action onPointerUp = this.m_OnPointerUp;
			if (this.m_OnPointerUp != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v320.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
		if (!IsPressed__BackingField && !PointerUp__BackingField)
		{
			PressStartedOverUI__BackingField = false;
		}
	}
}
