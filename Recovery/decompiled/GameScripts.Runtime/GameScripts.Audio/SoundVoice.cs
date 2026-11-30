using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Services.AudioService;
using UnityEngine;

namespace GameScripts.Audio;

public class SoundVoice : MonoBehaviour
{
	private AudioSource audioSource;

	private Transform target;

	private bool isAttached;

	private bool isStarted;

	private int playbackId;

	private object tweenId;

	private float playVolume;

	private float volumeScale = 1f;

	private bool IsBusy__BackingField;

	private SoundId SoundId__BackingField;

	private int Priority__BackingField;

	private float ReservedAtTime__BackingField;

	public bool IsBusy
	{
		get
		{
			return IsBusy__BackingField;
		}
		private set
		{
			IsBusy__BackingField = value;
		}
	}

	public SoundId SoundId
	{
		get
		{
			return SoundId__BackingField;
		}
		private set
		{
			SoundId__BackingField = value;
		}
	}

	public int Priority
	{
		get
		{
			return Priority__BackingField;
		}
		private set
		{
			Priority__BackingField = value;
		}
	}

	public float ReservedAtTime
	{
		get
		{
			return ReservedAtTime__BackingField;
		}
		private set
		{
			ReservedAtTime__BackingField = value;
		}
	}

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

	private void Awake()
	{
		//IL_0024: Expected VT, but got Obj
		EntityId entityId = GetEntityId();
		object obj2 = default;
		object obj = (EntityId)obj2;
		tweenId = obj;
		enabled = false;
	}

	private void OnDestroy()
	{
		int num = DOTween.Kill(tweenId);
	}

