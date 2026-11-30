using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.CurrencyService;

namespace GameScripts.Currency.Common;

[Serializable]
public class PriceOperations
{
	[Serializable]
	public class PriceOperation : IInjectable
	{
		public enum OperationType
		{
			Add,
			Subtract,
			Multiply,
			Divide
		}

		public enum OperationAmountType
		{
			Value,
			PercentFromAllCurrentUpgradesPrice,
			AddPercentFromAllCurrentUpgradesPrice,
			PercentFromPlayersCurrencyAmount,
			AddPercentFromPlayersCurrencyAmount
		}

		private OperationAmountType AmountType__BackingField;

		private ulong value;

		private OperationType Operation__BackingField;

		private bool isInitialized;

		private ICurrencyService currencyService;

		public CurrencyId Id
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

		private OperationAmountType AmountType
		{
			get
			{
				return AmountType__BackingField;
			}
			set
			{
				AmountType__BackingField = value;
			}
		}

		private double Percent
		{
			get
			{
				return field;
			}
			set
			{
				field = value;
			}
		}

		public OperationType Operation
		{
			get
			{
				return Operation__BackingField;
			}
			private set
			{
				Operation__BackingField = value;
			}
		}

		public ulong Value
		{
			get
			{
				//IL_0537: Expected I8, but got Obj
				//IL_0073: Expected I, but got Obj
				//IL_02ff: Expected I, but got Obj
				//IL_00ab: Expected Obj, but got I
				//IL_00b4: Expected Obj, but got I4
				//IL_0337: Expected Obj, but got I
				//IL_0340: Expected Obj, but got I4
				//IL_020b: Expected Obj, but got I
				//IL_0214: Unknown result type (might be due to invalid IL or missing references)
				//IL_0219: Expected Obj, but got Unknown
				//IL_022f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0234: Expected Obj, but got Unknown
				//IL_0497: Expected Obj, but got I
				//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_04a5: Expected Obj, but got Unknown
				//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
				//IL_04c0: Expected Obj, but got Unknown
				//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c7: Expected Obj, but got Unknown
				//IL_034e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0353: Expected Obj, but got Unknown
				//IL_014e: Expected Obj, but got I
				//IL_03da: Expected Obj, but got I
				//IL_0190: Expected Obj, but got I
				//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a5: Expected Obj, but got Unknown
				//IL_041c: Expected Obj, but got I
				//IL_042c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0431: Expected Obj, but got Unknown
				//IL_05c7: Expected Obj, but got I4
				//IL_05d0: Expected Obj, but got I4
				//IL_0672: Expected Obj, but got I4
				//IL_067b: Expected Obj, but got I4
				//IL_05f6: Expected I8, but got Obj
				//IL_0693: Unknown result type (might be due to invalid IL or missing references)
				//IL_0698: Expected I8, but got Unknown
				//IL_027d: Expected Obj, but got I4
				//IL_0509: Expected Obj, but got I4
				//IL_0298: Expected Obj, but got I8
				//IL_0524: Expected Obj, but got I8
				if (!isInitialized)
				{
					isInitialized = true;
					ServicesInjector.Inject(this, InjectionMethod.Class);
				}
				if (AmountType__BackingField != OperationAmountType.PercentFromPlayersCurrencyAmount)
				{
					goto IL_02ac;
				}
				ICurrencyService currencyService = this.currencyService;
				if (this.currencyService != null)
				{
					nint num = (nint)currencyService;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r10_v6 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_00eb;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r10_v6 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+90]");
					object obj = 0;
					object obj2 = 0;
					while (true)
					{
						object obj3 = obj2 + obj2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v281 @ r8_v15+v284 @ rax_v47*8]");
						if (0 == (nint)typeof(ICurrencyService))
						{
							break;
						}
						obj2++;
						object obj4 = obj2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r10_v6 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
						if ((nint)obj4 < 0)
						{
							continue;
						}
						goto IL_00eb;
					}
					object obj5 = obj2 + obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v281 @ r8_v15+8+v384 @ rcx_v34*8]");
					object obj6 = (nint)0 + (nint)3;
					object obj7 = obj6 + 19;
					object obj8 = obj7 << 4;
					object obj9 = obj8 + num;
					goto IL_00fa;
				}
				goto IL_0529;
				IL_00fa:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v381 @ rax_v32] (should have been resolved before IL gen)");
				object obj10 = default;
				if (obj10 == null)
				{
					goto IL_02ac;
				}
				object obj11 = default;
				ulong result;
				if (obj11 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ stack_8_v6+10]");
					object obj12 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ stack_8_v6+10]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v164 @ rcx_v23+18]");
						nint num2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v164 @ rcx_v23+18]");
						object obj13 = num2 ^ 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v164 @ rcx_v23+18]");
						object obj14 = 0 & obj13;
						bool flag = (nint)obj14 < 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v164 @ rcx_v23+18]");
						bool flag2 = (nint)0 < (nint)0;
						if (!flag2)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rcx\"");
						}
						else
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rax\"");
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,xmm0\"");
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"mulsd xmm0,qword ptr [rdi+20h]\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"mulsd xmm0,qword ptr [182F53730h]\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
						bool flag3 = flag2 == flag;
						object obj15 = !flag3;
						object obj16 = 0;
						if (obj15 == null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm0,xmm1\"");
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
							bool flag4 = flag2 == flag;
							obj16 = 0;
							if (!flag4)
							{
								obj16 = -9223372036854775808L;
							}
						}
						bool flag5 = (long)obj16 > (long)value;
						result = (ulong)(long)obj16;
						if (!flag5)
						{
							goto IL_029d;
						}
						goto IL_069d;
					}
				}
				goto IL_0529;
				IL_00eb:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_00fa;
				IL_02ac:
				if (AmountType__BackingField != OperationAmountType.AddPercentFromPlayersCurrencyAmount)
				{
					goto IL_029d;
				}
				ICurrencyService currencyService2 = this.currencyService;
				if (this.currencyService != null)
				{
					nint num3 = (nint)currencyService2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ r9_v4 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_0377;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ r9_v4 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+90]");
					object obj17 = 0;
					object obj18 = 0;
					while (true)
					{
						object obj19 = obj18 + obj18;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v439 @ r8_v9+v444 @ rax_v23*8]");
						if (0 == (nint)typeof(ICurrencyService))
						{
							break;
						}
						obj18++;
						object obj20 = obj18;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ r9_v4 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
						if ((nint)obj20 < 0)
						{
							continue;
						}
						goto IL_0377;
					}
					object obj21 = obj18 + obj18;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v439 @ r8_v9+8+v505 @ rcx_v18*8]");
					object obj22 = (nint)0 + (nint)3;
					object obj23 = obj22 + 19;
					object obj24 = obj23 << 4;
					object obj25 = obj24 + num3;
					goto IL_0386;
				}
				goto IL_0529;
				IL_0529:
				NullReferenceException ex = new NullReferenceException();
				return (ulong)(long)ex;
				IL_069d:
				return result;
				IL_0377:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_0386;
				IL_0386:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v502 @ rax_v7] (should have been resolved before IL gen)");
				object obj26 = default;
				if (obj26 == null)
				{
					goto IL_029d;
				}
				object obj27 = default;
				if (obj27 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ stack_18_v4+10]");
					object obj28 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ stack_18_v4+10]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ rcx_v9+18]");
						nint num4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ rcx_v9+18]");
						object obj29 = num4 ^ 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ rcx_v9+18]");
						object obj30 = 0 & obj29;
						bool flag6 = (nint)obj30 < 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ rcx_v9+18]");
						bool flag7 = (nint)0 < (nint)0;
						if (!flag7)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rcx\"");
						}
						else
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rax\"");
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,xmm0\"");
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"mulsd xmm0,qword ptr [rdi+20h]\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"mulsd xmm0,qword ptr [182F53730h]\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
						bool flag8 = flag7 == flag6;
						object obj31 = !flag8;
						object obj32 = 0;
						if (obj31 == null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm0,xmm1\"");
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm1\"");
							bool flag9 = flag7 == flag6;
							obj32 = 0;
							if (!flag9)
							{
								obj32 = -9223372036854775808L;
							}
						}
						return (ulong)(long)(obj32 + value);
					}
				}
				goto IL_0529;
				IL_029d:
				result = value;
				goto IL_069d;
			}
		}

		public bool IsPositive
		{
			get
			{
				if (Operation__BackingField != OperationType.Add && Operation__BackingField != OperationType.Multiply)
				{
					return false;
				}
				return true;
			}
		}

		private void Construct(ICurrencyService currencyService)
		{
			this.currencyService = currencyService;
		}

		private void Initialize()
		{
			if (!isInitialized)
			{
				isInitialized = true;
				ServicesInjector.Inject(this, InjectionMethod.Class);
			}
		}
	}

	public List<PriceOperation> Operations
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

	public PriceOperations()
	{
		List<PriceOperation> list = new List<PriceOperation>();
		Operations__BackingField = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
