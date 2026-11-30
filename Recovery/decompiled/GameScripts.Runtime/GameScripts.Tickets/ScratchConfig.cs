using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Tickets;

public class ScratchConfig : ScriptableObject, IConfig
{
	public float CursorSensitivity
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.0006f;

	public float CursorStickSpeed
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 2f;

	public float CursorTouchpadSensitivity
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.7f;

	public float CoinBrushRadius
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.008f;

	public float CoinBrushStrength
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

	public float ToolBrushStrength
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

	public float SwipeEdgeOvershoot
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.35f;

	public float SwipeTurnShare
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

	public Ease SwipeEase
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = Ease.OutCubic;

	public float RevealThreshold
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.85f;

	public float SpotRevealThreshold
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

	public float CodeRevealThreshold
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.92f;
}
