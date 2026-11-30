using UnityEngine;

namespace GameScripts.AttractAttentionAnimations
{
	public class AttractAnimationPunchScale : AttractAnimation
	{
		[SerializeField]
		private float strength;

		[SerializeField]
		private int vibrato;

		[SerializeField]
		private float elasticity;

		private Vector3 initialScale;

		protected override void OnInitialize()
		{
		}

		private void TrySaveInitialScale()
		{
		}

		public override void StartAnimation()
		{
		}

		public override void StopAnimation()
		{
		}

		private void CompleteAnimation()
		{
		}

		private void RestoreInitialScale()
		{
		}
	}
}
