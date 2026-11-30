using System;
using System.Runtime.CompilerServices;
using GameScripts.BugReports;
using GameScripts.UI.Buttons;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.DebugMenu.Report
{
	public class LogRowView : MonoBehaviour
	{
		[SerializeField]
		private BaseButton button;

		[SerializeField]
		private Graphic kindMarker;

		[SerializeField]
		private Graphic selectedLook;

		[SerializeField]
		private TMP_Text time;

		[SerializeField]
		private TMP_Text message;

		[SerializeField]
		private TMP_Text repeats;

		[SerializeField]
		private Color errorColor;

		[SerializeField]
		private Color warningColor;

		[SerializeField]
		private Color messageColor;

		[SerializeField]
		private string timeFormat;

		[SerializeField]
		private string repeatsFormat;

		[SerializeField]
		[Unit(Units.Second)]
		private float selectionFadeDuration;

		[CompilerGenerated]
		private Action<LogRowView> m_OnClicked;

		public LogEntry Entry { get; private set; }

		public bool IsShowing => false;

		public event Action<LogRowView> OnClicked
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

		public void Show(LogEntry entry, bool isSelected)
		{
		}

		public void ScrollWith(ScrollRect scrollRect)
		{
		}

		public void ShowSelected()
		{
		}

		public void HideSelected()
		{
		}

		public void Hide()
		{
		}

		private void FadeSelectedLook(float alpha)
		{
		}

		private void RaiseClicked()
		{
		}

		private static string GetFirstLine(string text)
		{
			return null;
		}

		private static Color GetWithAlpha(Color color, float alpha)
		{
			return default;
		}
	}
}
