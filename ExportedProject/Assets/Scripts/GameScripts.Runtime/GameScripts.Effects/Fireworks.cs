using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace GameScripts.Effects
{
	[ExecuteInEditMode]
	public class Fireworks : MonoBehaviour
	{
		[Serializable]
		public struct Vector2Random
		{
			public float xMin;

			public float xMax;

			public float yMin;

			public float yMax;
		}

		[SerializeField]
		private float delay;

		[SerializeField]
		private Camera camera;

		[SerializeField]
		private float distanceFromCamera;

		[SerializeField]
		private Vector2Random[] optinalRules;

		[SerializeField]
		[Tooltip("0 - inf")]
		private int count;

		[SerializeField]
		private Vector2 viewportScale = Vector2.one; // [recovered]

		[SerializeField]
		private Vector2 viewportOffset = Vector2.zero; // [recovered]

		[SerializeField]
		private float worldRadius = 2f; // [recovered]

		private Coroutine fireworksCor;

		private ParticleSystem fireworksPS;

		private Vector3 initialPosition;

		public event Action OnPlay;

		// [recovered]
		private void Awake()
		{
			initialPosition = transform.position;
			fireworksPS = GetComponent<ParticleSystem>();
		}

		// [recovered]
		public void Initialize(Camera camera)
		{
			this.camera = camera;
		}

		// [recovered]
		[ContextMenu("StartFireworks")]
		public void StartFireworks()
		{
			if (fireworksCor != null)
			{
				StopCoroutine(fireworksCor);
			}
			fireworksCor = StartCoroutine(FireworksCor(count));
		}

		// [recovered]
		[ContextMenu("StartFireworks")]
		public void StartFireworksWorld()
		{
			DOTween.Kill(fireworksPS.GetEntityId().ToString());
			DOTween.Sequence().SetId(fireworksPS.GetEntityId().ToString()).SetLoops(count == 0 ? -1 : count).AppendCallback(Play).AppendInterval(delay);
			OnPlay?.Invoke();
			void Play()
			{
				transform.position = initialPosition + Random.insideUnitSphere * worldRadius;
				fireworksPS.Play();
			}
		}

		// [recovered]
		[ContextMenu("StopFireworks")]
		public void StopFireworks()
		{
			if (fireworksCor != null)
			{
				StopCoroutine(fireworksCor);
			}
			DOTween.Kill(fireworksPS.GetEntityId().ToString());
		}

		// [recovered]
		[ContextMenu("StopFireworksNow")]
		public void StopFireworksNow()
		{
			if (fireworksCor != null)
			{
				StopCoroutine(fireworksCor);
			}
			DOTween.Kill(fireworksPS.GetEntityId().ToString());
			fireworksPS.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}

		// [recovered] (PlayRandom / PlayAtViewportPosition inlined; count 0 = endless)
		private IEnumerator FireworksCor(int count)
		{
			int currentCount = 0;
			while (count == 0 || currentCount < count)
			{
				Vector3 viewportPoint;
				if (currentCount >= optinalRules.Length)
				{
					viewportPoint = new Vector3(Random.value * viewportScale.x + viewportOffset.x, Random.value * viewportScale.y + viewportOffset.y, distanceFromCamera);
				}
				else
				{
					Vector2Random rule = optinalRules[currentCount];
					viewportPoint = new Vector3(Random.Range(rule.xMin, rule.xMax), Random.Range(rule.yMin, rule.yMax), distanceFromCamera);
				}
				transform.position = camera.ViewportToWorldPoint(viewportPoint);
				fireworksPS.Play();
				currentCount++;
				yield return new WaitForSecondsRealtime(delay);
			}
		}

		// [recovered]
		public void PlayAtViewportPosition(Vector2Random viewportPosition)
		{
			transform.position = camera.ViewportToWorldPoint(new Vector3(Random.Range(viewportPosition.xMin, viewportPosition.xMax), Random.Range(viewportPosition.yMin, viewportPosition.yMax), distanceFromCamera));
			fireworksPS.Play();
		}

		// [recovered]
		public void PlayRandom()
		{
			transform.position = camera.ViewportToWorldPoint(new Vector3(Random.value * viewportScale.x + viewportOffset.x, Random.value * viewportScale.y + viewportOffset.y, distanceFromCamera));
			fireworksPS.Play();
		}
	}
}
