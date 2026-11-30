using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.TicketScanners.Display;

public class TicketScannerScreenGlass : MonoBehaviour
{
	[Serializable]
	private class GlassLayer
	{
		public Image Image
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public float TierBrightness
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		} = 1f;
	}

	private GlassLayer[] layers;

	private float fadeDuration;

	private Color[] idleColors;

	private Sequence fade;

	private void OnDestroy()
	{
		if (fade != null)
		{
			TweenExtensions.Kill(fade);
		}
	}

	public unsafe void ShowTier(Color tierColor)
	{
		//IL_0029: Expected Obj, but got I4
		//IL_0033: Expected Obj, but got I4
		//IL_003c: Expected Obj, but got I4
		//IL_005b: Expected Obj, but got I
		//IL_0091: Expected Obj, but got I
		//IL_00ac: Expected VT, but got Ref
		//IL_00ac: Expected Obj, but got I
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		CaptureIdleColors();
		StartFade();
		GlassLayer[] array = layers;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		GlassLayer[] array2 = layers;
		float num2 = default;
		while ((nint)obj3 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ r14_v4+v170 @ rax_v8 (GlassLayer[])]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v165 @ rcx_v6+18]");
			float num = 0f * tierColor.r;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ r14_v4+v170 @ rax_v8 (GlassLayer[])]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v306 @ rcx_v8+10]");
			TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleUI.DOColor((Image)0, (Color)(&num2), fadeDuration);
			Sequence sequence = TweenSettingsExtensions.Join(fade, t);
			array2 = layers;
			obj2++;
			obj += 8;
			num2 = num;
			array = layers;
			obj3 = obj2;
		}
	}

	public unsafe void ShowIdle()
	{
		//IL_0029: Expected Obj, but got I4
		//IL_0032: Expected Obj, but got I4
		//IL_003b: Expected Obj, but got I4
		//IL_004e: Expected Obj, but got I4
		//IL_0063: Expected Obj, but got I
		//IL_0092: Expected VT, but got Ref
		//IL_0092: Expected Obj, but got I
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00f7: Expected Obj, but got I
		CaptureIdleColors();
		StartFade();
		GlassLayer[] array = layers;
		object obj = 32;
		object obj2 = 32;
		object obj3 = 0;
		GlassLayer[] array2 = layers;
		object obj4 = 0;
		object obj6 = default;
		while ((nint)obj4 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rsi_v4+v123 @ rax_v8 (GlassLayer[])]");
			object obj5 = 0;
			Color[] array3 = idleColors;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v119 @ rcx_v6+10]");
			TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleUI.DOColor((Image)0, (Color)(&obj6), fadeDuration);
			Sequence sequence = TweenSettingsExtensions.Join(fade, t);
			array2 = layers;
			obj3++;
			obj += 8;
			obj2 += 16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ r14_v4+v124 @ rax_v9 (UnityEngine.Color[])]");
			obj6 = 0;
			array = layers;
			obj4 = obj3;
		}
	}

	private void StartFade()
	{
		if (fade != null)
		{
			TweenExtensions.Kill(fade);
		}
		Sequence sequence = DOTween.Sequence();
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		fade = sequence2;
	}

	private void CaptureIdleColors()
	{
		//IL_004a: Expected Obj, but got I4
		//IL_0053: Expected Obj, but got I4
		//IL_005c: Expected Obj, but got I4
		//IL_0065: Expected Obj, but got I4
		//IL_0093: Expected Obj, but got I
		//IL_00a8: Expected Obj, but got I
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected Obj, but got Unknown
		if (idleColors == null)
		{
			GlassLayer[] array = layers;
			Color[] array2 = new Color[array.Length];
			idleColors = array2;
			GlassLayer[] array3 = layers;
			object obj = 32;
			object obj2 = 32;
			object obj3 = 0;
			object obj4 = 0;
			while ((nint)obj4 < array3.Length)
			{
				GlassLayer[] array4 = layers;
				Color[] array5 = idleColors;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ r14_v5+v130 @ rax_v11 (GlassLayer[])]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v135 @ rcx_v9+10]");
				object obj6 = 0;
				object obj7 = obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v293 @ r8_v5+290] (should have been resolved before IL gen)");
				obj3++;
				obj += 8;
				array3 = layers;
				obj2 += 16;
				obj4 = obj3;
			}
		}
	}

	public TicketScannerScreenGlass()
	{
		//IL_0020: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rcx_v4 (Il2CppClass<System.EmptyArray`1<GameScripts.TicketScanners.Display.TicketScannerScreenGlass+GlassLayer>>)+98]");
		layers = (GlassLayer[])0;
		fadeDuration = 0.25f;
		base._002Ector();
	}
}
