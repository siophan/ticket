using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Common;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.ProgressBars;

public class HealthBar : GameObjectShower
{
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		private sealed class _003C_003CUpdateFillAnimated_003Eg__Animation_007C0_003Ed : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public _003C_003Ec__DisplayClass22_0 _003C_003E4__this;

			private float _003Cfrom_003E5__2;

			private float _003CcurrentTime_003E5__3;

			private float _003Cduration_003E5__4;

			object IEnumerator<object>.Current => _003C_003E2__current;

			object IEnumerator.Current => _003C_003E2__current;

			public _003C_003CUpdateFillAnimated_003Eg__Animation_007C0_003Ed(int _003C_003E1__state)
			{
				((IDisposable)this).Dispose();
				this._003C_003E1__state = _003C_003E1__state;
			}

			void IDisposable.Dispose()
			{
			}

			private unsafe bool MoveNext()
			{
				//IL_003b: Expected I4, but got I8
				//IL_02ad: Expected I4, but got I8
				//IL_05b2: Expected I4, but got Obj
				//IL_00c3: Invalid comparison between F4 and I4
				//IL_00ec: Expected Obj, but got I4
				//IL_0141: Expected VT, but got Ref
				//IL_019d: Expected VT, but got Ref
				_003C_003Ec__DisplayClass22_0 obj = _003C_003E4__this;
				object obj2;
				if (_003C_003E1__state == 0)
				{
					_003C_003E1__state = -1;
					if (_003C_003E4__this != null)
					{
						HealthBar healthBar = obj._003C_003E4__this;
						if ((object)obj._003C_003E4__this != null)
						{
							bool flag = healthBar.currentFill < obj.toNormalizedValue;
							float num = healthBar.currentFill - obj.toNormalizedValue;
							bool flag2 = num == 0f;
							bool flag3 = !flag;
							bool flag4 = !flag2;
							obj2 = flag4 & flag3;
							object obj3 = default;
							if (obj2 == null)
							{
								if ((object)healthBar.fallback != null)
								{
									healthBar.fallback.color = (Color)(&obj3);
									goto IL_01f6;
								}
							}
							else if ((object)obj._003C_003E4__this != null && (object)healthBar.fallback != null)
							{
								healthBar.fallback.color = (Color)(&obj3);
								HealthBar healthBar2 = obj._003C_003E4__this;
								if ((object)obj._003C_003E4__this != null)
								{
									obj._003C_003E4__this.UpdateSegment(healthBar2.fill, 0f, obj.toNormalizedValue);
									goto IL_01f6;
								}
							}
						}
					}
					goto IL_05a4;
				}
				if (_003C_003E1__state != 1)
				{
					goto IL_0596;
				}
				_003C_003E1__state = -1;
				goto IL_05b2;
				IL_0596:
				return false;
				IL_05a4:
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
				IL_05b2:
				if (!(_003Cduration_003E5__4 < _003CcurrentTime_003E5__3))
				{
					float deltaTime = Time.deltaTime;
					float num2 = (_003CcurrentTime_003E5__3 = deltaTime + _003CcurrentTime_003E5__3);
					if (_003C_003E4__this != null)
					{
						HealthBar healthBar3 = obj._003C_003E4__this;
						if ((object)obj._003C_003E4__this != null)
						{
							float currentValue = num2 / _003Cduration_003E5__4;
							float currentFill = MathExtensions.Denormalize(currentValue, obj.toNormalizedValue, healthBar3.currentFill);
							healthBar3.currentFill = currentFill;
							HealthBar healthBar4 = obj._003C_003E4__this;
							if ((object)obj._003C_003E4__this != null)
							{
								float normalizedEnd = MathExtensions.Denormalize(currentValue, obj.toNormalizedValue, _003Cfrom_003E5__2);
								obj._003C_003E4__this.UpdateSegment(healthBar4.fallback, 0f, normalizedEnd);
								_003C_003E2__current = null;
								_003C_003E1__state = 1;
								return true;
							}
						}
					}
				}
				else if (_003C_003E4__this != null)
				{
					HealthBar healthBar5 = obj._003C_003E4__this;
					if ((object)obj._003C_003E4__this != null)
					{
						obj._003C_003E4__this.UpdateSegment(healthBar5.fill, 0f, obj.toNormalizedValue);
						HealthBar healthBar6 = obj._003C_003E4__this;
						if ((object)obj._003C_003E4__this != null)
						{
							obj._003C_003E4__this.UpdateSegment(healthBar6.fallback, 0f, obj.toNormalizedValue);
							HealthBar healthBar7 = obj._003C_003E4__this;
							if ((object)obj._003C_003E4__this != null)
							{
								healthBar7.currentFill = obj.toNormalizedValue;
								HealthBar healthBar8 = obj._003C_003E4__this;
								if ((object)obj._003C_003E4__this != null)
								{
									healthBar8.animation = null;
									HealthBar healthBar9 = obj._003C_003E4__this;
									if ((object)obj._003C_003E4__this != null)
									{
										if (healthBar9.IsIncomingDamageShown__BackingField)
										{
											obj._003C_003E4__this.RefreshIncomingDamage();
										}
										goto IL_0596;
									}
								}
							}
						}
					}
				}
				goto IL_05a4;
				IL_01f6:
				HealthBar healthBar10 = obj._003C_003E4__this;
				if ((object)obj._003C_003E4__this == null)
				{
					goto IL_05a4;
				}
				_003Cfrom_003E5__2 = healthBar10.currentFill;
				_003CcurrentTime_003E5__3 = 0f;
				if (obj2 != null)
				{
					_003Cduration_003E5__4 = 0.4f;
				}
				else
				{
					_003Cduration_003E5__4 = 0.15f;
				}
				goto IL_05b2;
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

		public float toNormalizedValue;

		public HealthBar _003C_003E4__this;

		internal IEnumerator _003CUpdateFillAnimated_003Eg__Animation_007C0()
		{
			_003C_003CUpdateFillAnimated_003Eg__Animation_007C0_003Ed obj = new _003C_003CUpdateFillAnimated_003Eg__Animation_007C0_003Ed(0);
			obj._003C_003E1__state = 0;
			obj._003C_003E4__this = this;
			return obj;
		}
	}

