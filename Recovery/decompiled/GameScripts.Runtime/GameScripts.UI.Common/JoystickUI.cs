using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.UI.Common;

public class JoystickUI : MonoBehaviour, IInjectable
{
	private RectTransform outline;

	private RectTransform point;

	private float radius = 1f;

	private bool alwaysVisible;

	private float popupScale = 1.02f;

	private float popupDuration = 0.3f;

	private IUIService uiFactory;

	private IInputService inputService;

	private Tween popTween;

	private bool isFirstClickOnScene;

	private ICameraService cameraService;

	private void Construct(IUIService uiFactory, IInputService inputService, ICameraService cameraService)
	{
		this.cameraService = cameraService;
		this.uiFactory = uiFactory;
		this.inputService = inputService;
	}

	private void Start()
	{
		if (alwaysVisible)
		{
			GameObject gameObject = outline.gameObject;
			gameObject.SetActive(value: true);
			GameObject gameObject2 = point.gameObject;
			gameObject2.SetActive(value: true);
		}
	}

	private void OnEnable()
	{
		if (!alwaysVisible)
		{
			GameObject gameObject = outline.gameObject;
			gameObject.SetActive(value: false);
			GameObject gameObject2 = point.gameObject;
			gameObject2.SetActive(value: false);
		}
	}

	private void OnDisable()
	{
		if (alwaysVisible)
		{
			ResetPosition();
		}
	}

