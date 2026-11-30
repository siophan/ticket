using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace GameScripts.Currency.Common
{
	[Serializable]
	public class Price
	{
		[field: SerializeField]
		public List<Currency> Currencies { get; private set; } = new List<Currency>();

		// [recovered]
		public bool IsPayedOut
		{
			get
			{
				for (int i = 0; i < Currencies.Count; i++)
				{
					if (Currencies[i].Data.Amount != 0)
					{
						return false;
					}
				}
				return true;
			}
		}

		// [recovered]
		public bool IsEmpty
		{
			get
			{
				if (Currencies.Count == 0)
				{
					return true;
				}
				for (int i = 0; i < Currencies.Count; i++)
				{
					if (Currencies[i].Data.Amount != 0)
					{
						return false;
					}
				}
				return true;
			}
		}

		// [recovered]
		public static Price One => new Price(new Currency(CurrencyId.Bills, 1uL));

		// [recovered]
		public Price()
		{
		}

		// [recovered]
		public Price(Price sourcePrice)
		{
			Currencies = new List<Currency>();
			for (int i = 0; i < sourcePrice.Currencies.Count; i++)
			{
				Currency source = sourcePrice.Currencies[i];
				Currencies.Add(new Currency(source.Id, source.Amount));
			}
		}

		// [recovered]
		public Price(params Currency[] currencies)
		{
			Currencies = new List<Currency>();
			for (int i = 0; i < currencies.Length; i++)
			{
				Currencies.Add(new Currency(currencies[i].Id, currencies[i].Amount));
			}
		}

		// [recovered]
		public bool TryGet(CurrencyId currencyId)
		{
			return TryGet(currencyId, out Currency _);
		}

		// [recovered]
		public bool TryGet(CurrencyId currencyId, out Currency thisCurrency)
		{
			for (int i = 0; i < Currencies.Count; i++)
			{
				if (Currencies[i].Id == currencyId)
				{
					thisCurrency = Currencies[i];
					return true;
				}
			}
			thisCurrency = null;
			return false;
		}

		// [recovered]
		public bool Contains(CurrencyId currencyId)
		{
			for (int i = 0; i < Currencies.Count; i++)
			{
				if (Currencies[i].Id == currencyId)
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		public bool Contains(Currency currency)
		{
			for (int i = 0; i < Currencies.Count; i++)
			{
				if (Currencies[i].Id == currency.Data.Id)
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		public void TryAdd(Currency currency)
		{
			if (!TryGet(currency.Data.Id, out Currency thisCurrency))
			{
				Currencies.Add(new Currency(currency.Data.Id, currency.Data.Amount));
			}
			else
			{
				thisCurrency.Add(currency.Data.Amount);
			}
		}

		// [recovered]
		public void TryReduce(Currency currency)
		{
			if (TryGet(currency.Data.Id, out Currency thisCurrency))
			{
				thisCurrency.Reduce(currency.Data.Amount);
			}
		}

		// [recovered]
		public void ApplyOperations(PriceOperations operations)
		{
			for (int i = 0; i < operations.Operations.Count; i++)
			{
				PriceOperations.PriceOperation operation = operations.Operations[i];
				if (!TryGet(operation.Id, out Currency thisCurrency))
				{
					continue;
				}
				switch (operation.Operation)
				{
				case PriceOperations.PriceOperation.OperationType.Add:
					thisCurrency.Add(operation.Value);
					break;
				case PriceOperations.PriceOperation.OperationType.Subtract:
					thisCurrency.Reduce(operation.Value);
					break;
				case PriceOperations.PriceOperation.OperationType.Multiply:
					thisCurrency.Multiply(operation.Value, out ulong _);
					break;
				case PriceOperations.PriceOperation.OperationType.Divide:
					thisCurrency.Divide(operation.Value, out ulong _);
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		// [recovered]
		public void Clear()
		{
			Currencies.Clear();
		}

		// [recovered:inferred] unresolved call, standard Rider-generated equality on Currencies
		protected bool Equals(Price other)
		{
			return object.Equals(Currencies, other.Currencies);
		}

		// [recovered]
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if ((object)this == obj)
			{
				return true;
			}
			if (obj.GetType() != GetType())
			{
				return false;
			}
			return Equals((Price)obj);
		}

		// [recovered]
		public override int GetHashCode()
		{
			if (Currencies == null)
			{
				return 0;
			}
			return Currencies.GetHashCode();
		}

		// [recovered]
		public static Price operator +(Price a, Price b)
		{
			Price price = new Price(a);
			for (int i = 0; i < b.Currencies.Count; i++)
			{
				Currency currency = b.Currencies[i];
				price.TryAdd(new Currency(currency.Id, currency.Amount));
			}
			return price;
		}

		// [recovered]
		public static Price operator -(Price a, Price b)
		{
			Price price = new Price(a);
			for (int i = 0; i < b.Currencies.Count; i++)
			{
				Currency currency = new Currency(b.Currencies[i].Id, b.Currencies[i].Amount);
				if (price.TryGet(currency.Data.Id, out Currency thisCurrency))
				{
					thisCurrency.Reduce(currency.Data.Amount);
				}
			}
			return price;
		}

		// [recovered]
		public static Price operator *(Price a, ulong multiplier)
		{
			Price price = new Price();
			for (int i = 0; i < a.Currencies.Count; i++)
			{
				Currency currency = a.Currencies[i];
				price.Currencies.Add(new Currency(currency.Id, currency.Data.Amount * multiplier));
			}
			return price;
		}

		// [recovered]
		public static Price operator /(Price a, ulong divider)
		{
			Price price = new Price();
			for (int i = 0; i < a.Currencies.Count; i++)
			{
				Currency currency = a.Currencies[i];
				price.Currencies.Add(new Currency(currency.Id, currency.Data.Amount / divider));
			}
			return price;
		}

		// [recovered]
		public static Price operator *(Price a, double multiplier)
		{
			Price price = new Price();
			for (int i = 0; i < a.Currencies.Count; i++)
			{
				Currency currency = a.Currencies[i];
				price.Currencies.Add(new Currency(currency.Id, (ulong)((double)currency.Data.Amount * multiplier)));
			}
			return price;
		}

		// [recovered]
		public static Price operator *(Price a, int multiplier)
		{
			return a * (ulong)multiplier;
		}

		private static ulong AmountOf(Price price, CurrencyId id)
		{
			price.TryGet(id, out Currency thisCurrency);
			return (thisCurrency != null) ? thisCurrency.Data.Amount : 0uL;
		}

		// [recovered]
		public static bool operator >(Price a, Price b)
		{
			bool result = false;
			for (int i = 0; i < b.Currencies.Count; i++)
			{
				Currency currency = b.Currencies[i];
				if (AmountOf(a, currency.Id) > currency.Data.Amount)
				{
					result = true;
					continue;
				}
				return false;
			}
			return result;
		}

		// [recovered]
		public static bool operator <(Price a, Price b)
		{
			bool result = false;
			for (int i = 0; i < b.Currencies.Count; i++)
			{
				Currency currency = b.Currencies[i];
				if (AmountOf(a, currency.Id) < currency.Data.Amount)
				{
					result = true;
					continue;
				}
				return false;
			}
			return result;
		}

		// [recovered]
		public static bool operator >=(Price a, Price b)
		{
			for (int i = 0; i < b.Currencies.Count; i++)
			{
				Currency currency = b.Currencies[i];
				if (AmountOf(a, currency.Id) < currency.Data.Amount)
				{
					return false;
				}
			}
			return true;
		}

		// [recovered]
		public static bool operator <=(Price a, Price b)
		{
			for (int i = 0; i < b.Currencies.Count; i++)
			{
				Currency currency = b.Currencies[i];
				if (AmountOf(a, currency.Id) > currency.Data.Amount)
				{
					return false;
				}
			}
			return true;
		}

		// [recovered]
		public static bool operator ==(Price a, Price b)
		{
			if ((object)a == b)
			{
				return true;
			}
			if ((object)a == null || (object)b == null)
			{
				return false;
			}
			if (a.Currencies.Count != b.Currencies.Count)
			{
				return false;
			}
			for (int i = 0; i < a.Currencies.Count; i++)
			{
				Currency currency = a.Currencies[i];
				if (!b.TryGet(currency.Id, out Currency thisCurrency) || currency.Data.Amount != thisCurrency.Data.Amount)
				{
					return false;
				}
			}
			return true;
		}

		// [recovered]
		public static bool operator !=(Price a, Price b)
		{
			return !(a == b);
		}

		// [recovered:inferred] interpolation call unresolved (@1804E3920); lerp in double then rounded
		public static Price Lerp(Price a, Price b, float t)
		{
			float clamped = Mathf.Clamp01(t);
			Price price = new Price();
			HashSet<CurrencyId> ids = new HashSet<CurrencyId>();
			for (int i = 0; i < a.Currencies.Count; i++)
			{
				ids.Add(a.Currencies[i].Id);
			}
			for (int j = 0; j < b.Currencies.Count; j++)
			{
				ids.Add(b.Currencies[j].Id);
			}
			foreach (CurrencyId id in ids)
			{
				ulong from = 0uL;
				for (int k = 0; k < a.Currencies.Count; k++)
				{
					if (a.Currencies[k].Id == id)
					{
						from = a.Currencies[k].Data.Amount;
						break;
					}
				}
				ulong to = b.TryGet(id, out Currency thisCurrency) ? thisCurrency.Data.Amount : 0uL;
				double value = (double)from + ((double)to - (double)from) * (double)Mathf.Clamp01(clamped);
				ulong amount = (ulong)Math.Round(value);
				price.Currencies.Add(new Currency(id, amount));
			}
			return price;
		}

		// [recovered]
		public override string ToString()
		{
			string text = string.Empty;
			for (int i = 0; i < Currencies.Count; i++)
			{
				text += $"{Currencies[i]}";
				if (i < Currencies.Count - 1)
				{
					text += ", ";
				}
			}
			return text;
		}

		// [recovered]
		public Price Normalize()
		{
			Price price = new Price();
			for (int i = 0; i < Currencies.Count; i++)
			{
				price.TryAdd(new Currency(Currencies[i].Id, 1uL));
			}
			return price;
		}

		// [recovered]
		public string ToSingleLineStringWithPlus()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < Currencies.Count; i++)
			{
				stringBuilder.Append("+" + Currencies[i].ToSingleLineString());
				if (i < Currencies.Count - 1)
				{
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}

		// [recovered]
		public string ToSingleLineString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < Currencies.Count; i++)
			{
				stringBuilder.Append(Currencies[i].ToSingleLineString());
				if (i < Currencies.Count - 1)
				{
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}
	}
}
