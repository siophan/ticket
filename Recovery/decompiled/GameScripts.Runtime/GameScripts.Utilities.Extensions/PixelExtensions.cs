using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class PixelExtensions
{
	private static readonly Vector2Int[] Directions;

	public static List<Vector2Int> FindOutlinePixelsInOrder(HashSet<Vector2Int> pixels, float simplifyTolerance)
	{
		//IL_008d: Expected Obj, but got I
		//IL_00cf: Expected Obj, but got I
		//IL_00ec: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0181: Expected Obj, but got I
		//IL_01a3: Expected Obj, but got I
		//IL_01c0: Expected Obj, but got I
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		//IL_06e9: Expected Obj, but got VT
		//IL_06f2: Expected Obj, but got I4
		//IL_0703: Expected Obj, but got I4
		//IL_0797: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Expected Obj, but got Unknown
		//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Expected Obj, but got Unknown
		//IL_07d3: Expected Obj, but got I4
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Expected Obj, but got Unknown
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected Obj, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected Obj, but got Unknown
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected Obj, but got Unknown
		//IL_071e: Expected I, but got Obj
		//IL_072e: Expected Obj, but got I
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Expected Obj, but got Unknown
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Expected Obj, but got Unknown
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Expected Obj, but got Unknown
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Expected VT, but got Unknown
		//IL_0298: Expected Obj, but got I
		//IL_03bf: Expected Obj, but got VT
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Expected Obj, but got Unknown
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Expected Obj, but got Unknown
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected Obj, but got Unknown
		//IL_03f9: Expected Obj, but got VT
		//IL_044a: Expected Obj, but got VT
		//IL_050b: Expected Obj, but got VT
		//IL_0518: Expected Obj, but got VT
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Expected Obj, but got Unknown
		//IL_0490: Invalid comparison between Obj and F4
		//IL_0585: Expected Obj, but got VT
		//IL_0614: Expected Obj, but got I
		//IL_062a: Expected Obj, but got I
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Expected Obj, but got Unknown
		if (pixels != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [pixels @ rcx (System.Collections.Generic.HashSet`1<UnityEngine.Vector2Int>)+20]");
			if ((nint)0 != 0)
			{
				List<Vector2Int> list = new List<Vector2Int>();
				Vector2Int vector2Int = _003CFindOutlinePixelsInOrder_003Eg__FindStartPixel_007C1_0(pixels);
				if (list != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+1C]");
					_ = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+10]");
					object obj = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+10]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
						nint num = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ rdx_v5+18]");
						object obj2 = num - 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
						nint num2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ rdx_v5+18]");
						object obj3 = num2 ^ 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
						object obj4 = 0 ^ obj2;
						object obj5 = obj3 & obj4;
						bool flag = (nint)obj5 < 0;
						bool flag2 = (nint)obj2 < 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
						nint num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ rdx_v5+18]");
						if (num3 >= 0)
						{
							list.AddWithResize(vector2Int);
						}
						else
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
							object obj6 = (nint)0 + (nint)1;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
							nint num4 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ rdx_v5+18]");
							object obj7 = num4 - 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
							nint num5 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ rdx_v5+18]");
							object obj8 = num5 ^ 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
							object obj9 = 0 ^ obj7;
							object obj10 = obj8 & obj9;
							flag = (nint)obj10 < 0;
							flag2 = (nint)obj7 < 0;
						}
						object obj11 = vector2Int >> 32;
						object obj12 = 0;
						float num6 = simplifyTolerance;
						object obj13 = 2;
						Vector2Int vector2Int2 = vector2Int;
						object obj26 = default;
						object obj35 = default;
						while (true)
						{
							IL_078e:
							object obj14 = obj13 + 6;
							object obj15 = obj14 & 0x80000007L;
							if (flag2 != flag)
							{
								object obj16 = obj15 - 1;
								object obj17 = obj16 | -8;
								obj15 = obj17 + 1;
							}
							object obj18 = 0;
							while (true)
							{
								object obj19 = obj18 + obj15;
								obj13 = obj19 & 0x80000007L;
								if (flag2 != flag)
								{
									object obj20 = obj13 - 1;
									object obj21 = obj20 | -8;
									obj13 = obj21 + 1;
								}
								nint num7 = (nint)typeof(PixelExtensions);
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v570 @ rax_v18 (Il2CppClass<GameScripts.Utilities.Extensions.PixelExtensions>)+98]");
								object obj22 = 0;
								object obj23 = obj22;
								if (obj22 == null)
								{
									break;
								}
								Vector2Int vector2Int3 = vector2Int2;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ rax_v19+20+v473 @ r14_v3*8]");
								Vector2Int vector2Int4 = vector2Int3 + 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ rax_v19+20+v473 @ r14_v3*8]");
								object obj24 = (nint)0 >> 32;
								object obj25 = obj24 + obj26;
								if (!pixels.Contains(vector2Int4))
								{
									obj18++;
									object obj27 = obj18 - 8;
									object obj28 = obj18 ^ 8;
									object obj29 = obj18 ^ obj27;
									object obj30 = obj28 & obj29;
									flag = (nint)obj30 < 0;
									flag2 = (nint)obj27 < 0;
									if ((nint)obj18 < 8)
									{
										continue;
									}
								}
								else
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
									Vector2Int vector2Int5;
									if ((nint)0 < (nint)2)
									{
										list.Add(vector2Int4);
										vector2Int5 = vector2Int4;
									}
									else
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
										int index = (int)(-2);
										Vector2Int vector2Int6 = list.get_Item(index);
										object obj31 = vector2Int6 >> 32;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
										int index2 = (int)(-1);
										Vector2Int vector2Int7 = list.get_Item(index2);
										object obj32 = vector2Int7 >> 32;
										object obj33 = obj25 - obj32;
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AE7860");
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
										int index3 = (int)(-1);
										Vector2Int vector2Int8 = list.get_Item(index3);
										object obj34 = vector2Int8 >> 32;
										num6 = (float)obj34 - (float)obj31;
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AE7860");
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804C31F0");
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
										int index4 = (int)(-1);
										if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj35) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)simplifyTolerance))
										{
											list.set_Item(index4, vector2Int4);
											obj12 = obj35;
											vector2Int5 = vector2Int4;
										}
										else
										{
											Vector2Int vector2Int9 = list.get_Item(index4);
											list.Add(vector2Int4);
											obj12 = obj35;
											vector2Int5 = vector2Int4;
										}
									}
									object obj36 = vector2Int5 - vector2Int;
									object obj37 = vector2Int5 ^ vector2Int;
									object obj38 = vector2Int5 ^ obj36;
									object obj39 = obj37 & obj38;
									flag = (nint)obj39 < 0;
									flag2 = (nint)obj36 < 0;
									bool flag3 = vector2Int5 != vector2Int;
									vector2Int2 = vector2Int4;
									if (flag3)
									{
										goto IL_078e;
									}
									object obj40 = vector2Int4 >> 32;
									object obj41 = obj40 - obj11;
									object obj42 = obj40 ^ obj11;
									object obj43 = obj40 ^ obj41;
									object obj44 = obj42 & obj43;
									flag = (nint)obj44 < 0;
									flag2 = (nint)obj41 < 0;
									bool flag4 = obj40 != obj11;
									vector2Int2 = vector2Int4;
									if (flag4)
									{
										goto IL_078e;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
									object obj45 = -3;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
									object obj46 = (nint)0 ^ (nint)3;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
									object obj47 = 0 ^ obj45;
									object obj48 = obj46 & obj47;
									flag = (nint)obj48 < 0;
									flag2 = (nint)obj45 < 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
									bool flag5 = (nint)0 < (nint)3;
									vector2Int2 = vector2Int4;
									if (flag5)
									{
										goto IL_078e;
									}
								}
								return list;
							}
							break;
						}
					}
				}
				return (List<Vector2Int>)(object)new NullReferenceException();
			}
		}
		return new List<Vector2Int>();
	}

	public static Dictionary<Vector2Int, Color32> FindPixels(Color32[] texture, HashSet<Vector2Int> pixelsPositionsMask, Color32 targetPixelColor, int textureWidth)
	{
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected VT, but got I4
		//IL_006f: Expected Obj, but got I
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_00bf: Expected I, but got Obj
		//IL_01f3: Invalid comparison between I and VT
		//IL_00db: Expected Obj, but got I4
		//IL_00e9: Expected I, but got Obj
		//IL_0189: Expected VT, but got I
		//IL_0189: Expected VT, but got I
		//IL_019f: Expected VT, but got I
		Dictionary<Vector2Int, Color32> dictionary = new Dictionary<Vector2Int, Color32>();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818E97E0");
		int num = textureWidth;
		object obj = 0;
		Color32 color = (Color32)0;
		HashSet<Vector2Int>.Enumerator enumerator = default;
		object obj3 = default;
		object obj4 = default;
		object obj5 = default;
		object obj6 = default;
		object obj7 = default;
		object obj8 = default;
		while (true)
		{
			if (enumerator.MoveNext())
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rax_v14+10]");
				nint num2 = (nint)0 >> 32;
				if (texture != null)
				{
					Dictionary<Vector2Int, Color32> dictionary2 = (Dictionary<Vector2Int, Color32>)(num2 * textureWidth);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rax_v14+10]");
					object obj2 = 0 + dictionary2;
					if ((nint)obj2 < texture.Length)
					{
						bool flag = obj != null;
						num2 = (nint)dictionary2;
						if (!flag)
						{
							obj = 1;
							num2 = (nint)typeof(ColorExtensions);
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [texture @ rcx (UnityEngine.Color32[])+20+v108 @ rdx_v10*4]");
						if ((object)0 == (object)targetPixelColor && obj3 == obj4 && obj5 == obj6 && obj7 == obj8)
						{
							if (dictionary == null)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rax_v14+10]");
							nint num3 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [texture @ rcx (UnityEngine.Color32[])+20+v108 @ rdx_v10*4]");
							dictionary.Add((Vector2Int)num3, (Color32)0);
							num = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [texture @ rcx (UnityEngine.Color32[])+20+v108 @ rdx_v10*4]");
							color = (Color32)0;
						}
						continue;
					}
					throw new IndexOutOfRangeException();
				}
				throw new NullReferenceException();
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			return dictionary;
		}
		throw new NullReferenceException();
	}

	public static void FindPixelsNonAlloc(Color32[] texture, HashSet<Vector2Int> pixelsPositionsMask, Dictionary<Vector2Int, Color32> foundPixels, Color32 targetPixelColor, int textureWidth)
	{
		//IL_0030: Expected Obj, but got I4
		//IL_0039: Expected VT, but got I4
		//IL_0054: Expected Obj, but got I
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_01a1: Invalid comparison between I and VT
		//IL_00c6: Expected Obj, but got I4
		//IL_0149: Expected VT, but got I
		//IL_0149: Expected VT, but got I
		//IL_014f: Expected VT, but got I
		//IL_015f: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1816A5440");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818E97E0");
		Color32 color = targetPixelColor;
		object obj = 0;
		Color32 color2 = (Color32)0;
		HashSet<Vector2Int>.Enumerator enumerator = default;
		object obj4 = default;
		object obj6 = default;
		object obj7 = default;
		object obj8 = default;
		object obj9 = default;
		object obj10 = default;
		object obj11 = default;
		while (true)
		{
			if (enumerator.MoveNext())
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ rax_v6+10]");
				object obj2 = (nint)0 >> 32;
				if (texture == null)
				{
					break;
				}
				object obj3 = obj2 * obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ rax_v6+10]");
				object obj5 = 0 + obj3;
				if (obj == null)
				{
					obj = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [texture @ rcx (UnityEngine.Color32[])+20+v204 @ rdx_v9*4]");
				if ((object)0 == (object)targetPixelColor && obj6 == obj7 && obj8 == obj9 && obj10 == obj11)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ rax_v6+10]");
					nint num = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [texture @ rcx (UnityEngine.Color32[])+20+v204 @ rdx_v9*4]");
					foundPixels.Add((Vector2Int)num, (Color32)0);
					color = (Color32)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [texture @ rcx (UnityEngine.Color32[])+20+v204 @ rdx_v9*4]");
					color2 = (Color32)0;
				}
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			return;
		}
		throw new NullReferenceException();
	}

	public static void FindPixelsPositionsNonAlloc(Color32[] texture, HashSet<Vector2Int> pixelsPositionsMask, HashSet<Vector2Int> foundPixels, Color32 targetPixelColor, int textureWidth)
	{
		//IL_0028: Expected Obj, but got I4
		//IL_002d: Expected I, but got Obj
		//IL_0048: Expected Obj, but got I
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		//IL_017d: Invalid comparison between I and VT
		//IL_00ba: Expected Obj, but got I4
		//IL_0131: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818FF890");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818E97E0");
		object obj = 0;
		nint num = unchecked((nint)null);
		HashSet<Vector2Int>.Enumerator enumerator = default;
		object obj4 = default;
		object obj6 = default;
		object obj7 = default;
		object obj8 = default;
		object obj9 = default;
		object obj10 = default;
		object obj11 = default;
		while (true)
		{
			if (enumerator.MoveNext())
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v137 @ rax_v6+10]");
				object obj2 = (nint)0 >> 32;
				if (texture == null)
				{
					break;
				}
				object obj3 = obj2 * obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v137 @ rax_v6+10]");
				object obj5 = 0 + obj3;
				if (obj == null)
				{
					obj = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [texture @ rcx (UnityEngine.Color32[])+20+v200 @ rdx_v9*4]");
				if ((object)0 == (object)targetPixelColor && obj6 == obj7 && obj8 == obj9 && obj10 == obj11)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v137 @ rax_v6+10]");
					bool flag = foundPixels.Add((Vector2Int)0);
					num = 0;
				}
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			return;
		}
		throw new NullReferenceException();
	}

	public static void FindPixelsPositionsNonAlloc(Color32[] texture, Vector2Int[] pixelsPositionsMask, HashSet<Vector2Int> foundPixels, Color32 targetPixelColor, int textureWidth)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_002b: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_003e: Expected Obj, but got I4
		//IL_0151: Invalid comparison between I and VT
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_009e: Expected Obj, but got I4
		//IL_010d: Expected VT, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818FF890");
		object obj = pixelsPositionsMask + 32;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		object obj7 = default;
		object obj9 = default;
		object obj10 = default;
		object obj11 = default;
		object obj12 = default;
		object obj13 = default;
		object obj14 = default;
		while ((nint)obj4 < pixelsPositionsMask.Length)
		{
			object obj5 = obj >> 32;
			object obj6 = obj5 * obj7;
			object obj8 = obj6 + obj;
			if (obj2 == null)
			{
				obj2 = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [texture @ rcx (UnityEngine.Color32[])+20+v217 @ rcx_v9*4]");
			if ((object)0 == (object)targetPixelColor && obj9 == obj10 && obj11 == obj12 && obj13 == obj14)
			{
				bool flag = foundPixels.Add((Vector2Int)obj);
			}
			obj3++;
			obj += 8;
			obj4 = obj3;
		}
	}

	public static HashSet<Vector2Int> FindPixelsPositions(Color32[] texture, Vector3[] worldSpacePolygon, Color32 targetPixelColor, Renderer renderer, int textureWidth, int textureHeight)
	{
		//IL_0057: Expected Obj, but got I4
		//IL_0060: Expected Obj, but got I4
		//IL_0069: Expected Obj, but got I4
		//IL_007b: Expected Obj, but got I4
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected Obj, but got Unknown
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected Obj, but got Unknown
		//IL_022a: Invalid comparison between I and VT
		//IL_00fb: Expected Obj, but got I4
		//IL_016d: Expected VT, but got Obj
		int num = default;
		int num2 = default;
		Vector2Int[] array = ConvertPolygonToTextureSpace(worldSpacePolygon, renderer, num, num2);
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		if (num2 > 0)
		{
			object obj = 0;
			object obj2 = 0;
			object obj3 = 0;
			int num3 = num;
			object obj4 = 0;
			Vector2Int[] polygon = array;
			Vector2 point = default;
			object obj7 = default;
			object obj8 = default;
			object obj9 = default;
			object obj10 = default;
			object obj11 = default;
			object obj12 = default;
			bool flag2;
			do
			{
				if (num3 > 0)
				{
					Vector3[] array2 = null;
					do
					{
						if (GeometryExtensions.IsPointInPolygon(point, polygon))
						{
							object obj5 = obj2 + (object)array2;
							if ((nint)obj5 >= texture.Length)
							{
								return (HashSet<Vector2Int>)(object)new IndexOutOfRangeException();
							}
							object obj6 = obj2 + (object)array2;
							if (obj == null)
							{
								obj = 1;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [texture @ rcx (UnityEngine.Color32[])+20+v450 @ rax_v22*4]");
							if ((object)0 == (object)targetPixelColor && obj7 == obj8 && obj9 == obj10 && obj11 == obj12)
							{
								bool flag = hashSet.Add((Vector2Int)array2);
							}
							polygon = array;
						}
						array2 = (Vector3[])(array2 + 1);
					}
					while ((nint)array2 < num);
					num3 = num;
					obj4 = obj3;
				}
				obj4++;
				obj2 += num3;
				flag2 = (nint)obj4 < num2;
				obj3 = obj4;
			}
			while (flag2);
		}
		return hashSet;
	}

	public static HashSet<Vector2Int> FindPixelsPositions(Vector3[] worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
	{
		//IL_0049: Expected Obj, but got I4
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00ac: Expected VT, but got Obj
		Vector2Int[] polygon = ConvertPolygonToTextureSpace(worldSpacePolygon, renderer, textureWidth, textureHeight);
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		bool flag = textureHeight <= 0;
		object obj = 0;
		if (!flag)
		{
			Vector2 point = default;
			do
			{
				if (textureWidth > 0)
				{
					Renderer renderer2 = null;
					bool flag3;
					do
					{
						if (GeometryExtensions.IsPointInPolygon(point, polygon))
						{
							if (hashSet == null)
							{
								return (HashSet<Vector2Int>)(object)new NullReferenceException();
							}
							bool flag2 = hashSet.Add((Vector2Int)renderer2);
						}
						Renderer renderer3 = (Renderer)(renderer2 + 1);
						flag3 = (nint)renderer3 < textureWidth;
						renderer2 = renderer3;
					}
					while (flag3);
				}
				obj++;
			}
			while ((nint)obj < textureHeight);
		}
		return hashSet;
	}

	public static Vector2Int[] FindPixelsPositionsArray(Vector3[] worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
	{
		//IL_0049: Expected Obj, but got I4
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_008c: Expected VT, but got Obj
		Vector2Int[] polygon = ConvertPolygonToTextureSpace(worldSpacePolygon, renderer, textureWidth, textureHeight);
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		bool flag = textureHeight <= 0;
		object obj = 0;
		if (!flag)
		{
			Vector2 point = default;
			do
			{
				if (textureWidth > 0)
				{
					Renderer renderer2 = null;
					bool flag3;
					do
					{
						if (GeometryExtensions.IsPointInPolygon(point, polygon))
						{
							if (hashSet == null)
							{
								return (Vector2Int[])(object)new NullReferenceException();
							}
							bool flag2 = hashSet.Add((Vector2Int)renderer2);
						}
						Renderer renderer3 = (Renderer)(renderer2 + 1);
						flag3 = (nint)renderer3 < textureWidth;
						renderer2 = renderer3;
					}
					while (flag3);
				}
				obj++;
			}
			while ((nint)obj < textureHeight);
		}
		return Enumerable.ToArray(hashSet);
	}

	public static Vector2Int[] FindPixelsPositionsArray(List<Vector2> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
	{
		//IL_0049: Expected Obj, but got I4
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00ac: Expected VT, but got Obj
		Vector2Int[] polygon = ConvertPolygonToTextureSpaceInternal(worldSpacePolygon, renderer, textureWidth, textureHeight);
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		bool flag = textureHeight <= 0;
		object obj = 0;
		if (!flag)
		{
			Vector2 point = default;
			do
			{
				if (textureWidth > 0)
				{
					Renderer renderer2 = null;
					bool flag3;
					do
					{
						if (GeometryExtensions.IsPointInPolygon(point, polygon))
						{
							if (hashSet == null)
							{
								return (Vector2Int[])(object)new NullReferenceException();
							}
							bool flag2 = hashSet.Add((Vector2Int)renderer2);
						}
						Renderer renderer3 = (Renderer)(renderer2 + 1);
						flag3 = (nint)renderer3 < textureWidth;
						renderer2 = renderer3;
					}
					while (flag3);
				}
				obj++;
			}
			while ((nint)obj < textureHeight);
		}
		return Enumerable.ToArray(hashSet);
	}

	public static Vector2Int[] ConvertPolygonToTextureSpace(Vector3[] worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
	{
		return ConvertPolygonToTextureSpaceInternal(worldSpacePolygon, renderer, textureWidth, textureHeight);
	}

	public static Vector2Int[] ConvertPolygonToTextureSpace(List<Vector3> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
	{
		return ConvertPolygonToTextureSpaceInternal(worldSpacePolygon, renderer, textureWidth, textureHeight);
	}

	private static Vector2Int[] ConvertPolygonToTextureSpaceInternal(IReadOnlyList<Vector3> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0038: Expected Obj, but got I4
		//IL_0041: Expected Obj, but got I4
		//IL_004a: Expected Obj, but got I4
		//IL_005f: Expected I, but got Obj
		//IL_0096: Expected Obj, but got I
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_01d0: Invalid comparison between I4 and F4
		//IL_017e: Expected Obj, but got I
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected Obj, but got Unknown
		//IL_0156: Expected F4, but got I4
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_01f0: Expected F4, but got I4
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected Obj, but got Unknown
		//IL_026b: Invalid comparison between I4 and F4
		//IL_022c: Expected F4, but got I4
		//IL_028b: Expected F4, but got I4
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Expected Obj, but got Unknown
		//IL_0302: Expected Obj, but got F8
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Expected Obj, but got Unknown
		//IL_0319: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		Vector2Int[] array = new Vector2Int[obj];
		object obj2 = array + 32;
		object obj3 = 0;
		object obj4 = 0;
		object obj5 = 0;
		int num = textureWidth;
		object obj16 = default;
		object obj20 = default;
		object obj22 = default;
		while (true)
		{
			if ((nint)obj5 < array.Length)
			{
				nint num2 = (nint)worldSpacePolygon;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v337 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+126]");
				if ((nint)obj6 >= 0)
				{
					goto IL_00d5;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v337 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+90]");
				object obj7 = 0;
				object obj8 = obj4;
				while (true)
				{
					object obj9 = obj8 + obj8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v352 @ r8_v12+v355 @ rax_v29*8]");
					if (0 == (nint)typeof(IReadOnlyList<Vector3>))
					{
						break;
					}
					obj8++;
					object obj10 = obj8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v337 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector3>>)+126]");
					if ((nint)obj10 < 0)
					{
						continue;
					}
					goto IL_00d5;
				}
				object obj11 = obj8 + obj8;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v352 @ r8_v12+8+v413 @ rcx_v23*8]");
				object obj12 = (nint)0 + (nint)19;
				object obj13 = obj12 << 4;
				object obj14 = obj13 + num2;
				goto IL_00e4;
			}
			return array;
			IL_00e4:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v410 @ rax_v11] (should have been resolved before IL gen)");
			Bounds bounds = renderer.bounds;
			object obj15 = bounds.m_Center - obj16;
			object obj17 = obj16 + bounds.m_Center;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805977D2h\"");
			float num3;
			if (obj15 == obj17)
			{
				num3 = 0f;
			}
			else
			{
				object obj18 = obj17 - obj15;
				object obj19 = obj20 - obj15;
				num3 = (float)obj19 / (float)obj18;
				if (0f > num3)
				{
					num3 = 0f;
				}
				else if (num3 > 1f)
				{
					num3 = 1f;
				}
			}
			object obj21 = obj16 - obj22;
			object obj23 = obj16 + obj22;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018059781Ah\"");
			float num4;
			if (obj21 == obj23)
			{
				num4 = 0f;
			}
			else
			{
				obj23 -= obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v135 @ rax_v12+8]");
				object obj24 = 0 - obj21;
				num4 = (float)obj24 / (float)obj23;
				if (0f > num4)
				{
					num4 = 0f;
				}
				else if (num4 > 1f)
				{
					num4 = 1f;
				}
			}
			float num5 = (float)num * num3;
			double num6 = Math.Floor(num5);
			float num7 = (float)textureHeight * num4;
			double num8 = Math.Floor(num7);
			if ((nint)obj3 >= array.Length)
			{
				break;
			}
			obj3++;
			obj2 = num6;
			obj2 += 8;
			obj4 = 0;
			obj5 = obj3;
			num = textureWidth;
			continue;
			IL_00d5:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00e4;
		}
		return (Vector2Int[])(object)new IndexOutOfRangeException();
	}

	public static Vector2Int[] ConvertPolygonToTextureSpace(Vector2[] worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
	{
		return ConvertPolygonToTextureSpaceInternal(worldSpacePolygon, renderer, textureWidth, textureHeight);
	}

	public static Vector2Int[] ConvertPolygonToTextureSpace(List<Vector2> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
	{
		return ConvertPolygonToTextureSpaceInternal(worldSpacePolygon, renderer, textureWidth, textureHeight);
	}

	private static Vector2Int[] ConvertPolygonToTextureSpaceInternal(IReadOnlyList<Vector2> worldSpacePolygon, Renderer renderer, int textureWidth, int textureHeight)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0038: Expected Obj, but got I4
		//IL_0041: Expected Obj, but got I4
		//IL_004a: Expected Obj, but got I4
		//IL_0067: Expected I, but got Obj
		//IL_009e: Expected Obj, but got I
		//IL_01b6: Expected Obj, but got I
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		//IL_015f: Expected Obj, but got F8
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected Obj, but got Unknown
		//IL_0176: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		Vector2Int[] array = new Vector2Int[obj];
		object obj2 = array + 32;
		object obj3 = 0;
		object obj4 = 0;
		object obj5 = 0;
		Renderer renderer2 = renderer;
		int num = textureWidth;
		Vector2 worldPoint = default;
		object obj15 = default;
		while (true)
		{
			if ((nint)obj5 < array.Length)
			{
				nint num2 = (nint)worldSpacePolygon;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
				if ((nint)obj6 >= 0)
				{
					goto IL_00dd;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+90]");
				object obj7 = 0;
				object obj8 = obj4;
				while (true)
				{
					object obj9 = obj8 + obj8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ r8_v12+v269 @ rax_v29*8]");
					if (0 == (nint)typeof(IReadOnlyList<Vector2>))
					{
						break;
					}
					obj8++;
					object obj10 = obj8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
					if ((nint)obj10 < 0)
					{
						continue;
					}
					goto IL_00dd;
				}
				object obj11 = obj8 + obj8;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ r8_v12+8+v327 @ rcx_v23*8]");
				object obj12 = (nint)0 + (nint)19;
				object obj13 = obj12 << 4;
				object obj14 = obj13 + num2;
				goto IL_00ec;
			}
			return array;
			IL_00ec:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v324 @ rax_v11] (should have been resolved before IL gen)");
			Vector2 vector = DrawExtensions.World2ToUV(worldPoint, renderer2);
			double d = (double)num * (double)vector;
			double num3 = Math.Floor(d);
			double d2 = (double)textureHeight * (double)obj15;
			double num4 = Math.Floor(d2);
			if ((nint)obj3 >= array.Length)
			{
				break;
			}
			obj3++;
			obj2 = num3;
			obj2 += 8;
			obj4 = 0;
			obj5 = obj3;
			renderer2 = renderer;
			num = textureWidth;
			continue;
			IL_00dd:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00ec;
		}
		return (Vector2Int[])(object)new IndexOutOfRangeException();
	}

	public static Vector2[] ConvertPolygonToUVSpace(List<Vector2> worldSpacePolygon, Renderer renderer)
	{
		return ConvertPolygonToUVSpaceInternal(worldSpacePolygon, renderer);
	}

	public static Vector2[] ConvertPolygonToUVSpace(Vector2[] worldSpacePolygon, Renderer renderer)
	{
		return ConvertPolygonToUVSpaceInternal(worldSpacePolygon, renderer);
	}

	private static Vector2[] ConvertPolygonToUVSpaceInternal(IReadOnlyList<Vector2> worldSpacePolygon, Renderer renderer)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0038: Expected Obj, but got I4
		//IL_0041: Expected Obj, but got I4
		//IL_004e: Expected I, but got Obj
		//IL_0086: Expected Obj, but got I
		//IL_008f: Expected Obj, but got I4
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		//IL_01c1: Invalid comparison between I4 and F4
		//IL_016f: Expected Obj, but got I
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected Obj, but got Unknown
		//IL_0147: Expected F4, but got I4
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_01e1: Expected F4, but got I4
		//IL_0254: Invalid comparison between I4 and F4
		//IL_021d: Expected F4, but got I4
		//IL_0274: Expected F4, but got I4
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected Obj, but got Unknown
		//IL_02bd: Expected Obj, but got F4
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		Vector2[] array = new Vector2[obj];
		object obj2 = array + 32;
		object obj3 = 0;
		object obj4 = 0;
		object obj14 = default;
		object obj18 = default;
		object obj20 = default;
		object obj23 = default;
		while (true)
		{
			if ((nint)obj4 < array.Length)
			{
				nint num = (nint)worldSpacePolygon;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_00c6;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v298 @ r8_v10+v301 @ rax_v19*8]");
					if (0 == (nint)typeof(IReadOnlyList<Vector2>))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Vector2>>)+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00c6;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v298 @ r8_v10+8+v359 @ rcx_v15*8]");
				object obj10 = (nint)0 + (nint)19;
				object obj11 = obj10 << 4;
				object obj12 = obj11 + num;
				goto IL_00d5;
			}
			return array;
			IL_00d5:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v356 @ rax_v11] (should have been resolved before IL gen)");
			Bounds bounds = renderer.bounds;
			object obj13 = bounds.m_Center - obj14;
			object obj15 = obj14 + bounds.m_Center;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 0000000180597F77h\"");
			float num2;
			if (obj13 == obj15)
			{
				num2 = 0f;
			}
			else
			{
				object obj16 = obj15 - obj13;
				object obj17 = obj18 - obj13;
				num2 = (float)obj17 / (float)obj16;
				if (0f > num2)
				{
					num2 = 0f;
				}
				else if (num2 > 1f)
				{
					num2 = 1f;
				}
			}
			object obj19 = obj14 - obj20;
			object obj21 = obj14 + obj20;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 0000000180597FBDh\"");
			if (obj19 == obj21)
			{
				float num3 = 0f;
			}
			else
			{
				obj21 -= obj19;
				object obj22 = obj23 - obj19;
				float num3 = (float)obj22 / (float)obj21;
				if (0f > num3)
				{
					num3 = 0f;
				}
				else if (num3 > 1f)
				{
					num3 = 1f;
				}
			}
			if ((nint)obj3 >= array.Length)
			{
				break;
			}
			obj3++;
			obj2 = num2;
			obj2 += 8;
			obj4 = obj3;
			continue;
			IL_00c6:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00d5;
		}
		return (Vector2[])(object)new IndexOutOfRangeException();
	}

	static PixelExtensions()
	{
		//IL_006e: Expected I, but got Obj
		//IL_007e: Expected Obj, but got I
		Vector2Int[] array = new Vector2Int[8];
		_ = 0;
		_ = 1;
		_ = 1;
		_ = 1;
		_ = 0;
		_ = -1;
		_ = 4294967295L;
		_ = 4294967295L;
		nint num = (nint)typeof(PixelExtensions);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ rax_v13 (Il2CppClass<GameScripts.Utilities.Extensions.PixelExtensions>)+98]");
		object obj = 0;
		obj = array;
	}

	internal static Vector2Int _003CFindOutlinePixelsInOrder_003Eg__FindStartPixel_007C1_0(HashSet<Vector2Int> pixels)
	{
		//IL_0019: Expected VT, but got I4
		//IL_0022: Expected VT, but got I4
		//IL_002b: Expected VT, but got I4
		//IL_0046: Expected Obj, but got I
		//IL_004e: Invalid comparison between Obj and VT
		//IL_00ce: Expected VT, but got I
		//IL_00d7: Expected VT, but got I4
		//IL_00e7: Expected VT, but got I
		//IL_0078: Expected Obj, but got I
		//IL_0080: Invalid comparison between Obj and VT
		//IL_00a7: Invalid comparison between I and VT
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818E97E0");
		Vector2Int vector2Int = (Vector2Int)2147483647;
		Vector2Int vector2Int2 = (Vector2Int)2147483647;
		Vector2Int result = (Vector2Int)2147483647;
		HashSet<Vector2Int>.Enumerator enumerator = default;
		while (enumerator.MoveNext())
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rax_v6+10]");
			object obj = (nint)0 >> 32;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<Vector2Int, UIntPtr>(ref vector2Int2))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rax_v6+10]");
				object obj2 = (nint)0 >> 32;
				if (obj2 != (object)vector2Int2)
				{
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rax_v6+10]");
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0) >= System.Runtime.CompilerServices.Unsafe.As<Vector2Int, UIntPtr>(ref vector2Int))
				{
					continue;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rax_v6+10]");
			vector2Int = (Vector2Int)0;
			vector2Int2 = (Vector2Int)2147483647;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rax_v6+10]");
			result = (Vector2Int)0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		return result;
	}
}
