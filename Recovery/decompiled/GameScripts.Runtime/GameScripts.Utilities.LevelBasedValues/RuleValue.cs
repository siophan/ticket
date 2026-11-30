using System;
using Cpp2ILInjected;
using GameScripts.Utilities.Easing;
using UnityEngine;

namespace GameScripts.Utilities.LevelBasedValues;

public abstract class RuleValue<T>
{
	private enum CalculationType
	{
		Single,
		Linear,
		Curve,
		Easings,
		ExponentialFormula,
		LinearFormula,
		Increment
	}

	private CalculationType Type
	{
		get
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleValue`1<T>)+10]");
			return CalculationType.Single;
		}
		set
		{
		}
	}

	protected T ValueMin
	{
		get
		{
			T result = default;
			return result;
		}
		private set
		{
		}
	}

	protected T ValueMax
	{
		get
		{
			T result = default;
			return result;
		}
		private set
		{
		}
	}

	protected AnimationCurve ValueCurve
	{
		get
		{
			//IL_000d: Expected Obj, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleValue`1<T>)+20]");
			return (AnimationCurve)0;
		}
		private set
		{
		}
	}

	protected EasingFunction.Ease ValueEasing
	{
		get
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleValue`1<T>)+28]");
			return EasingFunction.Ease.EaseInQuad;
		}
		private set
		{
		}
	}

	protected double Multiplier
	{
		get
		{
			//IL_000d: Expected F8, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleValue`1<T>)+30]");
			return 0.0;
		}
		private set
		{
		}
	}

	protected double LevelOffset
	{
		get
		{
			//IL_000d: Expected F8, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleValue`1<T>)+38]");
			return 0.0;
		}
		private set
		{
		}
	}

	public int ToLevel
	{
		get
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleValue`1<T>)+40]");
			return 0;
		}
		private set
		{
		}
	}

	public T Evaluate(int level, int fromLevel)
	{
		//IL_0010: Expected Obj, but got I
		//IL_0042: Expected Obj, but got I8
		//IL_005c: Expected Obj, but got I8
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleValue`1<T>)+10]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleValue`1<T>)+10]");
		if ((nint)0 <= (nint)6)
		{
			object obj2 = 6442450944L;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v19 @ r9_v1+FA13D4+v2 @ rax_v1*4]");
			object obj3 = 0 + 6442450944L;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v21 @ r10_v2 (should have been resolved before IL gen)");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
		ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException();
		throw ex;
	}

	protected abstract T EvaluateLinear(int level, int fromLevel);

	protected abstract T EvaluateCurve(int level, int fromLevel);

	protected abstract T EvaluateEasing(int level, int fromLevel);

	protected abstract T EvaluateExponentialFormula(int level);

	protected abstract T EvaluateLinearFormula(int level);

	protected abstract T EvaluateIncrement(int level);

	protected float GetNormalizedLevel(int level, int fromLevel)
	{
		//IL_003c: Expected F4, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.LevelBasedValues.RuleValue`1<T>)+40]");
		if ((nint)0 > (nint)fromLevel)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180596200");
			float result = default;
			return result;
		}
		return 0f;
	}

	protected RuleValue()
	{
		_ = 1;
		_ = 4608308318706860032L;
		_ = 4607182418800017408L;
		base._002Ector();
	}
}
