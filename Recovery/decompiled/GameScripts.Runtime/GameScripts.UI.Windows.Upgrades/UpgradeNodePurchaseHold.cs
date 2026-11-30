using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Audio;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.VibrationsService;
using GameScripts.Upgrades;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace GameScripts.UI.Windows.Upgrades;

public class UpgradeNodePurchaseHold : MonoBehaviour, IInjectable, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler, ISubmitHandler, IDeselectHandler
{
	private CanvasGroup holdFill;

	private float sinkDuration = 0.15f;

	private float fadeOutDuration = 0.25f;

	private float holdSoundFadeDuration = 0.05f;

	private IUpgradesService upgradesService;

	private IAudioService audioService;

	private ICameraService cameraService;

	private IVibrationsService vibrationsService;

	private float holdDuration;

	private UpgradeNodeView node;

	private RectTransform holdFillRect;

	private Tween holdTween;

	private SoundHandle holdSound;

	private bool isHolding;

	private bool isHeldBySubmit;

	private UpgradeNodeView Node
	{
		get
		{
			if ((bool)node)
			{
				return node;
			}
			return node = GetComponent<UpgradeNodeView>();
		}
	}

	private RectTransform HoldFillRect
	{
		get
		{
			//IL_00de: Expected I, but got Obj
			//IL_010d: Expected I, but got Obj
			if ((bool)holdFillRect)
			{
				return holdFillRect;
			}
			NullReferenceException ex;
			nint num;
			if ((object)holdFill != null)
			{
				Transform transform = holdFill.transform;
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
					num = (nint)typeof(RectTransform);
					ex = (NullReferenceException)(object)transform;
					if (flag3)
					{
						goto IL_0123;
					}
				}
				holdFillRect = result;
				return result;
			}
			ex = new NullReferenceException();
			num = unchecked((nint)null);
			goto IL_0123;
			IL_0123:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
			RectTransform result2 = default;
			return result2;
		}
	}

	private void Construct(IUpgradesService upgradesService, IAudioService audioService, ICameraService cameraService, IVibrationsService vibrationsService, IConfigsProvider configsProvider)
	{
		//IL_0035: Expected F4, but got I
		this.upgradesService = upgradesService;
		this.audioService = audioService;
		this.cameraService = cameraService;
		IVibrationsService vibrationsService2 = default;
		this.vibrationsService = vibrationsService2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v8+28]");
		holdDuration = 0f;
	}

	private unsafe void OnDisable()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected VT, but got Unknown
		//IL_0024: Expected Ref, but got VT
		isHolding = false;
		SoundHandle soundHandle = (SoundHandle)(this + 120);
		((SoundHandle*)soundHandle)->Stop();
		ResetHoldFillNow();
	}

	private void Update()
	{
		//IL_00a3: Expected I, but got Obj
		//IL_00ab: Expected I, but got Obj
		//IL_00bb: Expected Obj, but got I
		//IL_00f7: Expected Obj, but got I
		//IL_0136: Expected Obj, but got I
		//IL_0164: Expected Obj, but got I
		if (!isHeldBySubmit)
		{
			return;
		}
		EventSystem current = EventSystem.current;
		if ((bool)current)
		{
			EventSystem current2 = EventSystem.current;
			BaseInputModule currentInputModule = current2.m_CurrentInputModule;
			if ((object)current2.m_CurrentInputModule != null)
			{
				nint num = (nint)typeof(InputSystemUIInputModule);
				nint num2 = (nint)currentInputModule;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v164 @ rdx_v7 (Il2CppClass<UnityEngine.InputSystem.UI.InputSystemUIInputModule>)+128]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v161 @ r8_v5 (Il2CppClass<UnityEngine.EventSystems.BaseInputModule>)+128]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v164 @ rdx_v7 (Il2CppClass<UnityEngine.InputSystem.UI.InputSystemUIInputModule>)+128]");
				if (num3 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v161 @ r8_v5 (Il2CppClass<UnityEngine.EventSystems.BaseInputModule>)+A8]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ rax_v14+FFFFFFF8+v170 @ rax_v13*8]");
					if (0 == (nint)typeof(InputSystemUIInputModule))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v167 @ rbx_v7 (UnityEngine.EventSystems.BaseInputModule)+88]");
						if ((UnityEngine.Object)0 != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v167 @ rbx_v7 (UnityEngine.EventSystems.BaseInputModule)+88]");
							InputAction action = ((InputActionReference)0).action;
							if (action.IsPressed())
							{
								return;
							}
						}
					}
				}
			}
		}
		CancelHold();
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (eventData.button__BackingField == PointerEventData.InputButton.Left)
		{
			Press();
		}
	}

	public void OnSubmit(BaseEventData eventData)
	{
		Press();
		isHeldBySubmit = isHolding;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		CancelHold();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		CancelHold();
	}

	public void OnDeselect(BaseEventData eventData)
	{
		CancelHold();
	}

	private void Press()
	{
		UpgradeNodeView upgradeNodeView = Node;
		if (upgradeNodeView.State__BackingField != UpgradeRankState.Owned && upgradeNodeView.State__BackingField != UpgradeRankState.FullGame)
		{
			UpgradeNodeView upgradeNodeView2 = Node;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
			object obj = default;
			if (obj == null)
			{
				Refuse();
			}
			else
			{
				StartHold();
			}
		}
	}

	private static bool IsSubmitHeld()
	{
		//IL_01c9: Expected I4, but got Obj
		//IL_009c: Expected I, but got Obj
		//IL_00a4: Expected I, but got Obj
		//IL_00b4: Expected Obj, but got I
		//IL_00f0: Expected Obj, but got I
		//IL_012f: Expected Obj, but got I
		//IL_0182: Expected Obj, but got I
		EventSystem current = EventSystem.current;
		if ((bool)current)
		{
			EventSystem current2 = EventSystem.current;
			if ((object)current2 == null)
			{
				goto IL_01bb;
			}
			BaseInputModule currentInputModule = current2.m_CurrentInputModule;
			if ((object)current2.m_CurrentInputModule != null)
			{
				nint num = (nint)typeof(InputSystemUIInputModule);
				nint num2 = (nint)currentInputModule;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rdx_v4 (Il2CppClass<UnityEngine.InputSystem.UI.InputSystemUIInputModule>)+128]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ r8_v3 (Il2CppClass<UnityEngine.EventSystems.BaseInputModule>)+128]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rdx_v4 (Il2CppClass<UnityEngine.InputSystem.UI.InputSystemUIInputModule>)+128]");
				if (num3 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ r8_v3 (Il2CppClass<UnityEngine.EventSystems.BaseInputModule>)+A8]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rax_v12+FFFFFFF8+v85 @ rax_v11*8]");
					if (0 == (nint)typeof(InputSystemUIInputModule))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rbx_v5 (UnityEngine.EventSystems.BaseInputModule)+88]");
						if ((UnityEngine.Object)0 != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rbx_v5 (UnityEngine.EventSystems.BaseInputModule)+88]");
							if ((nint)0 != 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rbx_v5 (UnityEngine.EventSystems.BaseInputModule)+88]");
								InputAction action = ((InputActionReference)0).action;
								if (action != null)
								{
									return action.IsPressed();
								}
							}
							goto IL_01bb;
						}
					}
				}
			}
		}
		return false;
		IL_01bb:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void StartHold()
	{
		//IL_017a: Expected I, but got Obj
		//IL_018a: Expected Obj, but got I
		//IL_0064: Expected I, but got Obj
		//IL_00ff: Expected VT, but got Obj
		//IL_009c: Expected Obj, but got I
		//IL_00a5: Expected Obj, but got I4
		//IL_0123: Expected Obj, but got I
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected Obj, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		isHolding = true;
		ResetHoldFillNow();
		RectTransform target = HoldFillRect;
		nint num = (nint)typeof(Vector2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rcx_v4 (Il2CppClass<UnityEngine.Vector2>)+98]");
		object obj = 0;
		Vector2 endValue = default;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTweenModuleUI.DOAnchorMax(target, endValue, holdDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		TweenCallback tweenCallback = Purchase;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		Tween tween = default;
		holdTween = tween;
		IAudioService audioService = this.audioService;
		nint num2 = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r9_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00dc;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r9_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r8_v9+v117 @ rax_v20*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj3++;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r9_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj5 < 0)
			{
				continue;
			}
			goto IL_00dc;
		}
		object obj6 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r8_v9+8+v173 @ rcx_v18*8]");
		object obj7 = (nint)0 + (nint)8;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num2;
		goto IL_00eb;
		IL_00dc:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00eb;
		IL_00eb:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v170 @ rax_v12] (should have been resolved before IL gen)");
		object obj11 = default;
		holdSound = (SoundHandle)obj11;
	}

	private unsafe void CancelHold()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected VT, but got Unknown
		//IL_004f: Expected Ref, but got VT
		bool flag = !isHolding;
		isHeldBySubmit = false;
		if (!flag)
		{
			isHolding = false;
			SoundHandle soundHandle = (SoundHandle)(this + 120);
			((SoundHandle*)soundHandle)->Stop(holdSoundFadeDuration);
			if (holdTween != null)
			{
				TweenExtensions.Kill(holdTween);
			}
			RectTransform target = HoldFillRect;
			RectTransform rectTransform = HoldFillRect;
			Vector2 anchorMax = rectTransform.anchorMax;
			object obj = default;
			float duration = (float)obj * sinkDuration;
			Vector2 endValue = default;
			TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTweenModuleUI.DOAnchorMax(target, endValue, duration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			Tween tween = default;
			holdTween = tween;
		}
	}

	private unsafe void Purchase()
	{
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected VT, but got Unknown
		//IL_02ba: Expected Ref, but got VT
		//IL_008b: Expected I, but got Obj
		//IL_00c3: Expected Obj, but got I
		//IL_00cc: Expected Obj, but got I4
		//IL_0133: Expected I, but got Obj
		//IL_020b: Expected Obj, but got I
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected Obj, but got Unknown
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Expected Obj, but got Unknown
		//IL_016b: Expected Obj, but got I
		//IL_0174: Expected Obj, but got I4
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		//IL_025c: Expected Obj, but got I
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Expected Obj, but got Unknown
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected Obj, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected Obj, but got Unknown
		SoundHandle soundHandle = (SoundHandle)(this + 120);
		isHolding = false;
		((SoundHandle*)soundHandle)->Stop(holdSoundFadeDuration);
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(holdFill, 0f, fadeOutDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		TweenCallback tweenCallback = ResetHoldFillNow;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		Tween tween = default;
		holdTween = tween;
		UpgradeNodeView upgradeNodeView = Node;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
		object obj = default;
		if (obj != null)
		{
			IUpgradesService upgradesService = this.upgradesService;
			UpgradeNodeView upgradeNodeView2 = Node;
			nint num = (nint)upgradesService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ r10_v3 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0103;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ r10_v3 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+90]");
			object obj2 = 0;
			object obj3 = 0;
			while (true)
			{
				object obj4 = obj3 + obj3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v278 @ r8_v19+v281 @ rax_v38*8]");
				if (0 == (nint)typeof(IUpgradesService))
				{
					break;
				}
				obj3++;
				object obj5 = obj3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ r10_v3 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+126]");
				if ((nint)obj5 < 0)
				{
					continue;
				}
				goto IL_0103;
			}
			object obj6 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v278 @ r8_v19+8+v339 @ rcx_v29*8]");
			object obj7 = (nint)0 + (nint)6;
			object obj8 = obj7 + 19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_0112;
		}
		Refuse();
		return;
		IL_01ab:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01ba;
		IL_01ba:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v427 @ rax_v18] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		return;
		IL_0103:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0112;
		IL_0112:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v336 @ rax_v16] (should have been resolved before IL gen)");
		IAudioService audioService = this.audioService;
		nint num2 = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v357 @ r9_v8 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_01ab;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v357 @ r9_v8 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj11 = 0;
		object obj12 = 0;
		while (true)
		{
			object obj13 = obj12 + obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v371 @ r8_v16+v376 @ rax_v27*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj12++;
			object obj14 = obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v357 @ r9_v8 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj14 < 0)
			{
				continue;
			}
			goto IL_01ab;
		}
		object obj15 = obj12 + obj12;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v371 @ r8_v16+8+v430 @ rcx_v24*8]");
		object obj16 = (nint)0 + (nint)8;
		object obj17 = obj16 + 19;
		object obj18 = obj17 << 4;
		object obj19 = obj18 + num2;
		goto IL_01ba;
	}

	private void Refuse()
	{
		//IL_00ac: Expected I, but got Obj
		//IL_00e4: Expected Obj, but got I
		//IL_017b: Expected Obj, but got I
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected Obj, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected Obj, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		UpgradeNodeView upgradeNodeView = Node;
		if (upgradeNodeView.motion != null)
		{
			TweenExtensions.Complete(upgradeNodeView.motion);
			upgradeNodeView.motion = null;
		}
		RectTransform rectTransform = upgradeNodeView.RectTransform;
		Vector2 punch = default;
		float elasticity = default;
		bool snapping = default;
		Tweener tweener = DOTweenModuleUI.DOPunchAnchorPos(rectTransform, punch, 0.3f, 14, elasticity, snapping);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Tween motion = default;
		upgradeNodeView.motion = motion;
		IAudioService audioService = this.audioService;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r9_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0120;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r9_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		Tween tween = null;
		while (true)
		{
			object obj2 = (object)tween + (object)tween;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r8_v9+v244 @ rax_v19*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			tween = (Tween)(tween + 1);
			Tween tween2 = tween;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r9_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)tween2 < 0)
			{
				continue;
			}
			goto IL_0120;
		}
		object obj3 = (object)tween + (object)tween;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r8_v9+8+v298 @ rcx_v16*8]");
		object obj4 = (nint)0 + (nint)8;
		object obj5 = obj4 + 19;
		object obj6 = obj5 << 4;
		object obj7 = obj6 + num;
		goto IL_012f;
		IL_012f:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v295 @ rax_v10] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		return;
		IL_0120:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_012f;
	}

	private void ResetHoldFillNow()
	{
		if (holdTween != null)
		{
			TweenExtensions.Kill(holdTween);
		}
		holdTween = null;
		RectTransform rectTransform = HoldFillRect;
		Vector2 anchorMax = default;
		rectTransform.anchorMax = anchorMax;
		holdFill.alpha = 1f;
	}
}
