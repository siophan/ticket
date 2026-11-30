using System.Collections.Generic;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Achievements;

public class AchievementsConfig : ScriptableObject, IConfig
{
	public float CheckInterval
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 1f;

	public List<AchievementConfig> Achievements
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

	public AchievementsConfig()
	{
		List<AchievementConfig> list = new List<AchievementConfig>();
		Achievements__BackingField = list;
		base._002Ector();
	}
}
