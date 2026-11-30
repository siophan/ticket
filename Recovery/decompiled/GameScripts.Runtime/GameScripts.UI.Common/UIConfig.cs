using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;

namespace GameScripts.UI.Common;

public class UIConfig : ConfigsContainerDictionary<UIElementConfig, UIElementId>
{
	public UIElementConfig UIRootConfig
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

	public UIConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804DBFB0");
	}
}
