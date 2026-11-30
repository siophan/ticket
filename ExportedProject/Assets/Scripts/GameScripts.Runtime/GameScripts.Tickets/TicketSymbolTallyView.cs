using System;
using GameScripts.TicketTiers;
using GameScripts.UI.Common;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.Tickets
{
	public class TicketSymbolTallyView : UIPanel
	{
		[SerializeField]
		private TicketSymbolTallyRowView[] rows;

		// [recovered]
		private void OnDestroy()
		{
			StopFollowingLanguage();
		}

		// [recovered]
		public void Show(Func<TicketTierId, int> getFoundCount)
		{
			StartFollowingLanguage();
			for (int i = 0; i < rows.Length; i++)
			{
				rows[i].ShowTier(LocalizationSettings.SelectedLocale);
				rows[i].HideLeadGlowNow();
				rows[i].ShowCount(getFoundCount(rows[i].Symbol));
			}
			MarkLeader();
			ShowRoot();
		}

		// [recovered]
		public void Hide()
		{
			StopFollowingLanguage();
			HideRoot();
		}

		// [recovered]
		public void HideNow()
		{
			StopFollowingLanguage();
			HideRootNow();
		}

		// [recovered]
		public void CountUp(TicketTierId symbol, int count)
		{
			TicketSymbolTallyRowView row = GetRow(symbol);
			row.ShowCount(count);
			row.Pulse();
			MarkLeader();
		}

		// [recovered]
		private void StartFollowingLanguage()
		{
			LocalizationSettings.SelectedLocaleChanged -= ShowTiersInLanguage;
			LocalizationSettings.SelectedLocaleChanged += ShowTiersInLanguage;
		}

		// [recovered]
		private void StopFollowingLanguage()
		{
			LocalizationSettings.SelectedLocaleChanged -= ShowTiersInLanguage;
		}

		// [recovered]
		private void ShowTiersInLanguage(Locale language)
		{
			for (int i = 0; i < rows.Length; i++)
			{
				rows[i].ShowTier(language);
			}
		}

		// [recovered:inferred] tie handling garbled: only a single row with the highest non-zero count glows
		private void MarkLeader()
		{
			int best = 0;
			int leaders = 0;
			for (int i = 0; i < rows.Length; i++)
			{
				int count = rows[i].Count;
				if (count > best)
				{
					best = count;
					leaders = 1;
				}
				else if (count == best)
				{
					leaders++;
				}
			}
			for (int j = 0; j < rows.Length; j++)
			{
				if (best > 0 && leaders == 1 && rows[j].Count == best)
				{
					rows[j].ShowLeadGlow();
				}
				else
				{
					rows[j].HideLeadGlow();
				}
			}
		}

		// [recovered]
		private TicketSymbolTallyRowView GetRow(TicketTierId symbol)
		{
			for (int i = 0; i < rows.Length; i++)
			{
				if (rows[i].Symbol == symbol)
				{
					return rows[i];
				}
			}
			throw new ArgumentOutOfRangeException("symbol", symbol, base.name + " has no row for this symbol.");
		}
	}
}
