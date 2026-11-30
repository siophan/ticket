using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.AttractAttentionAnimations
{
	public abstract class AttractAnimation : MonoBehaviour
	{
		[SerializeField]
		[Unit(Units.Second)]
		protected float delay;

		[SerializeField]
		[Unit(Units.Second)]
		protected float duration = 1f; // [recovered] .ctor

		[SerializeField]
		protected bool autoPlay = true; // [recovered] .ctor

		protected string tweenId;

		private bool isInitialized;

		public float Duration => duration; // [recovered]

		public bool IsPlaying { get; private set; }

		// [recovered]
		private void Awake()
		{
			TryInitialize();
		}

		// [recovered]
		private void OnEnable()
		{
			if (autoPlay)
			{
				StartAnimation();
			}
		}

		// [recovered]
		private void OnDisable()
		{
			if (autoPlay)
			{
				StopAnimation();
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			DOTween.Kill(tweenId);
		}

		// [recovered]
		protected void TryInitialize()
		{
			if (!isInitialized)
			{
				OnInitialize();
			}
		}

		// [recovered]
		protected virtual void OnInitialize()
		{
			isInitialized = true;
			tweenId = GetEntityId().ToString();
		}

		// [recovered]
		public virtual void StartAnimation()
		{
			TryInitialize();
			IsPlaying = true;
		}

		// [recovered]
		public virtual void StopAnimation()
		{
			TryInitialize();
			IsPlaying = false;
		}
	}
}
