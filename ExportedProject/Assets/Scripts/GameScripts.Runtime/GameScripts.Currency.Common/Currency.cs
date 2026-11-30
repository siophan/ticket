using System;
using System.Runtime.CompilerServices;
using GameScripts.Utilities.Extensions;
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

		// [recovered]
		public bool IsEmpty => Data.Amount == 0;

		// [recovered]
		public CurrencyId Id => Data.Id;

		// [recovered]
		public ulong Amount => Data.Amount;

		public event Action<ulong> OnChanged
		{
			[CompilerGenerated]
			add
			{
				m_OnChanged = (Action<ulong>)Delegate.Combine(m_OnChanged, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnChanged = (Action<ulong>)Delegate.Remove(m_OnChanged, value);
			}
		}

		public event Action<ulong> OnIncrease
		{
			[CompilerGenerated]
			add
			{
				m_OnIncrease = (Action<ulong>)Delegate.Combine(m_OnIncrease, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnIncrease = (Action<ulong>)Delegate.Remove(m_OnIncrease, value);
			}
		}

		public event Action<ulong> OnDecrease
		{
			[CompilerGenerated]
			add
			{
				m_OnDecrease = (Action<ulong>)Delegate.Combine(m_OnDecrease, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnDecrease = (Action<ulong>)Delegate.Remove(m_OnDecrease, value);
			}
		}

		public static event Action<Currency> OnCurrencyChanged
		{
			[CompilerGenerated]
			add
			{
				m_OnCurrencyChanged = (Action<Currency>)Delegate.Combine(m_OnCurrencyChanged, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnCurrencyChanged = (Action<Currency>)Delegate.Remove(m_OnCurrencyChanged, value);
			}
		}

		// [recovered]
		public Currency(CurrencyId id, ulong amount)
		{
			Data = new CurrencyData(id, amount);
			Set(Data.Amount);
		}

		// [recovered]
		public Currency(CurrencyData data)
		{
			Data = data;
			Set(Data.Amount);
		}

		// [recovered]
		public void Add(ulong amount)
		{
			if (amount != 0)
			{
				Data.Amount += amount;
				m_OnChanged?.Invoke(Data.Amount);
				m_OnCurrencyChanged?.Invoke(this);
				m_OnIncrease?.Invoke(amount);
			}
		}

		// [recovered]
		public void Reduce(ulong amount)
		{
			if (amount != 0)
			{
				if (Data.Amount >= amount)
				{
					Data.Amount -= amount;
				}
				else
				{
					Data.Amount = 0uL;
				}
				m_OnChanged?.Invoke(Data.Amount);
				m_OnCurrencyChanged?.Invoke(this);
				m_OnDecrease?.Invoke(amount);
			}
		}

		// [recovered]
		public void Multiply(ulong multiplier, out ulong increase)
		{
			ulong before = Data.Amount;
			Data.Amount = multiplier * before;
			increase = Data.Amount - before;
			m_OnChanged?.Invoke(Data.Amount);
			m_OnCurrencyChanged?.Invoke(this);
			m_OnIncrease?.Invoke(increase);
		}

		// [recovered]
		public void Divide(ulong divider, out ulong decrease)
		{
			ulong before = Data.Amount;
			Data.Amount = before / divider;
			decrease = before - Data.Amount;
			m_OnChanged?.Invoke(Data.Amount);
			m_OnCurrencyChanged?.Invoke(this);
			m_OnDecrease?.Invoke(decrease);
		}

		// [recovered]
		public void Set(ulong amount)
		{
			Data.Amount = amount;
			m_OnChanged?.Invoke(Data.Amount);
			m_OnCurrencyChanged?.Invoke(this);
		}

		// [recovered]
		public void Reset()
		{
			Data.Amount = 0uL;
		}

		// [recovered]
		public static bool operator >(Currency a, Currency b)
		{
			return a.Data.Amount > b.Data.Amount;
		}

		// [recovered]
		public static bool operator <(Currency a, Currency b)
		{
			return a.Data.Amount < b.Data.Amount;
		}

		// [recovered]
		public static bool operator >=(Currency a, Currency b)
		{
			return a.Data.Amount >= b.Data.Amount;
		}

		// [recovered]
		public static bool operator <=(Currency a, Currency b)
		{
			return a.Data.Amount <= b.Data.Amount;
		}

		// [recovered]
		public override string ToString()
		{
			return $"{Data.Id}: {Data.Amount}";
		}

		// [recovered]
		public string ToSingleLineStringWithPlus()
		{
			string text = ToSingleLineString();
			return "+" + text;
		}

		// [recovered]
		public string ToSingleLineString()
		{
			string numberWithAbbreviation = TextExtensions.GetNumberWithAbbreviation(Data.Amount);
			int textSpriteIndex = CurrenciesConfig.GetTextSpriteIndex(Data.Id);
			return $"{numberWithAbbreviation}<sprite={textSpriteIndex}>";
		}
	}
}
