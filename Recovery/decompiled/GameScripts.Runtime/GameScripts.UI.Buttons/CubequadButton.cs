using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons;

public class CubequadButton : BaseButton
{
	private sealed class _003C_003CStartHoldToClick_003Eg__HoldToClick_007C44_0_003Ed : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CubequadButton _003C_003E4__this;

		private int _003CcurrentAutoClicksCount_003E5__2;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003C_003CStartHoldToClick_003Eg__HoldToClick_007C44_0_003Ed(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			//IL_017a: Expected I4, but got I8
			//IL_0015: Expected Obj, but got I4
			//IL_00ad: Expected I4, but got I8
			//IL_01c2: Expected I4, but got Obj
			//IL_0055: Expected I4, but got I8
			bool flag = _003C_003E1__state == 0;
			if (!flag)
			{
				object obj = _003C_003E1__state - 1;
				if (!flag)
				{
					if ((nint)obj != 1)
					{
						return false;
					}
					_003C_003E1__state = -1;
					if ((object)_003C_003E4__this != null)
					{
						_003C_003E4__this._003CStartHoldToClick_003Eg__TryToInvokeUpEvent_007C44_1();
						int num = _003CcurrentAutoClicksCount_003E5__2 + 1;
						_003CcurrentAutoClicksCount_003E5__2 = num;
						goto IL_00dc;
					}
				}
				else
				{
					_003C_003E1__state = -1;
					if ((object)_003C_003E4__this != null)
					{
						_003C_003E4__this._003CStartHoldToClick_003Eg__TryToInvokeUpEvent_007C44_1();
						goto IL_00dc;
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			_003C_003E1__state = -1;
			_003CcurrentAutoClicksCount_003E5__2 = 0;
			WaitForSecondsRealtime waitForSecondsRealtime = new WaitForSecondsRealtime(0.3f);
			_003C_003E2__current = waitForSecondsRealtime;
			_003C_003E1__state = 1;
			return true;
			IL_00dc:
			float rangeOutputMax = default;
			float num2 = MathExtensions.Remap(_003CcurrentAutoClicksCount_003E5__2, 0, 8, 0.2f, rangeOutputMax);
			bool flag2 = 0.05f > num2;
			float time = 0.05f;
			if (!flag2)
			{
				bool flag3 = !(0.2f > num2);
				time = 0.2f;
				if (!flag3)
				{
					time = num2;
				}
			}
			WaitForSecondsRealtime waitForSecondsRealtime2 = new WaitForSecondsRealtime(time);
			_003C_003E2__current = waitForSecondsRealtime2;
			_003C_003E1__state = 2;
			return true;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
			NotSupportedException ex = new NotSupportedException();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
			throw ex;
		}
	}

	protected RectTransform baseRect;

	private Vector2 scale = (Vector2)1062836634;

	protected MaskableGraphic[] images;

	protected Color pressedColor;

	protected Color inactiveColor;

	private bool IsShakeEnabled__BackingField;

	private bool IsHoldToClickEnabled__BackingField;

	private Vector3 initialScale;

	private Quaternion initialRotation;

	protected Color[] initialColorsImages;

	private Coroutine holdToClick;

	private string tweenId;

	private string shakeTweenId;

	public TextMeshProUGUI Text
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public bool IsShakeEnabled
	{
		get
		{
			return IsShakeEnabled__BackingField;
		}
		private set
		{
			IsShakeEnabled__BackingField = value;
		}
	}

	public bool IsHoldToClickEnabled
	{
		get
		{
			return IsHoldToClickEnabled__BackingField;
		}
		private set
		{
			IsHoldToClickEnabled__BackingField = value;
		}
	}

	public unsafe Color Color
	{
		get
		{
			//IL_0059: Expected VT, but got Obj
			//IL_0046: Expected F4, but got I
			//IL_0041: Expected native int or pointer, but got VT
			Color[] array = initialColorsImages;
			if (array.Length > 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (UnityEngine.Color[])+20]");
				Color color = default;
				((Color*)(nint)color)->r = 0f;
				return color;
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (Color)ex;
		}
	}

	public RectTransform BaseRect => baseRect;

	protected override void OnEnable()
	{
		base.OnEnable();
		PlayShake();
	}

	protected unsafe override void OnDisable()
	{
		//IL_0039: Expected VT, but got Ref
		//IL_004d: Expected VT, but got Ref
		base.OnDisable();
		if (IsShakeEnabled__BackingField)
		{
			int num = DOTween.Kill(shakeTweenId);
			Vector3 vector = default;
			baseRect.localScale = (Vector3)(&vector);
			baseRect.localRotation = (Quaternion)(&vector);
		}
	}

	protected override void OnDestroy()
	{
		bool instant = default;
		base.DoStateTransition(SelectionState.Normal, instant);
		int num = DOTween.Kill(tweenId);
		int num2 = DOTween.Kill(shakeTweenId);
		if (IsHoldToClickEnabled__BackingField && holdToClick != null)
		{
			StopCoroutine(holdToClick);
			holdToClick = null;
		}
	}

	protected override void OnInitialize()
	{
		//IL_0051: Expected Obj, but got I4
		//IL_007d: Expected VT, but got F4
		//IL_00b7: Expected VT, but got F4
		//IL_00c0: Expected Obj, but got I4
		//IL_00fb: Expected Obj, but got I4
		//IL_0104: Expected Obj, but got I4
		//IL_010d: Expected Obj, but got I4
		//IL_0116: Expected Obj, but got I4
		//IL_01ce: Expected I, but got Obj
		//IL_023b: Expected Obj, but got I
		//IL_024b: Expected Obj, but got I
		//IL_020b: Expected Obj, but got I
		//IL_021b: Expected Obj, but got I
		//IL_0144: Expected Obj, but got I
		//IL_0161: Expected Obj, but got I
		//IL_0178: Expected F4, but got Obj
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected Obj, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected Obj, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
		string text2 = tweenId + "_shake";
		shakeTweenId = text2;
		bool flag = baseRect != null;
		bool flag2 = !flag;
		object obj = 0;
		if (!flag2)
		{
			Vector3 localScale = baseRect.localScale;
			initialScale = (Vector3)localScale.x;
			_ = localScale.z;
			Quaternion localRotation = baseRect.localRotation;
			float x = localRotation.x;
			initialRotation = (Quaternion)localRotation.x;
			obj = 0;
		}
		MaskableGraphic[] array = images;
		Color[] array2 = new Color[array.Length];
		initialColorsImages = array2;
		MaskableGraphic[] array3 = images;
		object obj2 = 0;
		object obj3 = 32;
		object obj4 = 32;
		object obj5 = 0;
		object obj8 = default;
		while ((nint)obj5 < array3.Length)
		{
			MaskableGraphic[] array4 = images;
			Color[] array5 = initialColorsImages;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ r14_v3+v166 @ rax_v22 (UnityEngine.UI.MaskableGraphic[])]");
			object obj6 = 0;
			object obj7 = obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v370 @ r8_v6+298]");
			obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v370 @ r8_v6+290] (should have been resolved before IL gen)");
			float x = (float)obj8;
			obj2++;
			obj3 += 8;
			array3 = images;
			obj4 += 16;
			obj5 = obj2;
		}
		PlayShake();
		nint num = (nint)this;
		if (!isInteractive)
		{
			isInteractive = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v365 @ rdx_v14 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+460]");
			object obj9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v365 @ rdx_v14 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+468]");
			object obj10 = 0;
		}
		else
		{
			isInteractive = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v365 @ rdx_v14 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+450]");
			object obj9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v365 @ rdx_v14 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+458]");
			object obj10 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v372 @ rax_v18 (should have been resolved before IL gen)");
	}

	protected void InitializeColors()
	{
		//IL_003b: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I4
		//IL_004d: Expected Obj, but got I4
		//IL_0056: Expected Obj, but got I4
		//IL_0084: Expected Obj, but got I
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		MaskableGraphic[] array = images;
		Color[] array2 = new Color[array.Length];
		initialColorsImages = array2;
		MaskableGraphic[] array3 = images;
		object obj = 32;
		object obj2 = 32;
		object obj3 = 0;
		object obj4 = 0;
		while ((nint)obj4 < array3.Length)
		{
			MaskableGraphic[] array4 = images;
			Color[] array5 = initialColorsImages;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ r14_v4+v73 @ rax_v10 (UnityEngine.UI.MaskableGraphic[])]");
			object obj5 = 0;
			object obj6 = obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v239 @ r8_v4+290] (should have been resolved before IL gen)");
			obj3++;
			obj += 8;
			array3 = images;
			obj2 += 16;
			obj4 = obj3;
		}
	}

	protected unsafe override void Down()
	{
		//IL_0049: Expected I, but got Obj
		//IL_004e: Expected I, but got Obj
		//IL_005e: Expected Obj, but got I
		//IL_010b: Expected I, but got Obj
		//IL_011b: Expected Obj, but got I
		//IL_009a: Expected Obj, but got I
		//IL_02c6: Expected Obj, but got I4
		//IL_027f: Expected VT, but got Ref
		//IL_0157: Expected Obj, but got I
		//IL_01fd: Expected I, but got Obj
		//IL_02f9: Expected VT, but got Ref
		//IL_02f9: Expected Obj, but got I
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Expected Obj, but got Unknown
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Expected Obj, but got Unknown
		GameObject gameObject = base.gameObject;
		if (!gameObject.activeSelf)
		{
			return;
		}
		StopShake(animateScale: false);
		if (IsHoldToClickEnabled__BackingField)
		{
			nint num = (nint)typeof(CubequadButtonCurrency);
			nint num2 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rdx_v18 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCurrency>)+128]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ r8_v15 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+128]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rdx_v18 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCurrency>)+128]");
			if (num3 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ r8_v15 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+A8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rax_v44+FFFFFFF8+v334 @ rax_v28*8]");
				if (0 == (nint)typeof(CubequadButtonCurrency))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805D99E0");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Buttons.CubequadButton)+1C0]");
					object obj3 = default;
					if ((nint)obj3 >= 0)
					{
						goto IL_01a7;
					}
					goto IL_0229;
				}
			}
			nint num4 = (nint)typeof(CubequadButtonPrice);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v443 @ rdx_v27 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+128]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ r8_v15 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+128]");
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v443 @ rdx_v27 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+128]");
			if (num5 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ r8_v15 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+A8]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v464 @ rax_v42+FFFFFFF8+v444 @ rax_v41*8]");
				if (0 == (nint)typeof(CubequadButtonPrice) && !((CubequadButtonPrice)this).CanBeBought)
				{
					goto IL_0229;
				}
			}
			goto IL_01a7;
		}
		goto IL_0229;
		IL_0229:
		int num6 = DOTween.Kill(tweenId);
		Color color = default;
		if (baseRect != null)
		{
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(baseRect, (Vector3)(&color), 0.2f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			Color color2 = default;
			color = color2;
		}
		MaskableGraphic[] array = images;
		Coroutine coroutine = null;
		object obj6 = 32;
		Coroutine coroutine2 = null;
		while ((nint)coroutine2 < array.Length)
		{
			MaskableGraphic[] array2 = images;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rbx_v9+v118 @ rcx_v17 (UnityEngine.UI.MaskableGraphic[])]");
			TweenerCore<Color, Color, ColorOptions> tweenerCore2 = DOTweenModuleUI.DOColor((Graphic)0, (Color)(&color), 0.2f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			array = images;
			coroutine = (Coroutine)(coroutine + 1);
			obj6 += 8;
			color = pressedColor;
			coroutine2 = coroutine;
		}
		return;
		IL_01a7:
		if (IsHoldToClickEnabled__BackingField && holdToClick != null)
		{
			StopCoroutine(holdToClick);
			holdToClick = null;
			nint num2 = unchecked((nint)null);
		}
		_003C_003CStartHoldToClick_003Eg__HoldToClick_007C44_0_003Ed obj7 = new _003C_003CStartHoldToClick_003Eg__HoldToClick_007C44_0_003Ed(0);
		obj7._003C_003E1__state = 0;
		obj7._003C_003E4__this = this;
		Coroutine coroutine3 = StartCoroutine(obj7);
		holdToClick = coroutine3;
		goto IL_0229;
	}

	protected unsafe override void Up()
	{
		//IL_00ed: Expected Obj, but got I4
		//IL_00f6: Expected Obj, but got I4
		//IL_00ff: Expected Obj, but got I4
		//IL_0108: Expected Obj, but got I4
		//IL_00b3: Expected VT, but got Ref
		//IL_01f7: Expected VT, but got Ref
		//IL_0140: Expected VT, but got Ref
		//IL_0140: Expected Obj, but got I
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected Obj, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected Obj, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		//IL_01a3: Expected VT, but got I
		GameObject gameObject = base.gameObject;
		if (gameObject.activeSelf)
		{
			PlayShake();
			int num = DOTween.Kill(tweenId);
			Sequence sequence = DOTween.Sequence();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			Color color = default;
			Sequence s = default;
			if (baseRect != null)
			{
				TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(baseRect, (Vector3)(&color), 0.1f);
				Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
				Color color2 = default;
				color = color2;
			}
			MaskableGraphic[] array = images;
			object obj = 32;
			object obj2 = 32;
			object obj3 = 0;
			object obj4 = 0;
			MaskableGraphic[] array2 = images;
			while ((nint)obj4 < array.Length)
			{
				Color[] array3 = initialColorsImages;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rsi_v6+v118 @ rax_v19 (UnityEngine.UI.MaskableGraphic[])]");
				TweenerCore<Color, Color, ColorOptions> t2 = DOTweenModuleUI.DOColor((Graphic)0, (Color)(&color), 0.1f);
				Sequence sequence3 = TweenSettingsExtensions.Join(s, t2);
				array2 = images;
				obj3++;
				obj += 8;
				obj2 += 16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v119 @ rax_v24 (UnityEngine.Color[])+v59 @ rbp_v6]");
				color = (Color)0;
				obj4 = obj3;
				array = images;
			}
			if (baseRect != null)
			{
				TweenerCore<Vector3, Vector3, VectorOptions> t3 = ShortcutExtensions.DOScale(baseRect, (Vector3)(&color), 0.2f);
				Sequence sequence4 = TweenSettingsExtensions.Append(s, t3);
			}
		}
	}

	protected override void Release()
	{
		//IL_0005: Expected I, but got Obj
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+410] (should have been resolved before IL gen)");
		if (IsHoldToClickEnabled__BackingField && holdToClick != null)
		{
			StopCoroutine(holdToClick);
			holdToClick = null;
		}
	}

	protected unsafe override void FailedUp()
	{
		//IL_0145: Expected Obj, but got I4
		//IL_014e: Expected Obj, but got I4
		//IL_0101: Expected VT, but got Ref
		//IL_0195: Expected VT, but got Ref
		//IL_0195: Expected Obj, but got I
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected Obj, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected Obj, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected Obj, but got Unknown
		//IL_01fb: Expected VT, but got I
		GameObject gameObject = base.gameObject;
		if (gameObject.activeSelf && isInteractive)
		{
			PlayShake();
			if (IsHoldToClickEnabled__BackingField && holdToClick != null)
			{
				StopCoroutine(holdToClick);
				holdToClick = null;
			}
			int num = DOTween.Kill(tweenId);
			Vector3 vector = default;
			if (baseRect != null)
			{
				TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(baseRect, (Vector3)(&vector), 0.2f);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
				vector = initialScale;
			}
			MaskableGraphic[] array = images;
			object obj = 32;
			object obj2 = 32;
			Coroutine coroutine = null;
			Coroutine coroutine2 = null;
			while ((nint)coroutine2 < array.Length)
			{
				MaskableGraphic[] array2 = images;
				Color[] array3 = initialColorsImages;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rsi_v8+v96 @ rax_v18 (UnityEngine.UI.MaskableGraphic[])]");
				TweenerCore<Color, Color, ColorOptions> tweenerCore2 = DOTweenModuleUI.DOColor((Graphic)0, (Color)(&vector), 0.2f);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
				array = images;
				coroutine = (Coroutine)(coroutine + 1);
				obj2 += 8;
				obj += 16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rax_v19 (UnityEngine.Color[])+v54 @ rbp_v6]");
				vector = (Vector3)0;
				coroutine2 = coroutine;
			}
		}
	}

	protected unsafe override void ToInteractive()
	{
		//IL_002c: Expected I, but got Obj
		//IL_0088: Expected Obj, but got I4
		//IL_0091: Expected Obj, but got I4
		//IL_009a: Expected Obj, but got I4
		//IL_00a3: Expected Obj, but got I4
		//IL_01e2: Expected Obj, but got I4
		//IL_01eb: Expected Obj, but got I4
		//IL_01f4: Expected Obj, but got I4
		//IL_01fd: Expected Obj, but got I4
		//IL_019e: Expected VT, but got Ref
		//IL_00d6: Expected Obj, but got I
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Obj, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected Obj, but got Unknown
		//IL_023a: Expected VT, but got Ref
		//IL_023a: Expected Obj, but got I
		//IL_0136: Expected VT, but got I
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Expected Obj, but got Unknown
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Expected Obj, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Expected Obj, but got Unknown
		//IL_02af: Expected VT, but got I
		if (isInteractive)
		{
			return;
		}
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			base.isInitialized = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v124 @ rdx_v24 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+3E0] (should have been resolved before IL gen)");
		}
		Action<bool> onIntractabilityChanged = base.OnIntractabilityChanged;
		isInteractive = true;
		if (base.OnIntractabilityChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v132 @ rcx_v4 (System.Action`1<System.Boolean>)+18] (should have been resolved before IL gen)");
		}
		GameObject gameObject = base.gameObject;
		Vector3 vector = default;
		if (!gameObject.activeInHierarchy)
		{
			MaskableGraphic[] array = images;
			object obj = 32;
			object obj2 = 32;
			object obj3 = 0;
			object obj4 = 0;
			while ((nint)obj4 < array.Length)
			{
				MaskableGraphic[] array2 = images;
				Color[] array3 = initialColorsImages;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ rsi_v10+v281 @ rax_v34 (UnityEngine.UI.MaskableGraphic[])]");
				object obj5 = 0;
				object obj6 = obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v580 @ r8_v15+2A0] (should have been resolved before IL gen)");
				array = images;
				obj3++;
				obj += 16;
				obj2 += 8;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ rdx_v21 (UnityEngine.Color[])+v252 @ rbp_v7]");
				vector = (Vector3)0;
				obj4 = obj3;
			}
		}
		else
		{
			int num2 = DOTween.Kill(tweenId);
			if (baseRect != null)
			{
				TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(baseRect, (Vector3)(&vector), 0.2f);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
				vector = initialScale;
			}
			MaskableGraphic[] array4 = images;
			object obj7 = 32;
			object obj8 = 32;
			object obj9 = 0;
			object obj10 = 0;
			while ((nint)obj10 < array4.Length)
			{
				MaskableGraphic[] array5 = images;
				Color[] array6 = initialColorsImages;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r14_v7+v284 @ rax_v20 (UnityEngine.UI.MaskableGraphic[])]");
				TweenerCore<Color, Color, ColorOptions> tweenerCore2 = DOTweenModuleUI.DOColor((Graphic)0, (Color)(&vector), 0.2f);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
				array4 = images;
				obj9++;
				obj7 += 8;
				obj8 += 16;
				bool flag = images != null;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ rsi_v7+v285 @ rax_v21 (UnityEngine.Color[])]");
				vector = (Vector3)0;
				obj10 = obj9;
				if (!flag)
				{
					throw new NullReferenceException();
				}
			}
		}
		PlayShake();
	}

	protected unsafe override void ToNonInteractive()
	{
		//IL_002c: Expected I, but got Obj
		//IL_0088: Expected Obj, but got I4
		//IL_0091: Expected Obj, but got I4
		//IL_009a: Expected Obj, but got I4
		//IL_01b6: Expected Obj, but got I4
		//IL_01bf: Expected Obj, but got I4
		//IL_01c8: Expected Obj, but got I4
		//IL_0172: Expected VT, but got Ref
		//IL_00be: Expected Obj, but got I
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		//IL_01f6: Expected VT, but got Ref
		//IL_01f6: Expected Obj, but got I
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected Obj, but got Unknown
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected Obj, but got Unknown
		if (!isInteractive)
		{
			return;
		}
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			base.isInitialized = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v111 @ rdx_v26 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+3E0] (should have been resolved before IL gen)");
		}
		Action<bool> onIntractabilityChanged = base.OnIntractabilityChanged;
		isInteractive = false;
		if (base.OnIntractabilityChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v119 @ rcx_v4 (System.Action`1<System.Boolean>)+18] (should have been resolved before IL gen)");
		}
		GameObject gameObject = base.gameObject;
		Vector3 vector = default;
		if (!gameObject.activeInHierarchy)
		{
			MaskableGraphic[] array = images;
			object obj = 32;
			object obj2 = 0;
			object obj3 = 0;
			while ((nint)obj3 < array.Length)
			{
				MaskableGraphic[] array2 = images;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ rsi_v10+v255 @ rax_v35 (UnityEngine.UI.MaskableGraphic[])]");
				object obj4 = 0;
				object obj5 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v529 @ r8_v18+2A0] (should have been resolved before IL gen)");
				array = images;
				obj2++;
				obj += 8;
				vector = (Vector3)inactiveColor;
				obj3 = obj2;
			}
		}
		else
		{
			int num2 = DOTween.Kill(tweenId);
			if (baseRect != null)
			{
				TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(baseRect, (Vector3)(&vector), 0.2f);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
				vector = initialScale;
			}
			MaskableGraphic[] array3 = images;
			object obj6 = 32;
			object obj7 = 0;
			object obj8 = 0;
			while ((nint)obj8 < array3.Length)
			{
				MaskableGraphic[] array4 = images;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ rsi_v7+v266 @ rcx_v22 (UnityEngine.UI.MaskableGraphic[])]");
				TweenerCore<Color, Color, ColorOptions> tweenerCore2 = DOTweenModuleUI.DOColor((Graphic)0, (Color)(&vector), 0.2f);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
				array3 = images;
				obj7++;
				obj6 += 8;
				bool flag = images != null;
				vector = (Vector3)inactiveColor;
				obj8 = obj7;
				if (!flag)
				{
					throw new NullReferenceException();
				}
			}
		}
		StopShake(animateScale: true);
		if (IsHoldToClickEnabled__BackingField && holdToClick != null)
		{
			StopCoroutine(holdToClick);
			holdToClick = null;
		}
	}

	public virtual void Activate()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+450]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+458]");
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
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+460]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+468]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private unsafe void PlayShake()
	{
		//IL_0015: Expected VT, but got Ref
		//IL_0093: Expected VT, but got Ref
		//IL_00ca: Expected VT, but got Ref
		if (IsShakeEnabled__BackingField)
		{
			Quaternion quaternion = default;
			baseRect.localRotation = (Quaternion)(&quaternion);
			int num = DOTween.Kill(shakeTweenId);
			Sequence sequence = DOTween.Sequence();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			Sequence s2 = default;
			Sequence s = TweenSettingsExtensions.AppendInterval(s2, 1f);
			float elasticity = default;
			Tweener t = ShortcutExtensions.DOPunchRotation(baseRect, (Vector3)(&quaternion), 0.8f, 7, elasticity);
			Sequence s3 = TweenSettingsExtensions.Append(s, t);
			Tweener t2 = ShortcutExtensions.DOPunchScale(baseRect, (Vector3)(&quaternion), 0.8f, 3, elasticity);
			Sequence s4 = TweenSettingsExtensions.Join(s3, t2);
			TweenCallback callback = () =>
			{
				//IL_0010: Expected VT, but got Ref
				//IL_0024: Expected VT, but got Ref
				Vector3 vector = default;
				baseRect.localScale = (Vector3)(&vector);
				baseRect.localRotation = (Quaternion)(&vector);
			};
			Sequence sequence2 = TweenSettingsExtensions.AppendCallback(s4, callback);
		}
	}

	private unsafe void StopShake(bool animateScale)
	{
		//IL_005a: Expected VT, but got Ref
		//IL_00ab: Expected VT, but got Ref
		if (IsShakeEnabled__BackingField)
		{
			int num = DOTween.Kill(shakeTweenId);
			Sequence sequence = DOTween.Sequence();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			Quaternion quaternion = default;
			TweenerCore<Quaternion, Quaternion, NoOptions> tweenerCore = ShortcutExtensions.DOLocalRotateQuaternion(baseRect, (Quaternion)(&quaternion), 0.2f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Sequence s2 = default;
			Tween t = default;
			Sequence s = TweenSettingsExtensions.Append(s2, t);
			if (animateScale)
			{
				TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScale(baseRect, (Vector3)(&quaternion), 0.2f);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				Tween t2 = default;
				Sequence sequence2 = TweenSettingsExtensions.Join(s, t2);
			}
		}
	}

	private unsafe void StopShakeNow()
	{
		//IL_0033: Expected VT, but got Ref
		//IL_0047: Expected VT, but got Ref
		if (IsShakeEnabled__BackingField)
		{
			int num = DOTween.Kill(shakeTweenId);
			Vector3 vector = default;
			baseRect.localScale = (Vector3)(&vector);
			baseRect.localRotation = (Quaternion)(&vector);
		}
	}

	public void StopAnimations()
	{
		int num = DOTween.Kill(tweenId);
		int num2 = DOTween.Kill(shakeTweenId);
		if (IsHoldToClickEnabled__BackingField && holdToClick != null)
		{
			StopCoroutine(holdToClick);
			holdToClick = null;
		}
	}

	private void StartHoldToClick()
	{
		//IL_0013: Expected I, but got Obj
		//IL_0018: Expected I, but got Obj
		//IL_0028: Expected Obj, but got I
		//IL_00d2: Expected I, but got Obj
		//IL_00e2: Expected Obj, but got I
		//IL_0064: Expected Obj, but got I
		//IL_011e: Expected Obj, but got I
		//IL_01c4: Expected I, but got Obj
		if (!IsHoldToClickEnabled__BackingField)
		{
			return;
		}
		nint num = (nint)typeof(CubequadButtonCurrency);
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rdx_v2 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCurrency>)+128]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r8_v3 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rdx_v2 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCurrency>)+128]");
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r8_v3 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+A8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ rax_v19+FFFFFFF8+v41 @ rax_v3*8]");
			if (0 == (nint)typeof(CubequadButtonCurrency))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805D99E0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Buttons.CubequadButton)+1C0]");
				object obj3 = default;
				if ((nint)obj3 >= 0)
				{
					goto IL_016e;
				}
				return;
			}
		}
		nint num4 = (nint)typeof(CubequadButtonPrice);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v145 @ rdx_v11 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+128]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r8_v3 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+128]");
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v145 @ rdx_v11 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+128]");
		if (num5 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r8_v3 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+A8]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rax_v17+FFFFFFF8+v146 @ rax_v16*8]");
			if (0 == (nint)typeof(CubequadButtonPrice) && !((CubequadButtonPrice)this).CanBeBought)
			{
				return;
			}
		}
		goto IL_016e;
		IL_016e:
		if (IsHoldToClickEnabled__BackingField && holdToClick != null)
		{
			StopCoroutine(holdToClick);
			holdToClick = null;
			num2 = unchecked((nint)null);
		}
		_003C_003CStartHoldToClick_003Eg__HoldToClick_007C44_0_003Ed obj6 = new _003C_003CStartHoldToClick_003Eg__HoldToClick_007C44_0_003Ed(0);
		obj6._003C_003E1__state = 0;
		obj6._003C_003E4__this = this;
		Coroutine coroutine = StartCoroutine(obj6);
		holdToClick = coroutine;
	}

	private void StopHoldToClick()
	{
		if (IsHoldToClickEnabled__BackingField && holdToClick != null)
		{
			StopCoroutine(holdToClick);
			holdToClick = null;
		}
	}

	public CubequadButton()
	{
		//IL_002b: Expected VT, but got I4
		//IL_005b: Expected VT, but got I
		//IL_0014: Expected VT, but got F4
		_ = 1066611507;
		MaskableGraphic[] array = new MaskableGraphic[0];
		images = array;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		pressedColor = (Color)0;
		inactiveColor = (Color)Color.gray.r;
		isInteractive = true;
		((Selectable)this)._002Ector();
	}

	private unsafe void _003CPlayShake_003Eb__40_0()
	{
		//IL_0010: Expected VT, but got Ref
		//IL_0024: Expected VT, but got Ref
		Vector3 vector = default;
		baseRect.localScale = (Vector3)(&vector);
		baseRect.localRotation = (Quaternion)(&vector);
	}

	private IEnumerator _003CStartHoldToClick_003Eg__HoldToClick_007C44_0()
	{
		_003C_003CStartHoldToClick_003Eg__HoldToClick_007C44_0_003Ed obj = new _003C_003CStartHoldToClick_003Eg__HoldToClick_007C44_0_003Ed(0);
		obj._003C_003E1__state = 0;
		obj._003C_003E4__this = this;
		return obj;
	}

	private void _003CStartHoldToClick_003Eg__TryToInvokeUpEvent_007C44_1()
	{
		//IL_0065: Expected I, but got Obj
		//IL_0075: Expected Obj, but got I
		//IL_0085: Expected Obj, but got I
		if (isHovered && !isDragged && isInteractive)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rdx_v3 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+410]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rdx_v3 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+418]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v79 @ rax_v3 (should have been resolved before IL gen)");
		}
		if (IsHoldToClickEnabled__BackingField && holdToClick != null)
		{
			StopCoroutine(holdToClick);
			holdToClick = null;
		}
	}
}
