using System;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	public class VerticalLayoutGroupHandler : VerticalLayoutGroup
	{
		public event Action OnReady; // [recovered]

		public override void SetLayoutVertical() // [recovered]
		{
			base.SetLayoutVertical();
			OnReady?.Invoke();
		}
	}
}
