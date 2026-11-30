using System;
using GameScripts.Core.Common;
using GameScripts.Services.FlyingItemsFactory;
using UnityEngine;

namespace GameScripts.Common
{
	[DisallowMultipleComponent]
	public class DamageIndicator : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private float heightAboveHealthBar = 0.3f;

		private IFlyingItemsFactory flyingItemsFactory;

		private Health health;

		// [recovered]
		private Vector3 SpawnPosition => health.HealthBar.transform.position + Vector3.up * heightAboveHealthBar;

		// [recovered]
		[Inject]
		private void Construct(IFlyingItemsFactory flyingItemsFactory)
		{
			this.flyingItemsFactory = flyingItemsFactory;
		}

		// [recovered]
		private void Awake()
		{
			health = GetComponent<Health>();
		}

		// [recovered]
		private void OnEnable()
		{
			health.OnDamaged += Play;
		}

		// [recovered]
		private void OnDisable()
		{
			health.OnDamaged -= Play;
		}

		// [recovered:inferred] text "-{Math.Round(damage)}"; FlyingItemId.Damage inferred (interface slot 3 = SpawnFlyingItem(id, pos, text))
		public void Play(float damageAmount)
		{
			int amount = (int)Math.Round(damageAmount);
			flyingItemsFactory.SpawnFlyingItem(FlyingItemId.Damage, SpawnPosition, $"-{amount}");
		}
	}
}
