using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.TicketRooms;
using UnityEngine;

namespace GameScripts.StoryNotes;

public class StoryNoteDealer : MonoBehaviour, IInjectable
{
	private IPlayerProgressService playerProgressService;

	private StoryNotesConfig config;

	private bool isDemo;

	private TicketRoom room;

	private bool isNextTakeForced;

	private StoryNotesData Notes
	{
		get
		{
			//IL_0039: Expected Obj, but got I
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+50]");
					return (StoryNotesData)0;
				}
			}
			return (StoryNotesData)(object)new NullReferenceException();
		}
	}

	private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
	{
		this.playerProgressService = playerProgressService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		StoryNotesConfig storyNotesConfig = default;
		config = storyNotesConfig;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
		bool flag = default;
		isDemo = flag;
	}

	private void Awake()
	{
		TicketRoom component = GetComponent<TicketRoom>();
		room = component;
	}

	private void Start()
	{
		TicketRoom ticketRoom = room;
		Action value = HandOutNoteIfDue;
		ticketRoom.playerHands.OnTookFromPile += value;
	}

	private void OnDestroy()
	{
		TicketRoom ticketRoom = room;
		Action value = HandOutNoteIfDue;
		ticketRoom.playerHands.OnTookFromPile -= value;
	}

	private void HandOutNoteIfDue()
	{
		//IL_0024: Expected Obj, but got I
		//IL_0177: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v5+50]");
		object obj = 0;
		StoryNotesConfig storyNotesConfig = config;
		List<StoryNoteConfig> list = storyNotesConfig.Notes__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rcx_v5+10]");
		if ((nint)0 < (nint)list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
		}
		object obj2 = default;
		if (obj2 == null)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ stack_8_v4+20]");
		if ((nint)0 == 0)
		{
			return;
		}
		if (isDemo)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ stack_8_v4+28]");
			if ((nint)0 == 0)
			{
				return;
			}
		}
		if (!isNextTakeForced)
		{
			TicketRoom ticketRoom = room;
			int num = ticketRoom.PaidTicketCount__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ stack_8_v4+24]");
			if ((nint)num < (nint)0)
			{
				return;
			}
		}
		isNextTakeForced = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rax_v13+50]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rcx_v11+10]");
		_ = (nint)0 + (nint)1;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	private unsafe bool TryFindNextNote(out StoryNoteConfig note)
	{
		//IL_0173: Expected I4, but got Obj
		//IL_003c: Expected Obj, but got I
		//IL_00fd: Expected Obj, but got I4
		if (playerProgressService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+50]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+50]");
				if ((nint)0 != 0)
				{
					StoryNotesConfig storyNotesConfig = config;
					if ((object)config != null)
					{
						List<StoryNoteConfig> list = storyNotesConfig.Notes__BackingField;
						if (storyNotesConfig.Notes__BackingField != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rcx_v4+10]");
							object obj3 = default;
							if ((nint)0 < (nint)list._size)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
							}
							else
							{
								obj3 = 0;
							}
							ref StoryNoteConfig reference = ref *(StoryNoteConfig*)obj3;
							if (note != null)
							{
								StoryNoteConfig storyNoteConfig = note;
								if (storyNoteConfig.ComesFromPiles__BackingField)
								{
									if (!isDemo)
									{
										return true;
									}
									return storyNoteConfig.IsInDemo__BackingField;
								}
							}
							return false;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private bool IsDue(StoryNoteConfig note)
	{
		//IL_00f7: Expected I4, but got Obj
		//IL_0082: Expected Obj, but got I4
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected I4, but got Unknown
		if (isNextTakeForced)
		{
			return true;
		}
		TicketRoom ticketRoom = room;
		if ((object)room != null && note != null)
		{
			object obj = ticketRoom.PaidTicketCount__BackingField - note.HandOutScan__BackingField;
			int num = ticketRoom.PaidTicketCount__BackingField ^ note.HandOutScan__BackingField;
			int num2 = ticketRoom.PaidTicketCount__BackingField ^ obj;
			int num3 = num & num2;
			bool flag = num3 < 0;
			bool flag2 = (nint)obj < 0;
			return flag2 == flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public void HandOutNextNoteOnNextTake()
	{
		isNextTakeForced = true;
	}
}
