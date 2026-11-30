using System;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Currency.Common;

[Serializable]
public class CurrencyConfig : IConfig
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

	public ulong InitialAmount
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

	public Sprite Icon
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

	public bool VisibleInViews
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = true;
}
