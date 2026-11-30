using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.UI.Common;

public class SpotlightView : UIPanel, IInjectable, ICanvasRaycastFilter, IPointerDownHandler, IEventSystemHandler
{
	private static readonly Quaternion PointingDown;

	private const float SightLineEndGap = 0.01f;

	private RectTransform hole;

	private RectTransform leftShade;

	private RectTransform rightShade;

	private RectTransform topShade;

	private RectTransform bottomShade;

	private RectTransform pointer;

	private CanvasGroup pointerGroup;

	private RectTransform pointerArrow;

	private float minClearRadius = 70f;

	private float clearMargin = 1.15f;

	private float holeClearShare = 0.55f;

	private float pointerInset = 90f;

	private float pointerNudgeDistance = 10f;

	private float pointerNudgeDuration = 0.5f;

	private float pointerFadeDuration = 0.15f;

	private float pointerLift = 60f;

	private float pointerTurnDistance = 120f;

	private float lightTurnDuration = 0.25f;

	private bool blocksPressesOutsideLight;

	private ICameraService cameraService;

	private RectTransform rectTransform;

	private Collider target;

	private LayerMask sightBlockers;

	private RectTransform piece;

	private bool isPointing;

	private Vector2 lightCentre;

	private float lightRadius;

	private float lightOpening = 1f;

	private Tween lightTurn;

	private Tween pointerFade;

	private Tween pointerNudge;

	private Action m_OnPressedOutsideLight;

	private RectTransform RectTransform
	{
		get
		{
			if ((bool)rectTransform)
			{
				return rectTransform;
			}
			Transform transform = base.transform;
			bool flag = (object)transform == null;
			RectTransform result = null;
			if (!flag)
			{
				bool flag2 = (object)transform.GetType() != typeof(RectTransform);
				Transform transform2 = null;
				if (!flag2)
				{
					transform2 = transform;
				}
				bool flag3 = (object)transform2 == null;
				result = (RectTransform)transform2;
				if (flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
					RectTransform result2 = default;
					return result2;
				}
			}
			rectTransform = result;
			return result;
		}
	}

	public event Action OnPressedOutsideLight
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPressedOutsideLight;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnPressedOutsideLight;
				Delegate obj4;
				if ((object)obj == this.m_OnPressedOutsideLight)
				{
					this.m_OnPressedOutsideLight = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPressedOutsideLight;
				}
				object obj5 = this + 272;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPressedOutsideLight;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnPressedOutsideLight;
				Delegate obj4;
				if ((object)obj == this.m_OnPressedOutsideLight)
				{
					this.m_OnPressedOutsideLight = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPressedOutsideLight;
				}
				object obj5 = this + 272;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Construct(ICameraService cameraService)
	{
		this.cameraService = cameraService;
	}

