using System;
using System.Runtime.CompilerServices;
using System.Threading;
using DG.Tweening;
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

		// [recovered] ctor initializer
		[SerializeField]
		private Color labelColor = new Color(0.91f, 0.85f, 0.74f, 1f);

		// [recovered] ctor initializer
		[SerializeField]
		private Color selectedLabelColor = new Color(1f, 0.94f, 0.84f, 1f);

		// [recovered] ctor initializer
		[SerializeField]
		[Unit(Units.Second)]
		private float transitionDuration = 0.12f;

		[CompilerGenerated]
		private Action<SettingsTab> m_OnClicked;

		public bool IsSelected { get; private set; }

		// [recovered]
		public GameObject Button => button.gameObject;

		public event Action<SettingsTab> OnClicked
		{
			[CompilerGenerated]
			add
			{
				Action<SettingsTab> action = m_OnClicked;
				Action<SettingsTab> action2;
				do
				{
					action2 = action;
					Action<SettingsTab> value2 = (Action<SettingsTab>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref m_OnClicked, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<SettingsTab> action = m_OnClicked;
				Action<SettingsTab> action2;
				do
				{
					action2 = action;
					Action<SettingsTab> value2 = (Action<SettingsTab>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref m_OnClicked, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		// [recovered]
		private void OnEnable()
		{
			button.OnClickUp += RaiseClicked;
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= RaiseClicked;
		}

		// [recovered]
		public void Press()
		{
			button.Press();
		}

		// [recovered]
		public void ShowSelected()
		{
			IsSelected = true;
			TweenLook(1f, selectedLabelColor);
		}

		// [recovered]
		public void HideSelected()
		{
			IsSelected = false;
			TweenLook(0f, labelColor);
		}

		// [recovered]
		private void RaiseClicked()
		{
			m_OnClicked?.Invoke(this);
		}

		// [recovered]
		private void TweenLook(float selectedLookAlpha, Color color)
		{
			gameObject.SetActive(true);
			selectedLook.DOKill();
			label.DOKill();
			selectedLook.DOFade(selectedLookAlpha, transitionDuration).SetUpdate(true).SetLink(gameObject);
			label.DOColor(color, transitionDuration).SetUpdate(true).SetLink(gameObject);
		}
	}
}
