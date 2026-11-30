using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Tickets
{
	public class TicketTierLettering : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private SpriteRenderer ornament;

		[SerializeField]
		private bool uppercase;

		[SerializeField]
		private float archHeight;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		public void Fill(string text, Locale language)
		{
		}

		public void SetOpacity(float opacity)
		{
		}

		private void ConnectTextRendering()
		{
		}

		private void CurveLettering(TMP_TextInfo textInfo)
		{
		}
	}
}
