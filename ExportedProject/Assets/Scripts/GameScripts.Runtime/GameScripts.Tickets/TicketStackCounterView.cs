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
		private string format = "{0}/{1}";

		[SerializeField]
		private string waitingFormat = " +{0}";

		// [recovered]
		public void Show(int count, int capacity, int waiting)
		{
			string text = string.Format(format, count, capacity);
			if (waiting > 0)
			{
				text += string.Format(waitingFormat, waiting);
			}
			countText.text = text;
			ShowRoot();
		}

		// [recovered]
		public void HideNow()
		{
			HideRootNow();
		}

		// [recovered:inferred] single virtual call on AttractAnimation, read as StartAnimation()
		public void Pulse()
		{
			pulse.StartAnimation();
		}
	}
}
