using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.BugReports;

public class BugReportsConfig : ScriptableObject, IConfig
{
	public string ReportEndpointUrl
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

	public int ReportsKept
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

	public int ScreenshotQuality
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

	public int LogTailKilobytes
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

	public int SummaryProblemCount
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

	public BugReportsConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839292AE]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		ReportEndpointUrl__BackingField = "https://cubequad.net/analytics/php/report.php";
		ReportsKept__BackingField = 20;
		ScreenshotQuality__BackingField = 80;
		LogTailKilobytes__BackingField = 3072;
		SummaryProblemCount__BackingField = 20;
		base._002Ector();
	}
}
