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
		private int tickingSeconds;

		private IAudioService audioService;

		private IVibrationsService vibrationsService;

		private Func<float> secondsRemaining;

		private int displayedSeconds;

		[Inject]
		private void Construct(IAudioService audioService, IVibrationsService vibrationsService)
		{
		}

		public void Initialize(Func<float> remaining)
		{
		}

		public void Clear()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		private void Refresh()
		{
		}

		private void TryTick(int seconds)
		{
		}

		private static string FormatSeconds(int totalSeconds)
		{
			return null;
		}
	}
}
