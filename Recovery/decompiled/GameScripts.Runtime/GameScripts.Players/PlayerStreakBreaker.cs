using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerStreakBreaker : MonoBehaviour, IInjectable
{
	private IUpgradesService upgradesService;

	private StreakBreakerConfig config;

	private int ticketsInARowBelowLowestTier;

	public TicketTierId LowestTier
	{
		get
		{
			//IL_00ad: Expected I4, but got Obj
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj = default;
				if ((nint)obj <= 0)
				{
					goto IL_0099;
				}
				if (upgradesService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
					object obj2 = default;
					if (ticketsInARowBelowLowestTier < (nint)obj2)
					{
						goto IL_0099;
					}
					StreakBreakerConfig streakBreakerConfig = config;
					if ((object)config != null)
					{
						return streakBreakerConfig.LowestTier__BackingField;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (TicketTierId)ex;
			IL_0099:
			return TicketTierId.Common;
		}
	}

	private bool IsBought
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj2 = default;
				object obj = obj2 ^ obj2;
				object obj3 = obj2 & obj;
				bool flag = (nint)obj3 < 0;
				bool flag2 = (nint)obj2 < 0;
				bool flag3 = obj2 == null;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private int LongestRun
	{
		get
		{
			//IL_002c: Expected I4, but got Obj
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
				int result = default;
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	private void Construct(IUpgradesService upgradesService, IConfigsProvider configsProvider)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00f3: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.upgradesService = upgradesService;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+v66 @ rax_v12*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+8+v122 @ rdx_v9*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rbx_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v4+8]");
		StreakBreakerConfig streakBreakerConfig = ((IConfigsProvider)0).GetConfig<StreakBreakerConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v139 @ rax_v5 (GameScripts.Players.StreakBreakerConfig)+8] (should have been resolved before IL gen)");
		StreakBreakerConfig streakBreakerConfig2 = default;
		config = streakBreakerConfig2;
	}

	public void CountTakenTicket(Ticket ticket)
	{
		if (!ticket.IsCodeTicket)
		{
			StreakBreakerConfig streakBreakerConfig = config;
			if (ticket.Tier__BackingField < streakBreakerConfig.LowestTier__BackingField)
			{
				int num = ticketsInARowBelowLowestTier + 1;
				ticketsInARowBelowLowestTier = num;
			}
			else
			{
				ticketsInARowBelowLowestTier = 0;
			}
		}
	}
}
