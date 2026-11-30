using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Effects;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.TicketScanners.Common;

public class TicketScannerConfig : ScriptableObject, IConfig
{
	[Serializable]
	public class ScanMultiplier
	{
		private int Multiplier__BackingField = 1;

		private float Weight__BackingField = 1f;

		private bool IsJackpot__BackingField;

		public int Multiplier
		{
			get
			{
				return Multiplier__BackingField;
			}
			private set
			{
				Multiplier__BackingField = value;
			}
		}

		public float Weight
		{
			get
			{
				return Weight__BackingField;
			}
			private set
			{
				Weight__BackingField = value;
			}
		}

		public bool IsJackpot
		{
			get
			{
				return IsJackpot__BackingField;
			}
			private set
			{
				IsJackpot__BackingField = value;
			}
		}

		public ScanMultiplier()
		{
		}

		public ScanMultiplier(int multiplier, float weight, bool isJackpot)
		{
			Weight__BackingField = weight;
			Multiplier__BackingField = multiplier;
			IsJackpot__BackingField = isJackpot;
		}
	}

	private ScanMultiplier[] Multipliers__BackingField;

	private float JackpotWeight__BackingField;

	private readonly List<ItemWithProbability<int>> rollCandidates;

	public int QueueCapacity
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 3;

	public float ScanDuration
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 2f;

	public ScanMultiplier[] Multipliers
	{
		get
		{
			return Multipliers__BackingField;
		}
		private set
		{
			Multipliers__BackingField = value;
		}
	}

	public float MultiplierLockDuration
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

	public float ReelSpinDuration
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

	public float JackpotWeight
	{
		get
		{
			return JackpotWeight__BackingField;
		}
		private set
		{
			JackpotWeight__BackingField = value;
		}
	}

	public SoundId JackpotPaidOutSound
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

	public EffectId JackpotPaidOutEffect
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

