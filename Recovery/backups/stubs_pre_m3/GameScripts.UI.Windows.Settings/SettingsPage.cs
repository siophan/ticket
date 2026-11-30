using System;
using System.Runtime.CompilerServices;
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
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnHidden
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

		public void Show()
		{
		}

		public void Hide()
		{
		}

		public void ResetToDefaults()
		{
		}
	}
}
