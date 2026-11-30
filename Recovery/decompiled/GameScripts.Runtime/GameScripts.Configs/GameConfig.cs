using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Configs;

public class GameConfig : ScriptableObject, IConfig
{
	private bool isDemoInEditor;

	public bool UseMainMenu
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = true;

	public string SteamStoreUrl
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

	public string FeedbackUrl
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

	public bool IsDemo => true;
}
