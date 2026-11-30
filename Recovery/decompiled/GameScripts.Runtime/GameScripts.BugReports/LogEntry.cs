using System;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.BugReports;

public class LogEntry
{
	private readonly LogType Type__BackingField;

	private int RepeatCount__BackingField = 1;

	public LogType Type => Type__BackingField;

	public string Message => field;

	public string StackTrace => field;

	public DateTime Time => field;

	public int RepeatCount
	{
		get
		{
			return RepeatCount__BackingField;
		}
		private set
		{
			RepeatCount__BackingField = value;
		}
	}

	public bool IsError
	{
		get
		{
			if (Type__BackingField > LogType.Assert && Type__BackingField != LogType.Exception)
			{
				return false;
			}
			return true;
		}
	}

	public bool IsWarning
	{
		get
		{
			//IL_0010: Expected Obj, but got I4
			object obj = Type__BackingField - 2;
			return obj == null;
		}
	}

	public LogEntry(LogType type, string message, string stackTrace, DateTime time)
	{
		//IL_0051: Expected I, but got Obj
		//IL_0061: Expected Obj, but got I
		//IL_007c: Expected I, but got Obj
		//IL_008c: Expected Obj, but got I
		Type__BackingField = type;
		bool flag = message != null;
		string text = message;
		if (!flag)
		{
			nint num = (nint)typeof(string);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rax_v8 (Il2CppClass<System.String>)+98]");
			object obj = 0;
			text = (string)obj;
		}
		Message = text;
		bool flag2 = stackTrace != null;
		string text2 = stackTrace;
		if (!flag2)
		{
			nint num2 = (nint)typeof(string);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v7 (Il2CppClass<System.String>)+98]");
			object obj2 = 0;
			text2 = (string)obj2;
		}
		StackTrace = text2;
		DateTime dateTime = default;
		Time = dateTime;
	}

	public bool IsRepeatOf(LogType type, string message, string stackTrace)
	{
		if (Type__BackingField == type)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
			object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
				bool result = default;
				return result;
			}
		}
		return false;
	}

	public void CountRepeat()
	{
		int num = RepeatCount__BackingField + 1;
		RepeatCount__BackingField = num;
	}
}
