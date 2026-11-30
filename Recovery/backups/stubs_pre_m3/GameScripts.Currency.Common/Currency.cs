using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GameScripts.Currency.Common
{
	[Serializable]
	public class Currency
	{
		[CompilerGenerated]
		private Action<ulong> m_OnChanged;

		[CompilerGenerated]
		private Action<ulong> m_OnIncrease;

		[CompilerGenerated]
		private Action<ulong> m_OnDecrease;

		[CompilerGenerated]
		private static Action<Currency> m_OnCurrencyChanged;

		[field: SerializeField]
		public CurrencyData Data { get; private set; }

		public bool IsEmpty => false;

		public CurrencyId Id => CurrencyId.Bills;

		public ulong Amount => 0uL;

		public event Action<ulong> OnChanged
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

		public event Action<ulong> OnIncrease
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

		public event Action<ulong> OnDecrease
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

		public static event Action<Currency> OnCurrencyChanged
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

		public Currency(CurrencyId id, ulong amount)
		{
		}

		public Currency(CurrencyData data)
		{
		}

		public void Add(ulong amount)
		{
		}

		public void Reduce(ulong amount)
		{
		}

		public void Multiply(ulong multiplier, out ulong increase)
		{
			increase = default;
		}

		public void Divide(ulong divider, out ulong decrease)
		{
			decrease = default;
		}

		public void Set(ulong amount)
		{
		}

		public void Reset()
		{
		}

		public static bool operator >(Currency a, Currency b)
		{
			return false;
		}

		public static bool operator <(Currency a, Currency b)
		{
			return false;
		}

		public static bool operator >=(Currency a, Currency b)
		{
			return false;
		}

		public static bool operator <=(Currency a, Currency b)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}

		public string ToSingleLineStringWithPlus()
		{
			return null;
		}

		public string ToSingleLineString()
		{
			return null;
		}
	}
}
