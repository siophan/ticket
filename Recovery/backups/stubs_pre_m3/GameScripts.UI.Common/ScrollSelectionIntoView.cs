using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	[RequireComponent(typeof(ScrollRect))]
	public class ScrollSelectionIntoView : MonoBehaviour
	{
		[SerializeField]
		private float margin;

		[SerializeField]
		[Unit(Units.Second)]
		private float scrollDuration;

		private readonly Vector3[] corners;

		private ScrollRect scrollRect;

		private GameObject shown;

		private Tween scroll;

		private ScrollRect ScrollRect => null;

		private void LateUpdate()
		{
		}

		private void ScrollTo(RectTransform target)
		{
		}
	}
}
