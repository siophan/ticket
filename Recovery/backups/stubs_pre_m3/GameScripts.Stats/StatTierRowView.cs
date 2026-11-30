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

		public TicketTierId Tier => TicketTierId.Common;

		public void Show(TicketTiersConfig.TicketTierConfig config, string valueText)
		{
		}
	}
}
