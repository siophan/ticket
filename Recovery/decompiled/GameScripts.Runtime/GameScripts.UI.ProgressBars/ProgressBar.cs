using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.ProgressBars;

public class ProgressBar : MonoBehaviour
{
	public enum Type
	{
		Sliced,
		Filled,
		Filled360
	}

	public enum Direction
	{
		LeftToRight,
		RightToLeft
	}

	private Image fill;

	private float fillDuration;

	private Color highlightColor;

	private TextMeshProUGUI text;

	private Type type;

	private Direction direction;

	private bool fixSmallValueScale;

	private string fillTweenId;

	private string fillAreaTweenId;

	private RectTransform fillRect;

	private RectTransform fillArea;

	private Color initialColor;

	private bool isInitialized;

	private Color? overrideColor;

	private float NormalizedValue__BackingField;

	public float NormalizedValue
	{
		get
		{
			return NormalizedValue__BackingField;
		}
		private set
		{
			NormalizedValue__BackingField = value;
		}
	}

	public Type CurrentType => type;

	public Direction CurrentDirection => direction;

	public string Text
	{
		get
		{
			//IL_0031: Expected I, but got Obj
			TextMeshProUGUI textMeshProUGUI = text;
			if ((object)text != null)
			{
				nint num = (nint)textMeshProUGUI;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v12 @ rdx_v1 (Il2CppClass<TMPro.TextMeshProUGUI>)+520] (should have been resolved before IL gen)");
			}
			return (string)(object)new NullReferenceException();
		}
		set
		{
			//IL_0017: Expected I, but got Obj
			//IL_0027: Expected Obj, but got I
			//IL_0037: Expected Obj, but got I
			TextMeshProUGUI textMeshProUGUI = text;
			nint num = (nint)textMeshProUGUI;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<TMPro.TextMeshProUGUI>)+530]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<TMPro.TextMeshProUGUI>)+538]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
			/*Error: End of method reached without returning.*/;
		}
	}

	private void Awake()
	{
		TryInitialize();
	}

	private void TryInitialize()
	{
		//IL_007a: Expected I, but got Obj
		//IL_008e: Expected VT, but got Obj
		//IL_015e: Expected Obj, but got I4
		if (isInitialized)
		{
			return;
		}
		isInitialized = true;
		RectTransform rectTransform = fill.rectTransform;
		fillRect = rectTransform;
		Transform parent = fillRect.parent;
		RectTransform component = parent.GetComponent<RectTransform>();
		fillArea = component;
		Image image = fill;
		nint num = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v405 @ r8_v3 (Il2CppClass<UnityEngine.UI.Image>)+290] (should have been resolved before IL gen)");
		object obj = default;
		initialColor = (Color)obj;
		EntityId entityId = fill.GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		fillTweenId = text;
		EntityId entityId3 = fillArea.GetEntityId();
		string text2 = entityId2.ToString();
		fillAreaTweenId = text2;
		Vector2 vector = default;
		if (type != Type.Sliced)
		{
			if (type != Type.Filled)
			{
				if (type == Type.Filled360)
				{
					object obj2 = direction - 1;
					bool fillClockwise = obj2 == null;
					fill.fillClockwise = fillClockwise;
				}
				return;
			}
			fill.type = Image.Type.Filled;
			fillRect.anchorMin = vector;
			fillRect.anchorMax = vector;
			if (direction != Direction.LeftToRight)
			{
				if (direction == Direction.RightToLeft)
				{
					fill.fillOrigin = 1;
				}
			}
			else
			{
				fill.fillOrigin = 0;
			}
			return;
		}
		fill.type = Image.Type.Sliced;
		if (direction != Direction.LeftToRight)
		{
			if (direction == Direction.RightToLeft)
			{
				Vector2 anchorMax = fillRect.anchorMax;
				fillRect.anchorMax = vector;
			}
		}
		else
		{
			Vector2 anchorMin = fillRect.anchorMin;
			fillRect.anchorMin = vector;
		}
	}

	public unsafe void UpdateFillAnimated(float normalizedValue)
	{
		//IL_0083: Expected VT, but got Ref
		//IL_00d7: Invalid comparison between VT and I4
		//IL_016f: Expected VT, but got Ref
		int num = DOTween.Kill(fillAreaTweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(fillArea, 1.01f, 0.1f);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		Color? color = default;
		TweenerCore<Color, Color, ColorOptions> t2 = DOTweenModuleUI.DOColor(fill, (Color)(&color), 0.1f);
		Sequence s3 = TweenSettingsExtensions.Join(s, t2);
		TweenerCore<Vector3, Vector3, VectorOptions> t3 = ShortcutExtensions.DOScale(fillArea, 1f, 0.2f);
		Sequence s4 = TweenSettingsExtensions.Append(s3, t3);
		if ((Color)overrideColor != (Color)(object)0)
		{
		}
		TweenerCore<Color, Color, ColorOptions> t4 = DOTweenModuleUI.DOColor(fill, (Color)(&color), 0.2f);
		Sequence sequence2 = TweenSettingsExtensions.Join(s4, t4);
		int num2 = DOTween.Kill(fillTweenId);
		TweenCallback<float> onVirtualUpdate = UpdateFillNow;
		Tweener tweener = DOVirtual.Float(NormalizedValue__BackingField, normalizedValue, fillDuration, onVirtualUpdate);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
	}

	public unsafe void UpdateFillNow(float normalizedValue)
	{
		//IL_01ad: Expected VT, but got Ref
		TryInitialize();
		bool flag = type == Type.Sliced;
		NormalizedValue__BackingField = normalizedValue;
		if (!flag)
		{
			fill.fillAmount = normalizedValue;
			return;
		}
		Vector2 vector = default;
		if (direction != Direction.LeftToRight)
		{
			if (direction == Direction.RightToLeft)
			{
				Vector2 anchorMin = fillRect.anchorMin;
				fillRect.anchorMin = vector;
			}
		}
		else
		{
			Vector2 anchorMax = fillRect.anchorMax;
			fillRect.anchorMax = vector;
		}
		if (!fixSmallValueScale)
		{
			return;
		}
		RectTransform rectTransform = fill.rectTransform;
		float x;
		if (0.07f < NormalizedValue__BackingField)
		{
			bool flag2 = rectTransform.localScale.y == 1f;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018062037Dh\"");
			if (flag2)
			{
				return;
			}
			RectTransform rectTransform2 = fill.rectTransform;
			x = rectTransform2.localScale.x;
		}
		else
		{
			Vector3 localScale = rectTransform.localScale;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180596250");
			x = localScale.x;
		}
		RectTransform rectTransform3 = fill.rectTransform;
		rectTransform3.localScale = (Vector3)(&x);
	}

	private unsafe void FixScale(float normalizedValue)
	{
		//IL_0109: Expected VT, but got Ref
		if (!fixSmallValueScale)
		{
			return;
		}
		RectTransform rectTransform = fill.rectTransform;
		float x;
		if (0.07f < normalizedValue)
		{
			bool flag = rectTransform.localScale.y == 1f;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018061F826h\"");
			if (flag)
			{
				return;
			}
			RectTransform rectTransform2 = fill.rectTransform;
			x = rectTransform2.localScale.x;
		}
		else
		{
			Vector3 localScale = rectTransform.localScale;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180596250");
			x = localScale.x;
		}
		RectTransform rectTransform3 = fill.rectTransform;
		rectTransform3.localScale = (Vector3)(&x);
	}

	public void ShowProgressBarNow()
	{
		int num = DOTween.Kill(fillTweenId);
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
	}

	public void HideProgressBarNow()
	{
		int num = DOTween.Kill(fillTweenId);
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}

	public void SetDirection(Direction direction)
	{
		this.direction = direction;
		TryInitialize();
	}

	public void SetType(Type type)
	{
		this.type = type;
		TryInitialize();
	}

	private unsafe void PopAnimation()
	{
		//IL_0083: Expected VT, but got Ref
		//IL_00d7: Invalid comparison between VT and I4
		//IL_0109: Expected VT, but got Ref
		int num = DOTween.Kill(fillAreaTweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(fillArea, 1.01f, 0.1f);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		Color? color = default;
		TweenerCore<Color, Color, ColorOptions> t2 = DOTweenModuleUI.DOColor(fill, (Color)(&color), 0.1f);
		Sequence s3 = TweenSettingsExtensions.Join(s, t2);
		TweenerCore<Vector3, Vector3, VectorOptions> t3 = ShortcutExtensions.DOScale(fillArea, 1f, 0.2f);
		Sequence s4 = TweenSettingsExtensions.Append(s3, t3);
		if ((Color)overrideColor != (Color)(object)0)
		{
		}
		TweenerCore<Color, Color, ColorOptions> t4 = DOTweenModuleUI.DOColor(fill, (Color)(&color), 0.2f);
		Sequence sequence2 = TweenSettingsExtensions.Join(s4, t4);
	}

	public void OverrideColor(Color color)
	{
		TryInitialize();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DBE0");
		Color? color2 = default;
		overrideColor = color2;
		_ = 0;
	}

	public void RemoveColorOverride()
	{
		//IL_0011: Expected VT, but got I4
		TryInitialize();
		overrideColor = (Color?)(object)0;
		_ = 0;
	}

	private void OnDestroy()
	{
		int num = DOTween.Kill(fillAreaTweenId);
		int num2 = DOTween.Kill(fillTweenId);
	}

	public ProgressBar()
	{
		//IL_0012: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53880]");
		highlightColor = (Color)0;
		fillDuration = 1f;
		base._002Ector();
	}
}
