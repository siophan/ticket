using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Services.AssetsProvider;
using GameScripts.UI.Common;
using UnityEngine;

namespace GameScripts.StoryNotes;

public class StoryNoteView : UIPanel
{
	private RectTransform paperHolder;

	private float riseDistance = 160f;

	private float riseTilt = 3f;

	private float riseDuration = 0.45f;

	private float sinkDuration = 0.3f;

	private float screenMargin = 16f;

	private StoryNotePaper paper;

	private Sequence motion;

	public void Show(StoryNoteConfig note)
	{
		if ((bool)paper)
		{
			GameObject obj = paper.gameObject;
			UnityEngine.Object.Destroy(obj);
		}
		StoryNotePaper storyNotePaper = AssetsProvider.Instantiate(note.Paper__BackingField, paperHolder);
		paper = storyNotePaper;
		paper.Show(note);
		FitPaper();
		ShowRoot();
		Rise();
	}

	public void Hide()
	{
		HideRoot();
		Sink();
	}

	public void HideNow()
	{
		if (motion != null)
		{
			TweenExtensions.Kill(motion);
		}
		HideRootNow();
	}

	private void ReplacePaper(StoryNoteConfig note)
	{
		if ((bool)paper)
		{
			GameObject obj = paper.gameObject;
			UnityEngine.Object.Destroy(obj);
		}
		StoryNotePaper storyNotePaper = AssetsProvider.Instantiate(note.Paper__BackingField, paperHolder);
		paper = storyNotePaper;
		paper.Show(note);
		FitPaper();
	}

