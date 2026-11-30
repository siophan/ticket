using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Vaults;

public class VaultKeypadConfig : ScriptableObject, IConfig
{
	public int MaxDigits
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 8;

	public float VerdictDuration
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
}
