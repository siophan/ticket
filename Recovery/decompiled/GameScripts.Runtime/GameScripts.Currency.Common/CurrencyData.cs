using System;

namespace GameScripts.Currency.Common;

[Serializable]
public class CurrencyData
{
	public CurrencyId Id
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public ulong Amount
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public CurrencyData(CurrencyId id, ulong amount)
	{
		Id__BackingField = id;
		Amount__BackingField = amount;
	}
}
