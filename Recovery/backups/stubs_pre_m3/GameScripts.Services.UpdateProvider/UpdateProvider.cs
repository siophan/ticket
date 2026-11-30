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
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnAppFocusLost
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

		public event Action OnAppFocusEnter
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

		private void Update()
		{
		}

		private void OnApplicationQuit()
		{
		}

		private void OnApplicationFocus(bool hasFocus)
		{
		}
	}
}