	public ScanMultiplier[] BuildFaces(int jackpotMultiplier, int faceMultiplier)
	{
		//IL_01c5: Expected Obj, but got I4
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected I4, but got Unknown
		//IL_020c: Expected I4, but got Obj
		//IL_0228: Expected Obj, but got I4
		//IL_0231: Expected Obj, but got I4
		//IL_0248: Expected I4, but got Obj
		//IL_0099: Expected I4, but got Obj
		//IL_00de: Expected Obj, but got I
		//IL_00ff: Expected I4, but got Obj
		//IL_05de: Expected I, but got Obj
		//IL_05ee: Expected Obj, but got I
		//IL_03c2: Expected Obj, but got I
		//IL_062d: Expected Obj, but got I4
		//IL_0734: Expected Obj, but got I
		//IL_02eb: Expected Obj, but got I
		//IL_032f: Invalid comparison between I4 and F4
		//IL_041e: Expected I, but got Obj
		//IL_0359: Expected F4, but got I4
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Expected Obj, but got Unknown
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Expected Obj, but got Unknown
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Expected Obj, but got Unknown
		//IL_04e9: Expected I4, but got Obj
		ScanMultiplier scanMultiplier = (ScanMultiplier)(object)Multipliers__BackingField;
		bool flag = Multipliers__BackingField == null;
		int num = 1;
		int num2 = jackpotMultiplier;
		IntPtr intPtr = default;
		bool flag2 = (byte)(nint)intPtr != 0;
		ScanMultiplier scanMultiplier2 = (ScanMultiplier)(object)Multipliers__BackingField;
		if (!flag)
		{
			num = 1;
			int num3 = 0;
			int num4 = 0;
			int num5 = 1;
			int num6 = 1;
			scanMultiplier2 = (ScanMultiplier)(object)Multipliers__BackingField;
			int num14 = default;
			object obj5 = default;
			ScanMultiplier scanMultiplier5 = default;
			object obj7 = default;
			object obj8 = default;
			while (true)
			{
				if (num6 < (scanMultiplier.IsJackpot__BackingField ? 1 : 0))
				{
					int num7 = num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v2 (GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier)+18]");
					if ((nint)num7 < (nint)0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v2 (GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier)+20+v114 @ r10_v6 (System.Int32)*8]");
						num2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v2 (GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier)+20+v114 @ r10_v6 (System.Int32)*8]");
						bool flag3 = (nint)0 == 0;
						flag2 = (byte)(int)Multipliers__BackingField != 0;
						if (flag3)
						{
							break;
						}
						int num8 = num3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v2 (GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier)+18]");
						if ((nint)num8 < (nint)0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v2 (GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier)+20+v111 @ r11_v6 (System.Int32)*8]");
							scanMultiplier2 = (ScanMultiplier)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v2 (GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier)+20+v111 @ r11_v6 (System.Int32)*8]");
							bool flag4 = (nint)0 == 0;
							flag2 = (byte)(int)Multipliers__BackingField != 0;
							if (flag4)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ rdx_v3 (System.Int32)+10]");
							bool flag5 = (nint)0 < (nint)scanMultiplier2.Multiplier__BackingField;
							int num9 = num;
							if (!flag5)
							{
								num9 = num3;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ rdx_v3 (System.Int32)+10]");
							bool flag6 = (nint)0 < (nint)scanMultiplier2.Multiplier__BackingField;
							int num10 = num5;
							if (!flag6)
							{
								num10 = num4;
							}
							num++;
							num5++;
							num3 = num9;
							num4 = num10;
							num6 = num;
							continue;
						}
					}
					goto IL_06c1;
				}
				int num11 = jackpotMultiplier ^ jackpotMultiplier;
				int num12 = jackpotMultiplier & num11;
				bool flag7 = num12 < 0;
				bool flag8 = jackpotMultiplier < 0;
				bool flag9 = jackpotMultiplier == 0;
				bool flag10 = flag8 == flag7;
				bool flag11 = !flag9;
				object obj = flag11 & flag10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v2 (GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier)+18]");
				num2 = obj + 0;
				ScanMultiplier[] array = new ScanMultiplier[num2];
				ScanMultiplier[] array2 = Multipliers__BackingField;
				bool flag12 = Multipliers__BackingField == null;
				flag2 = (byte)(int)Multipliers__BackingField != 0;
				scanMultiplier2 = null;
				if (flag12)
				{
					break;
				}
				object obj2 = 32;
				object obj3 = 0;
				ScanMultiplier scanMultiplier3 = null;
				num2 = num3;
				flag2 = (byte)(int)Multipliers__BackingField != 0;
				scanMultiplier2 = null;
				while ((nint)scanMultiplier2 < array2.Length)
				{
					float num13;
					if (jackpotMultiplier > 0 && (nint)obj3 == num2)
					{
						ScanMultiplier[] array3 = Multipliers__BackingField;
						if (Multipliers__BackingField == null)
						{
							goto end_IL_0700;
						}
						if ((nint)scanMultiplier3 >= array3.Length)
						{
							goto IL_06c1;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rax_v35 (ScanMultiplier[])+v89 @ r15_v6]");
						scanMultiplier2 = (ScanMultiplier)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rax_v35 (ScanMultiplier[])+v89 @ r15_v6]");
						if ((nint)0 == 0)
						{
							goto end_IL_0700;
						}
						num13 = scanMultiplier2.Weight__BackingField - JackpotWeight__BackingField;
						bool flag13 = !(0f > num13);
						ScanMultiplier[] array4 = Multipliers__BackingField;
						if (!flag13)
						{
							num13 = 0f;
							array4 = Multipliers__BackingField;
						}
					}
					else
					{
						ScanMultiplier[] array4 = Multipliers__BackingField;
						if (Multipliers__BackingField == null)
						{
							goto end_IL_0700;
						}
						if ((nint)scanMultiplier3 >= array4.Length)
						{
							goto IL_06c1;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v673 @ rax_v25 (ScanMultiplier[])+v89 @ r15_v6]");
						scanMultiplier2 = (ScanMultiplier)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v673 @ rax_v25 (ScanMultiplier[])+v89 @ r15_v6]");
						if ((nint)0 == 0)
						{
							goto end_IL_0700;
						}
						num13 = scanMultiplier2.Weight__BackingField;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ r15_v6+v673 @ rax_v25 (ScanMultiplier[])]");
					object obj4 = 0;
					ScanMultiplier scanMultiplier4 = new ScanMultiplier(num14, num13, isJackpot: false);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v685 @ rbx_v11+10]");
					num14 = (int)((nint)0 * (nint)faceMultiplier);
					bool flag14 = array == null;
					float num15 = num13;
					num2 = num14;
					flag2 = false;
					scanMultiplier2 = scanMultiplier4;
					if (flag14)
					{
						goto end_IL_0700;
					}
					if (scanMultiplier4 != null)
					{
						nint num16 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v700 @ rdx_v23 (Il2CppClass<ScanMultiplier[]>)+40]");
						num2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						bool flag15 = obj5 == null;
						num15 = num13;
						flag2 = false;
						scanMultiplier2 = scanMultiplier4;
						if (flag15)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							throw scanMultiplier5;
						}
					}
					if ((nint)scanMultiplier3 < array.Length)
					{
						array2 = Multipliers__BackingField;
						scanMultiplier3 = (ScanMultiplier)(scanMultiplier3 + 1);
						obj3++;
						obj2 += 8;
						bool flag16 = Multipliers__BackingField == null;
						num15 = num13;
						num2 = (int)scanMultiplier4;
						flag2 = false;
						scanMultiplier2 = scanMultiplier3;
						if (flag16)
						{
							goto end_IL_0700;
						}
						num15 = num13;
						num2 = num3;
						flag2 = false;
						scanMultiplier2 = scanMultiplier3;
						continue;
					}
					goto IL_06c1;
				}
				if (jackpotMultiplier > 0)
				{
					if (array == null)
					{
						break;
					}
					ScanMultiplier scanMultiplier6 = new ScanMultiplier();
					scanMultiplier6.Multiplier__BackingField = 1;
					scanMultiplier6.Weight__BackingField = 1f;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					int num17 = jackpotMultiplier * faceMultiplier;
					scanMultiplier6.Weight__BackingField = JackpotWeight__BackingField;
					scanMultiplier6.IsJackpot__BackingField = true;
					scanMultiplier6.Multiplier__BackingField = num17;
					nint num18 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v656 @ rdx_v16 (Il2CppClass<ScanMultiplier[]>)+40]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag17 = obj7 == null;
					ScanMultiplier scanMultiplier7 = scanMultiplier6;
					if (flag17)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						throw obj8;
					}
					object obj9 = array.Length - 1;
					if ((nint)obj9 >= array.Length)
					{
						goto IL_06c1;
					}
					array[obj9] = scanMultiplier6;
				}
				return array;
				IL_06c1:
				return (ScanMultiplier[])(object)new IndexOutOfRangeException();
				continue;
				end_IL_0700:
				break;
			}
		}
		throw new NullReferenceException();
	}

	public int RollFaceIndex(IReadOnlyList<ScanMultiplier> faces)
	{
		//IL_0098: Expected I, but got Obj
		//IL_00d0: Expected Obj, but got I
		//IL_03e5: Expected Obj, but got I4
		//IL_015a: Expected I, but got Obj
		//IL_02ad: Expected Obj, but got I4
		//IL_02c3: Expected Obj, but got I
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Expected Obj, but got Unknown
		//IL_0192: Expected Obj, but got I
		//IL_0205: Expected F4, but got I
		//IL_041c: Expected Obj, but got I4
		//IL_02f0: Expected Obj, but got I4
		//IL_0306: Expected Obj, but got I
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Expected Obj, but got Unknown
		//IL_0454: Expected I4, but got Obj
		//IL_0293: Expected F4, but got I
		//IL_039b: Expected F4, but got I
		List<ItemWithProbability<int>> list = rollCandidates;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		int num = 0;
		int num2 = 0;
		object obj7 = default;
		int num10 = default;
		while (true)
		{
			nint num3 = (nint)faces;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0110;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+90]");
			object obj = 0;
			int num4 = 0;
			while (true)
			{
				object obj2 = num4 + num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v279 @ r8_v18+v282 @ rax_v33*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<ScanMultiplier>))
				{
					break;
				}
				num4++;
				int num5 = num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+126]");
				if ((nint)num5 < (nint)0)
				{
					continue;
				}
				goto IL_0110;
			}
			object obj3 = num4 + num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v279 @ r8_v18+8+v340 @ rcx_v28*8]");
			object obj4 = (nint)0 + (nint)19;
			object obj5 = obj4 << 4;
			object obj6 = obj5 + num3;
			goto IL_011f;
			IL_011f:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v337 @ rax_v8] (should have been resolved before IL gen)");
			List<ItemWithProbability<int>> list2 = rollCandidates;
			if (num < (nint)obj7)
			{
				nint num6 = (nint)faces;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v5 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_01d2;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v5 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+90]");
				object obj8 = 0;
				int num7 = 0;
				while (true)
				{
					object obj9 = num7 + num7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v417 @ r8_v15+v420 @ rax_v24*8]");
					if (0 == (nint)typeof(IReadOnlyList<ScanMultiplier>))
					{
						break;
					}
					num7++;
					int num8 = num7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v5 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+126]");
					if ((nint)num8 < (nint)0)
					{
						continue;
					}
					goto IL_01d2;
				}
				object obj10 = num7 + num7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v417 @ r8_v15+8+v478 @ rcx_v22*8]");
				object obj11 = (nint)0 + (nint)19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + num6;
				goto IL_01e1;
			}
			ItemWithProbability<int> itemWithProbability = RandomExtensions.ReturnRandom(rollCandidates);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rax_v10 (GameScripts.Utilities.Extensions.ItemWithProbability`1<System.Int32>)+10]");
			return 0;
			IL_01e1:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v475 @ rax_v12] (should have been resolved before IL gen)");
			int item = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rax_v13+14]");
			ItemWithProbability<int> itemWithProbability2 = new ItemWithProbability<int>(item, 0f);
			int version2 = list2._version + 1;
			list2._version = version2;
			ItemWithProbability<int>[] items = list2._items;
			float num9;
			if (list2._size >= items.Length)
			{
				((List<System.__Canon>)(object)rollCandidates).AddWithResize((System.__Canon)(object)itemWithProbability2);
				num2++;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rax_v13+14]");
				num9 = 0f;
				num = num2;
				continue;
			}
			int size = list2._size + 1;
			list2._size = size;
			if (list2._size >= items.Length)
			{
				break;
			}
			items[num10] = itemWithProbability2;
			num2++;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rax_v13+14]");
			num9 = 0f;
			num = num2;
			continue;
			IL_01d2:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_01e1;
			IL_0110:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_011f;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (int)ex;
	}

	private int FindSmallestFaceIndex()
	{
		//IL_0114: Expected I4, but got Obj
		ScanMultiplier[] array = Multipliers__BackingField;
		ScanMultiplier[] array2 = Multipliers__BackingField;
		int num = 0;
		int num2 = 1;
		int num3 = 1;
		int num4 = 1;
		int num5 = 0;
		while (true)
		{
			if (num3 < array.Length)
			{
				if (num4 >= array2.Length)
				{
					break;
				}
				ScanMultiplier scanMultiplier = array2[num2];
				if (num5 >= array2.Length)
				{
					break;
				}
				ScanMultiplier scanMultiplier2 = array2[num];
				bool flag = scanMultiplier.Multiplier__BackingField < scanMultiplier2.Multiplier__BackingField;
				int num6 = num2;
				if (!flag)
				{
					num6 = num;
				}
				bool flag2 = scanMultiplier.Multiplier__BackingField < scanMultiplier2.Multiplier__BackingField;
				int num7 = num4;
				if (!flag2)
				{
					num7 = num5;
				}
				num4++;
				num2++;
				num = num6;
				num3 = num4;
				num5 = num7;
				continue;
			}
			return num5;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (int)ex;
	}

	public TicketScannerConfig()
	{
		//IL_0020: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ rcx_v4 (Il2CppClass<System.EmptyArray`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+98]");
		Multipliers__BackingField = (ScanMultiplier[])0;
		MultiplierLockDuration__BackingField = 0.4f;
		ReelSpinDuration__BackingField = 2f;
		JackpotWeight__BackingField = 1f;
		rollCandidates = new List<ItemWithProbability<int>>();
		base._002Ector();
	}
}
