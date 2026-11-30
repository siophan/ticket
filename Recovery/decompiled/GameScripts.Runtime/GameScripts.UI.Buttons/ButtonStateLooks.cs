using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons;

public class ButtonStateLooks : MonoBehaviour, IInjectable, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
{
	[Serializable]
	private class LayerLook
	{
		private Graphic Layer__BackingField;

		private bool IsVisible__BackingField;

		private Color Color__BackingField;

		public Graphic Layer
		{
			get
			{
				return Layer__BackingField;
			}
			private set
			{
				Layer__BackingField = value;
			}
		}

		public bool IsVisible
		{
			get
			{
				return IsVisible__BackingField;
			}
			private set
			{
				IsVisible__BackingField = value;
			}
		}

		public unsafe Color Color
		{
			get
			{
				//IL_000f: Expected F4, but got VT
				//IL_000a: Expected native int or pointer, but got VT
				Color color = default;
				((Color*)(nint)color)->r = (float)Color__BackingField;
				return color;
			}
			private set
			{
				//IL_000f: Expected VT, but got F4
				Color__BackingField = (Color)value.r;
			}
		}

		public LayerLook()
		{
			//IL_0012: Expected VT, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
			Color__BackingField = (Color)0;
			IsVisible__BackingField = true;
			base._002Ector();
		}

		public LayerLook(Graphic layer, bool isVisible, Color color)
		{
			//IL_001d: Expected VT, but got I
			//IL_0041: Expected VT, but got F4
			IsVisible__BackingField = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
			Color__BackingField = (Color)0;
			base._002Ector();
			Layer__BackingField = layer;
			Color__BackingField = (Color)color.r;
			IsVisible__BackingField = isVisible;
		}
	}

	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public ButtonStateLooks _003C_003E4__this;

		public LayerLook[] look;

