using UnityEngine;

namespace GameScripts.Services.ConfigsProvider;

public abstract class Config : ScriptableObject, IConfig
{
	public int Id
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
