using System;
using Cpp2ILInjected;

namespace GameScripts.Utilities.LevelBasedValues;

public abstract class RulesValue<T, TRule> where TRule : RuleValue<T>
{
	private int MaxLevel__BackingField = 1;

	private const string EditorNameInParent = "@($property.Parent.NiceName)";

	public int MaxLevel
	{
		get
		{
			return MaxLevel__BackingField;
		}
		private set
		{
			MaxLevel__BackingField = value;
		}
	}

	public abstract TRule[] Rules { get; set; }

	public T Evaluate(int level)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0045: Expected Obj, but got I4
		//IL_004e: Expected Obj, but got I4
		//IL_0341: Expected I, but got Obj
		//IL_0351: Expected Obj, but got I
		//IL_0197: Expected Obj, but got I
		//IL_01a6: Expected I, but got Obj
		//IL_01b6: Expected Obj, but got I
		//IL_00b1: Expected Obj, but got I
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected Obj, but got Unknown
		//IL_037d: Expected I, but got Obj
		//IL_038d: Expected Obj, but got I
		//IL_0102: Expected I, but got Obj
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		//IL_012e: Expected Obj, but got I
		//IL_026e: Expected Obj, but got I
		//IL_02a3: Expected Obj, but got I
		//IL_02d5: Expected Obj, but got I8
		//IL_02ef: Expected Obj, but got I8
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rdx_v1 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+178]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v14 @ rdx_v1 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+170] (should have been resolved before IL gen)");
		object obj2 = default;
		if (obj2 != null)
		{
			object obj3 = 32;
			object obj4 = 0;
			object obj6 = default;
			object obj9 = default;
			object obj10 = default;
			object obj12 = default;
			while (true)
			{
				nint num2 = (nint)this;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ rcx_v8 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+178]");
				obj = 0;
				object obj5 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v199 @ rax_v10+18]");
				if ((nint)obj5 < 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v201 @ rcx_v8 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+170] (should have been resolved before IL gen)");
					if (obj6 == null)
					{
						break;
					}
					object obj7 = obj4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v169 @ rax_v22+18]");
					if ((nint)obj7 >= 0)
					{
						goto IL_02f9;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v169 @ rax_v22+v63 @ rsi_v4]");
					object obj8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v169 @ rax_v22+v63 @ rsi_v4]");
					if ((nint)0 == 0)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rcx_v20+40]");
					if ((nint)level > (nint)0)
					{
						nint num3 = (nint)this;
						obj4++;
						obj3 += 8;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v325 @ rdx_v16 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+178]");
						obj = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v325 @ rdx_v16 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+170] (should have been resolved before IL gen)");
						if (obj2 == null)
						{
							break;
						}
						continue;
					}
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v201 @ rcx_v8 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+170] (should have been resolved before IL gen)");
					if (obj9 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ rax_v21+18]");
					obj4 = -1;
				}
				if (obj4 != null)
				{
					nint num4 = (nint)this;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v320 @ rdx_v13 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+178]");
					obj = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v320 @ rdx_v13 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+170] (should have been resolved before IL gen)");
					if (obj10 == null)
					{
						break;
					}
					object obj11 = obj4 - 1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ rax_v18+18]");
					if ((nint)obj11 >= 0)
					{
						goto IL_02f9;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ rax_v18+20+v48 @ rcx_v18*8]");
					if ((nint)0 == 0)
					{
						break;
					}
				}
				nint num5 = (nint)this;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v341 @ rdx_v10 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+178]");
				obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v341 @ rdx_v10 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+170] (should have been resolved before IL gen)");
				if (obj12 == null)
				{
					break;
				}
				object obj13 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rax_v14+18]");
				if ((nint)obj13 < 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rax_v14+20+v178 @ rbx_v6*8]");
					object obj14 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rax_v14+20+v178 @ rbx_v6*8]");
					if ((nint)0 == 0)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v3+10]");
					object obj15 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v3+10]");
					if ((nint)0 > (nint)6)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
						ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException();
						throw ex;
					}
					object obj16 = 6442450944L;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v364 @ rdx_v12+FA1A98+v239 @ rax_v16*4]");
					object obj17 = 0 + 6442450944L;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v347 @ rcx_v15 (should have been resolved before IL gen)");
				}
				goto IL_02f9;
				IL_02f9:
				throw new IndexOutOfRangeException();
			}
		}
		throw new NullReferenceException();
	}

	public bool IsLastLevel(int level)
	{
		//IL_000f: Expected Obj, but got I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		object obj = level - MaxLevel__BackingField;
		int num = level ^ MaxLevel__BackingField;
		int num2 = level ^ obj;
		int num3 = num & num2;
		bool flag = num3 < 0;
		bool flag2 = (nint)obj < 0;
		return flag2 == flag;
	}

	private int GetRuleIndex(int level)
	{
		//IL_0005: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I4
		//IL_012c: Expected I, but got Obj
		//IL_0127: Expected I4, but got Obj
		//IL_0079: Expected Obj, but got I
		//IL_00aa: Expected I, but got Obj
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v12 @ rdx_v1 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+170] (should have been resolved before IL gen)");
		object obj = 32;
		object obj3 = default;
		object obj2 = obj3;
		int num2 = 0;
		object obj5 = default;
		while (true)
		{
			nint num3 = (nint)this;
			int num4 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rcx_v4+18]");
			if ((nint)num4 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v125 @ rax_v8 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+170] (should have been resolved before IL gen)");
				int num5 = num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ rax_v13+18]");
				if ((nint)num5 >= (nint)0)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rsi_v4+v100 @ rax_v13]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rcx_v7+40]");
				if ((nint)level > (nint)0)
				{
					nint num6 = (nint)this;
					num2++;
					obj += 8;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v215 @ rdx_v7 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+170] (should have been resolved before IL gen)");
					obj2 = obj5;
					continue;
				}
				return num2;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v125 @ rax_v8 (Il2CppClass<GameScripts.Utilities.LevelBasedValues.RulesValue`2<T, TRule>>)+170] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rax_v10+18]");
			return (int)(-1);
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (int)ex;
	}
}
