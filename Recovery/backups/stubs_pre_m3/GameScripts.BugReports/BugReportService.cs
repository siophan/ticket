using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Core.States;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.AnalyticsService.CubequadAnalytics.Client;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SaveGameService;
using UnityEngine;

namespace GameScripts.BugReports
{
	public class BugReportService : IBugReportService, IService, IInjectable
	{
		private readonly struct ReportFile
		{
			public string EntryName { get; }

			public string SourcePath { get; }

			public bool IsLog { get; }

			public ReportFile(string entryName, string sourcePath, bool isLog)
			{
				EntryName = null;
				SourcePath = null;
				IsLog = false;
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass32_0
		{
			public string path;

			public string summary;

			public string recordedLog;

			public byte[] screenshotBytes;

			public List<ReportFile> files;

			public long logTailBytes;

			internal void _003CSaveReport_003Eb__0()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass33_0
		{
			public string reportPath;

			internal byte[] _003CSendReport_003Eb__0()
			{
				return null;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CKeepThisFrame_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public CancellationToken cancellationToken;

			public BugReportService _003C_003E4__this;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSaveReport_003Ed__32 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

			public BugReportService _003C_003E4__this;

			public string note;

			public CancellationToken cancellationToken;

			private _003C_003Ec__DisplayClass32_0 _003C_003E8__1;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendReport_003Ed__33 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public string reportPath;

			public CancellationToken cancellationToken;

			public BugReportService _003C_003E4__this;

			public string note;

			private _003C_003Ec__DisplayClass33_0 _003C_003E8__1;

			private UniTask<byte[]>.Awaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const string ReportsFolderName = "BugReports";

		private const string ReportNamePrefix = "Report ";

		private const string SessionMarkerName = "Session.running";

		private readonly Dictionary<string, int> cheatsUsed;

		private readonly List<LogEntry> entries;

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

		public bool CanSend => false;

		public bool DidLastSessionEndUnexpectedly { get; private set; }

		public string ReportsFolder => null;

		private static string SessionMarkerPath => null;

		[Inject]
		private void Construct(IConfigsProvider configsProvider, GameStateMachine gameStateMachine, IPlayerProgressService playerProgressService, ICurrencyService currencyService, SaveGameService saveGameService, IAnalyticsService analyticsService)
		{
		}

		private void MarkSessionRunning()
		{
		}

		private static void RemoveSessionMarker()
		{
		}

		[AsyncStateMachine(typeof(_003CKeepThisFrame_003Ed__30))]
		public UniTask KeepThisFrame(CancellationToken cancellationToken)
		{
			return default;
		}

		public void NoteCheat(string cheat)
		{
		}

		[AsyncStateMachine(typeof(_003CSaveReport_003Ed__32))]
		public UniTask<string> SaveReport(string note, CancellationToken cancellationToken)
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CSendReport_003Ed__33))]
		public UniTask SendReport(string reportPath, string note, CancellationToken cancellationToken)
		{
			return default;
		}

		public void OpenReportsFolder()
		{
		}

		public string WriteSummary(string note)
		{
			return null;
		}

		private string DescribeBuild()
		{
			return null;
		}

		private static string DescribeScreen()
		{
			return null;
		}

		private string DescribeScreenshot()
		{
			return null;
		}

		private string DescribeProgress()
		{
			return null;
		}

		private string DescribeAnalyticsId()
		{
			return null;
		}

		private string DescribeCheats()
		{
			return null;
		}

		private void AppendProblems(StringBuilder summary)
		{
		}

		private string WriteRecordedLog()
		{
			return null;
		}

		private static void AppendEntry(StringBuilder text, LogEntry entry)
		{
		}

		private string WriteDiscordMessage(string note)
		{
			return null;
		}

		private List<ReportFile> CollectFiles()
		{
			return null;
		}

		private static void CollectCrashFiles(List<ReportFile> files)
		{
		}

		private byte[] GetScreenshotJpg()
		{
			return null;
		}

		private string GetFreeReportPath()
		{
			return null;
		}

		private void DeleteOldReports()
		{
		}

		private static void WriteZip(string path, string summary, string recordedLog, byte[] screenshot, List<ReportFile> files, long logTailBytes)
		{
		}

		private static void AddText(ZipArchive zip, string entryName, string text)
		{
		}

		private static void AddBytes(ZipArchive zip, string entryName, byte[] bytes)
		{
		}

		private static void AddFile(ZipArchive zip, ReportFile file, long logTailBytes)
		{
		}

		private static void AppendLine(StringBuilder text, string label, string value)
		{
		}

		private static string FormatNumber(long number)
		{
			return null;
		}

		private static string FormatNumber(ulong number)
		{
			return null;
		}
	}
}
