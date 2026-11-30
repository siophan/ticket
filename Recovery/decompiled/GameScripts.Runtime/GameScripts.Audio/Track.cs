using System;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Audio;

public class Track : MonoBehaviour
{
	[Serializable]
	public struct VisualSyncData
	{
		public float time;

		public float intensity;
	}

	private AudioSource audio;

	private float bpm;

	private string[] scale;

	private VisualSyncData[] syncData;

	private float Bar__BackingField;

	private float Beat__BackingField;

	private int lastSync;

	public float Bar
	{
		get
		{
			return Bar__BackingField;
		}
		private set
		{
			Bar__BackingField = value;
		}
	}

	public float Beat
	{
		get
		{
			return Beat__BackingField;
		}
		private set
		{
			Beat__BackingField = value;
		}
	}

	public bool IsPlaying
	{
		get
		{
			//IL_0041: Expected I4, but got Obj
			if ((object)audio != null)
			{
				return audio.isPlaying;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public float Time
	{
		get
		{
			//IL_0014: Expected F4, but got I4
			int timeSamples = audio.timeSamples;
			return timeSamples;
		}
	}

	private void Awake()
	{
		AudioSource component = GetComponent<AudioSource>();
		audio = component;
		AudioClip clip = audio.clip;
		int frequency = clip.frequency;
		float num = 240f / bpm;
		float num2 = (Bar__BackingField = (float)frequency * num) * 0.25f;
		Beat__BackingField = num2;
	}

	private void Initialize()
	{
		AudioClip clip = audio.clip;
		int frequency = clip.frequency;
		float num = 240f / bpm;
		float num2 = (Bar__BackingField = (float)frequency * num) * 0.25f;
		Beat__BackingField = num2;
	}

	public void Play()
	{
		lastSync = 0;
		audio.Play();
	}

	public void Stop()
	{
		audio.Stop();
	}

	public string GetCurrentNote()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected I4, but got Unknown
		//IL_003b: Expected F8, but got I4
		//IL_0059: Invalid comparison between F8 and I4
		//IL_00ac: Invalid comparison between F8 and I4
		//IL_007a: Expected F8, but got I4
		int timeSamples = audio.timeSamples;
		int num = (int)(timeSamples / Bar__BackingField);
		string[] array = scale;
		double num2 = Math.Ceiling(num);
		double num3 = num2 % (double)array.Length;
		if (num3 == 0.0)
		{
			num3 = array.Length;
		}
		double num4 = num3 - 1.0;
		if (num4 < (double)array.Length)
		{
			return array[num4];
		}
		return (string)(object)new IndexOutOfRangeException();
	}

	public VisualSyncData GetSyncData()
	{
		//IL_0176: Expected VT, but got Obj
		//IL_0058: Expected Obj, but got I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		//IL_00dc: Invalid comparison between F4 and I
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected Obj, but got Unknown
		if (syncData != null)
		{
			int num = lastSync;
			if (syncData != null)
			{
				object obj = lastSync * 8;
				object obj2 = obj + 32;
				VisualSyncData[] array = syncData;
				VisualSyncData result = default;
				while (true)
				{
					if (num < array.Length)
					{
						VisualSyncData[] array2 = syncData;
						if (syncData == null || (object)audio == null)
						{
							break;
						}
						float time = audio.time;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rsi_v5+v156 @ rax_v9 (VisualSyncData[])]");
						if (!(time < 0f))
						{
							if (syncData == null)
							{
								break;
							}
							obj2 += 8;
							lastSync = num;
							num++;
							if (syncData == null)
							{
								break;
							}
							array = syncData;
							continue;
						}
					}
					return result;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (VisualSyncData)ex;
	}

	public VisualSyncData GetSyncData(int i)
	{
		//IL_0043: Expected VT, but got Obj
		VisualSyncData[] array = syncData;
		VisualSyncData result = default;
		if (i < array.Length)
		{
			return result;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (VisualSyncData)ex;
	}

	private void ResetSyncData()
	{
		lastSync = 0;
	}
}
