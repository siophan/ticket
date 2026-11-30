using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.Vaults;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.TicketRooms;

public class TicketRoomProgress : MonoBehaviour, IInjectable
{
	private IUIService uiService;

	private TicketRoom room;

	private CodeTicketDealer codeTicketDealer;

	private int prizeTicketCount;

	private void Construct(IUIService uiService)
	{
		this.uiService = uiService;
	}

	private void Awake()
	{
		TicketRoom component = GetComponent<TicketRoom>();
		room = component;
		CodeTicketDealer component2 = GetComponent<CodeTicketDealer>();
		codeTicketDealer = component2;
	}

	private void Start()
	{
		TicketRoom ticketRoom = room;
		if (!ticketRoom.IsRestored__BackingField)
		{
			Action value = StartShowing;
			ticketRoom.OnRestored += value;
		}
		else
		{
			StartShowing();
		}
	}

	private void OnDisable()
	{
		//IL_006e: Expected Obj, but got I
		//IL_0051: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		UnityEngine.Object obj = default;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v4 (UnityEngine.Object)+A8]");
			Action<Locale> value = ((ClearedTicketsView)0).ShowCountInLanguage;
			LocalizationSettings.SelectedLocaleChanged -= value;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v4 (UnityEngine.Object)+A8]");
			((UIPanel)0).HideRootNow();
		}
	}

	private void OnDestroy()
	{
		Action value = StartShowing;
		room.OnRestored -= value;
		Action value2 = ShowClearedTickets;
		room.OnPaidTicketCountChanged -= value2;
	}

	private void StartShowing()
	{
		//IL_009c: Expected Obj, but got I
		//IL_011c: Expected F4, but got I4
		int totalTicketCount = room.TotalTicketCount;
		int codeTicketCount = codeTicketDealer.CodeTicketCount;
		int num = totalTicketCount - codeTicketCount;
		prizeTicketCount = num;
		Action value = ShowClearedTickets;
		room.OnPaidTicketCountChanged += value;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		TicketRoom ticketRoom = room;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rax_v10+A8]");
		ClearedTicketsView clearedTicketsView = (ClearedTicketsView)0;
		clearedTicketsView.shownCleared = ticketRoom.PaidTicketCount__BackingField;
		clearedTicketsView.shownTotal = prizeTicketCount;
		clearedTicketsView.ShowCount();
		Action<Locale> value2 = clearedTicketsView.ShowCountInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value2;
		Action<Locale> value3 = clearedTicketsView.ShowCountInLanguage;
		LocalizationSettings.SelectedLocaleChanged += value3;
		float normalizedValue = ((prizeTicketCount <= 0) ? 0f : ((float)ticketRoom.PaidTicketCount__BackingField / (float)prizeTicketCount));
		if (!((UIPanel)clearedTicketsView).IsVisible__BackingField)
		{
			clearedTicketsView.bar.UpdateFillNow(normalizedValue);
		}
		else
		{
			clearedTicketsView.bar.UpdateFillAnimated(normalizedValue);
		}
		((UIPanel)clearedTicketsView).ShowRoot();
	}

	private void ShowClearedTickets()
	{
		//IL_0033: Expected Obj, but got I
		//IL_00b3: Expected F4, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		TicketRoom ticketRoom = room;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+A8]");
		ClearedTicketsView clearedTicketsView = (ClearedTicketsView)0;
		clearedTicketsView.shownCleared = ticketRoom.PaidTicketCount__BackingField;
		clearedTicketsView.shownTotal = prizeTicketCount;
		clearedTicketsView.ShowCount();
		Action<Locale> value = clearedTicketsView.ShowCountInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
		Action<Locale> value2 = clearedTicketsView.ShowCountInLanguage;
		LocalizationSettings.SelectedLocaleChanged += value2;
		float normalizedValue = ((prizeTicketCount <= 0) ? 0f : ((float)ticketRoom.PaidTicketCount__BackingField / (float)prizeTicketCount));
		if (!((UIPanel)clearedTicketsView).IsVisible__BackingField)
		{
			clearedTicketsView.bar.UpdateFillNow(normalizedValue);
		}
		else
		{
			clearedTicketsView.bar.UpdateFillAnimated(normalizedValue);
		}
		((UIPanel)clearedTicketsView).ShowRoot();
	}
}
