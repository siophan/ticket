using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.Services.LoadingCurtainService;

public class LoadingTicketStage : MonoBehaviour
{
	private Transform turntable;

	private float turnDuration = 10f;

	private Tween turn;

	private bool IsVisible__BackingField;

	public bool IsVisible
	{
		get
		{
			return IsVisible__BackingField;
		}
		private set
		{
			IsVisible__BackingField = value;
		}
	}

	private void Awake()
	{
		if (!IsVisible__BackingField)
		{
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
		}
	}

	private void OnDisable()
	{
		if (turn != null)
		{
			TweenExtensions.Kill(turn);
		}
		turn = null;
	}

	public unsafe void Show()
	{
		//IL_0061: Expected VT, but got Ref
		//IL_007b: Expected VT, but got Ref
		if (!IsVisible__BackingField)
		{
			IsVisible__BackingField = true;
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: true);
			object obj = default;
			turntable.localRotation = (Quaternion)(&obj);
			TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore = ShortcutExtensions.DOLocalRotate(turntable, (Vector3)(&obj), turnDuration, RotateMode.FastBeyond360);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			Tween tween = default;
			turn = tween;
		}
	}

	public void Hide()
	{
		IsVisible__BackingField = false;
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}

	private unsafe void StartTurning()
	{
		//IL_0017: Expected VT, but got Ref
		//IL_0031: Expected VT, but got Ref
		object obj = default;
		turntable.localRotation = (Quaternion)(&obj);
		TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore = ShortcutExtensions.DOLocalRotate(turntable, (Vector3)(&obj), turnDuration, RotateMode.FastBeyond360);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Tween tween = default;
		turn = tween;
	}

	private void StopTurning()
	{
		if (turn != null)
		{
			TweenExtensions.Kill(turn);
		}
		turn = null;
	}
}
