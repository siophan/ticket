using DG.Tweening;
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

		private float volumeScale = 1f; // [recovered]

		public bool IsBusy { get; private set; }

		public SoundId SoundId { get; private set; }

		public int Priority { get; private set; }

		public float ReservedAtTime { get; private set; }

		// [recovered]
		private AudioSource AudioSource
		{
			get
			{
				if ((bool)audioSource)
				{
					return audioSource;
				}
				return audioSource = GetComponent<AudioSource>();
			}
		}

		// [recovered] (the tween id is the boxed EntityId)
		private void Awake()
		{
			tweenId = GetEntityId();
			enabled = false;
		}

		// [recovered]
		private void OnDestroy()
		{
			DOTween.Kill(tweenId);
		}

		// [recovered]
		public int Reserve(Vector3 position, Transform attachTo, SoundId soundId, int priority)
		{
			StopPlayback();
			playbackId++;
			Priority = priority;
			volumeScale = 1f;
			IsBusy = true;
			SoundId = soundId;
			ReservedAtTime = Time.unscaledTime;
			target = attachTo;
			isAttached = attachTo != null;
			transform.position = position;
			enabled = true;
			return playbackId;
		}

		// [recovered] (IsActive, ApplyDistances and ApplyVolume inlined)
		public void Play(int id, AudioClip clip, SoundsConfig.SoundConfig config, float volume, float pitch, float startPosition)
		{
			if (!IsActive(id))
			{
				return;
			}
			AudioSource.loop = config.Loop;
			FollowTarget();
			if (!IsActive(id))
			{
				return;
			}
			ApplyDistances(config);
			AudioSource.clip = clip;
			playVolume = volume;
			ApplyVolume();
			AudioSource.pitch = pitch;
			AudioSource.time = clip.length * startPosition;
			AudioSource.Play();
			isStarted = true;
		}

		// [recovered]
		public bool IsActive(int id)
		{
			return IsBusy && playbackId == id;
		}

		// [recovered]
		public void SetVolumeScale(float volumeScale)
		{
			this.volumeScale = volumeScale;
			if (isStarted)
			{
				ApplyVolume();
			}
		}

		// [recovered]
		private void ApplyVolume()
		{
			AudioSource.volume = volumeScale * playVolume;
		}

		// [recovered] (Release inlined in the else branch)
		public void Stop(int id, float fadeOutSeconds)
		{
			if (!IsBusy || playbackId != id)
			{
				return;
			}
			if (fadeOutSeconds > 0f && isStarted)
			{
				DOTween.Kill(tweenId);
				DOTween.To(() => AudioSource.volume, volume => AudioSource.volume = volume, 0f, fadeOutSeconds).SetId(tweenId).SetUpdate(isIndependentUpdate: true).OnComplete(Release);
			}
			else
			{
				Release();
			}
		}

		// [recovered]
		public void Release()
		{
			StopPlayback();
			IsBusy = false;
			target = null;
			isAttached = false;
			enabled = false;
		}

		// [recovered] (ReleaseWhenFinished inlined)
		private void LateUpdate()
		{
			FollowTarget();
			ReleaseWhenFinished();
		}

		// [recovered]
		private void FollowTarget()
		{
			if (!isAttached)
			{
				return;
			}
			if (target == null)
			{
				isAttached = false;
				if (AudioSource.loop)
				{
					Release();
				}
			}
			else
			{
				transform.position = target.position;
			}
		}

		// [recovered]
		private void ReleaseWhenFinished()
		{
			if (isStarted && !AudioSource.isPlaying)
			{
				Release();
			}
		}

		// [recovered] (maxDistance is set twice in the original)
		private void ApplyDistances(SoundsConfig.SoundConfig config)
		{
			AudioSource.outputAudioMixerGroup = config.Output;
			AudioSource.maxDistance = config.MaxDistance;
			AudioSource.minDistance = config.MinDistance;
			AudioSource.maxDistance = config.MaxDistance;
			AudioSource.rolloffMode = config.Rolloff;
			AudioSource.priority = config.Priority;
		}

		// [recovered]
		private void StopPlayback()
		{
			DOTween.Kill(tweenId);
			AudioSource.Stop();
			AudioSource.clip = null;
			isStarted = false;
		}
	}
}
