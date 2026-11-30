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
			public LocalizedString LocalizedLabel { get; private set; }

			public string ShownLabel => null;

			[field: SerializeField]
			public Sprite Icon { get; private set; }

			public InputGlyph(string controlPath, string label, Sprite icon)
			{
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

			public GamepadGlyph(GamepadStyle style, string controlPath, Sprite icon)
			{
			}
		}

		[field: SerializeField]
		public List<InputGlyph> Glyphs { get; private set; }

		[field: SerializeField]
		public List<GamepadGlyph> GamepadGlyphs { get; private set; }

		public InputGlyph Find(string controlPath)
		{
			return null;
		}

		public GamepadGlyph FindGamepad(string controlPath, GamepadStyle style)
		{
			return null;
		}
	}
}
