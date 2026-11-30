using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Currency.Common;
using UnityEngine;

namespace GameScripts.Services.FlyingItemsFactory
{
	public interface IFlyingItemsFactory : IService, IInjectable
	{
		FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, string text, Color color, float duration);

		FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position);

		FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, Price price);

		FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, string text);

		FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, string text, Color color);
	}
}
