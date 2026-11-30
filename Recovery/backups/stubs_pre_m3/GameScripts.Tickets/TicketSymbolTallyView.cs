using System;
using GameScripts.TicketTiers;
using GameScripts.UI.Common;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Tickets
{
	public class TicketSymbolTallyView : UIPanel
	{
		[SerializeField]
		private TicketSymbolTallyRowView[] rows;

		private void OnDestroy()
		{
		}

		public void Show(Func<TicketTierId, int> getFoundCount)
		{
		}

		public void Hide()
		{
		}

		public void HideNow()
		{
		}

		public void CountUp(TicketTierId symbol, int count)
		{
		}

		private void StartFollowingLanguage()
		{
		}

		private void StopFollowingLanguage()
		{
		}

		private void ShowTiersInLanguage(Locale language)
		{
		}

		private void MarkLeader()
		{
		}

		private TicketSymbolTallyRowView GetRow(TicketTierId symbol)
		{
			return null;
		}
	}
}
