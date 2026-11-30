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

		public int RepeatCount { get; private set; } = 1; // [recovered]

		// [recovered]
		public bool IsError => Type == LogType.Error || Type == LogType.Assert || Type == LogType.Exception;

		// [recovered]
		public bool IsWarning => Type == LogType.Warning;

		// [recovered]
		public LogEntry(LogType type, string message, string stackTrace, DateTime time)
		{
			Type = type;
			Message = message ?? string.Empty;
			StackTrace = stackTrace ?? string.Empty;
			Time = time;
		}

		// [recovered]
		public bool IsRepeatOf(LogType type, string message, string stackTrace)
		{
			return Type == type && string.Equals(Message, message) && string.Equals(StackTrace, stackTrace);
		}

		// [recovered]
		public void CountRepeat()
		{
			RepeatCount++;
		}
	}
}
