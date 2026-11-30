using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GameScripts.Effects
{
	public class ParticlesEffect : MonoBehaviour
	{
		private ParticleSystem[] particleSystems;

		private bool isInitialized;

		private bool isPlayStarted;

		[CompilerGenerated]
		private Action<ParticlesEffect> m_OnParticleSystemStoppedEvent;

		public bool IsPlaying => false;

		private ParticleSystem MainParticleSystem => null;

		public event Action<ParticlesEffect> OnParticleSystemStoppedEvent
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		private void TryInitialize()
		{
		}

		public void Play()
		{
		}

		private void OnParticleSystemStopped()
		{
		}

		public void Play(Vector3 target)
		{
		}

		public void Play(Vector3 target, Quaternion rotation)
		{
		}

		public void Play(Color min, Color max)
		{
		}

		public void Play(float delay)
		{
		}

		public void Play(Vector3 target, float delay)
		{
		}

		public void Play(Vector3 target, Color color, float delay)
		{
		}

		public void Play(Vector3 target, Color min, Color max)
		{
		}

		public void PlayAndStop(float duration)
		{
		}

		public void PlayAndStop(Vector3 target, float duration)
		{
		}

		public void Stop()
		{
		}

		public void StopNow()
		{
		}

		public void SetColor(Color color)
		{
		}

		public void SetColor(Color min, Color max)
		{
		}

		public void SetScale(float scale)
		{
		}

		private void TryActivate()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
