using System;
using UnityEngine;

namespace GameScripts.Audio
{
	public class Track : MonoBehaviour
	{
		[Serializable]
		public struct VisualSyncData
		{
			public float time;

			public float intensity;
		}

		private AudioSource audio;

		[SerializeField]
		private float bpm;

		[SerializeField]
		private string[] scale;

		[SerializeField]
		private VisualSyncData[] syncData;

		private int lastSync;

		public float Bar { get; private set; }

		public float Beat { get; private set; }

		public bool IsPlaying => audio.isPlaying; // [recovered]

		public float Time => audio.timeSamples; // [recovered]

		// [recovered] (Initialize inlined)
		private void Awake()
		{
			audio = GetComponent<AudioSource>();
			Initialize();
		}

		// [recovered]
		private void Initialize()
		{
			Bar = audio.clip.frequency * (240f / bpm);
			Beat = Bar * 0.25f;
		}

		// [recovered] (ResetSyncData inlined)
		public void Play()
		{
			ResetSyncData();
			audio.Play();
		}

		// [recovered]
		public void Stop()
		{
			audio.Stop();
		}

		// [recovered]
		public string GetCurrentNote()
		{
			int note = (int)Math.Ceiling(audio.timeSamples / Bar) % scale.Length;
			if (note == 0)
			{
				note = scale.Length;
			}
			return scale[note - 1];
		}

		// [recovered]
		public VisualSyncData GetSyncData()
		{
			VisualSyncData result = syncData[0];
			for (int i = lastSync; i < syncData.Length && audio.time >= syncData[i].time; i++)
			{
				result = syncData[i];
				lastSync = i;
			}
			return result;
		}

		// [recovered]
		public VisualSyncData GetSyncData(int i)
		{
			return syncData[i];
		}

		// [recovered]
		private void ResetSyncData()
		{
			lastSync = 0;
		}
	}
}