	private unsafe void FitPaper()
	{
		//IL_0031: Expected I, but got Obj
		//IL_0477: Expected I, but got Obj
		//IL_00ab: Expected I, but got Obj
		//IL_00b9: Expected I, but got Obj
		//IL_0499: Expected I, but got Obj
		//IL_04a7: Expected I, but got Obj
		//IL_04e0: Expected I, but got Obj
		//IL_04e8: Expected I, but got Obj
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected Obj, but got Unknown
		//IL_0179: Expected I, but got Obj
		//IL_01ad: Expected Obj, but got I
		//IL_0201: Expected I, but got Obj
		//IL_023f: Expected I, but got Obj
		//IL_0277: Expected F4, but got I4
		//IL_0290: Expected I, but got Obj
		//IL_02ef: Expected I, but got Obj
		//IL_0519: Expected VT, but got Ref
		//IL_036d: Expected I, but got Obj
		//IL_03a5: Expected Obj, but got F4
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Expected Obj, but got Unknown
		//IL_03e7: Expected Obj, but got I4
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Expected Obj, but got Unknown
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Expected Obj, but got Unknown
		Component component = paper;
		bool flag = (object)paper == null;
		IntPtr intPtr = default;
		nint num = intPtr;
		Transform transform2;
		if (!flag)
		{
			Transform transform = paper.transform;
			bool flag2 = (object)transform == null;
			num = (nint)typeof(RectTransform);
			if (!flag2)
			{
				bool flag3 = (object)transform.GetType() != typeof(RectTransform);
				transform2 = null;
				if (!flag3)
				{
					transform2 = transform;
				}
				bool flag4 = (object)transform2 == null;
				num = (nint)typeof(RectTransform);
				if (flag4)
				{
					goto IL_0562;
				}
				Rect rect = ((RectTransform)transform2).rect;
				Transform transform3 = base.transform;
				bool flag5 = (object)transform3 == null;
				nint num2 = unchecked((nint)null);
				num = (nint)typeof(RectTransform);
				component = transform3;
				if (!flag5)
				{
					bool flag6 = (object)transform3.GetType() != typeof(RectTransform);
					Component component2 = null;
					if (!flag6)
					{
						component2 = transform3;
					}
					bool flag7 = (object)component2 == null;
					num2 = unchecked((nint)null);
					num = (nint)typeof(RectTransform);
					component = transform3;
					if (flag7)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
						goto IL_0562;
					}
					bool flag8 = (object)transform3.GetType() != typeof(RectTransform);
					Component component3 = null;
					if (!flag8)
					{
						component3 = transform3;
					}
					Rect rect2 = ((RectTransform)component3).rect;
					bool flag9 = (object)paperHolder == null;
					num2 = unchecked((nint)null);
					num = (nint)component3;
					component = paperHolder;
					if (!flag9)
					{
						Vector2 anchoredPosition = paperHolder.anchoredPosition;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
						object obj2 = default;
						object obj = obj2 & 0;
						nint num3 = (nint)typeof(Vector3);
						float num4 = (float)obj + screenMargin;
						float num5 = screenMargin + screenMargin;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v498 @ rax_v18 (Il2CppClass<UnityEngine.Vector3>)+98]");
						object obj3 = 0;
						float num6 = num4 + num4;
						object obj4 = default;
						float num7 = (float)obj4 - num5;
						float num8 = (float)obj4 - num6;
						float[] array = new float[3];
						bool flag10 = array == null;
						num2 = unchecked((nint)null);
						num = 3;
						component = (Component)(object)typeof(float[]);
						if (!flag10)
						{
							bool flag11 = array.Length <= 0;
							num2 = unchecked((nint)null);
							num = 3;
							component = (Component)(object)typeof(float[]);
							if (!flag11)
							{
								array[0] = 1.0653532E+09f;
								bool flag12 = array.Length <= 1;
								num2 = unchecked((nint)null);
								num = 3;
								component = (Component)(object)typeof(float[]);
								if (!flag12)
								{
									float num9 = num7 / (float)obj4;
									array[1] = num9;
									bool flag13 = array.Length <= 2;
									num2 = unchecked((nint)null);
									num = 3;
									component = (Component)(object)typeof(float[]);
									if (!flag13)
									{
										float num10 = num8 / (float)obj4;
										array[2] = num10;
										if (array.Length == 0)
										{
											goto IL_050c;
										}
										bool flag14 = array.Length <= 0;
										num2 = unchecked((nint)null);
										num = array.Length;
										component = (Component)(object)typeof(float[]);
										if (!flag14)
										{
											object obj5 = array[0];
											if (array.Length <= 1)
											{
												goto IL_050c;
											}
											object obj6 = array + 36;
											num = 1;
											component = (Component)1;
											while (true)
											{
												bool flag15 = (nint)component >= array.Length;
												num2 = array.Length;
												if (flag15)
												{
													break;
												}
												if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6))
												{
													obj5 = obj6;
												}
												component = (Component)(component + 1);
												num++;
												obj6 += 4;
												if (num < array.Length)
												{
													continue;
												}
												goto IL_050c;
											}
										}
									}
								}
							}
							throw new IndexOutOfRangeException();
						}
					}
				}
			}
		}
		throw new NullReferenceException();
		IL_050c:
		object obj7 = default;
		transform2.localScale = (Vector3)(&obj7);
		return;
		IL_0562:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
	}

	private unsafe void Rise()
	{
		//IL_0091: Expected I, but got Obj
		//IL_00c7: Expected I, but got Obj
		//IL_00d7: Expected Obj, but got I
		//IL_00b4: Expected I, but got Obj
		//IL_0264: Expected I, but got Obj
		//IL_0153: Expected VT, but got Ref
		//IL_01dd: Expected VT, but got Ref
		NullReferenceException ex;
		if ((object)paper != null)
		{
			Transform transform = paper.transform;
			bool flag = (object)transform == null;
			RectTransform rectTransform = null;
			nint num;
			if (!flag)
			{
				bool flag2 = (object)transform.GetType() != typeof(RectTransform);
				Transform transform2 = null;
				if (!flag2)
				{
					transform2 = transform;
				}
				bool flag3 = (object)transform2 == null;
				rectTransform = (RectTransform)transform2;
				num = (nint)typeof(RectTransform);
				ex = (NullReferenceException)(object)transform;
				if (flag3)
				{
					goto IL_027a;
				}
			}
			bool flag4 = motion == null;
			num = (nint)typeof(RectTransform);
			if (!flag4)
			{
				TweenExtensions.Kill(motion);
				num = unchecked((nint)null);
			}
			nint num2 = (nint)typeof(Vector2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rax_v8 (Il2CppClass<UnityEngine.Vector2>)+98]");
			object obj = 0;
			float num3 = riseDistance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rcx_v7+18]");
			float num4 = num3 * 0f;
			float num5 = riseDistance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rcx_v7+1C]");
			float num6 = num5 * 0f;
			if ((object)rectTransform != null)
			{
				Vector2 vector = default;
				rectTransform.anchoredPosition = vector;
				Vector3 euler = default;
				Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
				rectTransform.localRotation = (Quaternion)(&euler);
				Sequence sequence = DOTween.Sequence();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
				GameObject gameObject = base.gameObject;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
				TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTweenModuleUI.DOAnchorPos(rectTransform, vector, riseDuration);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				Sequence s2 = default;
				Tween t = default;
				Sequence s = TweenSettingsExtensions.Join(s2, t);
				float num7 = default;
				TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore2 = ShortcutExtensions.DOLocalRotate(rectTransform, (Vector3)(&num7), riseDuration);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				Tween t2 = default;
				Sequence sequence2 = TweenSettingsExtensions.Join(s, t2);
				motion = sequence2;
				return;
			}
		}
		ex = new NullReferenceException();
		goto IL_027a;
		IL_027a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
	}

	private unsafe void Sink()
	{
		//IL_01be: Expected I, but got Obj
		//IL_01ee: Expected I, but got Obj
		//IL_0177: Expected VT, but got Ref
		if (!paper)
		{
			return;
		}
		NullReferenceException ex;
		nint num;
		if ((object)paper != null)
		{
			Transform transform = paper.transform;
			bool flag = (object)transform == null;
			RectTransform target = null;
			if (!flag)
			{
				bool flag2 = (object)transform.GetType() != typeof(RectTransform);
				Transform transform2 = null;
				if (!flag2)
				{
					transform2 = transform;
				}
				bool flag3 = (object)transform2 == null;
				target = (RectTransform)transform2;
				num = (nint)typeof(RectTransform);
				ex = (NullReferenceException)(object)transform;
				if (flag3)
				{
					goto IL_0204;
				}
			}
			if (motion != null)
			{
				TweenExtensions.Kill(motion);
			}
			Sequence sequence = DOTween.Sequence();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			GameObject gameObject = base.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
			Vector2 endValue = default;
			TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTweenModuleUI.DOAnchorPos(target, endValue, sinkDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Sequence s2 = default;
			Tween t = default;
			Sequence s = TweenSettingsExtensions.Join(s2, t);
			object obj = default;
			TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore2 = ShortcutExtensions.DOLocalRotate(target, (Vector3)(&obj), sinkDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Tween t2 = default;
			Sequence sequence2 = TweenSettingsExtensions.Join(s, t2);
			motion = sequence2;
			return;
		}
		ex = new NullReferenceException();
		num = unchecked((nint)null);
		goto IL_0204;
		IL_0204:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
	}
}
