using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.TicketRooms;

[Serializable]
public class TicketData
{
	public int PileId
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

	public int CardIndex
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

	public TicketTierId Tier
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

	public List<TicketTierId> Symbols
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

	public bool IsRevealed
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

	public byte[] Scratches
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

	public TicketPlace Place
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

	public unsafe Vector3 Position
	{
		get
		{
			//IL_000f: Expected F4, but got VT
			//IL_000a: Expected native int or pointer, but got VT
			//IL_0024: Expected F4, but got I
			//IL_001f: Expected native int or pointer, but got VT
			Vector3 vector = default;
			((Vector3*)(nint)vector)->x = (float)field;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.TicketRooms.TicketData)+44]");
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

	public unsafe Quaternion Rotation
	{
		get
		{
			//IL_000f: Expected F4, but got VT
			//IL_000a: Expected native int or pointer, but got VT
			Quaternion quaternion = default;
			((Quaternion*)(nint)quaternion)->x = (float)field;
			return quaternion;
		}
		private set
		{
			//IL_000f: Expected VT, but got F4
			field = (Quaternion)value.x;
		}
	}

	public int TicketScannerId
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

	public bool IsCodeTicket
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

	public int CodeFragmentIndex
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

	public int CodeStandSlot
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

	public int CroupierNumber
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

	public unsafe TicketData(int pileId, int cardIndex, TicketTierId tier, List<TicketTierId> symbols, bool isRevealed, byte[] scratches, TicketPlace place, Vector3 position, Quaternion rotation, int ticketScannerId, bool isCodeTicket, int codeFragmentIndex, int codeStandSlot, int croupierNumber)
	{
		//IL_0010: Expected Obj, but got VT
		//IL_0047: Expected Obj, but got I4
		//IL_0060: Expected VT, but got F4
		//IL_00ab: Expected VT, but got F4
		Symbols__BackingField = (List<TicketTierId>)rotation;
		PileId__BackingField = pileId;
		CardIndex__BackingField = cardIndex;
		Tier__BackingField = tier;
		IsRevealed__BackingField = (byte)ticketScannerId != 0;
		Scratches__BackingField = (byte[])isCodeTicket;
		Place__BackingField = (TicketPlace)codeFragmentIndex;
		Position__BackingField = (Vector3)((Vector3*)codeStandSlot)->x;
		_ = ((Vector3*)codeStandSlot)->z;
		IntPtr intPtr = default;
		TicketScannerId__BackingField = (int)(nint)intPtr;
		bool flag = default;
		IsCodeTicket__BackingField = flag;
		int num = default;
		CodeFragmentIndex__BackingField = num;
		int num2 = default;
		CodeStandSlot__BackingField = num2;
		int num3 = default;
		CroupierNumber__BackingField = num3;
		Rotation__BackingField = (Quaternion)((Quaternion*)croupierNumber)->x;
	}
}
