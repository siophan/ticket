using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.Tickets;

public class SymbolStreakFeedback : MonoBehaviour, IInjectable
{
	private ICameraService cameraService;

	private SymbolStreaksConfig streaksConfig;

	private TicketTiersConfig tiersConfig;

	private new TicketPrint print;

	private Ticket ticket;

	private TicketTierId lastFoundSymbol;

	private int streakLength;

	private int lastCueFrame = -1;

	private Ticket Ticket
	{
		get
		{
			if ((bool)ticket)
			{
				return ticket;
			}
			return ticket = GetComponentInParent<Ticket>();
		}
	}

	private void Construct(ICameraService cameraService, IConfigsProvider configsProvider)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_010c: Expected Obj, but got I
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.cameraService = cameraService;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r8_v5+v70 @ rcx_v13*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r8_v5+8+v123 @ rdx_v11*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rdi_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v5+8]");
		SymbolStreaksConfig config = ((IConfigsProvider)0).GetConfig<SymbolStreaksConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v140 @ rax_v6 (GameScripts.Tickets.SymbolStreaksConfig)+8] (should have been resolved before IL gen)");
		SymbolStreaksConfig symbolStreaksConfig = default;
		streaksConfig = symbolStreaksConfig;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		TicketTiersConfig ticketTiersConfig = default;
		tiersConfig = ticketTiersConfig;
	}

	private void Awake()
	{
		TicketPrint component = GetComponent<TicketPrint>();
		print = component;
	}

	private void OnEnable()
	{
		Action<TicketPrintSpot, int> value = FollowStreak;
		print.OnSymbolFound += value;
	}

	private void OnDisable()
	{
		Action<TicketPrintSpot, int> value = FollowStreak;
		print.OnSymbolFound -= value;
	}

	private void FollowStreak(TicketPrintSpot spot, int foundOfKind)
	{
		//IL_00da: Expected Obj, but got I4
		//IL_00e3: Expected Obj, but got I4
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected Obj, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		if (streakLength > 0 && spot.Symbol__BackingField == lastFoundSymbol)
		{
			int num = ++streakLength;
			lastFoundSymbol = spot.Symbol__BackingField;
			if (num < 2)
			{
				return;
			}
			TicketPrint ticketPrint = print;
			if (ticketPrint.foundSpots != null)
			{
				bool[] foundSpots = ticketPrint.foundSpots;
				object obj = 0;
				object obj2 = 0;
				while (true)
				{
					if ((nint)obj2 < foundSpots.Length)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ rdx_v9+20+v213 @ rax_v13 (System.Boolean[])]");
						if ((nint)0 == 0)
						{
							break;
						}
						obj2++;
						obj++;
						continue;
					}
					return;
				}
			}
			if (streaksConfig.Contains(spot.Symbol__BackingField))
			{
				SymbolStreaksConfig.SymbolStreakConfig config = streaksConfig.GetConfig(spot.Symbol__BackingField);
				PlayStreakCue(spot, config);
			}
		}
		else
		{
			streakLength = 1;
			lastFoundSymbol = spot.Symbol__BackingField;
		}
	}

	private void CountStreak(TicketTierId symbol)
	{
		if (streakLength > 0 && symbol == lastFoundSymbol)
		{
			int num = streakLength + 1;
			streakLength = num;
			lastFoundSymbol = symbol;
		}
		else
		{
			streakLength = 1;
			lastFoundSymbol = symbol;
		}
	}

	private unsafe void PlayStreakCue(TicketPrintSpot spot, SymbolStreaksConfig.SymbolStreakConfig streak)
	{
		//IL_0375: Expected VT, but got Ref
		//IL_00a7: Expected Obj, but got I4
		//IL_00be: Expected Obj, but got I4
		//IL_00dd: Expected I, but got Obj
		//IL_0100: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Expected Obj, but got I4
		//IL_01d6: Expected Obj, but got I
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected Obj, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_0253: Expected Obj, but got I4
		//IL_026a: Expected Obj, but got I4
		//IL_029f: Expected F4, but got I
		//IL_02c7: Invalid comparison between F4 and I
		//IL_028a: Expected Obj, but got I
		SymbolStreaksConfig symbolStreaksConfig = streaksConfig;
		TicketTiersConfig.TicketTierConfig config = tiersConfig.GetConfig(spot.Symbol__BackingField);
		float peak = ((streakLength < symbolStreaksConfig.LongStreakLength__BackingField) ? streak.GlowPeak__BackingField : streak.LongGlowPeak__BackingField);
		Color color = default;
		spot.PulseGlow((Color)(&color), peak);
		int frameCount = Time.frameCount;
		if (lastCueFrame == frameCount)
		{
			return;
		}
		int frameCount2 = Time.frameCount;
		ICameraService cameraService = this.cameraService;
		lastCueFrame = frameCount2;
		bool flag = streakLength >= symbolStreaksConfig.LongStreakLength__BackingField;
		object obj = 20;
		if (!flag)
		{
			obj = 16;
		}
		Transform transform = base.transform;
		Vector3 position = transform.position;
		nint num = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v368 @ r10_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		bool flag2 = (nint)0 >= (nint)0;
		object obj2 = 0;
		if (flag2)
		{
			goto IL_015e;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v368 @ r10_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v385 @ r9_v8+v387 @ rax_v51*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj3++;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v368 @ r10_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj5 < 0)
			{
				continue;
			}
			goto IL_015e;
		}
		object obj6 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v385 @ r9_v8+8+v444 @ rcx_v44*8]");
		object obj7 = (nint)0 + (nint)10;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num;
		goto IL_016d;
		IL_016d:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v441 @ rax_v14] (should have been resolved before IL gen)");
		Ticket ticket = ((!this.ticket) ? (this.ticket = GetComponentInParent<Ticket>()) : this.ticket);
		object CS_0024_003C_003E8__locals4 = ticket.ScratchSurface__BackingField;
		bool flag3 = streakLength >= symbolStreaksConfig.LongStreakLength__BackingField;
		object obj11 = 36;
		if (!flag3)
		{
			obj11 = 32;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ rdi_v5 (System.Object)+90]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ rdi_v5 (System.Object)+90]");
			TweenExtensions.Kill((Tween)0);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ rdi_v5 (System.Object)+AC]");
		float num2 = 0f;
		float num3 = 1f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rax_v21+streak @ r8 (GameScripts.Tickets.SymbolStreaksConfig+SymbolStreakConfig)]");
		float num4 = num3 - 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ rdi_v5 (System.Object)+AC]");
		if (!(num4 > 0f))
		{
			num2 = num4;
		}
		DOGetter<float> getter = () => ((ScratchSurface)CS_0024_003C_003E8__locals4).ToolSpeed__BackingField;
		DOSetter<float> dOSetter = (float speed) =>
		{
			((ScratchSurface)CS_0024_003C_003E8__locals4).ToolSpeed__BackingField = speed;
		};
		dOSetter._002Ector(CS_0024_003C_003E8__locals4, (IntPtr)(nint)__ldftn(ScratchSurface._003CGrip_003Eb__64_1));
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(getter, dOSetter, 1f, streak.GripDuration__BackingField);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject = ((Component)CS_0024_003C_003E8__locals4).gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		return;
		IL_015e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_016d;
	}

	public SymbolStreakFeedback()
	{
		//IL_000f: Expected I4, but got I8
	}
}
