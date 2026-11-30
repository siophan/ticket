using GameScripts.Services.AudioService;
using UnityEngine;

namespace GameScripts.Audio
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(AudioSource))]
	public class SoundVoice : MonoBehaviour
	{
		private AudioSource audioSource;

		private Transform target;

		private bool isAttached;

		private bool isStarted;

		private int playbackId;

		private object tweenId;

		private float playVolume;

		private float volumeScale;

		public bool IsBusy { get; private set; }

		public SoundId SoundId { get; private set; }

		public int Priority { get; private set; }

		public float ReservedAtTime { get; private set; }

		private AudioSource AudioSource => null;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public int Reserve(Vector3 position, Transform attachTo, SoundId soundId, int priority)
		{
			return 0;
		}

		public void Play(int id, AudioClip clip, SoundsConfig.SoundConfig config, float volume, float pitch, float startPosition)
		{
		}

		public bool IsActive(int id)
		{
			return false;
		}

		public void SetVolumeScale(float volumeScale)
		{
		}

		private void ApplyVolume()
		{
		}

		public void Stop(int id, float fadeOutSeconds)
		{
		}

		public void Release()
		{
		}

		private void LateUpdate()
		{
		}

		private void FollowTarget()
		{
		}

		private void ReleaseWhenFinished()
		{
		}

		private void ApplyDistances(SoundsConfig.SoundConfig config)
		{
		}

		private void StopPlayback()
		{
		}
	}
}
