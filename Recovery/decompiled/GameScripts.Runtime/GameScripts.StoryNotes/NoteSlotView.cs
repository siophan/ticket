using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Services;
using GameScripts.Services.AssetsProvider;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;

namespace GameScripts.StoryNotes;

public class NoteSlotView : MonoBehaviour
{
	private CubequadButton button;

	private TMP_Text number;

	private RectTransform paperHolder;

	private CanvasGroup pickedLook;

	private float transitionDuration = 0.12f;

	private StoryNotePaper paper;

	private int Index__BackingField;

	private Action<NoteSlotView> m_OnPicked;

	public int Index
	{
		get
		{
			return Index__BackingField;
		}
		private set
		{
			Index__BackingField = value;
		}
	}

	public event Action<NoteSlotView> OnPicked
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPicked;
			Action<NoteSlotView> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<NoteSlotView> onPicked;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onPicked = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<NoteSlotView>);
					onPicked = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnPicked;
				Delegate obj3;
				if ((object)obj == this.m_OnPicked)
				{
					this.m_OnPicked = onPicked;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnPicked;
				}
				object obj4 = this + 88;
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
			Delegate obj = this.m_OnPicked;
			Action<NoteSlotView> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<NoteSlotView> onPicked;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onPicked = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<NoteSlotView>);
					onPicked = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnPicked;
				Delegate obj3;
				if ((object)obj == this.m_OnPicked)
				{
					this.m_OnPicked = onPicked;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnPicked;
				}
				object obj4 = this + 88;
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

	private void OnEnable()
	{
		Action value = RaisePicked;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = RaisePicked;
		button.OnClickUp -= value;
	}

	public void Initialize(int index)
	{
		//IL_002e: Expected I, but got Obj
		TMP_Text tMP_Text = number;
		Index__BackingField = index;
		int num = default;
		string text = num.ToString();
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v21 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
	}

	public unsafe void ShowNote(StoryNoteConfig note)
	{
		//IL_001d: Expected VT, but got I4
		//IL_0043: Expected VT, but got I4
		//IL_0303: Expected Obj, but got VT
		//IL_0232: Expected I, but got Obj
		//IL_00a5: Expected VT, but got Obj
		//IL_0266: Expected I, but got Obj
		//IL_0274: Expected VT, but got Obj
		//IL_00ea: Expected I, but got Obj
		//IL_00fe: Expected VT, but got Obj
		//IL_0296: Expected I, but got Obj
		//IL_02aa: Expected VT, but got Obj
		//IL_0170: Expected I, but got Obj
		//IL_0180: Expected VT, but got Obj
		//IL_01ab: Expected I, but got Obj
		//IL_01bb: Expected Obj, but got I
		//IL_02da: Expected VT, but got Ref
		//IL_02df: Expected I, but got Obj
		//IL_02ed: Expected VT, but got Ref
		bool flag = paper;
		Vector3 vector = (Vector3)0;
		if (flag)
		{
			goto IL_0201;
		}
		bool flag2 = note == null;
		vector = (Vector3)0;
		nint num = default;
		NullReferenceException original;
		if (!flag2)
		{
			StoryNotePaper storyNotePaper = (paper = AssetsProvider.Instantiate(note.Paper__BackingField, paperHolder));
			bool flag3 = (object)paper == null;
			num = 5;
			nint num2 = 0;
			vector = (Vector3)storyNotePaper;
			if (!flag3)
			{
				paper.Show(note);
				bool flag4 = (object)paper == null;
				num = unchecked((nint)null);
				num2 = 0;
				vector = (Vector3)note;
				if (!flag4)
				{
					Transform transform = paper.transform;
					bool flag5 = (object)transform == null;
					num = unchecked((nint)null);
					num2 = 0;
					vector = (Vector3)typeof(RectTransform);
					if (!flag5)
					{
						bool flag6 = (object)transform.GetType() != typeof(RectTransform);
						Transform transform2 = null;
						if (!flag6)
						{
							transform2 = transform;
						}
						bool flag7 = (object)transform2 == null;
						num = unchecked((nint)null);
						num2 = 0;
						vector = (Vector3)typeof(RectTransform);
						original = (NullReferenceException)(object)transform;
						if (flag7)
						{
							goto IL_02f2;
						}
						Rect rect = ((RectTransform)transform2).rect;
						bool flag8 = (object)paperHolder == null;
						num = unchecked((nint)null);
						num2 = 0;
						vector = (Vector3)paperHolder;
						if (!flag8)
						{
							Rect rect2 = paperHolder.rect;
							nint num3 = (nint)typeof(Vector3);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v389 @ rax_v18 (Il2CppClass<UnityEngine.Vector3>)+98]");
							object obj = 0;
							object obj3 = default;
							object obj2 = obj3 / obj3;
							object obj4 = obj3 / obj3;
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
							{
								obj2 = obj4;
							}
							object obj5 = obj2 * obj3;
							object obj6 = default;
							transform2.localScale = (Vector3)(&obj6);
							num = unchecked((nint)null);
							num2 = 0;
							vector = (Vector3)(&obj6);
							goto IL_0201;
						}
					}
				}
			}
		}
		goto IL_023c;
		IL_0201:
		CubequadButton cubequadButton = button;
		if ((object)button != null)
		{
			nint num4 = (nint)cubequadButton;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v250 @ rdx_v5 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+470] (should have been resolved before IL gen)");
		}
		goto IL_023c;
		IL_02f2:
		StoryNotePaper storyNotePaper2 = AssetsProvider.Instantiate((StoryNotePaper)(object)original, (Transform)vector, (InjectionMethod)num);
		return;
		IL_023c:
		original = new NullReferenceException();
		goto IL_02f2;
	}

	public void ShowBlank()
	{
		//IL_0061: Expected I, but got Obj
		//IL_0071: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I
		while (true)
		{
			if ((bool)paper)
			{
				GameObject obj = paper.gameObject;
				UnityEngine.Object.Destroy(obj);
			}
			CubequadButton cubequadButton = button;
			nint num = (nint)cubequadButton;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rdx_v4 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rdx_v4 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+488]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v112 @ rax_v7 (should have been resolved before IL gen)");
		}
	}

	public void ShowPicked()
	{
		int num = ShortcutExtensions.DOKill(pickedLook);
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(pickedLook, 1f, transitionDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
	}

	public void HidePicked()
	{
		int num = ShortcutExtensions.DOKill(pickedLook);
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(pickedLook, 0f, transitionDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
	}

	private unsafe void FitPaper()
	{
		//IL_0031: Expected I, but got Obj
		//IL_014c: Expected I, but got Obj
		//IL_00a8: Expected I, but got Obj
		//IL_016f: Expected VT, but got Ref
		bool flag = (object)paper == null;
		IntPtr intPtr = default;
		nint num = intPtr;
		NullReferenceException ex;
		if (!flag)
		{
			Transform transform = paper.transform;
			bool flag2 = (object)transform == null;
			num = (nint)typeof(RectTransform);
			if (!flag2)
			{
				bool flag3 = (object)transform.GetType() != typeof(RectTransform);
				Transform transform2 = null;
				if (!flag3)
				{
					transform2 = transform;
				}
				bool flag4 = (object)transform2 == null;
				num = (nint)typeof(RectTransform);
				ex = (NullReferenceException)(object)transform;
				if (flag4)
				{
					goto IL_0170;
				}
				Rect rect = ((RectTransform)transform2).rect;
				bool flag5 = (object)paperHolder == null;
				num = (nint)paperHolder;
				if (!flag5)
				{
					Rect rect2 = paperHolder.rect;
					object obj2 = default;
					object obj = obj2 / obj2;
					object obj3 = obj2 / obj2;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
					{
						object obj4 = default;
						transform2.localScale = (Vector3)(&obj4);
						return;
					}
				}
			}
		}
		ex = new NullReferenceException();
		goto IL_0170;
		IL_0170:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
	}

	private void FadePickedLook(float alpha)
	{
		int num = ShortcutExtensions.DOKill(pickedLook);
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(pickedLook, alpha, transitionDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
	}

	private void RaisePicked()
	{
		//IL_0039: Expected Obj, but got I
		//IL_0049: Expected Obj, but got I
		//IL_0059: Expected Obj, but got I
		Action<NoteSlotView> onPicked = this.m_OnPicked;
		if (this.m_OnPicked != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rcx_v1 (System.Action`1<GameScripts.StoryNotes.NoteSlotView>)+18]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rcx_v1 (System.Action`1<GameScripts.StoryNotes.NoteSlotView>)+28]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rcx_v1 (System.Action`1<GameScripts.StoryNotes.NoteSlotView>)+40]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v1 (should have been resolved before IL gen)");
		}
	}
}
