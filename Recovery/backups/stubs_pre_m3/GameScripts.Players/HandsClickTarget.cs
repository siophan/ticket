using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GameScripts.Players
{
	public class HandsClickTarget : MonoBehaviour
	{
		[SerializeField]
		private HandsClick click;

		[CompilerGenerated]
		private Action m_OnPressed;

		public HandsClick Click => HandsClick.None;

		public bool IsClickable { get; private set; }

		public event Action OnPressed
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

		public void EnableClicking()
		{
		}

		public void DisableClicking()
		{
		}

		public void Press()
		{
		}
	}
}
