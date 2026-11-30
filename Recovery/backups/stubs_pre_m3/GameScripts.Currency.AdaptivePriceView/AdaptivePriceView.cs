using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Currency.AdaptivePriceView
{
	public class AdaptivePriceView : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private AdaptivePriceViewItem itemPrefab;

		[SerializeField]
		private RectTransform content;

		private readonly List<AdaptivePriceViewItem> items;

		private IConfigsProvider configsProvider;

		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
		}

		public void Fill(Price price)
		{
		}

		public void FillNoIcon(Price price)
		{
		}

		public void FillNoIcon(Price price, string prefix)
		{
		}

		public void Fill(Price price, string prefix)
		{
		}

		public void Fill(params (Sprite, string)[] items)
		{
		}

		public void Fill(params string[] texts)
		{
		}

		public void Clear()
		{
		}

		public void SetTextColor(Color color)
		{
		}

		public void SetCurrentItemsText(string newText)
		{
		}

		private void SpawnItem(Sprite icon, string text)
		{
		}

		private void SpawnItem(CurrencyId currencyId, string text)
		{
		}

		private void SpawnItem(string text)
		{
		}

		private AdaptivePriceViewItem InstantiateItem()
		{
			return null;
		}
	}
}
