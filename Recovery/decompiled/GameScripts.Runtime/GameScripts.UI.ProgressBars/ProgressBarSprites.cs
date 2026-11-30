using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Common;
using UnityEngine;

namespace GameScripts.UI.ProgressBars;

public class ProgressBarSprites : GameObjectShower
{
	public enum Direction
	{
		LeftToRight,
		RightToLeft
	}

	private SpriteRenderer fill;

	private float fillDuration;

	private Color highlightColor;

	private Direction direction;

	private string fillTweenId;

	private string popTweenId;

	private float fullFillSizeX;

	private Vector3 fillInitialLocalPosition;

	private Vector3 fillInitialScale;

	private Color initialColor;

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

	public Direction CurrentDirection => direction;

	protected override void Initialize()
	{
		//IL_008b: Expected F4, but got VT
		//IL_00c0: Expected VT, but got F4
		//IL_00ff: Expected VT, but got F4
		//IL_012c: Expected VT, but got F4
		EntityId entityId = fill.GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		fillTweenId = text;
		Transform transform = fill.transform;
		EntityId entityId3 = transform.GetEntityId();
		string text2 = entityId2.ToString();
		popTweenId = text2;
		Vector2 size = fill.size;
		fullFillSizeX = (float)size;
		Transform transform2 = fill.transform;
		Vector3 localPosition = transform2.localPosition;
		fillInitialLocalPosition = (Vector3)localPosition.x;
		_ = localPosition.z;
		Transform transform3 = fill.transform;
		Vector3 localScale = transform3.localScale;
		fillInitialScale = (Vector3)localScale.x;
		_ = localScale.z;
		initialColor = (Color)fill.color.r;
		base.Initialize();
	}

	public void UpdateFillAnimated(float normalizedValue)
	{
		PopAnimation();
		int num = DOTween.Kill(fillTweenId);
		TweenCallback<float> onVirtualUpdate = UpdateFillNow;
		Tweener tweener = DOVirtual.Float(NormalizedValue__BackingField, normalizedValue, fillDuration, onVirtualUpdate);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
	}

	public unsafe void UpdateFillNow(float normalizedValue)
	{
		//IL_00b1: Expected VT, but got Ref
		base.Awake();
		NormalizedValue__BackingField = normalizedValue;
		Vector2 size = fill.size;
		Vector2 size2 = default;
		fill.size = size2;
		Transform transform = fill.transform;
		Vector3 localPosition = transform.localPosition;
		if (direction != Direction.LeftToRight)
		{
		}
		Transform transform2 = fill.transform;
		float num = default;
		transform2.localPosition = (Vector3)(&num);
	}

	private unsafe void ReanchorFill(float currentSizeX)
	{
		//IL_0078: Expected VT, but got Ref
		Transform transform = fill.transform;
		Vector3 localPosition = transform.localPosition;
		if (direction != Direction.LeftToRight)
		{
		}
		Transform transform2 = fill.transform;
		float num = default;
		transform2.localPosition = (Vector3)(&num);
	}

	private unsafe void PopAnimation()
	{
		//IL_0061: Expected VT, but got Ref
		//IL_0090: Expected VT, but got Ref
		//IL_00d0: Expected VT, but got Ref
		//IL_00f5: Invalid comparison between VT and I4
		//IL_0127: Expected VT, but got Ref
		int num = DOTween.Kill(popTweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Transform target = fill.transform;
		Color color = default;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(target, (Vector3)(&color), 0.1f);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		TweenerCore<Color, Color, ColorOptions> t2 = DOTweenModuleSprite.DOColor(fill, (Color)(&color), 0.1f);
		Sequence s3 = TweenSettingsExtensions.Join(s, t2);
		Transform target2 = fill.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t3 = ShortcutExtensions.DOScale(target2, (Vector3)(&color), 0.2f);
		Sequence s4 = TweenSettingsExtensions.Append(s3, t3);
		if ((Color)overrideColor != (Color)(object)0)
		{
		}
		Color? color2 = default;
		TweenerCore<Color, Color, ColorOptions> t4 = DOTweenModuleSprite.DOColor(fill, (Color)(&color2), 0.2f);
		Sequence sequence2 = TweenSettingsExtensions.Join(s4, t4);
	}

	public unsafe void OverrideColor(Color color)
	{
		//IL_003a: Expected VT, but got Ref
		base.Awake();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DBE0");
		Color? color2 = default;
		overrideColor = color2;
		_ = 0;
		float num = default;
		fill.color = (Color)(&num);
	}

	public unsafe void RemoveColorOverride()
	{
		//IL_0011: Expected VT, but got I4
		//IL_002b: Expected VT, but got Ref
		base.Awake();
		overrideColor = (Color?)(object)0;
		_ = 0;
		object obj = default;
		fill.color = (Color)(&obj);
	}

	public ProgressBarSprites()
	{
		//IL_0012: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53880]");
		highlightColor = (Color)0;
		fillDuration = 1f;
		base._002Ector();
	}
}
