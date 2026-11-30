using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Endings;

public class EndingConfig : ScriptableObject, IConfig
{
	public int DemoClearedTicketCount
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 250;

	public float DemoEndDelay
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 1.5f;
}
