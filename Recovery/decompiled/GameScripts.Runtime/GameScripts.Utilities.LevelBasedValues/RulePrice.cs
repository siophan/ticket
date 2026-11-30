using System;
using Cpp2ILInjected;
using GameScripts.Currency.Common;
using GameScripts.Utilities.Easing;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.Utilities.LevelBasedValues;

[Serializable]
public class RulePrice : RuleValue<Price>
{
	protected override Price EvaluateLinear(int level, int fromLevel)
	{
		//IL_0033: Expected Obj, but got I
		//IL_0033: Expected Obj, but got I
		float normalizedLevel = GetNormalizedLevel(level, fromLevel);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+18]");
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+20]");
		return PriceExtensions.Lerp((Price)num, (Price)0, normalizedLevel);
	}

	protected override Price EvaluateCurve(int level, int fromLevel)
	{
		//IL_004c: Expected Obj, but got I
		//IL_0071: Expected Obj, but got I
		//IL_0071: Expected Obj, but got I
		float normalizedLevel = GetNormalizedLevel(level, fromLevel);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+28]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+28]");
			float t = ((AnimationCurve)0).Evaluate(normalizedLevel);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+18]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+20]");
			return PriceExtensions.Lerp((Price)num, (Price)0, t);
		}
		return (Price)(object)new NullReferenceException();
	}

	protected override Price EvaluateEasing(int level, int fromLevel)
	{
		//IL_005b: Expected Obj, but got I
		//IL_005b: Expected Obj, but got I
		float normalizedLevel = GetNormalizedLevel(level, fromLevel);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+30]");
		float t = EasingFunction.Evaluate(EasingFunction.Ease.EaseInQuad, 0f, 1f, normalizedLevel);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+18]");
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+20]");
		return PriceExtensions.Lerp((Price)num, (Price)0, t);
	}

	protected override Price EvaluateExponentialFormula(int level)
	{
		//IL_0024: Expected F8, but got I4
		//IL_0024: Expected F8, but got I
		//IL_003d: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm1,xmm7\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+38]");
		double num = Math.Pow(0.0, level);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+18]");
		return (Price)0 * num;
	}

	protected override Price EvaluateLinearFormula(int level)
	{
		//IL_001f: Expected F8, but got I4
		//IL_001f: Expected Obj, but got I
		//IL_0038: Expected F8, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm1,qword ptr [rcx+40h]\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+18]");
		Price price = (Price)0 * (double)level;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+38]");
		return price * 0.0;
	}

	protected override Price EvaluateIncrement(int level)
	{
		//IL_0036: Expected Obj, but got I
		//IL_0051: Expected F8, but got I4
		//IL_006f: Expected F8, but got I
		//IL_0088: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+18]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+18]");
			Price price = ((Price)0).Normalize();
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm1,qword ptr [rbx+40h]\"");
			Price price2 = price * (double)level;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+38]");
			Price price3 = price2 * 0.0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RulePrice)+18]");
			return (Price)0 + price3;
		}
		return (Price)(object)new NullReferenceException();
	}

	public RulePrice()
	{
		((RuleValue<System.__Canon>)(object)this)._002Ector();
	}
}
