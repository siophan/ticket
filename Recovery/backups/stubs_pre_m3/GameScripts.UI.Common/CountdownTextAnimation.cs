using GameScripts.AttractAttentionAnimations;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class CountdownTextAnimation : AttractAnimation
	{
		[SerializeField]
		private TMP_Text text;

		[SerializeField]
		private AttractAnimationPopup popupAnimation;

		public override void StartAnimation()
		{
		}

		public override void StopAnimation()
		{
		}
	}
}
