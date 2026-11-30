using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Endings;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.TicketRooms;
using UnityEngine;

namespace GameScripts.UI.Windows.MainMenu;

public class ContinueButtonAvailability : MonoBehaviour, IInjectable
{
	private IPlayerProgressService playerProgressService;

	private bool isDemo;

	private int demoClearedTicketCount;

	private bool IsDemoOver
	{
		get
		{
			//IL_0102: Expected I4, but got Obj
			//IL_0087: Expected Obj, but got I
			//IL_009a: Expected Obj, but got I4
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Expected I4, but got Unknown
			if (!isDemo)
			{
				return false;
			}
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v4+38]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v4+38]");
						int paidTicketCount = ((TicketRoomsData)0).PaidTicketCount;
						object obj2 = paidTicketCount - demoClearedTicketCount;
						int num = paidTicketCount ^ demoClearedTicketCount;
						int num2 = paidTicketCount ^ obj2;
						int num3 = num & num2;
						bool flag = num3 < 0;
						bool flag2 = (nint)obj2 < 0;
						return flag2 == flag;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private bool IsGameOver
	{
		get
		{
			//IL_018e: Expected I4, but got Obj
			//IL_003c: Expected Obj, but got I
			//IL_0113: Expected Obj, but got I
			//IL_0126: Expected Obj, but got I4
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Expected I4, but got Unknown
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+48]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+48]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v5+20]");
						if ((nint)0 != 0)
						{
							return true;
						}
						if (!isDemo)
						{
							return false;
						}
						if (playerProgressService != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							object obj3 = default;
							if (obj3 != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v7+38]");
								if ((nint)0 != 0)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v7+38]");
									int paidTicketCount = ((TicketRoomsData)0).PaidTicketCount;
									object obj4 = paidTicketCount - demoClearedTicketCount;
									int num = paidTicketCount ^ demoClearedTicketCount;
									int num2 = paidTicketCount ^ obj4;
									int num3 = num & num2;
									bool flag = num3 < 0;
									bool flag2 = (nint)obj4 < 0;
									return flag2 == flag;
								}
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
	{
		//IL_0036: Expected I, but got Obj
		//IL_00ce: Expected Obj, but got I
		//IL_006e: Expected Obj, but got I
		//IL_0077: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		this.playerProgressService = playerProgressService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
		bool flag = default;
		isDemo = flag;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00ae;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v145 @ r8_v6+v148 @ rax_v15*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00ae;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v145 @ r8_v6+8+v202 @ rdx_v10*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rsi_v3 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_00bd;
		IL_00ae:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00bd;
		IL_00bd:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v203 @ rax_v7+8]");
		EndingConfig config = ((IConfigsProvider)0).GetConfig<EndingConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v218 @ rax_v8 (GameScripts.Endings.EndingConfig)+8] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rax_v9+18]");
		demoClearedTicketCount = 0;
	}

	public void Refresh()
	{
		//IL_0061: Expected Obj, but got I
		//IL_00cc: Expected Obj, but got I
		//IL_00df: Expected Obj, but got I4
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected I4, but got Unknown
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		bool active;
		if (obj == null)
		{
			active = false;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v9+48]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rax_v10+20]");
			if ((nint)0 != 0)
			{
				active = false;
			}
			else if (!isDemo)
			{
				active = true;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v12+38]");
				int paidTicketCount = ((TicketRoomsData)0).PaidTicketCount;
				object obj3 = paidTicketCount - demoClearedTicketCount;
				int num = paidTicketCount ^ demoClearedTicketCount;
				int num2 = paidTicketCount ^ obj3;
				int num3 = num & num2;
				bool flag = num3 < 0;
				bool flag2 = (nint)obj3 < 0;
				active = flag2 != flag;
			}
		}
		gameObject.SetActive(active);
	}
}
