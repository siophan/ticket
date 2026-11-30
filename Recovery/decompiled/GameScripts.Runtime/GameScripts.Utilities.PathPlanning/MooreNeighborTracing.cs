using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.PathPlanning;

public static class MooreNeighborTracing
{
	private static readonly Vector2Int[] directions;

	public static List<Vector2Int> Trace(Color[] pixels, int width, int height, int startX, int startY, Color targetColor, bool[,] visited, float threshold)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0028: Expected Obj, but got I4
		//IL_0031: Expected Obj, but got I4
		//IL_0042: Expected Obj, but got I4
		//IL_08a3: Expected Obj, but got I
		//IL_0077: Expected Obj, but got I
		//IL_00e4: Expected Obj, but got I
		//IL_00b1: Expected VT, but got I4
		//IL_0132: Expected Obj, but got I
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected Obj, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected Obj, but got Unknown
		//IL_01ef: Expected Obj, but got I
		//IL_020b: Expected Obj, but got I4
		//IL_0219: Expected I, but got Obj
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Expected Obj, but got Unknown
		//IL_08b8: Expected Obj, but got I
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected Obj, but got Unknown
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Expected Obj, but got Unknown
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Expected Obj, but got Unknown
		//IL_07c3: Expected Obj, but got I4
		//IL_02a4: Expected Obj, but got I
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Expected Obj, but got Unknown
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Expected Obj, but got Unknown
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Expected Obj, but got Unknown
		//IL_0370: Expected Obj, but got I4
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Expected Obj, but got Unknown
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Expected Obj, but got Unknown
		//IL_03c9: Expected VT, but got I
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Expected Obj, but got Unknown
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Expected Obj, but got Unknown
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Expected Obj, but got Unknown
		//IL_081f: Expected Obj, but got I4
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Expected Obj, but got Unknown
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Expected VT, but got Unknown
		//IL_04cc: Invalid comparison between Obj and VT
		//IL_0510: Expected Obj, but got I
		//IL_056b: Expected Obj, but got I
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Expected Obj, but got Unknown
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Expected Obj, but got Unknown
		//IL_0753: Expected Obj, but got I4
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Expected Obj, but got Unknown
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Expected Obj, but got Unknown
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Expected Obj, but got Unknown
		List<Vector2Int> list = new List<Vector2Int>();
		object obj = 0;
		object obj2 = 0;
		object obj4 = default;
		object obj3 = obj4;
		object obj5 = 1;
		object obj6 = 0;
		int num = startX;
		object obj7 = 0;
		object obj9 = default;
		object obj8 = obj9;
		List<Vector2Int> list2 = list;
		int num2 = startX;
		int num3 = startX;
		object obj12 = default;
		object obj37 = default;
		object obj40 = default;
		object obj42 = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ rbx_v4 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ rbx_v4 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+10]");
			object obj10 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ rbx_v4 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
			object obj11 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ rbx_v4 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ rcx_v7+18]");
			if (num4 >= 0)
			{
				list2.AddWithResize((Vector2Int)num);
				obj3 = obj4;
				obj7 = obj6;
				obj8 = obj12;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ rbx_v4 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
				object obj13 = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ rbx_v4 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
				nint num5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ rcx_v7+18]");
				if (num5 >= 0)
				{
					break;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v557 @ r10_v8+10]");
			object obj14 = 0;
			if (num2 >= (nint)obj14)
			{
				break;
			}
			object obj15 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v342 @ rax_v10+10]");
			object obj16 = obj15 - 0;
			object obj17 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v342 @ rax_v10+10]");
			object obj18 = obj17 ^ 0;
			object obj19 = obj8 ^ obj16;
			object obj20 = obj18 & obj19;
			bool flag = (nint)obj20 < 0;
			bool flag2 = (nint)obj16 < 0;
			object obj21 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v342 @ rax_v10+10]");
			if ((nint)obj21 >= 0)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v342 @ rax_v10+10]");
			Color[] array = (Color[])((nint)0 * (nint)num2);
			object obj22 = obj3 + (object)array;
			_ = 1;
			object obj23 = 0;
			nint num6 = (nint)typeof(MooreNeighborTracing);
			object obj39;
			object obj36;
			while (true)
			{
				object obj24 = obj7 + obj23;
				object obj25 = obj24 & 0x80000007L;
				if (flag2 != flag)
				{
					object obj26 = obj25 - 1;
					object obj27 = obj26 | -8;
					obj25 = obj27 + 1;
				}
				if (obj2 == null)
				{
					obj2 = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v819 @ r8_v12 (Il2CppClass<GameScripts.Utilities.PathPlanning.MooreNeighborTracing>)+98]");
				object obj28 = 0;
				object obj29 = obj28;
				object obj30 = obj25;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rcx_v13+18]");
				if ((nint)obj30 >= 0)
				{
					break;
				}
				int num7 = num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rcx_v13+20+v131 @ r15_v7*8]");
				num2 = (int)((nint)num7 + (nint)0);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rcx_v13+20+v131 @ r15_v7*8]");
				object obj31 = (nint)0 >> 32;
				obj12 = obj31 + obj8;
				if (num2 >= 0 && num2 < width)
				{
					int num8 = num2 >> 32;
					bool flag3 = num8 < 0;
					num = num2;
					if (!flag3)
					{
						int num9 = num2 >> 32;
						bool flag4 = num9 >= height;
						num = num2;
						if (!flag4)
						{
							int num10 = num2 >> 32;
							object obj32 = width * num10;
							object obj33 = obj32 + num2;
							if ((nint)obj33 >= pixels.Length)
							{
								break;
							}
							object obj34 = obj33 + 2;
							object obj35 = obj34 + obj34;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [pixels @ rcx (UnityEngine.Color[])+v792 @ rax_v26*8]");
							Color color = (Color)0;
							obj36 = obj37;
							if (obj == null)
							{
								obj = 1;
							}
							object obj38 = color - obj36;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
							obj39 = obj38 & 0;
							bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj40) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj39);
							num = num2;
							array = pixels;
							if (!flag5)
							{
								object obj41 = obj42 - obj42;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
								object obj43 = obj41 & 0;
								bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj40) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj43);
								obj39 = obj42;
								num = num2;
								array = pixels;
								if (!flag6)
								{
									object obj44 = obj42 - obj42;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
									obj43 = obj44 & 0;
									bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj40) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj43);
									obj39 = obj42;
									num = num2;
									array = pixels;
									if (!flag7)
									{
										object obj45 = obj42 - obj42;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
										color = (Color)(obj45 & 0);
										bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj40) < System.Runtime.CompilerServices.Unsafe.As<Color, UIntPtr>(ref color);
										obj39 = obj42;
										obj36 = obj42;
										num = num2;
										array = pixels;
										if (!flag8)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ stack_38+10]");
											object obj46 = 0;
											if (num2 >= (nint)obj46)
											{
												break;
											}
											object obj47 = obj12;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v344 @ rax_v29+10]");
											if ((nint)obj47 >= 0)
											{
												break;
											}
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v344 @ rax_v29+10]");
											array = (Color[])((nint)0 * (nint)num2);
											object obj48 = obj4 + (object)array;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ rbx_v9+20+v677 @ rax_v30]");
											bool flag9 = (nint)0 == 0;
											obj39 = obj42;
											obj36 = obj42;
											obj3 = obj4;
											num = num2;
											if (flag9)
											{
												object obj49 = obj25 + 6;
												obj7 = obj49 & 0x80000007L;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ rbx_v9+20+v677 @ rax_v30]");
												bool flag10 = (nint)0 >= (nint)0;
												obj6 = obj7;
												if (!flag10)
												{
													object obj50 = obj7 - 1;
													object obj51 = obj50 | -8;
													obj7 = obj51 + 1;
													obj6 = obj7;
												}
												if (obj5 != null || num2 != startX)
												{
													goto IL_0732;
												}
												int num11 = num2 >> 32;
												int num12 = startX >> 32;
												if (num11 != num12)
												{
													goto IL_0732;
												}
												goto IL_0778;
											}
										}
									}
								}
							}
						}
					}
				}
				obj23++;
				object obj52 = obj23 - 8;
				object obj53 = obj23 ^ 8;
				object obj54 = obj23 ^ obj52;
				object obj55 = obj53 & obj54;
				flag = (nint)obj55 < 0;
				flag2 = (nint)obj52 < 0;
				if ((nint)obj23 < 8)
				{
					obj7 = obj6;
					num2 = num3;
					continue;
				}
				goto IL_0778;
				IL_0778:
				return list;
			}
			break;
			IL_0732:
			obj39 = obj42;
			obj36 = obj42;
			obj3 = obj4;
			obj5 = 0;
			num = num2;
			obj8 = obj12;
			list2 = list;
			num3 = num2;
		}
		return (List<Vector2Int>)(object)new IndexOutOfRangeException();
	}

	static MooreNeighborTracing()
	{
		//IL_006e: Expected I, but got Obj
		//IL_007e: Expected Obj, but got I
		Vector2Int[] array = new Vector2Int[8];
		_ = 4294967295L;
		_ = -1;
		_ = 0;
		_ = 1;
		_ = 1;
		_ = 1;
		_ = 0;
		_ = 4294967295L;
		nint num = (nint)typeof(MooreNeighborTracing);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ rax_v13 (Il2CppClass<GameScripts.Utilities.PathPlanning.MooreNeighborTracing>)+98]");
		object obj = 0;
		obj = array;
	}
}
