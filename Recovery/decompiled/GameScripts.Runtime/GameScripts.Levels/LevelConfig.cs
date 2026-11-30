using System;
using GameScripts.Services.AssetsProvider;

namespace GameScripts.Levels;

[Serializable]
public class LevelConfig
{
	public LevelId Id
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

	public AssetReferenceScene Scene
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

	public string LevelTitle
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
