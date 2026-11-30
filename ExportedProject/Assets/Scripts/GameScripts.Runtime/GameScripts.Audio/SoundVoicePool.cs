using System.Collections.Generic;
using GameScripts.Core.Services;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.AudioService;
using UnityEngine;

namespace GameScripts.Audio
{
	public class SoundVoicePool
	{
		private readonly List<SoundVoice> voices = new List<SoundVoice>(); // [recovered]

		private readonly SoundVoice prefab;

		private readonly Transform container;

		private readonly int capacity;

		// [recovered]
		public bool HasFreeVoice
		{
			get
			{
				for (int i = 0; i < voices.Count; i++)
				{
					if (!voices[i].IsBusy)
					{
						return true;
					}
				}
				return voices.Count < capacity;
			}
		}

		// [recovered]
		public SoundVoicePool(SoundVoice prefab, Transform container, int capacity)
		{
			this.prefab = prefab;
			this.container = container;
			this.capacity = capacity;
		}

		// [recovered] (CreateVoice and TryFindVoiceToTakeOver inlined)
		public bool TryRent(int priority, out SoundVoice voice)
		{
			for (int i = 0; i < voices.Count; i++)
			{
				if (!voices[i].IsBusy)
				{
					voice = voices[i];
					return true;
				}
			}
			if (voices.Count < capacity)
			{
				voice = CreateVoice();
				return true;
			}
			return TryFindVoiceToTakeOver(priority, out voice);
		}

		// [recovered]
		public void SetVolumeScale(SoundId soundId, float volumeScale)
		{
			for (int i = 0; i < voices.Count; i++)
			{
				if (voices[i].IsBusy && voices[i].SoundId == soundId)
				{
					voices[i].SetVolumeScale(volumeScale);
				}
			}
		}

		// [recovered]
		public void Stop(SoundId soundId)
		{
			for (int i = 0; i < voices.Count; i++)
			{
				if (voices[i].IsBusy && voices[i].SoundId == soundId)
				{
					voices[i].Release();
				}
			}
		}

		// [recovered]
		public void ReleaseAll()
		{
			for (int i = 0; i < voices.Count; i++)
			{
				voices[i].Release();
			}
		}

		// [recovered] (a voice of at least the asked priority: highest priority first, then the one reserved earliest)
		private bool TryFindVoiceToTakeOver(int priority, out SoundVoice voice)
		{
			voice = null;
			for (int i = 0; i < voices.Count; i++)
			{
				SoundVoice candidate = voices[i];
				if (candidate.Priority < priority)
				{
					continue;
				}
				if (voice == null || candidate.Priority > voice.Priority || (candidate.Priority == voice.Priority && voice.ReservedAtTime > candidate.ReservedAtTime))
				{
					voice = candidate;
				}
			}
			return voice != null;
		}

		// [recovered]
		private SoundVoice CreateVoice()
		{
			SoundVoice voice = AssetsProvider.Instantiate(prefab, container, InjectionMethod.None);
			voices.Add(voice);
			return voice;
		}
	}
}
