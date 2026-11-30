using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Rendering;

public class BrightnessConfig : ScriptableObject, IConfig
{
	private float DarkestExponent__BackingField = 1.4f;

	private float BrightestExponent__BackingField = 0.6f;

	public float DarkestExponent
	{
		get
		{
			return DarkestExponent__BackingField;
		}
		private set
		{
			DarkestExponent__BackingField = value;
		}
	}

	public float BrightestExponent
	{
		get
		{
			return BrightestExponent__BackingField;
		}
		private set
		{
			BrightestExponent__BackingField = value;
		}
	}

	public float GetExponent(float sliderPosition)
	{
		//IL_00e2: Invalid comparison between I4 and F4
		//IL_00fa: Expected F4, but got I4
		//IL_0042: Invalid comparison between I4 and F4
		//IL_005a: Expected F4, but got I4
		float num;
		float num3;
		float num4;
		if (0.5f > sliderPosition)
		{
			num = DarkestExponent__BackingField;
			float num2 = sliderPosition + sliderPosition;
			bool flag = 0f > num2;
			num3 = 1f;
			num4 = 0f;
			if (!flag)
			{
				float num5 = 1f - DarkestExponent__BackingField;
				bool flag2 = !(1f > num2);
				float num6 = 1f;
				if (!flag2)
				{
					num6 = num2;
				}
				float num7 = num5 * num6;
				return num7 + num;
			}
		}
		else
		{
			num3 = BrightestExponent__BackingField;
			float num8 = sliderPosition - 0.5f;
			float num9 = num8 + num8;
			bool flag3 = 0f > num9;
			num = 1f;
			num4 = 0f;
			if (!flag3)
			{
				bool flag4 = !(1f > num9);
				num = 1f;
				num4 = 1f;
				if (!flag4)
				{
					num = 1f;
					num4 = num9;
				}
			}
		}
		float num10 = num3 - num;
		float num11 = num10 * num4;
		return num11 + num;
	}
}
