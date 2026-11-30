using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.Tickets;

public class TicketPrintSpot : MonoBehaviour
{
	private static readonly int BaseMapId;

	private static readonly int BaseColorId;

	private MeshRenderer glowRenderer;

	private Color fadedTint;

	private float fadeDuration;

	private float highlightPunch;

	private float highlightPunchDuration;

	private float streakGlowRiseDuration;

	private float streakGlowHoldDuration;

	private float streakGlowFadeDuration;

	private MeshRenderer symbolRenderer;

	private MaterialPropertyBlock symbolProperties;

	private MaterialPropertyBlock glowProperties;

	private Color glowColor;

	private float glowOpacity;

	private Tween fade;

	private Tween glow;

	private Tween punch;

	private TicketTierId Symbol__BackingField;

	public TicketTierId Symbol
	{
		get
		{
			return Symbol__BackingField;
		}
		private set
		{
			Symbol__BackingField = value;
		}
	}

	private MeshRenderer SymbolRenderer
	{
		get
		{
			if ((bool)symbolRenderer)
			{
				return symbolRenderer;
			}
			return symbolRenderer = GetComponent<MeshRenderer>();
		}
	}

	private MaterialPropertyBlock SymbolProperties
	{
		get
		{
			MaterialPropertyBlock result = symbolProperties;
			if (symbolProperties == null)
			{
				result = (symbolProperties = new MaterialPropertyBlock());
			}
			return result;
		}
	}

	private MaterialPropertyBlock GlowProperties
	{
		get
		{
			MaterialPropertyBlock result = glowProperties;
			if (glowProperties == null)
			{
				result = (glowProperties = new MaterialPropertyBlock());
			}
			return result;
		}
	}

	private void OnDestroy()
	{
		if (fade != null)
		{
			TweenExtensions.Kill(fade);
		}
		if (glow != null)
		{
			TweenExtensions.Kill(glow);
		}
		if (punch != null)
		{
			TweenExtensions.Kill(punch);
		}
	}