		internal void _003CShowLook_003Eb__0()
		{
			_003C_003E4__this.DeactivateHiddenLayers(look);
		}
	}

	private Selectable control;

	private float transitionDuration = 0.1f;

	private LayerLook[] hoverLook;

	private LayerLook[] pressedLook;

	private LayerLook[] inactiveLook;

	private IInputService inputService;

	private LayerLook[] savedLook;

	private LayerLook[] inactiveHoverLook;

	private Sequence transition;

	private bool isPointerOver;

	private bool isSelected;

	private bool isPressed;

	private LayerLook[] SavedLook
	{
		get
		{
			bool flag = savedLook != null;
			LayerLook[] result = savedLook;
			if (!flag)
			{
				result = (savedLook = CaptureSavedLook());
			}
			return result;
		}
	}

	private LayerLook[] InactiveHoverLook
	{
		get
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			//IL_005e: Expected Obj, but got I4
			//IL_006f: Expected Obj, but got I4
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Expected Obj, but got Unknown
			//IL_0289: Expected Obj, but got I4
			//IL_0292: Expected Obj, but got I4
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Expected Obj, but got Unknown
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Expected Obj, but got Unknown
			//IL_02b4: Expected Obj, but got I
			//IL_02b4: Expected Obj, but got I
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Expected Obj, but got Unknown
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Expected Obj, but got Unknown
			//IL_0124: Expected Obj, but got I4
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Expected Obj, but got Unknown
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Expected Obj, but got Unknown
			LayerLook[] result = inactiveHoverLook;
			if (inactiveHoverLook == null)
			{
				LayerLook[] array = inactiveLook;
				LayerLook[] array2 = hoverLook;
				List<LayerLook> list = (List<LayerLook>)(object)new List<System.__Canon>((IEnumerable<System.__Canon>)(object)inactiveLook);
				object obj = hoverLook + 32;
				object obj2 = 0;
				List<LayerLook> list2 = list;
				object obj3 = 0;
				while ((nint)obj3 < array2.Length)
				{
					object obj6;
					if ((nint)obj2 < array2.Length)
					{
						object obj4 = obj;
						object obj5 = inactiveLook + 32;
						obj6 = 0;
						object obj7 = 0;
						while ((nint)obj6 < array.Length)
						{
							if ((nint)obj6 < array.Length)
							{
								object obj8 = obj5;
								if (obj7 == null)
								{
									obj7 = 1;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v208 @ rax_v21+10]");
								nint num = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ rax_v14+10]");
								if (!((UnityEngine.Object)num == (UnityEngine.Object)0))
								{
									obj6++;
									obj5 += 8;
									continue;
								}
								goto IL_014a;
							}
							goto IL_0262;
						}
						goto IL_0194;
					}
					goto IL_0262;
					IL_014a:
					if ((nint)obj6 < array.Length)
					{
						if (array[obj6] == null)
						{
							goto IL_0194;
						}
						obj2++;
						obj += 8;
						list2 = list;
						obj3 = obj2;
						continue;
					}
					goto IL_0262;
					IL_0194:
					if ((nint)obj2 < array2.Length)
					{
						list.Add((LayerLook)obj);
						obj2++;
						obj += 8;
						list2 = list;
						obj3 = obj2;
						continue;
					}
					goto IL_0262;
					IL_0262:
					return (LayerLook[])(object)new IndexOutOfRangeException();
				}
				result = (inactiveHoverLook = list2.ToArray());
			}
			return result;
		}
	}

	private bool IsInteractive
	{
		get
		{
			//IL_00b9: Expected I4, but got Obj
			//IL_0013: Expected I, but got Obj
			//IL_001b: Expected I, but got Obj
			//IL_002b: Expected Obj, but got I
			//IL_0067: Expected Obj, but got I
			Selectable selectable = control;
			if ((object)control != null)
			{
				nint num = (nint)typeof(BaseButton);
				nint num2 = (nint)selectable;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r8_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+128]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ r9_v1 (Il2CppClass<UnityEngine.UI.Selectable>)+128]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ r8_v1 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+128]");
				if (num3 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ r9_v1 (Il2CppClass<UnityEngine.UI.Selectable>)+A8]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rcx_v5+FFFFFFF8+v40 @ rcx_v2*8]");
					if (0 == (nint)typeof(BaseButton))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v27 @ rax_v2 (UnityEngine.UI.Selectable)+108]");
						return false;
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v39 @ r9_v1 (Il2CppClass<UnityEngine.UI.Selectable>)+2B0] (should have been resolved before IL gen)");
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private bool IsHovered
	{
		get
		{
			//IL_0048: Expected I4, but got Obj
			if (inputService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					return isSelected;
				}
				return isPointerOver;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private void Construct(IInputService inputService)
	{
		this.inputService = inputService;
	}

	private void OnEnable()
	{
		//IL_0013: Expected I, but got Obj
		//IL_001b: Expected I, but got Obj
		//IL_002b: Expected Obj, but got I
		//IL_0224: Expected I4, but got Obj
		//IL_0224: Expected Obj, but got I4
		//IL_006f: Expected Obj, but got I
		//IL_0320: Expected Obj, but got I
		//IL_00e8: Expected I4, but got Obj
		//IL_0105: Expected I, but got Obj
		//IL_0123: Expected I, but got Obj
		//IL_00c7: Expected I, but got Obj
		//IL_00d0: Expected Obj, but got I4
		//IL_0191: Expected Obj, but got I
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Expected Obj, but got Unknown
		//IL_01cb: Expected I, but got Obj
		Selectable selectable = control;
		bool flag = (object)control == null;
		IntPtr intPtr = default;
		nint num = intPtr;
		IInputService inputService;
		if (!flag)
		{
			nint num2 = (nint)typeof(BaseButton);
			nint num3 = (nint)selectable;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rdx_v13 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+128]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r8_v9 (Il2CppClass<UnityEngine.UI.Selectable>)+128]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rdx_v13 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+128]");
			bool flag2 = num4 < 0;
			num = intPtr;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r8_v9 (Il2CppClass<UnityEngine.UI.Selectable>)+A8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rax_v22+FFFFFFF8+v54 @ rax_v21*8]");
				bool flag3 = 0 != (nint)typeof(BaseButton);
				num = intPtr;
				if (!flag3)
				{
					Action<bool> action = ShowInteractivityLook;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rdi_v1 (UnityEngine.UI.Selectable)+128]");
					Delegate obj3 = (Delegate)0;
					nint num5;
					object obj6 = default;
					ButtonStateLooks buttonStateLooks;
					while (true)
					{
						Delegate obj4 = Delegate.Combine(obj3, action);
						if ((object)obj4 == null)
						{
							num5 = (nint)action;
							object obj5 = 0;
						}
						else
						{
							((ButtonStateLooks)(object)obj4).ShowLookForScheme((ControlScheme)typeof(Action<bool>));
							bool flag4 = obj6 == null;
							num5 = (nint)typeof(Action<bool>);
							object obj5 = obj6;
							inputService = (IInputService)obj4;
							num = (nint)typeof(Action<bool>);
							if (flag4)
							{
								((ButtonStateLooks)inputService).ShowLookForScheme((ControlScheme)num);
								return;
							}
						}
						Delegate obj7 = obj3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rdi_v1 (UnityEngine.UI.Selectable)+128]");
						bool flag5 = (object)obj7 == null;
						Delegate obj8 = obj3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rdi_v1 (UnityEngine.UI.Selectable)+128]");
						Delegate obj9;
						if ((object)obj8 == null)
						{
							obj9 = obj3;
						}
						else
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rdi_v1 (UnityEngine.UI.Selectable)+128]");
							obj9 = (Delegate)0;
						}
						buttonStateLooks = (ButtonStateLooks)(control + 296);
						if (flag5)
						{
							break;
						}
						buttonStateLooks.ShowLookForScheme((ControlScheme)num5);
						obj3 = obj9;
					}
					buttonStateLooks.ShowLookForScheme((ControlScheme)num5);
					num = (nint)typeof(Action<bool>);
				}
			}
		}
		Action<ControlScheme> action2 = ShowLookForScheme;
		bool flag6 = this.inputService == null;
		inputService = this.inputService;
		if (!flag6)
		{
			((ButtonStateLooks)3).ShowLookForScheme((ControlScheme)typeof(IInputService));
			EventSystem current = EventSystem.current;
			bool flag7 = current;
			if (flag7)
			{
				EventSystem current2 = EventSystem.current;
				bool flag8 = (object)current2 == null;
				inputService = (IInputService)current;
				if (flag8)
				{
					goto IL_0382;
				}
				GameObject gameObject = base.gameObject;
				flag7 = current2.m_CurrentSelected == gameObject;
			}
			isSelected = flag7;
			LayerLook[] currentLook = GetCurrentLook();
			Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 273 Invalid \"Jump target not found in method: 0x180631090\"");
			IInputService inputService2 = default;
			inputService = inputService2;
			num = intPtr;
		}
		goto IL_0382;
		IL_0382:
		throw new NullReferenceException();
	}

	private void OnDisable()
	{
		//IL_0013: Expected I, but got Obj
		//IL_001b: Expected I, but got Obj
		//IL_002b: Expected Obj, but got I
		//IL_01ff: Expected Obj, but got I
		//IL_0067: Expected Obj, but got I
		//IL_0243: Expected Obj, but got I
		//IL_00d8: Expected I4, but got Obj
		//IL_00f5: Expected I, but got Obj
		//IL_00b7: Expected I, but got Obj
		//IL_00c0: Expected Obj, but got I4
		//IL_016a: Expected Obj, but got I
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Expected Obj, but got Unknown
		//IL_01a4: Expected I, but got Obj
		Selectable selectable = control;
		if ((object)control != null)
		{
			nint num = (nint)typeof(BaseButton);
			nint num2 = (nint)selectable;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rdx_v8 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+128]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r8_v6 (Il2CppClass<UnityEngine.UI.Selectable>)+128]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rdx_v8 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+128]");
			if (num3 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r8_v6 (Il2CppClass<UnityEngine.UI.Selectable>)+A8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rax_v17+FFFFFFF8+v54 @ rax_v16*8]");
				if (0 == (nint)typeof(BaseButton))
				{
					Action<bool> action = ShowInteractivityLook;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rdi_v1 (UnityEngine.UI.Selectable)+128]");
					Delegate obj3 = (Delegate)0;
					nint num4;
					object obj6 = default;
					Delegate obj7 = default;
					ButtonStateLooks buttonStateLooks;
					nint num5 = default;
					while (true)
					{
						Delegate obj4 = Delegate.Remove(obj3, action);
						if ((object)obj4 == null)
						{
							num4 = (nint)action;
							object obj5 = 0;
						}
						else
						{
							((ButtonStateLooks)(object)obj4).ShowLookForScheme((ControlScheme)typeof(Action<bool>));
							bool flag = obj6 == null;
							num4 = (nint)typeof(Action<bool>);
							object obj5 = obj6;
							if (flag)
							{
								((ButtonStateLooks)(object)obj7).ShowLookForScheme((ControlScheme)num5);
								return;
							}
						}
						Delegate obj8 = obj3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rdi_v1 (UnityEngine.UI.Selectable)+128]");
						bool flag2 = (object)obj8 == null;
						Delegate obj9 = obj3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rdi_v1 (UnityEngine.UI.Selectable)+128]");
						Delegate obj10;
						if ((object)obj9 == null)
						{
							obj10 = obj3;
						}
						else
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rdi_v1 (UnityEngine.UI.Selectable)+128]");
							obj10 = (Delegate)0;
						}
						buttonStateLooks = (ButtonStateLooks)(control + 296);
						if (flag2)
						{
							break;
						}
						buttonStateLooks.ShowLookForScheme((ControlScheme)num4);
						obj3 = obj10;
					}
					buttonStateLooks.ShowLookForScheme((ControlScheme)num4);
					num5 = (nint)typeof(Action<bool>);
				}
			}
		}
		Action<ControlScheme> action2 = ShowLookForScheme;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		isPointerOver = false;
		isPressed = false;
		nint num6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ rcx_v10 (Il2CppClass<System.EmptyArray`1<GameScripts.UI.Buttons.ButtonStateLooks+LayerLook>>)+98]");
		object look = 0;
		ShowLookNow((LayerLook[])look);
	}

	private void OnDestroy()
	{
		if (transition != null)
		{
			TweenExtensions.Kill(transition);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		isPointerOver = true;
		LayerLook[] currentLook = GetCurrentLook();
		ShowLook(currentLook);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		isPointerOver = false;
		LayerLook[] currentLook = GetCurrentLook();
		ShowLook(currentLook);
	}

	public void OnSelect(BaseEventData eventData)
	{
		isSelected = true;
		LayerLook[] currentLook = GetCurrentLook();
		ShowLook(currentLook);
	}

	public void OnDeselect(BaseEventData eventData)
	{
		isSelected = false;
		LayerLook[] currentLook = GetCurrentLook();
		ShowLook(currentLook);
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		bool isInteractive = IsInteractive;
		isPressed = isInteractive;
		LayerLook[] currentLook = GetCurrentLook();
		ShowLook(currentLook);
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		isPressed = false;
		LayerLook[] currentLook = GetCurrentLook();
		ShowLook(currentLook);
	}

	private void ShowInteractivityLook(bool isInteractive)
	{
		LayerLook[] currentLook = GetCurrentLook();
		ShowLook(currentLook);
	}

	private void ShowLookForScheme(ControlScheme scheme)
	{
		LayerLook[] currentLook = GetCurrentLook();
		ShowLook(currentLook);
	}

	private LayerLook[] GetCurrentLook()
	{
		if (IsInteractive)
		{
			if (!isPressed)
			{
				if (IsHovered)
				{
					return hoverLook;
				}
				return Array.Empty<LayerLook>();
			}
			return pressedLook;
		}
		if (inputService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v132 @ rax_v5+68+this @ rcx (GameScripts.UI.Buttons.ButtonStateLooks)]");
			if ((nint)0 != 0)
			{
				return InactiveHoverLook;
			}
			return inactiveLook;
		}
		return (LayerLook[])(object)new NullReferenceException();
	}

	private unsafe void ShowLook(LayerLook[] look)
	{
		//IL_009e: Expected Obj, but got I4
		//IL_00a7: Expected Obj, but got I4
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Expected Obj, but got Unknown
		//IL_0163: Expected Obj, but got I
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Expected Obj, but got Unknown
		//IL_0451: Expected Obj, but got I4
		//IL_045a: Expected Obj, but got I4
		//IL_024d: Expected Obj, but got I
		//IL_0479: Expected Obj, but got I
		//IL_032e: Expected F4, but got VT
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected Obj, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected Obj, but got Unknown
		//IL_01c9: Expected Obj, but got I4
		//IL_03a3: Expected VT, but got Ref
		//IL_03bd: Expected Obj, but got I4
		//IL_0344: Expected I, but got Obj
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Expected Obj, but got Unknown
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Expected Obj, but got Unknown
		//IL_02f8: Expected Obj, but got I4
		_003C_003Ec__DisplayClass33_0 obj = new _003C_003Ec__DisplayClass33_0();
		obj._003C_003E4__this = this;
		obj.look = look;
		if (transition != null)
		{
			TweenExtensions.Kill(transition);
		}
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		transition = sequence2;
		object obj2 = 32;
		object obj3 = 0;
		_003C_003Ec__DisplayClass33_0 obj4 = obj;
		float num3 = default;
		while (true)
		{
			object obj5 = this + 80;
			LayerLook[] array = (LayerLook[])obj5;
			if (obj5 == null)
			{
				LayerLook[] array2 = CaptureSavedLook();
				obj5 = array2;
				array = array2;
			}
			if ((nint)obj3 >= array.Length)
			{
				break;
			}
			LayerLook[] array3 = (LayerLook[])obj5;
			LayerLook[] look2 = obj4.look;
			if (obj5 == null)
			{
				LayerLook[] array4 = CaptureSavedLook();
				obj5 = array4;
				array3 = array4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rbx_v11 (LayerLook[])+v131 @ rbp_v7]");
			LayerLook layerLook = (LayerLook)0;
			object obj6 = obj4.look + 32;
			object obj7 = 0;
			object obj8 = 0;
			LayerLook layerLook2;
			while (true)
			{
				if ((nint)obj7 < look2.Length)
				{
					object obj9 = obj6;
					if (obj8 == null)
					{
						obj8 = 1;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ rax_v43+10]");
					if (!((UnityEngine.Object)0 == layerLook.Layer__BackingField))
					{
						obj7++;
						obj6 += 8;
						continue;
					}
					layerLook2 = look2[obj7];
					if (look2[obj7] != null)
					{
						break;
					}
				}
				LayerLook[] array5 = SavedLook;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v159 @ rax_v42 (LayerLook[])+v131 @ rbp_v7]");
				layerLook2 = (LayerLook)0;
				break;
			}
			Component component = layerLook2.Layer__BackingField;
			Sequence s;
			TweenerCore<Color, Color, ColorOptions> t;
			if (!layerLook2.IsVisible__BackingField)
			{
				GameObject gameObject2 = layerLook2.Layer__BackingField.gameObject;
				if (!gameObject2.activeSelf)
				{
					goto IL_03d9;
				}
				s = transition;
				t = DOTweenModuleUI.DOFade(layerLook2.Layer__BackingField, 0f, transitionDuration);
				object obj10 = 0;
			}
			else
			{
				GameObject gameObject3 = layerLook2.Layer__BackingField.gameObject;
				bool activeSelf = gameObject3.activeSelf;
				float num = (float)layerLook2.Color__BackingField;
				if (!activeSelf)
				{
					nint num2 = (nint)component;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v802 @ r8_v15 (Il2CppClass<UnityEngine.Component>)+2A0] (should have been resolved before IL gen)");
					GameObject gameObject4 = layerLook2.Layer__BackingField.gameObject;
					gameObject4.SetActive(value: true);
					num = num3;
				}
				s = transition;
				t = DOTweenModuleUI.DOColor(layerLook2.Layer__BackingField, (Color)(&num), transitionDuration);
				Color color = layerLook2.Color__BackingField;
				object obj10 = 0;
			}
			Sequence sequence3 = TweenSettingsExtensions.Join(s, t);
			goto IL_03d9;
			IL_03d9:
			obj3++;
			obj2 += 8;
			obj4 = obj;
		}
		TweenCallback tweenCallback = obj4._003CShowLook_003Eb__0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	private void ShowLookNow(LayerLook[] look)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_004f: Expected Obj, but got I4
		//IL_0058: Expected Obj, but got I4
		//IL_0109: Expected Obj, but got I
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected Obj, but got Unknown
		//IL_0297: Expected Obj, but got I4
		//IL_02a0: Expected Obj, but got I4
		//IL_01f5: Expected Obj, but got I
		//IL_0219: Expected I, but got Obj
		//IL_02c2: Expected Obj, but got I
		//IL_02c2: Expected Obj, but got I
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected Obj, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Expected Obj, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected Obj, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected Obj, but got Unknown
		//IL_016f: Expected Obj, but got I4
		if (transition != null)
		{
			TweenExtensions.Kill(transition);
		}
		transition = null;
		object obj = this + 80;
		object obj2 = 32;
		object obj3 = 0;
		ButtonStateLooks buttonStateLooks = this;
		while (true)
		{
			LayerLook[] array = (LayerLook[])obj;
			if (obj == null)
			{
				LayerLook[] array2 = buttonStateLooks.CaptureSavedLook();
				obj = array2;
				array = array2;
			}
			if ((nint)obj3 >= array.Length)
			{
				break;
			}
			LayerLook[] array3 = (LayerLook[])obj;
			if (obj == null)
			{
				LayerLook[] array4 = buttonStateLooks.CaptureSavedLook();
				obj = array4;
				array3 = array4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v278 @ r14_v7+v175 @ rbx_v7 (LayerLook[])]");
			object obj4 = 0;
			object obj5 = look + 32;
			object obj6 = 0;
			object obj7 = 0;
			LayerLook layerLook;
			while (true)
			{
				if ((nint)obj7 < look.Length)
				{
					object obj8 = obj5;
					if (obj6 == null)
					{
						obj6 = 1;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v282 @ rax_v20+10]");
					nint num = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v281 @ rax_v10+10]");
					if (!((UnityEngine.Object)num == (UnityEngine.Object)0))
					{
						obj7++;
						obj5 += 8;
						continue;
					}
					layerLook = look[obj7];
					if (look[obj7] != null)
					{
						buttonStateLooks = this;
						break;
					}
				}
				LayerLook[] array5 = SavedLook;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v278 @ r14_v7+v283 @ rax_v19 (LayerLook[])]");
				layerLook = (LayerLook)0;
				buttonStateLooks = this;
				break;
			}
			Graphic graphic = layerLook.Layer__BackingField;
			nint num2 = (nint)graphic;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v546 @ r8_v7 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
			GameObject gameObject = layerLook.Layer__BackingField.gameObject;
			gameObject.SetActive(layerLook.IsVisible__BackingField);
			obj3++;
			obj2 += 8;
			Color color = layerLook.Color__BackingField;
		}
	}

	private void DeactivateHiddenLayers(LayerLook[] look)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0014: Expected Obj, but got I4
		//IL_001d: Expected Obj, but got I4
		//IL_00b2: Expected Obj, but got I
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Expected Obj, but got Unknown
		//IL_0250: Expected Obj, but got I4
		//IL_0259: Expected Obj, but got I4
		//IL_019c: Expected Obj, but got I
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected Obj, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected Obj, but got Unknown
		//IL_027b: Expected Obj, but got I
		//IL_027b: Expected Obj, but got I
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected Obj, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected Obj, but got Unknown
		//IL_0118: Expected Obj, but got I4
		object obj = this + 80;
		object obj2 = 32;
		object obj3 = 0;
		ButtonStateLooks buttonStateLooks = this;
		while (true)
		{
			LayerLook[] array = (LayerLook[])obj;
			if (obj == null)
			{
				LayerLook[] array2 = buttonStateLooks.CaptureSavedLook();
				obj = array2;
				array = array2;
				buttonStateLooks = this;
			}
			if ((nint)obj3 >= array.Length)
			{
				break;
			}
			LayerLook[] array3 = (LayerLook[])obj;
			if (obj == null)
			{
				LayerLook[] array4 = buttonStateLooks.CaptureSavedLook();
				obj = array4;
				array3 = array4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ r14_v7+v178 @ rbx_v7 (LayerLook[])]");
			object obj4 = 0;
			object obj5 = look + 32;
			object obj6 = 0;
			object obj7 = 0;
			LayerLook layerLook;
			while (true)
			{
				if ((nint)obj6 < look.Length)
				{
					object obj8 = obj5;
					if (obj7 == null)
					{
						obj7 = 1;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v358 @ rax_v19+10]");
					nint num = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v357 @ rax_v9+10]");
					if (!((UnityEngine.Object)num == (UnityEngine.Object)0))
					{
						obj6++;
						obj5 += 8;
						continue;
					}
					layerLook = look[obj6];
					if (look[obj6] != null)
					{
						break;
					}
				}
				LayerLook[] array5 = SavedLook;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ r14_v7+v359 @ rax_v18 (LayerLook[])]");
				layerLook = (LayerLook)0;
				break;
			}
			if (!layerLook.IsVisible__BackingField)
			{
				GameObject gameObject = layerLook.Layer__BackingField.gameObject;
				gameObject.SetActive(value: false);
			}
			obj3++;
			obj2 += 8;
			buttonStateLooks = this;
		}
	}

	private LayerLook[] CaptureSavedLook()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_001a: Expected I, but got Obj
		//IL_0025: Expected I, but got Obj
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected Obj, but got Unknown
		//IL_01bd: Expected I, but got Obj
		//IL_01c2: Expected I, but got Obj
		//IL_005b: Expected I, but got Obj
		//IL_00aa: Expected Obj, but got I
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Expected Obj, but got Unknown
		//IL_0352: Expected I, but got Obj
		//IL_0357: Expected I, but got Obj
		//IL_01f0: Expected I, but got Obj
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected Obj, but got Unknown
		//IL_0117: Expected I, but got Obj
		//IL_04f7: Expected I, but got Obj
		//IL_0500: Expected Obj, but got I4
		//IL_023f: Expected Obj, but got I
		//IL_0385: Expected I, but got Obj
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Expected Obj, but got Unknown
		//IL_0152: Expected Obj, but got I
		//IL_02ac: Expected I, but got Obj
		//IL_03d4: Expected Obj, but got I
		//IL_056e: Expected I, but got Obj
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Expected Obj, but got Unknown
		//IL_02e7: Expected Obj, but got I
		//IL_0441: Expected I, but got Obj
		//IL_060d: Expected VT, but got I
		//IL_047c: Expected Obj, but got I
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Expected Obj, but got Unknown
		//IL_0637: Expected Obj, but got I
		//IL_0651: Expected VT, but got Obj
		//IL_067e: Expected I, but got Obj
		//IL_06a3: Expected Obj, but got I
		//IL_0828: Expected Obj, but got I
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Expected Obj, but got Unknown
		List<Graphic> list = new List<Graphic>();
		LayerLook[] array = hoverLook;
		bool flag = hoverLook == null;
		nint num = 0;
		List<System.__Canon> list2 = (List<System.__Canon>)(object)list;
		if (!flag)
		{
			object obj = hoverLook + 32;
			nint num2 = unchecked((nint)null);
			num = 0;
			nint num3 = unchecked((nint)null);
			list2 = (List<System.__Canon>)(object)list;
			Component component = default;
			object obj5 = default;
			IntPtr intPtr = default;
			object obj7 = default;
			while (true)
			{
				if (num3 < array.Length)
				{
					if (num2 < array.Length)
					{
						num = (nint)obj;
						if (obj == null || list == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
						bool flag2 = ((List<System.__Canon>)(object)list).Contains((System.__Canon)0);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
						num = 0;
						list2 = (List<System.__Canon>)(object)list;
						if (flag2)
						{
							goto IL_0170;
						}
						bool flag3 = num2 >= array.Length;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
						num = 0;
						list2 = (List<System.__Canon>)(object)list;
						if (!flag3)
						{
							num = (nint)obj;
							bool flag4 = obj == null;
							list2 = (List<System.__Canon>)(object)list;
							if (flag4)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
							list.Add((Graphic)0);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
							num = 0;
							list2 = (List<System.__Canon>)(object)list;
							goto IL_0170;
						}
					}
					goto IL_076e;
				}
				LayerLook[] array2 = pressedLook;
				if (pressedLook == null)
				{
					break;
				}
				object obj2 = pressedLook + 32;
				nint num4 = unchecked((nint)null);
				for (nint num5 = unchecked((nint)null); num5 < array2.Length; num4++, obj2 += 8, num5 = num4)
				{
					if (num4 < array2.Length)
					{
						num = (nint)obj2;
						if (obj2 == null || list == null)
						{
							goto end_IL_077a;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
						bool flag5 = ((List<System.__Canon>)(object)list).Contains((System.__Canon)0);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
						num = 0;
						list2 = (List<System.__Canon>)(object)list;
						if (flag5)
						{
							continue;
						}
						bool flag6 = num4 >= array2.Length;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
						num = 0;
						list2 = (List<System.__Canon>)(object)list;
						if (!flag6)
						{
							num = (nint)obj2;
							bool flag7 = obj2 == null;
							list2 = (List<System.__Canon>)(object)list;
							if (flag7)
							{
								goto end_IL_077a;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
							list.Add((Graphic)0);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
							num = 0;
							list2 = (List<System.__Canon>)(object)list;
							continue;
						}
					}
					goto IL_076e;
				}
				LayerLook[] array3 = inactiveLook;
				if (inactiveLook == null)
				{
					break;
				}
				object obj3 = inactiveLook + 32;
				nint num6 = unchecked((nint)null);
				for (nint num7 = unchecked((nint)null); num7 < array3.Length; num6++, obj3 += 8, num7 = num6)
				{
					if (num6 < array3.Length)
					{
						num = (nint)obj3;
						if (obj3 == null || list == null)
						{
							goto end_IL_077a;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
						bool flag8 = ((List<System.__Canon>)(object)list).Contains((System.__Canon)0);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
						num = 0;
						list2 = (List<System.__Canon>)(object)list;
						if (flag8)
						{
							continue;
						}
						bool flag9 = num6 >= array3.Length;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
						num = 0;
						list2 = (List<System.__Canon>)(object)list;
						if (!flag9)
						{
							num = (nint)obj3;
							bool flag10 = obj3 == null;
							list2 = (List<System.__Canon>)(object)list;
							if (flag10)
							{
								goto end_IL_077a;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
							list.Add((Graphic)0);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v8 (Il2CppMethodInfo)+10]");
							num = 0;
							list2 = (List<System.__Canon>)(object)list;
							continue;
						}
					}
					goto IL_076e;
				}
				if (list == null)
				{
					break;
				}
				LayerLook[] array4 = new LayerLook[list._size];
				nint num8 = unchecked((nint)null);
				object obj4 = 32;
				while (true)
				{
					if (num8 < list._size)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						bool flag11 = (object)component == null;
						num = num8;
						list2 = (List<System.__Canon>)(object)list;
						if (flag11)
						{
							break;
						}
						GameObject gameObject = component.gameObject;
						bool flag12 = (object)gameObject == null;
						num = unchecked((nint)null);
						list2 = (List<System.__Canon>)(object)component;
						if (flag12)
						{
							break;
						}
						bool activeSelf = gameObject.activeSelf;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						bool flag13 = obj5 == null;
						num = num8;
						list2 = (List<System.__Canon>)(object)list;
						if (flag13)
						{
							break;
						}
						object obj6 = obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v774 @ r8_v11+290] (should have been resolved before IL gen)");
						LayerLook layerLook = new LayerLook();
						layerLook.IsVisible__BackingField = true;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
						layerLook.Color__BackingField = (Color)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
						list2 = (List<System.__Canon>)(layerLook + 16);
						layerLook.Layer__BackingField = (Graphic)(nint)intPtr;
						layerLook.IsVisible__BackingField = activeSelf;
						layerLook.Color__BackingField = (Color)obj7;
						bool flag14 = array4 == null;
						num = intPtr;
						if (flag14)
						{
							break;
						}
						nint num9 = (nint)array4;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v783 @ rdx_v19 (Il2CppClass<LayerLook[]>)+40]");
						num = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v783 @ rdx_v19 (Il2CppClass<LayerLook[]>)+40]");
						bool flag15 = ((List<Graphic>)(object)layerLook).Contains((Graphic)0);
						bool flag16 = !flag15;
						list2 = (List<System.__Canon>)(object)layerLook;
						if (!flag16)
						{
							bool flag17 = num8 >= array4.Length;
							list2 = (List<System.__Canon>)(object)layerLook;
							if (!flag17)
							{
								num8++;
								obj4 += 8;
								continue;
							}
							goto IL_076e;
						}
						bool flag18 = ((List<Graphic>)(object)list2).Contains((Graphic)num);
						throw flag18;
					}
					return array4;
				}
				break;
				IL_076e:
				throw new IndexOutOfRangeException();
				IL_0170:
				num2++;
				obj += 8;
				num3 = num2;
				continue;
				end_IL_077a:
				break;
			}
		}
		throw new NullReferenceException();
	}

	private static LayerLook[] AddLayersNotIn(LayerLook[] look, LayerLook[] extra)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_001c: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected Obj, but got Unknown
		//IL_022c: Expected Obj, but got I4
		//IL_0235: Expected Obj, but got I4
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_0257: Expected Obj, but got I
		//IL_0257: Expected Obj, but got I
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected Obj, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		//IL_00e2: Expected Obj, but got I4
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected Obj, but got Unknown
		List<LayerLook> list = (List<LayerLook>)(object)new List<System.__Canon>((IEnumerable<System.__Canon>)(object)look);
		object obj = extra + 32;
		object obj2 = 0;
		List<LayerLook> list2 = list;
		object obj3 = 0;
		while (true)
		{
			object obj6;
			if ((nint)obj3 < extra.Length)
			{
				if ((nint)obj2 >= extra.Length)
				{
					break;
				}
				object obj4 = obj;
				object obj5 = look + 32;
				obj6 = 0;
				object obj7 = 0;
				while ((nint)obj6 < look.Length)
				{
					if ((nint)obj6 >= look.Length)
					{
						goto end_IL_0269;
					}
					object obj8 = obj5;
					if (obj7 == null)
					{
						obj7 = 1;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rax_v16+10]");
					nint num = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ rax_v10+10]");
					if (!((UnityEngine.Object)num == (UnityEngine.Object)0))
					{
						obj6++;
						obj5 += 8;
						continue;
					}
					goto IL_0108;
				}
				goto IL_0152;
			}
			return list2.ToArray();
			IL_0108:
			if ((nint)obj6 >= look.Length)
			{
				break;
			}
			if (look[obj6] == null)
			{
				goto IL_0152;
			}
			obj2++;
			obj += 8;
			list2 = list;
			obj3 = obj2;
			continue;
			IL_0152:
			if ((nint)obj2 >= extra.Length)
			{
				break;
			}
			list.Add((LayerLook)obj);
			obj2++;
			obj += 8;
			list2 = list;
			obj3 = obj2;
			continue;
			end_IL_0269:
			break;
		}
		return (LayerLook[])(object)new IndexOutOfRangeException();
	}

	private static void AddLayers(LayerLook[] look, List<Graphic> layers)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_001c: Expected Obj, but got I4
		//IL_0025: Expected Obj, but got I4
		//IL_004c: Expected Obj, but got I
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_0080: Expected Obj, but got I
		object obj = look + 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj3 < look.Length)
		{
			object obj4 = obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rdx_v4+10]");
			if (!((List<System.__Canon>)(object)layers).Contains((System.__Canon)0))
			{
				object obj5 = obj;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rdx_v7+10]");
				layers.Add((Graphic)0);
			}
			obj2++;
			obj += 8;
			obj3 = obj2;
		}
	}

	private static LayerLook FindLayerLook(LayerLook[] look, Graphic layer)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_001c: Expected Obj, but got I4
		//IL_0025: Expected Obj, but got I4
		//IL_002e: Expected Obj, but got I4
		//IL_0121: Expected Obj, but got I
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_008f: Expected Obj, but got I4
		object obj = look + 32;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			if ((nint)obj4 < look.Length)
			{
				if ((nint)obj2 >= look.Length)
				{
					break;
				}
				object obj5 = obj;
				if (obj3 == null)
				{
					obj3 = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ rax_v10+10]");
				if ((UnityEngine.Object)0 != layer)
				{
					obj2++;
					obj += 8;
					obj4 = obj2;
					continue;
				}
				if ((nint)obj2 >= look.Length)
				{
					break;
				}
				return look[obj2];
			}
			return null;
		}
		return (LayerLook)(object)new IndexOutOfRangeException();
	}

	private unsafe static Color GetClear(Color color)
	{
		//IL_0009: Expected native int or pointer, but got VT
		//IL_001b: Expected native int or pointer, but got VT
		((Color*)(nint)color)->a = 0f;
		Color color2 = default;
		((Color*)(nint)color2)->r = color.r;
		return color2;
	}

	public ButtonStateLooks()
	{
		//IL_0020: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0074: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rcx_v4 (Il2CppClass<System.EmptyArray`1<GameScripts.UI.Buttons.ButtonStateLooks+LayerLook>>)+98]");
		hoverLook = (LayerLook[])0;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rcx_v8 (Il2CppClass<System.EmptyArray`1<GameScripts.UI.Buttons.ButtonStateLooks+LayerLook>>)+98]");
		pressedLook = (LayerLook[])0;
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v135 @ rcx_v12 (Il2CppClass<System.EmptyArray`1<GameScripts.UI.Buttons.ButtonStateLooks+LayerLook>>)+98]");
		inactiveLook = (LayerLook[])0;
		base._002Ector();
	}
}
