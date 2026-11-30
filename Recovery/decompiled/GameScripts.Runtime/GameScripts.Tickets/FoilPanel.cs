using System;
using UnityEngine;

namespace GameScripts.Tickets;

public class FoilPanel : MonoBehaviour
{
	private ScratchSurface surface;

	private bool isScratchingEnabled;

	private float BrushRadius__BackingField;

	public ScratchSurface Surface => surface;

	public float BrushRadius
	{
		get
		{
			return BrushRadius__BackingField;
		}
		private set
		{
			BrushRadius__BackingField = value;
		}
	}

	public bool IsScratchable
	{
		get
		{
			//IL_0078: Expected I4, but got Obj
			if (!isScratchingEnabled)
			{
				return false;
			}
			ScratchSurface scratchSurface = surface;
			if ((object)surface != null)
			{
				return !scratchSurface.IsRevealed__BackingField;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsScratchedOpen
	{
		get
		{
			//IL_0041: Expected I4, but got Obj
			ScratchSurface scratchSurface = surface;
			if ((object)surface != null)
			{
				return scratchSurface.IsRevealed__BackingField;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public void EnableScratching(float strokeWidth)
	{
		float num = strokeWidth * 0.5f;
		isScratchingEnabled = true;
		BrushRadius__BackingField = num;
	}

	public void DisableScratching()
	{
		isScratchingEnabled = false;
	}
}
