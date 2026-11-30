using GameScripts.AttractAttentionAnimations;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class LoadingTextAnimation : AttractAnimation
	{
		[SerializeField]
		private TMP_Text text;

		[SerializeField]
		private string loadingText;

		public override void StartAnimation()
		{
		}

		public override void StopAnimation()
		{
		}
	}
}
