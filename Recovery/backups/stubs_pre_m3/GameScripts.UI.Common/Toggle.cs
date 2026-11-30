using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	public class Toggle : CubequadButton
	{
		[Header("Settings")]
		[SerializeField]
		private Image fill;

		[SerializeField]
		private RectTransform handle;

		[SerializeField]
		private TMP_Text handleText;

		private float handleOffPosition;

		public bool IsOn { get; private set; }

		protected override void OnInitialize()
		{
		}

		public void ToggleOpposite()
		{
		}

		public void ToggleOff()
		{
		}

		public void ToggleOn()
		{
		}

		public void ToggleOffNow()
		{
		}

		public void ToggleOnNow()
		{
		}
	}
}
