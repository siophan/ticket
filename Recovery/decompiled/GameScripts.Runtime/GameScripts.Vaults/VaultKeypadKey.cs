using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using UnityEngine;

namespace GameScripts.Vaults;

public class VaultKeypadKey : MonoBehaviour, IInjectable
{
	private VaultKeypadKeyId Id__BackingField;

	private Transform cap;

	private float pressDepth = 0.006f;

	private float pressDuration = 0.05f;

	private float releaseDuration = 0.12f;

	private IAudioService audioService;

	private VaultKeypad keypad;

	private Vector3 capRestPosition;

	private Sequence press;

	public VaultKeypadKeyId Id
	{
		get
		{
			return Id__BackingField;
		}
		private set
		{
			Id__BackingField = value;
		}
	}

	public bool IsPressable
	{
		get
		{
			//IL_005e: Expected I4, but got Obj
			//IL_003c: Expected Obj, but got I4
			if ((object)keypad != null)
			{
				VaultKeypad.KeypadState currentState = keypad.CurrentState;
				object obj = currentState - 1;
				return obj == null;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private void Construct(IAudioService audioService)
	{
		this.audioService = audioService;
	}

	private void Awake()
	{
		//IL_0023: Expected VT, but got F4
		VaultKeypad componentInParent = GetComponentInParent<VaultKeypad>();
		keypad = componentInParent;
		Vector3 localPosition = cap.localPosition;
		capRestPosition = (Vector3)localPosition.x;
		_ = localPosition.z;
	}

	private unsafe void OnDisable()
	{
		//IL_0043: Expected VT, but got Ref
		if (press != null)
		{
			TweenExtensions.Kill(press);
		}
		object obj = default;
		cap.localPosition = (Vector3)(&obj);
	}

	public unsafe void Press()
	{
		//IL_002a: Expected VT, but got Ref
		//IL_0072: Expected VT, but got Ref
		//IL_00b5: Expected VT, but got Ref
		//IL_012c: Expected I, but got Obj
		//IL_0164: Expected Obj, but got I
		//IL_016d: Expected Obj, but got I4
		//IL_01f7: Expected Obj, but got I
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Expected Obj, but got Unknown
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected Obj, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected Obj, but got Unknown
		if (press != null)
		{
			TweenExtensions.Kill(press);
		}
		Vector3 vector = default;
		cap.localPosition = (Vector3)(&vector);
		Sequence s = DOTween.Sequence();
		object obj = default;
		float num = pressDepth * (float)obj;
		float num2 = num + (float)obj;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOLocalMove(cap, (Vector3)(&vector), pressDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence s2 = TweenSettingsExtensions.Append(s, t);
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOLocalMove(cap, (Vector3)(&vector), releaseDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		Sequence sequence = TweenSettingsExtensions.Append(s2, t2);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		press = sequence2;
		IAudioService audioService = this.audioService;
		Vector3 position = cap.position;
		nint num3 = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v334 @ r9_v4 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_01a4;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v334 @ r9_v4 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v350 @ r8_v15+v355 @ rax_v28*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj3++;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v334 @ r9_v4 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj5 < 0)
			{
				continue;
			}
			goto IL_01a4;
		}
		object obj6 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v350 @ r8_v15+8+v409 @ rcx_v26*8]");
		object obj7 = (nint)0 + (nint)7;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num3;
		goto IL_01b3;
		IL_01b3:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v406 @ rax_v20] (should have been resolved before IL gen)");
		keypad.PressKey(Id__BackingField);
		return;
		IL_01a4:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01b3;
	}

	private unsafe void SinkCap()
	{
		//IL_002a: Expected VT, but got Ref
		//IL_0052: Expected VT, but got Ref
		//IL_0095: Expected VT, but got Ref
		if (press != null)
		{
			TweenExtensions.Kill(press);
		}
		Vector3 vector = default;
		cap.localPosition = (Vector3)(&vector);
		Sequence s = DOTween.Sequence();
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOLocalMove(cap, (Vector3)(&vector), pressDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence s2 = TweenSettingsExtensions.Append(s, t);
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOLocalMove(cap, (Vector3)(&vector), releaseDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		Sequence sequence = TweenSettingsExtensions.Append(s2, t2);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		press = sequence2;
	}
}
