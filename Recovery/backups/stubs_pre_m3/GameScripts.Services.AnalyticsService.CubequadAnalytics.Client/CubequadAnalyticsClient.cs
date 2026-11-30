using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SaveGameService;
using GameScripts.Services.UpdateProvider;
using UnityEngine;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	public class CubequadAnalyticsClient
	{
		private readonly struct LoggedError
		{
			public readonly LogType Type;

			public readonly string Message;

			public readonly string Where;

			public LoggedError(LogType type, string message, string where)
			{
				Type = LogType.Error;
				Message = null;
				Where = null;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRunLoop_003Ed__87 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public CubequadAnalyticsClient _003C_003E4__this;

			public CancellationToken cancellationToken;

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
		private struct _003CSendBeforeQuitting_003Ed__93 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public CubequadAnalyticsClient _003C_003E4__this;

			private CancellationTokenSource _003Chold_003E5__2;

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
		private struct _003CSendWaiting_003Ed__90 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public CubequadAnalyticsClient _003C_003E4__this;

			public bool isIgnoringDelay;

			public CancellationToken cancellationToken;

			private CubequadSessionEvents _003Cbatch_003E5__2;

			private UniTask<CubequadAnalyticsSender.Outcome>.Awaiter _003C_003Eu__1;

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

		private const string PlayerRecordKey = "analytics";

		private const string MachineRecordKey = "analytics";

		private const string MachineFile = "Analytics.es3";

		private const string QueueFileName = "PendingEvents.json";

		private const int FpsBucketCount = 13;

		private static CubequadAnalyticsClient current;

		private readonly Dictionary<string, long> counters;

		private readonly Dictionary<string, object> gauges;

		private readonly HashSet<string> trackedThisRun;

		private readonly HashSet<string> reportedErrors;

		private readonly ConcurrentQueue<LoggedError> loggedErrors;

		private readonly int[] fpsHistogram;

		private CubequadAnalyticsConfig config;

		private GameScripts.Services.SaveGameService.SaveGameService saveGameService;

		private IUpdateProvider updateProvider;

		private CubequadAnalyticsQueue queue;

		private CubequadAnalyticsSender sender;

		private CubequadPlayerRecord playerRecord;

		private CubequadMachineRecord machineRecord;

		private CubequadSessionEnvelope envelope;

		private CancellationTokenSource loopCancellation;

		private Dictionary<string, object> sessionStartWaiting;

		private string previousSessionId;

		private bool hasPreviousSessionEnded;

		private bool isFirstLaunch;

		private bool isSendingEnabled;

		private bool isPlaying;

		private bool isSending;

		private bool isQuitting;

		private bool isQuitApproved;

		private string quitReason;

		private long nextSeq;

		private float focusedSeconds;

		private float playSeconds;

		private float heartbeatFocusedSeconds;

		private long playFrames;

		private double playFrameSeconds;

		private long slowFrames;

		private float secondSeconds;

		private int secondFrames;

		private int failedSends;

		private DateTime nextSendUtc;

		private int batchSize;

		private string scrubDataPath;

		private string scrubSavePath;

		private string scrubHomePath;

		private string scrubUserName;

		[CompilerGenerated]
		private Action m_OnHeartbeatDue;

		public bool IsReady { get; private set; }

		public string PlayerId => null;

		public float RunPlaytimeSeconds => 0f;

		private bool IsActive => false;

		private bool IsCollecting => false;

		public event Action OnHeartbeatDue
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(IConfigsProvider configsProvider, GameScripts.Services.SaveGameService.SaveGameService saveGameService, IUpdateProvider updateProvider)
		{
		}

		public void Initialize(string edition, bool hasProgress)
		{
		}

		public void EnableSending()
		{
		}

		public void DisableSending()
		{
		}

		public void StartSession(Dictionary<string, object> gameFields)
		{
		}

		public void StartNewRun(bool hadProgress)
		{
		}

		public void StartPlayTime()
		{
		}

		public void StopPlayTime()
		{
		}

		public void NoteQuitReason(string reason)
		{
		}

		public void Track(string eventName, Dictionary<string, object> properties = null)
		{
		}

		public void TrackOncePerRun(string eventName, Dictionary<string, object> properties = null)
		{
		}

		public void Count(string counter, long amount = 1L)
		{
		}

		public void SetGauge(string gauge, object value)
		{
		}

		private void LoadRecords(bool hasProgress)
		{
		}

		private void SavePlayerRecord()
		{
		}

		private void SaveMachineRecord()
		{
		}

		private void ForgetQueue()
		{
		}

		private void Subscribe()
		{
		}

		private void Unsubscribe()
		{
		}

		private void SaveOnGameSave()
		{
		}

		private void Update()
		{
		}

		private void CountTime()
		{
		}

		private void CountFrame()
		{
		}

		private void StartLoop()
		{
		}

		private void StopLoop()
		{
		}

		[AsyncStateMachine(typeof(_003CRunLoop_003Ed__87))]
		private UniTaskVoid RunLoop(CancellationToken cancellationToken)
		{
			return default;
		}

		private void SendSoon()
		{
		}

		private void TrackHeartbeat(bool isFinal)
		{
		}

		[AsyncStateMachine(typeof(_003CSendWaiting_003Ed__90))]
		private UniTask SendWaiting(bool isIgnoringDelay, CancellationToken cancellationToken)
		{
			return default;
		}

		private static bool OnWantsToQuit()
		{
			return false;
		}

		private bool HoldQuitToSend()
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CSendBeforeQuitting_003Ed__93))]
		private UniTaskVoid SendBeforeQuitting()
		{
			return default;
		}

		private void EndSession()
		{
		}

		private static void OnQuitting()
		{
		}

		private void Shutdown()
		{
		}

		private static void OnLogMessage(string message, string stackTrace, LogType type)
		{
		}

		private void ReportLoggedErrors()
		{
		}

		private string Scrub(string text)
		{
			return null;
		}

		private static string ReplaceIfAny(string text, string value, string replacement)
		{
			return null;
		}

		private static string FirstLine(string text)
		{
			return null;
		}

		private static uint Fnv1a(string text)
		{
			return 0u;
		}

		private static string NewId()
		{
			return null;
		}
	}
}
