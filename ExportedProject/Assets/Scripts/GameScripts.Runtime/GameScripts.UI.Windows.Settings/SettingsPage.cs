using System;
using System.Runtime.CompilerServices;
using System.Threading;
using GameScripts.UI.Common;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingsPage : UIPanel
	{
		[SerializeField]
		private ScrollRect scrollRect;

		[CompilerGenerated]
		private Action m_OnShown;

		[CompilerGenerated]
		private Action m_OnHidden;

		public event Action OnShown
		{
			[CompilerGenerated]
			add
			{
				Action action = m_OnShown;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref m_OnShown, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = m_OnShown;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref m_OnShown, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public event Action OnHidden
		{
			[CompilerGenerated]
			add
			{
				Action action = m_OnHidden;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref m_OnHidden, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = m_OnHidden;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref m_OnHidden, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		// [recovered]
		public void Show()
		{
			bool wasVisible = IsVisible;
			scrollRect.StopMovement();
			scrollRect.content.anchoredPosition = Vector2.zero;
			ShowRoot();
			if (!wasVisible)
			{
				m_OnShown?.Invoke();
			}
		}

		// [recovered]
		public void Hide()
		{
			bool wasVisible = IsVisible;
			HideRoot();
			if (wasVisible)
			{
				m_OnHidden?.Invoke();
			}
		}

		// [recovered]
		public void ResetToDefaults()
		{
			IResettableSetting[] settings = GetComponentsInChildren<IResettableSetting>(true);
			foreach (IResettableSetting setting in settings)
			{
				setting.ResetToDefault();
			}
		}
	}
}
