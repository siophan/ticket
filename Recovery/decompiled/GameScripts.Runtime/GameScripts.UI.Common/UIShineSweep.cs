using System;
using Coffee.UIExtensions;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using UnityEngine;

namespace GameScripts.UI.Common;

public class UIShineSweep : MonoBehaviour, IInjectable
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static DOGetter<float> _003C_003E9__15_0;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.UI.Common.UIShineSweep+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal float _003CStartSweeping_003Eb__15_0()
		{
			//IL_0006: Expected F4, but got I4
			return 0f;
		}
	}

	private UIShiny[] layers = new UIShiny[0];

	private float width = 0.22f;

	private float softness = 0.9f;

	private float brightness = 0.85f;

	private float gloss = 1f;

	private float angle = 120f;

	private float sweepDuration = 1.4f;

	private float restDuration = 1.6f;

	private Ease ease = Ease.InOutSine;

	private Sequence sweeps;

	public bool IsSweeping
	{
		get
		{
			bool flag = (nint)sweeps < 0;
			bool flag2 = sweeps == null;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
	}

	private void Construct()
	{
		enabled = true;
	}

	private void OnEnable()
	{
		StartSweeping();
	}

	private void OnDisable()
	{
		StopSweeping();
	}

	public void StartSweeping()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_0045: Expected Obj, but got I
		//IL_0123: Expected I, but got Obj
		//IL_006b: Expected Obj, but got I
		//IL_0232: Expected Obj, but got I
		//IL_0242: Expected Obj, but got I
		//IL_0091: Expected Obj, but got I
		//IL_00a8: Expected Obj, but got I
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_014f: Expected I, but got Obj
		//IL_015f: Expected Obj, but got I
		StopSweeping();
		UIShiny[] array = layers;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		UIShiny[] array2 = layers;
		while ((nint)obj3 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r14_v4+v76 @ rax_v8 (Coffee.UIExtensions.UIShiny[])]");
			((Behaviour)0).enabled = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F6610");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r14_v4+v76 @ rax_v8 (Coffee.UIExtensions.UIShiny[])]");
			((UIShiny)0).softness = softness;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803FB720");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r14_v4+v76 @ rax_v8 (Coffee.UIExtensions.UIShiny[])]");
			((UIShiny)0).highlight = gloss;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r14_v4+v76 @ rax_v8 (Coffee.UIExtensions.UIShiny[])]");
			((UIShiny)0).rotation = angle;
			array2 = layers;
			obj2++;
			obj += 8;
			obj3 = obj2;
			array = layers;
		}
		Sequence s = DOTween.Sequence();
		Sequence s2 = TweenSettingsExtensions.AppendInterval(s, restDuration);
		nint num = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v275 @ rax_v13 (Il2CppClass<GameScripts.UI.Common.UIShineSweep+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v278 @ rcx_v11+8]");
		DOGetter<float> getter = (DOGetter<float>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v278 @ rcx_v11+8]");
		if ((nint)0 == 0)
		{
			DOGetter<float> dOGetter = () =>
			{
				//IL_0006: Expected F4, but got I4
				return 0f;
			};
			nint num2 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ rax_v25 (Il2CppClass<GameScripts.UI.Common.UIShineSweep+<>c>)+98]");
			object obj4 = 0;
			getter = dOGetter;
		}
		DOSetter<float> setter = ApplyLocation;
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(getter, setter, 1f, sweepDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence sequence = TweenSettingsExtensions.Append(s2, t);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A4A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Sequence sequence2 = default;
		sweeps = sequence2;
	}

	public void StopSweeping()
	{
		//IL_0053: Expected Obj, but got I4
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		if (sweeps != null)
		{
			TweenExtensions.Kill(sweeps);
		}
		sweeps = null;
		UIShiny[] array = layers;
		object obj = 32;
		Sequence sequence = null;
		UIShiny[] array2 = layers;
		Sequence sequence2 = null;
		while ((nint)sequence2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F6340");
			sequence = (Sequence)(sequence + 1);
			obj += 8;
			sequence2 = sequence;
			array = layers;
		}
	}

	private void PrepareLayers()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_004f: Expected Obj, but got I
		//IL_0075: Expected Obj, but got I
		//IL_009b: Expected Obj, but got I
		//IL_00b2: Expected Obj, but got I
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		UIShiny[] array = layers;
		object obj = 32;
		UIShiny[] array2 = layers;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r14_v4+v45 @ rax_v6 (Coffee.UIExtensions.UIShiny[])]");
			((Behaviour)0).enabled = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F6610");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r14_v4+v45 @ rax_v6 (Coffee.UIExtensions.UIShiny[])]");
			((UIShiny)0).softness = softness;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803FB720");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r14_v4+v45 @ rax_v6 (Coffee.UIExtensions.UIShiny[])]");
			((UIShiny)0).highlight = gloss;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r14_v4+v45 @ rax_v6 (Coffee.UIExtensions.UIShiny[])]");
			((UIShiny)0).rotation = angle;
			array2 = layers;
			obj3++;
			obj += 8;
			array = layers;
			obj2 = obj3;
		}
	}

	private void ApplyLocation(float location)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		UIShiny[] array = layers;
		object obj = 32;
		UIShiny[] array2 = layers;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F6340");
			obj3++;
			obj += 8;
			obj2 = obj3;
			array = layers;
		}
	}
}