	private unsafe void Update()
	{
		//IL_015d: Expected VT, but got Ref
		//IL_016f: Expected VT, but got Ref
		if (!isFirstClickOnScene)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rax_v22+20]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v147 @ rax_v24+23]");
				if ((nint)0 == 0)
				{
					isFirstClickOnScene = true;
				}
			}
			if (!isFirstClickOnScene)
			{
				goto IL_0180;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v148 @ rax_v12+20]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rax_v13+23]");
			if ((nint)0 == 0)
			{
				if (!alwaysVisible)
				{
					Show();
				}
				else
				{
					Transform transform = outline.transform;
					Transform transform2 = point.transform;
					Vector3 touchPosition = GetTouchPosition();
					float num = default;
					transform2.position = (Vector3)(&num);
					transform.position = (Vector3)(&num);
				}
				PopAnimation();
				return;
			}
		}
		goto IL_0180;
		IL_0180:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v154 @ rax_v6+21]");
		if ((nint)0 != 0)
		{
			if (!alwaysVisible)
			{
				Hide();
				isFirstClickOnScene = false;
			}
			else
			{
				ResetPosition();
				PopAnimation();
				isFirstClickOnScene = false;
			}
		}
	}

	private unsafe void FixedUpdate()
	{
		//IL_0091: Expected VT, but got Ref
		//IL_0091: Expected VT, but got Ref
		//IL_00a7: Expected VT, but got Ref
		if (isFirstClickOnScene)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rax_v5+22]");
			if ((nint)0 != 0)
			{
				Transform transform = point.transform;
				Transform transform2 = outline.transform;
				Vector3 position = transform2.position;
				Vector3 touchPosition = GetTouchPosition();
				float num = default;
				object obj = default;
				Vector3 vector = GeometryExtensions.ClosestPointOnSphere((Vector3)(&num), (Vector3)(&obj), radius);
				transform.position = (Vector3)(&num);
			}
		}
	}

	private void Show()
	{
		GameObject gameObject = outline.gameObject;
		gameObject.SetActive(value: true);
		GameObject gameObject2 = point.gameObject;
		gameObject2.SetActive(value: true);
	}

	private void Hide()
	{
		GameObject gameObject = outline.gameObject;
		gameObject.SetActive(value: false);
		GameObject gameObject2 = point.gameObject;
		gameObject2.SetActive(value: false);
	}

	private unsafe void SetTouchPosition()
	{
		//IL_0045: Expected VT, but got Ref
		//IL_0057: Expected VT, but got Ref
		Transform transform = outline.transform;
		Transform transform2 = point.transform;
		Vector3 touchPosition = GetTouchPosition();
		float num = default;
		transform2.position = (Vector3)(&num);
		transform.position = (Vector3)(&num);
	}

	private void ResetPosition()
	{
		Vector2 anchoredPosition = default;
		point.anchoredPosition = anchoredPosition;
		outline.anchoredPosition = anchoredPosition;
	}

	private unsafe Vector3 GetTouchPosition()
	{
		//IL_0281: Expected VT, but got Obj
		//IL_0105: Expected Obj, but got I
		//IL_013a: Expected I, but got Obj
		//IL_0172: Expected Obj, but got I
		//IL_017b: Expected Obj, but got I4
		//IL_01f5: Expected VT, but got Ref
		//IL_0206: Expected native int or pointer, but got VT
		//IL_0218: Expected native int or pointer, but got VT
		//IL_0245: Expected Obj, but got I
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected Obj, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Expected Obj, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		Transform transform;
		if (cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Component component = default;
			if ((object)component != null)
			{
				transform = component.transform;
				IInputService inputService = this.inputService;
				if (this.inputService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj = default;
					if (obj != null && uiFactory != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						object obj2 = default;
						if (obj2 != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rax_v7+20]");
							if ((nint)0 != 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rax_v7+20]");
								float planeDistance = ((Canvas)0).planeDistance;
								if (cameraService != null)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
									nint num = (nint)inputService;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
									if ((nint)0 >= (nint)0)
									{
										goto IL_01b2;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+90]");
									object obj3 = 0;
									object obj4 = 0;
									while (true)
									{
										object obj5 = obj4 + obj4;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ r8_v11+v297 @ rax_v20*8]");
										if (0 == (nint)typeof(IInputService))
										{
											break;
										}
										obj4++;
										object obj6 = obj4;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
										if ((nint)obj6 < 0)
										{
											continue;
										}
										goto IL_01b2;
									}
									object obj7 = obj4 + obj4;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ r8_v11+8+v353 @ rcx_v17*8]");
									object obj8 = (nint)0 + (nint)51;
									object obj9 = obj8 + 19;
									object obj10 = obj9 << 4;
									object obj11 = obj10 + num;
									goto IL_01c1;
								}
							}
						}
					}
				}
			}
		}
		goto IL_0273;
		IL_01b2:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01c1;
		IL_01c1:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v350 @ rax_v9] (should have been resolved before IL gen)");
		if ((object)transform != null)
		{
			object obj12 = default;
			Vector3 vector = transform.TransformPoint((Vector3)(&obj12));
			Vector3 vector2 = default;
			((Vector3*)(nint)vector2)->x = vector.x;
			((Vector3*)(nint)vector2)->z = vector.z;
			return vector2;
		}
		goto IL_0273;
		IL_0273:
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	private void TryRegisterFirstClickOnScene()
	{
		if (isFirstClickOnScene)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v5+20]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rax_v6+23]");
			if ((nint)0 == 0)
			{
				isFirstClickOnScene = true;
			}
		}
	}

	private void RemoveFirstClickOnScene()
	{
		isFirstClickOnScene = false;
	}

	private void PopAnimation()
	{
		float duration = popupDuration * 0.5f;
		if (popTween != null)
		{
			TweenExtensions.Kill(popTween);
		}
		Sequence s = DOTween.Sequence();
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(outline, popupScale, duration);
		Sequence s2 = TweenSettingsExtensions.Append(s, t);
		TweenerCore<Vector3, Vector3, VectorOptions> t2 = ShortcutExtensions.DOScale(point, popupScale, duration);
		Sequence s3 = TweenSettingsExtensions.Join(s2, t2);
		TweenerCore<Vector3, Vector3, VectorOptions> t3 = ShortcutExtensions.DOScale(outline, 1f, duration);
		Sequence s4 = TweenSettingsExtensions.Append(s3, t3);
		TweenerCore<Vector3, Vector3, VectorOptions> t4 = ShortcutExtensions.DOScale(point, 1f, duration);
		Sequence sequence = TweenSettingsExtensions.Join(s4, t4);
		popTween = sequence;
	}
}
