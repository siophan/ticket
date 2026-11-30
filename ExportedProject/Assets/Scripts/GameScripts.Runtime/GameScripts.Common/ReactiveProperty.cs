using System;
using UnityEngine;

namespace GameScripts.Common
{
	[Serializable]
	public class ReactiveProperty<T>
	{
		[SerializeField]
		protected T value;

		public T Value
		{
			get
			{
				return value;
			}
			// [recovered] no equality check: always notifies
			set
			{
				this.value = value;
				this.OnValueChanged?.Invoke(value);
				this.OnChanged?.Invoke();
			}
		}

		public event Action<T> OnValueChanged;

		public event Action OnChanged;

		// [recovered]
		public ReactiveProperty()
		{
			value = default;
		}

		// [recovered]
		public ReactiveProperty(T value)
		{
			this.value = value;
		}

		// [recovered]
		public void SetSilent(T value)
		{
			this.value = value;
		}
	}
}