	protected override void Awake()
	{
		if (!base.IsVisible__BackingField)
		{
			HideRootNow();
		}
		if (blocksPressesOutsideLight)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 34 Invalid \"Jump target not found in method: 0x18063FAC0\"");
		}
	}

	public void Show()
	{
		target = null;
		piece = null;
		RectTransform rectTransform = RectTransform;
		Rect rect = rectTransform.rect;
		Vector2 size = default;
		ShadeEverything(size);
		PutPointerAway();
		ShowRoot();
	}

	public void Show(RectTransform piece)
	{
		target = null;
		this.piece = piece;
		LightUpPiece();
		PutPointerAway();
		ShowRoot();
	}

	public void Show(Collider target, LayerMask sightBlockers)
	{
		//IL_00e1: Expected F4, but got I4
		//IL_0111: Invalid comparison between F4 and I4
		bool flag;
		if (!base.IsVisible__BackingField)
		{
			flag = false;
		}
		else
		{
			bool flag2 = this.target;
			flag = flag2;
		}
		this.target = target;
		this.sightBlockers = sightBlockers;
		piece = null;
		LightUpTarget();
		Vector2 vector = default;
		if (flag)
		{
			if (isPointing != isPointing)
			{
				FadePointer();
				TurnLight();
			}
		}
		else
		{
			PutPointerInPlace();
			if (lightTurn != null)
			{
				TweenExtensions.Kill(lightTurn);
			}
			lightTurn = null;
			float num = ((!isPointing) ? 1f : 0f);
			lightOpening = num;
			RectTransform rectTransform = RectTransform;
			Rect rect = rectTransform.rect;
			if (!(lightOpening > 0f))
			{
				ShadeEverything(vector);
			}
			else
			{
				float clearRadius = lightOpening * lightRadius;
				PlaceHole(vector, clearRadius, vector);
			}
		}
		if (pointerNudge == null)
		{
			pointerArrow.anchoredPosition = vector;
			TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTweenModuleUI.DOAnchorPosX(pointerArrow, pointerNudgeDistance, pointerNudgeDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			GameObject gameObject = base.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A250");
			Tween tween = default;
			pointerNudge = tween;
		}
		ShowRoot();
	}

	public void Hide()
	{
		HideRoot();
	}

	public void HideNow()
	{
		KillTweens();
		HideRootNow();
	}

	private void OnDestroy()
	{
		KillTweens();
	}

	public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
	{
		if (!base.IsVisible__BackingField)
		{
			return false;
		}
		if (!piece)
		{
			return true;
		}
		bool flag = RectTransformUtility.RectangleContainsScreenPoint(piece, screenPoint, eventCamera);
		return (byte)((flag ? 1u : 0u) ^ 1u) != 0;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		Action onPressedOutsideLight = this.m_OnPressedOutsideLight;
		if (this.m_OnPressedOutsideLight != null)
		{
			IntPtr invoke_impl = ((Delegate)onPressedOutsideLight).invoke_impl;
			IntPtr method = ((Delegate)onPressedOutsideLight).method;
			IntPtr method_code = ((Delegate)onPressedOutsideLight).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private void LateUpdate()
	{
		bool flag = target;
		SpotlightView spotlightView = this;
		if (!flag)
		{
			if (!piece)
			{
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 70 Invalid \"Jump target not found in method: 0x1806407C0\"");
			SpotlightView spotlightView2 = default;
			spotlightView = spotlightView2;
		}
		spotlightView.LightUpTarget();
		if (spotlightView.isPointing != spotlightView.isPointing)
		{
			spotlightView.FadePointer();
			spotlightView.TurnLight();
		}
	}

	private void FollowTarget()
	{
		LightUpTarget();
		if (isPointing != isPointing)
		{
			FadePointer();
			TurnLight();
		}
	}

	private unsafe void LightUpPiece()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_004b: Expected VT, but got Ref
		//IL_007c: Expected VT, but got Ref
		//IL_00dd: Expected VT, but got Ref
		//IL_0108: Expected VT, but got Ref
		//IL_0213: Expected I, but got Obj
		//IL_0230: Expected Obj, but got I
		//IL_024d: Expected Obj, but got I
		//IL_0188: Expected F8, but got I4
		object obj2 = default;
		object obj = (object)(&obj2);
		RectTransform rectTransform = RectTransform;
		Rect rect = rectTransform.rect;
		RectTransform rectTransform2 = RectTransform;
		Rect rect2 = piece.rect;
		Vector3 position = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 57));
		_ = 0;
		Vector3 vector = piece.TransformPoint(position);
		Vector3 position2 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 57));
		_ = vector.x;
		_ = vector.z;
		_ = rectTransform2.InverseTransformPoint(position2).x;
		RectTransform rectTransform3 = RectTransform;
		Rect rect3 = piece.rect;
		_ = 0;
		Vector3 vector2 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 57));
		Vector3 vector3 = piece.TransformVector(vector2);
		Vector3 vector4 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 57));
		_ = vector3.x;
		_ = vector3.z;
		_ = rectTransform3.InverseTransformVector(vector4).x;
		double num = minClearRadius;
		nint num2 = (nint)typeof(Math);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1-35]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1-35]");
		object obj3 = num3 * 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1-39]");
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1-39]");
		object obj4 = num4 * 0;
		double d = (double)obj3 + (double)obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rcx_v15 (Il2CppClass<System.Math>)+DC]");
		double num5;
		if ((nint)0 <= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
			num5 = 0.0;
		}
		else
		{
			num5 = Math.Sqrt(d);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
		double num6 = num5 * 0.5;
		double num7 = num6 * (double)clearMargin;
		if (num < num7)
		{
			num = num7;
		}
		Vector2 vector5 = default;
		PlaceHole(vector5, (float)num, vector5);
	}

	private void BlockPresses()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_001c: Expected Obj, but got I4
		//IL_0025: Expected Obj, but got I4
		//IL_007d: Expected I, but got Obj
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_00a8: Expected I, but got Obj
		//IL_00d3: Expected I, but got Obj
		//IL_00fe: Expected I, but got Obj
		//IL_0129: Expected I, but got Obj
		//IL_0139: Expected Obj, but got I
		//IL_0149: Expected Obj, but got I
		while (true)
		{
			CanvasGroup[] componentsInChildren = GetComponentsInChildren<CanvasGroup>(includeInactive: true);
			object obj = componentsInChildren + 32;
			object obj2 = 0;
			object obj3 = 0;
			while ((nint)obj3 < componentsInChildren.Length)
			{
				((CanvasGroup)obj).blocksRaycasts = true;
				obj2++;
				obj += 8;
				obj3 = obj2;
			}
			Graphic component = hole.GetComponent<Graphic>();
			nint num = (nint)component;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v305 @ r8_v5 (Il2CppClass<UnityEngine.UI.Graphic>)+2C0] (should have been resolved before IL gen)");
			Graphic component2 = leftShade.GetComponent<Graphic>();
			nint num2 = (nint)component2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v307 @ r8_v7 (Il2CppClass<UnityEngine.UI.Graphic>)+2C0] (should have been resolved before IL gen)");
			Graphic component3 = rightShade.GetComponent<Graphic>();
			nint num3 = (nint)component3;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v309 @ r8_v9 (Il2CppClass<UnityEngine.UI.Graphic>)+2C0] (should have been resolved before IL gen)");
			Graphic component4 = topShade.GetComponent<Graphic>();
			nint num4 = (nint)component4;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v311 @ r8_v11 (Il2CppClass<UnityEngine.UI.Graphic>)+2C0] (should have been resolved before IL gen)");
			Graphic component5 = bottomShade.GetComponent<Graphic>();
			nint num5 = (nint)component5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ r8_v13 (Il2CppClass<UnityEngine.UI.Graphic>)+2C0]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ r8_v13 (Il2CppClass<UnityEngine.UI.Graphic>)+2C8]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v278 @ r9_v7 (should have been resolved before IL gen)");
		}
	}

	private unsafe void LightUpTarget()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0036: Expected I, but got Obj
		//IL_006e: Expected Obj, but got I
		//IL_0077: Expected Obj, but got I4
		//IL_0221: Expected Obj, but got I
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Expected Obj, but got Unknown
		//IL_0120: Expected VT, but got Ref
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_05b2: Invalid comparison between I4 and F4
		//IL_013c: Invalid comparison between F4 and I4
		//IL_03b6: Expected VT, but got Ref
		//IL_03cc: Expected VT, but got Ref
		//IL_034e: Expected VT, but got F4
		//IL_0384: Expected VT, but got Ref
		//IL_01f4: Expected Obj, but got I4
		//IL_03dc: Invalid comparison between F4 and I4
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Expected Obj, but got Unknown
		//IL_057e: Expected Obj, but got I4
		//IL_0161: Invalid comparison between F4 and I4
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Expected Obj, but got Unknown
		//IL_04dc: Expected Obj, but got I4
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Expected Obj, but got Unknown
		//IL_0512: Expected Obj, but got I4
		//IL_052d: Expected VT, but got Ref
		//IL_053f: Invalid comparison between F4 and I4
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected Obj, but got Unknown
		//IL_0259: Invalid comparison between F4 and I4
		//IL_0302: Expected F4, but got VT
		//IL_01bd: Invalid comparison between F4 and Obj
		//IL_049e: Expected VT, but got Ref
		//IL_02b5: Invalid comparison between F4 and Obj
		object obj2 = default;
		object obj = (object)(&obj2);
		RectTransform rectTransform = RectTransform;
		Rect rect = rectTransform.rect;
		ICameraService cameraService = this.cameraService;
		nint num = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00ae;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			object obj5 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v383 @ r8_v21+v386 @ rax_v37*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj4++;
			object obj6 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj6 < 0)
			{
				continue;
			}
			goto IL_00ae;
		}
		object obj7 = obj4 + obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v383 @ r8_v21+8+v444 @ rcx_v34*8]");
		object obj8 = (nint)0 + (nint)19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num;
		goto IL_00bd;
		IL_00bd:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v441 @ rax_v7] (should have been resolved before IL gen)");
		CameraAgent cameraAgent = default;
		Camera camera = cameraAgent.Camera;
		Bounds bounds = target.bounds;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ rax_v10 (UnityEngine.Bounds)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
		_ = bounds.m_Center;
		object obj11 = default;
		Vector3 vector = camera.WorldToViewportPoint((Vector3)(&obj11));
		if (!(0f < vector.z))
		{
			goto IL_0475;
		}
		object obj12 = default;
		if (vector.z > 0f && !(vector.x < 0f) && !(1f < vector.x) && (nint)obj12 >= 0)
		{
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12))
			{
				goto IL_0483;
			}
		}
		_ = bounds.m_Center;
		float num2 = vector.x;
		object obj13 = 0;
		object obj20 = default;
		Vector2 vector3 = default;
		while (true)
		{
			object obj14 = obj13 & 1;
			bool flag = obj14 == null;
			object obj15 = !flag;
			if (obj15 == null)
			{
			}
			object obj16 = obj13 & 2;
			bool flag2 = obj16 == null;
			object obj17 = !flag2;
			if (obj17 == null)
			{
			}
			object obj18 = obj13 & 4;
			bool flag3 = obj18 == null;
			object obj19 = !flag3;
			if (obj19 == null)
			{
			}
			Vector3 vector2 = camera.WorldToViewportPoint((Vector3)(&num2));
			if (vector2.z > 0f && !(vector2.x < 0f) && !(1f < vector2.x) && (nint)obj20 >= 0)
			{
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20))
				{
					break;
				}
			}
			obj13++;
			if ((nint)obj13 < 8)
			{
				num2 = (float)vector3;
				continue;
			}
			goto IL_0475;
		}
		goto IL_0483;
		IL_058c:
		bool flag4;
		isPointing = flag4;
		Vector3 center = default;
		if (!flag4)
		{
			float num3 = vector.x - 0.5f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ rax_v10 (UnityEngine.Bounds)+10]");
			_ = 0;
			float num4 = num3 * (float)vector3;
			lightCentre = (Vector2)num4;
			object obj21 = default;
			float num5 = (float)obj21 - 0.5f;
			float num6 = num5 * (float)vector3;
			float clearRadius = GetClearRadius(camera, (Bounds)(&center), vector3);
			lightRadius = clearRadius;
		}
		else
		{
			Transform transform = camera.transform;
			Vector3 vector5 = default;
			Vector3 vector4 = transform.InverseTransformPoint((Vector3)(&vector5));
			PointAt((Vector3)(&vector5), vector3, vector3);
		}
		if (!(lightOpening > 0f))
		{
			ShadeEverything(vector3);
			return;
		}
		float clearRadius2 = lightOpening * lightRadius;
		PlaceHole(vector3, clearRadius2, vector3);
		return;
		IL_0475:
		flag4 = true;
		goto IL_058c;
		IL_0483:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ rax_v10 (UnityEngine.Bounds)+10]");
		_ = 0;
		flag4 = IsHidden(camera, (Bounds)(&center));
		center = bounds.m_Center;
		goto IL_058c;
		IL_00ae:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00bd;
	}

	private unsafe static bool IsAnyOfItOnScreen(Camera viewer, Bounds bounds, Vector3 middle)
	{
		//IL_01fc: Invalid comparison between I4 and F4
		//IL_0018: Invalid comparison between F4 and I4
		//IL_00c6: Expected Obj, but got I4
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected Obj, but got Unknown
		//IL_02c4: Expected Obj, but got I4
		//IL_003d: Invalid comparison between F4 and I4
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected Obj, but got Unknown
		//IL_023b: Expected Obj, but got I4
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected Obj, but got Unknown
		//IL_0271: Expected Obj, but got I4
		//IL_01ee: Expected I4, but got Obj
		//IL_00e7: Expected VT, but got Ref
		//IL_00f9: Invalid comparison between F4 and I4
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Expected Obj, but got Unknown
		//IL_0099: Invalid comparison between F4 and Obj
		//IL_011e: Invalid comparison between F4 and I4
		//IL_017a: Invalid comparison between F4 and Obj
		if (!(0f < middle.z))
		{
			goto IL_01c4;
		}
		object obj = default;
		if (middle.z > 0f && !(middle.x < 0f) && !(1f < middle.x) && (nint)obj >= 0)
		{
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
			{
				goto IL_01d2;
			}
		}
		float num = middle.x;
		object obj2 = 0;
		object obj9 = default;
		float num2 = default;
		while (true)
		{
			object obj3 = obj2 & 1;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
			}
			object obj5 = obj2 & 2;
			bool flag2 = obj5 == null;
			object obj6 = !flag2;
			if (obj6 == null)
			{
			}
			object obj7 = obj2 & 4;
			bool flag3 = obj7 == null;
			object obj8 = !flag3;
			if (obj8 == null)
			{
			}
			if ((object)viewer != null)
			{
				Vector3 vector = viewer.WorldToViewportPoint((Vector3)(&num));
				if (vector.z > 0f && !(vector.x < 0f) && !(1f < vector.x) && (nint)obj9 >= 0)
				{
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9))
					{
						break;
					}
				}
				obj2++;
				bool flag4 = (nint)obj2 < 8;
				num = num2;
				if (flag4)
				{
					continue;
				}
				goto IL_01c4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_01d2;
		IL_01d2:
		return true;
		IL_01c4:
		return false;
	}

	private static bool IsOnScreen(Vector3 viewportPoint)
	{
		//IL_000e: Invalid comparison between F4 and I4
		//IL_0033: Invalid comparison between F4 and I4
		//IL_0077: Invalid comparison between F4 and I4
		if (viewportPoint.z > 0f && !(viewportPoint.x < 0f) && !(1f < viewportPoint.x) && !(viewportPoint.y < 0f))
		{
			bool flag = 1f < viewportPoint.y;
			return !flag;
		}
		return false;
	}

	private unsafe static Vector3 GetCorner(Bounds bounds, int corner)
	{
		//IL_0028: Expected Obj, but got I4
		//IL_0076: Expected Obj, but got I4
		//IL_00ee: Expected native int or pointer, but got VT
		//IL_00fb: Expected native int or pointer, but got VT
		int num = corner & 1;
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null)
		{
		}
		int num2 = corner & 2;
		bool flag2 = num2 == 0;
		object obj2 = !flag2;
		if (obj2 == null)
		{
		}
		int num3 = corner & 4;
		bool flag3 = num3 == 0;
		float num4 = -1f;
		if (!flag3)
		{
			num4 = 1f;
		}
		float num5 = num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [bounds @ rdx (UnityEngine.Bounds)+14]");
		float num6 = num5 * 0f;
		float num7 = num6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [bounds @ rdx (UnityEngine.Bounds)+8]");
		float z = num7 + 0f;
		Vector3 vector = default;
		float x = default;
		((Vector3*)(nint)vector)->x = x;
		((Vector3*)(nint)vector)->z = z;
		return vector;
	}

	private unsafe bool IsHidden(Camera viewer, Bounds bounds)
	{
		//IL_0193: Expected I4, but got Obj
		//IL_0049: Expected Ref, but got VT
		//IL_01be: Expected I, but got Obj
		//IL_010f: Invalid comparison between F4 and I4
		//IL_0145: Invalid comparison between I4 and F4
		//IL_017c: Expected I4, but got VT
		//IL_017c: Expected VT, but got Ref
		//IL_017c: Expected VT, but got Ref
		if ((object)viewer != null)
		{
			Transform transform = viewer.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				Vector3 point = default;
				Vector3 vector = ((Bounds*)bounds)->Internal_ClosestPoint(ref point);
				float num = vector.x - position.x;
				object obj2 = default;
				object obj = obj2 - obj2;
				float num2 = vector.z - position.z;
				nint num3 = (nint)typeof(Math);
				float num4 = num * num;
				object obj3 = obj * obj;
				float num5 = num2 * num2;
				float num6 = num4 + (float)obj3;
				float num7 = num6 + num5;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm7,xmm2\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm7\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ rcx_v7 (Il2CppClass<System.Math>)+DC]");
				if ((nint)0 <= (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm7\"");
				}
				else
				{
					double num8 = Math.Sqrt(0.0);
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm7,xmm0\"");
				float num9 = 0f - 0.01f;
				if (!(num9 > 0f))
				{
					return false;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
				if (0f > 1E-05f)
				{
				}
				object obj4 = default;
				float num10 = default;
				QueryTriggerInteraction queryTriggerInteraction = default;
				return Physics.Raycast((Vector3)(&obj4), (Vector3)(&num10), num9, (int)sightBlockers, queryTriggerInteraction);
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void PlaceLight(Vector2 size)
	{
		//IL_000b: Invalid comparison between F4 and I4
		if (!(lightOpening > 0f))
		{
			ShadeEverything(size);
			return;
		}
		float clearRadius = lightOpening * lightRadius;
		Vector2 centre = default;
		PlaceHole(centre, clearRadius, size);
	}

	private void PutLightInPlace()
	{
		//IL_0049: Expected F4, but got I4
		//IL_0079: Invalid comparison between F4 and I4
		if (lightTurn != null)
		{
			TweenExtensions.Kill(lightTurn);
		}
		lightTurn = null;
		float num = ((!isPointing) ? 1f : 0f);
		lightOpening = num;
		RectTransform rectTransform = RectTransform;
		Rect rect = rectTransform.rect;
		Vector2 vector = default;
		if (!(lightOpening > 0f))
		{
			ShadeEverything(vector);
			return;
		}
		float clearRadius = lightOpening * lightRadius;
		PlaceHole(vector, clearRadius, vector);
	}

	private void TurnLight()
	{
		//IL_006e: Expected F4, but got I4
		if (lightTurn != null)
		{
			TweenExtensions.Kill(lightTurn);
		}
		DOGetter<float> getter = () => lightOpening;
		DOSetter<float> setter = (float opening) =>
		{
			lightOpening = opening;
		};
		float endValue = ((!isPointing) ? 1f : 0f);
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(getter, setter, endValue, lightTurnDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		lightTurn = tween;
	}

	private unsafe float GetClearRadius(Camera viewer, Bounds bounds, Vector2 size)
	{
		//IL_01e3: Expected Obj, but got I4
		//IL_0210: Expected Obj, but got I4
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Expected Obj, but got Unknown
		//IL_03a6: Expected Obj, but got I4
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected Obj, but got Unknown
		//IL_023d: Expected Obj, but got I4
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Expected Obj, but got Unknown
		//IL_0273: Expected Obj, but got I4
		//IL_004f: Expected Obj, but got I4
		//IL_0070: Expected VT, but got Ref
		//IL_0082: Invalid comparison between I4 and F4
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Expected Obj, but got Unknown
		//IL_033d: Expected I, but got Obj
		//IL_00c7: Expected Obj, but got I4
		//IL_016f: Expected F8, but got I4
		object obj = 0;
		float num = -3.4028235E+38f;
		float num2 = -3.4028235E+38f;
		float num3 = 3.4028235E+38f;
		float num4 = 3.4028235E+38f;
		object obj2 = 0;
		object obj9 = default;
		object obj10 = default;
		object obj11 = default;
		bool flag4;
		object obj12 = default;
		do
		{
			if (obj2 == null)
			{
				obj2 = 1;
			}
			object obj3 = obj & 1;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
			}
			object obj5 = obj & 2;
			bool flag2 = obj5 == null;
			object obj6 = !flag2;
			if (obj6 == null)
			{
			}
			object obj7 = obj & 4;
			bool flag3 = obj7 == null;
			object obj8 = !flag3;
			if (obj8 == null)
			{
			}
			Vector3 vector = viewer.WorldToViewportPoint((Vector3)(&obj9));
			if (0f < vector.z)
			{
				if (obj2 == null)
				{
					obj2 = 1;
				}
				float num5 = vector.x - 0.5f;
				float num6 = (float)obj10 - 0.5f;
				float num7 = num5 * (float)size;
				float num8 = num6 * (float)obj11;
				if (!(num7 > num4))
				{
					num4 = num7;
				}
				if (!(num8 > num3))
				{
					num3 = num8;
				}
				if (!(num2 > num7))
				{
					num2 = num7;
				}
				if (!(num > num8))
				{
					num = num8;
				}
			}
			obj++;
			flag4 = (nint)obj < 8;
			obj9 = obj12;
		}
		while (flag4);
		float num9 = num2 - num4;
		double num10 = minClearRadius;
		float num11 = num - num3;
		nint num12 = (nint)typeof(Math);
		float num13 = num11 * num11;
		float num14 = num9 * num9;
		float num15 = num13 + num14;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v367 @ rcx_v7 (Il2CppClass<System.Math>)+DC]");
		double num16;
		if ((nint)0 <= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtsd xmm0,xmm6\"");
			num16 = 0.0;
		}
		else
		{
			num16 = Math.Sqrt(num15);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
		double num17 = num16 * 0.5;
		double num18 = num17 * (double)clearMargin;
		if (!(num10 > num18))
		{
			num10 = num18;
		}
		return (float)num10;
	}

	private void PlaceHole(Vector2 centre, float clearRadius, Vector2 size)
	{
		//IL_0169: Expected Obj, but got F4
		//IL_0177: Expected Obj, but got F4
		//IL_01a3: Invalid comparison between I4 and F4
		//IL_02f4: Invalid comparison between I4 and F4
		//IL_01eb: Invalid comparison between I4 and F4
		//IL_03b2: Expected Obj, but got F4
		//IL_030f: Invalid comparison between I4 and F4
		//IL_0233: Invalid comparison between I4 and F4
		//IL_032a: Invalid comparison between I4 and F4
		//IL_027b: Invalid comparison between I4 and F4
		//IL_03e8: Expected Obj, but got F4
		//IL_0345: Invalid comparison between I4 and F4
		Vector2 vector = default;
		object obj = default;
		object obj2 = default;
		object obj5 = default;
		float num15 = default;
		float num16 = default;
		object obj6 = default;
		float num17 = default;
		while (true)
		{
			float num = clearRadius / holeClearShare;
			hole.anchoredPosition = centre;
			hole.sizeDelta = vector;
			float num2 = (float)centre - num;
			float num3 = (float)size * 0.5f;
			float num4 = (float)obj * 0.5f;
			float num5 = num3 ^ -0f;
			if (!(num5 > num2))
			{
				bool flag = !(num3 > num2);
				num5 = num3;
				if (!flag)
				{
					num5 = num2;
				}
			}
			float num6 = (float)centre + num;
			float num7 = num3 ^ -0f;
			if (!(num7 > num6))
			{
				bool flag2 = !(num3 > num6);
				num7 = num3;
				if (!flag2)
				{
					num7 = num6;
				}
			}
			while (true)
			{
				float num8 = num4 ^ -0f;
				float num9 = (float)obj2 - num;
				if (!(num8 > num9))
				{
					bool flag3 = !(num4 > num9);
					num8 = num4;
					if (!flag3)
					{
						num8 = num9;
					}
				}
				float num10 = (float)obj2 + num;
				float num11 = num4 ^ -0f;
				if (!(num11 > num10))
				{
					bool flag4 = !(num4 > num10);
					num11 = num4;
					if (!flag4)
					{
						num11 = num10;
					}
				}
				object obj3 = num4 ^ -0f;
				object obj4 = num3 ^ -0f;
				leftShade.anchoredPosition = vector;
				float num12 = num5 - (float)obj4;
				if (!(0f < num12))
				{
					float num13 = num4 - (float)obj3;
					if (0f < num13)
					{
						goto IL_0306;
					}
					leftShade.sizeDelta = vector;
					obj5 = num4 ^ -0f;
				}
				rightShade.anchoredPosition = vector;
				float num14 = num3 - num7;
				num15 = num4 - (float)obj5;
				if (0f < num14)
				{
					goto IL_01fd;
				}
				goto IL_0306;
				IL_0321:
				if (!(0f < num16))
				{
					topShade.sizeDelta = vector;
					obj6 = num4 ^ -0f;
					goto IL_0245;
				}
				goto IL_033c;
				IL_033c:
				if (!(0f < num17))
				{
					bottomShade.sizeDelta = vector;
					return;
				}
				continue;
				IL_01fd:
				topShade.anchoredPosition = vector;
				float num18 = num7 - num5;
				num16 = num4 - num11;
				if (0f < num18)
				{
					goto IL_0245;
				}
				goto IL_0321;
				IL_0306:
				if (!(0f < num15))
				{
					rightShade.sizeDelta = vector;
					goto IL_01fd;
				}
				goto IL_0321;
				IL_0245:
				bottomShade.anchoredPosition = vector;
				float num19 = num7 - num5;
				num17 = num8 - (float)obj6;
				if (0f < num19)
				{
					break;
				}
				goto IL_033c;
			}
		}
	}

	private void ShadeEverything(Vector2 size)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_007e: Invalid comparison between I4 and F4
		//IL_0128: Invalid comparison between I4 and F4
		float num = (float)size * 0.5f;
		object obj = default;
		float num2 = (float)obj * 0.5f;
		Vector2 vector = default;
		hole.sizeDelta = vector;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj2 = num2 ^ 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj3 = num ^ 0;
		leftShade.anchoredPosition = vector;
		float num3 = num - (float)obj3;
		float num4 = num2 - (float)obj2;
		if (!(0f < num3))
		{
			if (0f < num4)
			{
			}
			leftShade.sizeDelta = vector;
		}
		rightShade.anchoredPosition = vector;
		rightShade.sizeDelta = vector;
		topShade.anchoredPosition = vector;
		topShade.sizeDelta = vector;
		bottomShade.anchoredPosition = vector;
		bottomShade.sizeDelta = vector;
	}

	private static void Shade(RectTransform shade, float xMin, float xMax, float yMin, float yMax)
	{
		//IL_0034: Invalid comparison between I4 and F4
		//IL_004f: Invalid comparison between I4 and F4
		Vector2 vector = default;
		shade.anchoredPosition = vector;
		float num = xMax - xMin;
		object obj = default;
		float num2 = (float)obj - yMin;
		if (0f < num)
		{
		}
		if (0f < num2)
		{
		}
		shade.sizeDelta = vector;
	}

	private unsafe void PointAt(Vector3 cameraLocalPoint, Vector2 place, Vector2 size)
	{
		//IL_0329: Invalid comparison between F4 and I4
		//IL_0048: Invalid comparison between F4 and I4
		//IL_034e: Expected F4, but got I4
		//IL_0477: Expected I, but got Obj
		//IL_00ba: Expected F8, but got I4
		//IL_03bb: Invalid comparison between F4 and I4
		//IL_0101: Expected F8, but got I4
		//IL_010a: Expected F8, but got I4
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Expected Obj, but got Unknown
		//IL_025d: Invalid comparison between Obj and F4
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected Obj, but got Unknown
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Expected Obj, but got Unknown
		//IL_042a: Invalid comparison between Obj and F4
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected Obj, but got Unknown
		//IL_03db: Invalid comparison between F4 and I4
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Expected Obj, but got Unknown
		//IL_01c0: Invalid comparison between I4 and F4
		//IL_01cf: Expected F4, but got I4
		//IL_0309: Expected VT, but got Ref
		//IL_0230: Expected VT, but got Ref
		float num = cameraLocalPoint.x;
		float num2;
		if (cameraLocalPoint.z > 0f)
		{
			num2 = cameraLocalPoint.y;
		}
		else
		{
			num = ((cameraLocalPoint.x < 0f) ? (-1f) : 1f);
			num2 = 0f;
		}
		nint num3 = (nint)typeof(Math);
		float num4 = num2 * num2;
		float num5 = num * num;
		float num6 = num4 + num5;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm9\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rcx_v3 (Il2CppClass<System.Math>)+DC]");
		double num7;
		if ((nint)0 <= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm9\"");
			num7 = 0.0;
		}
		else
		{
			num7 = Math.Sqrt(num6);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
		double num8;
		double num9;
		if (!(num7 > 9.999999747378752E-06))
		{
			num8 = 0.0;
			num9 = 0.0;
		}
		else
		{
			num8 = (double)num / num7;
			num9 = (double)num2 / num7;
		}
		float num10 = (float)size * 0.5f;
		object obj = default;
		float num11 = (float)obj * 0.5f;
		float num12 = num10 - pointerInset;
		float num13 = num11 - pointerInset;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BED90");
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
		Vector2 anchoredPosition = default;
		Quaternion localRotation = default;
		Transform transform = default;
		if (cameraLocalPoint.z > 0f)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj2 = place & 0;
			float num14 = num12 - (float)obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj4 = default;
			object obj3 = obj4 & 0;
			float num15 = num13 - (float)obj3;
			if (num14 > num15)
			{
				num14 = num15;
			}
			if (num14 > 0f)
			{
				float num16 = num14 / pointerTurnDistance;
				bool flag = 0f > num16;
				float t = 0f;
				if (!flag)
				{
					bool flag2 = !(1f > num16);
					t = 1f;
					if (!flag2)
					{
						t = num16;
					}
				}
				pointer.anchoredPosition = anchoredPosition;
				Quaternion a = default;
				Quaternion quaternion2 = Quaternion.Internal_Slerp(ref a, ref *(Quaternion*)(&euler), t);
				localRotation = (Quaternion)(&a);
				transform = pointer;
				goto IL_045b;
			}
		}
		double num17 = num8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj5 = num17 & 0;
		float num19;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.0001f))
		{
			double num18 = num8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj6 = num18 & 0;
			num19 = num12 / (float)obj6;
		}
		else
		{
			num19 = 3.4028235E+38f;
		}
		double num20 = num9;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj7 = num20 & 0;
		float num22;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.0001f))
		{
			double num21 = num9;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj8 = num21 & 0;
			num22 = num13 / (float)obj8;
		}
		else
		{
			num22 = 3.4028235E+38f;
		}
		if (!(num19 > num22))
		{
			pointer.anchoredPosition = anchoredPosition;
			transform = pointer;
			float num23 = default;
			localRotation = (Quaternion)(&num23);
		}
		goto IL_045b;
		IL_045b:
		transform.localRotation = localRotation;
	}

	private static Vector2 ToLocal(Vector3 viewportPoint, Vector2 size)
	{
		Vector2 result = default;
		return result;
	}

	private void PutPointerInPlace()
	{
		//IL_0071: Expected F4, but got I4
		if (pointerFade != null)
		{
			TweenExtensions.Kill(pointerFade);
		}
		pointerFade = null;
		float alpha = ((!isPointing) ? 0f : 1f);
		pointerGroup.alpha = alpha;
	}

	private void FadePointer()
	{
		//IL_006a: Expected F4, but got I4
		if (pointerFade != null)
		{
			TweenExtensions.Kill(pointerFade);
		}
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(endValue: (!isPointing) ? 0f : 1f, target: pointerGroup, duration: pointerFadeDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		pointerFade = tween;
	}

	private void PutPointerAway()
	{
		//IL_013c: Expected F4, but got I4
		//IL_00ad: Expected F4, but got I4
		bool flag = !base.IsVisible__BackingField;
		isPointing = false;
		if (!flag)
		{
			if (~(isPointing ? 1u : 0u) == 0)
			{
				if (pointerFade != null)
				{
					TweenExtensions.Kill(pointerFade);
				}
				TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(endValue: (!isPointing) ? 0f : 1f, target: pointerGroup, duration: pointerFadeDuration);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
				GameObject gameObject = base.gameObject;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
				Tween tween = default;
				pointerFade = tween;
			}
		}
		else
		{
			if (pointerFade != null)
			{
				TweenExtensions.Kill(pointerFade);
			}
			pointerFade = null;
			float alpha = ((!isPointing) ? 0f : 1f);
			pointerGroup.alpha = alpha;
		}
	}

	private void StartNudge()
	{
		if (pointerNudge == null)
		{
			Vector2 anchoredPosition = default;
			pointerArrow.anchoredPosition = anchoredPosition;
			TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTweenModuleUI.DOAnchorPosX(pointerArrow, pointerNudgeDistance, pointerNudgeDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			GameObject gameObject = base.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A250");
			Tween tween = default;
			pointerNudge = tween;
		}
	}

	private void KillTweens()
	{
		if (lightTurn != null)
		{
			TweenExtensions.Kill(lightTurn);
		}
		lightTurn = null;
		if (pointerFade != null)
		{
			TweenExtensions.Kill(pointerFade);
		}
		pointerFade = null;
		if (pointerNudge != null)
		{
			TweenExtensions.Kill(pointerNudge);
		}
		pointerNudge = null;
	}

	public SpotlightView()
	{
		base.fadeDuration = 0.15f;
		((MonoBehaviour)this)._002Ector();
	}

	static SpotlightView()
	{
		//IL_0020: Expected I, but got Obj
		//IL_0030: Expected Obj, but got I
		//IL_003d: Expected Obj, but got F4
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
		nint num = (nint)typeof(SpotlightView);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rax_v3 (Il2CppClass<GameScripts.UI.Common.SpotlightView>)+98]");
		object obj = 0;
		obj = quaternion.x;
	}

	private float _003CTurnLight_003Eb__59_0()
	{
		return lightOpening;
	}

	private void _003CTurnLight_003Eb__59_1(float opening)
	{
		lightOpening = opening;
	}
}
