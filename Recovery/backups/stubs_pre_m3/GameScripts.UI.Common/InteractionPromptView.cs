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
		private Color refusalLabelColor;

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

		private InputActionReference ShownGamepadAction => null;

		[Inject]
		private void Construct(IInputService inputService, IConfigsProvider configsProvider)
		{
		}

		private void OnDestroy()
		{
		}

		public void Show(string text)
		{
		}

		public void Show(string text, InputActionReference control)
		{
		}

		public void ShowCaption(string text)
		{
		}

		public void ShowRefusal(string text)
		{
		}

		public void Hide()
		{
		}

		public void HideNow()
		{
		}

		private void FollowBindings()
		{
		}

		private void StopFollowingBindings()
		{
		}

		private void ShowBoundIcon(ControlScheme scheme)
		{
		}

		private void ShowBoundIcon()
		{
		}

		private void RememberAuthoredIcon()
		{
		}

		private void RememberLabelColor()
		{
		}

		private static void SwitchLook(GameObject shownPlate, GameObject shownIcon, GameObject hiddenPlate, GameObject hiddenIcon)
		{
		}

		private void ShowLine(string text, Color color)
		{
		}
	}
}
