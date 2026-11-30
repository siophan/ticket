using UnityEngine;

namespace GameScripts.UI.Common
{
	public class ShrinkToFitParent : MonoBehaviour
	{
		[SerializeField]
		private float margin;

		private Vector3 authoredScale;

		private bool isAuthoredScaleKnown;

		private void OnEnable()
		{
		}

		private void RememberAuthoredScale()
		{
		}
	}
}
