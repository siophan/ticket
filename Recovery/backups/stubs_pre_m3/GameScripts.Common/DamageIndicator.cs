using GameScripts.Core.Common;
using GameScripts.Services.FlyingItemsFactory;
using UnityEngine;

namespace GameScripts.Common
{
	[DisallowMultipleComponent]
	public class DamageIndicator : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private float heightAboveHealthBar;

		private IFlyingItemsFactory flyingItemsFactory;

		private Health health;

		private Vector3 SpawnPosition => default;

		[Inject]
		private void Construct(IFlyingItemsFactory flyingItemsFactory)
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Play(float damageAmount)
		{
		}
	}
}
