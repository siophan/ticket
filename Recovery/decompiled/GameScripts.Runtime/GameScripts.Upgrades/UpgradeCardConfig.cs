using System;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Upgrades;

[Serializable]
public class UpgradeCardConfig
{
	public LocalizedString Title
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

	public LocalizedString Label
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

	public LocalizedString EffectLine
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

	public LocalizedString Message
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

	public UpgradeCardConfig()
	{
		LocalizedString localizedString = new LocalizedString();
		Title__BackingField = localizedString;
		LocalizedString localizedString2 = new LocalizedString();
		Label__BackingField = localizedString2;
		LocalizedString localizedString3 = new LocalizedString();
		EffectLine__BackingField = localizedString3;
		LocalizedString localizedString4 = new LocalizedString();
		Message__BackingField = localizedString4;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
