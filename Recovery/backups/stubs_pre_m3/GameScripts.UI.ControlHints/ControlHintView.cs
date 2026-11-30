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
		private void Construct(IInputService inputService, IConfigsProvider configsProvider)
		{
		}

		private void OnDestroy()
		{
		}

		public void Show()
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

		private void ShowBoundGlyph(ControlScheme scheme)
		{
		}

		private void ShowBoundGlyph()
		{
		}

		private void ShowGlyph(Sprite sprite)
		{
		}

		private void RememberAuthoredGlyph()
		{
		}

		private void ResizeTo(float height)
		{
		}
	}
}
