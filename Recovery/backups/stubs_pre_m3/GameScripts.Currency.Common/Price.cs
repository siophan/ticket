using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Currency.Common
{
	[Serializable]
	public class Price
	{
		[field: SerializeField]
		public List<Currency> Currencies { get; private set; }

		public bool IsPayedOut => false;

		public bool IsEmpty => false;

		public static Price One => null;

		public Price()
		{
		}

		public Price(Price sourcePrice)
		{
		}

		public Price(params Currency[] currencies)
		{
		}

		public bool TryGet(CurrencyId currencyId)
		{
			return false;
		}

		public bool TryGet(CurrencyId currencyId, out Currency thisCurrency)
		{
			thisCurrency = null;
			return false;
		}

		public bool Contains(CurrencyId currencyId)
		{
			return false;
		}

		public bool Contains(Currency currency)
		{
			return false;
		}

		public void TryAdd(Currency currency)
		{
		}

		public void TryReduce(Currency currency)
		{
		}

		public void ApplyOperations(PriceOperations operations)
		{
		}

		public void Clear()
		{
		}

		protected bool Equals(Price other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static Price operator +(Price a, Price b)
		{
			return null;
		}

		public static Price operator -(Price a, Price b)
		{
			return null;
		}

		public static Price operator *(Price a, ulong multiplier)
		{
			return null;
		}

		public static Price operator /(Price a, ulong divider)
		{
			return null;
		}

		public static Price operator *(Price a, double multiplier)
		{
			return null;
		}

		public static Price operator *(Price a, int multiplier)
		{
			return null;
		}

		public static bool operator >(Price a, Price b)
		{
			return false;
		}

		public static bool operator <(Price a, Price b)
		{
			return false;
		}

		public static bool operator >=(Price a, Price b)
		{
			return false;
		}

		public static bool operator <=(Price a, Price b)
		{
			return false;
		}

		public static bool operator ==(Price a, Price b)
		{
			return false;
		}

		public static bool operator !=(Price a, Price b)
		{
			return false;
		}

		public static Price Lerp(Price a, Price b, float t)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}

		public Price Normalize()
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
