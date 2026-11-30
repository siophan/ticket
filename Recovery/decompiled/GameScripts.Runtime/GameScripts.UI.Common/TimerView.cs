using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.VibrationsService;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Common;

public sealed class TimerView : MonoBehaviour, IInjectable
{
	private TMP_Text text;

	private int tickingSeconds = 5;

	private IAudioService audioService;

	private IVibrationsService vibrationsService;

	private Func<float> secondsRemaining;

	private int displayedSeconds = -1;

	private void Construct(IAudioService audioService, IVibrationsService vibrationsService)
	{
		this.audioService = audioService;
		this.vibrationsService = vibrationsService;
	}

	public void Initialize(Func<float> remaining)
	{
		//IL_0036: Expected I4, but got I8
		Func<float> func = default;
		if (func != null)
		{
			secondsRemaining = func;
			displayedSeconds = -1;
			Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 35 Invalid \"Jump target not found in method: 0x180642A90\"");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
		ArgumentNullException ex = new ArgumentNullException("remaining");
		ex._002Ector("remaining");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
		throw ex;
	}

	public void Clear()
	{
		//IL_0016: Expected I4, but got I8
		secondsRemaining = null;
		displayedSeconds = -1;
	}

	private void Update()
	{
		if (secondsRemaining != null)
		{
			Refresh();
		}
	}

	private void OnDisable()
	{
		//IL_0016: Expected I4, but got I8
		secondsRemaining = null;
		displayedSeconds = -1;
	}

	private void Refresh()
	{
		//IL_0044: Invalid comparison between F8 and I4
		//IL_0053: Expected F8, but got I4
		//IL_024b: Invalid comparison between F8 and I4
		//IL_0153: Expected I4, but got F8
		//IL_02b9: Expected Obj, but got F8
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected Obj, but got Unknown
		//IL_007d: Invalid comparison between F8 and I4
		//IL_0209: Expected I4, but got Obj
		//IL_018f: Invalid comparison between F8 and I4
		//IL_00a2: Invalid comparison between F8 and I4
		//IL_0223: Expected I, but got Obj
		//IL_01ca: Expected I4, but got Obj
		//IL_01d7: Expected I4, but got Obj
		//IL_01af: Expected I4, but got Obj
		//IL_00c8: Invalid comparison between F8 and I4
		//IL_0123: Expected I, but got Obj
		Func<float> func = secondsRemaining;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rcx_v1 (System.Func`1<System.Single>)+28]");
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v8 @ rcx_v1 (System.Func`1<System.Single>)+18] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
		double a = default;
		double num2 = Math.Ceiling(a);
		bool flag = num2 < 0.0;
		double num3 = 0.0;
		if (!flag)
		{
			num3 = num2;
		}
		if (num3 == (double)displayedSeconds)
		{
			return;
		}
		bool flag2 = displayedSeconds < 0;
		float num4 = (float)num2;
		if (!flag2)
		{
			bool flag3 = num3 > (double)displayedSeconds;
			num4 = (float)num2;
			if (!flag3)
			{
				bool flag4 = num3 == 0.0;
				num4 = (float)num2;
				if (!flag4)
				{
					bool flag5 = num3 > (double)tickingSeconds;
					num4 = (float)num2;
					if (!flag5)
					{
						IAudioService audioService = this.audioService;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015690");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
						num4 = 1f;
						num = (nint)typeof(IVibrationsService);
					}
				}
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392948F]");
		bool flag6 = (nint)0 == 0;
		TMP_Text tMP_Text = this.text;
		displayedSeconds = (int)num3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392948F]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul edi\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul edi\"");
		double num5 = (double)num + num3;
		object obj = num5 >> 5;
		object obj2 = obj >> 31;
		object obj3 = obj + obj2;
		object obj4 = obj3 * 60;
		double num6 = num3 - (double)obj4;
		object arg3;
		string format;
		string text;
		if (!flag6)
		{
			if (num6 != 0.0)
			{
				object obj5 = default;
				object arg = (int)obj5;
				object obj6 = default;
				object arg2 = (int)obj6;
				text = $"{arg}m {arg2}s";
				IAudioService audioService = null;
				goto IL_021b;
			}
			object obj7 = default;
			arg3 = (int)obj7;
			format = "{0}m";
		}
		else
		{
			object obj8 = default;
			arg3 = (int)obj8;
			format = "{0}s";
		}
		text = string.Format(format, arg3);
		goto IL_021b;
		IL_021b:
		nint num7 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v422 @ r8_v9 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
	}

	private void TryTick(int seconds)
	{
		if (displayedSeconds >= 0 && seconds <= displayedSeconds && seconds != 0 && seconds <= tickingSeconds)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015690");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private static string FormatSeconds(int totalSeconds)
	{
		//IL_0119: Expected Obj, but got I
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected Obj, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected Obj, but got Unknown
		//IL_00d6: Expected I4, but got Obj
		//IL_009c: Expected I4, but got Obj
		//IL_00a9: Expected I4, but got Obj
		//IL_0073: Expected I4, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392948F]");
		bool flag = (nint)0 == 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392948F]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul edi\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul edi\"");
		nint num = default;
		object obj = num + totalSeconds;
		object obj2 = obj >> 5;
		object obj3 = obj2 >> 31;
		object obj4 = obj2 + obj3;
		object obj5 = obj4 * 60;
		object obj6 = totalSeconds - obj5;
		object obj7 = default;
		if (!flag)
		{
			if (obj6 == null)
			{
				object arg = (int)obj7;
				return $"{arg}m";
			}
			object arg2 = (int)obj7;
			object obj8 = default;
			object arg3 = (int)obj8;
			return $"{arg2}m {arg3}s";
		}
		object arg4 = (int)obj7;
		return $"{arg4}s";
	}

	public TimerView()
	{
		//IL_001a: Expected I4, but got I8
	}
}
