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
		private string format;

		[SerializeField]
		private Color fullColor;

		private Color? roomColor;

		public void Fill(int taken, int capacity)
		{
		}

		public void Pulse()
		{
		}
	}
}
