using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.BugReports
{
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

		public static int Version => 0;

		public static int ErrorCount => 0;

		public static int WarningCount => 0;

		public static int MessageCount => 0;

		public static DateTime SessionStart { get; private set; }

		public static int SeenErrorCount { get; private set; }

		public static bool HasUnseenErrors => false;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void StartRecording()
		{
		}

		public static void MarkErrorsSeen()
		{
		}

		public static void CopyEntries(List<LogEntry> into)
		{
		}

		private static void Record(string message, string stackTrace, LogType type)
		{
		}

		private static void CountMessage(LogType type)
		{
		}
	}
}
