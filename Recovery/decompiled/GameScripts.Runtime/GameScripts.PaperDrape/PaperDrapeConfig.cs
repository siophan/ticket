using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.PaperDrape;

public class PaperDrapeConfig : ScriptableObject, IConfig
{
	public float OverhangDroop
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.03f;

	public float MaxSink
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.06f;

	public float MaxCurl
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

	public float Clearance
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.0005f;

	public float SupportReach
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.12f;

	public float TouchDistance
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.004f;

	public LayerMask SupportMask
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

	public float ReshapeDuration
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

	public int SolverIterations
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

	public ComputeShader UploadShader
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

	public PaperDrapeConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804587D0");
		LayerMask layerMask = default;
		SupportMask__BackingField = layerMask;
		ReshapeDuration__BackingField = 0.3f;
		SolverIterations__BackingField = 40;
		base._002Ector();
	}
}
