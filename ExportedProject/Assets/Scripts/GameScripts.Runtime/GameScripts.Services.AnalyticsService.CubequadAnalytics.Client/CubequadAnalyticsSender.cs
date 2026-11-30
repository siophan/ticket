using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine.Networking;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	public class CubequadAnalyticsSender
	{
		public enum Outcome
		{
			Taken,
			Refused,
			TooLarge,
			TryLater
		}

		// [recovered]
		private static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore
		};

		private readonly CubequadAnalyticsConfig config;

		// [recovered]
		public CubequadAnalyticsSender(CubequadAnalyticsConfig config)
		{
			this.config = config;
		}

		// [recovered] (no catch in the original: a UnityWebRequestException thrown by the UniTask await propagates to the caller)
		public async UniTask<Outcome> Send(CubequadSessionEvents batch, CancellationToken cancellationToken)
		{
			using (UnityWebRequest request = new UnityWebRequest(config.EndpointUrl, "POST"))
			{
				request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(WriteBody(batch)));
				request.downloadHandler = new DownloadHandlerBuffer();
				request.SetRequestHeader("Content-Type", "application/json");
				request.timeout = config.RequestTimeoutSeconds;
				await request.SendWebRequest().WithCancellation(cancellationToken);
				if (request.result == UnityWebRequest.Result.Success)
				{
					return IsServersOwnAnswer(request, "\"ok\":true") ? Outcome.Taken : Outcome.TryLater;
				}
				if (request.result == UnityWebRequest.Result.ProtocolError && IsServersOwnAnswer(request, "\"error\""))
				{
					if (request.responseCode == 413)
					{
						return Outcome.TooLarge;
					}
					if (request.responseCode == 400)
					{
						return Outcome.Refused;
					}
					return Outcome.TryLater;
				}
				return Outcome.TryLater;
			}
		}

		// [recovered]
		private string WriteBody(CubequadSessionEvents batch)
		{
			CubequadSessionEnvelope envelope = batch.envelope;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("game", config.GameId);
			dictionary.Add("key", config.IngestKey);
			dictionary.Add("sent", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
			dictionary.Add("player", envelope.player);
			dictionary.Add("install", envelope.install);
			dictionary.Add("session", envelope.session);
			dictionary.Add("tzMinutes", envelope.tzMinutes);
			dictionary.Add("build", envelope.build);
			dictionary.Add("events", batch.events);
			return JsonConvert.SerializeObject(dictionary, JsonSettings);
		}

		// [recovered]
		private static bool IsServersOwnAnswer(UnityWebRequest request, string marker)
		{
			string text = request.GetResponseHeader("Content-Type") ?? string.Empty;
			string text2 = request.downloadHandler?.text ?? string.Empty;
			if (!text.Contains("application/json"))
			{
				return false;
			}
			return text2.Contains(marker);
		}
	}
}
