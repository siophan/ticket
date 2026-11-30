using System;
using UnityEngine;

namespace GameScripts.Players
{
	public class HandsClickTarget : MonoBehaviour
	{
		[SerializeField]
		private HandsClick click = HandsClick.PutOn; // [recovered] .ctor initializer

		private Action m_OnPressed;

		public HandsClick Click => click; // [recovered]

		public bool IsClickable { get; private set; }

		// [recovered]
		public event Action OnPressed
		{
			add { m_OnPressed += value; }
			remove { m_OnPressed -= value; }
		}

		// [recovered]
		public void EnableClicking()
		{
			IsClickable = true;
		}

		// [recovered]
		public void DisableClicking()
		{
			IsClickable = false;
		}

		// [recovered]
		public void Press()
		{
			if (IsClickable)
			{
				m_OnPressed?.Invoke();
			}
		}
	}
}
