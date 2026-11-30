using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Core.States;
using GameScripts.Currency.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.AnalyticsService.CubequadAnalytics.Client;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SaveGameService;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameScripts.BugReports
{
	public class BugReportService : IBugReportService, IService, IInjectable
	{
		private readonly struct ReportFile
		{
			public string EntryName { get; }

			public string SourcePath { get; }

			public bool IsLog { get; }

			// [recovered]
			public ReportFile(string entryName, string sourcePath, bool isLog)
			{
				EntryName = entryName;
				SourcePath = sourcePath;
				IsLog = isLog;
			}
		}

		private const string ReportsFolderName = "BugReports";

		private const string ReportNamePrefix = "Report ";

		private const string SessionMarkerName = "Session.running";

		private readonly Dictionary<string, int> cheatsUsed = new Dictionary<string, int>(); // [recovered]

		private readonly List<LogEntry> entries = new List<LogEntry>(); // [recovered]

		private BugReportsConfig config;

		private CubequadAnalyticsConfig analyticsConfig;

		private GameConfig gameConfig;

		private GameStateMachine gameStateMachine;

		private IPlayerProgressService playerProgressService;

		private ICurrencyService currencyService;

		private SaveGameService saveGameService;

		private IAnalyticsService analyticsService;

		private Texture2D screenshot;

		private byte[] screenshotJpg;

		private DateTime screenshotTakenAt;

		private bool isScreenshotSkippedForHdr;

		// [recovered]
		public bool CanSend => !string.IsNullOrWhiteSpace(config.ReportEndpointUrl) && !string.IsNullOrWhiteSpace(analyticsConfig.GameId) && !string.IsNullOrWhiteSpace(analyticsConfig.IngestKey);

		public bool DidLastSessionEndUnexpectedly { get; private set; }

		// [recovered]
		public string ReportsFolder => Path.Combine(Application.persistentDataPath, ReportsFolderName);

		// [recovered]
		private static string SessionMarkerPath => Path.Combine(Application.persistentDataPath, SessionMarkerName);

		// [recovered] (MarkSessionRunning is inlined here in the original build)
		[Inject]
		private void Construct(IConfigsProvider configsProvider, GameStateMachine gameStateMachine, IPlayerProgressService playerProgressService, ICurrencyService currencyService, SaveGameService saveGameService, IAnalyticsService analyticsService)
		{
			config = configsProvider.GetConfig<BugReportsConfig>();
			analyticsConfig = configsProvider.GetConfig<CubequadAnalyticsConfig>();
			gameConfig = configsProvider.GetConfig<GameConfig>();
			this.gameStateMachine = gameStateMachine;
			this.playerProgressService = playerProgressService;
			this.currencyService = currencyService;
			this.saveGameService = saveGameService;
			this.analyticsService = analyticsService;
			MarkSessionRunning();
		}

		// [recovered] a marker file that survives only a crash or forced close
		private void MarkSessionRunning()
		{
			DidLastSessionEndUnexpectedly = File.Exists(SessionMarkerPath);
			File.WriteAllText(SessionMarkerPath, DateTime.Now.ToString("o", CultureInfo.InvariantCulture));
			Application.quitting -= RemoveSessionMarker;
			Application.quitting += RemoveSessionMarker;
		}

		// [recovered]
		private static void RemoveSessionMarker()
		{
			File.Delete(SessionMarkerPath);
		}

		// [recovered] grabs the screen at the end of the frame (skipped while HDR output is on)
		public async UniTask KeepThisFrame(CancellationToken cancellationToken)
		{
#pragma warning disable CS0618 // the original calls the obsolete overload
			await UniTask.WaitForEndOfFrame(cancellationToken);
#pragma warning restore CS0618
			if ((bool)screenshot)
			{
				UnityEngine.Object.Destroy(screenshot);
			}
			isScreenshotSkippedForHdr = HDROutputSettings.main.active;
			screenshot = isScreenshotSkippedForHdr ? null : ScreenCapture.CaptureScreenshotAsTexture();
			screenshotJpg = null;
			screenshotTakenAt = DateTime.Now;
		}

		// [recovered]
		public void NoteCheat(string cheat)
		{
			cheatsUsed.TryGetValue(cheat, out int count);
			cheatsUsed[cheat] = count + 1;
			analyticsService.SendCheatUsed(cheat);
		}

		// [recovered] (WriteRecordedLog and GetScreenshotJpg are inlined here in the original build)
		public async UniTask<string> SaveReport(string note, CancellationToken cancellationToken)
		{
			saveGameService.SaveAll();
			string summary = WriteSummary(note);
			string recordedLog = Application.isEditor ? WriteRecordedLog() : null;
			List<ReportFile> files = CollectFiles();
			byte[] screenshotBytes = GetScreenshotJpg();
			string path = GetFreeReportPath();
			long logTailBytes = config.LogTailKilobytes << 10;
			await UniTask.RunOnThreadPool(() => WriteZip(path, summary, recordedLog, screenshotBytes, files, logTailBytes), configureAwait: true, cancellationToken);
			DeleteOldReports();
			return path;
		}

		// [recovered]
		public async UniTask SendReport(string reportPath, string note, CancellationToken cancellationToken)
		{
			byte[] file = await UniTask.RunOnThreadPool(() => File.ReadAllBytes(reportPath), configureAwait: true, cancellationToken);
			string message = WriteDiscordMessage(note);
			await BugReportEndpoint.Post(config.ReportEndpointUrl, analyticsConfig.GameId, analyticsConfig.IngestKey, message, Path.GetFileName(reportPath), file, cancellationToken);
		}

		// [recovered]
		public void OpenReportsFolder()
		{
			Directory.CreateDirectory(ReportsFolder);
			Application.OpenURL(new Uri(ReportsFolder + Path.DirectorySeparatorChar).AbsoluteUri);
		}

		// [recovered] (the Describe*/AppendProblems/AppendLine helpers are inlined here in the original build)
		public string WriteSummary(string note)
		{
			DateTime now = DateTime.Now;
			StringBuilder summary = new StringBuilder();
			summary.AppendLine("100,000 TICKETS BUG REPORT");
			AppendLine(summary, "Saved", string.Format("{0:yyyy-MM-dd HH:mm:ss} (UTC{1:zzz})", now, now));
			AppendLine(summary, "Game", DescribeBuild());
			AppendLine(summary, "System", string.Format("{0} ({1}), {2} x{3}, {4} MB RAM", SystemInfo.operatingSystem, SystemInfo.deviceModel, SystemInfo.processorType, SystemInfo.processorCount, SystemInfo.systemMemorySize));
			AppendLine(summary, "Graphics", string.Format("{0}, {1} ({2}), {3} MB", SystemInfo.graphicsDeviceName, SystemInfo.graphicsDeviceType, SystemInfo.graphicsDeviceVersion, SystemInfo.graphicsMemorySize));
			AppendLine(summary, "Screen", DescribeScreen());
			TimeSpan sinceLaunch = now - LogRecorder.SessionStart;
			string sceneName = SceneManager.GetActiveScene().name;
			object state = gameStateMachine.CurrentState?.GetType().Name ?? "none";
			AppendLine(summary, "Session", string.Format("{0:hh\\:mm\\:ss} since launch, scene {1}, state {2}", sinceLaunch, sceneName, state));
			AppendLine(summary, "Screenshot", DescribeScreenshot());
			AppendLine(summary, "Last run", DidLastSessionEndUnexpectedly ? "ended unexpectedly: a crash or a forced close; its log is Player-prev.log" : "quit normally");
			AppendLine(summary, "Progress", DescribeProgress());
			AppendLine(summary, "Cheats", DescribeCheats());
			AppendLine(summary, "Analytics", DescribeAnalyticsId());
			AppendLine(summary, "Log", string.Format("errors {0}, warnings {1}, messages {2}", LogRecorder.ErrorCount, LogRecorder.WarningCount, LogRecorder.MessageCount));
			summary.AppendLine();
			summary.AppendLine("Note");
			summary.AppendLine(string.IsNullOrWhiteSpace(note) ? "(none)" : note.Trim());
			AppendProblems(summary);
			return summary.ToString();
		}

		// [recovered] " demo" is a fixed part of the string in this (demo) build
		private string DescribeBuild()
		{
			string kind = Application.isEditor ? "editor" : (Debug.isDebugBuild ? "development build" : "release build");
			string build = Application.isEditor ? string.Empty : (", build " + Application.buildGUID);
			return string.Concat(new string[7]
			{
				Application.version,
				" demo",
				", ",
				kind,
				", Unity ",
				Application.unityVersion,
				build
			});
		}

		// [recovered]
		private static string DescribeScreen()
		{
			Resolution resolution = Screen.currentResolution;
			string[] qualityNames = QualitySettings.names;
			int qualityLevel = QualitySettings.GetQualityLevel();
			return string.Format("{0} x {1} @ {2:0.#} Hz, {3}, window {4} x {5}, quality {6}, vSync {7}, FPS cap {8}", resolution.width, resolution.height, resolution.refreshRateRatio.value, Screen.fullScreenMode, Screen.width, Screen.height, qualityNames[qualityLevel], QualitySettings.vSyncCount, Application.targetFrameRate);
		}

		// [recovered]
		private string DescribeScreenshot()
		{
			if ((bool)screenshot)
			{
				return string.Format("taken {0:HH:mm:ss}, as the last pause or debug menu opened", screenshotTakenAt);
			}
			if (!isScreenshotSkippedForHdr)
			{
				return "none";
			}
			return string.Format("skipped at {0:HH:mm:ss}, as the last pause or debug menu opened: HDR output was on, and Unity can't capture an HDR screen", screenshotTakenAt);
		}

		// [recovered] upgrade nodes = sum of upgrade levels; tickets paid = TicketRooms.PaidTicketCount (inlined sum)
		private string DescribeProgress()
		{
			PlayerProgress progress = playerProgressService.PlayerProgress;
			if (progress == null)
			{
				return "not loaded";
			}
			ulong bills = currencyService.TryGetCurrency(CurrencyId.Bills, out GameScripts.Currency.Common.Currency currency) ? currency.Amount : 0uL;
			int upgradeNodes = 0;
			for (int i = 0; i < progress.Upgrades.Levels.Count; i++)
			{
				upgradeNodes += progress.Upgrades.Levels[i].Level;
			}
			int ticketsPaid = progress.TicketRooms.PaidTicketCount;
			string vault = progress.Vault.IsOpen ? "open" : "closed";
			return string.Format("{0} Bills, {1} upgrade nodes, {2} tickets paid, {3} notes found ({4} read), vault {5}", FormatNumber(bills), upgradeNodes, FormatNumber((long)ticketsPaid), progress.StoryNotes.HandedOutCount, progress.StoryNotes.ReadCount, vault);
		}

		// [recovered]
		private string DescribeAnalyticsId()
		{
			if (string.IsNullOrEmpty(analyticsService.PlayerId))
			{
				return "none";
			}
			return analyticsService.PlayerId;
		}

		// [recovered]
		private string DescribeCheats()
		{
			if (cheatsUsed.Count == 0)
			{
				return "none";
			}
			StringBuilder text = new StringBuilder();
			foreach (KeyValuePair<string, int> pair in cheatsUsed)
			{
				if (text.Length > 0)
				{
					text.Append("; ");
				}
				text.Append(pair.Key).Append(" x").Append(pair.Value);
			}
			return text.ToString();
		}

		// [recovered] newest first, up to SummaryProblemCount errors/warnings
		private void AppendProblems(StringBuilder summary)
		{
			LogRecorder.CopyEntries(entries);
			summary.AppendLine();
			summary.AppendLine("Latest errors and warnings, newest first");
			int shown = 0;
			for (int i = entries.Count - 1; i >= 0; i--)
			{
				if (shown >= config.SummaryProblemCount)
				{
					break;
				}
				LogEntry entry = entries[i];
				if (entry.IsError || entry.IsWarning)
				{
					summary.AppendLine();
					AppendEntry(summary, entry);
					shown++;
				}
			}
			if (shown == 0)
			{
				summary.AppendLine("(none)");
			}
		}

		// [recovered]
		private string WriteRecordedLog()
		{
			LogRecorder.CopyEntries(entries);
			StringBuilder text = new StringBuilder();
			for (int i = 0; i < entries.Count; i++)
			{
				AppendEntry(text, entries[i]);
			}
			return text.ToString();
		}

		// [recovered]
		private static void AppendEntry(StringBuilder text, LogEntry entry)
		{
			text.Append('[').Append(entry.Time.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture)).Append("] ").Append(entry.Type);
			if (entry.RepeatCount > 1)
			{
				text.Append(" x").Append(entry.RepeatCount);
			}
			text.AppendLine();
			text.AppendLine(entry.Message.TrimEnd());
			if (entry.StackTrace.Length > 0)
			{
				text.AppendLine(entry.StackTrace.TrimEnd());
			}
		}

		// [recovered] the message posted with the report (Discord markdown)
		private string WriteDiscordMessage(string note)
		{
			StringBuilder text = new StringBuilder();
			text.Append("**Bug report**, ").Append(DescribeBuild()).AppendLine();
			text.Append(SystemInfo.operatingSystem).Append(", ").Append(SystemInfo.graphicsDeviceName).Append(", scene ").Append(SceneManager.GetActiveScene().name);
			text.Append(", errors ").Append(LogRecorder.ErrorCount).Append(", warnings ").Append(LogRecorder.WarningCount).AppendLine();
			text.Append("Analytics ID ").Append(DescribeAnalyticsId()).AppendLine();
			if (!string.IsNullOrWhiteSpace(note))
			{
				string[] lines = note.Trim().Split('\n');
				foreach (string line in lines)
				{
					text.Append("> ").AppendLine(line.TrimEnd());
				}
			}
			return text.ToString();
		}

		// [recovered]
		private List<ReportFile> CollectFiles()
		{
			List<ReportFile> files = new List<ReportFile>();
			if (!Application.isEditor && !string.IsNullOrEmpty(Application.consoleLogPath))
			{
				string logFolder = Path.GetDirectoryName(Application.consoleLogPath) ?? string.Empty;
				files.Add(new ReportFile("Player.log", Application.consoleLogPath, isLog: true));
				files.Add(new ReportFile("Player-prev.log", Path.Combine(logFolder, "Player-prev.log"), isLog: true));
			}
			string saveFolder = Path.GetDirectoryName(new ES3Settings().FullPath);
			if (Directory.Exists(saveFolder))
			{
				string[] saveFiles = Directory.GetFiles(saveFolder, "*.es3", SearchOption.TopDirectoryOnly);
				foreach (string saveFile in saveFiles)
				{
					files.Add(new ReportFile("Save/" + Path.GetFileName(saveFile), saveFile, isLog: false));
				}
			}
			if (DidLastSessionEndUnexpectedly)
			{
				CollectCrashFiles(files);
			}
			return files;
		}

		// [recovered] newest Unity crash folder (Windows) and newest macOS diagnostic report
		private static void CollectCrashFiles(List<ReportFile> files)
		{
			string crashesFolder = Path.Combine(Path.GetTempPath(), Application.companyName, Application.productName, "Crashes");
			if (Directory.Exists(crashesFolder))
			{
				DirectoryInfo[] crashes = new DirectoryInfo(crashesFolder).GetDirectories("Crash_*");
				if (crashes.Length != 0)
				{
					Array.Sort(crashes, (DirectoryInfo a, DirectoryInfo b) => b.LastWriteTimeUtc.CompareTo(a.LastWriteTimeUtc));
					FileInfo[] crashFiles = crashes[0].GetFiles();
					foreach (FileInfo crashFile in crashFiles)
					{
						files.Add(new ReportFile("Crash/" + crashFile.Name, crashFile.FullName, isLog: false));
					}
				}
			}
			string diagnosticReports = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Library", "Logs", "DiagnosticReports");
			if (Application.platform != RuntimePlatform.OSXPlayer || !Directory.Exists(diagnosticReports))
			{
				return;
			}
			FileInfo[] reports = new DirectoryInfo(diagnosticReports).GetFiles(Application.productName + "*");
			if (reports.Length != 0)
			{
				Array.Sort(reports, (FileInfo a, FileInfo b) => b.LastWriteTimeUtc.CompareTo(a.LastWriteTimeUtc));
				files.Add(new ReportFile("Crash/" + reports[0].Name, reports[0].FullName, isLog: false));
			}
		}

		// [recovered]
		private byte[] GetScreenshotJpg()
		{
			if (screenshotJpg == null && (bool)screenshot)
			{
				screenshotJpg = screenshot.EncodeToJPG(config.ScreenshotQuality);
			}
			return screenshotJpg;
		}

		// [recovered]
		private string GetFreeReportPath()
		{
			string name = string.Format("{0}{1:yyyy-MM-dd HH-mm-ss}", ReportNamePrefix, DateTime.Now);
			string path = Path.Combine(ReportsFolder, name + ".zip");
			int number = 2;
			while (File.Exists(path))
			{
				path = Path.Combine(ReportsFolder, string.Format("{0} ({1}).zip", name, number));
				number++;
			}
			return path;
		}

		// [recovered] keeps the newest ReportsKept reports
		private void DeleteOldReports()
		{
			FileInfo[] reports = new DirectoryInfo(ReportsFolder).GetFiles("Report *.zip");
			if (reports.Length > config.ReportsKept)
			{
				Array.Sort(reports, (FileInfo a, FileInfo b) => b.CreationTimeUtc.CompareTo(a.CreationTimeUtc));
				for (int i = config.ReportsKept; i < reports.Length; i++)
				{
					reports[i].Delete();
				}
			}
		}

		// [recovered] runs on the thread pool
		private static void WriteZip(string path, string summary, string recordedLog, byte[] screenshot, List<ReportFile> files, long logTailBytes)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path) ?? string.Empty);
			using FileStream stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
			using ZipArchive zip = new ZipArchive(stream, ZipArchiveMode.Create);
			AddText(zip, "Summary.txt", summary);
			if (recordedLog != null)
			{
				AddText(zip, "Log.txt", recordedLog);
			}
			if (screenshot != null)
			{
				AddBytes(zip, "Screenshot.jpg", screenshot);
			}
			for (int i = 0; i < files.Count; i++)
			{
				AddFile(zip, files[i], logTailBytes);
			}
		}

		// [recovered]
		private static void AddText(ZipArchive zip, string entryName, string text)
		{
			AddBytes(zip, entryName, Encoding.UTF8.GetBytes(text));
		}

		// [recovered]
		private static void AddBytes(ZipArchive zip, string entryName, byte[] bytes)
		{
			using Stream stream = zip.CreateEntry(entryName).Open();
			stream.Write(bytes, 0, bytes.Length);
		}

		// [recovered] logs longer than logTailBytes keep only their tail, with a notice in front
		private static void AddFile(ZipArchive zip, ReportFile file, long logTailBytes)
		{
			if (!File.Exists(file.SourcePath))
			{
				return;
			}
			using FileStream source = new FileStream(file.SourcePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			using Stream target = zip.CreateEntry(file.EntryName).Open();
			if (file.IsLog && source.Length > logTailBytes)
			{
				byte[] notice = Encoding.UTF8.GetBytes(string.Format("[The first {0} bytes of this log are left out.]\n", source.Length - logTailBytes));
				target.Write(notice, 0, notice.Length);
				source.Seek(-logTailBytes, SeekOrigin.End);
			}
			source.CopyTo(target);
		}

		// [recovered]
		private static void AppendLine(StringBuilder text, string label, string value)
		{
			text.Append(label.PadRight(11)).AppendLine(value);
		}

		// [recovered]
		private static string FormatNumber(long number)
		{
			return number.ToString("N0", CultureInfo.InvariantCulture);
		}

		// [recovered]
		private static string FormatNumber(ulong number)
		{
			return number.ToString("N0", CultureInfo.InvariantCulture);
		}
	}
}
