using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace GameScripts.BugReports
{
	public static class LogRecorder
	{
		private const int Capacity = 1000;

		private static readonly object Gate = new object(); // [recovered]

		private static readonly Queue<LogEntry> entries = new Queue<LogEntry>(); // [recovered]

		private static LogEntry last;

		private static int version;

		private static int errorCount;

		private static int warningCount;

		private static int messageCount;

		// [recovered] the counters are read with a memory barrier (Volatile.Read)
		public static int Version => Volatile.Read(ref version);

		// [recovered]
		public static int ErrorCount => Volatile.Read(ref errorCount);

		// [recovered]
		public static int WarningCount => Volatile.Read(ref warningCount);

		// [recovered]
		public static int MessageCount => Volatile.Read(ref messageCount);

		public static DateTime SessionStart { get; private set; }

		public static int SeenErrorCount { get; private set; }

		// [recovered]
		public static bool HasUnseenErrors => ErrorCount > SeenErrorCount;

		// [recovered]
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void StartRecording()
		{
			Application.logMessageReceivedThreaded -= Record;
			lock (Gate)
			{
				entries.Clear();
				last = null;
				errorCount = 0;
				warningCount = 0;
				messageCount = 0;
				version++;
			}
			SessionStart = DateTime.Now;
			SeenErrorCount = 0;
			Application.logMessageReceivedThreaded += Record;
		}

		// [recovered]
		public static void MarkErrorsSeen()
		{
			SeenErrorCount = ErrorCount;
		}

		// [recovered]
		public static void CopyEntries(List<LogEntry> into)
		{
			lock (Gate)
			{
				into.Clear();
				into.AddRange(entries);
			}
		}

		// [recovered] (CountMessage is inlined here in the original build)
		private static void Record(string message, string stackTrace, LogType type)
		{
			lock (Gate)
			{
				CountMessage(type);
				if (last != null && last.IsRepeatOf(type, message, stackTrace))
				{
					last.CountRepeat();
				}
				else
				{
					if (entries.Count == Capacity)
					{
						entries.Dequeue();
					}
					last = new LogEntry(type, message, stackTrace, DateTime.Now);
					entries.Enqueue(last);
				}
				version++;
			}
		}

		// [recovered]
		private static void CountMessage(LogType type)
		{
			switch (type)
			{
			case LogType.Error:
			case LogType.Assert:
			case LogType.Exception:
				errorCount++;
				break;
			case LogType.Warning:
				warningCount++;
				break;
			default:
				messageCount++;
				break;
			}
		}
	}
}
