using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.BugReports;
using GameScripts.Services.AssetsProvider;
using GameScripts.UI.Windows.Settings;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.DebugMenu.Report
{
	public class LogListView : MonoBehaviour
	{
		[Serializable]
		private class FilterTab
		{
			[field: SerializeField]
			public SettingsTab Tab { get; private set; }

			[field: SerializeField]
			public LogFilter Filter { get; private set; }
		}

		[SerializeField]
		private LogRowView rowPrefab;

		[SerializeField]
		private RectTransform rows;

		[SerializeField]
		private ScrollRect scrollRect;

		[SerializeField]
		private TMP_Text counts;

		[SerializeField]
		private FilterTab[] filterTabs;

		[SerializeField]
		private string countsFormat = "Errors {0}   Warnings {1}   Messages {2}";

		[SerializeField]
		private int maxRows = 300;

		[SerializeField]
		[Unit(Units.Second)]
		private float refreshInterval = 0.5f;

		private readonly List<LogEntry> entries = new List<LogEntry>();

		private readonly List<LogRowView> spawnedRows = new List<LogRowView>();

		private LogFilter filter;

		private LogEntry picked;

		private int shownVersion = -1;

		private float nextRefreshTime;

		[CompilerGenerated]
		private Action<LogEntry> m_OnEntryPicked;

		// [recovered]
		public LogEntry PickedEntry => picked;

		public event Action<LogEntry> OnEntryPicked
		{
			[CompilerGenerated]
			add
			{
				m_OnEntryPicked = (Action<LogEntry>)Delegate.Combine(m_OnEntryPicked, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnEntryPicked = (Action<LogEntry>)Delegate.Remove(m_OnEntryPicked, value);
			}
		}

		// [recovered]
		private void OnEnable()
		{
			for (int i = 0; i < filterTabs.Length; i++)
			{
				filterTabs[i].Tab.OnClicked += SelectFilter;
			}
			ShowFilterTabs();
			Refresh();
		}

		// [recovered]
		private void OnDisable()
		{
			for (int i = 0; i < filterTabs.Length; i++)
			{
				filterTabs[i].Tab.OnClicked -= SelectFilter;
			}
		}

		// [recovered]
		private void Update()
		{
			if (LogRecorder.Version != shownVersion && !(Time.unscaledTime < nextRefreshTime))
			{
				Refresh();
			}
		}

		// [recovered]
		private void SelectFilter(SettingsTab tab)
		{
			for (int i = 0; i < filterTabs.Length; i++)
			{
				if (filterTabs[i].Tab == tab)
				{
					filter = filterTabs[i].Filter;
				}
			}
			ShowFilterTabs();
			Refresh();
		}

		// [recovered] SettingsTab.ShowSelected/HideSelected inlined
		private void ShowFilterTabs()
		{
			for (int i = 0; i < filterTabs.Length; i++)
			{
				if (filterTabs[i].Filter == filter)
				{
					filterTabs[i].Tab.ShowSelected();
				}
				else
				{
					filterTabs[i].Tab.HideSelected();
				}
			}
		}

		// [recovered] TryPickNewestUnseenError and IsShown inlined; newest entries first
		private void Refresh()
		{
			shownVersion = LogRecorder.Version;
			nextRefreshTime = Time.unscaledTime + refreshInterval;
			LogRecorder.CopyEntries(entries);
			counts.text = string.Format(countsFormat, LogRecorder.ErrorCount, LogRecorder.WarningCount, LogRecorder.MessageCount);
			bool pickedNew = TryPickNewestUnseenError();
			int shown = 0;
			for (int i = entries.Count - 1; i >= 0; i--)
			{
				if (shown >= maxRows)
				{
					break;
				}
				if (IsShown(entries[i]))
				{
					GetRow(shown).Show(entries[i], entries[i] == picked);
					shown++;
				}
			}
			for (int j = shown; j < spawnedRows.Count; j++)
			{
				spawnedRows[j].gameObject.SetActive(false);
			}
			if (pickedNew)
			{
				m_OnEntryPicked?.Invoke(picked);
			}
		}

		// [recovered] switches Warnings/Messages filter back to All so the picked error is visible
		private bool TryPickNewestUnseenError()
		{
			if (!LogRecorder.HasUnseenErrors)
			{
				return false;
			}
			LogRecorder.MarkErrorsSeen();
			for (int i = entries.Count - 1; i >= 0; i--)
			{
				if (entries[i].IsError)
				{
					picked = entries[i];
					if (filter == LogFilter.Warnings || filter == LogFilter.Messages)
					{
						filter = LogFilter.All;
						ShowFilterTabs();
					}
					return true;
				}
			}
			return false;
		}

		// [recovered]
		private bool IsShown(LogEntry entry)
		{
			switch (filter)
			{
			case LogFilter.Errors:
				return entry.IsError;
			case LogFilter.Warnings:
				return entry.IsWarning;
			case LogFilter.Messages:
				if (!entry.IsError)
				{
					return !entry.IsWarning;
				}
				return false;
			default:
				return true;
			}
		}

		// [recovered] ScrollWith inlined
		private LogRowView GetRow(int index)
		{
			if (index < spawnedRows.Count)
			{
				return spawnedRows[index];
			}
			LogRowView row = AssetsProvider.Instantiate(rowPrefab, rows);
			row.ScrollWith(scrollRect);
			row.OnClicked += Pick;
			spawnedRows.Add(row);
			return row;
		}

		// [recovered] IsShowing inlined
		private void Pick(LogRowView row)
		{
			picked = row.Entry;
			for (int i = 0; i < spawnedRows.Count; i++)
			{
				if (spawnedRows[i].IsShowing)
				{
					if (spawnedRows[i].Entry == picked)
					{
						spawnedRows[i].ShowSelected();
					}
					else
					{
						spawnedRows[i].HideSelected();
					}
				}
			}
			m_OnEntryPicked?.Invoke(picked);
		}
	}
}
