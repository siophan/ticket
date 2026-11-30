using System;
using Cpp2ILInjected;

namespace GameScripts.Utilities.Easing;

public static class EasingFunctionsSingle
{
	public static float Linear(float t)
	{
		return t;
	}

	public static float EaseInSine(float t)
	{
		float num = t * ((float)Math.PI / 2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
		float num2 = num * -1f;
		return num2 + 1f;
	}

	public static float EaseOutSine(float t)
	{
		float result = t * ((float)Math.PI / 2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
		return result;
	}

	public static float EaseInOutSine(float t)
	{
		float num = t * (float)Math.PI;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
		float num2 = num - 1f;
		return num2 * -0.5f;
	}

	public static float EaseInQuad(float t)
	{
		return t * t;
	}

	public static float EaseOutQuad(float t)
	{
		float num = 2f - t;
		return num * t;
	}

	public static float EaseInOutQuad(float t)
	{
		float num = t + t;
		if (0.5f > t)
		{
			return num * t;
		}
		float num2 = 4f - num;
		float num3 = num2 * t;
		return num3 - 1f;
	}

	public static float EaseInCubic(float t)
	{
		float num = t * t;
		return num * t;
	}

	public static float EaseOutCubic(float t)
	{
		float num = t - 1f;
		float num2 = num * num;
		float num3 = num2 * num;
		return num3 + 1f;
	}

	public static float EaseInOutCubic(float t)
	{
		if (0.5f > t)
		{
			float num = t * 4f;
			float num2 = num * t;
			return num2 * t;
		}
		float num3 = t + t;
		float num4 = t - 1f;
		float num5 = t + t;
		float num6 = num3 - 2f;
		float num7 = num5 - 2f;
		float num8 = num6 * num4;
		float num9 = num8 * num7;
		return num9 + 1f;
	}

	public static float EaseInQuart(float t)
	{
		float num = t * t;
		float num2 = num * t;
		return num2 * t;
	}

	public static float EaseOutQuart(float t)
	{
		float num = t - 1f;
		float num2 = num * num;
		float num3 = num2 * num;
		float num4 = num3 * num;
		return 1f - num4;
	}

	public static float EaseInOutQuart(float t)
	{
		float num = t - 1f;
		if (0.5f > t)
		{
			float num2 = t * 8f;
			float num3 = num2 * t;
			float num4 = num3 * t;
			return num4 * t;
		}
		float num5 = num * 8f;
		float num6 = num5 * num;
		float num7 = num6 * num;
		float num8 = num7 * num;
		return 1f - num8;
	}

	public static float EaseInQuint(float t)
	{
		float num = t * t;
		float num2 = num * t;
		float num3 = num2 * t;
		return num3 * t;
	}

	public static float EaseOutQuint(float t)
	{
		float num = t - 1f;
		float num2 = num * num;
		float num3 = num2 * num;
		float num4 = num3 * num;
		float num5 = num4 * num;
		return num5 + 1f;
	}

	public static float EaseInOutQuint(float t)
	{
		float num = t - 1f;
		if (0.5f > t)
		{
			float num2 = t * 16f;
			float num3 = num2 * t;
			float num4 = num3 * t;
			float num5 = num4 * t;
			return num5 * t;
		}
		float num6 = num * 16f;
		float num7 = num6 * num;
		float num8 = num7 * num;
		float num9 = num8 * num;
		float num10 = num9 * num;
		return num10 + 1f;
	}

	public static float EaseInExpo(float t)
	{
		//IL_0013: Invalid comparison between F4 and I4
		//IL_0030: Expected F4, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A8FAEh\"");
		if (t == 0f)
		{
			return 0f;
		}
		float num = t - 1f;
		float num2 = num * 10f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		return 2f;
	}

	public static float EaseOutExpo(float t)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A983Ch\"");
		if (t == 1f)
		{
			return 1f;
		}
		float num = t * -10f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj = 2f ^ 0;
		return (float)obj + 1f;
	}

