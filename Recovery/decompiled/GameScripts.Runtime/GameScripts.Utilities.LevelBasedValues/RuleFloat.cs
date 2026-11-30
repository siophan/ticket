using System;
using Cpp2ILInjected;
using GameScripts.Utilities.Easing;
using UnityEngine;

namespace GameScripts.Utilities.LevelBasedValues;

[Serializable]
public class RuleFloat : RuleValue<float>
{
	protected override float EvaluateLinear(int level, int fromLevel)
	{
		//IL_001b: Invalid comparison between I4 and F4
		//IL_002a: Expected F4, but got I4
		//IL_008b: Expected Obj, but got I
		float normalizedLevel = GetNormalizedLevel(level, fromLevel);
		bool flag = 0f > normalizedLevel;
		float num = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > normalizedLevel);
			num = 1f;
			if (!flag2)
			{
				num = normalizedLevel;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+18]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+14]");
		object obj = num2 - 0;
		float num3 = (float)obj * num;
		float num4 = num3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+14]");
		return num4 + 0f;
	}

	protected override float EvaluateCurve(int level, int fromLevel)
	{
		//IL_002c: Expected Obj, but got I
		//IL_0039: Invalid comparison between I4 and F4
		//IL_0048: Expected F4, but got I4
		//IL_00a9: Expected Obj, but got I
		float normalizedLevel = GetNormalizedLevel(level, fromLevel);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+20]");
		float num = ((AnimationCurve)0).Evaluate(normalizedLevel);
		bool flag = 0f > num;
		float num2 = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > num);
			num2 = 1f;
			if (!flag2)
			{
				num2 = num;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+18]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+14]");
		object obj = num3 - 0;
		float num4 = (float)obj * num2;
		float num5 = num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+14]");
		return num5 + 0f;
	}

	protected override float EvaluateEasing(int level, int fromLevel)
	{
		//IL_003f: Expected F4, but got I
		//IL_003f: Expected F4, but got I
		float normalizedLevel = GetNormalizedLevel(level, fromLevel);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+28]");
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+14]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+18]");
		return EasingFunction.Evaluate((EasingFunction.Ease)num, num2, 0f, normalizedLevel);
	}

	protected override float EvaluateExponentialFormula(int level)
	{
		//IL_0015: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+38]");
		object obj = (nint)level - (nint)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+30]");
		float num = 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+14]");
		return num * 0f;
	}

	protected override float EvaluateLinearFormula(int level)
	{
		//IL_0015: Expected Obj, but got I
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+38]");
		object obj = (nint)level - (nint)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+14]");
		object obj2 = obj * 0;
		float num = (float)obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+30]");
		return num * 0f;
	}

	protected override float EvaluateIncrement(int level)
	{
		//IL_0015: Expected Obj, but got I
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+38]");
		object obj = (nint)level - (nint)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+30]");
		object obj2 = obj * 0;
		float num = (float)obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleFloat)+14]");
		return num + 0f;
	}
}
