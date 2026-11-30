using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Currency.AdaptivePriceView;
using GameScripts.Currency.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.UIService;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Services.FlyingItemsFactory;

public sealed class FlyingItemUI : FlyingItem, IInjectable
{
	private CanvasGroup canvasGroup;

	private AdaptivePriceView adaptivePriceView;

	private bool showPriceIcons;

	private Image icon;

	private IUIService uiFactory;

	private ICameraService cameraService;

	private void Construct(IUIService uiFactory, ICameraService cameraService)
	{
		this.cameraService = cameraService;
		this.uiFactory = uiFactory;
	}

	private void Awake()
	{
		if (!this.canvasGroup && (bool)adaptivePriceView)
		{
			CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
			if ((object)canvasGroup == null)
			{
				GameObject gameObject = base.gameObject;
				canvasGroup = gameObject.AddComponent<CanvasGroup>();
			}
			this.canvasGroup = canvasGroup;
		}
	}

	protected override void SetText(string text)
	{
		//IL_0044: Expected I, but got Obj
		if ((bool)textField)
		{
			TMP_Text tMP_Text = textField;
			nint num = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v88 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
			if ((bool)textField)
			{
				GameObject gameObject = textField.gameObject;
				gameObject.SetActive(value: true);
			}
			if ((bool)adaptivePriceView)
			{
				GameObject gameObject2 = adaptivePriceView.gameObject;
				gameObject2.SetActive(value: false);
			}
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_vm_object_is_inst\"");
		throw new NullReferenceException();
	}

	protected unsafe override void SetTextColor(Color color)
	{
		//IL_0044: Expected I, but got Obj
		//IL_0097: Expected VT, but got Ref
		float r = default;
		if ((bool)textField)
		{
			TMP_Text tMP_Text = textField;
			nint num = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v121 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
			r = color.r;
		}
		if ((bool)adaptivePriceView)
		{
			adaptivePriceView.SetTextColor((Color)(&r));
		}
	}

	protected override void SetPrice(Price price)
	{
		if ((bool)adaptivePriceView)
		{
			if ((bool)textField)
			{
				GameObject gameObject = textField.gameObject;
				gameObject.SetActive(value: false);
			}
			GameObject gameObject2 = adaptivePriceView.gameObject;
			gameObject2.SetActive(value: true);
			if (!showPriceIcons)
			{
				adaptivePriceView.FillNoIcon(price, "+");
			}
			else
			{
				adaptivePriceView.Fill(price, "+");
			}
			return;
		}
		base.SetPrice(price);
		throw new NullReferenceException();
	}

	public override void SetIcon(Sprite icon)
	{
		if ((bool)this.icon)
		{
			this.icon.sprite = icon;
		}
	}

