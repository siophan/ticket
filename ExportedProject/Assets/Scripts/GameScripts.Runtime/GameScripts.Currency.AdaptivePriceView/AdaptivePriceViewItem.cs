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
				fitToTextSize = GetComponentInChildren<FitToTextSize>();
				fitToChildrenSize = GetComponent<FitToChildrenSize>();
			}
		}

		// [recovered]
		public void SetData(Sprite icon, string text)
		{
			Initialize();
			this.icon.sprite = icon;
			this.text.text = text;
			if ((bool)fitToTextSize)
			{
				fitToTextSize.UpdateSize();
			}
			if ((bool)fitToChildrenSize)
			{
				fitToChildrenSize.UpdateSize();
			}
		}

		// [recovered]
		public void SetData(CurrencyId currencyId, string text)
		{
			int textSpriteIndex = CurrenciesConfig.GetTextSpriteIndex(currencyId);
			SetData($"<sprite={textSpriteIndex}>{text}");
		}

		// [recovered]
		public void SetData(string text)
		{
			Initialize();
			this.text.text = text;
			if ((bool)fitToTextSize)
			{
				fitToTextSize.UpdateSize();
			}
			if ((bool)fitToChildrenSize)
			{
				fitToChildrenSize.UpdateSize();
			}
		}

		// [recovered]
		public void SetTextColor(Color color)
		{
			text.color = color;
		}
	}
}
