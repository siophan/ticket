using System;
using System.Runtime.CompilerServices;
using System.Globalization;
using DG.Tweening;
using GameScripts.BugReports;
using GameScripts.UI.Windows.DebugMenu.Common;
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
		private Color errorColor = new Color(0.91f, 0.33f, 0.31f, 1f);

		[SerializeField]
		private Color warningColor = new Color(0.94f, 0.71f, 0.16f, 1f);

		[SerializeField]
		private Color messageColor = new Color(0.45f, 0.49f, 0.56f, 1f);

		[SerializeField]
		private string timeFormat = "HH:mm:ss";

		[SerializeField]
		private string repeatsFormat = "\u00d7{0}";

		[SerializeField]
		[Unit(Units.Second)]
		private float selectionFadeDuration = 0.1f;

		[CompilerGenerated]
		private Action<LogRowView> m_OnClicked;

		public LogEntry Entry { get; private set; }

		// [recovered]
		public bool IsShowing => base.gameObject.activeSelf;

		public event Action<LogRowView> OnClicked
		{
			[CompilerGenerated]
			add
			{
				m_OnClicked = (Action<LogRowView>)Delegate.Combine(m_OnClicked, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnClicked = (Action<LogRowView>)Delegate.Remove(m_OnClicked, value);
			}
		}

		// [recovered]
		private void OnEnable()
		{
			button.OnClickUp += RaiseClicked;
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= RaiseClicked;
		}

		// [recovered] GetFirstLine and GetWithAlpha inlined
		public void Show(LogEntry entry, bool isSelected)
		{
			Entry = entry;
			kindMarker.color = (entry.IsError ? errorColor : (entry.IsWarning ? warningColor : messageColor));
			time.text = entry.Time.ToString(timeFormat, CultureInfo.InvariantCulture);
			message.text = FontSafeText.Make(GetFirstLine(entry.Message), message.font);
			repeats.text = ((entry.RepeatCount > 1) ? string.Format(repeatsFormat, entry.RepeatCount) : string.Empty);
			selectedLook.DOKill();
			selectedLook.color = GetWithAlpha(selectedLook.color, isSelected ? 1f : 0f);
			base.gameObject.SetActive(true);
		}

		// [recovered]
		public void ScrollWith(ScrollRect scrollRect)
		{
			button.parentScrollRect = scrollRect;
		}

		// [recovered] FadeSelectedLook(1) inlined
		public void ShowSelected()
		{
			FadeSelectedLook(1f);
		}

		// [recovered] FadeSelectedLook(0) inlined
		public void HideSelected()
		{
			FadeSelectedLook(0f);
		}

		// [recovered]
		public void Hide()
		{
			Entry = null;
			base.gameObject.SetActive(false);
		}

		// [recovered] 180A6A7A0/180A6A340 = SetUpdate(true) / SetLink(gameObject)
		private void FadeSelectedLook(float alpha)
		{
			selectedLook.DOKill();
			selectedLook.DOFade(alpha, selectionFadeDuration).SetUpdate(true).SetLink(base.gameObject);
		}

		// [recovered]
		private void RaiseClicked()
		{
			m_OnClicked?.Invoke(this);
		}

		// [recovered]
		private static string GetFirstLine(string text)
		{
			int index = text.IndexOf('\n');
			if (index < 0)
			{
				return text;
			}
			return text.Substring(0, index);
		}

		// [recovered]
		private static Color GetWithAlpha(Color color, float alpha)
		{
			color.a = alpha;
			return color;
		}
	}
}
