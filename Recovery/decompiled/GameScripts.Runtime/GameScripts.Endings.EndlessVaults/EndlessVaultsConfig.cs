using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Endings.EndlessVaults;

public class EndlessVaultsConfig : ScriptableObject, IConfig
{
	public float BackDoorDelay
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

	public float DoorShutClearance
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

	public int RunFromVault
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 4;

	public float RunTriggerSpeed
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.9f;

	public int SelfStartVault
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 6;

	public float RunSettleTime
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.6f;

	public float RunDuration
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 3.5f;

	public float RunTopSpeed
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 16f;

	public Ease RunEase
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = Ease.InOutSine;

	public float RunSoundCrossfadeTime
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

	public float WindFadeOutTime
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 3f;
}
