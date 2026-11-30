using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.Common;

public class SpriteRenderersFader : ShowerHider
{
	protected SpriteRenderer[] spriteRenderers;

	private Color[] initialColors;

	protected override void Initialize()
	{
		//IL_003b: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I4
		//IL_004d: Expected Obj, but got I4
		//IL_0056: Expected Obj, but got I4
		//IL_0085: Expected Obj, but got I
		//IL_0133: Expected I, but got Obj
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		SpriteRenderer[] array = spriteRenderers;
		Color[] array2 = new Color[array.Length];
		initialColors = array2;
		SpriteRenderer[] array3 = spriteRenderers;
		object obj = 32;
		object obj2 = 32;
		object obj3 = 0;
		object obj4 = 0;
		while ((nint)obj4 < array3.Length)
		{
			SpriteRenderer[] array4 = spriteRenderers;
			Color[] array5 = initialColors;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ r14_v4+v73 @ rax_v16 (UnityEngine.SpriteRenderer[])]");
			Color color = ((SpriteRenderer)0).color;
			obj3++;
			obj += 8;
			_ = color.r;
			array3 = spriteRenderers;
			obj2 += 16;
			obj4 = obj3;
		}
		base.isInitialized = true;
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
		if (hideOnAwake)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v265 @ rdx_v11 (Il2CppClass<GameScripts.Common.SpriteRenderersFader>)+1D0] (should have been resolved before IL gen)");
		}
	}

	public unsafe void Show(Color color)
	{
		//IL_0010: Expected VT, but got Ref
		object obj = default;
		Show((Color)(&obj), defaultDuration);
	}

	public unsafe void Show(Color color, float duration)
	{
		//IL_000a: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I4
		//IL_003a: Expected Obj, but got I4
		//IL_0043: Expected Obj, but got I4
		//IL_004c: Expected Obj, but got I4
		//IL_00ff: Expected Obj, but got I4
		//IL_0108: Expected Obj, but got I4
		//IL_0111: Expected Obj, but got I4
		//IL_0136: Expected Obj, but got I
		//IL_0071: Expected Obj, but got I
		//IL_015e: Expected VT, but got Ref
		//IL_015e: Expected Obj, but got I
		//IL_0239: Expected VT, but got Ref
		//IL_0239: Expected Obj, but got I
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected Obj, but got Unknown
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected Obj, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected Obj, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		//IL_00a4: Expected Obj, but got I4
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v53 @ rdx_v18 (Il2CppClass<GameScripts.Common.SpriteRenderersFader>)+190] (should have been resolved before IL gen)");
		}
		if (showAlwaysFromInitialValue)
		{
			SpriteRenderer[] array = spriteRenderers;
			object obj = 0;
			object obj2 = 32;
			object obj3 = 0;
			object obj4 = 0;
			float num2 = default;
			while ((nint)obj4 < array.Length)
			{
				SpriteRenderer[] array2 = spriteRenderers;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r14_v6+v206 @ rax_v19 (UnityEngine.SpriteRenderer[])]");
				Color color2 = ((SpriteRenderer)0).color;
				if (obj == null)
				{
					obj = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058D3F0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r14_v6+v206 @ rax_v19 (UnityEngine.SpriteRenderer[])]");
				((SpriteRenderer)0).color = (Color)(&num2);
				array = spriteRenderers;
				obj3++;
				obj2 += 8;
				obj4 = obj3;
			}
		}
		int num3 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		SpriteRenderer[] array3 = spriteRenderers;
		object obj5 = 32;
		object obj6 = 0;
		object obj7 = 0;
		SpriteRenderer[] array4 = spriteRenderers;
		float r = default;
		Sequence s = default;
		bool flag;
		do
		{
			if ((nint)obj7 < array3.Length)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r15_v4+v215 @ rcx_v11 (UnityEngine.SpriteRenderer[])]");
				((Renderer)0).enabled = true;
				SpriteRenderer[] array5 = spriteRenderers;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r15_v4+v217 @ rcx_v13 (UnityEngine.SpriteRenderer[])]");
				TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleSprite.DOColor((SpriteRenderer)0, (Color)(&r), duration);
				Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
				array4 = spriteRenderers;
				obj6++;
				obj5 += 8;
				flag = spriteRenderers != null;
				r = color.r;
				obj7 = obj6;
				array3 = spriteRenderers;
				continue;
			}
			return;
		}
		while (flag);
		throw new NullReferenceException();
	}

	public unsafe override void Show(float duration)
	{
		//IL_000a: Expected I, but got Obj
		//IL_0040: Expected Obj, but got I4
		//IL_0049: Expected Obj, but got I4
		//IL_0052: Expected Obj, but got I4
		//IL_005b: Expected Obj, but got I4
		//IL_010e: Expected Obj, but got I4
		//IL_0117: Expected Obj, but got I4
		//IL_0120: Expected Obj, but got I4
		//IL_0129: Expected Obj, but got I4
		//IL_0080: Expected Obj, but got I
		//IL_0153: Expected Obj, but got I
		//IL_028b: Expected VT, but got Ref
		//IL_028b: Expected Obj, but got I
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Expected Obj, but got Unknown
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Expected Obj, but got Unknown
		//IL_018a: Expected VT, but got Ref
		//IL_018a: Expected Obj, but got I
		//IL_00b3: Expected Obj, but got I4
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected Obj, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected Obj, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected Obj, but got Unknown
		//IL_01fc: Expected Obj, but got I
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v50 @ rdx_v20 (Il2CppClass<GameScripts.Common.SpriteRenderersFader>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v58.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		if (showAlwaysFromInitialValue)
		{
			SpriteRenderer[] array = spriteRenderers;
			object obj = 0;
			object obj2 = 32;
			object obj3 = 0;
			object obj4 = 0;
			float num2 = default;
			while ((nint)obj4 < array.Length)
			{
				SpriteRenderer[] array2 = spriteRenderers;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ r14_v6+v223 @ rax_v23 (UnityEngine.SpriteRenderer[])]");
				Color color = ((SpriteRenderer)0).color;
				if (obj == null)
				{
					obj = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058D3F0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ r14_v6+v223 @ rax_v23 (UnityEngine.SpriteRenderer[])]");
				((SpriteRenderer)0).color = (Color)(&num2);
				array = spriteRenderers;
				obj3++;
				obj2 += 8;
				obj4 = obj3;
			}
		}
		int num3 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		SpriteRenderer[] array3 = spriteRenderers;
		object obj5 = 32;
		object obj6 = 0;
		object obj7 = 32;
		object obj8 = 0;
		object obj9 = default;
		Sequence s = default;
		bool flag;
		do
		{
			if ((nint)obj8 < array3.Length)
			{
				SpriteRenderer[] array4 = spriteRenderers;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ rbx_v7+v226 @ rax_v14 (UnityEngine.SpriteRenderer[])]");
				((Renderer)0).enabled = true;
				SpriteRenderer[] array5 = spriteRenderers;
				Color[] array6 = initialColors;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ rbx_v7+v227 @ rax_v16 (UnityEngine.SpriteRenderer[])]");
				TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleSprite.DOColor((SpriteRenderer)0, (Color)(&obj9), duration);
				Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
				array3 = spriteRenderers;
				obj6++;
				obj7 += 8;
				obj5 += 16;
				flag = spriteRenderers != null;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ r12_v4+v228 @ rax_v17 (UnityEngine.Color[])]");
				obj9 = 0;
				obj8 = obj6;
				continue;
			}
			return;
		}
		while (flag);
		throw new NullReferenceException();
	}

	public unsafe override void ShowNow()
	{
		//IL_000a: Expected I, but got Obj
		//IL_0054: Expected Obj, but got I4
		//IL_005d: Expected Obj, but got I4
		//IL_0066: Expected Obj, but got I4
		//IL_006f: Expected Obj, but got I4
		//IL_00ac: Expected VT, but got Ref
		//IL_00ac: Expected Obj, but got I
		//IL_00d1: Expected Obj, but got I
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v40 @ rdx_v12 (Il2CppClass<GameScripts.Common.SpriteRenderersFader>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v48.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		SpriteRenderer[] array = spriteRenderers;
		object obj = 32;
		object obj2 = 32;
		object obj3 = 0;
		object obj4 = 0;
		object obj6 = default;
		while ((nint)obj4 < array.Length)
		{
			SpriteRenderer[] array2 = spriteRenderers;
			object obj5 = obj + (object)initialColors;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rsi_v4+v130 @ rax_v12 (UnityEngine.SpriteRenderer[])]");
			((SpriteRenderer)0).color = (Color)(&obj6);
			SpriteRenderer[] array3 = spriteRenderers;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rsi_v4+v131 @ rax_v14 (UnityEngine.SpriteRenderer[])]");
			((Renderer)0).enabled = true;
			array = spriteRenderers;
			obj3++;
			obj += 16;
			obj2 += 8;
			obj6 = obj5;
			obj4 = obj3;
		}
	}

	public override void Hide(float duration)
	{
		//IL_000a: Expected I, but got Obj
		//IL_006c: Expected Obj, but got I4
		//IL_0075: Expected Obj, but got I4
		//IL_007e: Expected Obj, but got I4
		//IL_0103: Expected I, but got Obj
		//IL_00ac: Expected Obj, but got I
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v47 @ rdx_v15 (Il2CppClass<GameScripts.Common.SpriteRenderersFader>)+190] (should have been resolved before IL gen)");
		}
		Action onHidden = base.OnHidden;
		base.IsShown__BackingField = false;
		if (base.OnHidden != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v55.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		SpriteRenderer[] array = spriteRenderers;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		Sequence s = default;
		while ((nint)obj3 < array.Length)
		{
			SpriteRenderer[] array2 = spriteRenderers;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rdi_v4+v140 @ rcx_v16 (UnityEngine.SpriteRenderer[])]");
			TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleSprite.DOFade((SpriteRenderer)0, 0f, duration);
			Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
			array = spriteRenderers;
			obj2++;
			obj += 8;
			obj3 = obj2;
		}
		nint num3 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ rax_v13 (Il2CppClass<GameScripts.Common.SpriteRenderersFader>)+1D8]");
		TweenCallback tweenCallback = new TweenCallback(this, (IntPtr)0);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public unsafe override void HideNow()
	{
		//IL_000a: Expected I, but got Obj
		//IL_005d: Expected Obj, but got I4
		//IL_0066: Expected Obj, but got I4
		//IL_006f: Expected Obj, but got I4
		//IL_0094: Expected Obj, but got I
		//IL_014f: Expected VT, but got Ref
		//IL_014f: Expected Obj, but got I
		//IL_00d0: Expected Obj, but got I
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v45 @ rdx_v13 (Il2CppClass<GameScripts.Common.SpriteRenderersFader>)+190] (should have been resolved before IL gen)");
		}
		Action onHidden = base.OnHidden;
		base.IsShown__BackingField = false;
		if (base.OnHidden != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v53.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		SpriteRenderer[] array = spriteRenderers;
		bool flag = false;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		float num3 = default;
		while ((nint)obj3 < array.Length)
		{
			SpriteRenderer[] array2 = spriteRenderers;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ r14_v4+v148 @ rax_v12 (UnityEngine.SpriteRenderer[])]");
			Color color = ((SpriteRenderer)0).color;
			if (!flag)
			{
				flag = true;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058D3F0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ r14_v4+v148 @ rax_v12 (UnityEngine.SpriteRenderer[])]");
			((SpriteRenderer)0).color = (Color)(&num3);
			SpriteRenderer[] array3 = spriteRenderers;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ r14_v4+v149 @ rax_v17 (UnityEngine.SpriteRenderer[])]");
			((Renderer)0).enabled = false;
			array = spriteRenderers;
			obj2++;
			obj += 8;
			obj3 = obj2;
		}
	}

	public SpriteRenderersFader()
	{
		defaultDuration = 0.2f;
		((MonoBehaviour)this)._002Ector();
	}
}
