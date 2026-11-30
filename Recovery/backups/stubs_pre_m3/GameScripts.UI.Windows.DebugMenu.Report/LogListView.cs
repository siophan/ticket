using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.BugReports;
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
		private string countsFormat;

		[SerializeField]
		private int maxRows;

		[SerializeField]
		[Unit(Units.Second)]
		private float refreshInterval;

		private readonly List<LogEntry> entries;

		private readonly List<LogRowView> spawnedRows;

		private LogFilter filter;

		private LogEntry picked;

		private int shownVersion;

		private float nextRefreshTime;

		[CompilerGenerated]
		private Action<LogEntry> m_OnEntryPicked;

		public LogEntry PickedEntry => null;

		public event Action<LogEntry> OnEntryPicked
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void SelectFilter(SettingsTab tab)
		{
		}

		private void ShowFilterTabs()
		{
		}

		private void Refresh()
		{
		}

		private bool TryPickNewestUnseenError()
		{
			return false;
		}

		private bool IsShown(LogEntry entry)
		{
			return false;
		}

		private LogRowView GetRow(int index)
		{
			return null;
		}

		private void Pick(LogRowView row)
		{
		}
	}
}
