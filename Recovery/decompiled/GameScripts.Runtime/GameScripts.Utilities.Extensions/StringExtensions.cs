using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class StringExtensions
{
	public static bool HasPlaceholder(string s)
	{
		return Regex.IsMatch(s, "{\\d+}");
	}

	public unsafe static string AddLogColor(string input, Color color = default(Color))
	{
		//IL_001c: Expected native int or pointer, but got VT
		//IL_0069: Expected VT, but got Ref
		object obj2 = default;
		object obj = obj2 * obj2;
		float num = color.r * color.r;
		object obj3 = obj2 * obj2;
		float num2 = num + (float)obj;
		object obj4 = obj2 * obj2;
		float num3 = num2 + (float)obj3;
		float num4 = num3 + (float)obj4;
		if (9.9999994E-11f > num4)
		{
			Color gray = Color.gray;
			((Color*)(nint)color)->r = gray.r;
		}
		string[] array = new string[5];
		if (array.Length > 0)
		{
			array[0] = "<color=";
			object obj5 = default;
			string text = ColorExtensions.ToHex((Color)(&obj5));
			if (array.Length > 1)
			{
				array[1] = text;
				if (array.Length > 2)
				{
					array[2] = ">";
					if (array.Length > 3)
					{
						array[3] = input;
						if (array.Length > 4)
						{
							array[4] = "</color>";
							return string.Concat(array);
						}
					}
				}
			}
		}
		return (string)(object)new IndexOutOfRangeException();
	}
}
