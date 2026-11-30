using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.Common;

public class GameObjectShower : ShowerHider
{
	private Vector3 initialScale;

	protected override void Initialize()
	{
		//IL_002b: Expected VT, but got F4
		//IL_008f: Expected I, but got Obj
		Transform transform = base.transform;
		Vector3 localScale = transform.localScale;
		initialScale = (Vector3)localScale.x;
		_ = localScale.z;
		base.isInitialized = true;
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
		if (hideOnAwake)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v72 @ rdx_v7 (Il2CppClass<GameScripts.Common.GameObjectShower>)+1D0] (should have been resolved before IL gen)");
		}
	}

	public unsafe override void Show(float duration)
	{
		//IL_000a: Expected I, but got Obj
		//IL_0040: Expected I, but got Obj
		//IL_0050: Expected Obj, but got I
		//IL_0062: Expected VT, but got Ref
		//IL_00dd: Expected VT, but got Ref
		//IL_0112: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v41 @ rdx_v19 (Il2CppClass<GameScripts.Common.GameObjectShower>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v49.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		object obj2 = default;
		if (showAlwaysFromInitialValue)
		{
			Transform transform = base.transform;
			nint num2 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v119 @ rcx_v21 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj = 0;
			transform.localScale = (Vector3)(&obj2);
			obj2 = obj;
		}
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		int num3 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Transform target = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(target, (Vector3)(&obj2), duration);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		Transform target2 = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t2 = ShortcutExtensions.DOScale(target2, (Vector3)(&obj2), duration);
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t2);
	}

	public unsafe override void ShowNow()
	{
		//IL_000a: Expected I, but got Obj
		//IL_0075: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v40 @ rdx_v11 (Il2CppClass<GameScripts.Common.GameObjectShower>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v48.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		Transform transform = base.transform;
		object obj = default;
		transform.localScale = (Vector3)(&obj);
	}

	public override void Hide(float duration)
	{
		//IL_000a: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v49 @ rdx_v10 (Il2CppClass<GameScripts.Common.GameObjectShower>)+190] (should have been resolved before IL gen)");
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
		Transform target = transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(target, 0f, duration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = () =>
		{
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public unsafe override void HideNow()
	{
		//IL_000a: Expected I, but got Obj
		//IL_0075: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v40 @ rdx_v11 (Il2CppClass<GameScripts.Common.GameObjectShower>)+190] (should have been resolved before IL gen)");
		}
		Action onHidden = base.OnHidden;
		base.IsShown__BackingField = false;
		if (base.OnHidden != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v48.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
		Transform transform = base.transform;
		object obj = default;
		transform.localScale = (Vector3)(&obj);
	}

	public GameObjectShower()
	{
		defaultDuration = 0.2f;
		((MonoBehaviour)this)._002Ector();
	}

	private void _003CHide_003Eb__4_0()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}
}
