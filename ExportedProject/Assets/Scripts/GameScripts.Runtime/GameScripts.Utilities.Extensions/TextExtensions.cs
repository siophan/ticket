using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.Utilities.Extensions
{
	public static class TextExtensions
	{
		private static readonly string[] BigNumberSuffixes = new string[7] { "", "K", "M", "B", "T", "P", "E" };

		// [recovered]
		private static IFormatProvider Language
		{
			get
			{
				Locale selectedLocale = LocalizationSettings.SelectedLocale;
				if (selectedLocale != null)
				{
					return selectedLocale.Formatter;
				}
				return CultureInfo.InvariantCulture;
			}
		}

		// [recovered]
		public static string GetNumberWithAbbreviation(float value)
		{
			if (value < 10000f)
			{
				return value.ToString("0");
			}
			int index = 0;
			while (value >= 1000f && index < BigNumberSuffixes.Length - 1)
			{
				value /= 1000f;
				index++;
			}
			if (value % 1f == 0f)
			{
				return string.Format("{0}{1}", (int)value, BigNumberSuffixes[index]);
			}
			return string.Format("{0:0.#}{1}", value, BigNumberSuffixes[index]);
		}

		// [recovered]
		public static string GetNumberWithAbbreviation(ulong value)
		{
			return GetNumberWithAbbreviation(value, 10000uL);
		}

		// [recovered]
		public static string GetNumberWithAbbreviation(ulong value, ulong abbreviateFrom)
		{
			double number = value;
			if (value < abbreviateFrom)
			{
				return value.ToString("0", Language);
			}
			int index = 0;
			while (number >= 1000.0 && index < BigNumberSuffixes.Length - 1)
			{
				number /= 1000.0;
				index++;
			}
			return number.ToString("0.#", Language) + BigNumberSuffixes[index];
		}

		// [recovered]
		public static string RoundToOneDigit(float value)
		{
			if (value % 1f == 0f)
			{
				return ((int)value).ToString();
			}
			return value.ToString("F1");
		}

		// [recovered] replaces every <color...> tag that is not already a #hex tag
		public static string ReplaceColorTagsWithColor(this string text, Color color)
		{
			string replacement = "<color=#" + ColorUtility.ToHtmlStringRGB(color) + ">";
			return Regex.Replace(text, "<color(?!#)[^>]*?>", replacement);
		}

		// [recovered]
		public static string RemoveWhitespace(this string input)
		{
			string result = string.Empty;
			for (int i = 0; i < input.Length; i++)
			{
				if (!char.IsWhiteSpace(input[i]))
				{
					result += input[i].ToString();
				}
			}
			return result;
		}

		// [recovered]
		public static string ToSnakeCase(this string input)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < input.Length; i++)
			{
				char c = input[i];
				if (char.IsUpper(c))
				{
					if (i > 0)
					{
						stringBuilder.Append('_');
					}
					c = char.ToLower(c);
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}
	}
}
