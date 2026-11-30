using System.Collections.Generic;
using GameScripts.Services.AudioService;
using UnityEngine;

namespace GameScripts.Audio
{
	public class SoundVoicePool
	{
		private readonly List<SoundVoice> voices;

		private readonly SoundVoice prefab;

		private readonly Transform container;

		private readonly int capacity;

		public bool HasFreeVoice => false;

		public SoundVoicePool(SoundVoice prefab, Transform container, int capacity)
		{
		}

		public bool TryRent(int priority, out SoundVoice voice)
		{
			voice = null;
			return false;
		}

		public void SetVolumeScale(SoundId soundId, float volumeScale)
		{
		}

		public void Stop(SoundId soundId)
		{
		}

		public void ReleaseAll()
		{
		}

		private bool TryFindVoiceToTakeOver(int priority, out SoundVoice voice)
		{
			voice = null;
			return false;
		}

		private SoundVoice CreateVoice()
		{
			return null;
		}
	}
}
