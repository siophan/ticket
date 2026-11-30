using System;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.VibrationsService;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public sealed class TimerView : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private TMP_Text text;

		[SerializeField]
		private int tickingSeconds = 5;

		private IAudioService audioService;

		private IVibrationsService vibrationsService;

		private Func<float> secondsRemaining;

		private int displayedSeconds = -1;

		[Inject]
		private void Construct(IAudioService audioService, IVibrationsService vibrationsService) // [recovered]
		{
			this.audioService = audioService;
			this.vibrationsService = vibrationsService;
		}

		public void Initialize(Func<float> remaining) // [recovered]
		{
			secondsRemaining = remaining ?? throw new ArgumentNullException("remaining");
			displayedSeconds = -1;
			Refresh();
		}

		public void Clear() // [recovered]
		{
			secondsRemaining = null;
			displayedSeconds = -1;
		}

		private void Update() // [recovered]
		{
			if (secondsRemaining != null)
			{
				Refresh();
			}
		}

		private void OnDisable() // [recovered]
		{
			secondsRemaining = null;
			displayedSeconds = -1;
		}

		private void Refresh() // [recovered]
		{
			int seconds = Mathf.Max(0, Mathf.CeilToInt(secondsRemaining()));
			if (seconds != displayedSeconds)
			{
				TryTick(seconds);
				displayedSeconds = seconds;
				text.text = FormatSeconds(seconds);
			}
		}

		private void TryTick(int seconds) // [recovered] (IAudioService slot 8 = PlayAtListener, IVibrationsService slot 7 = TriggerLightImpact)
		{
			if (displayedSeconds >= 0 && seconds <= displayedSeconds && seconds != 0 && seconds <= tickingSeconds)
			{
				audioService.PlayAtListener(SoundId.Tick, 1f);
				vibrationsService.TriggerLightImpact();
			}
		}

		private static string FormatSeconds(int totalSeconds) // [recovered]
		{
			int minutes = totalSeconds / 60;
			int seconds = totalSeconds % 60;
			if (minutes == 0)
			{
				return string.Format("{0}s", seconds);
			}
			if (seconds == 0)
			{
				return string.Format("{0}m", minutes);
			}
			return string.Format("{0}m {1}s", minutes, seconds);
		}
	}
}
