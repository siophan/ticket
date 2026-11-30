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
			add
			{
				m_OnReached = (Action)Delegate.Combine(m_OnReached, value);
			}
			remove
			{
				m_OnReached = (Action)Delegate.Remove(m_OnReached, value);
			}
		}

		public event Action OnAway
		{
			add
			{
				m_OnAway = (Action)Delegate.Combine(m_OnAway, value);
			}
			remove
			{
				m_OnAway = (Action)Delegate.Remove(m_OnAway, value);
			}
		}

		// [recovered]
		public DistanceWatcher(UnityEngine.Transform from, UnityEngine.Transform to, float minDistance)
		{
			m_From = from;
			m_To = to;
			m_MinDistance = minDistance;
		}

		// [recovered]
		public void Update()
		{
			float distance = Vector3.Distance(m_From.position, m_To.position);
			if (m_IsReached)
			{
				if (distance > m_MinDistance)
				{
					m_IsReached = false;
					m_OnAway?.Invoke();
				}
			}
			else if (distance <= m_MinDistance)
			{
				m_IsReached = true;
				m_OnReached?.Invoke();
			}
		}

		// [recovered]
		private void onAway()
		{
			m_OnAway?.Invoke();
		}

		// [recovered]
		private void onReached()
		{
			m_OnReached?.Invoke();
		}

		// [recovered]
		public override string ToString()
		{
			return string.Format("IsReached = {0}, CurrentDist = {1}, MinDistance = {2}, From = {3}, To = {4}", m_IsReached, Vector3.Distance(m_From.position, m_To.position), m_MinDistance, m_From, m_To);
		}
	}
}
