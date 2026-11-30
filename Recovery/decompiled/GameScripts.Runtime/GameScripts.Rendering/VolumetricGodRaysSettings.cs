using System;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

[Serializable]
public class VolumetricGodRaysSettings
{
	public RenderPassEvent RenderEvent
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

	public int Downsample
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

	public int StepCount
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

	public float Density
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

	public float Intensity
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

	public float Scattering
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

	public float MaxDistance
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

	public float HeightFalloff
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

	public float HeightStart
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

	public unsafe Color Tint
	{
		get
		{
			//IL_000f: Expected F4, but got VT
			//IL_000a: Expected native int or pointer, but got VT
			Color color = default;
			((Color*)(nint)color)->r = (float)field;
			return color;
		}
		private set
		{
			//IL_000f: Expected VT, but got F4
			field = (Color)value.r;
		}
	}

	public float BlurSize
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

	public VolumetricGodRaysSettings()
	{
		//IL_0012: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		Tint__BackingField = (Color)0;
		RenderEvent__BackingField = RenderPassEvent.BeforeRenderingTransparents;
		Downsample__BackingField = 2;
		StepCount__BackingField = 40;
		Density__BackingField = 0.01f;
		Intensity__BackingField = 1f;
		Scattering__BackingField = 0.45f;
		MaxDistance__BackingField = 30f;
		HeightFalloff__BackingField = 0.08f;
		BlurSize__BackingField = 1f;
		base._002Ector();
	}
}
