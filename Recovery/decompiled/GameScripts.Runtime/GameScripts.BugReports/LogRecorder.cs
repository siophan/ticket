using System;
using System.Collections.Generic;
using System.Threading;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.BugReports;

public static class LogRecorder
{
	private const int Capacity = 1000;

	private static readonly object Gate;

	private static readonly Queue<LogEntry> entries;

	private static LogEntry last;

	private static int version;

	private static int errorCount;

	private static int warningCount;

	private static int messageCount;

	public static int Version
	{
		get
		{
			//IL_0013: Expected I, but got Obj
			//IL_0028: Expected Obj, but got I
			nint num = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v3 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180320540");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+18]");
			return 0;
		}
	}

	public static int ErrorCount
	{
		get
		{
			//IL_0013: Expected I, but got Obj
			//IL_0028: Expected Obj, but got I
			nint num = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v3 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180320540");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+1C]");
			return 0;
		}
	}

	public static int WarningCount
	{
		get
		{
			//IL_0013: Expected I, but got Obj
			//IL_0028: Expected Obj, but got I
			nint num = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v3 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180320540");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+20]");
			return 0;
		}
	}

	public static int MessageCount
	{
		get
		{
			//IL_0013: Expected I, but got Obj
			//IL_0028: Expected Obj, but got I
			nint num = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v3 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180320540");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+24]");
			return 0;
		}
	}

	public static DateTime SessionStart
	{
		get
		{
			//IL_0013: Expected I, but got Obj
			//IL_0028: Expected Obj, but got I
			//IL_0035: Expected VT, but got I
			nint num = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rax_v3 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rax_v4+28]");
			return (DateTime)0;
		}
		private set
		{
			//IL_0013: Expected I, but got Obj
			//IL_0028: Expected Obj, but got I
			nint num = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rax_v3 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj = 0;
		}
	}

	public static int SeenErrorCount
	{
		get
		{
			//IL_0013: Expected I, but got Obj
			//IL_0028: Expected Obj, but got I
			nint num = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rax_v3 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rax_v4+30]");
			return 0;
		}
		private set
		{
			//IL_0013: Expected I, but got Obj
			//IL_0028: Expected Obj, but got I
			nint num = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rax_v3 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj = 0;
		}
	}

	public static bool HasUnseenErrors
	{
		get
		{
			//IL_0013: Expected I, but got Obj
			//IL_0045: Expected Obj, but got I
			//IL_002b: Expected I, but got Obj
			//IL_0064: Expected Obj, but got I
			//IL_0081: Expected Obj, but got I
			//IL_009e: Expected Obj, but got I
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Expected Obj, but got Unknown
			nint num = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rax_v5 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180320540");
			nint num2 = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ rax_v10 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rax_v6+1C]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ rax_v11+30]");
			object obj3 = num3 - 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rax_v6+1C]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ rax_v11+30]");
			object obj4 = num4 ^ 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rax_v6+1C]");
			object obj5 = 0 ^ obj3;
			object obj6 = obj4 & obj5;
			bool flag = (nint)obj6 < 0;
			bool flag2 = (nint)obj3 < 0;
			bool flag3 = obj3 == null;
			bool flag4 = flag2 == flag;
			bool flag5 = !flag3;
			return flag5 & flag4;
		}
	}

	private static void StartRecording()
	{
		//IL_016a: Expected I, but got Obj
		//IL_017a: Expected Obj, but got I
		//IL_002b: Expected I, but got Obj
		//IL_003b: Expected Obj, but got I
		//IL_0054: Expected I, but got Obj
		//IL_0064: Expected Obj, but got I
		//IL_0078: Expected I, but got Obj
		//IL_0088: Expected Obj, but got I
		//IL_009c: Expected I, but got Obj
		//IL_00ac: Expected Obj, but got I
		//IL_00c0: Expected I, but got Obj
		//IL_00d0: Expected Obj, but got I
		//IL_00e6: Expected Obj, but got I
		//IL_01b5: Expected I, but got Obj
		//IL_01dd: Expected Obj, but got I
		//IL_01c8: Expected I, but got Obj
		//IL_01f7: Expected Obj, but got I
		Application.LogCallback value = Record;
		Application.logMessageReceivedThreaded -= value;
		object obj = default;
		bool lockTaken = default;
		Monitor.Enter(obj, ref lockTaken);
		nint num = (nint)typeof(LogRecorder);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rax_v12 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rcx_v9+8]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180EE62F0");
			nint num2 = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rax_v17 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj3 = 0;
			_ = 0;
			nint num3 = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ rax_v20 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj4 = 0;
			_ = 0;
			nint num4 = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ rax_v21 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj5 = 0;
			_ = 0;
			nint num5 = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rax_v22 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj6 = 0;
			_ = 0;
			nint num6 = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rdx_v6 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rax_v23+18]");
			object obj8 = (nint)0 + (nint)1;
			if (lockTaken)
			{
				Monitor.Exit(obj);
			}
			DateTime now = DateTime.Now;
			nint num7 = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ rax_v29 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj9 = 0;
			nint num8 = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rax_v33 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj10 = 0;
			_ = 0;
			Application.LogCallback value2 = Record;
			Application.logMessageReceivedThreaded += value2;
			return;
		}
		throw new NullReferenceException();
	}

	public static void MarkErrorsSeen()
	{
		//IL_0013: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_002b: Expected I, but got Obj
		//IL_0064: Expected Obj, but got I
		nint num = (nint)typeof(LogRecorder);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rax_v5 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180320540");
		nint num2 = (nint)typeof(LogRecorder);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ rax_v10 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rax_v6+1C]");
		_ = 0;
	}

	public static void CopyEntries(List<LogEntry> into)
	{
		//IL_0087: Expected I, but got Obj
		//IL_0097: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I
		object obj = default;
		bool lockTaken = default;
		Monitor.Enter(obj, ref lockTaken);
		if (into != null)
		{
			int num = into._version + 1;
			into._version = num;
			into._size = 0;
			if (into._size > 0)
			{
				Array.Clear(into._items, 0, into._size);
			}
			nint num2 = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rax_v12 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rdx_v3+8]");
			((List<System.__Canon>)(object)into).AddRange((IEnumerable<System.__Canon>)0);
			if (lockTaken)
			{
				Monitor.Exit(obj);
			}
			return;
		}
		throw new NullReferenceException();
	}

	private static void Record(string message, string stackTrace, LogType type)
	{
		//IL_00aa: Expected I, but got Obj
		//IL_033f: Expected Obj, but got I
		//IL_0355: Expected Obj, but got I
		//IL_0013: Expected Obj, but got I4
		//IL_0390: Expected I, but got Obj
		//IL_03a0: Expected Obj, but got I
		//IL_03c5: Expected I, but got Obj
		//IL_03e3: Expected Obj, but got I
		//IL_03f3: Expected Obj, but got I
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_00cc: Expected Obj, but got I
		//IL_0097: Expected I, but got Obj
		//IL_0130: Expected I, but got Obj
		//IL_030f: Expected Obj, but got I
		//IL_0325: Expected Obj, but got I
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_00f7: Expected I, but got Obj
		//IL_0107: Expected Obj, but got I
		//IL_0084: Expected I, but got Obj
		//IL_016e: Expected Obj, but got I
		//IL_011d: Expected Obj, but got I
		//IL_02df: Expected Obj, but got I
		//IL_02f5: Expected Obj, but got I
		//IL_01b2: Expected I, but got Obj
		//IL_01c2: Expected Obj, but got I
		//IL_023f: Expected I, but got Obj
		//IL_024f: Expected Obj, but got I
		//IL_0265: Expected Obj, but got I
		//IL_01da: Expected I, but got Obj
		//IL_01ea: Expected Obj, but got I
		//IL_022c: Expected Obj, but got I
		//IL_022c: Expected Obj, but got I
		object obj = default;
		bool lockTaken = default;
		Monitor.Enter(obj, ref lockTaken);
		bool flag = type == LogType.Error;
		if (!flag)
		{
			object obj2 = type - 1;
			if (!flag)
			{
				object obj3 = obj2 - 1;
				if (!flag)
				{
					object obj4 = obj3 - 1;
					if (!flag && (nint)obj4 == 1)
					{
						goto IL_009c;
					}
					nint num = (nint)typeof(LogRecorder);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rdx_v27 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ rax_v47+24]");
					object obj6 = (nint)0 + (nint)1;
				}
				else
				{
					nint num2 = (nint)typeof(LogRecorder);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v169 @ rdx_v24 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
					object obj7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ rax_v44+20]");
					object obj8 = (nint)0 + (nint)1;
				}
				goto IL_0382;
			}
		}
		goto IL_009c;
		IL_009c:
		nint num3 = (nint)typeof(LogRecorder);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v148 @ rdx_v21 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
		object obj9 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v41+1C]");
		object obj10 = (nint)0 + (nint)1;
		goto IL_0382;
		IL_0231:
		nint num4 = (nint)typeof(LogRecorder);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v418 @ rdx_v14 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v419 @ rax_v32+18]");
		object obj12 = (nint)0 + (nint)1;
		if (lockTaken)
		{
			Monitor.Exit(obj);
		}
		return;
		IL_0382:
		nint num5 = (nint)typeof(LogRecorder);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ rcx_v8 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
		object obj13 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v199 @ rax_v10+10]");
		bool flag2 = (nint)0 == 0;
		nint num6 = (nint)typeof(LogRecorder);
		if (!flag2)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v199 @ rax_v10+10]");
			if (((LogEntry)0).IsRepeatOf(type, message, stackTrace))
			{
				nint num7 = (nint)typeof(LogRecorder);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ rax_v36 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
				object obj14 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v334 @ rcx_v29+10]");
				((LogEntry)0).CountRepeat();
				goto IL_0231;
			}
			num6 = (nint)typeof(LogRecorder);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v308 @ rcx_v21 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
		object obj15 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ rax_v12+8]");
		object obj16 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ rax_v12+8]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ rdx_v4+20]");
			if ((nint)0 == 1000)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ rax_v12+8]");
				System.__Canon _Canon = ((Queue<System.__Canon>)0).Dequeue();
			}
			DateTime now = DateTime.Now;
			DateTime time = default;
			LogEntry logEntry = new LogEntry(type, message, stackTrace, time);
			nint num8 = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v441 @ rax_v18 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj17 = 0;
			nint num9 = (nint)typeof(LogRecorder);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v377 @ rdx_v8 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
			object obj18 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v379 @ rax_v21+8]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v379 @ rax_v21+8]");
				nint num10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v379 @ rax_v21+10]");
				((Queue<System.__Canon>)num10).Enqueue((System.__Canon)0);
				goto IL_0231;
			}
			throw new NullReferenceException();
		}
		throw new NullReferenceException();
	}

	private static void CountMessage(LogType type)
	{
		//IL_00aa: Expected I, but got Obj
		//IL_0134: Expected Obj, but got I
		//IL_014a: Expected Obj, but got I
		//IL_0013: Expected Obj, but got I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0097: Expected I, but got Obj
		//IL_0108: Expected Obj, but got I
		//IL_011e: Expected Obj, but got I
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_0084: Expected I, but got Obj
		//IL_00dc: Expected Obj, but got I
		//IL_00f2: Expected Obj, but got I
		bool flag = type == LogType.Error;
		if (!flag)
		{
			object obj = type - 1;
			if (!flag)
			{
				object obj2 = obj - 1;
				if (flag)
				{
					nint num = (nint)typeof(LogRecorder);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rdx_v5 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ rax_v6+20]");
					object obj4 = (nint)0 + (nint)1;
					return;
				}
				object obj5 = obj2 - 1;
				if (flag || (nint)obj5 != 1)
				{
					nint num2 = (nint)typeof(LogRecorder);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rdx_v8 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v9+24]");
					object obj7 = (nint)0 + (nint)1;
					return;
				}
			}
		}
		nint num3 = (nint)typeof(LogRecorder);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rdx_v2 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
		object obj8 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rax_v3+1C]");
		object obj9 = (nint)0 + (nint)1;
	}

	static LogRecorder()
	{
		//IL_0050: Expected I, but got Obj
		//IL_0060: Expected Obj, but got I
		//IL_0022: Expected I, but got Obj
		//IL_0032: Expected Obj, but got I
		object obj = new object();
		nint num = (nint)typeof(LogRecorder);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v4 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
		object obj2 = 0;
		obj2 = obj;
		Queue<LogEntry> queue = new Queue<LogEntry>();
		nint num2 = (nint)typeof(LogRecorder);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v9 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
		object obj3 = 0;
	}
}
