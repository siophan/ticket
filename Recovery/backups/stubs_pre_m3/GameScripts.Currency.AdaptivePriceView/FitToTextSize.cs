using TMPro;
using UnityEngine;

namespace GameScripts.Currency.AdaptivePriceView
{
	[ExecuteAlways]
	[RequireComponent(typeof(TMP_Text))]
	public class FitToTextSize : MonoBehaviour
	{
		private enum OrientationType
		{
			Both,
			Horizontal,
			Vertical
		}

		[SerializeField]
		private OrientationType orientation;

		[SerializeField]
		private bool autoUpdate;

		private bool isInitialized;

		private TMP_Text textMeshPro;

		private RectTransform rectTransform;

		private string lastText;

		private float lastFontSize;

		private const float Error = 0.001f;

		private void Awake()
		{
		}

		private void Initialize()
		{
		}

		private void Update()
		{
		}

		public void UpdateSize()
		{
		}
	}
}
