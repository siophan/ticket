using System;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	public class InteractionPromptView : UIPanel, IInjectable
	{
		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private GameObject plate;

		[SerializeField]
		private GameObject icon;

		[SerializeField]
		private GameObject refusalPlate;

		[SerializeField]
		private GameObject refusalIcon;

		[SerializeField]
		private Color refusalLabelColor = new Color(0.93f, 0.71f, 0.67f, 1f);

		[SerializeField]
		private Image iconImage;

		[SerializeField]
		private LayoutElement iconLayout;

		[SerializeField]
		private InputActionReference action;

		[SerializeField]
		private InputActionReference gamepadAction;

		private Color? savedLabelColor;

		private IInputService inputService;

		private InputGlyphsConfig glyphs;

		private InputActionReference shownAction;

		private Sprite authoredIcon;

		private float iconHeight;

		private InputActionReference ShownGamepadAction // [recovered]
		{
			get
			{
				if (shownAction == action && (bool)gamepadAction)
				{
					return gamepadAction;
				}
				return shownAction;
			}
		}

		[Inject]
		private void Construct(IInputService inputService, IConfigsProvider configsProvider) // [recovered]
		{
			this.inputService = inputService;
			glyphs = configsProvider.GetConfig<InputGlyphsConfig>();
		}

		private void OnDestroy() // [recovered]
		{
			StopFollowingBindings();
		}

		public void Show(string text) // [recovered]
		{
			Show(text, action);
		}

		public void Show(string text, InputActionReference control) // [recovered]
		{
			RememberLabelColor();
			SwitchLook(plate, icon, refusalPlate, refusalIcon);
			shownAction = control;
			FollowBindings();
			ShowLine(text, savedLabelColor.GetValueOrDefault());
		}

		public void ShowCaption(string text) // [recovered]
		{
			RememberLabelColor();
			StopFollowingBindings();
			SwitchLook(plate, icon, refusalPlate, refusalIcon);
			icon.SetActive(false);
			ShowLine(text, savedLabelColor.GetValueOrDefault());
		}

		public void ShowRefusal(string text) // [recovered]
		{
			RememberLabelColor();
			StopFollowingBindings();
			SwitchLook(refusalPlate, refusalIcon, plate, icon);
			ShowLine(text, refusalLabelColor);
		}

		public void Hide() // [recovered]
		{
			StopFollowingBindings();
			HideRoot();
		}

		public void HideNow() // [recovered]
		{
			StopFollowingBindings();
			HideRootNow();
		}

		private void FollowBindings() // [recovered]
		{
			ShowBoundIcon();
			inputService.OnBindingsChanged -= ShowBoundIcon;
			inputService.OnBindingsChanged += ShowBoundIcon;
			inputService.OnSchemeChanged -= ShowBoundIcon;
			inputService.OnSchemeChanged += ShowBoundIcon;
		}

		private void StopFollowingBindings() // [recovered]
		{
			if (inputService != null)
			{
				inputService.OnBindingsChanged -= ShowBoundIcon;
				inputService.OnSchemeChanged -= ShowBoundIcon;
			}
		}

		private void ShowBoundIcon(ControlScheme scheme) // [recovered]
		{
			ShowBoundIcon();
		}

		private void ShowBoundIcon() // [recovered]
		{
			RememberAuthoredIcon();
			Guid id = shownAction.action.id;
			Sprite sprite;
			if (inputService.IsUsingGamepad)
			{
				string path = inputService.GetGamepadBindingPath(ShownGamepadAction.action.id);
				InputGlyphsConfig.GamepadGlyph glyph = glyphs.FindGamepad(path, inputService.CurrentGamepadStyle);
				sprite = glyph?.Icon;
			}
			else if (shownAction == action && !inputService.IsRebound(id))
			{
				sprite = authoredIcon;
			}
			else
			{
				InputGlyphsConfig.InputGlyph glyph = glyphs.Find(inputService.GetFirstBindingPath(id));
				sprite = glyph?.Icon;
			}
			iconImage.enabled = sprite;
			iconImage.sprite = sprite;
			if ((bool)sprite)
			{
				iconLayout.preferredWidth = sprite.rect.width * iconHeight / sprite.rect.height;
			}
		}

		private void RememberAuthoredIcon() // [recovered]
		{
			if (!authoredIcon)
			{
				authoredIcon = iconImage.sprite;
				iconHeight = iconLayout.preferredHeight;
			}
		}

		private void RememberLabelColor() // [recovered]
		{
			if (!savedLabelColor.HasValue)
			{
				savedLabelColor = label.color;
			}
		}

		private static void SwitchLook(GameObject shownPlate, GameObject shownIcon, GameObject hiddenPlate, GameObject hiddenIcon) // [recovered]
		{
			hiddenPlate.SetActive(false);
			hiddenIcon.SetActive(false);
			shownPlate.SetActive(true);
			shownIcon.SetActive(true);
		}

		private void ShowLine(string text, Color color) // [recovered]
		{
			label.text = text;
			label.color = color;
			ShowRoot();
		}
	}
}