	public unsafe override void Play(Vector3 position)
	{
		//IL_004c: Expected VT, but got Ref
		//IL_007e: Expected VT, but got Ref
		//IL_0094: Expected VT, but got Ref
		//IL_01af: Expected VT, but got Ref
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			CameraAgent cameraAgent = default;
			float num = default;
			if (cameraAgent.CanSee((Vector3)(&num)))
			{
				Transform transform = base.transform;
				Vector2 vector = WorldToCanvasPosition((Vector3)(&num));
				transform.localPosition = (Vector3)(&num);
				GameObject gameObject = base.gameObject;
				if (!gameObject.activeSelf)
				{
					GameObject gameObject2 = base.gameObject;
					gameObject2.SetActive(value: true);
				}
				if ((bool)canvasGroup)
				{
					canvasGroup.alpha = 1f;
				}
				Transform transform2 = base.transform;
				Vector3 localPosition = transform2.localPosition;
				float num2 = 1f - fadingStartOffset;
				float num3 = num2 * duration;
				Transform targetOrId = base.transform;
				int num4 = DOTween.Kill(targetOrId);
				Transform target = base.transform;
				TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOLocalMove(target, (Vector3)(&num), duration);
				Transform transform3 = base.transform;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
				Sequence sequence = DOTween.Sequence();
				Transform transform4 = base.transform;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
				float num5 = fadingStartOffset * duration;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69DC0");
				Transform target2 = base.transform;
				TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScale(target2, finalScale, num3);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				Sequence s2 = default;
				Tween t = default;
				Sequence s = TweenSettingsExtensions.Append(s2, t);
				if ((bool)textField)
				{
					TweenerCore<Color, Color, ColorOptions> tweenerCore3 = ShortcutExtensionsTMPText.DOFade(textField, 0f, num3);
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
					Tween t2 = default;
					Sequence sequence2 = TweenSettingsExtensions.Join(s, t2);
				}
				if ((bool)canvasGroup)
				{
					TweenerCore<float, float, FloatOptions> tweenerCore4 = DOTweenModuleUI.DOFade(canvasGroup, 0f, num3);
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
					Tween t3 = default;
					Sequence sequence3 = TweenSettingsExtensions.Join(s, t3);
				}
				TweenCallback tweenCallback = () =>
				{
					GameObject obj3 = base.gameObject;
					UnityEngine.Object.Destroy(obj3);
				};
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
				return;
			}
		}
		GameObject obj2 = base.gameObject;
		UnityEngine.Object.Destroy(obj2);
	}

	public unsafe override void Play(Vector3 fromPosition, Vector3 toPosition)
	{
		//IL_004b: Expected VT, but got Ref
		//IL_00b4: Expected VT, but got Ref
		//IL_00e6: Expected VT, but got Ref
		//IL_00fc: Expected VT, but got Ref
		//IL_0107: Expected VT, but got Ref
		//IL_0209: Expected VT, but got Ref
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			CameraAgent cameraAgent = default;
			float num = default;
			if (cameraAgent.CanSee((Vector3)(&num)))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj2 = default;
				if (obj2 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					CameraAgent cameraAgent2 = default;
					if (cameraAgent2.CanSee((Vector3)(&num)))
					{
						Transform transform = base.transform;
						Vector2 vector = WorldToCanvasPosition((Vector3)(&num));
						transform.localPosition = (Vector3)(&num);
						Vector2 vector2 = WorldToCanvasPosition((Vector3)(&num));
						GameObject gameObject = base.gameObject;
						if (!gameObject.activeSelf)
						{
							GameObject gameObject2 = base.gameObject;
							gameObject2.SetActive(value: true);
						}
						if ((bool)canvasGroup)
						{
							canvasGroup.alpha = 1f;
						}
						float num2 = 1f - fadingStartOffset;
						float num3 = num2 * duration;
						Transform targetOrId = base.transform;
						int num4 = DOTween.Kill(targetOrId);
						Transform target = base.transform;
						TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOLocalMove(target, (Vector3)(&num), duration);
						Transform transform2 = base.transform;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
						Sequence sequence = DOTween.Sequence();
						Transform transform3 = base.transform;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
						float num5 = fadingStartOffset * duration;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69DC0");
						Transform target2 = base.transform;
						TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScale(target2, finalScale, num3);
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
						Sequence s2 = default;
						Tween t = default;
						Sequence s = TweenSettingsExtensions.Append(s2, t);
						if ((bool)textField)
						{
							TweenerCore<Color, Color, ColorOptions> tweenerCore3 = ShortcutExtensionsTMPText.DOFade(textField, 0f, num3);
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
							Tween t2 = default;
							Sequence sequence2 = TweenSettingsExtensions.Join(s, t2);
						}
						if ((bool)canvasGroup)
						{
							TweenerCore<float, float, FloatOptions> tweenerCore4 = DOTweenModuleUI.DOFade(canvasGroup, 0f, num3);
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
							Tween t3 = default;
							Sequence sequence3 = TweenSettingsExtensions.Join(s, t3);
						}
						TweenCallback tweenCallback = () =>
						{
							GameObject obj4 = base.gameObject;
							UnityEngine.Object.Destroy(obj4);
						};
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
						return;
					}
				}
			}
		}
		GameObject obj3 = base.gameObject;
		UnityEngine.Object.Destroy(obj3);
	}

	private unsafe bool IsInSight(Vector3 position)
	{
		//IL_009c: Expected I4, but got Obj
		//IL_0085: Expected VT, but got Ref
		if (cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null)
			{
				return false;
			}
			if (cameraService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				CameraAgent cameraAgent = default;
				object obj2 = default;
				if ((object)cameraAgent != null)
				{
					return cameraAgent.CanSee((Vector3)(&obj2));
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe Vector2 WorldToCanvasPosition(Vector3 position)
	{
		//IL_0194: Expected VT, but got Obj
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_0158: Expected Obj, but got I
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected Obj, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0127: Expected VT, but got Ref
		//IL_0127: Expected Obj, but got I
		IUIService iUIService = uiFactory;
		if (uiFactory != null)
		{
			nint num = (nint)iUIService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ r8_v8+v123 @ rax_v13*8]");
				if (0 == (nint)typeof(IUIService))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ r8_v8+8+v181 @ rcx_v13*8]");
			object obj6 = (nint)0 + (nint)6;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_0094;
		}
		goto IL_0186;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v178 @ rax_v4] (should have been resolved before IL gen)");
		object obj10 = default;
		if (obj10 != null && cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			CameraAgent cameraAgent = default;
			if ((object)cameraAgent != null)
			{
				Camera camera = cameraAgent.Camera;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rax_v5+48]");
				object obj11 = default;
				return UIExtensions.WorldToCanvasPosition((RectTransform)0, camera, (Vector3)(&obj11));
			}
		}
		goto IL_0186;
		IL_0186:
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
	}

	public FlyingItemUI()
	{
		moveUpDistance = 2f;
		duration = 0.5f;
		finalScale = 0.5f;
		fadingStartOffset = 0.5f;
		((MonoBehaviour)this)._002Ector();
	}

	private void _003CPlay_003Eb__12_0()
	{
		GameObject obj = gameObject;
		UnityEngine.Object.Destroy(obj);
	}

	private void _003CPlay_003Eb__13_0()
	{
		GameObject obj = gameObject;
		UnityEngine.Object.Destroy(obj);
	}
}
