using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Settings
{
	public class KeyBindingSlot : MonoBehaviour, IInjectable, IResettableSetting
	{
		[SerializeField]
		private BaseButton button;

		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private Image icon;

		[SerializeField]
		private InputActionReference action;

		[SerializeField]
		private ControlScheme scheme;

		[SerializeField]
		private string compositePart;

		[SerializeField]
		private int slot;

		[SerializeField]
		private LocalizedString unboundText;

		[SerializeField]
		private LocalizedString waitingText;

		[SerializeField]
		private Color boundColor;

		[SerializeField]
		private Color unboundColor;

		[SerializeField]
		private Color waitingColor;

		private IInputService inputService;

		private InputGlyphsConfig glyphs;

		private bool isWaiting;

		private bool IsPadSlot => false;

		[Inject]
		private void Construct(IInputService inputService, IConfigsProvider configsProvider)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void ResetToDefault()
		{
		}

		private void WaitForKey()
		{
		}

		private void StopWaiting()
		{
		}

		private void ShowBindingInPadStyle(ControlScheme currentScheme)
		{
		}

		private void ShowBindingInLanguage(Locale language)
		{
		}

		private void ShowBinding()
		{
		}

		private void ShowLabel(string text, Color color)
		{
		}

		private void ShowIcon(Sprite sprite)
		{
		}
	}
}
