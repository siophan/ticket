using GameScripts.AttractAttentionAnimations;
using TMPro;
using UnityEngine;

namespace GameScripts.TicketScanners.Display
{
	public class TicketScannerQueueView : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text fillText;

		[SerializeField]
		private AttractAnimation pulse;

		[SerializeField]
		private string format = "{0}/{1}"; // [recovered]

		// default was a static Color constant (not visible in Cpp2IL); serialized value overrides it.
		[SerializeField]
		private Color fullColor;

		private Color? roomColor;

		// [recovered] the text's original color is kept as the "room left" color.
		public void Fill(int taken, int capacity)
		{
			if (!roomColor.HasValue)
			{
				roomColor = fillText.color;
			}
			fillText.text = string.Format(format, taken, capacity);
			fillText.color = taken >= capacity ? fullColor : roomColor.Value;
		}

		// [recovered]
		public void Pulse()
		{
			pulse.StartAnimation();
		}
	}
}
