using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Croupiers;
using GameScripts.Levels;
using GameScripts.TicketPiles;
using UnityEngine;

namespace GameScripts.TicketRooms;

[Serializable]
public class TicketRoomData
{
	public LevelId LevelId
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public int PaidTicketCount
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public List<TicketPileData> Piles
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public List<TicketData> Tickets
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public List<CroupierData> Croupiers
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public int SunkCoreSteps
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float SunkCoreDepth
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public bool BuriedHiddenCardsReturned
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public bool HasPlayerPosition
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public unsafe Vector3 PlayerPosition
	{
		get
		{
			//IL_000f: Expected F4, but got VT
			//IL_000a: Expected native int or pointer, but got VT
			//IL_0024: Expected F4, but got I
			//IL_001f: Expected native int or pointer, but got VT
			Vector3 vector = default;
			((Vector3*)(nint)vector)->x = (float)field;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.TicketRooms.TicketRoomData)+44]");
			((Vector3*)(nint)vector)->z = 0f;
			return vector;
		}
		private set
		{
			//IL_000f: Expected VT, but got F4
			field = (Vector3)value.x;
			_ = value.z;
		}
	}

	public TicketRoomData(LevelId levelId, int paidTicketCount, List<TicketPileData> piles, List<TicketData> tickets, List<CroupierData> croupiers, float sunkCoreDepth, bool buriedHiddenCardsReturned, Vector3 playerPosition)
	{
		//IL_0033: Expected Obj, but got I
		//IL_006b: Expected VT, but got Obj
		LevelId__BackingField = levelId;
		PaidTicketCount__BackingField = paidTicketCount;
		Piles__BackingField = piles;
		IntPtr intPtr = default;
		Tickets__BackingField = (List<TicketData>)(nint)intPtr;
		List<CroupierData> list = default;
		Croupiers__BackingField = list;
		bool flag = default;
		BuriedHiddenCardsReturned__BackingField = flag;
		float num = default;
		SunkCoreDepth__BackingField = num;
		HasPlayerPosition__BackingField = true;
		object obj = default;
		PlayerPosition__BackingField = (Vector3)obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ stack_48+8]");
		_ = 0;
	}
}
