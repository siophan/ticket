using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GameScripts.Utilities.Common
{
	public class DistanceWatcher
	{
		private readonly UnityEngine.Transform m_From;

		private readonly UnityEngine.Transform m_To;

		private readonly float m_MinDistance;

		private bool m_IsReached;

		[CompilerGenerated]
		private Action m_OnReached;

		[CompilerGenerated]
		private Action m_OnAway;

		public event Action OnReached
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

		public event Action OnAway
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

		public DistanceWatcher(UnityEngine.Transform from, UnityEngine.Transform to, float minDistance)
		{
		}

		public void Update()
		{
		}

		private void onAway()
		{
		}

		private void onReached()
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
