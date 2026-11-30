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

		public bool IsPlaying => false;

		public float Time => 0f;

		private void Awake()
		{
		}

		private void Initialize()
		{
		}

		public void Play()
		{
		}

		public void Stop()
		{
		}

		public string GetCurrentNote()
		{
			return null;
		}

		public VisualSyncData GetSyncData()
		{
			return default;
		}

		public VisualSyncData GetSyncData(int i)
		{
			return default;
		}

		private void ResetSyncData()
		{
		}
	}
}
