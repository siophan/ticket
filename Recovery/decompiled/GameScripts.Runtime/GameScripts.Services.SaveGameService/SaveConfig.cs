using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Services.SaveGameService;

public class SaveConfig : ScriptableObject, IConfig
{
	public float AutosaveInterval
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 120f;
}
