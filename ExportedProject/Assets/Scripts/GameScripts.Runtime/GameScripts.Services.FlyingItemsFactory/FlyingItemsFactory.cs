using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Currency.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.UIService;
using UnityEngine;

namespace GameScripts.Services.FlyingItemsFactory
{
	public class FlyingItemsFactory : IFlyingItemsFactory, IService, IInjectable
	{
		private IUIService uiFactory;

		private IConfigsProvider configsProvider;

		// [recovered]
		private readonly List<FlyingItem> flyingItems = new List<FlyingItem>();

		// [recovered]
		[Inject]
		private void Construct(IUIService uiFactory, IConfigsProvider configsProvider)
		{
			this.configsProvider = configsProvider;
			this.uiFactory = uiFactory;
			FlyingItem.OnDestroyedGlobal -= FlyingItemOnDestroyedGlobal;
			FlyingItem.OnDestroyedGlobal += FlyingItemOnDestroyedGlobal;
		}

		// [recovered]
		~FlyingItemsFactory()
		{
			FlyingItem.OnDestroyedGlobal -= FlyingItemOnDestroyedGlobal;
		}

		// [recovered]
		private void FlyingItemOnDestroyedGlobal(FlyingItem flyingItem)
		{
			flyingItems.Remove(flyingItem);
		}

		// [recovered] (UI parent = UI.Canvas transform, read from the UI object at +0x20)
		private FlyingItem SpawnFlyingItem(FlyingItemId id)
		{
			FlyingItemsConfig.FlyingItemConfig config = configsProvider.GetConfig<FlyingItemsConfig>().GetConfig(id);
			Transform parent = null;
			if ((object)config.Prefab != null && config.Prefab is FlyingItemUI)
			{
				parent = uiFactory.UI.Canvas.transform;
			}
			FlyingItem flyingItem = GameScripts.Services.AssetsProvider.AssetsProvider.Instantiate(config.Prefab, parent);
			flyingItems.Add(flyingItem);
			return flyingItem;
		}

		// [recovered]
		private bool CanSpawn()
		{
			if (flyingItems == null || configsProvider == null)
			{
				return false;
			}
			FlyingItemsConfig config = configsProvider.GetConfig<FlyingItemsConfig>();
			return config != null && flyingItems.Count <= config.MaxFlyingItemsCount;
		}

		// [recovered]
		public FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position)
		{
			if (!CanSpawn())
			{
				return null;
			}
			FlyingItem flyingItem = SpawnFlyingItem(id);
			flyingItem.Play(position);
			return flyingItem;
		}

		// [recovered]
		public FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, Price price)
		{
			if (!CanSpawn())
			{
				return null;
			}
			FlyingItem flyingItem = SpawnFlyingItem(id);
			flyingItem.Play(position, price);
			return flyingItem;
		}

		// [recovered]
		public FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, string text)
		{
			if (!CanSpawn())
			{
				return null;
			}
			FlyingItem flyingItem = SpawnFlyingItem(id);
			flyingItem.Play(position, text);
			return flyingItem;
		}

		// [recovered]
		public FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, string text, Color color)
		{
			if (!CanSpawn())
			{
				return null;
			}
			FlyingItem flyingItem = SpawnFlyingItem(id);
			flyingItem.Play(position, text, color);
			return flyingItem;
		}

		// [recovered]
		public FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, string text, Color color, float duration)
		{
			if (!CanSpawn())
			{
				return null;
			}
			FlyingItem flyingItem = SpawnFlyingItem(id);
			flyingItem.Play(position, text, color, duration);
			return flyingItem;
		}
	}
}
