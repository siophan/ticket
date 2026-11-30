using System.Text.RegularExpressions;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class StringExtensions
	{
		// [recovered]
		public static bool HasPlaceholder(this string s)
		{
			return Regex.IsMatch(s, "{\\d+}");
		}

		// [recovered]
		public static string AddLogColor(this string input, Color color = default(Color))
		{
			if (color == default(Color))
			{
				color = Color.gray;
			}
			return "<color=" + color.ToHex() + ">" + input + "</color>";
		}
	}
}
