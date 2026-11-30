using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Configs;

public class InputConfig : ScriptableObject, IConfig
{
	public float SwipeMinDistance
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

	public float DragSpeed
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

	public float DragSmoothness
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.25f;

	public float DragCamZ
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 5f;

	public float JoystickRadius
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.1f;

	public float JoystickCamZ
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

	public bool JoystickFixedInitialPosition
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

	public float JoystickSmoothness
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

	public float ZoomPinchSpeed
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.1f;

	public float ZoomWheelSpeed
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

	public Vector2 ZoomRange
	{
		get
		{
			Vector2 result = default;
			return result;
		}
		private set
		{
			field = value;
		}
	} = (Vector2)1114636288;

	public float StickOuterDeadzone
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

	public InputConfig()
	{
		//IL_0063: Expected VT, but got I4
		_ = 1123024896;
		StickOuterDeadzone__BackingField = 0.925f;
		base._002Ector();
	}
}
