using Cpp2ILInjected;
using DG.Tweening;
using UnityEngine;

namespace GameScripts.AttractAttentionAnimations;

public abstract class AttractAnimation : MonoBehaviour
{
	protected float delay;

	protected float duration = 1f;

	protected bool autoPlay = true;

	protected string tweenId;

	private bool isInitialized;

	private bool IsPlaying__BackingField;

	public float Duration => duration;

	public bool IsPlaying
	{
		get
		{
			return IsPlaying__BackingField;
		}
		private set
		{
			IsPlaying__BackingField = value;
		}
	}

	private void Awake()
	{
		//IL_0027: Expected I, but got Obj
		//IL_0037: Expected Obj, but got I
		//IL_0047: Expected Obj, but got I
		if (!isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+170]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+178]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v1 (should have been resolved before IL gen)");
		}
	}

	private void OnEnable()
	{
		//IL_0024: Expected I, but got Obj
		//IL_0034: Expected Obj, but got I
		//IL_0044: Expected Obj, but got I
		if (autoPlay)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+180]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+188]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (should have been resolved before IL gen)");
		}
	}

	private void OnDisable()
	{
		//IL_0024: Expected I, but got Obj
		//IL_0034: Expected Obj, but got I
		//IL_0044: Expected Obj, but got I
		if (autoPlay)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+190]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+198]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (should have been resolved before IL gen)");
		}
	}

	private void OnDestroy()
	{
		int num = DOTween.Kill(tweenId);
	}

	private void TryInitialize()
	{
		//IL_0027: Expected I, but got Obj
		//IL_0037: Expected Obj, but got I
		//IL_0047: Expected Obj, but got I
		if (!isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+170]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+178]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v1 (should have been resolved before IL gen)");
		}
	}

	protected virtual void OnInitialize()
	{
		isInitialized = true;
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
	}

	public virtual void StartAnimation()
	{
		//IL_0027: Expected I, but got Obj
		if (!isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v15 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+170] (should have been resolved before IL gen)");
			IsPlaying__BackingField = true;
		}
		else
		{
			IsPlaying__BackingField = true;
		}
	}

	public virtual void StopAnimation()
	{
		//IL_0027: Expected I, but got Obj
		if (!isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v15 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+170] (should have been resolved before IL gen)");
			IsPlaying__BackingField = false;
		}
		else
		{
			IsPlaying__BackingField = false;
		}
	}
}
