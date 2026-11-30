using System;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering;

[Serializable]
public class ContactShadowSettings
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
	} = RenderPassEvent.AfterRenderingSkybox;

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
	} = 2;

	public float Darkness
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

	public float Width
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.016f;

	public float MinReach
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.75f;

	public float MaxReach
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 6f;

	public float MinGap
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.003f;

	public float MaxGap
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
}