	public unsafe int Reserve(Vector3 position, Transform attachTo, SoundId soundId, int priority)
	{
		//IL_0080: Expected I4, but got Obj
		//IL_005b: Expected VT, but got Ref
		StopPlayback();
		int num = playbackId + 1;
		playbackId = num;
		int num2 = default;
		Priority__BackingField = num2;
		volumeScale = 1f;
		IsBusy__BackingField = true;
		SoundId__BackingField = soundId;
		float unscaledTime = Time.unscaledTime;
		ReservedAtTime__BackingField = unscaledTime;
		target = attachTo;
		bool flag = attachTo != null;
		isAttached = flag;
		Transform transform = base.transform;
		if ((object)transform != null)
		{
			object obj = default;
			transform.position = (Vector3)(&obj);
			enabled = true;
			return playbackId;
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	public void Play(int id, AudioClip clip, SoundsConfig.SoundConfig config, float volume, float pitch, float startPosition)
	{
		if (IsBusy__BackingField && playbackId == id)
		{
			AudioSource audioSource = AudioSource;
			audioSource.loop = config.Loop__BackingField;
			FollowTarget();
			if (IsBusy__BackingField && playbackId == id)
			{
				AudioSource audioSource2 = AudioSource;
				audioSource2.outputAudioMixerGroup = config.Output__BackingField;
				AudioSource audioSource3 = AudioSource;
				audioSource3.maxDistance = config.MaxDistance__BackingField;
				AudioSource audioSource4 = AudioSource;
				audioSource4.minDistance = config.MinDistance__BackingField;
				AudioSource audioSource5 = AudioSource;
				audioSource5.maxDistance = config.MaxDistance__BackingField;
				AudioSource audioSource6 = AudioSource;
				audioSource6.rolloffMode = config.Rolloff__BackingField;
				AudioSource audioSource7 = AudioSource;
				audioSource7.priority = config.Priority__BackingField;
				AudioSource audioSource8 = AudioSource;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182A58950");
				float num = default;
				playVolume = num;
				AudioSource audioSource9 = AudioSource;
				float volume2 = volumeScale * playVolume;
				audioSource9.volume = volume2;
				AudioSource audioSource10 = AudioSource;
				float pitch2 = default;
				audioSource10.pitch = pitch2;
				AudioSource audioSource11 = AudioSource;
				float length = clip.length;
				object obj = default;
				float time = length * (float)obj;
				audioSource11.time = time;
				AudioSource audioSource12 = AudioSource;
				audioSource12.Play();
				isStarted = true;
			}
		}
	}

	public bool IsActive(int id)
	{
		//IL_0037: Expected Obj, but got I4
		if (!IsBusy__BackingField)
		{
			return false;
		}
		object obj = playbackId - id;
		return obj == null;
	}

	public void SetVolumeScale(float volumeScale)
	{
		bool flag = !isStarted;
		this.volumeScale = volumeScale;
		if (!flag)
		{
			AudioSource audioSource = AudioSource;
			float volume = this.volumeScale * playVolume;
			audioSource.volume = volume;
		}
	}

	private void ApplyVolume()
	{
		AudioSource audioSource = AudioSource;
		float volume = volumeScale * playVolume;
		audioSource.volume = volume;
	}

	public void Stop(int id, float fadeOutSeconds)
	{
		//IL_002f: Invalid comparison between I4 and F4
		if (!IsBusy__BackingField || playbackId != id)
		{
			return;
		}
		if (0f < fadeOutSeconds && isStarted)
		{
			int num = DOTween.Kill(tweenId);
			DOGetter<float> getter = () =>
			{
				AudioSource audioSource = AudioSource;
				return audioSource.volume;
			};
			DOSetter<float> setter = (float volume) =>
			{
				AudioSource audioSource = AudioSource;
				audioSource.volume = volume;
			};
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(getter, setter, 0f, fadeOutSeconds);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			TweenCallback tweenCallback = Release;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		}
		else
		{
			StopPlayback();
			IsBusy__BackingField = false;
			target = null;
			isAttached = false;
			enabled = false;
		}
	}

	public void Release()
	{
		StopPlayback();
		IsBusy__BackingField = false;
		target = null;
		isAttached = false;
		enabled = false;
	}

	private void LateUpdate()
	{
		FollowTarget();
		if (isStarted)
		{
			AudioSource audioSource = AudioSource;
			if (!audioSource.isPlaying)
			{
				StopPlayback();
				IsBusy__BackingField = false;
				target = null;
				isAttached = false;
				enabled = false;
			}
		}
	}

	private unsafe void FollowTarget()
	{
		//IL_00cf: Expected VT, but got Ref
		if (!isAttached)
		{
			return;
		}
		bool flag = target != null;
		if (!flag)
		{
			isAttached = flag;
			AudioSource audioSource = AudioSource;
			if (audioSource.loop)
			{
				StopPlayback();
				IsBusy__BackingField = false;
				target = null;
				isAttached = false;
				enabled = false;
			}
		}
		else
		{
			Transform transform = base.transform;
			Vector3 position = target.position;
			object obj = default;
			transform.position = (Vector3)(&obj);
		}
	}

	private void ReleaseWhenFinished()
	{
		if (isStarted)
		{
			AudioSource audioSource = AudioSource;
			if (!audioSource.isPlaying)
			{
				StopPlayback();
				IsBusy__BackingField = false;
				target = null;
				isAttached = false;
				enabled = false;
			}
		}
	}

	private void ApplyDistances(SoundsConfig.SoundConfig config)
	{
		AudioSource audioSource = AudioSource;
		audioSource.outputAudioMixerGroup = config.Output__BackingField;
		AudioSource audioSource2 = AudioSource;
		audioSource2.maxDistance = config.MaxDistance__BackingField;
		AudioSource audioSource3 = AudioSource;
		audioSource3.minDistance = config.MinDistance__BackingField;
		AudioSource audioSource4 = AudioSource;
		audioSource4.maxDistance = config.MaxDistance__BackingField;
		AudioSource audioSource5 = AudioSource;
		audioSource5.rolloffMode = config.Rolloff__BackingField;
		AudioSource audioSource6 = AudioSource;
		audioSource6.priority = config.Priority__BackingField;
	}

	private void StopPlayback()
	{
		int num = DOTween.Kill(tweenId);
		AudioSource audioSource = AudioSource;
		audioSource.Stop();
		AudioSource audioSource2 = AudioSource;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182A58950");
		isStarted = false;
	}

	private float _003CStop_003Eb__33_0()
	{
		AudioSource audioSource = AudioSource;
		return audioSource.volume;
	}

	private void _003CStop_003Eb__33_1(float volume)
	{
		AudioSource audioSource = AudioSource;
		audioSource.volume = volume;
	}
}
