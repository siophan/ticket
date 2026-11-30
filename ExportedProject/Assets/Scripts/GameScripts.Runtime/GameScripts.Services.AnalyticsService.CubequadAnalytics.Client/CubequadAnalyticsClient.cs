using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SaveGameService;
using GameScripts.Services.UpdateProvider;
using UnityEngine;
using UnityEngine.Profiling;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	public class CubequadAnalyticsClient
	{
		private readonly struct LoggedError
		{
			public readonly LogType Type;

			public readonly string Message;

			public readonly string Where;

			// [recovered]
			public LoggedError(LogType type, string message, string where)
			{
				Type = type;
				Message = message ?? string.Empty;
				Where = where ?? string.Empty;
			}
		}

		private const string PlayerRecordKey = "analytics";

		private const string MachineRecordKey = "analytics";

		private const string MachineFile = "Analytics.es3";

		private const string QueueFileName = "PendingEvents.json";

		private const int FpsBucketCount = 13;

		private static CubequadAnalyticsClient current;

		// [recovered] field initializers from .ctor
		private readonly Dictionary<string, long> counters = new Dictionary<string, long>();

		private readonly Dictionary<string, object> gauges = new Dictionary<string, object>();

		private readonly HashSet<string> trackedThisRun = new HashSet<string>();

		private readonly HashSet<string> reportedErrors = new HashSet<string>();

		private readonly ConcurrentQueue<LoggedError> loggedErrors = new ConcurrentQueue<LoggedError>();

		private readonly int[] fpsHistogram = new int[FpsBucketCount];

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

		private long nextSeq = 1L; // [recovered]

		private float focusedSeconds;

		private float playSeconds;

		private float heartbeatFocusedSeconds = -1f; // [recovered]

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

		private Action m_OnHeartbeatDue;

		public bool IsReady { get; private set; }

		// [recovered]
		public string PlayerId => playerRecord?.PlayerId ?? string.Empty;

		// [recovered]
		public float RunPlaytimeSeconds => playerRecord?.RunPlaytimeSeconds ?? 0f;

		// [recovered] (unresolved call @1803F2540 = Application.isEditor)
		private bool IsActive
		{
			get
			{
				if (!config.HasPlatform)
				{
					return false;
				}
				if (!Application.isEditor)
				{
					return true;
				}
				return config.SendFromEditor;
			}
		}

		// [recovered]
		private bool IsCollecting => IsReady && isSendingEnabled && IsActive && !isQuitApproved;

		// [recovered]
		public event Action OnHeartbeatDue
		{
			add
			{
				m_OnHeartbeatDue = (Action)Delegate.Combine(m_OnHeartbeatDue, value);
			}
			remove
			{
				m_OnHeartbeatDue = (Action)Delegate.Remove(m_OnHeartbeatDue, value);
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, GameScripts.Services.SaveGameService.SaveGameService saveGameService, IUpdateProvider updateProvider)
		{
			config = configsProvider.GetConfig<CubequadAnalyticsConfig>();
			this.saveGameService = saveGameService;
			this.updateProvider = updateProvider;
		}

		// [recovered]
		public void Initialize(string edition, bool hasProgress)
		{
			current = this;
			scrubDataPath = Application.dataPath;
			scrubSavePath = Application.persistentDataPath;
			scrubHomePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
			scrubUserName = Environment.UserName;
			batchSize = config.MaxEventsPerRequest;
			LoadRecords(hasProgress);
			envelope = new CubequadSessionEnvelope
			{
				player = playerRecord.PlayerId,
				install = machineRecord.InstallId,
				session = NewId(),
				tzMinutes = (int)Math.Round(TimeZoneInfo.Local.GetUtcOffset(DateTime.Now).TotalMinutes),
				build = new CubequadBuild
				{
					kind = CubequadAnalyticsEnvironment.BuildKind(),
					edition = edition,
					version = Application.version,
					buildId = CubequadAnalyticsEnvironment.BuildId(),
					platform = Application.platform.ToString()
				}
			};
			machineRecord.LastSessionId = envelope.session;
			machineRecord.LastSessionEnded = false;
			SaveMachineRecord();
			string path = Path.Combine(Application.persistentDataPath, "Analytics", QueueFileName);
			queue = new CubequadAnalyticsQueue(path, config.MaxQueuedEvents);
			queue.Load();
			if (!isSendingEnabled || !IsActive)
			{
				ForgetQueue();
			}
			sender = new CubequadAnalyticsSender(config);
			Subscribe();
			IsReady = true;
			if (IsActive)
			{
				StartLoop();
			}
		}

		// [recovered]
		public void EnableSending()
		{
			if (isSendingEnabled)
			{
				return;
			}
			isSendingEnabled = true;
			if (sessionStartWaiting != null)
			{
				Dictionary<string, object> properties = sessionStartWaiting;
				sessionStartWaiting = null;
				Track("SessionStarted", properties);
				SendSoon();
			}
		}

		// [recovered]
		public void DisableSending()
		{
			isSendingEnabled = false;
			if (queue != null)
			{
				ForgetQueue();
			}
		}

		// [recovered]
		public void StartSession(Dictionary<string, object> gameFields)
		{
			Dictionary<string, object> dictionary = CubequadAnalyticsEnvironment.Collect();
			dictionary["bootS"] = Math.Round((double)Time.realtimeSinceStartup, 1);
			dictionary["firstLaunch"] = isFirstLaunch;
			dictionary["prevSession"] = previousSessionId ?? string.Empty;
			dictionary["prevEnded"] = hasPreviousSessionEnded;
			dictionary["runPre"] = playerRecord.RunStartedBeforeAnalytics;
			if (gameFields != null)
			{
				foreach (KeyValuePair<string, object> gameField in gameFields)
				{
					dictionary[gameField.Key] = gameField.Value;
				}
			}
			if (isSendingEnabled)
			{
				Track("SessionStarted", dictionary);
				SendSoon();
			}
			else
			{
				sessionStartWaiting = dictionary;
			}
		}

		// [recovered]
		public void StartNewRun(bool hadProgress)
		{
			if (hadProgress)
			{
				playerRecord.RunId = NewId();
			}
			playerRecord.RunPlaytimeSeconds = 0f;
			playerRecord.RunStartedBeforeAnalytics = false;
			trackedThisRun.Clear();
			SavePlayerRecord();
		}

		// [recovered]
		public void StartPlayTime()
		{
			isPlaying = true;
		}

		// [recovered]
		public void StopPlayTime()
		{
			isPlaying = false;
		}

		// [recovered]
		public void NoteQuitReason(string reason)
		{
			quitReason = reason;
		}

		// [recovered]
		public void Track(string eventName, Dictionary<string, object> properties = null)
		{
			if (IsCollecting)
			{
				CubequadEvent queuedEvent = new CubequadEvent
				{
					seq = nextSeq++,
					t = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
					run = playerRecord.RunId,
					name = eventName,
					pt = (long)playerRecord.RunPlaytimeSeconds,
					p = ((properties != null && properties.Count > 0) ? properties : null)
				};
				queue.Add(envelope, queuedEvent);
			}
		}

		// [recovered]
		public void TrackOncePerRun(string eventName, Dictionary<string, object> properties = null)
		{
			if (IsCollecting && trackedThisRun.Add(eventName))
			{
				Track(eventName, properties);
			}
		}

		// [recovered]
		public void Count(string counter, long amount = 1L)
		{
			counters.TryGetValue(counter, out var value);
			counters[counter] = value + amount;
		}

		// [recovered]
		public void SetGauge(string gauge, object value)
		{
			gauges[gauge] = value;
		}

		// [recovered]
		private void LoadRecords(bool hasProgress)
		{
			playerRecord = saveGameService.Load<CubequadPlayerRecord>(PlayerRecordKey, null);
			if (playerRecord == null || string.IsNullOrEmpty(playerRecord.PlayerId) || string.IsNullOrEmpty(playerRecord.RunId))
			{
				playerRecord = new CubequadPlayerRecord
				{
					PlayerId = NewId(),
					RunId = NewId(),
					RunStartedBeforeAnalytics = hasProgress
				};
				SavePlayerRecord();
			}
			machineRecord = (saveGameService.FileExists(MachineFile) ? saveGameService.Load<CubequadMachineRecord>(MachineRecordKey, null, MachineFile) : null);
			isFirstLaunch = machineRecord == null || string.IsNullOrEmpty(machineRecord.InstallId);
			if (isFirstLaunch)
			{
				machineRecord = new CubequadMachineRecord
				{
					InstallId = NewId()
				};
			}
			previousSessionId = machineRecord.LastSessionId;
			hasPreviousSessionEnded = machineRecord.LastSessionEnded;
		}

		// [recovered]
		private void SavePlayerRecord()
		{
			saveGameService.Save(PlayerRecordKey, playerRecord);
		}

		// [recovered]
		private void SaveMachineRecord()
		{
			saveGameService.Save(MachineRecordKey, machineRecord, MachineFile);
		}

		// [recovered]
		private void ForgetQueue()
		{
			queue.Clear();
			queue.Save();
			sessionStartWaiting = null;
		}

		// [recovered]
		private void Subscribe()
		{
			updateProvider.OnUpdate -= Update;
			updateProvider.OnUpdate += Update;
			saveGameService.OnSave -= SaveOnGameSave;
			saveGameService.OnSave += SaveOnGameSave;
			Application.wantsToQuit -= OnWantsToQuit;
			Application.wantsToQuit += OnWantsToQuit;
			Application.quitting -= OnQuitting;
			Application.quitting += OnQuitting;
			Application.logMessageReceivedThreaded -= OnLogMessage;
			Application.logMessageReceivedThreaded += OnLogMessage;
		}

		// [recovered]
		private void Unsubscribe()
		{
			updateProvider.OnUpdate -= Update;
			saveGameService.OnSave -= SaveOnGameSave;
			Application.wantsToQuit -= OnWantsToQuit;
			Application.quitting -= OnQuitting;
			Application.logMessageReceivedThreaded -= OnLogMessage;
		}

		// [recovered]
		private void SaveOnGameSave()
		{
			SavePlayerRecord();
			queue.Save();
		}

		// [recovered]
		private void Update()
		{
			CountTime();
			CountFrame();
			ReportLoggedErrors();
		}

		// [recovered]
		private void CountTime()
		{
			if (Application.isFocused)
			{
				focusedSeconds += Time.unscaledDeltaTime;
				if (isPlaying && Time.timeScale > 0f)
				{
					playSeconds += Time.unscaledDeltaTime;
					playerRecord.RunPlaytimeSeconds += Time.deltaTime;
				}
			}
		}

		// [recovered] (fps bucket = clamp((int)(frames / seconds / 10), 0, 12), constants from ISIL)
		private void CountFrame()
		{
			if (isPlaying && Application.isFocused)
			{
				float unscaledDeltaTime = Time.unscaledDeltaTime;
				playFrames++;
				playFrameSeconds += unscaledDeltaTime;
				if (unscaledDeltaTime >= config.SlowFrameSeconds)
				{
					slowFrames++;
				}
				secondSeconds += unscaledDeltaTime;
				secondFrames++;
				if (secondSeconds >= 1f)
				{
					int num = (int)((float)secondFrames / secondSeconds / 10f);
					if (num < 0)
					{
						num = 0;
					}
					else if (num > FpsBucketCount - 1)
					{
						num = FpsBucketCount - 1;
					}
					fpsHistogram[num]++;
					secondSeconds = 0f;
					secondFrames = 0;
				}
			}
		}

		// [recovered]
		private void StartLoop()
		{
			StopLoop();
			loopCancellation = new CancellationTokenSource();
			RunLoop(loopCancellation.Token).Forget();
		}

		// [recovered]
		private void StopLoop()
		{
			if (loopCancellation != null)
			{
				loopCancellation.Cancel();
				loopCancellation.Dispose();
				loopCancellation = null;
			}
		}

		// [recovered]
		private async UniTaskVoid RunLoop(CancellationToken cancellationToken)
		{
			while (!cancellationToken.IsCancellationRequested)
			{
				await UniTask.Delay(TimeSpan.FromSeconds(config.HeartbeatSeconds), DelayType.Realtime, PlayerLoopTiming.Update, cancellationToken);
				TrackHeartbeat(isFinal: false);
				queue.Save();
				await SendWaiting(isIgnoringDelay: false, cancellationToken);
			}
		}

		// [recovered]
		private void SendSoon()
		{
			if (loopCancellation != null)
			{
				SendWaiting(isIgnoringDelay: false, loopCancellation.Token).Forget();
			}
		}

		// [recovered] (non-final skip check is an inlined Mathf.Approximately)
		private void TrackHeartbeat(bool isFinal)
		{
			if (!isFinal && Mathf.Approximately(focusedSeconds, heartbeatFocusedSeconds))
			{
				return;
			}
			heartbeatFocusedSeconds = focusedSeconds;
			m_OnHeartbeatDue?.Invoke();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("focusedS", (long)focusedSeconds);
			dictionary.Add("playS", (long)playSeconds);
			dictionary.Add("runS", (long)playerRecord.RunPlaytimeSeconds);
			dictionary.Add("fpsAvg", (playFrameSeconds > 0.0) ? Math.Round((double)playFrames / playFrameSeconds, 1) : 0.0);
			dictionary.Add("slowFrames", slowFrames);
			dictionary.Add("fpsHist", string.Join(",", fpsHistogram));
			dictionary.Add("memAppMb", Profiler.GetTotalReservedMemoryLong() / 1048576);
			foreach (KeyValuePair<string, long> counter in counters)
			{
				dictionary[counter.Key] = counter.Value;
			}
			foreach (KeyValuePair<string, object> gauge in gauges)
			{
				dictionary[gauge.Key] = gauge.Value;
			}
			Track("Heartbeat", dictionary);
		}

		// [recovered]
		private async UniTask SendWaiting(bool isIgnoringDelay, CancellationToken cancellationToken)
		{
			if (isSending || !IsActive || !isSendingEnabled || (!isIgnoringDelay && DateTime.UtcNow < nextSendUtc))
			{
				return;
			}
			isSending = true;
			try
			{
				while (!cancellationToken.IsCancellationRequested)
				{
					CubequadSessionEvents batch = queue.PeekBatch(batchSize);
					if (batch == null)
					{
						break;
					}
					CubequadAnalyticsSender.Outcome outcome = await sender.Send(batch, cancellationToken);
					if (outcome == CubequadAnalyticsSender.Outcome.TooLarge && batch.events.Count > 1)
					{
						batchSize = Math.Max(1, batch.events.Count >> 1);
						continue;
					}
					if (outcome == CubequadAnalyticsSender.Outcome.TryLater)
					{
						failedSends++;
						double value = Math.Min((double)config.RetryDelaySeconds * Math.Pow(2.0, failedSends - 1), config.LongestRetryDelaySeconds);
						nextSendUtc = DateTime.UtcNow.AddSeconds(value);
						break;
					}
					queue.Remove(batch);
					queue.Save();
					failedSends = 0;
					batchSize = config.MaxEventsPerRequest;
				}
			}
			finally
			{
				isSending = false;
			}
		}

		// [recovered] (HoldQuitToSend inlined in the original)
		private static bool OnWantsToQuit()
		{
			if (current == null)
			{
				return true;
			}
			return current.HoldQuitToSend();
		}

		// [recovered] (unresolved call @1803F2540 = Application.isEditor)
		private bool HoldQuitToSend()
		{
			if (!isQuitApproved)
			{
				EndSession();
				if (IsCollecting && queue.EventCount != 0 && !Application.isEditor)
				{
					SendBeforeQuitting().Forget();
					return false;
				}
			}
			return true;
		}

		// [recovered] (finally body found in IL2CPP finally helper @1806BA160)
		private async UniTaskVoid SendBeforeQuitting()
		{
			using (CancellationTokenSource hold = new CancellationTokenSource())
			{
				hold.CancelAfter(TimeSpan.FromSeconds(config.QuitHoldSeconds));
				try
				{
					await UniTask.WaitUntil(() => !isSending, PlayerLoopTiming.Update, hold.Token);
					await SendWaiting(isIgnoringDelay: true, hold.Token);
				}
				finally
				{
					isQuitApproved = true;
					Application.Quit();
				}
			}
		}

		// [recovered] (unresolved call @1803F2540 = Application.isEditor)
		private void EndSession()
		{
			if (!isQuitting)
			{
				isQuitting = true;
				TrackHeartbeat(isFinal: true);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("how", quitReason ?? (Application.isEditor ? "EditorStop" : "WindowClosed"));
				Track("SessionEnded", dictionary);
				queue.Save();
			}
		}

		// [recovered]
		private static void OnQuitting()
		{
			current?.Shutdown();
		}

		// [recovered]
		private void Shutdown()
		{
			EndSession();
			StopLoop();
			machineRecord.LastSessionEnded = true;
			SaveMachineRecord();
			SavePlayerRecord();
			queue.Save();
			Unsubscribe();
			if (current == this)
			{
				current = null;
			}
		}

		// [recovered] (type mask test in the original keeps Error, Assert and Exception)
		private static void OnLogMessage(string message, string stackTrace, LogType type)
		{
			if (type == LogType.Error || type == LogType.Assert || type == LogType.Exception)
			{
				CubequadAnalyticsClient cubequadAnalyticsClient = current;
				if (cubequadAnalyticsClient != null)
				{
					cubequadAnalyticsClient.loggedErrors.Enqueue(new LoggedError(type, message, FirstLine(stackTrace)));
				}
			}
		}

		// [recovered]
		private void ReportLoggedErrors()
		{
			LoggedError result;
			while (loggedErrors.TryDequeue(out result))
			{
				if (reportedErrors.Count >= config.MaxErrorsPerSession)
				{
					continue;
				}
				string text = Scrub((result.Where.Length > 0) ? (result.Message + " @ " + result.Where) : result.Message);
				if (text.Length > 200)
				{
					text = text.Substring(0, 200);
				}
				string text2 = Fnv1a(text).ToString("x8");
				if (reportedErrors.Add(text2))
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("message", text);
					dictionary.Add("hash", text2);
					dictionary.Add("type", result.Type.ToString());
					Track("ErrorLogged", dictionary);
				}
			}
		}

		// [recovered]
		private string Scrub(string text)
		{
			text = ReplaceIfAny(text, scrubDataPath, "<game>");
			text = ReplaceIfAny(text, scrubSavePath, "<save>");
			text = ReplaceIfAny(text, scrubHomePath, "~");
			return ReplaceIfAny(text, scrubUserName, "<user>");
		}

		// [recovered]
		private static string ReplaceIfAny(string text, string value, string replacement)
		{
			if (string.IsNullOrEmpty(value) || value.Length < 3)
			{
				return text;
			}
			return text.Replace(value, replacement);
		}

		// [recovered]
		private static string FirstLine(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			int num = text.IndexOf('\n');
			return ((num < 0) ? text : text.Substring(0, num)).Trim();
		}

		// [recovered]
		private static uint Fnv1a(string text)
		{
			uint num = 2166136261u;
			for (int i = 0; i < text.Length; i++)
			{
				num = (text[i] ^ num) * 16777619;
			}
			return num;
		}

		// [recovered]
		private static string NewId()
		{
			return Guid.NewGuid().ToString("N");
		}
	}
}
