using System;
using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Services.TimeService;

public class TimeService : ITimeService, IService, IInjectable
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static TweenCallback<float> _003C_003E9__8_0;

		public static TweenCallback<float> _003C_003E9__11_0;

		public static TweenCallback<float> _003C_003E9__11_1;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.Services.TimeService.TimeService+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal void _003CPauseTime_003Eb__8_0(float t)
		{
			Time.timeScale = t;
		}

		internal void _003CSetTime_003Eb__11_0(float t)
		{
			Time.timeScale = t;
		}

		internal void _003CSetTime_003Eb__11_1(float t)
		{
			Time.timeScale = t;
		}
	}

	private const string TweenId = "TimeService";

	private float NormalSpeed__BackingField = 1f;

	public bool IsPaused
	{
		get
		{
			//IL_0012: Invalid comparison between I4 and F4
			float timeScale = Time.timeScale;
			bool flag = 0f < timeScale;
			return !flag;
		}
	}

	public float NormalSpeed
	{
		get
		{
			return NormalSpeed__BackingField;
		}
		private set
		{
			NormalSpeed__BackingField = value;
		}
	}

	public void PauseTime()
	{
		Time.timeScale = 0f;
	}

	public void PauseTime(float duration)
	{
		//IL_0026: Expected I, but got Obj
		//IL_0093: Expected Obj, but got I
		//IL_00a3: Expected Obj, but got I
		//IL_0052: Expected I, but got Obj
		//IL_0062: Expected Obj, but got I
		float timeScale = Time.timeScale;
		int num = DOTween.Kill("TimeService");
		nint num2 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ rcx_v6 (Il2CppClass<GameScripts.Services.TimeService.TimeService+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rax_v5+8]");
		TweenCallback<float> onVirtualUpdate = (TweenCallback<float>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rax_v5+8]");
		if ((nint)0 == 0)
		{
			TweenCallback<float> tweenCallback = (float t) =>
			{
				Time.timeScale = t;
			};
			nint num3 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v12 (Il2CppClass<GameScripts.Services.TimeService.TimeService+<>c>)+98]");
			object obj = 0;
			onVirtualUpdate = tweenCallback;
		}
		Tweener tweener = DOVirtual.Float(timeScale, 0f, duration, onVirtualUpdate);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
	}

	public void PlayNormalTime()
	{
		int num = DOTween.Kill("TimeService");
		Time.timeScale = NormalSpeed__BackingField;
	}

	public void SetTime(float timeScale)
	{
		int num = DOTween.Kill("TimeService");
		Time.timeScale = timeScale;
	}

	public void SetTime(float timeScale, float duration)
	{
		//IL_0056: Expected I, but got Obj
		//IL_01d9: Expected Obj, but got I
		//IL_01e9: Expected Obj, but got I
		//IL_00f1: Expected I, but got Obj
		//IL_0101: Expected Obj, but got I
		//IL_0111: Expected Obj, but got I
		//IL_0082: Expected I, but got Obj
		//IL_0092: Expected Obj, but got I
		//IL_0160: Expected I, but got Obj
		//IL_0170: Expected Obj, but got I
		int num = DOTween.Kill("TimeService");
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		float timeScale2 = Time.timeScale;
		nint num2 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v8 (Il2CppClass<GameScripts.Services.TimeService.TimeService+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rcx_v9+10]");
		TweenCallback<float> onVirtualUpdate = (TweenCallback<float>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rcx_v9+10]");
		if ((nint)0 == 0)
		{
			TweenCallback<float> tweenCallback = (float timeScale3) =>
			{
				Time.timeScale = timeScale3;
			};
			nint num3 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rax_v23 (Il2CppClass<GameScripts.Services.TimeService.TimeService+<>c>)+98]");
			object obj = 0;
			onVirtualUpdate = tweenCallback;
		}
		float duration2 = duration * 0.5f;
		Tweener t = DOVirtual.Float(timeScale2, timeScale, duration2, onVirtualUpdate);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		nint num4 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rax_v12 (Il2CppClass<GameScripts.Services.TimeService.TimeService+<>c>)+98]");
		object CS_0024_003C_003E8__locals1 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ rcx_v12+18]");
		TweenCallback<float> onVirtualUpdate2 = (TweenCallback<float>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ rcx_v12+18]");
		if ((nint)0 == 0)
		{
			TweenCallback<float> tweenCallback2 = (float timeScale3) =>
			{
				Time.timeScale = timeScale3;
			};
			nint num5 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v199 @ rax_v18 (Il2CppClass<GameScripts.Services.TimeService.TimeService+<>c>)+98]");
			object obj2 = 0;
			onVirtualUpdate2 = tweenCallback2;
		}
		float duration3 = duration * 0.5f;
		Tweener t2 = DOVirtual.Float(timeScale, NormalSpeed__BackingField, duration3, onVirtualUpdate2);
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t2);
	}

	public void SetNormalSpeed(float speed)
	{
		//IL_0048: Invalid comparison between I4 and F4
		NormalSpeed__BackingField = speed;
		float timeScale = Time.timeScale;
		if (0f < timeScale)
		{
			int num = DOTween.Kill("TimeService");
			Time.timeScale = speed;
		}
	}
}
