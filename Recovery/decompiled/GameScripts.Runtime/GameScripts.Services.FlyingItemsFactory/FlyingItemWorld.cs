using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.Services.FlyingItemsFactory;

public class FlyingItemWorld : FlyingItem
{
	private SpriteRenderer[] images;

	private SpriteRenderer icon;

	public unsafe override void Play(Vector3 position)
	{
		//IL_0012: Expected VT, but got Ref
		//IL_00eb: Expected VT, but got Ref
		//IL_023c: Expected Obj, but got I4
		//IL_0245: Expected Obj, but got I4
		//IL_0258: Expected Obj, but got I4
		//IL_0277: Expected Obj, but got I
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Expected Obj, but got Unknown
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Expected Obj, but got Unknown
		Transform transform = base.transform;
		float num = default;
		transform.position = (Vector3)(&num);
		GameObject gameObject = base.gameObject;
		if (!gameObject.activeSelf)
		{
			GameObject gameObject2 = base.gameObject;
			gameObject2.SetActive(value: true);
		}
		Transform transform2 = base.transform;
		Vector3 localPosition = transform2.localPosition;
		float num2 = 1f - fadingStartOffset;
		float num3 = num2 * duration;
		Transform targetOrId = base.transform;
		int num4 = DOTween.Kill(targetOrId);
		Transform target = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOLocalMove(target, (Vector3)(&num), duration);
		Transform transform3 = base.transform;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Sequence sequence = DOTween.Sequence();
		Transform transform4 = base.transform;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		float num5 = fadingStartOffset * duration;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69DC0");
		Transform target2 = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScale(target2, finalScale, num3);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Sequence s2 = default;
		Tween t = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		if ((bool)textField)
		{
			TweenerCore<Color, Color, ColorOptions> tweenerCore3 = ShortcutExtensionsTMPText.DOFade(textField, 0f, num3);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Tween t2 = default;
			Sequence sequence2 = TweenSettingsExtensions.Join(s, t2);
		}
		SpriteRenderer[] array = images;
		object obj = 0;
		object obj2 = 0;
		SpriteRenderer[] array2 = images;
		object obj3 = 32;
		Tween t3 = default;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v141 @ rbx_v10+v125 @ rax_v35 (UnityEngine.SpriteRenderer[])]");
			TweenerCore<Color, Color, ColorOptions> tweenerCore4 = DOTweenModuleSprite.DOFade((SpriteRenderer)0, 0f, num3);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Sequence sequence3 = TweenSettingsExtensions.Join(s, t3);
			array2 = images;
			obj++;
			obj3 += 8;
			obj2 = obj;
			array = images;
		}
		TweenCallback tweenCallback = () =>
		{
			GameObject obj4 = base.gameObject;
			Object.Destroy(obj4);
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public unsafe override void Play(Vector3 fromPosition, Vector3 toPosition)
	{
		//IL_005f: Expected VT, but got Ref
		//IL_007b: Expected VT, but got Ref
		//IL_00f0: Expected VT, but got Ref
		//IL_0241: Expected Obj, but got I4
		//IL_0254: Expected Obj, but got I4
		//IL_025d: Expected Obj, but got I4
		//IL_027c: Expected Obj, but got I
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Expected Obj, but got Unknown
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Expected Obj, but got Unknown
		GameObject gameObject = base.gameObject;
		if (!gameObject.activeSelf)
		{
			GameObject gameObject2 = base.gameObject;
			gameObject2.SetActive(value: true);
		}
		Transform transform = base.transform;
		float num = default;
		transform.position = (Vector3)(&num);
		Transform transform2 = base.transform;
		Vector3 vector = transform2.InverseTransformPoint((Vector3)(&num));
		float num2 = 1f - fadingStartOffset;
		float num3 = num2 * duration;
		Transform targetOrId = base.transform;
		int num4 = DOTween.Kill(targetOrId);
		Transform target = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOLocalMove(target, (Vector3)(&num), duration);
		Transform transform3 = base.transform;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Sequence sequence = DOTween.Sequence();
		Transform transform4 = base.transform;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		float num5 = fadingStartOffset * duration;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69DC0");
		Transform target2 = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScale(target2, finalScale, num3);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Sequence s2 = default;
		Tween t = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		if ((bool)textField)
		{
			TweenerCore<Color, Color, ColorOptions> tweenerCore3 = ShortcutExtensionsTMPText.DOFade(textField, 0f, num3);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Tween t2 = default;
			Sequence sequence2 = TweenSettingsExtensions.Join(s, t2);
		}
		SpriteRenderer[] array = images;
		object obj = 0;
		SpriteRenderer[] array2 = images;
		object obj2 = 32;
		object obj3 = 0;
		Tween t3 = default;
		while ((nint)obj < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v138 @ rbx_v10+v122 @ rax_v35 (UnityEngine.SpriteRenderer[])]");
			TweenerCore<Color, Color, ColorOptions> tweenerCore4 = DOTweenModuleSprite.DOFade((SpriteRenderer)0, 0f, num3);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Sequence sequence3 = TweenSettingsExtensions.Join(s, t3);
			array2 = images;
			obj3++;
			obj2 += 8;
			obj = obj3;
			array = images;
		}
		TweenCallback tweenCallback = () =>
		{
			GameObject obj4 = base.gameObject;
			Object.Destroy(obj4);
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public override void SetIcon(Sprite icon)
	{
		if ((bool)this.icon)
		{
			this.icon.sprite = icon;
		}
	}

	private void _003CPlay_003Eb__2_0()
	{
		GameObject obj = gameObject;
		Object.Destroy(obj);
	}

	private void _003CPlay_003Eb__3_0()
	{
		GameObject obj = gameObject;
		Object.Destroy(obj);
	}
}
