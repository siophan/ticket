using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons;

public class CubequadButtonImage : BaseButton
{
	protected RectTransform baseRect;

	private Vector2 scale = (Vector2)1062836634;

	private Image baseImage;

	private Sprite pressedImage;

	private Sprite inactiveImage;

	private TextMeshProUGUI Text__BackingField;

	private bool animateTextColor;

	private Vector3 initialScale;

	private Sprite initialImage;

	public TextMeshProUGUI Text
	{
		get
		{
			return Text__BackingField;
		}
		private set
		{
			Text__BackingField = value;
		}
	}

	protected override void OnInitialize()
	{
		//IL_0029: Expected Obj, but got I4
		//IL_0081: Expected I, but got Obj
		//IL_0055: Expected VT, but got F4
		//IL_0068: Expected Obj, but got I4
		while (true)
		{
			bool flag = baseRect != null;
			bool flag2 = !flag;
			object obj = 0;
			if (!flag2)
			{
				Vector3 localScale = baseRect.localScale;
				initialScale = (Vector3)localScale.x;
				_ = localScale.z;
				obj = 0;
			}
			Image image = baseImage;
			initialImage = image.m_Sprite;
			nint num = (nint)this;
			if (!isInteractive)
			{
				isInteractive = true;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v130 @ rdx_v5 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonImage>)+460] (should have been resolved before IL gen)");
			}
			isInteractive = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v130 @ rdx_v5 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonImage>)+450] (should have been resolved before IL gen)");
		}
	}

	protected override void OnDestroy()
	{
		bool instant = default;
		base.DoStateTransition(SelectionState.Normal, instant);
		int num = DOTween.Kill(this);
	}

	protected override void Down()
	{
		//IL_0083: Expected F4, but got VT
		GameObject gameObject = base.gameObject;
		if (gameObject.activeSelf)
		{
			int num = DOTween.Kill(this);
			if (baseRect != null)
			{
				TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(baseRect, (float)scale, 0.2f);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
			}
			if ((bool)pressedImage)
			{
				baseImage.sprite = pressedImage;
			}
		}
	}

	protected unsafe override void Up()
	{
		//IL_00a1: Expected F4, but got I
		//IL_010e: Expected VT, but got Ref
		GameObject gameObject = base.gameObject;
		if (gameObject.activeSelf)
		{
			int num = DOTween.Kill(this);
			Sequence sequence = DOTween.Sequence();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
			Sequence s = default;
			if (baseRect != null)
			{
				RectTransform target = baseRect;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Buttons.CubequadButtonImage)+13C]");
				TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(target, 0f, 0.1f);
				Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
			}
			baseImage.sprite = initialImage;
			if (baseRect != null)
			{
				object obj = default;
				TweenerCore<Vector3, Vector3, VectorOptions> t2 = ShortcutExtensions.DOScale(baseRect, (Vector3)(&obj), 0.2f);
				Sequence sequence3 = TweenSettingsExtensions.Append(s, t2);
			}
		}
	}

	protected unsafe override void FailedUp()
	{
		//IL_0081: Expected VT, but got Ref
		GameObject gameObject = base.gameObject;
		if (gameObject.activeSelf)
		{
			int num = DOTween.Kill(this);
			if (baseRect != null)
			{
				object obj = default;
				TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(baseRect, (Vector3)(&obj), 0.2f);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
			}
			baseImage.sprite = initialImage;
		}
	}

	protected override void ToInteractive()
	{
		//IL_000a: Expected I, but got Obj
		//IL_00a7: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			base.isInitialized = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v38 @ rdx_v10 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonImage>)+3E0] (should have been resolved before IL gen)");
		}
		Action<bool> onIntractabilityChanged = base.OnIntractabilityChanged;
		isInteractive = true;
		if (base.OnIntractabilityChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v46 @ rcx_v3 (System.Action`1<System.Boolean>)+18] (should have been resolved before IL gen)");
		}
		baseImage.sprite = initialImage;
		if (animateTextColor && (bool)Text__BackingField)
		{
			TextMeshProUGUI textMeshProUGUI = Text__BackingField;
			nint num2 = (nint)textMeshProUGUI;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v197 @ r8_v5 (Il2CppClass<TMPro.TextMeshProUGUI>)+2A0] (should have been resolved before IL gen)");
		}
	}

	protected override void ToNonInteractive()
	{
		//IL_000a: Expected I, but got Obj
		//IL_00a7: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			base.isInitialized = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v38 @ rdx_v10 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonImage>)+3E0] (should have been resolved before IL gen)");
		}
		Action<bool> onIntractabilityChanged = base.OnIntractabilityChanged;
		isInteractive = false;
		if (base.OnIntractabilityChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v46 @ rcx_v3 (System.Action`1<System.Boolean>)+18] (should have been resolved before IL gen)");
		}
		baseImage.sprite = inactiveImage;
		if (animateTextColor && (bool)Text__BackingField)
		{
			TextMeshProUGUI textMeshProUGUI = Text__BackingField;
			nint num2 = (nint)textMeshProUGUI;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v197 @ r8_v5 (Il2CppClass<TMPro.TextMeshProUGUI>)+2A0] (should have been resolved before IL gen)");
		}
	}

	public unsafe void ScaleReset()
	{
		//IL_0042: Expected VT, but got Ref
		if (baseRect != null)
		{
			object obj = default;
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(baseRect, (Vector3)(&obj), 0.2f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		}
	}

	public virtual void Activate()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonImage>)+450]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonImage>)+458]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public virtual void Deactivate()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonImage>)+460]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonImage>)+468]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public CubequadButtonImage()
	{
		//IL_000b: Expected VT, but got I4
		_ = 1066611507;
		animateTextColor = true;
		isInteractive = true;
		((Selectable)this)._002Ector();
	}
}
