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

namespace GameScripts.Currency.Common;

public class CurrencyView : MonoBehaviour
{
	private sealed class _003CTextAnimation_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CurrencyView _003C_003E4__this;

		public float duration;

		public ulong value;

		public Action onComplete;

		private ulong _003CstartingValue_003E5__2;

		private float _003CcurrentTime_003E5__3;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CTextAnimation_003Ed__24(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			//IL_0014: Expected I4, but got I8
			//IL_00b4: Expected I4, but got I8
			//IL_0496: Expected I4, but got Obj
			//IL_0058: Invalid comparison between I4 and F4
			//IL_051b: Invalid comparison between I4 and F4
			//IL_0555: Invalid comparison between F4 and I4
			//IL_01db: Expected F4, but got I4
			//IL_02d6: Invalid comparison between F4 and I4
			//IL_0233: Invalid comparison between F4 and I4
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Expected Obj, but got Unknown
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Expected Obj, but got Unknown
			//IL_037d: Expected I, but got Obj
			//IL_038b: Expected I, but got Obj
			//IL_0592: Expected I8, but got I
			//IL_03c0: Expected I, but got Obj
			//IL_03ce: Expected I, but got Obj
			//IL_0403: Expected I, but got Obj
			//IL_03e9: Expected I, but got I8
			//IL_03f6: Expected I, but got I8
			CurrencyView currencyView = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				_003C_003E1__state = -1;
				if ((object)_003C_003E4__this == null)
				{
					goto IL_0488;
				}
				_003CstartingValue_003E5__2 = currencyView.currentAmount;
				_003CcurrentTime_003E5__3 = 0f;
				if (0f > duration)
				{
					duration = currencyView.AnimationTime__BackingField;
				}
			}
			else
			{
				if (_003C_003E1__state != 1)
				{
					goto IL_0482;
				}
				_003C_003E1__state = -1;
			}
			float num7;
			float num9;
			if (!(duration < _003CcurrentTime_003E5__3))
			{
				if ((object)_003C_003E4__this == null || (object)currencyView.textField == null)
				{
					goto IL_0488;
				}
				if (currencyView.textField.isActiveAndEnabled)
				{
					float unscaledDeltaTime = Time.unscaledDeltaTime;
					float num = (_003CcurrentTime_003E5__3 = unscaledDeltaTime + _003CcurrentTime_003E5__3);
					if ((long)_003CstartingValue_003E5__2 >= 0L)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm1,rcx\"");
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm1,rax\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm1,xmm1\"");
					}
					if ((long)value >= 0L)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm1,rcx\"");
						long num2 = (long)value;
					}
					else
					{
						long num2 = (long)(value & 1);
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm1,rax\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm1,xmm1\"");
					}
					float num3 = num / duration;
					float num4;
					if (0f > num3)
					{
						num4 = 0f;
					}
					else
					{
						bool flag = !(1f > num3);
						num4 = 1f;
						if (!flag)
						{
							num4 = num3;
						}
					}
					float num5 = 0f * num4;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE010");
					float num8 = default;
					if (!(num5 < 0f))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,qword ptr [182F47BC8h]\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805EDAE6h\"");
						if (num5 != 0f)
						{
							float num6 = num5 + 0.5f;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE640");
							num7 = num6;
							goto IL_035c;
						}
						object obj = num8 & 1;
						bool flag2 = obj == null;
						num9 = num8;
						if (!flag2)
						{
							num9 = num8 + 1f;
						}
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,qword ptr [182F47BF8h]\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805EDB21h\"");
						if (num5 != 0f)
						{
							float num10 = num5 - 0.5f;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE0E0");
							num7 = num10;
							goto IL_035c;
						}
						object obj2 = num8 & 1;
						bool flag3 = obj2 == null;
						num9 = num8;
						if (!flag3)
						{
							num9 = num8 - 1f;
						}
					}
					goto IL_0569;
				}
				_003C_003E4__this.SetText(value);
			}
			Action action = onComplete;
			if (onComplete != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v271.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			if ((object)_003C_003E4__this != null)
			{
				currencyView.textAnimation = null;
				goto IL_0482;
			}
			goto IL_0488;
			IL_0488:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_0482:
			return false;
			IL_0569:
			TextMeshProUGUI textField = currencyView.textField;
			bool flag4 = num9 < 9.223372E+18f;
			nint num11 = unchecked((nint)null);
			nint num12 = (nint)typeof(TextExtensions);
			if (!flag4)
			{
				float num13 = num9 - 9.223372E+18f;
				bool flag5 = !(num13 < 9.223372E+18f);
				num11 = unchecked((nint)null);
				num12 = (nint)typeof(TextExtensions);
				if (!flag5)
				{
					num11 = unchecked((nint)(-9223372036854775808L));
					num12 = unchecked((nint)(-9223372036854775808L));
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si rcx,xmm6\"");
			ulong num14 = (ulong)(num12 + num11);
			string numberWithAbbreviation = TextExtensions.GetNumberWithAbbreviation(num14);
			if ((object)currencyView.textField != null)
			{
				nint num15 = (nint)textField;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v490 @ r8_v3 (Il2CppClass<TMPro.TextMeshProUGUI>)+530] (should have been resolved before IL gen)");
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_0488;
			IL_035c:
			num9 = num7;
			goto IL_0569;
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

	protected TextMeshProUGUI textField;

	protected Image icon;

	protected ParticleSystem effect;

	private float AnimationTime__BackingField = 0.5f;

	private float iconCatchScale = 1.25f;

	private float iconCatchDuration = 0.5f;

	private Coroutine textAnimation;

	private ulong currentAmount;

	private Tween popupAnimation;

	public float AnimationTime
	{
		get
		{
			return AnimationTime__BackingField;
		}
		private set
		{
			AnimationTime__BackingField = value;
		}
	}

	public Image Icon => icon;

	public void SetIcon(Sprite icon)
	{
		this.icon.sprite = icon;
	}

	public void ShowIcon()
	{
		icon.enabled = true;
	}

	public void HideIcon()
	{
		icon.enabled = false;
	}

	public void SetText(string text)
	{
		//IL_0017: Expected I, but got Obj
		//IL_0027: Expected Obj, but got I
		//IL_0037: Expected Obj, but got I
		TextMeshProUGUI textMeshProUGUI = textField;
		nint num = (nint)textMeshProUGUI;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<TMPro.TextMeshProUGUI>)+530]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<TMPro.TextMeshProUGUI>)+538]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void SetText(ulong amount)
	{
		//IL_001f: Expected I, but got Obj
		//IL_002f: Expected Obj, but got I
		//IL_003f: Expected Obj, but got I
		while (true)
		{
			currentAmount = amount;
			TextMeshProUGUI textMeshProUGUI = textField;
			string numberWithAbbreviation = TextExtensions.GetNumberWithAbbreviation(amount);
			nint num = (nint)textMeshProUGUI;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ r8_v1 (Il2CppClass<TMPro.TextMeshProUGUI>)+530]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ r8_v1 (Il2CppClass<TMPro.TextMeshProUGUI>)+538]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v61 @ r9_v1 (should have been resolved before IL gen)");
		}
	}

	public void SetTextAnimated(ulong amount)
	{
		if (textAnimation != null)
		{
			StopCoroutine(textAnimation);
			textAnimation = null;
		}
		_003CTextAnimation_003Ed__24 obj = new _003CTextAnimation_003Ed__24(0);
		obj._003C_003E1__state = 0;
		obj._003C_003E4__this = this;
		obj.duration = AnimationTime__BackingField;
		obj.value = amount;
		obj.onComplete = null;
		Coroutine coroutine = StartCoroutine(obj);
		textAnimation = coroutine;
		currentAmount = amount;
	}

	public void SetText(ulong value, float duration, Action onComplete = null)
	{
		if (textAnimation != null)
		{
			StopCoroutine(textAnimation);
			textAnimation = null;
		}
		_003CTextAnimation_003Ed__24 obj = new _003CTextAnimation_003Ed__24(0);
		obj._003C_003E1__state = 0;
		obj._003C_003E4__this = this;
		obj.duration = duration;
		obj.value = value;
		obj.onComplete = onComplete;
		Coroutine coroutine = StartCoroutine(obj);
		textAnimation = coroutine;
		currentAmount = value;
	}

	public void PlayPopupAnimation()
	{
		GameObject gameObject = base.gameObject;
		if (gameObject.activeInHierarchy)
		{
			if (popupAnimation != null)
			{
				TweenExtensions.Kill(popupAnimation);
			}
			Transform transform = icon.transform;
			Sequence sequence = DOTweenExtensions.DOPopupAnimation(transform, 0.2f, 1.35f);
			popupAnimation = sequence;
			if ((object)effect != null)
			{
				effect.Play();
			}
		}
	}

	public void PlayIconCatchAnimation()
	{
		GameObject gameObject = base.gameObject;
		if (gameObject.activeInHierarchy)
		{
			if (popupAnimation != null)
			{
				TweenExtensions.Kill(popupAnimation);
			}
			Sequence sequence = DOTween.Sequence();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			GameObject gameObject2 = icon.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
			Transform target = icon.transform;
			float duration = iconCatchDuration * 0.15f;
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(target, iconCatchScale, duration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Sequence s2 = default;
			Tween t = default;
			Sequence s = TweenSettingsExtensions.Append(s2, t);
			Transform target2 = icon.transform;
			float duration2 = iconCatchDuration * 0.85f;
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScale(target2, 1f, duration2);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Tween t2 = default;
			Sequence sequence2 = TweenSettingsExtensions.Append(s, t2);
			popupAnimation = sequence2;
			if ((bool)effect)
			{
				effect.Play();
			}
		}
	}

	private void StopTextAnimation()
	{
		if (textAnimation != null)
		{
			StopCoroutine(textAnimation);
			textAnimation = null;
		}
	}

	private IEnumerator TextAnimation(ulong value, float duration, Action onComplete = null)
	{
		_003CTextAnimation_003Ed__24 obj = new _003CTextAnimation_003Ed__24(0);
		obj._003C_003E1__state = 0;
		obj._003C_003E4__this = this;
		obj.duration = duration;
		obj.value = value;
		obj.onComplete = onComplete;
		return obj;
	}
}
