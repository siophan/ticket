using System;
using System.Collections.Generic;
using System.IO;
using Cpp2ILInjected;
using Newtonsoft.Json;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client;

public class CubequadAnalyticsQueue
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Predicate<CubequadSessionEvents> _003C_003E9__13_0;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsQueue+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal bool _003CLoad_003Eb__13_0(CubequadSessionEvents group)
		{
			if (group != null && group.envelope != null)
			{
				return group.events == null;
			}
			return true;
		}
	}

	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public HashSet<long> sent;

		internal bool _003CRemove_003Eb__0(CubequadEvent queuedEvent)
		{
			//IL_004f: Expected I4, but got Obj
			if (queuedEvent != null && sent != null)
			{
				return sent.Contains(queuedEvent.seq);
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private static readonly JsonSerializerSettings JsonSettings;

	private readonly string path;

	private readonly int maxEvents;

	private List<CubequadSessionEvents> sessions;

	private int EventCount__BackingField;

	public int EventCount
	{
		get
		{
			return EventCount__BackingField;
		}
		private set
		{
			EventCount__BackingField = value;
		}
	}

	public CubequadAnalyticsQueue(string path, int maxEvents)
	{
		List<CubequadSessionEvents> list = new List<CubequadSessionEvents>();
		sessions = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		this.path = path;
		this.maxEvents = maxEvents;
	}

	public void Add(CubequadSessionEnvelope envelope, CubequadEvent queuedEvent)
	{
		CubequadSessionEvents cubequadSessionEvents = FindSession(envelope.session);
		bool flag = cubequadSessionEvents != null;
		CubequadSessionEvents cubequadSessionEvents2 = cubequadSessionEvents;
		if (!flag)
		{
			CubequadSessionEvents cubequadSessionEvents3 = new CubequadSessionEvents();
			cubequadSessionEvents3.envelope = envelope;
			List<System.__Canon> list = (List<System.__Canon>)(object)sessions;
			int version = list._version + 1;
			list._version = version;
			System.__Canon[] items = list._items;
			int size = list._size;
			if (list._size >= items.Length)
			{
				list.AddWithResize((System.__Canon)(object)cubequadSessionEvents3);
				cubequadSessionEvents2 = cubequadSessionEvents3;
			}
			else
			{
				int size2 = list._size + 1;
				list._size = size2;
				items[size] = (System.__Canon)(object)cubequadSessionEvents3;
				cubequadSessionEvents2 = cubequadSessionEvents3;
			}
		}
		List<System.__Canon> events = (List<System.__Canon>)(object)cubequadSessionEvents2.events;
		int version2 = events._version + 1;
		events._version = version2;
		System.__Canon[] items2 = events._items;
		if (events._size >= items2.Length)
		{
			events.AddWithResize((System.__Canon)(object)queuedEvent);
		}
		else
		{
			int size3 = events._size + 1;
			events._size = size3;
			int num = default;
			items2[num] = (System.__Canon)(object)queuedEvent;
		}
		int num2 = EventCount__BackingField + 1;
		EventCount__BackingField = num2;
		TrimToCap();
	}

	public CubequadSessionEvents PeekBatch(int maxCount)
	{
		//IL_01dc: Expected Obj, but got I4
		//IL_01e5: Expected Obj, but got I4
		//IL_005b: Expected Obj, but got I
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_014b: Expected Obj, but got I
		//IL_018a: Expected Obj, but got I
		List<CubequadSessionEvents> list = sessions;
		bool flag = sessions == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			while (true)
			{
				CubequadSessionEvents cubequadSessionEvents;
				if ((nint)obj2 < list._size)
				{
					if (sessions == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rax_v6+18]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rax_v6+18]");
					if ((nint)0 == 0)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ rcx_v6+18]");
					if ((nint)0 == 0)
					{
						list = sessions;
						obj++;
						if (sessions == null)
						{
							break;
						}
						obj2 = obj;
						continue;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ rcx_v6+18]");
					int count = Math.Min(maxCount, 0);
					cubequadSessionEvents = new CubequadSessionEvents();
					if (cubequadSessionEvents == null)
					{
						break;
					}
					CubequadSessionEvents cubequadSessionEvents2 = cubequadSessionEvents;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rax_v6+10]");
					cubequadSessionEvents2.envelope = (CubequadSessionEnvelope)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rax_v6+18]");
					if ((nint)0 == 0)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rax_v6+18]");
					List<CubequadEvent> range = ((List<CubequadEvent>)0).GetRange(0, count);
					cubequadSessionEvents.events = range;
				}
				else
				{
					cubequadSessionEvents = null;
				}
				return cubequadSessionEvents;
			}
		}
		return (CubequadSessionEvents)(object)new NullReferenceException();
	}

	public void Remove(CubequadSessionEvents batch)
	{
		//IL_006c: Expected Obj, but got I4
		//IL_00be: Expected I8, but got I
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		_003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass11_0();
		CubequadSessionEnvelope envelope = batch.envelope;
		CubequadSessionEvents cubequadSessionEvents = FindSession(envelope.session);
		if (cubequadSessionEvents == null)
		{
			return;
		}
		HashSet<long> sent = new HashSet<long>();
		CS_0024_003C_003E8__locals4.sent = sent;
		object obj = 0;
		while (true)
		{
			List<CubequadEvent> events = batch.events;
			if ((nint)obj >= events._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			HashSet<long> sent2 = CS_0024_003C_003E8__locals4.sent;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rax_v18+10]");
			bool flag = sent2.Add(0L);
			obj++;
		}
		Predicate<CubequadEvent> match = (CubequadEvent queuedEvent) =>
		{
			//IL_004f: Expected I4, but got Obj
			if (queuedEvent == null || CS_0024_003C_003E8__locals4.sent == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return CS_0024_003C_003E8__locals4.sent.Contains(queuedEvent.seq);
		};
		int num = ((List<System.__Canon>)(object)cubequadSessionEvents.events).RemoveAll((Predicate<System.__Canon>)match);
		int num2 = EventCount__BackingField - num;
		EventCount__BackingField = num2;
		List<CubequadEvent> events2 = cubequadSessionEvents.events;
		if (events2._size == 0)
		{
			bool flag2 = ((List<System.__Canon>)(object)sessions).Remove((System.__Canon)(object)cubequadSessionEvents);
		}
	}

	public void Clear()
	{
		List<CubequadSessionEvents> list = sessions;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		EventCount__BackingField = 0;
	}

	public void Load()
	{
		//IL_0249: Expected I, but got Obj
		//IL_025e: Expected Obj, but got I
		//IL_026e: Expected Obj, but got I
		//IL_0142: Expected I, but got Obj
		//IL_0152: Expected Obj, but got I
		//IL_01db: Expected Obj, but got I
		List<CubequadSessionEvents> list = sessions;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		EventCount__BackingField = 0;
		if (!File.Exists(path))
		{
			return;
		}
		string value = File.ReadAllText(path);
		List<CubequadSessionEvents> list2 = JsonConvert.DeserializeObject<List<CubequadSessionEvents>>(value);
		bool flag = list2 != null;
		List<CubequadSessionEvents> list3 = list2;
		if (!flag)
		{
			List<CubequadSessionEvents> list4 = new List<CubequadSessionEvents>();
			list3 = list4;
		}
		sessions = list3;
		nint num = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v321 @ rcx_v13 (Il2CppClass<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsQueue+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ rax_v13+8]");
		Predicate<CubequadSessionEvents> match = (Predicate<CubequadSessionEvents>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ rax_v13+8]");
		if ((nint)0 == 0)
		{
			Predicate<CubequadSessionEvents> predicate = (CubequadSessionEvents group) => group == null || group.envelope == null || group.events == null;
			nint num2 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v23 (Il2CppClass<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsQueue+<>c>)+98]");
			object obj = 0;
			match = predicate;
		}
		int num3 = ((List<System.__Canon>)(object)sessions).RemoveAll((Predicate<System.__Canon>)match);
		List<CubequadSessionEvents> list5 = sessions;
		int num4 = 0;
		for (int num5 = 0; num5 < list5._size; num5 = num4)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rax_v18+18]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ rax_v19+18]");
			int num6 = (int)((nint)0 + (nint)EventCount__BackingField);
			EventCount__BackingField = num6;
			num4++;
			list5 = sessions;
		}
	}

	public void Save()
	{
		//IL_004d: Expected I, but got Obj
		//IL_0125: Expected Obj, but got I
		if (EventCount__BackingField != 0)
		{
			string directoryName = Path.GetDirectoryName(path);
			DirectoryInfo directoryInfo = Directory.CreateDirectory(directoryName);
			string sourceFileName = path + ".tmp";
			nint num = (nint)typeof(CubequadAnalyticsQueue);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rax_v11 (Il2CppClass<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsQueue>)+98]");
			object settings = 0;
			string contents = JsonConvert.SerializeObject(sessions, (JsonSerializerSettings)settings);
			File.WriteAllText(sourceFileName, contents);
			if (!File.Exists(path))
			{
				File.Move(sourceFileName, path);
			}
			else
			{
				File.Replace(sourceFileName, path, null);
			}
		}
		else if (File.Exists(path))
		{
			File.Delete(path);
		}
	}

	private CubequadSessionEvents FindSession(string session)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_00b5: Expected Obj, but got I
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		List<CubequadSessionEvents> list = sessions;
		bool flag = sessions == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj5 = default;
			CubequadSessionEvents result = default;
			while (true)
			{
				if ((nint)obj < list._size)
				{
					if (sessions == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v6+10]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v6+10]");
					if ((nint)0 == 0)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
					list = sessions;
					if (obj5 == null)
					{
						obj2++;
						if (sessions == null)
						{
							break;
						}
						obj = obj2;
						continue;
					}
					if (sessions == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					return result;
				}
				return null;
			}
		}
		return (CubequadSessionEvents)(object)new NullReferenceException();
	}

	private void TrimToCap()
	{
		//IL_003c: Expected Obj, but got I4
		//IL_019f: Expected Obj, but got I4
		//IL_0084: Expected Obj, but got I
		//IL_008d: Expected Obj, but got I4
		//IL_01e7: Expected Obj, but got I
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Obj, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected Obj, but got Unknown
		//IL_00d5: Expected Obj, but got I
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929927]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		while (EventCount__BackingField > maxEvents)
		{
			object obj = 0;
			while (true)
			{
				List<CubequadSessionEvents> list = sessions;
				if ((nint)obj >= list._size)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ rax_v15+18]");
				object obj2 = 0;
				object obj3 = 0;
				while (true)
				{
					object obj4 = obj3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rdi_v9+18]");
					if ((nint)obj4 >= 0)
					{
						break;
					}
					if ("Heartbeat" != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v273 @ rax_v20+28]");
						if ((string)0 != "Heartbeat")
						{
							obj3++;
							continue;
						}
					}
					goto IL_0118;
				}
				obj++;
			}
			break;
			IL_0118:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
			int num = EventCount__BackingField - 1;
			EventCount__BackingField = num;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rdi_v9+18]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
			}
		}
		while (EventCount__BackingField > maxEvents)
		{
			object obj5 = 0;
			while (true)
			{
				List<CubequadSessionEvents> list2 = sessions;
				if ((nint)obj5 < list2._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ rax_v10+18]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rdi_v7+18]");
					if ((nint)0 > (nint)0)
					{
						break;
					}
					obj5++;
					continue;
				}
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
			int num2 = EventCount__BackingField - 1;
			EventCount__BackingField = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rdi_v7+18]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
			}
		}
	}

	private bool RemoveOldest(string name)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_0254: Expected I4, but got Obj
		//IL_00b5: Expected Obj, but got I
		//IL_00d5: Expected Obj, but got I4
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected Obj, but got Unknown
		//IL_013c: Expected Obj, but got I
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		List<CubequadSessionEvents> list = sessions;
		bool flag = sessions == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj7 = default;
			while (true)
			{
				if ((nint)obj2 < list._size)
				{
					if (sessions == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v155 @ rax_v7+18]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v155 @ rax_v7+18]");
					bool flag2 = (nint)0 == 0;
					object obj5 = 0;
					if (flag2)
					{
						break;
					}
					while (true)
					{
						object obj6 = obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rdi_v5+18]");
						if ((nint)obj6 >= 0)
						{
							break;
						}
						if (name != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
							if (obj7 == null)
							{
								goto end_IL_003b;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v156 @ rax_v15+28]");
							if ((string)0 != name)
							{
								obj5++;
								continue;
							}
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
						int num = EventCount__BackingField - 1;
						EventCount__BackingField = num;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rdi_v5+18]");
						if ((nint)0 == 0)
						{
							if (sessions == null)
							{
								goto end_IL_003b;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
						}
						return true;
					}
					list = sessions;
					obj++;
					if (sessions == null)
					{
						break;
					}
					obj2 = obj;
					continue;
				}
				return false;
				continue;
				end_IL_003b:
				break;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	static CubequadAnalyticsQueue()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore
		};
		nint num = (nint)typeof(CubequadAnalyticsQueue);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rcx_v5 (Il2CppClass<GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsQueue>)+98]");
		object obj = 0;
		obj = jsonSerializerSettings;
	}
}
