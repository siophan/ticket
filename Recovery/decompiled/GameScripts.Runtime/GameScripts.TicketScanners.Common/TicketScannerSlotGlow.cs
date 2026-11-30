using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.TicketScanners.Common;

public class TicketScannerSlotGlow : MonoBehaviour
{
	private static readonly int BaseColorId;

	private Color openColor;

	private Color closedColor;

	private Color flareColor;

	private float flareDuration;

	private float switchDuration;

	private Renderer glowRenderer;

	private MaterialPropertyBlock glowProperties;

	private Color currentColor;

	private Tween fade;

	private bool IsOpen__BackingField;

	public bool IsOpen
	{
		get
		{
			return IsOpen__BackingField;
		}
		private set
		{
			IsOpen__BackingField = value;
		}
	}

	private unsafe Color SteadyColor
	{
		get
		{
			//IL_0042: Expected F4, but got VT
			//IL_003d: Expected native int or pointer, but got VT
			//IL_002e: Expected F4, but got VT
			//IL_0029: Expected native int or pointer, but got VT
			Color color = default;
			if (IsOpen__BackingField)
			{
				((Color*)(nint)color)->r = (float)openColor;
				return color;
			}
			((Color*)(nint)color)->r = (float)closedColor;
			return color;
		}
	}

	private Renderer GlowRenderer
	{
		get
		{
			if ((bool)glowRenderer)
			{
				return glowRenderer;
			}
			return glowRenderer = GetComponent<Renderer>();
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

	private unsafe void Awake()
	{
		//IL_0035: Expected VT, but got Ref
		if (IsOpen__BackingField)
		{
		}
		Color color = default;
		ApplyColor((Color)(&color));
	}

	private void OnDestroy()
	{
		if (fade != null)
		{
			TweenExtensions.Kill(fade);
		}
	}

	public unsafe void Open()
	{
		//IL_003d: Expected VT, but got Ref
		if (!IsOpen__BackingField)
		{
			IsOpen__BackingField = true;
			object obj = default;
			FadeTo((Color)(&obj), switchDuration);
		}
	}

	public unsafe void Close()
	{
		//IL_003a: Expected VT, but got Ref
		if (IsOpen__BackingField)
		{
			IsOpen__BackingField = false;
			object obj = default;
			FadeTo((Color)(&obj), switchDuration);
		}
	}

	public unsafe void Pulse()
	{
		//IL_000b: Expected VT, but got Ref
		//IL_003f: Expected VT, but got Ref
		Color color = default;
		ApplyColor((Color)(&color));
		if (IsOpen__BackingField)
		{
		}
		FadeTo((Color)(&color), flareDuration);
	}

	private unsafe void FadeTo(Color color, float duration)
	{
		//IL_0060: Expected VT, but got Ref
		if (fade != null)
		{
			TweenExtensions.Kill(fade);
		}
		DOGetter<Color> getter = () =>
		{
			//IL_000f: Expected F4, but got VT
			//IL_000a: Expected native int or pointer, but got VT
			Color color2 = default;
			((Color*)(nint)color2)->r = (float)currentColor;
			return color2;
		};
		DOSetter<Color> setter = ApplyColor;
		object obj = default;
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.To(getter, setter, (Color)(&obj), duration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		fade = tween;
	}

	private unsafe void ApplyColor(Color color)
	{
		//IL_00ee: Expected VT, but got F4
		//IL_0071: Expected I, but got Obj
		//IL_0086: Expected Obj, but got I
		//IL_0097: Expected VT, but got Ref
		//IL_0097: Expected I4, but got Obj
		currentColor = (Color)color.r;
		Renderer renderer = GlowRenderer;
		MaterialPropertyBlock dest = glowProperties;
		if (glowProperties == null)
		{
			dest = (glowProperties = new MaterialPropertyBlock());
		}
		renderer.Internal_GetPropertyBlock(dest);
		MaterialPropertyBlock materialPropertyBlock = glowProperties;
		if (glowProperties == null)
		{
			materialPropertyBlock = (glowProperties = new MaterialPropertyBlock());
		}
		nint num = (nint)typeof(TicketScannerSlotGlow);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rdx_v7 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScannerSlotGlow>)+98]");
		object obj = 0;
		object obj2 = default;
		materialPropertyBlock.SetColor((int)obj, (Color)(&obj2));
		Renderer renderer2 = GlowRenderer;
		MaterialPropertyBlock properties = glowProperties;
		if (glowProperties == null)
		{
			properties = (glowProperties = new MaterialPropertyBlock());
		}
		renderer2.Internal_SetPropertyBlock(properties);
	}

	public TicketScannerSlotGlow()
	{
		//IL_0012: Expected VT, but got I
		//IL_002f: Expected VT, but got I
		//IL_004c: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F539E0]");
		openColor = (Color)0;
		flareDuration = 0.35f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53A00]");
		flareColor = (Color)0;
		switchDuration = 0.25f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F539B0]");
		closedColor = (Color)0;
		IsOpen__BackingField = true;
		base._002Ector();
	}

	static TicketScannerSlotGlow()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		//IL_0039: Expected Obj, but got I4
		int num = Shader.PropertyToID("_BaseColor");
		nint num2 = (nint)typeof(TicketScannerSlotGlow);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScannerSlotGlow>)+98]");
		object obj = 0;
		obj = num;
	}

	private unsafe Color _003CFadeTo_003Eb__25_0()
	{
		//IL_000f: Expected F4, but got VT
		//IL_000a: Expected native int or pointer, but got VT
		Color color = default;
		((Color*)(nint)color)->r = (float)currentColor;
		return color;
	}
}
