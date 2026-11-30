using GameScripts.AttractAttentionAnimations;
using GameScripts.UI.Common;
using TMPro;
using UnityEngine;

namespace GameScripts.Tickets
{
	public class TicketStackCounterView : UIPanel
	{
		[SerializeField]
		private TMP_Text countText;

		[SerializeField]
		private AttractAnimation pulse;

		[SerializeField]
		private string format;

		[SerializeField]
		private string waitingFormat;

		public void Show(int count, int capacity, int waiting)
		{
		}

		public void HideNow()
		{
		}

		public void Pulse()
		{
		}
	}
}
