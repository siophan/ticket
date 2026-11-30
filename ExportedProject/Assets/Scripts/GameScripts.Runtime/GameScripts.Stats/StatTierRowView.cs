using GameScripts.TicketTiers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Stats
{
	public class StatTierRowView : StatRowView
	{
		[SerializeField]
		private TicketTierId tier;

		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private RawImage symbol;

		// [recovered]
		public TicketTierId Tier => tier;

		// [recovered]
		public void Show(TicketTiersConfig.TicketTierConfig config, string valueText)
		{
			label.text = config.DisplayName.GetLocalizedString();
			label.color = config.Color;
			symbol.texture = config.Symbol;
			Value.color = config.Color;
			Value.text = valueText;
			Detail.gameObject.SetActive(false);
			ShowRoot();
		}
	}
}
