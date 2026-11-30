using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Endings.TheMasks;

public class TheMasksConfig : ScriptableObject, IConfig
{
	public float RiseDuration
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 1.2f;

	public Ease RiseEase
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

	public float FaceDistance
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.08f;

	public float CloseInDuration
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.5f;

	public float VaultLookTime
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

	public float BlinkShutDuration
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.3f;

	public float DarkTime
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.5f;

	public float BlinkOpenDuration
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.4f;

	public float PortraitViewTime
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 10f;

	public float TurnYawLimit
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 30f;

	public float TurnPitchLimit
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 15f;
}
