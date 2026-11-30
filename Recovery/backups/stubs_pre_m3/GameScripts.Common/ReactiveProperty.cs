using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GameScripts.Common
{
	[Serializable]
	public class ReactiveProperty<T>
	{
		[SerializeField]
		protected T value;

		[CompilerGenerated]
		private Action<T> m_OnValueChanged;

		[CompilerGenerated]
		private Action m_OnChanged;

		public T Value
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public event Action<T> OnValueChanged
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

		public event Action OnChanged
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

		public ReactiveProperty()
		{
		}

		public ReactiveProperty(T value)
		{
		}

		public void SetSilent(T value)
		{
		}
	}
}
