using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.VibrationsService;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.UI.AttractableParticlesUI
{
	public class AttractableParticlesSystemUI : MonoBehaviour, IInjectable
	{
		[Serializable]
		private class Flight
		{
			[field: SerializeField]
			public float Scale { get; private set; }

			[field: SerializeField]
			public Vector2 BurstRadius { get; private set; }

			[field: SerializeField]
			public float BurstTilt { get; private set; }

			[field: SerializeField]
			[field: Unit(Units.Second)]
			public float BurstDuration { get; private set; }

			[field: SerializeField]
			[field: Unit(Units.Second)]
			public float LaunchSpread { get; private set; }

			[field: SerializeField]
			public Vector2 Duration { get; private set; }

			[field: SerializeField]
			public Vector2 Bend { get; private set; }

			[field: SerializeField]
			public float WindUp { get; private set; }

			[field: SerializeField]
			public bool Rumbles { get; private set; }
		}

		[SerializeField]
		private RectTransform attractor;

		[SerializeField]
		private AttractableParticleUI particlePrefab;

		[SerializeField]
		private RectTransform container;

		[SerializeField]
		private Sprite[] sprites;

		[SerializeField]
		private int poolSize;

		[SerializeField]
		private int splashParticlesDefaultAmount;

		[SerializeField]
		private bool useVibrations;

		[SerializeField]
		private Flight inSightFlight;

		[SerializeField]
		private int outOfSightAmount;

		[SerializeField]
		private Vector2 outOfSightOrigin;

		[SerializeField]
		private Flight outOfSightFlight;

		private readonly List<AttractableParticleUI> pooledParticles;

		private readonly List<AttractableParticleUI> activeParticles;

		private ICameraService cameraService;

		private IVibrationsService vibrationsService;

		[CompilerGenerated]
		private Action m_OnCompleted;

		[CompilerGenerated]
		private Action m_OnParticleAttracted;

		public event Action OnCompleted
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

		public event Action OnParticleAttracted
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

		[Inject]
		private void Construct(ICameraService cameraService, IVibrationsService vibrationsService)
		{
		}

		private void Start()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Play(Vector3 fromWorldPoint, Action onComplete = null)
		{
		}

		public void Play(Vector3 fromWorldPoint, int amount, Action onComplete = null)
		{
		}

		public void Stop()
		{
		}

		public void SetIcons(params Sprite[] icons)
		{
		}

		public void SetAttractor(RectTransform attractor)
		{
		}

		public void SetVibrations(bool vibrate)
		{
		}

		private void Launch(Flight flight, Vector2 fromPoint, int amount, Action onComplete)
		{
		}

		private void LaunchParticle(AttractableParticleUI particle, Flight flight, Vector2 fromPoint, float launchDelay, Action onLanded)
		{
		}

		private void FollowFlight(RectTransform particleTransform, float launchScale, Vector2 launchPoint, float launchTilt, float bend, float progress)
		{
		}

		private float ChooseBend(Flight flight, Vector2 launchPoint)
		{
			return 0f;
		}

		private static Vector2 GetBendPoint(Vector2 launchPoint, Vector2 landingPoint, float bend)
		{
			return default;
		}

		private bool IsOnScreen(Vector2 containerPoint)
		{
			return false;
		}

		private Vector2 GetAttractorPoint()
		{
			return default;
		}

		private float GetLandingScale(RectTransform particleTransform)
		{
			return 0f;
		}

		private Vector2 ProjectIntoContainer(Vector3 worldPoint)
		{
			return default;
		}

		private void Complete(Flight flight, Action onComplete)
		{
		}

		private void FillPool()
		{
		}

		private void CreateParticle()
		{
		}

		private AttractableParticleUI TakeParticle()
		{
			return null;
		}

		private void DeactivateParticle(AttractableParticleUI particle)
		{
		}

		private void SetRandomSprite(AttractableParticleUI particle)
		{
		}
	}
}
