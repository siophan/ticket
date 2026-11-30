using System;
using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;

namespace GameScripts.Currency.Common;

public class CurrenciesConfig : ConfigsContainerDictionary<CurrencyConfig, CurrencyId>
{
	public static int GetTextSpriteIndex(CurrencyId currencyId)
	{
		//IL_002b: Expected Obj, but got I4
		bool flag = currencyId == CurrencyId.Bills;
		if (!flag)
		{
			object obj = currencyId - 1;
			if (!flag)
			{
				if ((nint)obj == 1)
				{
					return 2;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_value_box\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				object actualValue = default;
				ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException("currencyId", actualValue, null);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				throw ex;
			}
			return 1;
		}
		return 0;
	}

	public CurrenciesConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804DBFB0");
	}
}
