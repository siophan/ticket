using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;

namespace GameScripts.Vaults;

public class VaultKeypadDisplay : MonoBehaviour
{
	private static readonly int EmissionColorId;

	private TMP_Text code;

	private Renderer screen;

	private Color acceptedBacklight;

	private Color rejectedBacklight;

	private float backlightFadeDuration;

	private Color idleBacklight;

	private Material screenMaterial;

	private Tween backlightFade;

	private Material ScreenMaterial
	{
		get
		{
			if ((bool)screenMaterial)
			{
				return screenMaterial;
			}
			if ((object)screen != null)
			{
				return screenMaterial = screen.GetMaterial();
			}
			return (Material)(object)new NullReferenceException();
		}
	}

	private void Awake()
	{
		//IL_0022: Expected I, but got Obj
		//IL_0058: Expected Obj, but got I
		//IL_0034: Expected I4, but got Obj
		//IL_0047: Expected VT, but got F4
		Material sharedMaterial = screen.GetSharedMaterial();
		nint num = (nint)typeof(VaultKeypadDisplay);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rcx_v5 (Il2CppClass<GameScripts.Vaults.VaultKeypadDisplay>)+98]");
		object obj = 0;
		idleBacklight = (Color)sharedMaterial.GetColor((int)obj).r;
	}

	private void OnDestroy()
	{
		if (backlightFade != null)
		{
			TweenExtensions.Kill(backlightFade);
		}
		if ((bool)screenMaterial)
		{
			UnityEngine.Object.Destroy(screenMaterial);
		}
	}

	public void ShowCode(string typedCode)
	{
		//IL_0017: Expected I, but got Obj
		//IL_0027: Expected Obj, but got I
		//IL_0037: Expected Obj, but got I
		TMP_Text tMP_Text = code;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+530]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+538]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public unsafe void ShowIdle()
	{
		//IL_000a: Expected VT, but got Ref
		object obj = default;
		FadeBacklightTo((Color)(&obj));
	}

	public unsafe void ShowOff()
	{
		//IL_000a: Expected VT, but got Ref
		object obj = default;
		FadeBacklightTo((Color)(&obj));
	}

	public unsafe void ShowAccepted()
	{
		//IL_000a: Expected VT, but got Ref
		object obj = default;
		FadeBacklightTo((Color)(&obj));
	}

	public unsafe void ShowRejected()
	{
		//IL_000a: Expected VT, but got Ref
		object obj = default;
		FadeBacklightTo((Color)(&obj));
	}

	private unsafe void FadeBacklightTo(Color backlight)
	{
		//IL_008a: Expected I, but got Obj
		//IL_00ce: Expected Obj, but got I
		//IL_00e5: Expected I4, but got Obj
		//IL_00e5: Expected VT, but got Ref
		if (backlightFade != null)
		{
			TweenExtensions.Kill(backlightFade);
		}
		Material target = ((!screenMaterial) ? (screenMaterial = screen.GetMaterial()) : screenMaterial);
		nint num = (nint)typeof(VaultKeypadDisplay);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v3 (Il2CppClass<GameScripts.Vaults.VaultKeypadDisplay>)+98]");
		object obj = 0;
		object obj2 = default;
		TweenerCore<Color, Color, ColorOptions> tweenerCore = ShortcutExtensions.DOColor(target, (Color)(&obj2), (int)obj, backlightFadeDuration);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		backlightFade = tween;
	}

	public VaultKeypadDisplay()
	{
		//IL_0012: Expected VT, but got I
		//IL_002f: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53630]");
		acceptedBacklight = (Color)0;
		backlightFadeDuration = 0.08f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53610]");
		rejectedBacklight = (Color)0;
		base._002Ector();
	}

	static VaultKeypadDisplay()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		//IL_0039: Expected Obj, but got I4
		int num = Shader.PropertyToID("_EmissionColor");
		nint num2 = (nint)typeof(VaultKeypadDisplay);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v3 (Il2CppClass<GameScripts.Vaults.VaultKeypadDisplay>)+98]");
		object obj = 0;
		obj = num;
	}
}
