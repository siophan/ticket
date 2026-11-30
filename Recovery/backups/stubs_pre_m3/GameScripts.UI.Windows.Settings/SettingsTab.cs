using System;
using System.Runtime.CompilerServices;
using GameScripts.UI.Buttons;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingsTab : MonoBehaviour
	{
		[SerializeField]
		private BaseButton button;

		[SerializeField]
		private CanvasGroup selectedLook;

		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private Color labelColor;

		[SerializeField]
		private Color selectedLabelColor;

		[SerializeField]
		[Unit(Units.Second)]
		private float transitionDuration;

		[CompilerGenerated]
		private Action<SettingsTab> m_OnClicked;

		public bool IsSelected { get; private set; }

		public GameObject Button => null;

		public event Action<SettingsTab> OnClicked
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Press()
		{
		}

		public void ShowSelected()
		{
		}

		public void HideSelected()
		{
		}

		private void RaiseClicked()
		{
		}

		private void TweenLook(float selectedLookAlpha, Color color)
		{
		}
	}
}
