using System.Text;
using TMPro;
using UnityEngine;

namespace GameScripts.Vaults
{
	public class NumeralPlate : MonoBehaviour
	{
		// [recovered]
		private static readonly (int value, string numeral)[] RomanNumerals = new (int, string)[13]
		{
			(1000, "M"),
			(900, "CM"),
			(500, "D"),
			(400, "CD"),
			(100, "C"),
			(90, "XC"),
			(50, "L"),
			(40, "XL"),
			(10, "X"),
			(9, "IX"),
			(5, "V"),
			(4, "IV"),
			(1, "I")
		};

		[SerializeField]
		private TMP_Text label;

		// [recovered] ToRomanNumeral inlined in the build
		public void Engrave(int number)
		{
			label.text = ToRomanNumeral(number);
		}

		// [recovered]
		private static string ToRomanNumeral(int number)
		{
			StringBuilder sb = new StringBuilder();
			for (int i = 0; i < RomanNumerals.Length; i++)
			{
				while (number >= RomanNumerals[i].value)
				{
					sb.Append(RomanNumerals[i].numeral);
					number -= RomanNumerals[i].value;
				}
			}
			return sb.ToString();
		}
	}
}
