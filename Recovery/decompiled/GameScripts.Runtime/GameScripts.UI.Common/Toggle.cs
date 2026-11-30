using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common;

public class Toggle : CubequadButton
{
	private Image fill;

	private RectTransform handle;

	private TMP_Text handleText;

	private float handleOffPosition;

	private bool IsOn__BackingField;

	public bool IsOn
	{
		get
		{
			return IsOn__BackingField;
		}
		private set
		{
			IsOn__BackingField = value;
		}
	}

	protected override void OnInitialize()
	{
		//IL_0019: Expected F4, but got VT
		Vector2 anchoredPosition = handle.anchoredPosition;
		handleOffPosition = (float)anchoredPosition;
		base.OnInitialize();
	}

	public void ToggleOpposite()
	{
		//IL_002f: Expected I, but got Obj
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected F4, but got Unknown
		if (!IsOn__BackingField)
		{
			TMP_Text tMP_Text = handleText;
			IsOn__BackingField = true;
			nint num = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v57 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
			GameObject gameObject = fill.gameObject;
			gameObject.SetActive(value: true);
			string targetOrId = $"{this}_toggle";
			int num2 = DOTween.Kill(targetOrId);
			Sequence sequence = DOTween.Sequence();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
			float num3 = handleOffPosition;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
			float endValue = num3 ^ 0;
			TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTweenModuleUI.DOAnchorPosX(handle, endValue, 0.2f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Sequence s2 = default;
			Tween t = default;
			Sequence s = TweenSettingsExtensions.Append(s2, t);
			Transform target = fill.transform;
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScaleX(target, 1f, 0.2f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Tween t2 = default;
			Sequence sequence2 = TweenSettingsExtensions.Join(s, t2);
		}
		else
		{
			ToggleOff();
		}
	}

	public void ToggleOff()
	{
		//IL_000d: Expected I, but got Obj
		TMP_Text tMP_Text = handleText;
		IsOn__BackingField = false;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v44 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		string targetOrId = $"{this}_toggle";
		int num2 = DOTween.Kill(targetOrId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTweenModuleUI.DOAnchorPosX(handle, handleOffPosition, 0.2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Sequence s2 = default;
		Tween t = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		Transform target = fill.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScaleX(target, 0f, 0.2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		Sequence sequence2 = TweenSettingsExtensions.Join(s, t2);
		TweenCallback tweenCallback = () =>
		{
			GameObject gameObject = fill.gameObject;
			gameObject.SetActive(value: false);
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public void ToggleOn()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected F4, but got Unknown
		TMP_Text tMP_Text = handleText;
		IsOn__BackingField = true;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v44 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		GameObject gameObject = fill.gameObject;
		gameObject.SetActive(value: true);
		string targetOrId = $"{this}_toggle";
		int num2 = DOTween.Kill(targetOrId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		float num3 = handleOffPosition;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		float endValue = num3 ^ 0;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTweenModuleUI.DOAnchorPosX(handle, endValue, 0.2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Sequence s2 = default;
		Tween t = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		Transform target = fill.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScaleX(target, 1f, 0.2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		Sequence sequence2 = TweenSettingsExtensions.Join(s, t2);
	}

	public unsafe void ToggleOffNow()
	{
		//IL_003b: Expected I, but got Obj
		//IL_00ba: Expected VT, but got Ref
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929492]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		TMP_Text tMP_Text = handleText;
		IsOn__BackingField = false;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v38 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		Vector2 anchoredPosition = handle.anchoredPosition;
		Vector2 anchoredPosition2 = default;
		handle.anchoredPosition = anchoredPosition2;
		GameObject gameObject = fill.gameObject;
		gameObject.SetActive(value: false);
		Transform transform = fill.transform;
		object obj = default;
		transform.localScale = (Vector3)(&obj);
	}

	public unsafe void ToggleOnNow()
	{
		//IL_003b: Expected I, but got Obj
		//IL_00ba: Expected VT, but got Ref
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929493]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		TMP_Text tMP_Text = handleText;
		IsOn__BackingField = true;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v38 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		Vector2 anchoredPosition = handle.anchoredPosition;
		Vector2 anchoredPosition2 = default;
		handle.anchoredPosition = anchoredPosition2;
		GameObject gameObject = fill.gameObject;
		gameObject.SetActive(value: true);
		Transform transform = fill.transform;
		object obj = default;
		transform.localScale = (Vector3)(&obj);
	}

	private void _003CToggleOff_003Eb__10_0()
	{
		GameObject gameObject = fill.gameObject;
		gameObject.SetActive(value: false);
	}
}
