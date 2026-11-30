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

		// [recovered]
		private void Awake()
		{
			Initialize();
		}

		// [recovered]
		private void Initialize()
		{
			if (!isInitialized)
			{
				isInitialized = true;
				textMeshPro = GetComponent<TMP_Text>();
				rectTransform = GetComponent<RectTransform>();
			}
		}

		// [recovered]
		private void Update()
		{
			if (!autoUpdate)
			{
				return;
			}
			if (textMeshPro.text == lastText && textMeshPro.fontSize == lastFontSize)
			{
				return;
			}
			UpdateSize();
			lastText = textMeshPro.text;
			lastFontSize = textMeshPro.fontSize;
		}

		// [recovered:inferred] TMP virtual calls unresolved: read as ForceMeshUpdate() and GetPreferredValues()
		public void UpdateSize()
		{
			Initialize();
			textMeshPro.ForceMeshUpdate();
			Vector3 boundsSize = textMeshPro.textBounds.size;
			if (!(Error < boundsSize.x) || !(Error < boundsSize.y))
			{
				return;
			}
			Vector2 preferred = textMeshPro.GetPreferredValues();
			Vector2 sizeDelta = rectTransform.sizeDelta;
			switch (orientation)
			{
			case OrientationType.Both:
				sizeDelta = preferred;
				break;
			case OrientationType.Horizontal:
				sizeDelta.x = preferred.x;
				break;
			case OrientationType.Vertical:
				sizeDelta.y = preferred.y;
				break;
			}
			rectTransform.sizeDelta = sizeDelta;
		}
	}
}