	private SpriteRenderer fill;

	private SpriteRenderer fallback;

	private SpriteRenderer incomingDamage;

	private SpriteRenderer lethalMark;

	private TMP_Text healthText;

	private float currentFill = 1f;

	private float initialFillSizeX;

	private float incomingDamageAmount;

	private float incomingDamageMaxHealth;

	private Coroutine animation;

	private const float FallbackDurationDown = 0.4f;

	private const float FallbackDurationUp = 0.15f;

	private const float IncomingDamagePulseDuration = 0.55f;

	private const float IncomingDamagePulseAlpha = 0.45f;

	private static readonly Color IncomingDamageColor;

	private bool IsIncomingDamageShown__BackingField;

	public bool IsIncomingDamageShown
	{
		get
		{
			return IsIncomingDamageShown__BackingField;
		}
		private set
		{
			IsIncomingDamageShown__BackingField = value;
		}
	}

	protected override void Awake()
	{
		//IL_000b: Expected I, but got Obj
		//IL_001b: Expected Obj, but got I
		//IL_002b: Expected Obj, but got I
		base.Awake();
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rdx_v2 (Il2CppClass<GameScripts.UI.ProgressBars.HealthBar>)+190]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rdx_v2 (Il2CppClass<GameScripts.UI.ProgressBars.HealthBar>)+198]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v7 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	protected override void Initialize()
	{
		//IL_0024: Expected F4, but got VT
		base.Initialize();
		Vector2 size = fill.size;
		initialFillSizeX = (float)size;
		UpdateSegment(fill, 0f, currentFill);
		UpdateSegment(fallback, 0f, currentFill);
		HideIncomingDamage();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		int num = DOTween.Kill(incomingDamage);
	}

	public void UpdateFillAnimated(float toNormalizedValue)
	{
		_003C_003Ec__DisplayClass22_0 obj = new _003C_003Ec__DisplayClass22_0();
		obj.toNormalizedValue = toNormalizedValue;
		obj._003C_003E4__this = this;
		HideIncomingDamage();
		GameObject gameObject = base.gameObject;
		if (!gameObject.activeSelf)
		{
			GameObject gameObject2 = base.gameObject;
			gameObject2.SetActive(value: true);
		}
		if (animation != null)
		{
			StopCoroutine(animation);
		}
		_003C_003Ec__DisplayClass22_0._003C_003CUpdateFillAnimated_003Eg__Animation_007C0_003Ed obj2 = new _003C_003Ec__DisplayClass22_0._003C_003CUpdateFillAnimated_003Eg__Animation_007C0_003Ed(0);
		obj2._003C_003E1__state = 0;
		obj2._003C_003E4__this = obj;
		Coroutine coroutine = StartCoroutine(obj2);
		animation = coroutine;
	}

	public void UpdateFillNow(float toNormalizedValue)
	{
		currentFill = toNormalizedValue;
		UpdateSegment(fill, 0f, toNormalizedValue);
		UpdateSegment(fallback, 0f, toNormalizedValue);
	}

	public void UpdateHealthText(float currentHealth)
	{
		//IL_0036: Expected I, but got Obj
		TMP_Text tMP_Text = healthText;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
		double num = Math.Ceiling(currentHealth);
		int num2 = default;
		string text = num2.ToString();
		nint num3 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v62 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
	}

	public void ShowIncomingDamage(float amount, float maxHealth)
	{
		//IL_0009: Invalid comparison between I4 and F4
		//IL_0029: Invalid comparison between I4 and F4
		if (0f < amount && 0f < maxHealth)
		{
			GameObject gameObject = base.gameObject;
			if (gameObject.activeSelf)
			{
				incomingDamageAmount = amount;
				incomingDamageMaxHealth = maxHealth;
				IsIncomingDamageShown__BackingField = true;
				RefreshIncomingDamage();
				return;
			}
		}
		HideIncomingDamage();
	}

	public void HideIncomingDamage()
	{
		IsIncomingDamageShown__BackingField = false;
		incomingDamageAmount = 0f;
		int num = DOTween.Kill(incomingDamage);
		GameObject gameObject = incomingDamage.gameObject;
		gameObject.SetActive(value: false);
		GameObject gameObject2 = lethalMark.gameObject;
		gameObject2.SetActive(value: false);
	}

	private unsafe void RefreshIncomingDamage()
	{
		//IL_00e9: Expected VT, but got Ref
		float num = incomingDamageAmount / incomingDamageMaxHealth;
		GameObject gameObject = incomingDamage.gameObject;
		gameObject.SetActive(value: true);
		bool flag = !(num > currentFill);
		float num2 = num;
		if (!flag)
		{
			num2 = currentFill;
		}
		float normalizedStart = currentFill - num2;
		UpdateSegment(incomingDamage, normalizedStart, currentFill);
		GameObject gameObject2 = lethalMark.gameObject;
		bool flag2 = num < currentFill;
		bool active = !flag2;
		gameObject2.SetActive(active);
		if (!DOTween.IsTweening(incomingDamage))
		{
			object obj = default;
			incomingDamage.color = (Color)(&obj);
			TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTweenModuleSprite.DOFade(incomingDamage, 0.45f, 0.55f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		}
	}

	private unsafe void PulseIncomingDamage()
	{
		//IL_003b: Expected VT, but got Ref
		if (!DOTween.IsTweening(incomingDamage))
		{
			object obj = default;
			incomingDamage.color = (Color)(&obj);
			TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTweenModuleSprite.DOFade(incomingDamage, 0.45f, 0.55f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		}
	}

	private void UpdateFill(SpriteRenderer fill, float normalizedValue)
	{
		UpdateSegment(fill, 0f, normalizedValue);
	}

	private unsafe void UpdateSegment(SpriteRenderer segment, float normalizedStart, float normalizedEnd)
	{
		//IL_00b6: Expected VT, but got Ref
		GameObject gameObject = base.gameObject;
		if (gameObject.activeSelf)
		{
			Vector2 size = segment.size;
			Vector2 size2 = default;
			segment.size = size2;
			Transform transform = segment.transform;
			Vector3 localPosition = transform.localPosition;
			Transform transform2 = segment.transform;
			Vector3 localScale = transform2.localScale;
			Transform transform3 = segment.transform;
			float num = default;
			transform3.localPosition = (Vector3)(&num);
		}
	}

	private unsafe void SetFallbackColor(Color color)
	{
		//IL_000f: Expected VT, but got Ref
		object obj = default;
		fallback.color = (Color)(&obj);
	}

	static HealthBar()
	{
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		//IL_0033: Expected Obj, but got I
		nint num = (nint)typeof(HealthBar);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v24 @ rax_v2 (Il2CppClass<GameScripts.UI.ProgressBars.HealthBar>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F537A0]");
		obj = 0;
	}
}
