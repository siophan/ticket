using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.Audio;

public struct SoundHandle(SoundVoice voice, int playbackId)
{
	private readonly SoundVoice voice = voice;

	private readonly int playbackId = playbackId;

	public bool IsActive
	{
		get
		{
			//IL_00aa: Expected I4, but got Obj
			//IL_0088: Expected Obj, but got I4
			if (voice != null)
			{
				SoundVoice soundVoice = voice;
				if ((object)voice == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				if (soundVoice.IsBusy__BackingField)
				{
					object obj = soundVoice.playbackId - playbackId;
					return obj == null;
				}
			}
			return false;
		}
	}

	public void SetVolumeScale(float volumeScale)
	{
		if (IsActive)
		{
			SoundVoice soundVoice = voice;
			bool flag = !soundVoice.isStarted;
			soundVoice.volumeScale = volumeScale;
			if (!flag)
			{
				AudioSource audioSource = soundVoice.AudioSource;
				float volume = soundVoice.volumeScale * soundVoice.playVolume;
				audioSource.volume = volume;
			}
		}
	}

	public void Stop(float fadeOutSeconds = 0f)
	{
		//IL_0071: Invalid comparison between I4 and F4
		if (!(voice != null))
		{
			return;
		}
		SoundVoice CS_0024_003C_003E8__locals12 = voice;
		if (!CS_0024_003C_003E8__locals12.IsBusy__BackingField || CS_0024_003C_003E8__locals12.playbackId != playbackId)
		{
			return;
		}
		if (0f < fadeOutSeconds && CS_0024_003C_003E8__locals12.isStarted)
		{
			int num = DOTween.Kill(CS_0024_003C_003E8__locals12.tweenId);
			DOGetter<float> getter = () =>
			{
				AudioSource audioSource = CS_0024_003C_003E8__locals12.AudioSource;
				return audioSource.volume;
			};
			DOSetter<float> setter = (float volume) =>
			{
				AudioSource audioSource = CS_0024_003C_003E8__locals12.AudioSource;
				audioSource.volume = volume;
			};
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(getter, setter, 0f, fadeOutSeconds);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			TweenCallback tweenCallback = CS_0024_003C_003E8__locals12.Release;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		}
		else
		{
			CS_0024_003C_003E8__locals12.StopPlayback();
			CS_0024_003C_003E8__locals12.IsBusy__BackingField = false;
			CS_0024_003C_003E8__locals12.target = null;
			CS_0024_003C_003E8__locals12.isAttached = false;
			CS_0024_003C_003E8__locals12.enabled = false;
		}
	}
}
