using System;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Services.UpdateProvider
{
	public class UpdateProvider : MonoBehaviour, IUpdateProvider, IService, IInjectable
	{
		[CompilerGenerated]
		private Action m_OnUpdate;

		[CompilerGenerated]
		private Action m_OnAppFocusLost;

		[CompilerGenerated]
		private Action m_OnAppFocusEnter;

		public event Action OnUpdate
		{
			[CompilerGenerated]
			add
			{
				m_OnUpdate = (Action)Delegate.Combine(m_OnUpdate, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnUpdate = (Action)Delegate.Remove(m_OnUpdate, value);
			}
		}

		public event Action OnAppFocusLost
		{
			[CompilerGenerated]
			add
			{
				m_OnAppFocusLost = (Action)Delegate.Combine(m_OnAppFocusLost, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnAppFocusLost = (Action)Delegate.Remove(m_OnAppFocusLost, value);
			}
		}

		public event Action OnAppFocusEnter
		{
			[CompilerGenerated]
			add
			{
				m_OnAppFocusEnter = (Action)Delegate.Combine(m_OnAppFocusEnter, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnAppFocusEnter = (Action)Delegate.Remove(m_OnAppFocusEnter, value);
			}
		}

		// [recovered]
		private void Update()
		{
			m_OnUpdate?.Invoke();
		}

		// [recovered] quitting is reported as a focus loss.
		private void OnApplicationQuit()
		{
			m_OnAppFocusLost?.Invoke();
		}

		// [recovered]
		private void OnApplicationFocus(bool hasFocus)
		{
			if (hasFocus)
			{
				m_OnAppFocusEnter?.Invoke();
			}
			else
			{
				m_OnAppFocusLost?.Invoke();
			}
		}
	}
}
