using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.AttractAttentionAnimations
{
	public class AttractAnimationSplash : AttractAnimation
	{
		[SerializeField]
		private MaskableGraphic image;

		[SerializeField]
		private float finalScale;

		[SerializeField]
		private float stopDuration;

		private Vector3 initialScale;

		private Color initialColor;

		protected override void OnInitialize()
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
