using GameScripts.Currency.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Currency.AdaptivePriceView
{
	public class AdaptivePriceViewItem : MonoBehaviour
	{
		[SerializeField]
		private Image icon;

		[SerializeField]
		private TMP_Text text;

		private FitToTextSize fitToTextSize;

		private FitToChildrenSize fitToChildrenSize;

		private bool isInitialized;

		private void Awake()
		{
		}

		private void Initialize()
		{
		}

		public void SetData(Sprite icon, string text)
		{
		}

		public void SetData(CurrencyId currencyId, string text)
		{
		}

		public void SetData(string text)
		{
		}

		public void SetTextColor(Color color)
		{
		}
	}
}
