using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Endings.WallsAreATicket;

public class WallsAreATicketConfig : ScriptableObject, IConfig
{
	public float StrokeWidth
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.11f;

	public int PullingHole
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

	public float PullDuration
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

	public Ease PullEase
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = Ease.InQuad;

	public float PullTurnTime
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.15f;

	public float DarkDuration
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
