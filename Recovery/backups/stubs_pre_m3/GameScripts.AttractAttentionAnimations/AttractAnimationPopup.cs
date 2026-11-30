using UnityEngine;

namespace GameScripts.AttractAttentionAnimations
{
	public class AttractAnimationPopup : AttractAnimation
	{
		[SerializeField]
		private float scaleMultiplier;

		[SerializeField]
		private int loopsCount;

		private Vector3 initialScale;

		protected override void OnInitialize()
		{
		}

		public override void StartAnimation()
		{
		}

		public void StartAnimation(float scaleMultiplier)
		{
		}

		public override void StopAnimation()
		{
		}
	}
}
