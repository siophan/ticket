using System;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	public class HorizontalLayoutGroupHandler : HorizontalLayoutGroup
	{
		public event Action OnReady; // [recovered]

		public override void SetLayoutHorizontal() // [recovered]
		{
			base.SetLayoutHorizontal();
			OnReady?.Invoke();
		}
	}
}
