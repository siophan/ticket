using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Services.SteamService;

public class SteamConfig : ScriptableObject, IConfig
{
	public uint AppId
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

	public uint DemoAppId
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
}
