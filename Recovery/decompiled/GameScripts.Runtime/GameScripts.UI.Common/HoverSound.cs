using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.UI.Buttons;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.UI.Common;

public class HoverSound : MonoBehaviour, IInjectable, IPointerEnterHandler, IEventSystemHandler, ISelectHandler
{
	private Selectable control;

	private SoundId sound = SoundId.MenuItemHovered;

	private bool playsForMouse = true;

	private IAudioService audioService;

	private bool IsUsable
	{
		get
		{
			//IL_0103: Expected I4, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_0061: Expected I, but got Obj
			//IL_0069: Expected I, but got Obj
			//IL_0079: Expected Obj, but got I
			//IL_00b5: Expected Obj, but got I
			Selectable selectable = control;
			if ((object)control != null)
			{
				nint num = (nint)selectable;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v38 @ rdx_v1 (Il2CppClass<UnityEngine.UI.Selectable>)+2B0] (should have been resolved before IL gen)");
				bool flag = default;
				if (!flag)
				{
					return flag;
				}
				Selectable selectable2 = control;
				if ((object)control != null)
				{
					nint num2 = (nint)typeof(BaseButton);
					nint num3 = (nint)selectable2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r8_v2 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+128]");
					object obj = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r9_v2 (Il2CppClass<UnityEngine.UI.Selectable>)+128]");
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r8_v2 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+128]");
					if (num4 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r9_v2 (Il2CppClass<UnityEngine.UI.Selectable>)+A8]");
						object obj2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rcx_v5+FFFFFFF8+v117 @ rcx_v4*8]");
						if (0 == (nint)typeof(BaseButton))
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rax_v5 (UnityEngine.UI.Selectable)+108]");
							return false;
						}
					}
				}
				return true;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private void Construct(IAudioService audioService)
	{
		this.audioService = audioService;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		//IL_002d: Expected I, but got Obj
		//IL_003d: Expected Obj, but got I
		//IL_005a: Expected Obj, but got I
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_009c: Invalid comparison between F4 and Obj
		//IL_00bb: Invalid comparison between F4 and I4
		//IL_00e4: Expected Obj, but got I4
		if (playsForMouse)
		{
			nint num = (nint)typeof(Vector2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rax_v3 (Il2CppClass<UnityEngine.Vector2>)+98]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [eventData @ rdx (UnityEngine.EventSystems.PointerEventData)+150]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v27 @ r8_v2+4]");
			object obj2 = num2 - 0;
			object obj3 = eventData.delta__BackingField - obj;
			object obj4 = obj2 * obj2;
			object obj5 = obj3 * obj3;
			object obj6 = obj5 + obj4;
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)9.9999994E-11f) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
			float num3 = 9.9999994E-11f - (float)obj6;
			bool flag2 = num3 == 0f;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			object obj7 = flag4 & flag3;
			if (obj7 == null)
			{
				Play();
			}
		}
	}

	public void OnSelect(BaseEventData eventData)
	{
		//IL_0013: Expected I, but got Obj
		//IL_001b: Expected I, but got Obj
		//IL_002b: Expected Obj, but got I
		//IL_0067: Expected Obj, but got I
		if (eventData == null)
		{
			return;
		}
		nint num = (nint)typeof(AxisEventData);
		nint num2 = (nint)eventData;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rdx_v2 (Il2CppClass<UnityEngine.EventSystems.AxisEventData>)+128]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r8_v2 (Il2CppClass<UnityEngine.EventSystems.BaseEventData>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rdx_v2 (Il2CppClass<UnityEngine.EventSystems.AxisEventData>)+128]");
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r8_v2 (Il2CppClass<UnityEngine.EventSystems.BaseEventData>)+A8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rax_v4+FFFFFFF8+v42 @ rax_v3*8]");
			if (0 == (nint)typeof(AxisEventData))
			{
				Play();
			}
		}
	}

	private void Play()
	{
		//IL_000d: Expected I, but got Obj
		//IL_006b: Expected I, but got Obj
		//IL_0073: Expected I, but got Obj
		//IL_0083: Expected Obj, but got I
		//IL_00bf: Expected Obj, but got I
		Selectable selectable = control;
		nint num = (nint)selectable;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v53 @ rdx_v2 (Il2CppClass<UnityEngine.UI.Selectable>)+2B0] (should have been resolved before IL gen)");
		object obj = default;
		if (obj == null)
		{
			return;
		}
		Selectable selectable2 = control;
		if ((object)control != null)
		{
			nint num2 = (nint)typeof(BaseButton);
			nint num3 = (nint)selectable2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ r8_v5 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+128]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v119 @ r9_v5 (Il2CppClass<UnityEngine.UI.Selectable>)+128]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ r8_v5 (Il2CppClass<GameScripts.UI.Buttons.BaseButton>)+128]");
			if (num4 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v119 @ r9_v5 (Il2CppClass<UnityEngine.UI.Selectable>)+A8]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ rax_v12+FFFFFFF8+v154 @ rax_v11*8]");
				if (0 == (nint)typeof(BaseButton))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rdx_v5 (UnityEngine.UI.Selectable)+108]");
					if ((nint)0 == 0)
					{
						return;
					}
				}
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015690");
	}
}
