using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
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

		// [recovered] ctor initializer
		[SerializeField]
		private ControlScheme scheme = ControlScheme.KeyboardMouse;

		[SerializeField]
		private string compositePart;

		[SerializeField]
		private int slot;

		// [recovered] ctor initializers (texts and colours)
		[SerializeField]
		private LocalizedString unboundText = new LocalizedString();

		[SerializeField]
		private LocalizedString waitingText = new LocalizedString();

		[SerializeField]
		private Color boundColor = new Color(0.96f, 0.9f, 0.82f, 1f);

		[SerializeField]
		private Color unboundColor = new Color(0.58f, 0.46f, 0.41f, 1f);

		[SerializeField]
		private Color waitingColor = new Color(0.91f, 0.77f, 0.55f, 1f);

		private IInputService inputService;

		private InputGlyphsConfig glyphs;

		private bool isWaiting;

		// [recovered]
		private bool IsPadSlot => scheme == ControlScheme.Gamepad;

		// [recovered]
		[Inject]
		private void Construct(IInputService inputService, IConfigsProvider configsProvider)
		{
			this.inputService = inputService;
			glyphs = configsProvider.GetConfig<InputGlyphsConfig>();
		}

		// [recovered]
		private void Start()
		{
			ShowBinding();
			inputService.OnBindingsChanged += ShowBinding;
			inputService.OnSchemeChanged += ShowBindingInPadStyle;
			LocalizationSettings.SelectedLocaleChanged += ShowBindingInLanguage;
		}

		// [recovered]
		private void OnDestroy()
		{
			LocalizationSettings.SelectedLocaleChanged -= ShowBindingInLanguage;
			if (inputService != null)
			{
				inputService.OnBindingsChanged -= ShowBinding;
				inputService.OnSchemeChanged -= ShowBindingInPadStyle;
			}
		}

		// [recovered]
		private void OnEnable()
		{
			button.OnClickUp += WaitForKey;
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= WaitForKey;
			if (isWaiting)
			{
				inputService.CancelRebinding();
			}
		}

		// [recovered]
		public void ResetToDefault()
		{
			inputService.ResetBindings(scheme);
		}

		// [recovered]
		private void WaitForKey()
		{
			isWaiting = true;
			ShowLabel(waitingText.GetLocalizedString(), waitingColor);
			inputService.StartRebinding(action.action.id, compositePart, slot, scheme, StopWaiting);
		}

		// [recovered]
		private void StopWaiting()
		{
			isWaiting = false;
			ShowBinding();
		}

		// [recovered]
		private void ShowBindingInPadStyle(ControlScheme currentScheme)
		{
			if (IsPadSlot)
			{
				ShowBinding();
			}
		}

		// [recovered]
		private void ShowBindingInLanguage(Locale language)
		{
			ShowBinding();
		}

		// [recovered]
		private void ShowBinding()
		{
			if (isWaiting)
			{
				return;
			}
			string path = inputService.GetBindingPath(action.action.id, compositePart, slot, scheme);
			if (string.IsNullOrEmpty(path))
			{
				ShowLabel(unboundText.GetLocalizedString(), unboundColor);
				return;
			}
			if (IsPadSlot)
			{
				InputGlyphsConfig.GamepadGlyph gamepadGlyph = glyphs.FindGamepad(path, inputService.CurrentGamepadStyle);
				if (gamepadGlyph != null)
				{
					ShowIcon(gamepadGlyph.Icon);
					return;
				}
			}
			InputGlyphsConfig.InputGlyph inputGlyph = glyphs.Find(path);
			if (inputGlyph != null)
			{
				if (path.StartsWith("<Mouse>"))
				{
					ShowIcon(inputGlyph.Icon);
					return;
				}
				ShowLabel(inputGlyph.ShownLabel, boundColor);
			}
			else
			{
				ShowLabel(InputControlPath.ToHumanReadableString(path, InputControlPath.HumanReadableStringOptions.OmitDevice).ToUpperInvariant(), boundColor);
			}
		}

		// [recovered]
		private void ShowLabel(string text, Color color)
		{
			icon.enabled = false;
			label.text = text;
			label.color = color;
		}

		// [recovered]
		private void ShowIcon(Sprite sprite)
		{
			label.text = string.Empty;
			icon.sprite = sprite;
			icon.enabled = true;
		}
	}
}