	public unsafe void Print(TicketTierId symbol, Texture2D texture)
	{
		//IL_00ba: Expected I, but got Obj
		//IL_00cf: Expected Obj, but got I
		//IL_00e0: Expected I4, but got Obj
		//IL_011e: Expected I, but got Obj
		//IL_012e: Expected Obj, but got I
		//IL_0147: Expected VT, but got Ref
		Symbol__BackingField = symbol;
		if (glow != null)
		{
			TweenExtensions.Kill(glow);
		}
		ApplyGlowOpacity(0f);
		glowRenderer.enabled = false;
		MeshRenderer meshRenderer = SymbolRenderer;
		MaterialPropertyBlock dest = symbolProperties;
		if (symbolProperties == null)
		{
			dest = (symbolProperties = new MaterialPropertyBlock());
		}
		((Renderer)meshRenderer).Internal_GetPropertyBlock(dest);
		MaterialPropertyBlock materialPropertyBlock = symbolProperties;
		if (symbolProperties == null)
		{
			materialPropertyBlock = (symbolProperties = new MaterialPropertyBlock());
		}
		nint num = (nint)typeof(TicketPrintSpot);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rdx_v9 (Il2CppClass<GameScripts.Tickets.TicketPrintSpot>)+98]");
		object obj = 0;
		materialPropertyBlock.SetTextureImpl((int)obj, (Texture)texture);
		MaterialPropertyBlock materialPropertyBlock2 = symbolProperties;
		if (symbolProperties == null)
		{
			materialPropertyBlock2 = (symbolProperties = new MaterialPropertyBlock());
		}
		nint num2 = (nint)typeof(TicketPrintSpot);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v329 @ rax_v17 (Il2CppClass<GameScripts.Tickets.TicketPrintSpot>)+98]");
		object obj2 = 0;
		MaterialPropertyBlock materialPropertyBlock3 = materialPropertyBlock2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v331 @ rdx_v13+4]");
		object obj3 = default;
		materialPropertyBlock3.SetColor(0, (Color)(&obj3));
		MeshRenderer meshRenderer2 = SymbolRenderer;
		MaterialPropertyBlock properties = symbolProperties;
		if (symbolProperties == null)
		{
			properties = (symbolProperties = new MaterialPropertyBlock());
		}
		((Renderer)meshRenderer2).Internal_SetPropertyBlock(properties);
	}

	public unsafe Rect GetFoilRect(ScratchSurface surface)
	{
		//IL_017d: Expected VT, but got Obj
		//IL_0071: Expected VT, but got Ref
		//IL_0115: Expected VT, but got Ref
		//IL_0165: Expected native int or pointer, but got VT
		Transform transform = base.transform;
		float num2;
		float num3 = default;
		float num6;
		if ((object)transform != null)
		{
			float z = default;
			Vector3 vector = transform.TransformPoint(-0.5f, -0.5f, z);
			if ((object)surface != null && (object)surface.foilArea != null)
			{
				float num = default;
				Vector3 vector2 = surface.foilArea.InverseTransformPoint((Vector3)(&num));
				num2 = num3 + 0.5f;
				float num4 = vector2.x + 0.5f;
				Transform transform2 = base.transform;
				if ((object)transform2 != null)
				{
					Vector3 vector3 = transform2.TransformPoint(0.5f, 0.5f, z);
					if ((object)surface.foilArea != null)
					{
						Vector3 vector4 = surface.foilArea.InverseTransformPoint((Vector3)(&num));
						float num5 = vector4.x + 0.5f;
						num6 = vector4.y + 0.5f;
						if (num4 > num5)
						{
							goto IL_015d;
						}
						if (num4 < num5)
						{
							goto IL_01be;
						}
						goto IL_01d8;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Rect)ex;
		IL_01be:
		if (!(num2 < num6))
		{
			goto IL_015d;
		}
		goto IL_01d8;
		IL_01d8:
		if (num2 > num6)
		{
			goto IL_015d;
		}
		goto IL_01be;
		IL_015d:
		Rect rect = default;
		((Rect*)(nint)rect)->m_XMin = num3;
		return rect;
	}

	public unsafe void Highlight(Color color)
	{
		//IL_0043: Expected VT, but got F4
		//IL_00fe: Expected VT, but got Ref
		if (glow != null)
		{
			TweenExtensions.Kill(glow);
		}
		glowColor = (Color)color.r;
		ApplyGlowOpacity(glowOpacity);
		glowRenderer.enabled = true;
		Tween tween = TweenGlow(1f, fadeDuration);
		glow = tween;
		if (punch != null)
		{
			TweenExtensions.Kill(punch, complete: true);
		}
		Transform target = base.transform;
		Transform transform = base.transform;
		Vector3 localScale = transform.localScale;
		object obj = default;
		float elasticity = default;
		Tweener tweener = ShortcutExtensions.DOPunchScale(target, (Vector3)(&obj), highlightPunchDuration, 1, elasticity);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween2 = default;
		punch = tween2;
	}

	public void PulseGlow(Color color, float peak)
	{
		//IL_0029: Expected VT, but got F4
		if (glow != null)
		{
			TweenExtensions.Kill(glow);
		}
		glowColor = (Color)color.r;
		ApplyGlowOpacity(glowOpacity);
		glowRenderer.enabled = true;
		Sequence s = DOTween.Sequence();
		Tween tween = TweenGlow(peak, streakGlowRiseDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence s2 = TweenSettingsExtensions.Append(s, t);
		Sequence s3 = TweenSettingsExtensions.AppendInterval(s2, streakGlowHoldDuration);
		Tween tween2 = TweenGlow(0f, streakGlowFadeDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		Sequence sequence = TweenSettingsExtensions.Append(s3, t2);
		TweenCallback tweenCallback = HideGlowNow;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween3 = default;
		glow = tween3;
	}

	public void Fade()
	{
		//IL_0080: Invalid comparison between I4 and F4
		if (fade != null)
		{
			TweenExtensions.Kill(fade);
		}
		TweenCallback<float> onVirtualUpdate = ApplyFade;
		Tweener tweener = DOVirtual.Float(0f, 1f, fadeDuration, onVirtualUpdate);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		fade = tween;
		if (0f < glowOpacity)
		{
			if (glow != null)
			{
				TweenExtensions.Kill(glow);
			}
			Tween tween2 = TweenGlow(0f, fadeDuration);
			TweenCallback tweenCallback = HideGlowNow;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
			Tween tween3 = default;
			glow = tween3;
		}
	}

	private void ShowGlow(Color color)
	{
		//IL_0043: Expected VT, but got F4
		if (glow != null)
		{
			TweenExtensions.Kill(glow);
		}
		glowColor = (Color)color.r;
		ApplyGlowOpacity(glowOpacity);
		glowRenderer.enabled = true;
	}

	private void HideGlowNow()
	{
		if (glow != null)
		{
			TweenExtensions.Kill(glow);
		}
		ApplyGlowOpacity(0f);
		glowRenderer.enabled = false;
	}

	private unsafe Tween TweenGlow(float opacity, float duration)
	{
		DOGetter<float> getter = () => glowOpacity;
		DOSetter<float> dOSetter = ApplyGlowOpacity;
		dOSetter._002Ector((object)this, (IntPtr)(nint)__ldftn(TicketPrintSpot.ApplyGlowOpacity));
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(getter, dOSetter, opacity, duration);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween result = default;
		return result;
	}

	private unsafe void ApplyGlowOpacity(float opacity)
	{
		//IL_0073: Expected I, but got Obj
		//IL_0088: Expected Obj, but got I
		//IL_00a1: Expected VT, but got Ref
		glowOpacity = opacity;
		MaterialPropertyBlock dest = glowProperties;
		if (glowProperties == null)
		{
			dest = (glowProperties = new MaterialPropertyBlock());
		}
		((Renderer)glowRenderer).Internal_GetPropertyBlock(dest);
		MaterialPropertyBlock materialPropertyBlock = glowProperties;
		if (glowProperties == null)
		{
			materialPropertyBlock = (glowProperties = new MaterialPropertyBlock());
		}
		nint num = (nint)typeof(TicketPrintSpot);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rdx_v6 (Il2CppClass<GameScripts.Tickets.TicketPrintSpot>)+98]");
		object obj = 0;
		MaterialPropertyBlock materialPropertyBlock2 = materialPropertyBlock;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ rdx_v7+4]");
		object obj2 = default;
		materialPropertyBlock2.SetColor(0, (Color)(&obj2));
		MaterialPropertyBlock properties = glowProperties;
		if (glowProperties == null)
		{
			properties = (glowProperties = new MaterialPropertyBlock());
		}
		((Renderer)glowRenderer).Internal_SetPropertyBlock(properties);
	}

	private unsafe void ApplyFade(float progress)
	{
		//IL_0071: Expected I, but got Obj
		//IL_017a: Expected Obj, but got I
		//IL_0183: Invalid comparison between I4 and F4
		//IL_00bb: Expected VT, but got Ref
		MeshRenderer meshRenderer = SymbolRenderer;
		MaterialPropertyBlock dest = symbolProperties;
		if (symbolProperties == null)
		{
			dest = (symbolProperties = new MaterialPropertyBlock());
		}
		((Renderer)meshRenderer).Internal_GetPropertyBlock(dest);
		MaterialPropertyBlock materialPropertyBlock = symbolProperties;
		if (symbolProperties == null)
		{
			materialPropertyBlock = (symbolProperties = new MaterialPropertyBlock());
		}
		nint num = (nint)typeof(TicketPrintSpot);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ rax_v11 (Il2CppClass<GameScripts.Tickets.TicketPrintSpot>)+98]");
		object obj = 0;
		if (0f > progress || progress > 1f)
		{
		}
		MaterialPropertyBlock materialPropertyBlock2 = materialPropertyBlock;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v141 @ rax_v12+4]");
		float num2 = default;
		materialPropertyBlock2.SetColor(0, (Color)(&num2));
		MeshRenderer meshRenderer2 = SymbolRenderer;
		MaterialPropertyBlock properties = symbolProperties;
		if (symbolProperties == null)
		{
			properties = (symbolProperties = new MaterialPropertyBlock());
		}
		((Renderer)meshRenderer2).Internal_SetPropertyBlock(properties);
	}

	public TicketPrintSpot()
	{
		//IL_0012: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53970]");
		fadedTint = (Color)0;
		fadeDuration = 0.35f;
		highlightPunch = 0.3f;
		highlightPunchDuration = 0.45f;
		streakGlowRiseDuration = 0.12f;
		streakGlowHoldDuration = 0.3f;
		streakGlowFadeDuration = 0.9f;
		base._002Ector();
	}

	static TicketPrintSpot()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		//IL_0039: Expected Obj, but got I4
		//IL_0055: Expected I, but got Obj
		//IL_0065: Expected Obj, but got I
		int num = Shader.PropertyToID("_BaseMap");
		nint num2 = (nint)typeof(TicketPrintSpot);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rcx_v3 (Il2CppClass<GameScripts.Tickets.TicketPrintSpot>)+98]");
		object obj = 0;
		obj = num;
		int num3 = Shader.PropertyToID("_BaseColor");
		nint num4 = (nint)typeof(TicketPrintSpot);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v5 (Il2CppClass<GameScripts.Tickets.TicketPrintSpot>)+98]");
		object obj2 = 0;
	}

	private float _003CTweenGlow_003Eb__36_0()
	{
		return glowOpacity;
	}
}