	public static float EaseInOutExpo(float t)
	{
		//IL_0009: Invalid comparison between F4 and I4
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		float num = default;
		bool flag = num == 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A942Eh\"");
		if (!flag)
		{
			bool flag2 = num == 1f;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A943Dh\"");
			if (!flag2)
			{
				float num2 = num + num;
				float num3 = num2 - 1f;
				if (!(1f > num2))
				{
					float num4 = num3 * -10f;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
					object obj = 2f ^ 0;
					float num5 = (float)obj + 2f;
					return num5 * 0.5f;
				}
				float num6 = num3 * 10f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
				return 2f * 0.5f;
			}
		}
		return num;
	}

	public static float EaseInCirc(float t)
	{
		//IL_0028: Invalid comparison between I4 and F4
		//IL_004f: Expected F4, but got I4
		float num = t * t;
		float num2 = 1f - num;
		float num3;
		if (!(0f > num2))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
			num3 = 0f;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
			num3 = num2;
		}
		float num4 = num3 - 1f;
		return num4 * -1f;
	}

	public static float EaseOutCirc(float t)
	{
		//IL_0038: Invalid comparison between I4 and F4
		//IL_005c: Expected F4, but got I4
		float num = t - 1f;
		float num2 = num * num;
		float num3 = 1f - num2;
		if (!(0f > num3))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
			return 0f;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
		return num3;
	}

	public static float EaseInOutCirc(float t)
	{
		//IL_00ef: Invalid comparison between I4 and F4
		//IL_0064: Invalid comparison between I4 and F4
		//IL_0116: Expected F4, but got I4
		float num = t + t;
		float num2 = num - 2f;
		if (!(1f > num))
		{
			float num3 = num2 * num2;
			float num4 = 1f - num3;
			if (!(0f > num4))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
				return 1f * 0.5f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
			float num5 = num4 + 1f;
			return num5 * 0.5f;
		}
		float num6 = num * num;
		float num7 = 1f - num6;
		float num8;
		if (!(0f > num7))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
			num8 = 0f;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
			num8 = num7;
		}
		float num9 = num8 - 1f;
		return num9 * -0.5f;
	}

	public static float EaseInBack(float t, float magnitude = 1.70158f)
	{
		float num = magnitude + 1f;
		float num2 = num * t;
		float num3 = t * t;
		float num4 = num2 - magnitude;
		return num4 * num3;
	}

	public static float EaseOutBack(float t, float magnitude = 1.70158f)
	{
		float num = t - 1f;
		float num2 = magnitude + 1f;
		float num3 = num2 * num;
		float num4 = num * num;
		float num5 = num3 + magnitude;
		float num6 = num5 * num4;
		return num6 + 1f;
	}

	public static float EaseInOutBack(float t, float magnitude = 1.70158f)
	{
		float num = magnitude * 1.525f;
		float num2 = t + t;
		float num3 = num + 1f;
		float num4 = num2 - 2f;
		if (!(1f > num2))
		{
			float num5 = num3 * num4;
			float num6 = num4 * num4;
			float num7 = num5 + num;
			float num8 = num7 * num6;
			float num9 = num8 + 2f;
			return num9 * 0.5f;
		}
		float num10 = num3 * num2;
		float num11 = num10 - num;
		float num12 = num2 * 0.5f;
		float num13 = num12 * num2;
		return num11 * num13;
	}

	public static float EaseInElastic(float t, float magnitude = 0.7f)
	{
		//IL_0009: Invalid comparison between F4 and I4
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected F4, but got Unknown
		bool flag = t == 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A8F06h\"");
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A8F22h\"");
			if (t != 1f)
			{
				float num = t - 1f;
				float num2 = 1f - magnitude;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C3440");
				float num3 = num2 / ((float)Math.PI * 2f);
				float num4 = 1f * num3;
				float num5 = num - num4;
				float num6 = num5 * ((float)Math.PI * 2f);
				float num7 = num6 / num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
				float num8 = num * 10f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
				float num9 = num7 * 2f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
				return num9 ^ 0;
			}
		}
		return t;
	}

	public static float EaseOutElastic(float t, float magnitude = 0.7f)
	{
		//IL_0028: Invalid comparison between F4 and I4
		float num = 1f - magnitude;
		float num3 = default;
		float num2 = num3 + num3;
		bool flag = num3 == 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A97A6h\"");
		if (!flag)
		{
			bool flag2 = num3 == 1f;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A97ADh\"");
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C3440");
				float num4 = num / ((float)Math.PI * 2f);
				float num5 = 1f * num4;
				float num6 = num2 - num5;
				float num7 = num6 * ((float)Math.PI * 2f);
				float num8 = num7 / num;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
				float num9 = num2 * -10f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
				float num10 = num8 * 2f;
				return num10 + 1f;
			}
		}
		float result = default;
		return result;
	}

	public static float EaseInOutElastic(float t, float magnitude = 0.65f)
	{
		//IL_0019: Invalid comparison between F4 and I4
		float num = 1f - magnitude;
		float num2 = default;
		bool flag = num2 == 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A9356h\"");
		if (!flag)
		{
			bool flag2 = num2 == 1f;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A9361h\"");
			if (!flag2)
			{
				float num3 = num2 + num2;
				float num4 = num3 - 1f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C3440");
				float num5 = num / ((float)Math.PI * 2f);
				float num6 = 1f * num5;
				float num7 = num4 - num6;
				float num8 = num7 * ((float)Math.PI * 2f);
				float num9 = num8 / num;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
				if (!(1f > num3))
				{
					float num10 = num4 * -10f;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
					float num11 = num9 * 2f;
					float num12 = num11 * 0.5f;
					return num12 + 1f;
				}
				float num13 = num4 * 10f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
				float num14 = num9 * 2f;
				return num14 * -0.5f;
			}
		}
		float result = default;
		return result;
	}

	public static float EaseOutBounce(float t)
	{
		if (!(372f / 1023f > t))
		{
			if (!(744f / 1023f > t))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm1,xmm2\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
				if (!(744f / 1023f > t))
				{
					float num = t - 21f / 22f;
					float num2 = num * 7.5625f;
					float num3 = num2 * num;
					return num3 + 63f / 64f;
				}
				float num4 = t - 837f / 1023f;
				float num5 = num4 * 7.5625f;
				float num6 = num5 * num4;
				return num6 + 0.9375f;
			}
			float num7 = t - 558f / 1023f;
			float num8 = num7 * 7.5625f;
			float num9 = num8 * num7;
			return num9 + 0.75f;
		}
		float num10 = t * 7.5625f;
		return num10 * t;
	}

	public static float EaseInBounce(float t)
	{
		float num = 1f - t;
		if (!(372f / 1023f > num))
		{
			if (!(744f / 1023f > num))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
				if (!(744f / 1023f > num))
				{
					float num2 = num - 21f / 22f;
					float num3 = num2 * 7.5625f;
					float num4 = num3 * num2;
					float num5 = num4 + 63f / 64f;
					return 1f - num5;
				}
				float num6 = num - 837f / 1023f;
				float num7 = num6 * 7.5625f;
				float num8 = num7 * num6;
				float num9 = num8 + 0.9375f;
				return 1f - num9;
			}
			float num10 = num - 558f / 1023f;
			float num11 = num10 * 7.5625f;
			float num12 = num11 * num10;
			float num13 = num12 + 0.75f;
			return 1f - num13;
		}
		float num14 = num * 7.5625f;
		float num15 = num14 * num;
		return 1f - num15;
	}

	public static float EaseInOutBounce(float t)
	{
		float num = t + t;
		if (!(0.5f > t))
		{
			float num2 = num - 1f;
			if (!(372f / 1023f > num2))
			{
				if (!(744f / 1023f > num2))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm1,xmm2\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
					if (!(744f / 1023f > num2))
					{
						float num3 = num2 - 21f / 22f;
						float num4 = num3 * 7.5625f;
						float num5 = num4 * num3;
						float num6 = num5 + 63f / 64f;
						float num7 = num6 * 0.5f;
						return num7 + 0.5f;
					}
					float num8 = num2 - 837f / 1023f;
					float num9 = num8 * 7.5625f;
					float num10 = num9 * num8;
					float num11 = num10 + 0.9375f;
					float num12 = num11 * 0.5f;
					return num12 + 0.5f;
				}
				float num13 = num2 - 558f / 1023f;
				float num14 = num13 * 7.5625f;
				float num15 = num14 * num13;
				float num16 = num15 + 0.75f;
				float num17 = num16 * 0.5f;
				return num17 + 0.5f;
			}
			float num18 = num2 * 7.5625f;
			float num19 = num18 * num2;
			float num20 = num19 * 0.5f;
			return num20 + 0.5f;
		}
		float num21 = 1f - num;
		if (!(372f / 1023f > num21))
		{
			if (!(744f / 1023f > num21))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
				if (!(744f / 1023f > num21))
				{
					float num22 = num21 - 21f / 22f;
					float num23 = num22 * 7.5625f;
					float num24 = num23 * num22;
					float num25 = num24 + 63f / 64f;
					float num26 = 1f - num25;
					return num26 * 0.5f;
				}
				float num27 = num21 - 837f / 1023f;
				float num28 = num27 * 7.5625f;
				float num29 = num28 * num27;
				float num30 = num29 + 0.9375f;
				float num31 = 1f - num30;
				return num31 * 0.5f;
			}
			float num32 = num21 - 558f / 1023f;
			float num33 = num32 * 7.5625f;
			float num34 = num33 * num32;
			float num35 = num34 + 0.75f;
			float num36 = 1f - num35;
			return num36 * 0.5f;
		}
		float num37 = num21 * 7.5625f;
		float num38 = num37 * num21;
		float num39 = 1f - num38;
		return num39 * 0.5f;
	}

	public static float SmoothStep(float t)
	{
		float num = t + t;
		float num2 = t * t;
		float num3 = 3f - num;
		return num3 * num2;
	}

	public static float SmootherStep(float t)
	{
		float num = t * 6f;
		float num2 = t * t;
		float num3 = num - 15f;
		float num4 = num2 * t;
		float num5 = num3 * t;
		float num6 = num5 + 10f;
		return num6 * num4;
	}
}
