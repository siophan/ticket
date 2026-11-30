using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.Currency.AdaptivePriceView
{
	public class AdaptivePriceView : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private AdaptivePriceViewItem itemPrefab;

		[SerializeField]
		private RectTransform content;

		private readonly List<AdaptivePriceViewItem> items = new List<AdaptivePriceViewItem>();

		private IConfigsProvider configsProvider;

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
			this.configsProvider = configsProvider;
		}

		// [recovered]
		public void Fill(Price price)
		{
			Clear();
			CurrenciesConfig currenciesConfig = configsProvider.GetConfig<CurrenciesConfig>();
			for (int i = 0; i < price.Currencies.Count; i++)
			{
				GameScripts.Currency.Common.Currency currency = price.Currencies[i];
				if (currenciesConfig.GetConfig(currency.Id).VisibleInViews)
				{
					CurrencyConfig config = currenciesConfig.GetConfig(currency.Id);
					SpawnItem(config.Icon, TextExtensions.GetNumberWithAbbreviation(currency.Amount));
				}
			}
		}

		// [recovered]
		public void FillNoIcon(Price price)
		{
			Clear();
			CurrenciesConfig currenciesConfig = configsProvider.GetConfig<CurrenciesConfig>();
			for (int i = 0; i < price.Currencies.Count; i++)
			{
				GameScripts.Currency.Common.Currency currency = price.Currencies[i];
				if (currenciesConfig.GetConfig(currency.Id).VisibleInViews)
				{
					SpawnItem(currency.Id, TextExtensions.GetNumberWithAbbreviation(currency.Amount));
				}
			}
		}

		// [recovered]
		public void FillNoIcon(Price price, string prefix)
		{
			Clear();
			CurrenciesConfig currenciesConfig = configsProvider.GetConfig<CurrenciesConfig>();
			for (int i = 0; i < price.Currencies.Count; i++)
			{
				GameScripts.Currency.Common.Currency currency = price.Currencies[i];
				if (currenciesConfig.GetConfig(currency.Id).VisibleInViews)
				{
					SpawnItem(currency.Id, prefix + TextExtensions.GetNumberWithAbbreviation(currency.Amount));
				}
			}
		}

		// [recovered]
		public void Fill(Price price, string prefix)
		{
			Clear();
			CurrenciesConfig currenciesConfig = configsProvider.GetConfig<CurrenciesConfig>();
			for (int i = 0; i < price.Currencies.Count; i++)
			{
				GameScripts.Currency.Common.Currency currency = price.Currencies[i];
				if (currenciesConfig.GetConfig(currency.Id).VisibleInViews)
				{
					CurrencyConfig config = currenciesConfig.GetConfig(currency.Id);
					SpawnItem(config.Icon, prefix + TextExtensions.GetNumberWithAbbreviation(currency.Amount));
				}
			}
		}

		// [recovered]
		public void Fill(params (Sprite, string)[] items)
		{
			Clear();
			for (int i = 0; i < items.Length; i++)
			{
				SpawnItem(items[i].Item1, items[i].Item2);
			}
		}

		// [recovered]
		public void Fill(params string[] texts)
		{
			Clear();
			for (int i = 0; i < texts.Length; i++)
			{
				InstantiateItem().SetData(texts[i]);
			}
		}

		// [recovered]
		public void Clear()
		{
			for (int i = content.childCount - 1; i >= 0; i--)
			{
				UnityEngine.Object.Destroy(content.GetChild(i).gameObject);
			}
			items.Clear();
		}

		// [recovered]
		public void SetTextColor(Color color)
		{
			for (int i = 0; i < items.Count; i++)
			{
				items[i].SetTextColor(color);
			}
		}

		// [recovered]
		public void SetCurrentItemsText(string newText)
		{
			for (int i = 0; i < items.Count; i++)
			{
				items[i].SetData(newText);
			}
		}

		// [recovered]
		private void SpawnItem(Sprite icon, string text)
		{
			InstantiateItem().SetData(icon, text);
		}

		// [recovered]
		private void SpawnItem(CurrencyId currencyId, string text)
		{
			AdaptivePriceViewItem item = InstantiateItem();
			int textSpriteIndex = CurrenciesConfig.GetTextSpriteIndex(currencyId);
			item.SetData($"<sprite={textSpriteIndex}>{text}");
		}

		// [recovered]
		private void SpawnItem(string text)
		{
			InstantiateItem().SetData(text);
		}

		// [recovered]
		private AdaptivePriceViewItem InstantiateItem()
		{
			AdaptivePriceViewItem item = UnityEngine.Object.Instantiate(itemPrefab, content);
			items.Add(item);
			return item;
		}
	}
}
