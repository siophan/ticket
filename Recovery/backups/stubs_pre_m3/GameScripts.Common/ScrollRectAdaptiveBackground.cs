using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Common
{
	[RequireComponent(typeof(ScrollRect))]
	[ExecuteInEditMode]
	public class ScrollRectAdaptiveBackground : MonoBehaviour
	{
		[SerializeField]
		private RectTransform background;

		[SerializeField]
		private float heightOffset;

		private ScrollRect scrollRect;

		private RectTransform scrollRectTransform;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
