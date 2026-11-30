using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.CameraService;
using GameScripts.Services.VibrationsService;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace GameScripts.UI.AttractableParticlesUI
{
	public class AttractableParticlesSystemUI : MonoBehaviour, IInjectable
	{
		[Serializable]
		private class Flight
		{
			// [recovered] initializers from Flight..ctor
			[field: SerializeField]
			public float Scale { get; private set; } = 1f;

			[field: SerializeField]
			public Vector2 BurstRadius { get; private set; } = new Vector2(90f, 300f);

			[field: SerializeField]
			public float BurstTilt { get; private set; } = 30f;

			[field: SerializeField]
			[field: Unit(Units.Second)]
			public float BurstDuration { get; private set; } = 0.3f;

			[field: SerializeField]
			[field: Unit(Units.Second)]
			public float LaunchSpread { get; private set; } = 0.35f;

			[field: SerializeField]
			public Vector2 Duration { get; private set; } = new Vector2(0.45f, 0.65f);

			[field: SerializeField]
			public Vector2 Bend { get; private set; } = new Vector2(0.1f, 0.35f);

			[field: SerializeField]
			public float WindUp { get; private set; } = 1.2f;

			[field: SerializeField]
			public bool Rumbles { get; private set; } = true;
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
		private int poolSize = 64; // [recovered] ctor

		[SerializeField]
		private int splashParticlesDefaultAmount = 20; // [recovered] ctor

		[SerializeField]
		private bool useVibrations;

		[SerializeField]
		private Flight inSightFlight = new Flight(); // [recovered] ctor

		[SerializeField]
		private int outOfSightAmount = 3; // [recovered] ctor

		[SerializeField]
		private Vector2 outOfSightOrigin = new Vector2(52f, -78f); // [recovered] ctor

		[SerializeField]
		private Flight outOfSightFlight = new Flight(); // [recovered] ctor

		private readonly List<AttractableParticleUI> pooledParticles = new List<AttractableParticleUI>(); // [recovered] ctor

		private readonly List<AttractableParticleUI> activeParticles = new List<AttractableParticleUI>(); // [recovered] ctor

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
				// [recovered]
				m_OnCompleted = (Action)Delegate.Combine(m_OnCompleted, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnCompleted = (Action)Delegate.Remove(m_OnCompleted, value);
			}
		}

		public event Action OnParticleAttracted
		{
			[CompilerGenerated]
			add
			{
				// [recovered]
				m_OnParticleAttracted = (Action)Delegate.Combine(m_OnParticleAttracted, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnParticleAttracted = (Action)Delegate.Remove(m_OnParticleAttracted, value);
			}
		}

		[Inject]
		private void Construct(ICameraService cameraService, IVibrationsService vibrationsService)
		{
			// [recovered]
			this.cameraService = cameraService;
			this.vibrationsService = vibrationsService;
		}

		private void Start()
		{
			// [recovered] (FillPool inlined)
			FillPool();
		}

		private void OnEnable()
		{
			// [recovered]
			Stop();
		}

		private void OnDisable()
		{
			// [recovered]
			Stop();
		}

		public void Play(Vector3 fromWorldPoint, Action onComplete = null)
		{
			// [recovered]
			Play(fromWorldPoint, splashParticlesDefaultAmount, onComplete);
		}

		public void Play(Vector3 fromWorldPoint, int amount, Action onComplete = null)
		{
			// [recovered] (ICameraService slot 13 = IsViewCovered, 0 = MainCamera, 1 = UICamera)
			if (!cameraService.IsViewCovered && cameraService.MainCamera.CanSee(fromWorldPoint))
			{
				Vector3 screenPoint = cameraService.MainCamera.Camera.WorldToScreenPoint(fromWorldPoint);
				RectTransformUtility.ScreenPointToLocalPointInRectangle(container, screenPoint, cameraService.UICamera, out Vector2 localPoint);
				Launch(inSightFlight, localPoint, amount, onComplete);
				return;
			}
			Launch(outOfSightFlight, GetAttractorPoint() + outOfSightOrigin, Mathf.Min(amount, outOfSightAmount), onComplete);
		}

		public void Stop()
		{
			// [recovered]
			for (int i = activeParticles.Count - 1; i >= 0; i--)
			{
				DOTween.Kill(activeParticles[i]);
				DeactivateParticle(activeParticles[i]);
			}
		}

		public void SetIcons(params Sprite[] icons)
		{
			// [recovered]
			sprites = icons;
		}

		public void SetAttractor(RectTransform attractor)
		{
			// [recovered]
			this.attractor = attractor;
		}

		public void SetVibrations(bool vibrate)
		{
			// [recovered]
			useVibrations = vibrate;
		}

		private void Launch(Flight flight, Vector2 fromPoint, int amount, Action onComplete)
		{
			// [recovered]
			if (amount <= 0)
			{
				Complete(flight, onComplete);
				return;
			}
			int landedCount = 0;
			for (int i = 0; i < amount; i++)
			{
				float spread = amount > 1 ? (float)i * flight.LaunchSpread / (float)(amount - 1) : 0f;
				AttractableParticleUI particle = TakeParticle();
				LaunchParticle(particle, flight, fromPoint, flight.BurstDuration + spread, OnLanded);
			}

			void OnLanded()
			{
				m_OnParticleAttracted?.Invoke();
				if (++landedCount == amount)
				{
					Complete(flight, onComplete);
				}
			}
		}

		private void LaunchParticle(AttractableParticleUI particle, Flight flight, Vector2 fromPoint, float launchDelay, Action onLanded)
		{
			// [recovered] (launchDelay is used as the burst duration; eases OutCubic/OutBack/InBack(WindUp) from the x86)
			RectTransform particleTransform = particle.RectTransform;
			Vector2 burstPoint = Random.insideUnitCircle.normalized * Random.Range(flight.BurstRadius.x, flight.BurstRadius.y) + fromPoint;
			float launchTilt = Random.Range(0f - flight.BurstTilt, flight.BurstTilt);
			float bend = ChooseBend(flight, burstPoint);
			SetRandomSprite(particle);
			particleTransform.localPosition = new Vector3(fromPoint.x, fromPoint.y, 0f);
			particleTransform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f - flight.BurstTilt, flight.BurstTilt));
			particleTransform.localScale = Vector3.zero;
			particle.Activate();
			DOTween.Sequence().SetTarget(particle).SetUpdate(true)
				.Append(particleTransform.DOLocalMove(new Vector3(burstPoint.x, burstPoint.y, 0f), launchDelay).SetEase(Ease.OutCubic))
				.Join(particleTransform.DOScale(flight.Scale, flight.BurstDuration).SetEase(Ease.OutBack))
				.Join(particleTransform.DOLocalRotate(new Vector3(0f, 0f, launchTilt), launchDelay).SetEase(Ease.OutCubic))
				.Append(DOVirtual.Float(0f, 1f, Random.Range(flight.Duration.x, flight.Duration.y), progress =>
				{
					FollowFlight(particleTransform, flight.Scale, burstPoint, launchTilt, bend, progress);
				}).SetEase(Ease.InBack, flight.WindUp))
				.OnComplete(() =>
				{
					DeactivateParticle(particle);
					onLanded();
				});
		}

		private void FollowFlight(RectTransform particleTransform, float launchScale, Vector2 launchPoint, float launchTilt, float bend, float progress)
		{
			// [recovered] (GetBendPoint and GetLandingScale inlined: quadratic bezier launch -> bend -> attractor)
			Vector2 landingPoint = GetAttractorPoint();
			Vector2 bendPoint = GetBendPoint(launchPoint, landingPoint, bend);
			float inverse = 1f - progress;
			Vector2 position = launchPoint * (inverse * inverse) + bendPoint * (2f * inverse * progress) + landingPoint * (progress * progress);
			particleTransform.localPosition = position;
			float scale = Mathf.LerpUnclamped(launchScale, GetLandingScale(particleTransform), progress);
			particleTransform.localScale = Vector3.one * scale;
			particleTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpUnclamped(launchTilt, 0f, progress));
		}

		private float ChooseBend(Flight flight, Vector2 launchPoint)
		{
			// [recovered] (IsOnScreen inlined)
			float bend = Random.Range(flight.Bend.x, flight.Bend.y) * ((0.5f > Random.value) ? (-1f) : 1f);
			Vector2 bendPoint = GetBendPoint(launchPoint, GetAttractorPoint(), bend);
			if (!IsOnScreen(bendPoint))
			{
				bend = 0f - bend;
			}
			return bend;
		}

		private static Vector2 GetBendPoint(Vector2 launchPoint, Vector2 landingPoint, float bend)
		{
			// [recovered]
			Vector2 delta = landingPoint - launchPoint;
			return new Vector2(delta.x * 0.5f + launchPoint.x - delta.y * bend, delta.y * 0.5f + launchPoint.y + delta.x * bend);
		}

		private bool IsOnScreen(Vector2 containerPoint)
		{
			// [recovered]
			Camera uiCamera = cameraService.UICamera;
			Rect pixelRect = uiCamera.pixelRect;
			Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(uiCamera, container.TransformPoint(containerPoint));
			return pixelRect.Contains(screenPoint);
		}

		private Vector2 GetAttractorPoint()
		{
			// [recovered]
			Rect rect = attractor.rect;
			Vector3 worldPoint = attractor.TransformPoint(rect.center);
			return container.InverseTransformPoint(worldPoint);
		}

		private float GetLandingScale(RectTransform particleTransform)
		{
			// [recovered]
			Rect rect = attractor.rect;
			float ratio = attractor.lossyScale.x / container.lossyScale.x;
			float width = rect.width * ratio;
			float height = rect.height * ratio;
			Rect particleRect = particleTransform.rect;
			return Mathf.Min(width / particleRect.width, height / particleRect.height);
		}

		private Vector2 ProjectIntoContainer(Vector3 worldPoint)
		{
			// [recovered]
			Vector3 screenPoint = cameraService.MainCamera.Camera.WorldToScreenPoint(worldPoint);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(container, screenPoint, cameraService.UICamera, out Vector2 localPoint);
			return localPoint;
		}

		private void Complete(Flight flight, Action onComplete)
		{
			// [recovered] (IVibrationsService slot 7 = TriggerLightImpact)
			if (useVibrations && flight.Rumbles)
			{
				vibrationsService.TriggerLightImpact();
			}
			onComplete?.Invoke();
			m_OnCompleted?.Invoke();
		}

		private void FillPool()
		{
			// [recovered]
			while (activeParticles.Count + pooledParticles.Count < poolSize)
			{
				CreateParticle();
			}
		}

		private void CreateParticle()
		{
			// [recovered]
			AttractableParticleUI particle = AssetsProvider.Instantiate(particlePrefab, container);
			particle.Deactivate();
			pooledParticles.Add(particle);
		}

		private AttractableParticleUI TakeParticle()
		{
			// [recovered]
			if (pooledParticles.Count == 0)
			{
				CreateParticle();
			}
			AttractableParticleUI particle = pooledParticles[pooledParticles.Count - 1];
			pooledParticles.RemoveAt(pooledParticles.Count - 1);
			activeParticles.Add(particle);
			return particle;
		}

		private void DeactivateParticle(AttractableParticleUI particle)
		{
			// [recovered]
			if (particle.IsActive)
			{
				activeParticles.Remove(particle);
				pooledParticles.Add(particle);
				particle.Deactivate();
			}
		}

		private void SetRandomSprite(AttractableParticleUI particle)
		{
			// [recovered]
			if (sprites.Length != 0)
			{
				particle.SetSprite(sprites[Random.Range(0, sprites.Length)]);
			}
		}
	}
}
