using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons
{
	[RequireComponent(typeof(CubequadButton))]
	public class CubequadButtonScrollRectDetector : MonoBehaviour
	{
		private void Start()
		{
			// [recovered]
			DOVirtual.DelayedCall(0.1f, () =>
			{
				CubequadButton component = GetComponent<CubequadButton>();
				ScrollRect componentInParent = GetComponentInParent<ScrollRect>();
				if ((bool)componentInParent)
				{
					component.parentScrollRect = componentInParent;
				}
			}).SetId(GetEntityId().ToString());
		}

		private void OnDestroy()
		{
			// [recovered]
			DOTween.Kill(GetEntityId().ToString());
		}
	}
}
