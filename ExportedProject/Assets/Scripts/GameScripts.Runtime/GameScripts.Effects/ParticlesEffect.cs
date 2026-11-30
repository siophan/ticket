using System;
using DG.Tweening;
using UnityEngine;

namespace GameScripts.Effects
{
	public class ParticlesEffect : MonoBehaviour
	{
		private ParticleSystem[] particleSystems;

		private bool isInitialized;

		private bool isPlayStarted;

		public bool IsPlaying => particleSystems[0].isPlaying; // [recovered]

		private ParticleSystem MainParticleSystem => particleSystems[0]; // [recovered]

		public event Action<ParticlesEffect> OnParticleSystemStoppedEvent;

		// [recovered]
		private void Awake()
		{
			TryInitialize();
		}

		// [recovered]
		private void TryInitialize()
		{
			if (isInitialized)
			{
				return;
			}
			isInitialized = true;
			particleSystems = GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			ParticleSystem.MainModule main = MainParticleSystem.main;
			main.stopAction = ParticleSystemStopAction.Callback;
		}

		// [recovered] (TryActivate inlined)
		public void Play()
		{
			TryInitialize();
			TryActivate();
			isPlayStarted = true;
			MainParticleSystem.Play();
		}

		// [recovered]
		private void OnParticleSystemStopped()
		{
			if (isPlayStarted)
			{
				isPlayStarted = false;
				OnParticleSystemStoppedEvent?.Invoke(this);
			}
		}

		// [recovered]
		public void Play(Vector3 target)
		{
			transform.position = target;
			Play();
		}

		// [recovered]
		public void Play(Vector3 target, Quaternion rotation)
		{
			transform.SetPositionAndRotation(target, rotation);
			Play();
		}

		// [recovered]
		public void Play(Color min, Color max)
		{
			SetColor(min, max);
			Play();
		}

		// [recovered]
		public void Play(float delay)
		{
			DOTween.Sequence().SetId(this).AppendInterval(delay).AppendCallback(Play);
		}

		// [recovered]
		public void Play(Vector3 target, float delay)
		{
			DOTween.Sequence().SetId(this).AppendInterval(delay).AppendCallback(() =>
			{
				transform.position = target;
				Play();
			});
		}

		// [recovered] (SetColor inlined in the callback)
		public void Play(Vector3 target, Color color, float delay)
		{
			DOTween.Sequence().SetId(this).AppendInterval(delay).AppendCallback(() =>
			{
				SetColor(color);
				transform.position = target;
				Play();
			});
		}

		// [recovered]
		public void Play(Vector3 target, Color min, Color max)
		{
			SetColor(min, max);
			transform.position = target;
			Play();
		}

		// [recovered]
		public void PlayAndStop(float duration)
		{
			Play();
			DOTween.Sequence().SetId(this).AppendInterval(duration).AppendCallback(Stop);
		}

		// [recovered]
		public void PlayAndStop(Vector3 target, float duration)
		{
			transform.position = target;
			Play();
			DOTween.Sequence().SetId(this).AppendInterval(duration).AppendCallback(Stop);
		}

		// [recovered]
		public void Stop()
		{
			MainParticleSystem.Stop();
		}

		// [recovered]
		public void StopNow()
		{
			MainParticleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}

		// [recovered]
		public void SetColor(Color color)
		{
			for (int i = 0; i < particleSystems.Length; i++)
			{
				ParticleSystem.MainModule main = particleSystems[i].main;
				main.startColor = color;
			}
		}

		// [recovered]
		public void SetColor(Color min, Color max)
		{
			for (int i = 0; i < particleSystems.Length; i++)
			{
				ParticleSystem.MainModule main = particleSystems[i].main;
				main.startColor = new ParticleSystem.MinMaxGradient(min, max);
			}
		}

		// [recovered]
		public void SetScale(float scale)
		{
			MainParticleSystem.transform.localScale = Vector3.one * scale;
		}

		// [recovered]
		private void TryActivate()
		{
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(true);
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			DOTween.Kill(this);
		}
	}
}
