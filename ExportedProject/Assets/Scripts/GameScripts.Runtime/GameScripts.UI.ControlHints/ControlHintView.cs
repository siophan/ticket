using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.UI.Common;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GameScripts.UI.ControlHints
{
	public class ControlHintView : UIPanel, IInjectable
	{
		[SerializeField]
		private LayoutElement layoutElement;

		[SerializeField]
		private Image glyph;

		[SerializeField]
		private InputActionReference action;

		[SerializeField]
		private float rowHeight;

		[SerializeField]
		[Unit(Units.Second)]
		private float resizeDuration;

		private Tween resize;

		private IInputService inputService;

		private InputGlyphsConfig glyphs;

		private Sprite authoredGlyph;

		private float glyphHeight;

		[field: SerializeField]
		public ControlHintId Id { get; private set; }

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

		public void Show() // [recovered]
		{
			if (!IsVisible)
			{
				FollowBindings();
				if (!gameObject.activeSelf)
				{
					layoutElement.preferredHeight = 0f;
				}
				ShowRoot();
				ResizeTo(rowHeight);
			}
		}

		public void Hide() // [recovered]
		{
			if (IsVisible)
			{
				StopFollowingBindings();
				HideRoot();
				ResizeTo(0f);
			}
		}

		public void HideNow() // [recovered]
		{
			StopFollowingBindings();
			HideRootNow();
			if (resize != null)
			{
				resize.Kill();
			}
			layoutElement.preferredHeight = 0f;
		}

		private void FollowBindings() // [recovered] (interface slots 34/33 = OnBindingsChanged -/+, 4/3 = OnSchemeChanged -/+)
		{
			ShowBoundGlyph();
			inputService.OnBindingsChanged -= ShowBoundGlyph;
			inputService.OnBindingsChanged += ShowBoundGlyph;
			inputService.OnSchemeChanged -= ShowBoundGlyph;
			inputService.OnSchemeChanged += ShowBoundGlyph;
		}

		private void StopFollowingBindings() // [recovered]
		{
			if (inputService != null)
			{
				inputService.OnBindingsChanged -= ShowBoundGlyph;
				inputService.OnSchemeChanged -= ShowBoundGlyph;
			}
		}

		private void ShowBoundGlyph(ControlScheme scheme) // [recovered]
		{
			ShowBoundGlyph();
		}

		private void ShowBoundGlyph() // [recovered] (from x86; Cpp2IL failed on this method)
		{
			RememberAuthoredGlyph();
			System.Guid actionId = action.action.id;
			Sprite sprite;
			if (!inputService.IsUsingGamepad)
			{
				if (!inputService.IsRebound(actionId))
				{
					sprite = authoredGlyph;
				}
				else
				{
					sprite = glyphs.Find(inputService.GetFirstBindingPath(actionId))?.Icon;
				}
			}
			else
			{
				string path = inputService.GetGamepadBindingPath(actionId);
				sprite = glyphs.FindGamepad(path, inputService.CurrentGamepadStyle)?.Icon;
			}
			ShowGlyph(sprite);
		}

		private void ShowGlyph(Sprite sprite) // [recovered]
		{
			glyph.enabled = sprite;
			glyph.sprite = sprite;
			if ((bool)sprite)
			{
				RectTransform rectTransform = glyph.rectTransform;
				rectTransform.sizeDelta = new Vector2(sprite.rect.width * glyphHeight / sprite.rect.height, glyphHeight);
			}
		}

		private void RememberAuthoredGlyph() // [recovered]
		{
			if (!authoredGlyph)
			{
				authoredGlyph = glyph.sprite;
				glyphHeight = glyph.rectTransform.sizeDelta.y;
			}
		}

		private void ResizeTo(float height) // [recovered] (@180A6A340 taken as SetLink(gameObject))
		{
			if (resize != null)
			{
				resize.Kill();
			}
			resize = DOTween.To(() => layoutElement.preferredHeight, value => layoutElement.preferredHeight = value, height, resizeDuration)
				.SetEase(Ease.OutCubic)
				.SetUpdate(true)
				.SetLink(gameObject);
		}
	}
}
