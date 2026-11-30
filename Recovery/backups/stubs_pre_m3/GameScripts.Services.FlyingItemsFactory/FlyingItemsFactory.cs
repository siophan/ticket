using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Currency.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.UIService;
using UnityEngine;

namespace GameScripts.Services.FlyingItemsFactory
{
	public class FlyingItemsFactory : IFlyingItemsFactory, IService, IInjectable
	{
		private IUIService uiFactory;

		private IConfigsProvider configsProvider;

		private readonly List<FlyingItem> flyingItems;

		[Inject]
		private void Construct(IUIService uiFactory, IConfigsProvider configsProvider)
		{
		}

		~FlyingItemsFactory()
		{
		}

		private void FlyingItemOnDestroyedGlobal(FlyingItem flyingItem)
		{
		}

		private FlyingItem SpawnFlyingItem(FlyingItemId id)
		{
			return null;
		}

		public FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position)
		{
			return null;
		}

		public FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, Price price)
		{
			return null;
		}

		public FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, string text)
		{
			return null;
		}

		public FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, string text, Color color)
		{
			return null;
		}

		public FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, string text, Color color, float duration)
		{
			return null;
		}
	}
}
