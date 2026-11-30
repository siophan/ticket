using System;
using Cpp2ILInjected;

namespace GameScripts.Utilities.Easing;

public class EasingFunction
{
	public enum Ease
	{
		EaseInQuad,
		EaseOutQuad,
		EaseInOutQuad,
		EaseInCubic,
		EaseOutCubic,
		EaseInOutCubic,
		EaseInQuart,
		EaseOutQuart,
		EaseInOutQuart,
		EaseInQuint,
		EaseOutQuint,
		EaseInOutQuint,
		EaseInSine,
		EaseOutSine,
		EaseInOutSine,
		EaseInExpo,
		EaseOutExpo,
		EaseInOutExpo,
		EaseInCirc,
		EaseOutCirc,
		EaseInOutCirc,
		Linear,
		Spring,
		EaseInBounce,
		EaseOutBounce,
		EaseInOutBounce,
		EaseInBack,
		EaseOutBack,
		EaseInOutBack,
		EaseInElastic,
		EaseOutElastic,
		EaseInOutElastic
	}

	public delegate float Function(float s, float e, float v);

	[Serializable]
	public struct Sequence
	{
		[Serializable]
		public struct Iteration
		{
			public Ease ease;

			public float angle;

			public float time;
		}

		public Iteration[] iterations;
	}

	private const float NATURAL_LOG_OF_2 = 0.6931472f;

