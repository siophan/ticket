using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.UIService;
using GameScripts.Tools;
using GameScripts.UI.Common;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerScratchToolSwap : MonoBehaviour, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public PlayerScratchToolSwap _003C_003E4__this;

		public ScratchTool oldTool;

		public ScratchTool newTool;

		internal void _003CPlayInHand_003Eb__0()
		{
			_003C_003E4__this.RaiseFromPocket(oldTool);
		}

		internal void _003CPlayInHand_003Eb__1()
		{
			//IL_0033: Expected I, but got Obj
			//IL_006b: Expected Obj, but got I
			//IL_0074: Expected Obj, but got I4
			//IL_00e8: Expected Obj, but got I
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Expected Obj, but got Unknown
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Expected Obj, but got Unknown
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected Obj, but got Unknown
			PlayerScratchToolSwap playerScratchToolSwap = _003C_003E4__this;
			IAudioService audioService = playerScratchToolSwap.audioService;
			Transform transform = oldTool.transform;
			nint num = (nint)audioService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00ab;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ r8_v5+v146 @ rax_v13*8]");
				if (0 == (nint)typeof(IAudioService))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_00ab;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ r8_v5+8+v204 @ rcx_v11*8]");
			object obj6 = (nint)0 + (nint)9;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_00ba;
			IL_00ab:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00ba;
			IL_00ba:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v201 @ rax_v6] (should have been resolved before IL gen)");
		}

		internal void _003CPlayInHand_003Eb__2()
		{
			_003C_003E4__this.RaiseFromPocket(newTool);
		}

		internal void _003CPlayInHand_003Eb__3()
		{
			PlayerScratchToolSwap playerScratchToolSwap = _003C_003E4__this;
			playerScratchToolSwap.motion = null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public InteractionPromptView caption;

		public string firstLine;

		public string secondLine;

		internal void _003CShowLines_003Eb__0()
		{
			if (!string.IsNullOrEmpty(firstLine))
			{
				caption.ShowCaption(firstLine);
			}
		}

		internal void _003CShowLines_003Eb__1()
		{
			if (!string.IsNullOrEmpty(secondLine))
			{
				caption.ShowCaption(secondLine);
			}
		}
	}

	private Transform handPoint;

	private Transform pocketPoint;

	private IUIService uiService;

	private IAudioService audioService;

	private ScratchToolsConfig config;

	private Sequence motion;

	private Sequence lines;

	private ScratchTool pocketedTool;

	private Action<ScratchTool> releasePocketedTool;

	private ScratchTool raisedTool;

	private void Construct(IUIService uiService, IAudioService audioService, IConfigsProvider configsProvider)
	{
		this.uiService = uiService;
		this.audioService = audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		ScratchToolsConfig scratchToolsConfig = default;
		config = scratchToolsConfig;
	}

	private void OnDestroy()
	{
		//IL_010f: Expected Obj, but got I
		if (motion != null)
		{
			TweenExtensions.Kill(motion);
		}
		if (releasePocketedTool != null)
		{
			Action<ScratchTool> action = releasePocketedTool;
			releasePocketedTool = null;
			pocketedTool = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v63 @ rdi_v2 (System.Action`1<GameScripts.Tools.ScratchTool>)+18] (should have been resolved before IL gen)");
		}
		if (lines != null && TweenExtensions.IsActive(lines))
		{
			TweenExtensions.Kill(lines);
			bool flag = uiService == null;
			UnityEngine.Object obj = null;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				UnityEngine.Object obj2 = default;
				obj = obj2;
			}
			if ((bool)obj)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rbp_v4 (UnityEngine.Object)+80]");
				((InteractionPromptView)0).HideNow();
			}
		}
	}

	public void PlayInHand(ScratchTool oldTool, ScratchTool newTool, string pocketLine, string gainLine, Action<ScratchTool> releaseOldTool)
	{
		//IL_02fb: Expected F4, but got Obj
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals16 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.oldTool = oldTool;
		CS_0024_003C_003E8__locals16.newTool = newTool;
		CutShort();
		pocketedTool = CS_0024_003C_003E8__locals16.oldTool;
		Action<ScratchTool> action = default;
		releasePocketedTool = action;
		raisedTool = CS_0024_003C_003E8__locals16.newTool;
		Sequence s = DOTween.Sequence();
		TweenCallback callback = () =>
		{
			CS_0024_003C_003E8__locals16._003C_003E4__this.RaiseFromPocket(CS_0024_003C_003E8__locals16.oldTool);
		};
		Sequence s2 = TweenSettingsExtensions.AppendCallback(s, callback);
		Tween t = MoveTo(CS_0024_003C_003E8__locals16.oldTool, handPoint, Ease.OutBack);
		Sequence s3 = TweenSettingsExtensions.Append(s2, t);
		ScratchToolsConfig scratchToolsConfig = config;
		Sequence s4 = TweenSettingsExtensions.AppendInterval(s3, scratchToolsConfig.OldToolShowDuration__BackingField);
		TweenCallback callback2 = () =>
		{
			//IL_0033: Expected I, but got Obj
			//IL_006b: Expected Obj, but got I
			//IL_0074: Expected Obj, but got I4
			//IL_00e8: Expected Obj, but got I
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Expected Obj, but got Unknown
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Expected Obj, but got Unknown
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected Obj, but got Unknown
			PlayerScratchToolSwap playerScratchToolSwap = CS_0024_003C_003E8__locals16._003C_003E4__this;
			IAudioService audioService = playerScratchToolSwap.audioService;
			Transform transform = CS_0024_003C_003E8__locals16.oldTool.transform;
			nint num = (nint)audioService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00ab;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ r8_v5+v146 @ rax_v13*8]");
				if (0 == (nint)typeof(IAudioService))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_00ab;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ r8_v5+8+v204 @ rcx_v11*8]");
			object obj6 = (nint)0 + (nint)9;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_00ba;
			IL_00ab:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00ba;
			IL_00ba:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v201 @ rax_v6] (should have been resolved before IL gen)");
		};
		Sequence s5 = TweenSettingsExtensions.AppendCallback(s4, callback2);
		Tween t2 = MoveTo(CS_0024_003C_003E8__locals16.oldTool, pocketPoint, Ease.InBack);
		Sequence s6 = TweenSettingsExtensions.Append(s5, t2);
		TweenCallback callback3 = ReleasePocketedTool;
		Sequence s7 = TweenSettingsExtensions.AppendCallback(s6, callback3);
		TweenCallback callback4 = () =>
		{
			CS_0024_003C_003E8__locals16._003C_003E4__this.RaiseFromPocket(CS_0024_003C_003E8__locals16.newTool);
		};
		Sequence s8 = TweenSettingsExtensions.AppendCallback(s7, callback4);
		Tween t3 = MoveTo(CS_0024_003C_003E8__locals16.newTool, handPoint, Ease.OutBack);
		Sequence s9 = TweenSettingsExtensions.Append(s8, t3);
		ScratchToolsConfig scratchToolsConfig2 = config;
		Sequence s10 = TweenSettingsExtensions.AppendInterval(s9, scratchToolsConfig2.NewToolShowDuration__BackingField);
		Tween t4 = MoveTo(CS_0024_003C_003E8__locals16.newTool, pocketPoint, Ease.InBack);
		Sequence s11 = TweenSettingsExtensions.Append(s10, t4);
		TweenCallback callback5 = PutRaisedToolAway;
		Sequence sequence = TweenSettingsExtensions.AppendCallback(s11, callback5);
		TweenCallback tweenCallback = () =>
		{
			PlayerScratchToolSwap playerScratchToolSwap = CS_0024_003C_003E8__locals16._003C_003E4__this;
			playerScratchToolSwap.motion = null;
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696D0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		motion = sequence2;
		ScratchToolsConfig scratchToolsConfig3 = config;
		float firstDelay = scratchToolsConfig3.SwapMoveDuration__BackingField + scratchToolsConfig3.OldToolShowDuration__BackingField;
		string secondLine = default;
		float hideDelay = default;
		ShowLines(pocketLine, firstDelay, secondLine, (float)gainLine, hideDelay);
	}

	public unsafe void PlayOffFoil(ScratchTool oldTool, string pocketLine, string gainLine, Action<ScratchTool> releaseOldTool)
	{
		//IL_0076: Expected VT, but got Ref
		//IL_00e4: Expected VT, but got Ref
		CutShort();
		pocketedTool = oldTool;
		Action<ScratchTool> action = default;
		releasePocketedTool = action;
		oldTool.StopScratching();
		oldTool.ShowInHand();
		Transform transform = oldTool.transform;
		Transform parent = transform.parent;
		Vector3 position = pocketPoint.position;
		Vector3 position2 = handPoint.position;
		float num = default;
		Vector3 vector = parent.InverseTransformVector((Vector3)(&num));
		Transform transform2 = oldTool.transform;
		Vector3 localPosition = transform2.localPosition;
		Sequence s = DOTween.Sequence();
		Transform target = oldTool.transform;
		ScratchToolsConfig scratchToolsConfig = config;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOLocalMove(target, (Vector3)(&num), scratchToolsConfig.SwapMoveDuration__BackingField);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence s2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback callback = ReleasePocketedTool;
		Sequence sequence = TweenSettingsExtensions.AppendCallback(s2, callback);
		TweenCallback tweenCallback = () =>
		{
			motion = null;
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696D0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		motion = sequence2;
		float secondDelay = default;
		float hideDelay = default;
		ShowLines(pocketLine, 0f, gainLine, secondDelay, hideDelay);
	}

	public void CutShort()
	{
		if (motion != null)
		{
			TweenExtensions.Kill(motion);
		}
		if ((bool)pocketedTool)
		{
			pocketedTool.HideFromHand();
		}
		if (releasePocketedTool != null)
		{
			Action<ScratchTool> action = releasePocketedTool;
			releasePocketedTool = null;
			pocketedTool = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v113 @ rdi_v2 (System.Action`1<GameScripts.Tools.ScratchTool>)+18] (should have been resolved before IL gen)");
		}
		raisedTool = null;
	}

	private unsafe void RaiseFromPocket(ScratchTool tool)
	{
		//IL_0028: Expected VT, but got Ref
		//IL_0028: Expected VT, but got Ref
		//IL_005a: Expected I, but got Obj
		//IL_0092: Expected Obj, but got I
		//IL_009b: Expected Obj, but got I4
		//IL_010f: Expected Obj, but got I
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected Obj, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		GetPose(tool, pocketPoint, out var _, out var rotation);
		Transform transform = tool.transform;
		object obj = default;
		transform.SetLocalPositionAndRotation((Vector3)(&rotation), (Quaternion)(&obj));
		tool.ShowInHand();
		IAudioService audioService = this.audioService;
		Transform transform2 = tool.transform;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ r9_v4 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00d2;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ r9_v4 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ r8_v8+v193 @ rax_v17*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj3++;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ r9_v4 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj5 < 0)
			{
				continue;
			}
			goto IL_00d2;
		}
		object obj6 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ r8_v8+8+v248 @ rcx_v14*8]");
		object obj7 = (nint)0 + (nint)9;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num;
		goto IL_00e1;
		IL_00d2:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00e1;
		IL_00e1:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v245 @ rax_v10] (should have been resolved before IL gen)");
	}

	private unsafe Tween MoveTo(ScratchTool tool, Transform point, Ease ease)
	{
		//IL_0083: Expected VT, but got Ref
		GetPose(tool, point, out var _, out var rotation);
		if ((object)tool != null)
		{
			Transform target = tool.transform;
			ScratchToolsConfig scratchToolsConfig = config;
			if ((object)config != null)
			{
				TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOLocalMove(target, (Vector3)(&rotation), scratchToolsConfig.SwapMoveDuration__BackingField);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				Tween result = default;
				return result;
			}
		}
		return (Tween)(object)new NullReferenceException();
	}

	private unsafe static void GetPose(ScratchTool tool, Transform point, out Vector3 position, out Quaternion rotation)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Ref, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected VT, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected VT, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected VT, but got Unknown
		//IL_0184: Expected Ref, but got F4
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Ref, but got Unknown
		object obj2 = default;
		object obj = obj2 - 87;
		Quaternion rotation2 = point.rotation;
		Quaternion localRotation = tool.handGrip.localRotation;
		ref Quaternion rotation3 = ref *(Quaternion*)(obj - 81);
		_ = localRotation.x;
		Quaternion quaternion = Quaternion.Internal_Inverse(ref rotation3);
		Vector3 position2 = point.position;
		Vector3 localPosition = tool.handGrip.localPosition;
		_ = localPosition.x;
		_ = localPosition.z;
		Vector3 vector = (Vector3)(obj - 97);
		Quaternion quaternion2 = (Quaternion)(obj - 65);
		Vector3 vector2 = quaternion2 * vector;
		_ = position2.x;
		float num = position2.z - vector2.z;
		_ = vector2.x;
		Transform transform = tool.transform;
		Transform parent = transform.parent;
		Vector3 position3 = (Vector3)(obj - 97);
		Vector3 vector3 = parent.InverseTransformPoint(position3);
		ref Vector3 reference = ref *(Vector3*)vector3.x;
		_ = vector3.z;
		Quaternion rotation4 = parent.rotation;
		ref Quaternion rotation5 = ref *(Quaternion*)(obj - 65);
		_ = rotation4.x;
		Quaternion quaternion3 = Quaternion.Internal_Inverse(ref rotation5);
		object obj3 = default;
		ref Quaternion reference2 = ref *(Quaternion*)obj3;
	}

	private void PutRaisedToolAway()
	{
		if ((bool)raisedTool)
		{
			raisedTool.HideFromHand();
		}
		raisedTool = null;
	}

	private void ReleasePocketedTool()
	{
		if (releasePocketedTool != null)
		{
			Action<ScratchTool> action = releasePocketedTool;
			releasePocketedTool = null;
			pocketedTool = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v18 @ rdi_v2 (System.Action`1<GameScripts.Tools.ScratchTool>)+18] (should have been resolved before IL gen)");
		}
	}

	private void ShowLines(string firstLine, float firstDelay, string secondLine, float secondDelay, float hideDelay)
	{
		//IL_007c: Expected Obj, but got I
		_003C_003Ec__DisplayClass20_0 CS_0024_003C_003E8__locals10 = new _003C_003Ec__DisplayClass20_0();
		CS_0024_003C_003E8__locals10.firstLine = firstLine;
		CS_0024_003C_003E8__locals10.secondLine = secondLine;
		if (lines != null)
		{
			TweenExtensions.Kill(lines);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rax_v9+80]");
		CS_0024_003C_003E8__locals10.caption = (InteractionPromptView)0;
		Sequence s = DOTween.Sequence();
		Sequence s2 = TweenSettingsExtensions.AppendInterval(s, firstDelay);
		TweenCallback callback = () =>
		{
			if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals10.firstLine))
			{
				CS_0024_003C_003E8__locals10.caption.ShowCaption(CS_0024_003C_003E8__locals10.firstLine);
			}
		};
		Sequence s3 = TweenSettingsExtensions.AppendCallback(s2, callback);
		float interval = default;
		Sequence s4 = TweenSettingsExtensions.AppendInterval(s3, interval);
		TweenCallback callback2 = () =>
		{
			if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals10.secondLine))
			{
				CS_0024_003C_003E8__locals10.caption.ShowCaption(CS_0024_003C_003E8__locals10.secondLine);
			}
		};
		Sequence s5 = TweenSettingsExtensions.AppendCallback(s4, callback2);
		float interval2 = default;
		Sequence s6 = TweenSettingsExtensions.AppendInterval(s5, interval2);
		TweenCallback callback3 = CS_0024_003C_003E8__locals10.caption.Hide;
		Sequence sequence = TweenSettingsExtensions.AppendCallback(s6, callback3);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		lines = sequence2;
	}

	private static void ShowLine(InteractionPromptView caption, string line)
	{
		if (!string.IsNullOrEmpty(line))
		{
			caption.ShowCaption(line);
		}
	}

	private void _003CPlayOffFoil_003Eb__13_0()
	{
		motion = null;
	}
}
