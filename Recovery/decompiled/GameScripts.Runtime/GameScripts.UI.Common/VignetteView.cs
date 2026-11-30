using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common;

public class VignetteView : UIPanel
{
	private class VignetteSource
	{
		private readonly UnityEngine.Object Source__BackingField;

		private readonly Color Color__BackingField;

		public UnityEngine.Object Source => Source__BackingField;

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
		}

		public VignetteSource(UnityEngine.Object source, Color color)
		{
			//IL_0024: Expected VT, but got F4
			Source__BackingField = source;
			Color__BackingField = (Color)color.r;
		}
	}

	private CanvasGroup vignetteGroup;

	private Image image;

	private Color defaultColor;

	private float fadeInDuration;

	private float fadeOutDuration;

	private Color defaultFlashColor;

	private float minFlashAlpha;

	private float maxFlashAlpha;

	private float flashInDuration;

	private float flashOutDuration;

	private readonly List<VignetteSource> sources;

	private Tween flashTween;

	private bool isFlashing;

	private bool isFadingOut;

	private unsafe Color SustainedColor
	{
		get
		{
			//IL_00c4: Expected VT, but got Obj
			//IL_00b1: Expected F4, but got VT
			//IL_00ac: Expected native int or pointer, but got VT
			//IL_0061: Expected Obj, but got I4
			//IL_009d: Expected F4, but got I
			//IL_0098: Expected native int or pointer, but got VT
			List<VignetteSource> list = sources;
			if (sources != null)
			{
				Color color = default;
				if (list._size <= 0)
				{
					((Color*)(nint)color)->r = (float)defaultColor;
					return color;
				}
				object obj = list._size - 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				object obj2 = default;
				if (obj2 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v5+18]");
					((Color*)(nint)color)->r = 0f;
					return color;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Color)ex;
		}
	}

	private float SustainedAlpha
	{
		get
		{
			//IL_0040: Expected F4, but got I4
			List<VignetteSource> list = sources;
			if (list._size > 0)
			{
				return 1f;
			}
			return 0f;
		}
	}

	protected override void Awake()
	{
		if (!base.IsVisible__BackingField)
		{
			HideRootNow();
		}
		vignetteGroup.alpha = 0f;
	}

	private void OnDestroy()
	{
		if (flashTween != null)
		{
			TweenExtensions.Kill(flashTween);
		}
		flashTween = null;
		int num = ShortcutExtensions.DOKill(image);
		isFlashing = false;
		int num2 = DOTween.Kill(this);
	}

	public bool IsShownBy(UnityEngine.Object source)
	{
		int num = IndexOf(source);
		int num2 = num >> 31;
		return (byte)(num2 ^ 1) != 0;
	}

	public unsafe void Show(UnityEngine.Object source)
	{
		//IL_0030: Expected VT, but got Ref
		if (source != null)
		{
			Color color = default;
			AddOrPromoteSource(source, (Color)(&color));
			RefreshSustained();
		}
	}

	public unsafe void Show(UnityEngine.Object source, Color color)
	{
		//IL_002f: Expected VT, but got Ref
		if (source != null)
		{
			object obj = default;
			AddOrPromoteSource(source, (Color)(&obj));
			RefreshSustained();
		}
	}

	public void Hide(UnityEngine.Object source)
	{
		//IL_0052: Expected Obj, but got I4
		//IL_005b: Expected Obj, but got I4
		//IL_0130: Expected Obj, but got I
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_00e9: Expected Obj, but got I4
		//IL_00a6: Expected Obj, but got I4
		int num = IndexOf(source);
		if (num >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
		}
		List<VignetteSource> list = sources;
		bool flag = (nint)sources < 0;
		object obj = list._size - 1;
		object obj2 = 0;
		if (!flag)
		{
			object obj3;
			do
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				if (obj2 == null)
				{
					obj2 = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v136 @ rax_v9+10]");
				bool flag2 = (UnityEngine.Object)0 == null;
				bool flag3 = (flag2 ? 1 : 0) < (false ? 1 : 0);
				if (flag2)
				{
					flag3 = (nint)sources < 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
				}
				obj--;
				obj3 = !flag3;
			}
			while (obj3 != null);
		}
		RefreshSustained();
	}

	public void HideAll()
	{
		//IL_016e: Expected I, but got Obj
		//IL_0133: Expected Obj, but got I4
		//IL_0152: Expected VT, but got I
		List<VignetteSource> list = sources;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		if (flashTween != null)
		{
			TweenExtensions.Kill(flashTween);
		}
		flashTween = null;
		int num = ShortcutExtensions.DOKill(this.image);
		List<VignetteSource> list2 = sources;
		isFlashing = false;
		Image image = this.image;
		if (list2._size > 0)
		{
			object obj = list2._size - 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v11+18]");
			Color color = (Color)0;
		}
		else
		{
			Color color = defaultColor;
		}
		nint num2 = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v168 @ r8_v6 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 133 Invalid \"Jump target not found in method: 0x180646CC0\"");
		throw new NullReferenceException();
	}

	public unsafe void Flash(float intensity)
	{
		//IL_000e: Expected VT, but got Ref
		object obj = default;
		Flash((Color)(&obj), intensity);
	}

	public unsafe void Flash(Color color, float intensity)
	{
		//IL_0086: Expected I, but got Obj
		//IL_0099: Invalid comparison between I4 and F4
		//IL_017c: Invalid comparison between I4 and F4
		//IL_018b: Expected F4, but got I4
		//IL_00b9: Expected F4, but got I4
		if (flashTween != null)
		{
			TweenExtensions.Kill(flashTween);
		}
		flashTween = null;
		int num = ShortcutExtensions.DOKill(this.image);
		isFlashing = false;
		int num2 = DOTween.Kill(this);
		isFlashing = true;
		ShowRoot();
		Image image = this.image;
		nint num3 = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v91 @ r8_v4 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
		float num4;
		float num5;
		if (0f > intensity)
		{
			num4 = 0f;
		}
		else
		{
			bool flag = !(1f > intensity);
			num4 = 1f;
			if (!flag)
			{
				num4 = intensity;
			}
			bool flag2 = 0f > num4;
			num5 = 0f;
			if (flag2)
			{
				goto IL_0199;
			}
		}
		bool flag3 = !(1f > num4);
		num5 = 1f;
		if (!flag3)
		{
			num5 = num4;
		}
		goto IL_0199;
		IL_0199:
		float num6 = maxFlashAlpha - minFlashAlpha;
		float num7 = num6 * num5;
		float endValue = num7 + minFlashAlpha;
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(vignetteGroup, endValue, flashInDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		TweenCallback tweenCallback = FadeBackToSustained;
		tweenCallback._002Ector(this, (nint)__ldftn(VignetteView.FadeBackToSustained));
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		Tween tween = default;
		flashTween = tween;
	}

	private unsafe void FadeBackToSustained()
	{
		//IL_00e0: Expected VT, but got Ref
		//IL_003d: Expected Obj, but got I4
		//IL_008d: Expected F4, but got I4
		List<VignetteSource> list = sources;
		if (list._size > 0)
		{
			object obj = list._size - 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
		}
		object obj2 = default;
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTweenModuleUI.DOColor(image, (Color)(&obj2), flashOutDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		List<VignetteSource> list2 = sources;
		TweenerCore<float, float, FloatOptions> tweenerCore2 = DOTweenModuleUI.DOFade(endValue: (list2._size <= 0) ? 0f : 1f, target: vignetteGroup, duration: flashOutDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		TweenCallback tweenCallback = CompleteFlash;
		tweenCallback._002Ector(this, (nint)__ldftn(VignetteView.CompleteFlash));
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		Tween tween = default;
		flashTween = tween;
	}

	private void CompleteFlash()
	{
		//IL_009e: Expected I, but got Obj
		//IL_0063: Expected Obj, but got I4
		//IL_0082: Expected VT, but got I
		isFlashing = false;
		flashTween = null;
		List<VignetteSource> list = sources;
		Image image = this.image;
		if (list._size > 0)
		{
			object obj = list._size - 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rax_v11+18]");
			Color color = (Color)0;
		}
		else
		{
			Color color = defaultColor;
		}
		nint num = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v151 @ r8_v3 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
		List<VignetteSource> list2 = sources;
		if (list2._size == 0)
		{
			HideRoot();
		}
	}

	private void KillFlash()
	{
		if (flashTween != null)
		{
			TweenExtensions.Kill(flashTween);
		}
		flashTween = null;
		int num = ShortcutExtensions.DOKill(image);
		isFlashing = false;
	}

	private void RefreshSustained()
	{
		//IL_017f: Expected Obj, but got I4
		//IL_0232: Expected I, but got Obj
		//IL_01f7: Expected Obj, but got I4
		//IL_0216: Expected VT, but got I
		//IL_00cf: Expected F4, but got I4
		//IL_00d8: Expected Obj, but got I4
		List<VignetteSource> list = sources;
		if (list._size <= 0)
		{
			if (isFlashing)
			{
				return;
			}
			if (base.IsVisible__BackingField && !isFadingOut)
			{
				float num = fadeOutDuration;
				isFadingOut = true;
				Tween tween = FadeTo(0f, fadeOutDuration);
				TweenCallback tweenCallback = CompleteHiding;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
				float num2 = 0f;
				object obj = 0;
			}
		}
		else if (!isFlashing && (!base.IsVisible__BackingField || isFadingOut))
		{
			isFadingOut = false;
			ShowRoot();
			float num = fadeInDuration;
			Tween tween2 = FadeTo(1f, fadeInDuration);
			float num2 = 1f;
			object obj = 0;
		}
		if (!isFlashing)
		{
			List<VignetteSource> list2 = sources;
			Image image = this.image;
			if (list2._size > 0)
			{
				object obj2 = list2._size - 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ rax_v10+18]");
				Color color = (Color)0;
			}
			else
			{
				Color color = defaultColor;
			}
			nint num3 = (nint)image;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v332 @ r8_v5 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
		}
	}

	private void ApplySustainedColor()
	{
		//IL_00ae: Expected I, but got Obj
		//IL_0073: Expected Obj, but got I4
		//IL_0092: Expected VT, but got I
		if (!isFlashing)
		{
			List<VignetteSource> list = sources;
			Image image = this.image;
			if (list._size > 0)
			{
				object obj = list._size - 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rax_v8+18]");
				Color color = (Color)0;
			}
			else
			{
				Color color = defaultColor;
			}
			nint num = (nint)image;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v152 @ r8_v4 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
		}
	}

	private void ShowVignette()
	{
		if (!isFlashing && (!base.IsVisible__BackingField || isFadingOut))
		{
			isFadingOut = false;
			ShowRoot();
			Tween tween = FadeTo(1f, fadeInDuration);
		}
	}

	private void HideVignette()
	{
		if (!isFlashing && base.IsVisible__BackingField && !isFadingOut)
		{
			isFadingOut = true;
			Tween tween = FadeTo(0f, fadeOutDuration);
			TweenCallback tweenCallback = CompleteHiding;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		}
	}

	private void AddOrPromoteSource(UnityEngine.Object source, Color color)
	{
		//IL_023d: Expected VT, but got I4
		//IL_016d: Expected VT, but got F4
		//IL_0027: Expected Obj, but got I4
		//IL_012b: Expected VT, but got I4
		int num = IndexOf(source);
		bool flag = num < 0;
		Color color2 = (Color)0;
		if (!flag)
		{
			List<VignetteSource> list = sources;
			object obj = list._size - 1;
			if (num == (nint)obj)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ rax_v17+18]");
				float num2 = 0f - color.r;
				object obj3 = default;
				object obj2 = obj3 - obj3;
				object obj4 = obj3 - obj3;
				float num3 = num2 * num2;
				object obj5 = obj3 - obj3;
				object obj6 = obj2 * obj2;
				object obj7 = obj4 * obj4;
				float num4 = num3 + (float)obj6;
				object obj8 = obj5 * obj5;
				float num5 = num4 + (float)obj7;
				float num6 = num5 + (float)obj8;
				if (9.9999994E-11f > num6)
				{
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
			color2 = (Color)0;
		}
		List<System.__Canon> list2 = (List<System.__Canon>)(object)sources;
		VignetteSource vignetteSource = new VignetteSource(null, color2);
		vignetteSource.Source__BackingField = source;
		vignetteSource.Color__BackingField = (Color)color.r;
		int version = list2._version + 1;
		list2._version = version;
		System.__Canon[] items = list2._items;
		if (list2._size >= items.Length)
		{
			list2.AddWithResize((System.__Canon)(object)vignetteSource);
			return;
		}
		int size = list2._size + 1;
		list2._size = size;
		int num7 = default;
		items[num7] = (System.__Canon)(object)vignetteSource;
	}

	private int IndexOf(UnityEngine.Object source)
	{
		//IL_0140: Expected Obj, but got I4
		//IL_0113: Expected I4, but got Obj
		//IL_0100: Expected I4, but got I8
		//IL_016c: Expected Obj, but got I
		//IL_009d: Expected Obj, but got I4
		List<VignetteSource> list = sources;
		bool flag = sources == null;
		int num = 0;
		object obj = 0;
		int num2 = 0;
		if (!flag)
		{
			object obj2 = default;
			while (true)
			{
				if (num2 < list._size)
				{
					if (sources == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj2 == null)
					{
						break;
					}
					if (obj == null)
					{
						obj = 1;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rax_v8+10]");
					if ((UnityEngine.Object)0 != source)
					{
						list = sources;
						num++;
						if (sources == null)
						{
							break;
						}
						num2 = num;
						continue;
					}
					return num;
				}
				return -1;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	private void DropDestroyedSources()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_00f0: Expected Obj, but got I
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00af: Expected Obj, but got I4
		//IL_006c: Expected Obj, but got I4
		List<VignetteSource> list = sources;
		bool flag = (nint)sources < 0;
		object obj = list._size - 1;
		object obj2 = 0;
		if (flag)
		{
			return;
		}
		object obj3;
		do
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if (obj2 == null)
			{
				obj2 = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ rax_v5+10]");
			bool flag2 = (UnityEngine.Object)0 == null;
			bool flag3 = (flag2 ? 1 : 0) < (false ? 1 : 0);
			if (flag2)
			{
				flag3 = (nint)sources < 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
			}
			obj--;
			obj3 = !flag3;
		}
		while (obj3 != null);
	}

	private Tween FadeTo(float alpha, float duration)
	{
		int num = DOTween.Kill(this);
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(vignetteGroup, alpha, duration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Tween result = default;
		return result;
	}

	private void CompleteHiding()
	{
		isFadingOut = false;
		HideRoot();
	}

	public VignetteView()
	{
		//IL_0029: Expected VT, but got I
		//IL_0046: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F538A0]");
		defaultColor = (Color)0;
		fadeInDuration = 0.2f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53900]");
		defaultFlashColor = (Color)0;
		fadeOutDuration = 0.35f;
		minFlashAlpha = 0.45f;
		maxFlashAlpha = 1f;
		flashInDuration = 0.05f;
		flashOutDuration = 0.3f;
		List<VignetteSource> list = new List<VignetteSource>();
		sources = list;
		base.fadeDuration = 0.15f;
		((MonoBehaviour)this)._002Ector();
	}
}