	public static float Linear(float start, float end, float value)
	{
		//IL_0009: Invalid comparison between I4 and F4
		//IL_0018: Expected F4, but got I4
		bool flag = 0f > value;
		float num = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > value);
			num = 1f;
			if (!flag2)
			{
				num = value;
			}
		}
		float num2 = end - start;
		float num3 = num2 * num;
		return num3 + start;
	}

	public static float Spring(float start, float end, float value)
	{
		//IL_0009: Invalid comparison between I4 and F4
		//IL_0018: Expected F4, but got I4
		bool flag = 0f > value;
		float num = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > value);
			num = 1f;
			if (!flag2)
			{
				num = value;
			}
		}
		float num2 = num * 2.5f;
		float num3 = num * (float)Math.PI;
		float num4 = num2 * num;
		float num5 = num4 * num;
		float num6 = num5 + 0.2f;
		float num7 = num6 * num3;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
		float num8 = 1f - num;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		float num9 = num7 * num8;
		float num10 = end - start;
		float num11 = 1f - num;
		float num12 = num9 + num;
		float num13 = num11 * 1.2f;
		float num14 = num13 + 1f;
		float num15 = num12 * num14;
		float num16 = num15 * num10;
		return num16 + start;
	}

	public static float EaseInQuad(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * value;
		float num3 = num2 * value;
		return num3 + start;
	}

	public static float EaseOutQuad(float start, float end, float value)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		float num = end - start;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj = num ^ 0;
		float num2 = (float)obj * value;
		float num3 = value - 2f;
		float num4 = num2 * num3;
		return num4 + start;
	}

	public static float EaseInOutQuad(float start, float end, float value)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		float num = value + value;
		float num2 = end - start;
		if (!(1f > num))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
			object obj = num2 ^ 0;
			float num3 = num - 1f;
			float num4 = (float)obj * 0.5f;
			float num5 = num3 - 2f;
			float num6 = num5 * num3;
			float num7 = num6 - 1f;
			float num8 = num7 * num4;
			return num8 + start;
		}
		float num9 = num2 * 0.5f;
		float num10 = num9 * num;
		float num11 = num10 * num;
		return num11 + start;
	}

	public static float EaseInCubic(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * value;
		float num3 = num2 * value;
		float num4 = num3 * value;
		return num4 + start;
	}

	public static float EaseOutCubic(float start, float end, float value)
	{
		float num = value - 1f;
		float num2 = end - start;
		float num3 = num * num;
		float num4 = num3 * num;
		float num5 = num4 + 1f;
		float num6 = num5 * num2;
		return num6 + start;
	}

	public static float EaseInOutCubic(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		float num3 = num2 * 0.5f;
		if (!(1f > num))
		{
			float num4 = num - 2f;
			float num5 = num4 * num4;
			float num6 = num5 * num4;
			float num7 = num6 + 2f;
			float num8 = num7 * num3;
			return num8 + start;
		}
		float num9 = num3 * num;
		float num10 = num9 * num;
		float num11 = num10 * num;
		return num11 + start;
	}

	public static float EaseInQuart(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * value;
		float num3 = num2 * value;
		float num4 = num3 * value;
		float num5 = num4 * value;
		return num5 + start;
	}

	public static float EaseOutQuart(float start, float end, float value)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		float num = value - 1f;
		float num2 = end - start;
		float num3 = num * num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj = num2 ^ 0;
		float num4 = num3 * num;
		float num5 = num4 * num;
		float num6 = num5 - 1f;
		float num7 = num6 * (float)obj;
		return num7 + start;
	}

	public static float EaseInOutQuart(float start, float end, float value)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		float num = value + value;
		float num2 = end - start;
		if (!(1f > num))
		{
			float num3 = num - 2f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
			object obj = num2 ^ 0;
			float num4 = (float)obj * 0.5f;
			float num5 = num3 * num3;
			float num6 = num5 * num3;
			float num7 = num6 * num3;
			float num8 = num7 - 2f;
			float num9 = num8 * num4;
			return num9 + start;
		}
		float num10 = num2 * 0.5f;
		float num11 = num10 * num;
		float num12 = num11 * num;
		float num13 = num12 * num;
		float num14 = num13 * num;
		return num14 + start;
	}

	public static float EaseInQuint(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * value;
		float num3 = num2 * value;
		float num4 = num3 * value;
		float num5 = num4 * value;
		float num6 = num5 * value;
		return num6 + start;
	}

	public static float EaseOutQuint(float start, float end, float value)
	{
		float num = value - 1f;
		float num2 = end - start;
		float num3 = num * num;
		float num4 = num3 * num;
		float num5 = num4 * num;
		float num6 = num5 * num;
		float num7 = num6 + 1f;
		float num8 = num7 * num2;
		return num8 + start;
	}

	public static float EaseInOutQuint(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		float num3 = num2 * 0.5f;
		if (!(1f > num))
		{
			float num4 = num - 2f;
			float num5 = num4 * num4;
			float num6 = num5 * num4;
			float num7 = num6 * num4;
			float num8 = num7 * num4;
			float num9 = num8 + 2f;
			float num10 = num9 * num3;
			return num10 + start;
		}
		float num11 = num3 * num;
		float num12 = num11 * num;
		float num13 = num12 * num;
		float num14 = num13 * num;
		float num15 = num14 * num;
		return num15 + start;
	}

	public static float EaseInSine(float start, float end, float value)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		float num = value * ((float)Math.PI / 2f);
		float num2 = end - start;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj = num2 ^ 0;
		float num3 = num * (float)obj;
		float num4 = num3 + num2;
		return num4 + start;
	}

	public static float EaseOutSine(float start, float end, float value)
	{
		float num = value * ((float)Math.PI / 2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
		float num2 = end - start;
		float num3 = num * num2;
		return num3 + start;
	}

	public static float EaseInOutSine(float start, float end, float value)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		float num = value * (float)Math.PI;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
		float num2 = num - 1f;
		float num3 = end - start;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj = num3 ^ 0;
		float num4 = (float)obj * 0.5f;
		float num5 = num2 * num4;
		return num5 + start;
	}

	public static float EaseInExpo(float start, float end, float value)
	{
		float num = value - 1f;
		float num2 = num * 10f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		float num3 = end - start;
		float num4 = 2f * num3;
		return num4 + start;
	}

	public static float EaseOutExpo(float start, float end, float value)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		float num = value * -10f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj = 2f ^ 0;
		float num2 = end - start;
		float num3 = (float)obj + 1f;
		float num4 = num3 * num2;
		return num4 + start;
	}

	public static float EaseInOutExpo(float start, float end, float value)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		float num = value + value;
		float num2 = end - start;
		float num3 = num2 * 0.5f;
		float num4 = num - 1f;
		float num6;
		if (!(1f > num))
		{
			float num5 = num4 * -10f;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
			object obj = 2f ^ 0;
			num6 = (float)obj + 2f;
		}
		else
		{
			float num7 = num4 * 10f;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
			num6 = 2f;
		}
		float num8 = num6 * num3;
		return num8 + start;
	}

	public static float EaseInCirc(float start, float end, float value)
	{
		//IL_0028: Invalid comparison between I4 and F4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		float num = value * value;
		float num2 = 1f - num;
		if (!(0f > num2))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm0\"");
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
		}
		float num3 = num2 - 1f;
		float num4 = end - start;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj = num4 ^ 0;
		float num5 = num3 * (float)obj;
		return num5 + start;
	}

	public static float EaseOutCirc(float start, float end, float value)
	{
		//IL_0038: Invalid comparison between I4 and F4
		float num = value - 1f;
		float num2 = num * num;
		float num3 = 1f - num2;
		if (!(0f > num3))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm0\"");
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
		}
		float num4 = end - start;
		float num5 = num3 * num4;
		return num5 + start;
	}

	public static float EaseInOutCirc(float start, float end, float value)
	{
		//IL_00e6: Invalid comparison between I4 and F4
		//IL_0073: Invalid comparison between I4 and F4
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected F4, but got Unknown
		//IL_010d: Expected F4, but got I4
		float num = value + value;
		float num2 = end - start;
		float num6;
		if (!(1f > num))
		{
			float num3 = num - 2f;
			float num4 = num3 * num3;
			float num5 = 1f - num4;
			if (!(0f > num5))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
				num6 = 1f;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
				num6 = num5 + 1f;
			}
		}
		else
		{
			float num7 = num * num;
			float num8 = 1f - num7;
			float num9;
			if (!(0f > num8))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
				num9 = 0f;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
				num9 = num8;
			}
			float num10 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
			num2 = num10 ^ 0;
			num6 = num9 - 1f;
		}
		float num11 = num2 * 0.5f;
		float num12 = num6 * num11;
		return num12 + start;
	}

	public static float EaseInBounce(float start, float end, float value)
	{
		float value2 = 1f - value;
		float num = end - start;
		float num2 = EaseOutBounce(0f, num, value2);
		float num3 = num - num2;
		return num3 + start;
	}

	public static float EaseOutBounce(float start, float end, float value)
	{
		float num = end - start;
		if (!(372f / 1023f > value))
		{
			if (!(744f / 1023f > value))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm1,xmm2\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
				if (!(744f / 1023f > value))
				{
					float num2 = value - 21f / 22f;
					float num3 = num2 * 7.5625f;
					float num4 = num3 * num2;
					float num5 = num4 + 63f / 64f;
					float num6 = num5 * num;
					return num6 + start;
				}
				float num7 = value - 837f / 1023f;
				float num8 = num7 * 7.5625f;
				float num9 = num8 * num7;
				float num10 = num9 + 0.9375f;
				float num11 = num10 * num;
				return num11 + start;
			}
			float num12 = value - 558f / 1023f;
			float num13 = num12 * 7.5625f;
			float num14 = num13 * num12;
			float num15 = num14 + 0.75f;
			float num16 = num15 * num;
			return num16 + start;
		}
		float num17 = value * 7.5625f;
		float num18 = num17 * value;
		float num19 = num18 * num;
		return num19 + start;
	}

	public static float EaseInOutBounce(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		if (!(0.5f > value))
		{
			float value2 = num - 1f;
			float num3 = EaseOutBounce(0f, num2, value2);
			float num4 = num3 * 0.5f;
			float num5 = num2 * 0.5f;
			float num6 = num4 + num5;
			return num6 + start;
		}
		float value3 = 1f - num;
		float num7 = EaseOutBounce(0f, num2, value3);
		float num8 = num2 - num7;
		float num9 = num8 * 0.5f;
		return num9 + start;
	}

	public static float EaseInBack(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * value;
		float num3 = num2 * value;
		float num4 = value * 2.70158f;
		float num5 = num4 - 1.70158f;
		float num6 = num3 * num5;
		return num6 + start;
	}

	public static float EaseOutBack(float start, float end, float value)
	{
		float num = value - 1f;
		float num2 = end - start;
		float num3 = num * num;
		float num4 = num * 2.70158f;
		float num5 = num4 + 1.70158f;
		float num6 = num5 * num3;
		float num7 = num6 + 1f;
		float num8 = num7 * num2;
		return num8 + start;
	}

	public static float EaseInOutBack(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		float num3 = num2 * 0.5f;
		if (!(1f > num))
		{
			float num4 = num - 2f;
			float num5 = num4 * num4;
			float num6 = num4 * 3.5949094f;
			float num7 = num6 + 2.5949094f;
			float num8 = num7 * num5;
			float num9 = num8 + 2f;
			float num10 = num9 * num3;
			return num10 + start;
		}
		float num11 = num * num;
		float num12 = num * 3.5949094f;
		float num13 = num12 - 2.5949094f;
		float num14 = num13 * num11;
		float num15 = num14 * num3;
		return num15 + start;
	}

	public static float EaseInElastic(float start, float end, float value)
	{
		//IL_0018: Invalid comparison between F4 and I4
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		float num2 = default;
		float num = end - num2;
		bool flag = value == 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A49A0h\"");
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A49BAh\"");
			if (value == 1f)
			{
				return num2 + num;
			}
			float num3 = value - 1f;
			float num4 = num3 - 0.075f;
			float num5 = num4 * ((float)Math.PI * 2f);
			float num6 = num5 / 0.3f;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
			float num7 = num3 * 10f;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
			float num8 = 2f * num;
			float num9 = num6 * num8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
			object obj = num9 ^ 0;
			return (float)obj + num2;
		}
		return num2;
	}

	public static float EaseOutElastic(float start, float end, float value)
	{
		//IL_0018: Invalid comparison between F4 and I4
		float num2 = default;
		float num = end - num2;
		bool flag = value == 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A5C90h\"");
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A5CA6h\"");
			if (value == 1f)
			{
				return num2 + num;
			}
			float num3 = value - 0.075f;
			float num4 = num3 * ((float)Math.PI * 2f);
			float num5 = num4 / 0.3f;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
			float num6 = value * -10f;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
			float num7 = 2f * num;
			float num8 = num5 * num7;
			float num9 = num8 + num;
			return num9 + num2;
		}
		return num2;
	}

	public static float EaseInOutElastic(float start, float end, float value)
	{
		//IL_0009: Invalid comparison between F4 and I4
		bool flag = value == 0f;
		float num2 = default;
		float num = end - num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A5209h\"");
		if (!flag)
		{
			float num3 = value + value;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805A5234h\"");
			if (num3 == 2f)
			{
				return num2 + num;
			}
			float num4 = num3 - 1f;
			float num12;
			if (!(1f > num3))
			{
				float num5 = num4 * -10f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
				float num6 = num4 - 0.075f;
				float num7 = 2f * num;
				float num8 = num6 * ((float)Math.PI * 2f);
				float num9 = num8 / 0.3f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
				float num10 = num7 * num9;
				float num11 = num10 * 0.5f;
				num12 = num11 + num;
			}
			else
			{
				float num13 = num4 * 10f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
				float num14 = num4 - 0.075f;
				float num15 = 2f * num;
				float num16 = num14 * ((float)Math.PI * 2f);
				float num17 = num16 / 0.3f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
				float num18 = num15 * num17;
				num12 = num18 * -0.5f;
			}
			return num12 + num2;
		}
		float result = default;
		return result;
	}

	public static float LinearD(float start, float end, float value)
	{
		return end - start;
	}

	public static float EaseInQuadD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num + num;
		return num2 * value;
	}

	public static float EaseOutQuadD(float start, float end, float value)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		float num = end - start;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj = num ^ 0;
		float num2 = (float)obj * value;
		float num3 = value - 2f;
		float num4 = num3 * num;
		return num2 - num4;
	}

	public static float EaseInOutQuadD(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		if (!(1f > num))
		{
			float num3 = num - 1f;
			float num4 = 1f - num3;
			return num4 * num2;
		}
		return num2 * num;
	}

	public static float EaseInCubicD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * 3f;
		float num3 = num2 * value;
		return num3 * value;
	}

	public static float EaseOutCubicD(float start, float end, float value)
	{
		float num = value - 1f;
		float num2 = end - start;
		float num3 = num2 * 3f;
		float num4 = num3 * num;
		return num4 * num;
	}

	public static float EaseInOutCubicD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = value + value;
		float num3 = num * 1.5f;
		if (!(1f > num2))
		{
			float num4 = num2 - 2f;
			float num5 = num4 * num3;
			return num5 * num4;
		}
		float num6 = num3 * num2;
		return num6 * num2;
	}

	public static float EaseInQuartD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * 4f;
		float num3 = num2 * value;
		float num4 = num3 * value;
		return num4 * value;
	}

	public static float EaseOutQuartD(float start, float end, float value)
	{
		float num = value - 1f;
		float num2 = end - start;
		float num3 = num2 * -4f;
		float num4 = num3 * num;
		float num5 = num4 * num;
		return num5 * num;
	}

	public static float EaseInOutQuartD(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		if (!(1f > num))
		{
			float num3 = num2 * -2f;
			float num4 = num - 2f;
			float num5 = num3 * num4;
			float num6 = num5 * num4;
			return num6 * num4;
		}
		float num7 = num2 + num2;
		float num8 = num7 * num;
		float num9 = num8 * num;
		return num9 * num;
	}

	public static float EaseInQuintD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * 5f;
		float num3 = num2 * value;
		float num4 = num3 * value;
		float num5 = num4 * value;
		return num5 * value;
	}

	public static float EaseOutQuintD(float start, float end, float value)
	{
		float num = value - 1f;
		float num2 = end - start;
		float num3 = num2 * 5f;
		float num4 = num3 * num;
		float num5 = num4 * num;
		float num6 = num5 * num;
		return num6 * num;
	}

	public static float EaseInOutQuintD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = value + value;
		float num3 = num * 2.5f;
		if (!(1f > num2))
		{
			float num4 = num2 - 2f;
			float num5 = num4 * num3;
			float num6 = num5 * num4;
			float num7 = num6 * num4;
			return num7 * num4;
		}
		float num8 = num3 * num2;
		float num9 = num8 * num2;
		float num10 = num9 * num2;
		return num10 * num2;
	}

	public static float EaseInSineD(float start, float end, float value)
	{
		float num = value * ((float)Math.PI / 2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
		float num2 = end - start;
		float num3 = num2 * 0.5f;
		float num4 = num3 * (float)Math.PI;
		return num * num4;
	}

	public static float EaseOutSineD(float start, float end, float value)
	{
		float num = value * ((float)Math.PI / 2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
		float num2 = end - start;
		float num3 = num2 * ((float)Math.PI / 2f);
		return num * num3;
	}

	public static float EaseInOutSineD(float start, float end, float value)
	{
		float num = value * (float)Math.PI;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
		float num2 = end - start;
		float num3 = num2 * 0.5f;
		float num4 = num3 * (float)Math.PI;
		return num * num4;
	}

	public static float EaseInExpoD(float start, float end, float value)
	{
		float num = value - 1f;
		float num2 = num * 10f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		float num3 = end - start;
		float num4 = num3 * 6.931472f;
		return 2f * num4;
	}

	public static float EaseOutExpoD(float start, float end, float value)
	{
		float num = value * 10f;
		float num2 = 1f - num;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		float num3 = end - start;
		float num4 = num3 * 3.465736f;
		return 2f * num4;
	}

	public static float EaseInOutExpoD(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		float num3 = num - 1f;
		float num4 = num2 * 3.465736f;
		float num5 = num3 * 10f;
		if (!(1f > num))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
			return num4 / 2f;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		return 2f * num4;
	}

	public static float EaseInCircD(float start, float end, float value)
	{
		//IL_0046: Invalid comparison between I4 and F4
		float num = end - start;
		float num2 = num * value;
		float num3 = value * value;
		float num4 = 1f - num3;
		if (!(0f > num4))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
			return num2 / 0f;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
		return num2 / num4;
	}

	public static float EaseOutCircD(float start, float end, float value)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_006b: Invalid comparison between I4 and F4
		float num = end - start;
		float num2 = value - 1f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj = num ^ 0;
		float num3 = (float)obj * num2;
		float num4 = num2 * num2;
		float num5 = 1f - num4;
		if (!(0f > num5))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
			return num3 / 0f;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
		return num3 / num5;
	}

	public static float EaseInOutCircD(float start, float end, float value)
	{
		//IL_0108: Invalid comparison between I4 and F4
		//IL_0073: Invalid comparison between I4 and F4
		//IL_012f: Expected F4, but got I4
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected F4, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected F4, but got Unknown
		//IL_00af: Expected F4, but got I4
		float num = end - start;
		float num2 = value + value;
		float num6;
		if (!(1f > num2))
		{
			num2 -= 2f;
			float num3 = num2 * num2;
			float num4 = 1f - num3;
			if (!(0f > num4))
			{
				float num5 = num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
				num = num5 ^ 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
				num6 = 0f;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
				float num7 = num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
				num = num7 ^ 0;
				num6 = num4;
			}
		}
		else
		{
			float num8 = num2 * num2;
			float num9 = 1f - num8;
			if (!(0f > num9))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
				num6 = 0f;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
				num6 = num9;
			}
		}
		float num10 = num * num2;
		float num11 = num6 + num6;
		return num10 / num11;
	}

	public static float EaseInBounceD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = 1f - value;
		float num3 = num + num;
		float num4 = num3 * 7.5625f;
		if (!(372f / 1023f > num2))
		{
			if (!(744f / 1023f > num2))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
				if (!(744f / 1023f > num2))
				{
					float num5 = num2 - 21f / 22f;
					return num4 * num5;
				}
				float num6 = num2 - 837f / 1023f;
				return num4 * num6;
			}
			num2 -= 558f / 1023f;
		}
		return num4 * num2;
	}

	public static float EaseOutBounceD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num + num;
		float num3 = num2 * 7.5625f;
		float num4 = default;
		if (!(372f / 1023f > num4))
		{
			if (!(744f / 1023f > num4))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm1,xmm2\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
				if (!(744f / 1023f > num4))
				{
					float num5 = num4 - 21f / 22f;
					return num3 * num5;
				}
				float num6 = num4 - 837f / 1023f;
				return num3 * num6;
			}
			num4 -= 558f / 1023f;
		}
		return num3 * num4;
	}

	public static float EaseInOutBounceD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = value + value;
		if (!(0.5f > value))
		{
			float num3 = num2 - 1f;
			float num4 = num + num;
			float num5 = num4 * 7.5625f;
			if (!(372f / 1023f > num3))
			{
				if (!(744f / 1023f > num3))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm1,xmm4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
					if (!(744f / 1023f > num3))
					{
						float num6 = num3 - 21f / 22f;
						float num7 = num5 * num6;
						return num7 * 0.5f;
					}
					float num8 = num3 - 837f / 1023f;
					float num9 = num5 * num8;
					return num9 * 0.5f;
				}
				num3 -= 558f / 1023f;
			}
			float num10 = num5 * num3;
			return num10 * 0.5f;
		}
		float num11 = 1f - num2;
		float num12 = num + num;
		float num13 = num12 * 7.5625f;
		if (!(372f / 1023f > num11))
		{
			if (!(744f / 1023f > num11))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
				if (!(744f / 1023f > num11))
				{
					float num14 = num11 - 21f / 22f;
					float num15 = num13 * num14;
					return num15 * 0.5f;
				}
				float num16 = num11 - 837f / 1023f;
				float num17 = num13 * num16;
				return num17 * 0.5f;
			}
			num11 -= 558f / 1023f;
		}
		float num18 = num13 * num11;
		return num18 * 0.5f;
	}

	public static float EaseInBackD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = end - start;
		float num3 = num * 3.40316f;
		float num4 = num2 * 8.10474f;
		float num5 = num3 * value;
		float num6 = num4 * value;
		float num7 = num6 * value;
		return num7 - num5;
	}

	public static float EaseOutBackD(float start, float end, float value)
	{
		float num = value - 1f;
		float num2 = end - start;
		float num3 = num * 2.70158f;
		float num4 = num + num;
		float num5 = num * 2.70158f;
		float num6 = num3 + 1.70158f;
		float num7 = num5 * num;
		float num8 = num6 * num4;
		float num9 = num8 + num7;
		return num9 * num2;
	}

	public static float EaseInOutBackD(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		if (!(1f > num))
		{
			float num3 = num - 2f;
			float num4 = num2 * 0.5f;
			float num5 = num3 * 3.5949094f;
			float num6 = num3 + num3;
			float num7 = num3 * 3.5949094f;
			float num8 = num5 + 2.5949094f;
			float num9 = num7 * num3;
			float num10 = num8 * num6;
			float num11 = num10 + num9;
			return num11 * num4;
		}
		float num12 = num2 * 0.5f;
		float num13 = num * 3.5949094f;
		float num14 = num12 * 3.5949094f;
		float num15 = num13 - 2.5949094f;
		float num16 = num2 * num;
		float num17 = num14 * num;
		float num18 = num15 * num16;
		float num19 = num17 * num;
		return num18 + num19;
	}

	public static float EaseInElasticD(float start, float end, float value)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		float num = end - start;
		float num2 = value - 1f;
		float num3 = num2 - 0.075f;
		float num4 = num3 * ((float)Math.PI * 2f);
		float num5 = num4 / 0.3f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj = num ^ 0;
		float num6 = (float)obj * ((float)Math.PI * 2f);
		float num7 = num5 * num6;
		float num8 = value - 1f;
		float num9 = num7 / 0.3f;
		float num10 = num8 - 0.075f;
		float num11 = num10 * ((float)Math.PI * 2f);
		float num12 = num11 / 0.3f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
		float num13 = num * 3.465736f;
		float num14 = value - 1f;
		float num15 = num12 * num13;
		float num16 = num14 * 10f;
		float num17 = num16 + 1f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		float num18 = num15 * 2f;
		return num9 - num18;
	}

	public static float EaseOutElasticD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = value * 10f;
		float num3 = 1f - num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		float num4 = num * (float)Math.PI;
		float num5 = 2f * num4;
		float num6 = value - 0.075f;
		float num7 = num6 * ((float)Math.PI * 2f);
		float num8 = num7 / 0.3f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
		float num9 = num5 * num8;
		float num10 = value * 10f;
		float num11 = num9 / 0.3f;
		float num12 = 1f - num10;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		float num13 = value - 0.075f;
		float num14 = num * 3.465736f;
		float num15 = num13 * ((float)Math.PI * 2f);
		float num16 = 2f * num14;
		float num17 = num15 / 0.3f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
		float num18 = num16 * num17;
		return num11 - num18;
	}

	public static float EaseInOutElasticD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = value - 1f;
		float num3 = num * (float)Math.PI;
		if (!(1f > value))
		{
			float num4 = num2 - 0.075f;
			float num5 = num4 * ((float)Math.PI * 2f);
			float num6 = num5 / 0.3f;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
			float num7 = num2 * 10f;
			float num8 = num6 * num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
			float num9 = 2f * 0.3f;
			float num10 = num8 / num9;
			float num11 = num2 - 0.075f;
			float num12 = num11 * ((float)Math.PI * 2f);
			float num13 = num12 / 0.3f;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
			float num14 = num2 * 10f;
			float num15 = num * 3.465736f;
			float num16 = num13 * num15;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
			float num17 = num16 / 2f;
			return num10 - num17;
		}
		float num18 = num2 * 10f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		float num19 = num * -3.465736f;
		float num20 = num2 - 2f;
		float num21 = 2f * num19;
		float num22 = num20 * ((float)Math.PI * 2f);
		float num23 = num22 / 0.3f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
		float num24 = num21 * num23;
		float num25 = num2 * 10f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		float num26 = num2 - 0.075f;
		float num27 = 2f * num3;
		float num28 = num26 * ((float)Math.PI * 2f);
		float num29 = num28 / 0.3f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
		float num30 = num27 * num29;
		float num31 = num30 / 0.3f;
		return num24 - num31;
	}

	public static float SpringD(float start, float end, float value)
	{
		//IL_002c: Invalid comparison between I4 and F4
		//IL_003b: Expected F4, but got I4
		bool flag = 0f > value;
		float num = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > value);
			num = 1f;
			if (!flag2)
			{
				num = value;
			}
		}
		float num2 = end - start;
		float num3 = 1f - num;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		float num4 = num * 23.561945f;
		float num5 = num * 2.5f;
		float num6 = num4 * num;
		float num7 = num5 * num;
		float num8 = num6 * num;
		float num9 = num7 * num;
		float num10 = num9 + 0.2f;
		float num11 = num10 * (float)Math.PI;
		float num12 = num11 + num8;
		float num13 = num * 2.5f;
		float num14 = num13 * num;
		float num15 = num3 * num12;
		float num16 = num14 * num;
		float num17 = num * (float)Math.PI;
		float num18 = num16 + 0.2f;
		float num19 = num18 * num17;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
		float num20 = num15 * num19;
		float num21 = num * (float)Math.PI;
		float num22 = num * 2.5f;
		float num23 = num22 * num;
		float num24 = num23 * num;
		float num25 = num24 + 0.2f;
		float num26 = num25 * num21;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
		float num27 = 1f - num;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		float num28 = num27 * -2.2f;
		float num29 = num * (float)Math.PI;
		float num30 = num26 * num28;
		float num31 = 1f - num;
		float num32 = num20 + num30;
		float num33 = num31 * 6f;
		float num34 = num32 + 1f;
		float num35 = num33 / 5f;
		float num36 = num35 + 1f;
		float num37 = num36 * num2;
		float num38 = num34 * num37;
		float num39 = num * 2.5f;
		float num40 = num39 * num;
		float num41 = num40 * num;
		float num42 = num41 + 0.2f;
		float num43 = num42 * num29;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
		float num44 = 1f - num;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		float num45 = num / 5f;
		float num46 = num43 * num44;
		float num47 = num2 * 6f;
		float num48 = num46 + num45;
		float num49 = num48 * num47;
		return num38 - num49;
	}

	public unsafe static Function GetEasingFunction(Ease easingFunction)
	{
		//IL_1429: Expected Obj, but got I
		//IL_1436: Expected I, but got Obj
		//IL_13a2: Expected Obj, but got I
		//IL_13af: Expected I, but got Obj
		//IL_14a9: Expected I, but got Obj
		//IL_179b: Expected I, but got I8
		//IL_1492: Expected I, but got I8
		//IL_131b: Expected Obj, but got I
		//IL_1328: Expected I, but got Obj
		//IL_1294: Expected Obj, but got I
		//IL_12a1: Expected I, but got Obj
		//IL_120d: Expected Obj, but got I
		//IL_121a: Expected I, but got Obj
		//IL_1186: Expected Obj, but got I
		//IL_1193: Expected I, but got Obj
		//IL_10ff: Expected Obj, but got I
		//IL_110c: Expected I, but got Obj
		//IL_1078: Expected Obj, but got I
		//IL_1085: Expected I, but got Obj
		//IL_0ff1: Expected Obj, but got I
		//IL_0ffe: Expected I, but got Obj
		//IL_0f6a: Expected Obj, but got I
		//IL_0f77: Expected I, but got Obj
		//IL_0ee3: Expected Obj, but got I
		//IL_0ef0: Expected I, but got Obj
		//IL_0e5c: Expected Obj, but got I
		//IL_0e69: Expected I, but got Obj
		//IL_0dd5: Expected Obj, but got I
		//IL_0de2: Expected I, but got Obj
		//IL_0d4e: Expected Obj, but got I
		//IL_0d5b: Expected I, but got Obj
		//IL_0cc7: Expected Obj, but got I
		//IL_0cd4: Expected I, but got Obj
		//IL_0c40: Expected Obj, but got I
		//IL_0c4d: Expected I, but got Obj
		//IL_0bb9: Expected Obj, but got I
		//IL_0bc6: Expected I, but got Obj
		//IL_0b32: Expected Obj, but got I
		//IL_0b3f: Expected I, but got Obj
		//IL_0aab: Expected Obj, but got I
		//IL_0ab8: Expected I, but got Obj
		//IL_0a24: Expected Obj, but got I
		//IL_0a31: Expected I, but got Obj
		//IL_099d: Expected Obj, but got I
		//IL_09aa: Expected I, but got Obj
		//IL_0916: Expected Obj, but got I
		//IL_0923: Expected I, but got Obj
		//IL_088f: Expected Obj, but got I
		//IL_089c: Expected I, but got Obj
		//IL_0808: Expected Obj, but got I
		//IL_0815: Expected I, but got Obj
		//IL_0781: Expected Obj, but got I
		//IL_078e: Expected I, but got Obj
		//IL_06fa: Expected Obj, but got I
		//IL_0707: Expected I, but got Obj
		//IL_0673: Expected Obj, but got I
		//IL_0680: Expected I, but got Obj
		//IL_05ec: Expected Obj, but got I
		//IL_05f9: Expected I, but got Obj
		//IL_0565: Expected Obj, but got I
		//IL_0572: Expected I, but got Obj
		//IL_04de: Expected Obj, but got I
		//IL_04eb: Expected I, but got Obj
		//IL_0457: Expected Obj, but got I
		//IL_0464: Expected I, but got Obj
		//IL_03d0: Expected Obj, but got I
		//IL_03dd: Expected I, but got Obj
		object obj;
		Function function2;
		nint invoke_impl;
		switch (easingFunction)
		{
		default:
			return null;
		case Ease.EaseInOutElastic:
		{
			Function function11 = null;
			nint method_ptr10 = 0;
			((Delegate)function11).method_ptr = method_ptr10;
			((Delegate)function11).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutElastic);
			((Delegate)function11).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ rbx_v66 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function11).method_code = (IntPtr)function11;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj20 = default;
			if (obj20 != null)
			{
				function2 = function11;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj21 = default;
			throw obj21;
		}
		case Ease.EaseOutElastic:
		{
			Function function20 = null;
			nint method_ptr19 = 0;
			((Delegate)function20).method_ptr = method_ptr19;
			((Delegate)function20).method = (nint)(delegate*<float, float, float, float>)(&EaseOutElastic);
			((Delegate)function20).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v312 @ rbx_v65 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function20).method_code = (IntPtr)function20;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj38 = default;
			if (obj38 != null)
			{
				function2 = function20;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj39 = default;
			throw obj39;
		}
		case Ease.EaseInElastic:
		{
			Function function31 = null;
			nint method_ptr30 = 0;
			((Delegate)function31).method_ptr = method_ptr30;
			((Delegate)function31).method = (nint)(delegate*<float, float, float, float>)(&EaseInElastic);
			((Delegate)function31).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ rbx_v64 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function31).method_code = (IntPtr)function31;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj60 = default;
			if (obj60 != null)
			{
				function2 = function31;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj61 = default;
			throw obj61;
		}
		case Ease.EaseInOutBack:
		{
			Function function19 = null;
			nint method_ptr18 = 0;
			((Delegate)function19).method_ptr = method_ptr18;
			((Delegate)function19).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutBack);
			((Delegate)function19).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v314 @ rbx_v63 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function19).method_code = (IntPtr)function19;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj36 = default;
			if (obj36 != null)
			{
				function2 = function19;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj37 = default;
			throw obj37;
		}
		case Ease.EaseOutBack:
		{
			Function function33 = null;
			nint method_ptr32 = 0;
			((Delegate)function33).method_ptr = method_ptr32;
			((Delegate)function33).method = (nint)(delegate*<float, float, float, float>)(&EaseOutBack);
			((Delegate)function33).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v315 @ rbx_v62 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function33).method_code = (IntPtr)function33;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj64 = default;
			if (obj64 != null)
			{
				function2 = function33;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj65 = default;
			throw obj65;
		}
		case Ease.EaseInBack:
		{
			Function function25 = null;
			nint method_ptr24 = 0;
			((Delegate)function25).method_ptr = method_ptr24;
			((Delegate)function25).method = (nint)(delegate*<float, float, float, float>)(&EaseInBack);
			((Delegate)function25).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v316 @ rbx_v61 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function25).method_code = (IntPtr)function25;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj48 = default;
			if (obj48 != null)
			{
				function2 = function25;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj49 = default;
			throw obj49;
		}
		case Ease.EaseInOutBounce:
		{
			Function function14 = null;
			nint method_ptr13 = 0;
			((Delegate)function14).method_ptr = method_ptr13;
			((Delegate)function14).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutBounce);
			((Delegate)function14).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ rbx_v60 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function14).method_code = (IntPtr)function14;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj26 = default;
			if (obj26 != null)
			{
				function2 = function14;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj27 = default;
			throw obj27;
		}
		case Ease.EaseOutBounce:
		{
			Function function6 = null;
			nint method_ptr5 = 0;
			((Delegate)function6).method_ptr = method_ptr5;
			((Delegate)function6).method = (nint)(delegate*<float, float, float, float>)(&EaseOutBounce);
			((Delegate)function6).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v318 @ rbx_v59 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function6).method_code = (IntPtr)function6;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj10 = default;
			if (obj10 != null)
			{
				function2 = function6;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj11 = default;
			throw obj11;
		}
		case Ease.EaseInBounce:
		{
			Function function28 = null;
			nint method_ptr27 = 0;
			((Delegate)function28).method_ptr = method_ptr27;
			((Delegate)function28).method = (nint)(delegate*<float, float, float, float>)(&EaseInBounce);
			((Delegate)function28).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rbx_v58 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function28).method_code = (IntPtr)function28;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj54 = default;
			if (obj54 != null)
			{
				function2 = function28;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj55 = default;
			throw obj55;
		}
		case Ease.Spring:
		{
			Function function23 = null;
			nint method_ptr22 = 0;
			((Delegate)function23).method_ptr = method_ptr22;
			((Delegate)function23).method = (nint)(delegate*<float, float, float, float>)(&Spring);
			((Delegate)function23).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v320 @ rbx_v57 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function23).method_code = (IntPtr)function23;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj44 = default;
			if (obj44 != null)
			{
				function2 = function23;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj45 = default;
			throw obj45;
		}
		case Ease.Linear:
		{
			Function function16 = null;
			nint method_ptr15 = 0;
			((Delegate)function16).method_ptr = method_ptr15;
			((Delegate)function16).method = (nint)(delegate*<float, float, float, float>)(&Linear);
			((Delegate)function16).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v321 @ rbx_v56 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function16).method_code = (IntPtr)function16;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj30 = default;
			if (obj30 != null)
			{
				function2 = function16;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj31 = default;
			throw obj31;
		}
		case Ease.EaseInOutCirc:
		{
			Function function10 = null;
			nint method_ptr9 = 0;
			((Delegate)function10).method_ptr = method_ptr9;
			((Delegate)function10).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutCirc);
			((Delegate)function10).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v322 @ rbx_v55 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function10).method_code = (IntPtr)function10;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj18 = default;
			if (obj18 != null)
			{
				function2 = function10;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj19 = default;
			throw obj19;
		}
		case Ease.EaseOutCirc:
		{
			Function function3 = null;
			nint method_ptr2 = 0;
			((Delegate)function3).method_ptr = method_ptr2;
			((Delegate)function3).method = (nint)(delegate*<float, float, float, float>)(&EaseOutCirc);
			((Delegate)function3).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ rbx_v54 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function3).method_code = (IntPtr)function3;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj4 = default;
			if (obj4 != null)
			{
				function2 = function3;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj5 = default;
			throw obj5;
		}
		case Ease.EaseInCirc:
		{
			Function function30 = null;
			nint method_ptr29 = 0;
			((Delegate)function30).method_ptr = method_ptr29;
			((Delegate)function30).method = (nint)(delegate*<float, float, float, float>)(&EaseInCirc);
			((Delegate)function30).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v324 @ rbx_v53 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function30).method_code = (IntPtr)function30;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj58 = default;
			if (obj58 != null)
			{
				function2 = function30;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj59 = default;
			throw obj59;
		}
		case Ease.EaseInOutExpo:
		{
			Function function26 = null;
			nint method_ptr25 = 0;
			((Delegate)function26).method_ptr = method_ptr25;
			((Delegate)function26).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutExpo);
			((Delegate)function26).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v325 @ rbx_v52 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function26).method_code = (IntPtr)function26;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj50 = default;
			if (obj50 != null)
			{
				function2 = function26;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj51 = default;
			throw obj51;
		}
		case Ease.EaseOutExpo:
		{
			Function function22 = null;
			nint method_ptr21 = 0;
			((Delegate)function22).method_ptr = method_ptr21;
			((Delegate)function22).method = (nint)(delegate*<float, float, float, float>)(&EaseOutExpo);
			((Delegate)function22).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v326 @ rbx_v51 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function22).method_code = (IntPtr)function22;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj42 = default;
			if (obj42 != null)
			{
				function2 = function22;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj43 = default;
			throw obj43;
		}
		case Ease.EaseInExpo:
		{
			Function function17 = null;
			nint method_ptr16 = 0;
			((Delegate)function17).method_ptr = method_ptr16;
			((Delegate)function17).method = (nint)(delegate*<float, float, float, float>)(&EaseInExpo);
			((Delegate)function17).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v327 @ rbx_v50 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function17).method_code = (IntPtr)function17;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj32 = default;
			if (obj32 != null)
			{
				function2 = function17;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj33 = default;
			throw obj33;
		}
		case Ease.EaseInOutSine:
		{
			Function function13 = null;
			nint method_ptr12 = 0;
			((Delegate)function13).method_ptr = method_ptr12;
			((Delegate)function13).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutSine);
			((Delegate)function13).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v328 @ rbx_v49 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function13).method_code = (IntPtr)function13;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj24 = default;
			if (obj24 != null)
			{
				function2 = function13;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj25 = default;
			throw obj25;
		}
		case Ease.EaseOutSine:
		{
			Function function8 = null;
			nint method_ptr7 = 0;
			((Delegate)function8).method_ptr = method_ptr7;
			((Delegate)function8).method = (nint)(delegate*<float, float, float, float>)(&EaseOutSine);
			((Delegate)function8).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v329 @ rbx_v48 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function8).method_code = (IntPtr)function8;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj14 = default;
			if (obj14 != null)
			{
				function2 = function8;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj15 = default;
			throw obj15;
		}
		case Ease.EaseInSine:
		{
			Function function5 = null;
			nint method_ptr4 = 0;
			((Delegate)function5).method_ptr = method_ptr4;
			((Delegate)function5).method = (nint)(delegate*<float, float, float, float>)(&EaseInSine);
			((Delegate)function5).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v330 @ rbx_v47 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function5).method_code = (IntPtr)function5;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj8 = default;
			if (obj8 != null)
			{
				function2 = function5;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj9 = default;
			throw obj9;
		}
		case Ease.EaseInOutQuint:
		{
			Function function32 = null;
			nint method_ptr31 = 0;
			((Delegate)function32).method_ptr = method_ptr31;
			((Delegate)function32).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutQuint);
			((Delegate)function32).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v331 @ rbx_v46 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function32).method_code = (IntPtr)function32;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj62 = default;
			if (obj62 != null)
			{
				function2 = function32;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj63 = default;
			throw obj63;
		}
		case Ease.EaseOutQuint:
		{
			Function function29 = null;
			nint method_ptr28 = 0;
			((Delegate)function29).method_ptr = method_ptr28;
			((Delegate)function29).method = (nint)(delegate*<float, float, float, float>)(&EaseOutQuint);
			((Delegate)function29).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v332 @ rbx_v45 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function29).method_code = (IntPtr)function29;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj56 = default;
			if (obj56 != null)
			{
				function2 = function29;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj57 = default;
			throw obj57;
		}
		case Ease.EaseInQuint:
		{
			Function function27 = null;
			nint method_ptr26 = 0;
			((Delegate)function27).method_ptr = method_ptr26;
			((Delegate)function27).method = (nint)(delegate*<float, float, float, float>)(&EaseInQuint);
			((Delegate)function27).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ rbx_v44 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function27).method_code = (IntPtr)function27;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj52 = default;
			if (obj52 != null)
			{
				function2 = function27;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj53 = default;
			throw obj53;
		}
		case Ease.EaseInOutQuart:
		{
			Function function24 = null;
			nint method_ptr23 = 0;
			((Delegate)function24).method_ptr = method_ptr23;
			((Delegate)function24).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutQuart);
			((Delegate)function24).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v334 @ rbx_v43 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function24).method_code = (IntPtr)function24;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj46 = default;
			if (obj46 != null)
			{
				function2 = function24;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj47 = default;
			throw obj47;
		}
		case Ease.EaseOutQuart:
		{
			Function function21 = null;
			nint method_ptr20 = 0;
			((Delegate)function21).method_ptr = method_ptr20;
			((Delegate)function21).method = (nint)(delegate*<float, float, float, float>)(&EaseOutQuart);
			((Delegate)function21).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v335 @ rbx_v42 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function21).method_code = (IntPtr)function21;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj40 = default;
			if (obj40 != null)
			{
				function2 = function21;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj41 = default;
			throw obj41;
		}
		case Ease.EaseInQuart:
		{
			Function function18 = null;
			nint method_ptr17 = 0;
			((Delegate)function18).method_ptr = method_ptr17;
			((Delegate)function18).method = (nint)(delegate*<float, float, float, float>)(&EaseInQuart);
			((Delegate)function18).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v336 @ rbx_v41 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function18).method_code = (IntPtr)function18;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj34 = default;
			if (obj34 != null)
			{
				function2 = function18;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj35 = default;
			throw obj35;
		}
		case Ease.EaseInOutCubic:
		{
			Function function15 = null;
			nint method_ptr14 = 0;
			((Delegate)function15).method_ptr = method_ptr14;
			((Delegate)function15).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutCubic);
			((Delegate)function15).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v337 @ rbx_v40 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function15).method_code = (IntPtr)function15;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj28 = default;
			if (obj28 != null)
			{
				function2 = function15;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj29 = default;
			throw obj29;
		}
		case Ease.EaseOutCubic:
		{
			Function function12 = null;
			nint method_ptr11 = 0;
			((Delegate)function12).method_ptr = method_ptr11;
			((Delegate)function12).method = (nint)(delegate*<float, float, float, float>)(&EaseOutCubic);
			((Delegate)function12).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v338 @ rbx_v39 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function12).method_code = (IntPtr)function12;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj22 = default;
			if (obj22 != null)
			{
				function2 = function12;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj23 = default;
			throw obj23;
		}
		case Ease.EaseInCubic:
		{
			Function function9 = null;
			nint method_ptr8 = 0;
			((Delegate)function9).method_ptr = method_ptr8;
			((Delegate)function9).method = (nint)(delegate*<float, float, float, float>)(&EaseInCubic);
			((Delegate)function9).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ rbx_v38 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function9).method_code = (IntPtr)function9;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj16 = default;
			if (obj16 != null)
			{
				function2 = function9;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj17 = default;
			throw obj17;
		}
		case Ease.EaseInOutQuad:
		{
			Function function7 = null;
			nint method_ptr6 = 0;
			((Delegate)function7).method_ptr = method_ptr6;
			((Delegate)function7).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutQuad);
			((Delegate)function7).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ rbx_v37 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function7).method_code = (IntPtr)function7;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj12 = default;
			if (obj12 != null)
			{
				function2 = function7;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj13 = default;
			throw obj13;
		}
		case Ease.EaseOutQuad:
		{
			Function function4 = null;
			nint method_ptr3 = 0;
			((Delegate)function4).method_ptr = method_ptr3;
			((Delegate)function4).method = (nint)(delegate*<float, float, float, float>)(&EaseOutQuad);
			((Delegate)function4).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rbx_v36 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function4).method_code = (IntPtr)function4;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj6 = default;
			if (obj6 != null)
			{
				function2 = function4;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj7 = default;
			throw obj7;
		}
		case Ease.EaseInQuad:
			{
				Function function = null;
				nint method_ptr = 0;
				((Delegate)function).method_ptr = method_ptr;
				((Delegate)function).method = (nint)(delegate*<float, float, float, float>)(&EaseInQuad);
				((Delegate)function).m_target = null;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rbx_v35 (Il2CppMethodInfo)+52]");
				obj = 0;
				((Delegate)function).method_code = (IntPtr)function;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
				object obj2 = default;
				bool flag = obj2 == null;
				function2 = function;
				if (!flag)
				{
					goto IL_1465;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
				object obj3 = default;
				throw obj3;
			}
			IL_1465:
			if ((nint)obj == 3)
			{
				invoke_impl = unchecked((nint)6442538144L);
			}
			else
			{
				((Delegate)function2).method_code = (IntPtr)((Delegate)function2).m_target;
				invoke_impl = ((Delegate)function2).method_ptr;
			}
			((Delegate)function2).invoke_impl = invoke_impl;
			((Delegate)function2).extra_arg = unchecked((nint)6442538000L);
			return function2;
		}
	}

	public unsafe static Function GetEasingFunctionDerivative(Ease easingFunction)
	{
		//IL_1429: Expected Obj, but got I
		//IL_1436: Expected I, but got Obj
		//IL_13a2: Expected Obj, but got I
		//IL_13af: Expected I, but got Obj
		//IL_14a9: Expected I, but got Obj
		//IL_179b: Expected I, but got I8
		//IL_1492: Expected I, but got I8
		//IL_131b: Expected Obj, but got I
		//IL_1328: Expected I, but got Obj
		//IL_1294: Expected Obj, but got I
		//IL_12a1: Expected I, but got Obj
		//IL_120d: Expected Obj, but got I
		//IL_121a: Expected I, but got Obj
		//IL_1186: Expected Obj, but got I
		//IL_1193: Expected I, but got Obj
		//IL_10ff: Expected Obj, but got I
		//IL_110c: Expected I, but got Obj
		//IL_1078: Expected Obj, but got I
		//IL_1085: Expected I, but got Obj
		//IL_0ff1: Expected Obj, but got I
		//IL_0ffe: Expected I, but got Obj
		//IL_0f6a: Expected Obj, but got I
		//IL_0f77: Expected I, but got Obj
		//IL_0ee3: Expected Obj, but got I
		//IL_0ef0: Expected I, but got Obj
		//IL_0e5c: Expected Obj, but got I
		//IL_0e69: Expected I, but got Obj
		//IL_0dd5: Expected Obj, but got I
		//IL_0de2: Expected I, but got Obj
		//IL_0d4e: Expected Obj, but got I
		//IL_0d5b: Expected I, but got Obj
		//IL_0cc7: Expected Obj, but got I
		//IL_0cd4: Expected I, but got Obj
		//IL_0c40: Expected Obj, but got I
		//IL_0c4d: Expected I, but got Obj
		//IL_0bb9: Expected Obj, but got I
		//IL_0bc6: Expected I, but got Obj
		//IL_0b32: Expected Obj, but got I
		//IL_0b3f: Expected I, but got Obj
		//IL_0aab: Expected Obj, but got I
		//IL_0ab8: Expected I, but got Obj
		//IL_0a24: Expected Obj, but got I
		//IL_0a31: Expected I, but got Obj
		//IL_099d: Expected Obj, but got I
		//IL_09aa: Expected I, but got Obj
		//IL_0916: Expected Obj, but got I
		//IL_0923: Expected I, but got Obj
		//IL_088f: Expected Obj, but got I
		//IL_089c: Expected I, but got Obj
		//IL_0808: Expected Obj, but got I
		//IL_0815: Expected I, but got Obj
		//IL_0781: Expected Obj, but got I
		//IL_078e: Expected I, but got Obj
		//IL_06fa: Expected Obj, but got I
		//IL_0707: Expected I, but got Obj
		//IL_0673: Expected Obj, but got I
		//IL_0680: Expected I, but got Obj
		//IL_05ec: Expected Obj, but got I
		//IL_05f9: Expected I, but got Obj
		//IL_0565: Expected Obj, but got I
		//IL_0572: Expected I, but got Obj
		//IL_04de: Expected Obj, but got I
		//IL_04eb: Expected I, but got Obj
		//IL_0457: Expected Obj, but got I
		//IL_0464: Expected I, but got Obj
		//IL_03d0: Expected Obj, but got I
		//IL_03dd: Expected I, but got Obj
		object obj;
		Function function2;
		nint invoke_impl;
		switch (easingFunction)
		{
		default:
			return null;
		case Ease.EaseInOutElastic:
		{
			Function function11 = null;
			nint method_ptr10 = 0;
			((Delegate)function11).method_ptr = method_ptr10;
			((Delegate)function11).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutElasticD);
			((Delegate)function11).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ rbx_v66 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function11).method_code = (IntPtr)function11;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj20 = default;
			if (obj20 != null)
			{
				function2 = function11;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj21 = default;
			throw obj21;
		}
		case Ease.EaseOutElastic:
		{
			Function function20 = null;
			nint method_ptr19 = 0;
			((Delegate)function20).method_ptr = method_ptr19;
			((Delegate)function20).method = (nint)(delegate*<float, float, float, float>)(&EaseOutElasticD);
			((Delegate)function20).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v312 @ rbx_v65 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function20).method_code = (IntPtr)function20;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj38 = default;
			if (obj38 != null)
			{
				function2 = function20;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj39 = default;
			throw obj39;
		}
		case Ease.EaseInElastic:
		{
			Function function31 = null;
			nint method_ptr30 = 0;
			((Delegate)function31).method_ptr = method_ptr30;
			((Delegate)function31).method = (nint)(delegate*<float, float, float, float>)(&EaseInElasticD);
			((Delegate)function31).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ rbx_v64 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function31).method_code = (IntPtr)function31;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj60 = default;
			if (obj60 != null)
			{
				function2 = function31;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj61 = default;
			throw obj61;
		}
		case Ease.EaseInOutBack:
		{
			Function function19 = null;
			nint method_ptr18 = 0;
			((Delegate)function19).method_ptr = method_ptr18;
			((Delegate)function19).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutBackD);
			((Delegate)function19).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v314 @ rbx_v63 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function19).method_code = (IntPtr)function19;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj36 = default;
			if (obj36 != null)
			{
				function2 = function19;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj37 = default;
			throw obj37;
		}
		case Ease.EaseOutBack:
		{
			Function function33 = null;
			nint method_ptr32 = 0;
			((Delegate)function33).method_ptr = method_ptr32;
			((Delegate)function33).method = (nint)(delegate*<float, float, float, float>)(&EaseOutBackD);
			((Delegate)function33).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v315 @ rbx_v62 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function33).method_code = (IntPtr)function33;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj64 = default;
			if (obj64 != null)
			{
				function2 = function33;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj65 = default;
			throw obj65;
		}
		case Ease.EaseInBack:
		{
			Function function25 = null;
			nint method_ptr24 = 0;
			((Delegate)function25).method_ptr = method_ptr24;
			((Delegate)function25).method = (nint)(delegate*<float, float, float, float>)(&EaseInBackD);
			((Delegate)function25).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v316 @ rbx_v61 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function25).method_code = (IntPtr)function25;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj48 = default;
			if (obj48 != null)
			{
				function2 = function25;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj49 = default;
			throw obj49;
		}
		case Ease.EaseInOutBounce:
		{
			Function function14 = null;
			nint method_ptr13 = 0;
			((Delegate)function14).method_ptr = method_ptr13;
			((Delegate)function14).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutBounceD);
			((Delegate)function14).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ rbx_v60 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function14).method_code = (IntPtr)function14;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj26 = default;
			if (obj26 != null)
			{
				function2 = function14;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj27 = default;
			throw obj27;
		}
		case Ease.EaseOutBounce:
		{
			Function function6 = null;
			nint method_ptr5 = 0;
			((Delegate)function6).method_ptr = method_ptr5;
			((Delegate)function6).method = (nint)(delegate*<float, float, float, float>)(&EaseOutBounceD);
			((Delegate)function6).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v318 @ rbx_v59 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function6).method_code = (IntPtr)function6;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj10 = default;
			if (obj10 != null)
			{
				function2 = function6;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj11 = default;
			throw obj11;
		}
		case Ease.EaseInBounce:
		{
			Function function28 = null;
			nint method_ptr27 = 0;
			((Delegate)function28).method_ptr = method_ptr27;
			((Delegate)function28).method = (nint)(delegate*<float, float, float, float>)(&EaseInBounceD);
			((Delegate)function28).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rbx_v58 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function28).method_code = (IntPtr)function28;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj54 = default;
			if (obj54 != null)
			{
				function2 = function28;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj55 = default;
			throw obj55;
		}
		case Ease.Spring:
		{
			Function function23 = null;
			nint method_ptr22 = 0;
			((Delegate)function23).method_ptr = method_ptr22;
			((Delegate)function23).method = (nint)(delegate*<float, float, float, float>)(&SpringD);
			((Delegate)function23).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v320 @ rbx_v57 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function23).method_code = (IntPtr)function23;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj44 = default;
			if (obj44 != null)
			{
				function2 = function23;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj45 = default;
			throw obj45;
		}
		case Ease.Linear:
		{
			Function function16 = null;
			nint method_ptr15 = 0;
			((Delegate)function16).method_ptr = method_ptr15;
			((Delegate)function16).method = (nint)(delegate*<float, float, float, float>)(&LinearD);
			((Delegate)function16).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v321 @ rbx_v56 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function16).method_code = (IntPtr)function16;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj30 = default;
			if (obj30 != null)
			{
				function2 = function16;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj31 = default;
			throw obj31;
		}
		case Ease.EaseInOutCirc:
		{
			Function function10 = null;
			nint method_ptr9 = 0;
			((Delegate)function10).method_ptr = method_ptr9;
			((Delegate)function10).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutCircD);
			((Delegate)function10).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v322 @ rbx_v55 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function10).method_code = (IntPtr)function10;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj18 = default;
			if (obj18 != null)
			{
				function2 = function10;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj19 = default;
			throw obj19;
		}
		case Ease.EaseOutCirc:
		{
			Function function3 = null;
			nint method_ptr2 = 0;
			((Delegate)function3).method_ptr = method_ptr2;
			((Delegate)function3).method = (nint)(delegate*<float, float, float, float>)(&EaseOutCircD);
			((Delegate)function3).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ rbx_v54 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function3).method_code = (IntPtr)function3;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj4 = default;
			if (obj4 != null)
			{
				function2 = function3;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj5 = default;
			throw obj5;
		}
		case Ease.EaseInCirc:
		{
			Function function30 = null;
			nint method_ptr29 = 0;
			((Delegate)function30).method_ptr = method_ptr29;
			((Delegate)function30).method = (nint)(delegate*<float, float, float, float>)(&EaseInCircD);
			((Delegate)function30).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v324 @ rbx_v53 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function30).method_code = (IntPtr)function30;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj58 = default;
			if (obj58 != null)
			{
				function2 = function30;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj59 = default;
			throw obj59;
		}
		case Ease.EaseInOutExpo:
		{
			Function function26 = null;
			nint method_ptr25 = 0;
			((Delegate)function26).method_ptr = method_ptr25;
			((Delegate)function26).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutExpoD);
			((Delegate)function26).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v325 @ rbx_v52 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function26).method_code = (IntPtr)function26;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj50 = default;
			if (obj50 != null)
			{
				function2 = function26;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj51 = default;
			throw obj51;
		}
		case Ease.EaseOutExpo:
		{
			Function function22 = null;
			nint method_ptr21 = 0;
			((Delegate)function22).method_ptr = method_ptr21;
			((Delegate)function22).method = (nint)(delegate*<float, float, float, float>)(&EaseOutExpoD);
			((Delegate)function22).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v326 @ rbx_v51 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function22).method_code = (IntPtr)function22;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj42 = default;
			if (obj42 != null)
			{
				function2 = function22;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj43 = default;
			throw obj43;
		}
		case Ease.EaseInExpo:
		{
			Function function17 = null;
			nint method_ptr16 = 0;
			((Delegate)function17).method_ptr = method_ptr16;
			((Delegate)function17).method = (nint)(delegate*<float, float, float, float>)(&EaseInExpoD);
			((Delegate)function17).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v327 @ rbx_v50 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function17).method_code = (IntPtr)function17;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj32 = default;
			if (obj32 != null)
			{
				function2 = function17;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj33 = default;
			throw obj33;
		}
		case Ease.EaseInOutSine:
		{
			Function function13 = null;
			nint method_ptr12 = 0;
			((Delegate)function13).method_ptr = method_ptr12;
			((Delegate)function13).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutSineD);
			((Delegate)function13).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v328 @ rbx_v49 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function13).method_code = (IntPtr)function13;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj24 = default;
			if (obj24 != null)
			{
				function2 = function13;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj25 = default;
			throw obj25;
		}
		case Ease.EaseOutSine:
		{
			Function function8 = null;
			nint method_ptr7 = 0;
			((Delegate)function8).method_ptr = method_ptr7;
			((Delegate)function8).method = (nint)(delegate*<float, float, float, float>)(&EaseOutSineD);
			((Delegate)function8).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v329 @ rbx_v48 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function8).method_code = (IntPtr)function8;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj14 = default;
			if (obj14 != null)
			{
				function2 = function8;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj15 = default;
			throw obj15;
		}
		case Ease.EaseInSine:
		{
			Function function5 = null;
			nint method_ptr4 = 0;
			((Delegate)function5).method_ptr = method_ptr4;
			((Delegate)function5).method = (nint)(delegate*<float, float, float, float>)(&EaseInSineD);
			((Delegate)function5).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v330 @ rbx_v47 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function5).method_code = (IntPtr)function5;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj8 = default;
			if (obj8 != null)
			{
				function2 = function5;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj9 = default;
			throw obj9;
		}
		case Ease.EaseInOutQuint:
		{
			Function function32 = null;
			nint method_ptr31 = 0;
			((Delegate)function32).method_ptr = method_ptr31;
			((Delegate)function32).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutQuintD);
			((Delegate)function32).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v331 @ rbx_v46 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function32).method_code = (IntPtr)function32;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj62 = default;
			if (obj62 != null)
			{
				function2 = function32;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj63 = default;
			throw obj63;
		}
		case Ease.EaseOutQuint:
		{
			Function function29 = null;
			nint method_ptr28 = 0;
			((Delegate)function29).method_ptr = method_ptr28;
			((Delegate)function29).method = (nint)(delegate*<float, float, float, float>)(&EaseOutQuintD);
			((Delegate)function29).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v332 @ rbx_v45 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function29).method_code = (IntPtr)function29;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj56 = default;
			if (obj56 != null)
			{
				function2 = function29;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj57 = default;
			throw obj57;
		}
		case Ease.EaseInQuint:
		{
			Function function27 = null;
			nint method_ptr26 = 0;
			((Delegate)function27).method_ptr = method_ptr26;
			((Delegate)function27).method = (nint)(delegate*<float, float, float, float>)(&EaseInQuintD);
			((Delegate)function27).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ rbx_v44 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function27).method_code = (IntPtr)function27;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj52 = default;
			if (obj52 != null)
			{
				function2 = function27;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj53 = default;
			throw obj53;
		}
		case Ease.EaseInOutQuart:
		{
			Function function24 = null;
			nint method_ptr23 = 0;
			((Delegate)function24).method_ptr = method_ptr23;
			((Delegate)function24).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutQuartD);
			((Delegate)function24).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v334 @ rbx_v43 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function24).method_code = (IntPtr)function24;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj46 = default;
			if (obj46 != null)
			{
				function2 = function24;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj47 = default;
			throw obj47;
		}
		case Ease.EaseOutQuart:
		{
			Function function21 = null;
			nint method_ptr20 = 0;
			((Delegate)function21).method_ptr = method_ptr20;
			((Delegate)function21).method = (nint)(delegate*<float, float, float, float>)(&EaseOutQuartD);
			((Delegate)function21).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v335 @ rbx_v42 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function21).method_code = (IntPtr)function21;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj40 = default;
			if (obj40 != null)
			{
				function2 = function21;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj41 = default;
			throw obj41;
		}
		case Ease.EaseInQuart:
		{
			Function function18 = null;
			nint method_ptr17 = 0;
			((Delegate)function18).method_ptr = method_ptr17;
			((Delegate)function18).method = (nint)(delegate*<float, float, float, float>)(&EaseInQuartD);
			((Delegate)function18).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v336 @ rbx_v41 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function18).method_code = (IntPtr)function18;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj34 = default;
			if (obj34 != null)
			{
				function2 = function18;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj35 = default;
			throw obj35;
		}
		case Ease.EaseInOutCubic:
		{
			Function function15 = null;
			nint method_ptr14 = 0;
			((Delegate)function15).method_ptr = method_ptr14;
			((Delegate)function15).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutCubicD);
			((Delegate)function15).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v337 @ rbx_v40 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function15).method_code = (IntPtr)function15;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj28 = default;
			if (obj28 != null)
			{
				function2 = function15;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj29 = default;
			throw obj29;
		}
		case Ease.EaseOutCubic:
		{
			Function function12 = null;
			nint method_ptr11 = 0;
			((Delegate)function12).method_ptr = method_ptr11;
			((Delegate)function12).method = (nint)(delegate*<float, float, float, float>)(&EaseOutCubicD);
			((Delegate)function12).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v338 @ rbx_v39 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function12).method_code = (IntPtr)function12;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj22 = default;
			if (obj22 != null)
			{
				function2 = function12;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj23 = default;
			throw obj23;
		}
		case Ease.EaseInCubic:
		{
			Function function9 = null;
			nint method_ptr8 = 0;
			((Delegate)function9).method_ptr = method_ptr8;
			((Delegate)function9).method = (nint)(delegate*<float, float, float, float>)(&EaseInCubicD);
			((Delegate)function9).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ rbx_v38 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function9).method_code = (IntPtr)function9;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj16 = default;
			if (obj16 != null)
			{
				function2 = function9;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj17 = default;
			throw obj17;
		}
		case Ease.EaseInOutQuad:
		{
			Function function7 = null;
			nint method_ptr6 = 0;
			((Delegate)function7).method_ptr = method_ptr6;
			((Delegate)function7).method = (nint)(delegate*<float, float, float, float>)(&EaseInOutQuadD);
			((Delegate)function7).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ rbx_v37 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function7).method_code = (IntPtr)function7;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj12 = default;
			if (obj12 != null)
			{
				function2 = function7;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj13 = default;
			throw obj13;
		}
		case Ease.EaseOutQuad:
		{
			Function function4 = null;
			nint method_ptr3 = 0;
			((Delegate)function4).method_ptr = method_ptr3;
			((Delegate)function4).method = (nint)(delegate*<float, float, float, float>)(&EaseOutQuadD);
			((Delegate)function4).m_target = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rbx_v36 (Il2CppMethodInfo)+52]");
			obj = 0;
			((Delegate)function4).method_code = (IntPtr)function4;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
			object obj6 = default;
			if (obj6 != null)
			{
				function2 = function4;
				goto IL_1465;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
			object obj7 = default;
			throw obj7;
		}
		case Ease.EaseInQuad:
			{
				Function function = null;
				nint method_ptr = 0;
				((Delegate)function).method_ptr = method_ptr;
				((Delegate)function).method = (nint)(delegate*<float, float, float, float>)(&EaseInQuadD);
				((Delegate)function).m_target = null;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rbx_v35 (Il2CppMethodInfo)+52]");
				obj = 0;
				((Delegate)function).method_code = (IntPtr)function;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE00");
				object obj2 = default;
				bool flag = obj2 == null;
				function2 = function;
				if (!flag)
				{
					goto IL_1465;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD00");
				object obj3 = default;
				throw obj3;
			}
			IL_1465:
			if ((nint)obj == 3)
			{
				invoke_impl = unchecked((nint)6442538144L);
			}
			else
			{
				((Delegate)function2).method_code = (IntPtr)((Delegate)function2).m_target;
				invoke_impl = ((Delegate)function2).method_ptr;
			}
			((Delegate)function2).invoke_impl = invoke_impl;
			((Delegate)function2).extra_arg = unchecked((nint)6442538000L);
			return function2;
		}
	}

	public static float Evaluate(Ease easingFunction, float start, float end, float value)
	{
		//IL_1318: Unknown result type (might be due to invalid IL or missing references)
		//IL_131d: Expected Obj, but got Unknown
		//IL_1240: Unknown result type (might be due to invalid IL or missing references)
		//IL_1245: Expected Obj, but got Unknown
		//IL_104f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1054: Expected Obj, but got Unknown
		//IL_0f96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9b: Expected Obj, but got Unknown
		//IL_0dc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc5: Expected Obj, but got Unknown
		//IL_0d03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d08: Expected Obj, but got Unknown
		//IL_0c53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c58: Expected F4, but got Unknown
		//IL_0bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb7: Expected Obj, but got Unknown
		//IL_0a92: Invalid comparison between I4 and F4
		//IL_0b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b09: Expected Obj, but got Unknown
		//IL_0ab9: Expected F4, but got I4
		//IL_09dd: Invalid comparison between I4 and F4
		//IL_0938: Invalid comparison between I4 and F4
		//IL_08c5: Invalid comparison between I4 and F4
		//IL_07ff: Invalid comparison between I4 and F4
		//IL_080e: Expected F4, but got I4
		//IL_098b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Expected F4, but got Unknown
		//IL_095f: Expected F4, but got I4
		//IL_07a3: Invalid comparison between I4 and F4
		//IL_07b2: Expected F4, but got I4
		//IL_03a9: Expected F4, but got I4
		float num17;
		float num18;
		float num20;
		float num115;
		float num175;
		if (easingFunction != Ease.EaseInQuad)
		{
			if (easingFunction == Ease.EaseOutQuad)
			{
				float num = end - start;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
				object obj = num ^ 0;
				float num2 = (float)obj * value;
				float num3 = value - 2f;
				float num4 = num2 * num3;
				return num4 + start;
			}
			if (easingFunction == Ease.EaseInOutQuad)
			{
				float num5 = value + value;
				float num6 = end - start;
				if (!(1f > num5))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
					object obj2 = num6 ^ 0;
					float num7 = num5 - 1f;
					float num8 = (float)obj2 * 0.5f;
					float num9 = num7 - 2f;
					float num10 = num9 * num7;
					float num11 = num10 - 1f;
					float num12 = num11 * num8;
					return num12 + start;
				}
				float num13 = num6 * 0.5f;
				float num14 = num13 * num5;
				float num15 = num14 * num5;
				return num15 + start;
			}
			if (easingFunction != Ease.EaseInCubic)
			{
				if (easingFunction != Ease.EaseOutCubic)
				{
					if (easingFunction != Ease.EaseInOutCubic)
					{
						if (easingFunction != Ease.EaseInQuart)
						{
							if (easingFunction != Ease.EaseOutQuart)
							{
								float num132;
								float num143;
								if (easingFunction != Ease.EaseInOutQuart)
								{
									if (easingFunction == Ease.EaseInQuint)
									{
										float num16 = end - start;
										num17 = num16 * value;
										goto IL_15ce;
									}
									if (easingFunction == Ease.EaseOutQuint)
									{
										num18 = value - 1f;
										float num19 = num18 * num18;
										num20 = num19 * num18;
										goto IL_15ab;
									}
									if (easingFunction != Ease.EaseInOutQuint)
									{
										if (easingFunction != Ease.EaseInSine)
										{
											if (easingFunction != Ease.EaseOutSine)
											{
												if (easingFunction != Ease.EaseInOutSine)
												{
													if (easingFunction != Ease.EaseInExpo)
													{
														if (easingFunction != Ease.EaseOutExpo)
														{
															float num61;
															float num86;
															float num90;
															switch (easingFunction)
															{
															default:
																return 0f;
															case Ease.EaseInOutElastic:
																return EaseInOutElastic(start, end, value);
															case Ease.EaseOutElastic:
																return EaseOutElastic(start, end, value);
															case Ease.EaseInElastic:
																return EaseInElastic(start, end, value);
															case Ease.EaseInOutBack:
															{
																float num97 = value + value;
																float num98 = end - start;
																float num99 = num98 * 0.5f;
																if (!(1f > num97))
																{
																	float num100 = num97 - 2f;
																	float num101 = num100 * num100;
																	float num102 = num100 * 3.5949094f;
																	float num103 = num102 + 2.5949094f;
																	float num104 = num103 * num101;
																	float num105 = num104 + 2f;
																	float num106 = num105 * num99;
																	return num106 + start;
																}
																float num107 = num97 * num97;
																float num108 = num97 * 3.5949094f;
																float num109 = num108 - 2.5949094f;
																float num110 = num109 * num107;
																float num111 = num110 * num99;
																return num111 + start;
															}
															case Ease.EaseOutBack:
															{
																float num48 = value - 1f;
																float num49 = end - start;
																float num50 = num48 * num48;
																float num51 = num48 * 2.70158f;
																float num52 = num51 + 1.70158f;
																float num53 = num52 * num50;
																float num54 = num53 + 1f;
																float num55 = num54 * num49;
																return num55 + start;
															}
															case Ease.EaseInBack:
															{
																float num56 = end - start;
																float num57 = num56 * value;
																float num58 = num57 * value;
																float num59 = value * 2.70158f;
																float num60 = num59 - 1.70158f;
																num61 = num58 * num60;
																goto IL_1373;
															}
															case Ease.EaseInOutBounce:
															{
																float num30 = end - start;
																float num31 = value + value;
																if (!(0.5f > value))
																{
																	float value2 = num31 - 1f;
																	float num32 = EaseOutBounce(0f, num30, value2);
																	float num33 = num30 * 0.5f;
																	float num34 = num32 * 0.5f;
																	float num35 = num34 + num33;
																	return num35 + start;
																}
																float value3 = 1f - num31;
																float num36 = EaseOutBounce(0f, num30, value3);
																float num37 = num30 - num36;
																float num38 = num37 * 0.5f;
																return num38 + start;
															}
															case Ease.EaseOutBounce:
																return EaseOutBounce(start, end, value);
															case Ease.EaseInBounce:
															{
																float num95 = end - start;
																float value4 = 1f - value;
																float num96 = EaseOutBounce(0f, num95, value4);
																num61 = num95 - num96;
																goto IL_1373;
															}
															case Ease.Spring:
															{
																bool flag3 = 0f > value;
																float num69 = 0f;
																if (!flag3)
																{
																	bool flag4 = !(1f > value);
																	num69 = 1f;
																	if (!flag4)
																	{
																		num69 = value;
																	}
																}
																float num70 = num69 * 2.5f;
																float num71 = num69 * (float)Math.PI;
																float num72 = num70 * num69;
																float num73 = num72 * num69;
																float num74 = num73 + 0.2f;
																float num75 = num74 * num71;
																Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
																float num76 = 1f - num69;
																Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
																float num77 = num75 * num76;
																float num78 = end - start;
																float num79 = 1f - num69;
																float num80 = num77 + num69;
																float num81 = num79 * 1.2f;
																float num82 = num81 + 1f;
																float num83 = num80 * num82;
																float num84 = num83 * num78;
																return num84 + start;
															}
															case Ease.Linear:
															{
																bool flag = 0f > value;
																float num39 = 0f;
																if (!flag)
																{
																	bool flag2 = !(1f > value);
																	num39 = 1f;
																	if (!flag2)
																	{
																		num39 = value;
																	}
																}
																float num40 = end - start;
																float num41 = num40 * num39;
																return num41 + start;
															}
															case Ease.EaseInOutCirc:
															{
																float num85 = value + value;
																num86 = end - start;
																if (!(1f > num85))
																{
																	float num87 = num85 - 2f;
																	float num88 = num87 * num87;
																	float num89 = 1f - num88;
																	if (!(0f > num89))
																	{
																		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
																		num90 = 1f;
																	}
																	else
																	{
																		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
																		num90 = num89 + 1f;
																	}
																	break;
																}
																float num91 = num85 * num85;
																float num92 = 1f - num91;
																float num93;
																if (!(0f > num92))
																{
																	Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
																	num93 = 0f;
																}
																else
																{
																	Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
																	num93 = num92;
																}
																float num94 = num86;
																Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
																num86 = num94 ^ 0;
																num90 = num93 - 1f;
																break;
															}
															case Ease.EaseOutCirc:
															{
																float num62 = value - 1f;
																float num63 = num62 * num62;
																float num64 = 1f - num63;
																if (!(0f > num64))
																{
																	float num65 = end - start;
																	Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
																	float num66 = 0f * num65;
																	return num66 + start;
																}
																Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
																float num67 = end - start;
																float num68 = num64 * num67;
																return num68 + start;
															}
															case Ease.EaseInCirc:
															{
																float num42 = value * value;
																float num43 = 1f - num42;
																float num44;
																if (!(0f > num43))
																{
																	Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
																	num44 = 0f;
																}
																else
																{
																	Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
																	num44 = num43;
																}
																float num45 = num44 - 1f;
																float num46 = end - start;
																Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
																object obj4 = num46 ^ 0;
																float num47 = num45 * (float)obj4;
																return num47 + start;
															}
															case Ease.EaseInOutExpo:
																{
																	float num21 = value + value;
																	float num22 = end - start;
																	float num23 = num22 * 0.5f;
																	float num24 = num21 - 1f;
																	if (!(1f > num21))
																	{
																		float num25 = num24 * -10f;
																		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
																		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
																		object obj3 = 2f ^ 0;
																		float num26 = (float)obj3 + 2f;
																		float num27 = num26 * num23;
																		return num27 + start;
																	}
																	float num28 = num24 * 10f;
																	Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
																	float num29 = 2f * num23;
																	return num29 + start;
																}
																IL_1373:
																return num61 + start;
															}
															float num112 = num86 * 0.5f;
															float num113 = num90 * num112;
															return num113 + start;
														}
														float num114 = value * -10f;
														Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
														num115 = 2f ^ 0;
														goto IL_1519;
													}
													float num116 = value - 1f;
													float num117 = num116 * 10f;
													Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
													float num118 = end - start;
													float num119 = 2f * num118;
													return num119 + start;
												}
												float num120 = value * (float)Math.PI;
												Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
												float num121 = num120 - 1f;
												float num122 = end - start;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
												object obj5 = num122 ^ 0;
												float num123 = (float)obj5 * 0.5f;
												float num124 = num121 * num123;
												return num124 + start;
											}
											float num125 = value * ((float)Math.PI / 2f);
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
											float num126 = end - start;
											float num127 = num125 * num126;
											return num127 + start;
										}
										float num128 = value * ((float)Math.PI / 2f);
										float num129 = end - start;
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
										object obj6 = num129 ^ 0;
										float num130 = num128 * (float)obj6;
										float num131 = num130 + num129;
										return num131 + start;
									}
									num132 = value + value;
									float num133 = end - start;
									if (!(1f > num132))
									{
										float num134 = num132 - 2f;
										float num135 = num133 * 0.5f;
										float num136 = num134 * num134;
										float num137 = num136 * num134;
										float num138 = num137 * num134;
										float num139 = num138 * num134;
										float num140 = num139 + 2f;
										float num141 = num140 * num135;
										return num141 + start;
									}
									float num142 = num133 * 0.5f;
									num143 = num142 * num132;
								}
								else
								{
									num132 = value + value;
									float num144 = end - start;
									if (!(1f > num132))
									{
										float num145 = num132 - 2f;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
										object obj7 = num144 ^ 0;
										float num146 = (float)obj7 * 0.5f;
										float num147 = num145 * num145;
										float num148 = num147 * num145;
										float num149 = num148 * num145;
										float num150 = num149 - 2f;
										float num151 = num150 * num146;
										return num151 + start;
									}
									num143 = num144 * 0.5f;
								}
								float num152 = num143 * num132;
								float num153 = num152 * num132;
								float num154 = num153 * num132;
								float num155 = num154 * num132;
								return num155 + start;
							}
							float num156 = value - 1f;
							float num157 = end - start;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
							object obj8 = num157 ^ 0;
							float num158 = num156 * num156;
							float num159 = num158 * num156;
							float num160 = num159 * num156;
							float num161 = num160 - 1f;
							float num162 = num161 * (float)obj8;
							return num162 + start;
						}
						num17 = end - start;
						goto IL_15ce;
					}
					float num163 = value + value;
					float num164 = end - start;
					float num165 = num164 * 0.5f;
					if (!(1f > num163))
					{
						float num166 = num163 - 2f;
						float num167 = num166 * num166;
						float num168 = num167 * num166;
						float num169 = num168 + 2f;
						float num170 = num169 * num165;
						return num170 + start;
					}
					float num171 = num165 * num163;
					float num172 = num171 * num163;
					float num173 = num172 * num163;
					return num173 + start;
				}
				num18 = value - 1f;
				num20 = num18;
				goto IL_15ab;
			}
			float num174 = end - start;
			num175 = num174 * value;
		}
		else
		{
			num175 = end - start;
		}
		float num176 = num175 * value;
		float num177 = num176 * value;
		return num177 + start;
		IL_15ce:
		float num178 = num17 * value;
		float num179 = num178 * value;
		float num180 = num179 * value;
		float num181 = num180 * value;
		return num181 + start;
		IL_15ab:
		float num182 = num20 * num18;
		num115 = num182 * num18;
		goto IL_1519;
		IL_1519:
		float num183 = num115 + 1f;
		float num184 = end - start;
		float num185 = num183 * num184;
		return num185 + start;
	}
}
