using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Services.InputService;

public class InputGlyphsConfig : ScriptableObject, IConfig
{
	[Serializable]
	public class InputGlyph
	{
		private string Label__BackingField;

		private LocalizedString LocalizedLabel__BackingField;

		public string ControlPath
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public string Label
		{
			get
			{
				return Label__BackingField;
			}
			private set
			{
				Label__BackingField = value;
			}
		}

		public LocalizedString LocalizedLabel
		{
			get
			{
				return LocalizedLabel__BackingField;
			}
			private set
			{
				LocalizedLabel__BackingField = value;
			}
		}

		public string ShownLabel
		{
			get
			{
				if (LocalizedLabel__BackingField != null)
				{
					if (LocalizedLabel__BackingField.IsEmpty)
					{
						return Label__BackingField;
					}
					if (LocalizedLabel__BackingField != null)
					{
						return LocalizedLabel__BackingField.GetLocalizedString();
					}
				}
				return (string)(object)new NullReferenceException();
			}
		}

		public Sprite Icon
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public InputGlyph(string controlPath, string label, Sprite icon)
		{
			LocalizedString localizedString = new LocalizedString();
			LocalizedLabel__BackingField = localizedString;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			ControlPath__BackingField = controlPath;
			Label__BackingField = label;
			Icon__BackingField = icon;
		}
	}

	[Serializable]
	public class GamepadGlyph
	{
		public GamepadStyle Style
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public string ControlPath
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public Sprite Icon
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public GamepadGlyph(GamepadStyle style, string controlPath, Sprite icon)
		{
			Style__BackingField = style;
			ControlPath__BackingField = controlPath;
			Icon__BackingField = icon;
		}
	}

	private List<InputGlyph> Glyphs__BackingField;

	private List<GamepadGlyph> GamepadGlyphs__BackingField;

	public List<InputGlyph> Glyphs
	{
		get
		{
			return Glyphs__BackingField;
		}
		private set
		{
			Glyphs__BackingField = value;
		}
	}

	public List<GamepadGlyph> GamepadGlyphs
	{
		get
		{
			return GamepadGlyphs__BackingField;
		}
		private set
		{
			GamepadGlyphs__BackingField = value;
		}
	}

	public InputGlyph Find(string controlPath)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_00bf: Expected Obj, but got I
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		List<InputGlyph> list = Glyphs__BackingField;
		bool flag = Glyphs__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			InputGlyph result = default;
			while (true)
			{
				if ((nint)obj < list._size)
				{
					if (Glyphs__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ rax_v6+10]");
					bool flag2 = string.Equals((string)0, controlPath, StringComparison.OrdinalIgnoreCase);
					list = Glyphs__BackingField;
					if (!flag2)
					{
						obj2++;
						if (Glyphs__BackingField == null)
						{
							break;
						}
						obj = obj2;
						continue;
					}
					if (Glyphs__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					return result;
				}
				return null;
			}
		}
		return (InputGlyph)(object)new NullReferenceException();
	}

	public GamepadGlyph FindGamepad(string controlPath, GamepadStyle style)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_0108: Expected Obj, but got I
		List<GamepadGlyph> list = GamepadGlyphs__BackingField;
		bool flag = GamepadGlyphs__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj4 = default;
			GamepadGlyph result = default;
			while (true)
			{
				if ((nint)obj < list._size)
				{
					if (GamepadGlyphs__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rax_v5+10]");
					if ((nint)0 == (nint)style)
					{
						if (GamepadGlyphs__BackingField == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						if (obj4 == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v8+18]");
						if (string.Equals((string)0, controlPath, StringComparison.OrdinalIgnoreCase))
						{
							if (GamepadGlyphs__BackingField == null)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
							return result;
						}
					}
					list = GamepadGlyphs__BackingField;
					obj2++;
					if (GamepadGlyphs__BackingField == null)
					{
						break;
					}
					obj = obj2;
					continue;
				}
				return null;
			}
		}
		return (GamepadGlyph)(object)new NullReferenceException();
	}

	public InputGlyphsConfig()
	{
		List<InputGlyph> list = new List<InputGlyph>();
		Glyphs__BackingField = list;
		GamepadGlyphs__BackingField = new List<GamepadGlyph>();
		base._002Ector();
	}
}
