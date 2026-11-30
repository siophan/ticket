using System;
using System.Collections.Generic;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Services.InputService
{
	[CreateAssetMenu(fileName = "InputGlyphsConfig", menuName = "Configs/InputGlyphsConfig")]
	public class InputGlyphsConfig : ScriptableObject, IConfig
	{
		[Serializable]
		public class InputGlyph
		{
			[field: SerializeField]
			public string ControlPath { get; private set; }

			[field: SerializeField]
			public string Label { get; private set; }

			[field: SerializeField]
			public LocalizedString LocalizedLabel { get; private set; } = new LocalizedString();

			// [recovered]
			public string ShownLabel => LocalizedLabel.IsEmpty ? Label : LocalizedLabel.GetLocalizedString();

			[field: SerializeField]
			public Sprite Icon { get; private set; }

			// [recovered]
			public InputGlyph(string controlPath, string label, Sprite icon)
			{
				ControlPath = controlPath;
				Label = label;
				Icon = icon;
			}
		}

		[Serializable]
		public class GamepadGlyph
		{
			[field: SerializeField]
			public GamepadStyle Style { get; private set; }

			[field: SerializeField]
			public string ControlPath { get; private set; }

			[field: SerializeField]
			public Sprite Icon { get; private set; }

			// [recovered]
			public GamepadGlyph(GamepadStyle style, string controlPath, Sprite icon)
			{
				Style = style;
				ControlPath = controlPath;
				Icon = icon;
			}
		}

		[field: SerializeField]
		public List<InputGlyph> Glyphs { get; private set; } = new List<InputGlyph>();

		[field: SerializeField]
		public List<GamepadGlyph> GamepadGlyphs { get; private set; } = new List<GamepadGlyph>();

		// [recovered]
		public InputGlyph Find(string controlPath)
		{
			for (int i = 0; i < Glyphs.Count; i++)
			{
				if (string.Equals(Glyphs[i].ControlPath, controlPath, StringComparison.OrdinalIgnoreCase))
				{
					return Glyphs[i];
				}
			}
			return null;
		}

		// [recovered]
		public GamepadGlyph FindGamepad(string controlPath, GamepadStyle style)
		{
			for (int i = 0; i < GamepadGlyphs.Count; i++)
			{
				if (GamepadGlyphs[i].Style == style && string.Equals(GamepadGlyphs[i].ControlPath, controlPath, StringComparison.OrdinalIgnoreCase))
				{
					return GamepadGlyphs[i];
				}
			}
			return null;
		}
	}
}
