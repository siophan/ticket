using System;
using UnityEngine;

namespace GameScripts.BugReports
{
	public class LogEntry
	{
		public LogType Type { get; }

		public string Message { get; }

		public string StackTrace { get; }

		public DateTime Time { get; }

		public int RepeatCount { get; private set; }

		public bool IsError => false;

		public bool IsWarning => false;

		public LogEntry(LogType type, string message, string stackTrace, DateTime time)
		{
		}

		public bool IsRepeatOf(LogType type, string message, string stackTrace)
		{
			return false;
		}

		public void CountRepeat()
		{
		}
	}
}
