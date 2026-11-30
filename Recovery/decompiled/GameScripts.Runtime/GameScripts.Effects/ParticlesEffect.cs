using System;
using Cpp2ILInjected;
using DG.Tweening;
using UnityEngine;

namespace GameScripts.Effects;

public class ParticlesEffect : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public ParticlesEffect _003C_003E4__this;

		public Vector3 target;

		internal unsafe void _003CPlay_003Eb__0()
		{
			//IL_0021: Expected VT, but got Ref
			Transform transform = _003C_003E4__this.transform;
			object obj = default;
			transform.position = (Vector3)(&obj);
			_003C_003E4__this.Play();
		}
	}

	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public ParticlesEffect _003C_003E4__this;

		public Color color;

		public Vector3 target;

		internal unsafe void _003CPlay_003Eb__0()
		{
			//IL_0044: Expected Obj, but got I4
			//IL_004d: Expected Obj, but got I4
			//IL_0056: Expected Obj, but got I4
			//IL_0112: Expected VT, but got Ref
			//IL_007b: Expected VT, but got Ref
			//IL_0091: Expected VT, but got Ref
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Expected Obj, but got Unknown
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Expected Obj, but got Unknown
			ParticlesEffect particlesEffect = _003C_003E4__this;
			ParticleSystem[] particleSystems = particlesEffect.particleSystems;
			_ = 0;
			object obj = 32;
			object obj2 = 0;
			object obj3 = 0;
			ParticleSystem[] particleSystems2 = particlesEffect.particleSystems;
			Color color = default;
			ParticleSystem.MainModule mainModule = default;
			ParticleSystemGradientMode mode = default;
			while ((nint)obj2 < particleSystems.Length)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
				ParticleSystem.MinMaxGradient minMaxGradient = (Color)(&color);
				mainModule.startColor = (ParticleSystem.MinMaxGradient)(&mode);
				particleSystems2 = particlesEffect.particleSystems;
				obj3++;
				obj += 8;
				mode = minMaxGradient.m_Mode;
				color = this.color;
				obj2 = obj3;
				particleSystems = particlesEffect.particleSystems;
			}
			Transform transform = _003C_003E4__this.transform;
			Vector3 vector = default;
			transform.position = (Vector3)(&vector);
			_003C_003E4__this.Play();
		}
	}

	private ParticleSystem[] particleSystems;

	private bool isInitialized;

	private bool isPlayStarted;

	private Action<ParticlesEffect> m_OnParticleSystemStoppedEvent;

	public bool IsPlaying
	{
		get
		{
			//IL_005b: Expected I4, but got Obj
			ParticleSystem[] array = particleSystems;
			if (array.Length > 0)
			{
				return array[0].isPlaying;
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (byte)(int)ex != 0;
		}
	}

	private ParticleSystem MainParticleSystem
	{
		get
		{
			ParticleSystem[] array = particleSystems;
			if (array.Length > 0)
			{
				return array[0];
			}
			return (ParticleSystem)(object)new IndexOutOfRangeException();
		}
	}

	public event Action<ParticlesEffect> OnParticleSystemStoppedEvent
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnParticleSystemStoppedEvent;
			Action<ParticlesEffect> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<ParticlesEffect> onParticleSystemStoppedEvent;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onParticleSystemStoppedEvent = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<ParticlesEffect>);
					onParticleSystemStoppedEvent = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnParticleSystemStoppedEvent;
				Delegate obj3;
				if ((object)obj == this.m_OnParticleSystemStoppedEvent)
				{
					this.m_OnParticleSystemStoppedEvent = onParticleSystemStoppedEvent;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnParticleSystemStoppedEvent;
				}
				object obj4 = this + 48;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnParticleSystemStoppedEvent;
			Action<ParticlesEffect> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<ParticlesEffect> onParticleSystemStoppedEvent;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onParticleSystemStoppedEvent = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<ParticlesEffect>);
					onParticleSystemStoppedEvent = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnParticleSystemStoppedEvent;
				Delegate obj3;
				if ((object)obj == this.m_OnParticleSystemStoppedEvent)
				{
					this.m_OnParticleSystemStoppedEvent = onParticleSystemStoppedEvent;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnParticleSystemStoppedEvent;
				}
				object obj4 = this + 48;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Awake()
	{
		TryInitialize();
	}

	private void TryInitialize()
	{
		if (!isInitialized)
		{
			isInitialized = true;
			ParticleSystem[] componentsInChildren = GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			particleSystems = componentsInChildren;
			ParticleSystem[] array = particleSystems;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
			ParticleSystem.MainModule mainModule = default;
			mainModule.stopAction = ParticleSystemStopAction.Callback;
		}
	}

	public void Play()
	{
		TryInitialize();
		GameObject gameObject = base.gameObject;
		if (!gameObject.activeSelf)
		{
			GameObject gameObject2 = base.gameObject;
			gameObject2.SetActive(value: true);
		}
		ParticleSystem[] array = particleSystems;
		isPlayStarted = true;
		array[0].Play();
	}

	private void OnParticleSystemStopped()
	{
		if (isPlayStarted)
		{
			Action<ParticlesEffect> onParticleSystemStoppedEvent = this.m_OnParticleSystemStoppedEvent;
			isPlayStarted = false;
			if (this.m_OnParticleSystemStoppedEvent != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v11 @ r9_v2 (System.Action`1<GameScripts.Effects.ParticlesEffect>)+18] (should have been resolved before IL gen)");
			}
		}
	}

	public unsafe void Play(Vector3 target)
	{
		//IL_001c: Expected VT, but got Ref
		Transform transform = base.transform;
		object obj = default;
		transform.position = (Vector3)(&obj);
		Play();
	}

	public unsafe void Play(Vector3 target, Quaternion rotation)
	{
		//IL_0020: Expected VT, but got Ref
		//IL_0020: Expected VT, but got Ref
		Transform transform = base.transform;
		object obj = default;
		object obj2 = default;
		transform.SetPositionAndRotation((Vector3)(&obj), (Quaternion)(&obj2));
		Play();
	}

	public unsafe void Play(Color min, Color max)
	{
		//IL_000e: Expected VT, but got Ref
		//IL_000e: Expected VT, but got Ref
		object obj = default;
		object obj2 = default;
		SetColor((Color)(&obj), (Color)(&obj2));
		Play();
	}

	public void Play(float delay)
	{
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.AppendInterval(s2, delay);
		TweenCallback callback = Play;
		Sequence sequence2 = TweenSettingsExtensions.AppendCallback(s, callback);
	}

	public unsafe void Play(Vector3 target, float delay)
	{
		//IL_0021: Expected VT, but got F4
		_003C_003Ec__DisplayClass18_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass18_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.target = (Vector3)target.x;
		_ = target.z;
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.AppendInterval(s2, delay);
		TweenCallback callback = () =>
		{
			//IL_0021: Expected VT, but got Ref
			Transform transform = CS_0024_003C_003E8__locals4._003C_003E4__this.transform;
			object obj = default;
			transform.position = (Vector3)(&obj);
			CS_0024_003C_003E8__locals4._003C_003E4__this.Play();
		};
		Sequence sequence2 = TweenSettingsExtensions.AppendCallback(s, callback);
	}

	public unsafe void Play(Vector3 target, Color color, float delay)
	{
		//IL_0021: Expected VT, but got F4
		//IL_0033: Expected VT, but got F4
		_003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass19_0();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.color = (Color)color.r;
		CS_0024_003C_003E8__locals7.target = (Vector3)target.x;
		_ = target.z;
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.AppendInterval(s2, delay);
		TweenCallback callback = () =>
		{
			//IL_0044: Expected Obj, but got I4
			//IL_004d: Expected Obj, but got I4
			//IL_0056: Expected Obj, but got I4
			//IL_0112: Expected VT, but got Ref
			//IL_007b: Expected VT, but got Ref
			//IL_0091: Expected VT, but got Ref
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Expected Obj, but got Unknown
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Expected Obj, but got Unknown
			ParticlesEffect particlesEffect = CS_0024_003C_003E8__locals7._003C_003E4__this;
			ParticleSystem[] array = particlesEffect.particleSystems;
			_ = 0;
			object obj = 32;
			object obj2 = 0;
			object obj3 = 0;
			ParticleSystem[] array2 = particlesEffect.particleSystems;
			Color color2 = default;
			ParticleSystem.MainModule mainModule = default;
			ParticleSystemGradientMode mode = default;
			while ((nint)obj2 < array.Length)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
				ParticleSystem.MinMaxGradient minMaxGradient = (Color)(&color2);
				mainModule.startColor = (ParticleSystem.MinMaxGradient)(&mode);
				array2 = particlesEffect.particleSystems;
				obj3++;
				obj += 8;
				mode = minMaxGradient.m_Mode;
				color2 = CS_0024_003C_003E8__locals7.color;
				obj2 = obj3;
				array = particlesEffect.particleSystems;
			}
			Transform transform = CS_0024_003C_003E8__locals7._003C_003E4__this.transform;
			Vector3 vector = default;
			transform.position = (Vector3)(&vector);
			CS_0024_003C_003E8__locals7._003C_003E4__this.Play();
		};
		Sequence sequence2 = TweenSettingsExtensions.AppendCallback(s, callback);
	}

	public unsafe void Play(Vector3 target, Color min, Color max)
	{
		//IL_000f: Expected VT, but got Ref
		//IL_000f: Expected VT, but got Ref
		//IL_002b: Expected VT, but got Ref
		object obj = default;
		float num = default;
		SetColor((Color)(&obj), (Color)(&num));
		Transform transform = base.transform;
		transform.position = (Vector3)(&num);
		Play();
	}

	public void PlayAndStop(float duration)
	{
		Play();
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.AppendInterval(s2, duration);
		TweenCallback callback = Stop;
		Sequence sequence2 = TweenSettingsExtensions.AppendCallback(s, callback);
	}

	public unsafe void PlayAndStop(Vector3 target, float duration)
	{
		//IL_0012: Expected VT, but got Ref
		Transform transform = base.transform;
		object obj = default;
		transform.position = (Vector3)(&obj);
		Play();
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.AppendInterval(s2, duration);
		TweenCallback callback = Stop;
		Sequence sequence2 = TweenSettingsExtensions.AppendCallback(s, callback);
	}

	public void Stop()
	{
		ParticleSystem[] array = particleSystems;
		array[0].Stop();
	}

	public void StopNow()
	{
		ParticleSystem[] array = particleSystems;
		array[0].Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
	}

	public unsafe void SetColor(Color color)
	{
		//IL_002d: Expected Obj, but got I4
		//IL_0036: Expected Obj, but got I4
		//IL_003f: Expected Obj, but got I4
		//IL_0061: Expected VT, but got Ref
		//IL_0077: Expected VT, but got Ref
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		ParticleSystem[] array = particleSystems;
		_ = 0;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		ParticleSystem[] array2 = particleSystems;
		float r = default;
		ParticleSystem.MainModule mainModule = default;
		ParticleSystemGradientMode mode = default;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
			ParticleSystem.MinMaxGradient minMaxGradient = (Color)(&r);
			mainModule.startColor = (ParticleSystem.MinMaxGradient)(&mode);
			array2 = particleSystems;
			obj3++;
			obj += 8;
			mode = minMaxGradient.m_Mode;
			r = color.r;
			obj2 = obj3;
			array = particleSystems;
		}
	}

	public unsafe void SetColor(Color min, Color max)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_0054: Expected VT, but got Ref
		//IL_0054: Expected VT, but got Ref
		//IL_0066: Expected VT, but got Ref
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		ParticleSystem[] array = particleSystems;
		object obj = 32;
		ParticleSystem[] array2 = particleSystems;
		object obj2 = 0;
		object obj3 = 0;
		float r = default;
		float r2 = default;
		ParticleSystem.MainModule mainModule = default;
		ParticleSystem.MinMaxGradient minMaxGradient2 = default;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
			ParticleSystem.MinMaxGradient minMaxGradient = new ParticleSystem.MinMaxGradient((Color)(&r), (Color)(&r2));
			mainModule.startColor = (ParticleSystem.MinMaxGradient)(&minMaxGradient2);
			array2 = particleSystems;
			obj3++;
			obj += 8;
			minMaxGradient2 = minMaxGradient;
			r2 = max.r;
			r = min.r;
			obj2 = obj3;
			array = particleSystems;
		}
	}

	public unsafe void SetScale(float scale)
	{
		//IL_003b: Expected VT, but got Ref
		ParticleSystem[] array = particleSystems;
		Transform transform = array[0].transform;
		object obj = default;
		transform.localScale = (Vector3)(&obj);
	}

	private void TryActivate()
	{
		GameObject gameObject = base.gameObject;
		if (!gameObject.activeSelf)
		{
			GameObject gameObject2 = base.gameObject;
			gameObject2.SetActive(value: true);
		}
	}

	private void OnDestroy()
	{
		int num = DOTween.Kill(this);
	}
}
