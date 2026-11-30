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
		protected float duration;

		[SerializeField]
		protected bool autoPlay;

		protected string tweenId;

		private bool isInitialized;

		public float Duration => 0f;

		public bool IsPlaying { get; private set; }

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void TryInitialize()
		{
		}

		protected virtual void OnInitialize()
		{
		}

		public virtual void StartAnimation()
		{
		}

		public virtual void StopAnimation()
		{
		}
	}
}
