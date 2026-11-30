using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Common;

public class ImageFader : ShowerHider
{
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public ImageFader _003C_003E4__this;

		public Action onComplete;

		internal void _003CShow_003Eb__0()
		{
			//IL_0029: Expected I, but got Obj
			ImageFader imageFader = _003C_003E4__this;
			Image image = imageFader.image;
			nint num = (nint)image;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v45 @ r8_v1 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
			Action action = onComplete;
			if (onComplete != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v53.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	protected Image image;

	private Color initialColor;

	protected override void Initialize()
	{
		//IL_0017: Expected I, but got Obj
		//IL_0036: Expected VT, but got Obj
		//IL_0080: Expected I, but got Obj
		Image image = this.image;
		nint num = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v15 @ r8_v1 (Il2CppClass<UnityEngine.UI.Image>)+290] (should have been resolved before IL gen)");
		base.isInitialized = true;
		object obj = default;
		initialColor = (Color)obj;
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
		if (hideOnAwake)
		{
			nint num2 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v71 @ rdx_v6 (Il2CppClass<GameScripts.Common.ImageFader>)+1D0] (should have been resolved before IL gen)");
		}
	}

	public override void Show(float duration)
	{
		//IL_000a: Expected I, but got Obj
		//IL_003f: Expected I, but got Obj
		//IL_00bc: Expected F4, but got I
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v45 @ rdx_v15 (Il2CppClass<GameScripts.Common.ImageFader>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v53.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		if (showAlwaysFromInitialValue)
		{
			Image image = this.image;
			nint num2 = (nint)image;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v125 @ r8_v9 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
		}
		GameObject gameObject = this.image.gameObject;
		gameObject.SetActive(value: true);
		int num3 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Image target = this.image;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ImageFader)+5C]");
		TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleUI.DOFade(target, 0f, duration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = ResetColor;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public void Show(Action onComplete = null)
	{
		//IL_0026: Expected I, but got Obj
		//IL_0066: Expected I, but got Obj
		//IL_00e5: Expected F4, but got I
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onComplete = onComplete;
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v120 @ r8_v2 (Il2CppClass<GameScripts.Common.ImageFader>)+1A0] (should have been resolved before IL gen)");
		if (showAlwaysFromInitialValue)
		{
			Image image = this.image;
			nint num2 = (nint)image;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v193 @ r8_v11 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
		}
		GameObject gameObject = this.image.gameObject;
		gameObject.SetActive(value: true);
		int num3 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Image target = this.image;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Common.ImageFader)+5C]");
		TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleUI.DOFade(target, 0f, defaultDuration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = () =>
		{
			//IL_0029: Expected I, but got Obj
			ImageFader imageFader = CS_0024_003C_003E8__locals5._003C_003E4__this;
			Image image2 = imageFader.image;
			nint num4 = (nint)image2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v45 @ r8_v1 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
			Action onComplete2 = CS_0024_003C_003E8__locals5.onComplete;
			if (CS_0024_003C_003E8__locals5.onComplete != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v53.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public unsafe void Show(Color color, float duration)
	{
		//IL_000a: Expected I, but got Obj
		//IL_003f: Expected I, but got Obj
		//IL_00be: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v48 @ rdx_v16 (Il2CppClass<GameScripts.Common.ImageFader>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v56.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		Color color2 = default;
		if (showAlwaysFromInitialValue)
		{
			Image image = this.image;
			nint num2 = (nint)image;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v128 @ r8_v9 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
			color2 = initialColor;
		}
		GameObject gameObject = this.image.gameObject;
		gameObject.SetActive(value: true);
		int num3 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleUI.DOColor(this.image, (Color)(&color2), duration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = ResetColor;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public unsafe void Show(Color color)
	{
		//IL_000a: Expected I, but got Obj
		//IL_003f: Expected I, but got Obj
		//IL_00c0: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v48 @ rdx_v16 (Il2CppClass<GameScripts.Common.ImageFader>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v56.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		Color color2 = default;
		if (showAlwaysFromInitialValue)
		{
			Image image = this.image;
			nint num2 = (nint)image;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v128 @ r8_v9 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
			color2 = initialColor;
		}
		GameObject gameObject = this.image.gameObject;
		gameObject.SetActive(value: true);
		int num3 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleUI.DOColor(this.image, (Color)(&color2), defaultDuration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = ResetColor;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public override void ShowNow()
	{
		//IL_000a: Expected I, but got Obj
		//IL_0053: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v40 @ rdx_v10 (Il2CppClass<GameScripts.Common.ImageFader>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v48.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		Image image = this.image;
		nint num3 = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v96 @ r8_v3 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
		GameObject gameObject = this.image.gameObject;
		gameObject.SetActive(value: true);
	}

	public override void Hide(float duration)
	{
		//IL_000a: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v49 @ rdx_v9 (Il2CppClass<GameScripts.Common.ImageFader>)+190] (should have been resolved before IL gen)");
		}
		Action onHidden = base.OnHidden;
		base.IsShown__BackingField = false;
		if (base.OnHidden != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v57.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleUI.DOFade(image, 0f, duration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = () =>
		{
			GameObject gameObject = image.gameObject;
			gameObject.SetActive(value: false);
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public override void HideNow()
	{
		//IL_000a: Expected I, but got Obj
		//IL_007a: Expected I, but got Obj
		//IL_009c: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v42 @ rdx_v12 (Il2CppClass<GameScripts.Common.ImageFader>)+190] (should have been resolved before IL gen)");
		}
		Action onHidden = base.OnHidden;
		base.IsShown__BackingField = false;
		if (base.OnHidden != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v50.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		GameObject gameObject = this.image.gameObject;
		gameObject.SetActive(value: false);
		Image image = this.image;
		nint num3 = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v194 @ r8_v4 (Il2CppClass<UnityEngine.UI.Image>)+290] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058D3F0");
		nint num4 = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v206 @ r8_v6 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
	}

	private void ResetColor()
	{
		//IL_0017: Expected I, but got Obj
		Image image = this.image;
		nint num = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v13 @ r8_v1 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
	}

	public ImageFader()
	{
		defaultDuration = 0.2f;
		((MonoBehaviour)this)._002Ector();
	}

	private void _003CHide_003Eb__8_0()
	{
		GameObject gameObject = image.gameObject;
		gameObject.SetActive(value: false);
	}
}
