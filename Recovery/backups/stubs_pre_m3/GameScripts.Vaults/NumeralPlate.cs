using TMPro;
using UnityEngine;

namespace GameScripts.Vaults
{
	public class NumeralPlate : MonoBehaviour
	{
		private static readonly (int value, string numeral)[] RomanNumerals;

		[SerializeField]
		private TMP_Text label;

		public void Engrave(int number)
		{
		}

		private static string ToRomanNumeral(int number)
		{
			return null;
		}
	}
}
