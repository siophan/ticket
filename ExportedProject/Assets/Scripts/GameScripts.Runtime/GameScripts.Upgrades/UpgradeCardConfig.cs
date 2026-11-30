using System;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Upgrades
{
	[Serializable]
	public class UpgradeCardConfig
	{
		[field: SerializeField]
		public LocalizedString Title { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString Label { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public Sprite Icon { get; private set; }

		[field: SerializeField]
		public LocalizedString EffectLine { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString Message { get; private set; } = new LocalizedString();
	}
}
