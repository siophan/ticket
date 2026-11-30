using UnityEngine;

namespace GameScripts.AttractAttentionAnimations
{
	public class AttractAnimationRotation : AttractAnimation
	{
		[SerializeField]
		private float initialDelay;

		[SerializeField]
		private Vector3 rotationAmount;

		[SerializeField]
		private int loopsCount;

		private Quaternion initialLocalRotation;

		private void TrySaveInitialRotation()
		{
		}

		public override void StartAnimation()
		{
		}

		public override void StopAnimation()
		{
		}
	}
}
