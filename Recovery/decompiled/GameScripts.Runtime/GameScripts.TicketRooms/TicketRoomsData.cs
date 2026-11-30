using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Levels;

namespace GameScripts.TicketRooms;

[Serializable]
public class TicketRoomsData
{
	private List<TicketRoomData> Rooms__BackingField;

	public List<TicketRoomData> Rooms
	{
		get
		{
			return Rooms__BackingField;
		}
		private set
		{
			Rooms__BackingField = value;
		}
	}

	public int PaidTicketCount
	{
		get
		{
			//IL_011a: Expected I4, but got Obj
			List<TicketRoomData> list = Rooms__BackingField;
			bool flag = Rooms__BackingField == null;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (!flag)
			{
				object obj = default;
				while (true)
				{
					if (num < list._size)
					{
						if (Rooms__BackingField == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						if (obj == null)
						{
							break;
						}
						int num4 = num3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rax_v6+14]");
						num3 = (int)((nint)num4 + (nint)0);
						num2++;
						list = Rooms__BackingField;
						if (Rooms__BackingField == null)
						{
							break;
						}
						num = num2;
						continue;
					}
					return num3;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public unsafe bool TryGetRoom(LevelId levelId, out TicketRoomData room)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_0152: Expected I4, but got Obj
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		List<TicketRoomData> list = Rooms__BackingField;
		bool flag = Rooms__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj4 = default;
			while (true)
			{
				ref TicketRoomData reference;
				if ((nint)obj < list._size)
				{
					if (Rooms__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					list = Rooms__BackingField;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v6+10]");
					if ((nint)0 != (nint)levelId)
					{
						obj2++;
						if (Rooms__BackingField == null)
						{
							break;
						}
						obj = obj2;
						continue;
					}
					if (Rooms__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					reference = ref *(TicketRoomData*)obj4;
					return true;
				}
				reference = ref *(TicketRoomData*)null;
				return false;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public void SetRoom(TicketRoomData room)
	{
		List<TicketRoomData> list = Rooms__BackingField;
		int num = 0;
		int num2 = 0;
		List<System.__Canon> list2;
		while (true)
		{
			list2 = (List<System.__Canon>)(object)Rooms__BackingField;
			if (num2 >= list._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rax_v11+10]");
			if ((nint)0 != (nint)room.LevelId__BackingField)
			{
				num++;
				num2 = num;
				list = Rooms__BackingField;
				continue;
			}
			((List<System.__Canon>)(object)Rooms__BackingField).set_Item(num, (System.__Canon)(object)room);
			return;
		}
		int version = list2._version + 1;
		list2._version = version;
		System.__Canon[] items = list2._items;
		if (list2._size >= items.Length)
		{
			list2.AddWithResize((System.__Canon)(object)room);
			return;
		}
		int size = list2._size + 1;
		list2._size = size;
		int num3 = default;
		items[num3] = (System.__Canon)(object)room;
	}

	public TicketRoomsData()
	{
		List<TicketRoomData> list = new List<TicketRoomData>();
		Rooms__BackingField = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
