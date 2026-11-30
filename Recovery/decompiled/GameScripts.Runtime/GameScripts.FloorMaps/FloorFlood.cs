using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.FloorMaps;

public class FloorFlood
{
	public struct AvoidedCircle
	{
		public unsafe Vector3 Centre
		{
			get
			{
				//IL_000f: Expected F4, but got VT
				//IL_000a: Expected native int or pointer, but got VT
				//IL_0024: Expected F4, but got I
				//IL_001f: Expected native int or pointer, but got VT
				Vector3 vector = default;
				((Vector3*)(nint)vector)->x = (float)field;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.FloorMaps.FloorFlood+AvoidedCircle)+8]");
				((Vector3*)(nint)vector)->z = 0f;
				return vector;
			}
		}

		public float Radius => field;

		public AvoidedCircle(Vector3 centre, float radius)
		{
			//IL_000f: Expected VT, but got F4
			Centre = (Vector3)centre.x;
			_ = centre.z;
			Radius = radius;
		}
	}

	private struct Circle
	{
		public Vector2 Centre
		{
			get
			{
				Vector2 result = default;
				return result;
			}
		}

		public float Radius => field;

		public bool HoldsStart => field;

		public Circle(Vector2 centre, float radius, bool holdsStart)
		{
			Radius = radius;
			Centre = centre;
			HoldsStart = holdsStart;
		}
	}

	private const float DiagonalStep = 1.4142135f;

	private const int FirstHeapCapacity = 4096;

	private static readonly Vector2Int[] Steps;

	private readonly FloorMap map;

	private readonly List<int> pathCells;

	private readonly List<Circle> circles;

	private int[] heapCells;

	private float[] heapDistances;

	private int heapCount;

	private float[] distances;

	private int[] parents;

	private int[] reachedInRun;

	private int[] nearReachedInRun;

	private int[] inCircleInRun;

	private int[] windowCounts;

	private int run;

	private int nearReachedRun;

	private float nearReach;

	private Vector3 startPoint;

	private bool isStartAway;

	public FloorFlood(FloorMap map)
	{
		List<int> list = new List<int>();
		pathCells = list;
		List<Circle> list2 = new List<Circle>();
		circles = list2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		this.map = map;
	}

	public unsafe bool Run(Vector3 start, float startReach, IReadOnlyList<AvoidedCircle> avoidedCircles)
	{
		//IL_001c: Expected VT, but got Ref
		//IL_0052: Expected VT, but got F4
		//IL_0070: Expected VT, but got Ref
		//IL_0082: Expected Obj, but got VT
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00aa: Invalid comparison between VT and I4
		//IL_00cb: Invalid comparison between VT and I4
		//IL_0824: Expected I4, but got Obj
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected Obj, but got Unknown
		//IL_0213: Expected F4, but got I4
		//IL_0259: Expected I4, but got I8
		//IL_03b9: Expected F4, but got I
		//IL_041d: Expected Obj, but got I4
		//IL_045b: Expected Obj, but got I4
		//IL_04b6: Invalid comparison between F4 and I
		//IL_064a: Expected Obj, but got I4
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Expected I4, but got Unknown
		//IL_0666: Expected Obj, but got I4
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Expected I4, but got Unknown
		AllocateOnce();
		int num = run + 1;
		run = num;
		heapCount = 0;
		float num2 = default;
		if (map.TryFindFreeCellNear((Vector3)(&num2), startReach, out var freeCell))
		{
			FloorMap floorMap = map;
			startPoint = (Vector3)start.x;
			_ = start.z;
			Vector2Int coordinates = map.GetCoordinates((Vector3)(&num2));
			object obj = coordinates >> 32;
			object obj2 = obj * floorMap.width;
			object obj3 = obj2 + coordinates;
			bool flag2;
			if (coordinates >= (object)0 && coordinates < (object)floorMap.width && (nint)obj >= 0 && (nint)obj < floorMap.depth)
			{
				object obj4 = obj3 - freeCell;
				bool flag = obj4 == null;
				flag2 = !flag;
			}
			else
			{
				flag2 = true;
			}
			isStartAway = flag2;
			Vector3 cellCentre = map.GetCellCentre(freeCell);
			Vector2 start2 = default;
			CollectCircles(avoidedCircles, start2);
			MarkCircleCells();
			int[] array = reachedInRun;
			if (freeCell < array.Length)
			{
				array[freeCell] = run;
				float[] array2 = distances;
				if (freeCell < array2.Length)
				{
					array2[freeCell] = 0f;
					int[] array3 = parents;
					if (freeCell < array3.Length)
					{
						array3[freeCell] = -1;
						Push(freeCell, 0f);
						float z = cellCentre.z;
						int num3 = 0;
						int num4 = freeCell;
						while (true)
						{
							int[] array4;
							int num5;
							float[] array5;
							int num12;
							if (heapCount != 0)
							{
								array4 = heapCells;
								if (array4.Length <= 0)
								{
									break;
								}
								num5 = array4[0];
								array5 = heapDistances;
								if (array5.Length <= 0)
								{
									break;
								}
								int num6 = heapCount;
								int num7 = --heapCount;
								if (num7 > 0)
								{
									int[] array6 = heapCells;
									if (num7 >= array6.Length)
									{
										break;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v163 @ rcx_v22 (System.Int32[])+1C+v122 @ rdx_v16 (System.Int32)*4]");
									num4 = 0;
									if (num7 >= array5.Length)
									{
										break;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rax_v22 (System.Single[])+1C+v122 @ rdx_v16 (System.Int32)*4]");
									z = 0f;
									bool flag3 = num7 <= 1;
									int num8 = 0;
									int num9 = 1;
									int num10 = 0;
									int num11 = 1;
									num12 = 0;
									num3 = 0;
									if (!flag3)
									{
										while (true)
										{
											object obj5 = num11 + 1;
											int num14;
											int num15;
											float[] array8;
											if ((nint)obj5 < heapCount)
											{
												float[] array7 = heapDistances;
												object obj6 = num11 + 1;
												if ((nint)obj6 >= array7.Length || num11 >= array7.Length)
												{
													break;
												}
												float num13 = array7[num9];
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ r8_v16 (System.Single[])+24+v123 @ rdx_v21 (System.Int32)*4]");
												if (num13 > 0f)
												{
													num14 = num11 + 1;
													num15 = num9 + 1;
													array8 = array7;
													goto IL_0536;
												}
											}
											array8 = heapDistances;
											bool flag4 = num11 >= array8.Length;
											num15 = num9;
											num14 = num11;
											if (flag4)
											{
												break;
											}
											goto IL_0536;
											IL_0536:
											bool flag5 = !(array8[num15] < z);
											num3 = num10;
											if (!flag5)
											{
												int[] array9 = heapCells;
												if (num14 >= array9.Length || num10 >= array9.Length)
												{
													break;
												}
												array9[num8] = array9[num15];
												float[] array10 = heapDistances;
												if (num14 >= array10.Length || num10 >= array10.Length)
												{
													break;
												}
												array10[num8] = array10[num15];
												object obj7 = num14 * 2;
												num11 = obj7 + 1;
												object obj8 = num15 * 2;
												num9 = obj8 + 1;
												bool flag6 = num11 < heapCount;
												num8 = num15;
												num10 = num14;
												num3 = num14;
												if (flag6)
												{
													continue;
												}
											}
											goto IL_06aa;
										}
										break;
									}
									goto IL_06aa;
								}
								goto IL_0824;
							}
							return true;
							IL_0824:
							float[] array11 = distances;
							if (array4[0] >= array11.Length)
							{
								break;
							}
							if (!(array5[0] > array11[num5]))
							{
								ReachNeighbours(array4[0], array5[0]);
								num3 = 0;
							}
							continue;
							IL_06aa:
							int[] array12 = heapCells;
							if (num3 >= array12.Length)
							{
								break;
							}
							array12[num12] = num4;
							float[] array13 = heapDistances;
							if (num3 >= array13.Length)
							{
								break;
							}
							array13[num12] = z;
							goto IL_0824;
						}
					}
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	public bool IsReached(int cell)
	{
		//IL_008d: Expected I4, but got Obj
		//IL_006b: Expected Obj, but got I4
		if (reachedInRun == null)
		{
			return false;
		}
		int[] array = reachedInRun;
		if (cell < array.Length)
		{
			object obj = array[cell] - run;
			return obj == null;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
	}

	public float GetDistance(int cell)
	{
		if (reachedInRun != null)
		{
			int[] array = reachedInRun;
			if (array[cell] == run)
			{
				float[] array2 = distances;
				return array2[cell];
			}
		}
		return 3.4028235E+38f;
	}

	public unsafe bool IsNearReached(Vector3 point, float reach)
	{
		//IL_0028: Expected VT, but got Ref
		//IL_003a: Expected Obj, but got VT
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0062: Invalid comparison between VT and I4
		//IL_0083: Invalid comparison between VT and I4
		//IL_014b: Expected I4, but got Obj
		//IL_0123: Expected Obj, but got I4
		MarkNearReached(reach);
		FloorMap floorMap = map;
		object obj = default;
		Vector2Int coordinates = map.GetCoordinates((Vector3)(&obj));
		object obj2 = coordinates >> 32;
		object obj3 = obj2 * floorMap.width;
		object obj4 = obj3 + coordinates;
		if (coordinates >= (object)0 && coordinates < (object)floorMap.width && (nint)obj2 >= 0 && (nint)obj2 < floorMap.depth)
		{
			int[] array = nearReachedInRun;
			if ((nint)obj4 < array.Length)
			{
				object obj5 = array[obj4] - run;
				return obj5 == null;
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	public unsafe bool TryFindCellInReach(Vector3 target, float minReach, float maxReach, out int bestCell, out float bestDistance)
	{
		//IL_000d: Expected Obj, but got I8
		//IL_0016: Expected Obj, but got I4
		//IL_04ed: Expected I4, but got Obj
		//IL_004e: Expected VT, but got Ref
		//IL_0060: Expected Obj, but got VT
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0088: Invalid comparison between VT and I4
		//IL_00a9: Invalid comparison between VT and I4
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected I4, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected I4, but got Unknown
		//IL_019c: Expected Obj, but got F8
		//IL_01a4: Invalid comparison between Obj and F8
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Expected I4, but got Unknown
		//IL_01c1: Expected Obj, but got F8
		//IL_01f4: Expected I, but got Obj
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Expected Obj, but got Unknown
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Expected Obj, but got Unknown
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Expected Obj, but got Unknown
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Expected Obj, but got Unknown
		//IL_0520: Invalid comparison between Obj and F8
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Expected Obj, but got Unknown
		//IL_047f: Invalid comparison between Obj and F8
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected Obj, but got Unknown
		//IL_02a3: Expected I, but got Obj
		//IL_030d: Expected I, but got Obj
		//IL_03ab: Invalid comparison between F4 and I
		//IL_03e1: Invalid comparison between I and F4
		//IL_040f: Expected Obj, but got I
		//IL_0449: Expected I, but got F4
		//IL_045a: Expected Obj, but got F4
		object obj = 4294967295L;
		object obj2 = 2139095039;
		FloorMap floorMap = map;
		if ((object)map != null)
		{
			float num = default;
			Vector2Int coordinates = map.GetCoordinates((Vector3)(&num));
			object obj3 = coordinates >> 32;
			object obj4 = obj3 * floorMap.width;
			object obj5 = obj4 + coordinates;
			if (coordinates < (object)0 || coordinates >= (object)floorMap.width || (nint)obj3 < 0 || (nint)obj3 >= floorMap.depth)
			{
				return false;
			}
			FloorMap floorMap2 = map;
			if ((object)map != null)
			{
				int num2 = obj5 / floorMap2.width;
				int num3 = obj5 % floorMap2.width;
				if ((object)map != null)
				{
					float num4 = maxReach / floorMap2.cellSize;
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
					double num5 = Math.Ceiling(num4);
					object obj6 = 0.0 - num5;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5))
					{
						goto IL_04b0;
					}
					object obj7 = 0.0 - num5;
					float num6 = minReach;
					object obj8 = obj7;
					int num7 = num2;
					num = target.x;
					nint num8 = (nint)typeof(Math);
					int num9 = num3;
					float num11 = default;
					while (true)
					{
						object obj9 = num7 + obj6;
						object obj10 = num9 + obj8;
						nint num10 = num9;
						while (true)
						{
							FloorMap floorMap3 = map;
							if ((object)map == null)
							{
								break;
							}
							if ((nint)obj10 >= 0 && (nint)obj10 < floorMap3.width && (nint)obj9 >= 0 && (nint)obj9 < floorMap3.depth)
							{
								object obj11 = obj9 * floorMap3.width;
								num10 = (nint)(obj11 + obj10);
								if (reachedInRun != null)
								{
									int[] array = reachedInRun;
									bool flag = array[num10] != run;
									num8 = num10;
									if (!flag)
									{
										num8 = (nint)distances;
										if (distances == null)
										{
											break;
										}
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v477 @ rcx_v12 (Il2CppClass<System.Math>)+20+v490 @ rbx_v9 (Il2CppClass<System.Math>)*4]");
										if (0 < (nint)obj2)
										{
											num4 = target.x;
											num6 = map.GetCellCentre((int)num10).z - target.z;
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804AE9D0");
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v477 @ rcx_v12 (Il2CppClass<System.Math>)+20+v490 @ rbx_v9 (Il2CppClass<System.Math>)*4]");
											bool flag2 = minReach > 0f;
											num = num11;
											num8 = (nint)(&num);
											if (!flag2)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v477 @ rcx_v12 (Il2CppClass<System.Math>)+20+v490 @ rbx_v9 (Il2CppClass<System.Math>)*4]");
												bool flag3 = 0f > maxReach;
												num = num11;
												num8 = (nint)(&num);
												if (!flag3)
												{
													obj = num10;
													float[] array2 = distances;
													if (distances == null)
													{
														break;
													}
													num8 = (nint)array2[num10];
													obj2 = array2[num10];
													num = num11;
												}
											}
										}
									}
								}
							}
							obj8++;
							obj10++;
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5))
							{
								continue;
							}
							goto IL_0469;
						}
						break;
						IL_0469:
						obj6++;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5))
						{
							obj8 = obj7;
							num7 = num2;
							num9 = num3;
							continue;
						}
						goto IL_04b0;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_04b0:
		object obj12 = obj >> 31;
		return (byte)(obj12 ^ 1) != 0;
	}

	public unsafe void CollectCorners(int endCell, List<Vector3> corners)
	{
		//IL_0232: Expected F4, but got I
		//IL_008f: Expected Obj, but got I
		//IL_00e9: Expected Obj, but got I
		//IL_048f: Expected Obj, but got I
		//IL_029c: Expected Obj, but got I
		//IL_053b: Expected Obj, but got I
		//IL_0387: Expected VT, but got Ref
		//IL_0387: Expected VT, but got Ref
		//IL_055b: Expected Obj, but got I
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Expected Obj, but got Unknown
		//IL_051f: Expected VT, but got Ref
		//IL_02fe: Expected Obj, but got I
		//IL_031e: Expected Obj, but got I
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Expected Obj, but got Unknown
		//IL_02db: Expected VT, but got Ref
		//IL_03f1: Expected VT, but got Ref
		//IL_040b: Expected VT, but got F4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [corners @ r8 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		List<int> list = pathCells;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rcx_v4 (System.Collections.Generic.List`1<System.Int32>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		bool flag = endCell < 0;
		int num = endCell;
		if (!flag)
		{
			int[] array;
			do
			{
				List<int> list2 = pathCells;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v269 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+1C]");
				_ = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v269 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+10]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v269 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v205 @ r8_v4+18]");
				if (num2 >= 0)
				{
					list2.AddWithResize(num);
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v269 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
					object obj2 = (nint)0 + (nint)1;
				}
				array = parents;
				num = array[num];
			}
			while (array[num] >= 0);
		}
		pathCells.Reverse();
		Vector3 vector;
		Vector3 vector2 = default;
		Vector3 vector3;
		if (isStartAway)
		{
			Component component = map;
			int num3 = pathCells.get_Item(0);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ rdi_v13 (UnityEngine.Component)+90]");
			int num4 = (int)((nint)num3 / (nint)0);
			Transform transform = component.transform;
			Vector3 position = transform.position;
			float num5 = (float)num4 + 0.5f;
			float num6 = num5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ rdi_v13 (UnityEngine.Component)+30]");
			float num7 = num6 * 0f;
			float num8 = num7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ rdi_v13 (UnityEngine.Component)+24]");
			float num9 = num8 + 0f;
			vector = vector2;
			vector3 = vector2;
			float num10 = num9;
		}
		else
		{
			vector3 = startPoint;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.FloorMaps.FloorFlood)+84]");
			float num10 = 0f;
			vector = startPoint;
		}
		if (isStartAway)
		{
			List<int> list3 = pathCells;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ rax_v34 (System.Collections.Generic.List`1<System.Int32>)+18]");
			if ((nint)0 > (nint)1)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [corners @ r8 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]");
				_ = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [corners @ r8 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [corners @ r8 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
				nint num11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ rdx_v30+18]");
				if (num11 >= 0)
				{
					corners.AddWithResize((Vector3)(&vector));
					vector = vector2;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [corners @ r8 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
					object obj4 = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [corners @ r8 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
					object obj5 = (nint)0 * (nint)2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [corners @ r8 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
					object obj6 = 0 + obj5;
				}
			}
		}
		List<int> list4 = pathCells;
		Vector3 vector4 = vector3;
		int num12 = 1;
		int num13 = 1;
		Component component2;
		Vector3 vector5 = default;
		float x = default;
		while (true)
		{
			component2 = map;
			int num14 = num13;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ rax_v16 (System.Collections.Generic.List`1<System.Int32>)+18]");
			if ((nint)num14 >= (nint)0)
			{
				break;
			}
			int num15 = pathCells.get_Item(num12);
			Transform transform2 = component2.transform;
			Vector3 position2 = transform2.position;
			if (!IsStretchClear((Vector3)(&vector5), (Vector3)(&vector)))
			{
				int index = num12 - 1;
				int cell = pathCells.get_Item(index);
				Vector3 cellCentre = map.GetCellCentre(cell);
				float num10 = cellCentre.z;
				corners.Add((Vector3)(&x));
				x = cellCentre.x;
				vector4 = (Vector3)cellCentre.x;
			}
			list4 = pathCells;
			num12++;
			vector5 = vector4;
			vector = vector2;
			num13 = num12;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ rdi_v9 (UnityEngine.Component)+90]");
		int num16 = (int)((nint)endCell / (nint)0);
		Transform transform3 = component2.transform;
		Vector3 position3 = transform3.position;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [corners @ r8 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]");
		object obj7 = 0;
		float num17 = (float)num16 + 0.5f;
		float num18 = num17;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ rdi_v9 (UnityEngine.Component)+30]");
		float num19 = num18 * 0f;
		float num20 = num19;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ rdi_v9 (UnityEngine.Component)+24]");
		float num21 = num20 + 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [corners @ r8 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]");
		_ = (nint)0 + (nint)1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [corners @ r8 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
		nint num22 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ rdx_v17+18]");
		if (num22 >= 0)
		{
			corners.AddWithResize((Vector3)(&x));
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [corners @ r8 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
		object obj8 = (nint)0 + (nint)1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [corners @ r8 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
		object obj9 = (nint)0 * (nint)2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [corners @ r8 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
		object obj10 = 0 + obj9;
	}

	private void AllocateOnce()
	{
		//IL_002b: Expected Obj, but got I4
		//IL_006d: Expected Obj, but got I4
		//IL_00af: Expected Obj, but got I4
		//IL_00f1: Expected Obj, but got I4
		//IL_0133: Expected Obj, but got I4
		//IL_0175: Expected Obj, but got I4
		if (distances == null)
		{
			FloorMap floorMap = map;
			object obj = floorMap.depth * floorMap.width;
			float[] array = new float[obj];
			distances = array;
			FloorMap floorMap2 = map;
			object obj2 = floorMap2.depth * floorMap2.width;
			int[] array2 = new int[obj2];
			parents = array2;
			FloorMap floorMap3 = map;
			object obj3 = floorMap3.depth * floorMap3.width;
			int[] array3 = new int[obj3];
			reachedInRun = array3;
			FloorMap floorMap4 = map;
			object obj4 = floorMap4.depth * floorMap4.width;
			int[] array4 = new int[obj4];
			nearReachedInRun = array4;
			FloorMap floorMap5 = map;
			object obj5 = floorMap5.depth * floorMap5.width;
			int[] array5 = new int[obj5];
			inCircleInRun = array5;
			FloorMap floorMap6 = map;
			object obj6 = floorMap6.depth * floorMap6.width;
			int[] array6 = new int[obj6];
			windowCounts = array6;
			int[] array7 = new int[4096];
			heapCells = array7;
			float[] array8 = new float[4096];
			heapDistances = array8;
		}
	}

	private void MarkNearReached(float reach)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_063c: Expected I, but got Obj
		//IL_065c: Expected Obj, but got I
		//IL_066c: Invalid comparison between F4 and I
		//IL_080c: Invalid comparison between F4 and Obj
		//IL_0132: Expected I, but got Obj
		//IL_00ae: Expected F4, but got I
		//IL_0149: Expected Obj, but got F8
		//IL_015a: Expected Obj, but got I4
		//IL_0168: Expected I, but got Obj
		//IL_0413: Expected Obj, but got F8
		//IL_041c: Expected Obj, but got I4
		//IL_072e: Expected I, but got Obj
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Expected Obj, but got Unknown
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Expected Obj, but got Unknown
		//IL_018d: Expected Obj, but got F8
		//IL_019a: Expected I, but got Obj
		//IL_01ab: Expected Obj, but got I4
		//IL_0439: Expected Obj, but got F8
		//IL_0442: Expected Obj, but got I4
		//IL_0453: Expected Obj, but got I4
		//IL_0749: Expected I, but got Obj
		//IL_01c2: Expected I, but got Obj
		//IL_077d: Expected Obj, but got I
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Expected Obj, but got Unknown
		//IL_0837: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Expected Obj, but got Unknown
		//IL_027d: Expected I, but got Obj
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Expected Obj, but got Unknown
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a7: Expected Obj, but got Unknown
		//IL_0481: Expected I, but got Obj
		//IL_0599: Expected Obj, but got I
		//IL_04fe: Expected I, but got Obj
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Expected Obj, but got Unknown
		//IL_04a5: Expected I, but got Obj
		//IL_0363: Expected I, but got Obj
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Expected Obj, but got Unknown
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Expected Obj, but got Unknown
		//IL_052f: Expected I, but got Obj
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Expected Obj, but got Unknown
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Expected Obj, but got Unknown
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Expected I, but got Unknown
		//IL_024a: Expected I, but got F8
		//IL_031f: Expected Obj, but got I4
		//IL_05c0: Expected I, but got Obj
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Expected Obj, but got Unknown
		//IL_026e: Expected I, but got F8
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Expected Obj, but got Unknown
		//IL_05e4: Expected I, but got Obj
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Expected Obj, but got Unknown
		//IL_0345: Expected Obj, but got I4
		//IL_05f3: Expected Obj, but got I4
		if (nearReachedRun == run)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj = reach & 0;
			float num = reach - nearReach;
			float num2 = nearReach;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj2 = num2 & 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj3 = num & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
			{
				obj2 = obj;
			}
			nint num3 = (nint)typeof(Mathf);
			float num4 = (float)obj2 * 1E-06f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ rax_v51 (Il2CppClass<UnityEngine.Mathf>)+98]");
			object obj4 = 0;
			float num5 = num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rcx_v35+4]");
			if (!(num5 > 0f))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rcx_v35+4]");
				num4 = 0f;
			}
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num4) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
			{
				return;
			}
		}
		nearReachedRun = run;
		FloorMap floorMap = map;
		nearReach = reach;
		float num6 = reach / floorMap.cellSize;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
		double num7 = Math.Ceiling(num6);
		FloorMap floorMap2 = map;
		bool flag = floorMap2.depth <= 0;
		nint num8 = (nint)typeof(Math);
		nint num10 = default;
		if (!flag)
		{
			object obj5 = 0.0 - num7;
			object obj7 = default;
			object obj6 = obj7;
			object obj8 = 0;
			nint num9 = (nint)typeof(Math);
			FloorMap floorMap3 = floorMap2;
			FloorMap floorMap4 = default;
			bool flag9;
			do
			{
				bool flag2 = (nint)obj5 >= floorMap2.width;
				object obj9 = obj5;
				num10 = unchecked((nint)null);
				if (!flag2)
				{
					double num11 = num7 + num7;
					obj6 = ~num11;
					object obj10 = obj5;
					nint num12 = unchecked((nint)null);
					int[] array = (int[])(object)floorMap4;
					object obj11 = 0;
					nint num13 = num9;
					bool flag8;
					do
					{
						if ((nint)obj11 < floorMap2.width)
						{
							num13 = (nint)map;
							if (reachedInRun != null)
							{
								array = reachedInRun;
								object obj12 = obj8;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v666 @ rcx_v25 (Il2CppClass<System.Math>)+90]");
								object obj13 = obj12 * 0;
								object obj14 = obj10 + obj13;
								double num14 = (double)obj14 + num7;
								bool flag3 = array[num14] != run;
								num13 = (nint)num14;
								if (!flag3)
								{
									num12++;
									num13 = (nint)num14;
								}
							}
						}
						floorMap3 = (FloorMap)(object)(obj6 + obj11);
						bool flag4 = (nint)floorMap3 < 0;
						int[] array2 = array;
						if (!flag4)
						{
							num13 = (nint)map;
							bool flag5 = reachedInRun == null;
							array2 = array;
							if (!flag5)
							{
								array2 = reachedInRun;
								object obj15 = obj8;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v666 @ rcx_v25 (Il2CppClass<System.Math>)+90]");
								object obj16 = obj15 * 0;
								double num15 = (double)obj16 - num7;
								double num16 = num15 + (double)obj10;
								num13 = (nint)(num16 - 1);
								bool flag6 = array2[num13] != run;
								floorMap3 = (FloorMap)run;
								if (!flag6)
								{
									num12--;
									floorMap3 = (FloorMap)run;
								}
							}
						}
						bool flag7 = (nint)obj10 < 0;
						floorMap4 = (FloorMap)(object)array2;
						if (!flag7)
						{
							FloorMap floorMap5 = map;
							num13 = (nint)windowCounts;
							object obj17 = obj8 * floorMap5.width;
							floorMap4 = (FloorMap)(object)(obj17 + obj10);
							floorMap3 = floorMap4;
						}
						obj9 = obj10 + 1;
						object obj18 = obj11 + 1;
						flag8 = (nint)obj9 < floorMap2.width;
						num10 = num12;
						num9 = num13;
						obj10 = obj9;
						array = (int[])(object)floorMap4;
						obj11 = obj18;
					}
					while (flag8);
				}
				obj8++;
				flag9 = (nint)obj8 < floorMap2.depth;
				obj7 = obj6;
				num8 = num9;
				floorMap2 = floorMap3;
			}
			while (flag9);
		}
		if (floorMap2.width <= 0)
		{
			return;
		}
		object obj19 = 0.0 - num7;
		object obj20 = 0;
		do
		{
			if ((nint)obj19 < floorMap2.depth)
			{
				double num17 = num7 + num7;
				object obj7 = ~num17;
				object obj21 = 0;
				nint num18 = num10;
				object obj22 = 0;
				object obj23 = obj19;
				nint num19 = num8;
				bool flag13;
				do
				{
					if ((nint)obj21 < floorMap2.depth)
					{
						FloorMap floorMap6 = map;
						num19 = (nint)windowCounts;
						object obj24 = obj21 * floorMap6.width;
						num18 = (nint)(obj24 + obj20);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v749 @ rcx_v14 (Il2CppClass<System.Math>)+20+v747 @ r8_v11 (Il2CppMethodInfo)*4]");
						if ((nint)0 > (nint)0)
						{
							obj22++;
						}
					}
					nint num20 = (nint)(obj21 + obj7);
					if (num20 >= 0)
					{
						FloorMap floorMap7 = map;
						num19 = (nint)windowCounts;
						object obj25 = obj21 + obj7;
						object obj26 = obj25 * floorMap7.width;
						num18 = (nint)(obj26 + obj20);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v749 @ rcx_v14 (Il2CppClass<System.Math>)+20+v747 @ r8_v11 (Il2CppMethodInfo)*4]");
						bool flag10 = (nint)0 <= (nint)0;
						num20 = num18;
						if (!flag10)
						{
							obj22--;
							num20 = num18;
						}
					}
					bool flag11 = (nint)obj23 < 0;
					floorMap2 = (FloorMap)num20;
					if (!flag11)
					{
						bool flag12 = (nint)obj22 <= 0;
						floorMap2 = (FloorMap)num20;
						if (!flag12)
						{
							FloorMap floorMap8 = map;
							num18 = (nint)nearReachedInRun;
							object obj27 = obj23 * floorMap8.width;
							num19 = (nint)(obj27 + obj20);
							floorMap2 = (FloorMap)run;
							_ = run;
						}
					}
					obj23++;
					object obj9 = obj21 + 1;
					flag13 = (nint)obj23 < floorMap2.depth;
					num10 = num18;
					num8 = num19;
					obj21 = obj9;
				}
				while (flag13);
			}
			obj20++;
		}
		while ((nint)obj20 < floorMap2.width);
	}

	private void ReachNeighbours(int cell, float distance)
	{
		//IL_0032: Expected Obj, but got I4
		//IL_0043: Expected Obj, but got I4
		//IL_005c: Expected Obj, but got I4
		//IL_006a: Expected I, but got Obj
		//IL_0541: Expected Obj, but got I
		//IL_0557: Expected Obj, but got I4
		//IL_056c: Expected Obj, but got I
		//IL_00dd: Expected Obj, but got I
		//IL_00ed: Expected Obj, but got I
		//IL_0114: Expected Obj, but got I
		//IL_0582: Expected Obj, but got I4
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Expected Obj, but got Unknown
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Expected Obj, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_01cc: Expected I4, but got Obj
		//IL_05c8: Expected Obj, but got I
		//IL_05de: Expected Obj, but got I4
		//IL_0610: Expected Obj, but got I
		//IL_0250: Expected Obj, but got I4
		//IL_02cb: Expected Obj, but got I4
		//IL_0626: Expected Obj, but got I4
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Expected Obj, but got Unknown
		//IL_03cf: Expected I4, but got Obj
		//IL_051c: Expected I, but got Obj
		//IL_0303: Expected Obj, but got I4
		//IL_0310: Expected I4, but got Obj
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Expected Obj, but got Unknown
		//IL_0367: Expected I4, but got Obj
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Expected Obj, but got Unknown
		//IL_0488: Expected I4, but got Obj
		FloorMap floorMap = map;
		int num = cell / floorMap.width;
		int num2 = cell % floorMap.width;
		object obj = 0;
		float num3 = distance;
		object obj2 = 0;
		int num4 = num;
		int num5 = num2;
		object obj3 = 0;
		nint num6 = (nint)typeof(FloorFlood);
		int num7 = num2;
		while (true)
		{
			if (obj == null)
			{
				obj = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v781 @ r8_v13 (Il2CppClass<GameScripts.FloorMaps.FloorFlood>)+98]");
			object obj4 = 0;
			object obj5 = obj4;
			object obj6 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ rcx_v6+18]");
			if ((nint)obj6 >= 0)
			{
				break;
			}
			if (obj == null)
			{
				obj = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v781 @ r8_v13 (Il2CppClass<GameScripts.FloorMaps.FloorFlood>)+98]");
			object obj7 = 0;
			object obj8 = obj7;
			int num8 = num5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v146 @ rax_v11+20+v100 @ r12_v3]");
			object obj9 = (nint)num8 + (nint)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v781 @ r8_v13 (Il2CppClass<GameScripts.FloorMaps.FloorFlood>)+98]");
			object obj10 = 0;
			object obj11 = obj10;
			FloorMap floorMap2 = map;
			int num9 = num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rcx_v9+24+v100 @ r12_v3]");
			object obj12 = (nint)num9 + (nint)0;
			if ((nint)obj9 < 0 || (nint)obj9 >= floorMap2.width || (nint)obj12 < 0 || (nint)obj12 >= floorMap2.depth)
			{
				goto IL_0587;
			}
			int[] blockedNearby = floorMap2.blockedNearby;
			object obj13 = obj12 * floorMap2.width;
			num7 = (int)(obj13 + obj9);
			if (blockedNearby[num7] != 0)
			{
				goto IL_0587;
			}
			if (obj == null)
			{
				obj = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v781 @ r8_v13 (Il2CppClass<GameScripts.FloorMaps.FloorFlood>)+98]");
			object obj14 = 0;
			object obj15 = obj14;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ r12_v3+20+v160 @ rcx_v13]");
			object obj16;
			if ((nint)0 == 0)
			{
				obj16 = 0;
			}
			else
			{
				if (obj == null)
				{
					obj = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v781 @ r8_v13 (Il2CppClass<GameScripts.FloorMaps.FloorFlood>)+98]");
				object obj17 = 0;
				object obj18 = obj17;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ r12_v3+24+v161 @ rcx_v27]");
				bool flag = (nint)0 < (nint)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ r12_v3+24+v161 @ rcx_v27]");
				bool flag2 = (nint)0 == 0;
				bool flag3 = !flag;
				bool flag4 = !flag2;
				obj16 = flag4 & flag3;
			}
			if (obj16 != null)
			{
				FloorMap floorMap3 = map;
				int[] blockedNearby2 = floorMap3.blockedNearby;
				object obj19 = num * floorMap3.width;
				num7 = (int)(obj19 + obj9);
				if (blockedNearby2[num7] != 0)
				{
					goto IL_0587;
				}
				FloorMap floorMap4 = map;
				object obj20 = obj12 * floorMap4.width;
				num7 = (int)floorMap4.blockedNearby;
				object obj21 = num2 + obj20;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ rdx_v6 (System.Int32)+20+v498 @ rcx_v25*4]");
				if ((nint)0 != 0)
				{
					goto IL_0587;
				}
			}
			FloorMap floorMap5 = map;
			object obj22 = obj12 * floorMap5.width;
			int num10 = (int)(obj22 + obj9);
			bool flag5 = IsStepClear(cell, num10);
			bool flag6 = !flag5;
			num7 = cell;
			if (!flag6)
			{
				float num11 = ((obj16 == null) ? 1f : 1.4142135f);
				FloorMap floorMap6 = map;
				bool flag7 = reachedInRun == null;
				float num12 = num11 * floorMap6.cellSize;
				num3 = num12 + distance;
				if (!flag7)
				{
					num7 = (int)reachedInRun;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ rdx_v6 (System.Int32)+20+v106 @ rsi_v10 (System.Int32)*4]");
					if ((nint)0 == run)
					{
						float[] array = distances;
						if (!(num3 < array[num10]))
						{
							goto IL_050e;
						}
					}
				}
				Reach(num10, num3, cell);
				num7 = num10;
			}
			goto IL_050e;
			IL_050e:
			num6 = (nint)typeof(FloorFlood);
			goto IL_0587;
			IL_0587:
			obj3++;
			obj2 += 8;
			num4 = num;
			num5 = num2;
		}
	}

	private unsafe void CollectCircles(IReadOnlyList<AvoidedCircle> avoidedCircles, Vector2 start)
	{
		//IL_002c: Expected Obj, but got I4
		//IL_0035: Expected Obj, but got I4
		//IL_003e: Expected Obj, but got I4
		//IL_0443: Expected I, but got Obj
		//IL_0053: Expected Obj, but got I
		//IL_005c: Expected Obj, but got I4
		//IL_00d3: Expected I, but got Obj
		//IL_0282: Expected Obj, but got I
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_010b: Expected Obj, but got I
		//IL_0114: Expected Obj, but got I4
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Expected Obj, but got Unknown
		//IL_02c5: Expected Obj, but got I
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Expected Obj, but got Unknown
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Expected Obj, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected Obj, but got Unknown
		//IL_01ed: Expected Obj, but got I
		//IL_01c4: Expected Obj, but got I4
		//IL_02fb: Expected Obj, but got I
		//IL_031b: Expected Obj, but got I
		//IL_033e: Expected Obj, but got I4
		//IL_022c: Expected VT, but got Ref
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Expected Obj, but got Unknown
		List<Circle> list = circles;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v2 (System.Collections.Generic.List`1<GameScripts.FloorMaps.FloorFlood+Circle>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		object obj12 = default;
		object obj22 = default;
		object obj24 = default;
		object obj25 = default;
		object obj30 = default;
		while (true)
		{
			nint num = (nint)avoidedCircles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v309 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.FloorMaps.FloorFlood+AvoidedCircle>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0093;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v309 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.FloorMaps.FloorFlood+AvoidedCircle>>)+90]");
			object obj4 = 0;
			object obj5 = 0;
			while (true)
			{
				object obj6 = obj5 + obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ r8_v17+v400 @ rax_v32*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<AvoidedCircle>))
				{
					break;
				}
				obj5++;
				object obj7 = obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v309 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.FloorMaps.FloorFlood+AvoidedCircle>>)+126]");
				if ((nint)obj7 < 0)
				{
					continue;
				}
				goto IL_0093;
			}
			object obj8 = obj5 + obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ r8_v17+8+v458 @ rcx_v26*8]");
			object obj9 = (nint)0 + (nint)19;
			object obj10 = obj9 << 4;
			object obj11 = obj10 + num;
			goto IL_00a2;
			IL_00a2:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v455 @ rax_v5] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12))
			{
				break;
			}
			nint num2 = (nint)avoidedCircles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v475 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.FloorMaps.FloorFlood+AvoidedCircle>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_014b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v475 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.FloorMaps.FloorFlood+AvoidedCircle>>)+90]");
			object obj13 = 0;
			object obj14 = 0;
			while (true)
			{
				object obj15 = obj14 + obj14;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v490 @ r8_v14+v493 @ rax_v23*8]");
				if (0 == (nint)typeof(IReadOnlyList<AvoidedCircle>))
				{
					break;
				}
				obj14++;
				object obj16 = obj14;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v475 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.FloorMaps.FloorFlood+AvoidedCircle>>)+126]");
				if ((nint)obj16 < 0)
				{
					continue;
				}
				goto IL_014b;
			}
			object obj17 = obj14 + obj14;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v490 @ r8_v14+8+v551 @ rcx_v20*8]");
			object obj18 = (nint)0 + (nint)19;
			object obj19 = obj18 << 4;
			object obj20 = obj19 + num2;
			goto IL_015a;
			IL_014b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_015a;
			IL_015a:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v548 @ rax_v7] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v568 @ rax_v8+C]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015CF0");
				if (obj == null)
				{
					obj = 1;
				}
				List<Circle> list2 = circles;
				object obj21 = start - obj22;
				object obj23 = obj24 - obj25;
				object obj26 = obj21 * obj21;
				object obj27 = obj23 * obj23;
				object obj28 = obj27 + obj26;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rcx_v14 (System.Collections.Generic.List`1<GameScripts.FloorMaps.FloorFlood+Circle>)+1C]");
				_ = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rcx_v14 (System.Collections.Generic.List`1<GameScripts.FloorMaps.FloorFlood+Circle>)+10]");
				object obj29 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rcx_v14 (System.Collections.Generic.List`1<GameScripts.FloorMaps.FloorFlood+Circle>)+18]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v156 @ r8_v9+18]");
				object obj32;
				object obj33;
				if (num3 >= 0)
				{
					list2.AddWithResize((Circle)(&obj30));
					object obj31 = obj3 + 1;
					obj32 = obj25;
					obj33 = obj22;
					obj2 = obj31;
					obj3 = obj31;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rcx_v14 (System.Collections.Generic.List`1<GameScripts.FloorMaps.FloorFlood+Circle>)+18]");
				object obj34 = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rcx_v14 (System.Collections.Generic.List`1<GameScripts.FloorMaps.FloorFlood+Circle>)+18]");
				object obj35 = (nint)0 + (nint)2;
				object obj36 = obj35 + obj35;
				obj32 = obj25;
				obj30 = 0;
				obj33 = obj22;
			}
			obj3++;
			obj2 = obj3;
			continue;
			IL_0093:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00a2;
		}
	}

	private unsafe void MarkCircleCells()
	{
		//IL_035d: Expected Obj, but got I4
		//IL_0366: Expected Obj, but got I4
		//IL_036f: Expected Obj, but got I4
		//IL_0378: Expected Obj, but got I4
		//IL_0078: Expected VT, but got Ref
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected Obj, but got Unknown
		//IL_0150: Expected Obj, but got I4
		//IL_0158: Expected VT, but got Ref
		//IL_016e: Invalid comparison between F8 and I4
		//IL_018f: Invalid comparison between F8 and I4
		//IL_01af: Invalid comparison between F8 and I4
		//IL_01d0: Invalid comparison between F8 and I4
		//IL_0217: Expected I4, but got F8
		//IL_0242: Expected F8, but got Ref
		//IL_0477: Expected I4, but got F8
		//IL_0480: Expected Obj, but got I4
		//IL_0488: Expected VT, but got Obj
		//IL_027b: Expected VT, but got Obj
		//IL_025e: Expected Obj, but got I4
		//IL_026c: Expected F8, but got Obj
		//IL_029c: Expected I4, but got F8
		//IL_02a5: Expected Obj, but got I4
		List<Circle> list = circles;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		object obj6 = default;
		object obj7 = default;
		object obj8 = default;
		float num8 = default;
		float num9 = default;
		double num10 = default;
		object obj13 = default;
		object obj14 = default;
		while (true)
		{
			object obj5 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rax_v7 (System.Collections.Generic.List`1<GameScripts.FloorMaps.FloorFlood+Circle>)+18]");
			if ((nint)obj5 >= 0)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C00C60");
			Transform transform = map.transform;
			float num = transform.position.y;
			Vector2Int coordinates = map.GetCoordinates((Vector3)(&obj6));
			FloorMap floorMap = map;
			double a = (double)obj7 / (double)floorMap.cellSize;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
			double num2 = Math.Ceiling(a);
			double num3 = num2 + 1.0;
			double num4 = (double)obj8 + num3;
			double num5 = (double)obj8 - num3;
			if (!(num5 > num4))
			{
				double num6 = (double)coordinates + num3;
				double num7 = (double)coordinates - num3;
				object obj9 = obj2;
				num8 = num8;
				num9 = num9;
				num10 = num10;
				int num11 = 0;
				object obj10 = 0;
				Vector3 vector = (Vector3)(&obj6);
				double num12 = num4;
				bool flag4;
				do
				{
					bool flag = num7 > num6;
					object obj11 = obj9;
					float num13 = num8;
					float num14 = num9;
					double num15 = num10;
					float num16 = num;
					double num17 = num2;
					int num18 = num11;
					double num19 = num7;
					object obj12 = obj10;
					Vector3 vector2 = vector;
					double num20 = num3;
					if (!flag)
					{
						do
						{
							FloorMap floorMap2 = map;
							if (!(num19 < 0.0) && num19 < (double)floorMap2.width && !(num5 < 0.0) && num5 < (double)floorMap2.depth)
							{
								double num21 = num5 * (double)floorMap2.width;
								num15 = num21 + num19;
								Vector3 cellCentre = floorMap2.GetCellCentre((int)num15);
								num14 = cellCentre.z;
								bool flag2 = obj11 != null;
								num20 = (nint)(&obj13);
								if (!flag2)
								{
									obj11 = 1;
									num20 = (double)typeof(FloorFlood);
								}
								float num22 = cellCentre.x - (float)obj14;
								float num23 = num14 - (float)obj7;
								float num24 = num22 * num22;
								float num25 = num23 * num23;
								num16 = num25 + num24;
								num17 = (double)obj7 * (double)obj7;
								bool flag3 = !(num17 > (double)num16);
								num13 = cellCentre.x;
								num18 = (int)num15;
								obj12 = 0;
								vector2 = (Vector3)floorMap2;
								if (!flag3)
								{
									vector2 = (Vector3)inCircleInRun;
									_ = run;
									num13 = cellCentre.x;
									num18 = (int)num15;
									obj12 = 0;
									num20 = num15;
								}
							}
							num19++;
						}
						while (!(num19 > num6));
						obj9 = obj11;
						num8 = num13;
						num9 = num14;
						num10 = num15;
						num = num16;
						num2 = num17;
						num11 = num18;
						obj10 = obj12;
						vector = vector2;
						num12 = num4;
						num3 = num20;
					}
					num5++;
					flag4 = !(num5 > num12);
					obj2 = obj9;
				}
				while (flag4);
			}
			list = circles;
			obj3 = obj + 1;
			obj = obj3;
			obj6 = obj7;
			obj4 = obj3;
		}
	}

	private bool IsStepClear(int fromCell, int toCell)
	{
		//IL_02c2: Expected I4, but got Obj
		//IL_00ca: Expected Obj, but got I4
		//IL_00d3: Expected Obj, but got I4
		//IL_016b: Invalid comparison between F4 and Obj
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Expected Obj, but got Unknown
		int[] array = inCircleInRun;
		if (inCircleInRun != null)
		{
			if (array[toCell] != run)
			{
				goto IL_027d;
			}
			if ((object)map != null)
			{
				Vector3 cellCentre = map.GetCellCentre(fromCell);
				if ((object)map != null)
				{
					Vector3 cellCentre2 = map.GetCellCentre(toCell);
					List<Circle> list = circles;
					if (circles != null)
					{
						object obj = 0;
						object obj2 = 0;
						object obj4 = default;
						object obj5 = default;
						while (true)
						{
							object obj3 = obj;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v136 @ rax_v15 (System.Collections.Generic.List`1<GameScripts.FloorMaps.FloorFlood+Circle>)+18]");
							if ((nint)obj3 >= 0)
							{
								break;
							}
							if (circles != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C00C60");
								float num = cellCentre2.x - (float)obj4;
								float num2 = cellCentre2.z - (float)obj5;
								float num3 = num * num;
								float num4 = num2 * num2;
								float num5 = num4 + num3;
								object obj6 = obj5 * obj5;
								if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6))
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
									object obj7 = obj4 >> 32;
									if (obj7 != null)
									{
										float num6 = cellCentre.z - (float)obj5;
										float num7 = cellCentre.x - (float)obj4;
										float num8 = num6 * num6;
										float num9 = num7 * num7;
										float num10 = num8 + num9;
										if (num10 < num5)
										{
											goto IL_022b;
										}
									}
									return false;
								}
								goto IL_022b;
							}
							goto IL_02b4;
							IL_022b:
							list = circles;
							obj2++;
							if (circles != null)
							{
								obj = obj2;
								continue;
							}
							goto IL_02b4;
						}
						goto IL_027d;
					}
				}
			}
		}
		goto IL_02b4;
		IL_027d:
		return true;
		IL_02b4:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe bool IsStretchClear(Vector3 from, Vector3 to)
	{
		//IL_02eb: Expected I4, but got Obj
		//IL_0018: Expected VT, but got Ref
		//IL_0018: Expected VT, but got Ref
		//IL_006c: Expected Obj, but got I4
		//IL_0075: Expected Obj, but got I4
		//IL_0105: Expected Obj, but got VT
		//IL_010d: Invalid comparison between Obj and F4
		//IL_013c: Expected VT, but got F4
		//IL_013c: Expected VT, but got F4
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected Obj, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected Obj, but got Unknown
		//IL_018e: Invalid comparison between F4 and I4
		//IL_019d: Invalid comparison between F4 and I4
		//IL_024b: Expected Obj, but got F4
		//IL_0263: Invalid comparison between F4 and I4
		//IL_0272: Invalid comparison between F4 and I4
		//IL_0323: Expected Obj, but got I4
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Expected Obj, but got Unknown
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Expected Obj, but got Unknown
		if ((object)map != null)
		{
			float num = default;
			object obj = default;
			if (!map.IsLineFree((Vector3)(&num), (Vector3)(&obj)))
			{
				goto IL_02cf;
			}
			List<Circle> list = circles;
			if (circles != null)
			{
				object obj2 = 0;
				object obj3 = 0;
				object obj5 = default;
				Vector2 vector = default;
				while (true)
				{
					object obj4 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ rax_v12 (System.Collections.Generic.List`1<GameScripts.FloorMaps.FloorFlood+Circle>)+18]");
					if ((nint)obj4 < 0)
					{
						if (circles == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C00C60");
						float num2 = from.x - (float)obj5;
						float num3 = from.z - (float)vector;
						float num4 = num2 * num2;
						float num5 = num3 * num3;
						float num6 = num5 + num4;
						object obj6 = vector * vector;
						bool flag;
						bool flag2;
						bool flag3;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num6))
						{
							float num7 = DistanceToStretch(vector, (Vector2)from.x, (Vector2)to.x);
							float num8 = (float)vector - num7;
							object obj7 = vector ^ num7;
							object obj8 = vector ^ num8;
							object obj9 = obj7 & obj8;
							flag = (nint)obj9 < 0;
							flag2 = num8 < 0f;
							flag3 = num8 == 0f;
						}
						else
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm2,0Ch\"");
							if (obj5 == null)
							{
								goto IL_02cf;
							}
							float num9 = to.z - from.z;
							float num10 = to.x - from.x;
							float num11 = num9 * num3;
							float num12 = num10 * num2;
							float num13 = num11 + num12;
							float num14 = 0f - num13;
							object obj10 = num13 & num14;
							flag = (nint)obj10 < 0;
							flag2 = num14 < 0f;
							flag3 = num14 == 0f;
						}
						bool flag4 = flag2 == flag;
						object obj11 = !flag3;
						object obj12 = flag4 & obj11;
						if (obj12 == null)
						{
							list = circles;
							obj3++;
							if (circles == null)
							{
								break;
							}
							obj2 = obj3;
							continue;
						}
						goto IL_02cf;
					}
					return true;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_02cf:
		return false;
	}

	private static float DistanceToStretch(Vector2 point, Vector2 start, Vector2 end)
	{
		//IL_000d: Expected Obj, but got VT
		//IL_005c: Expected F4, but got I4
		//IL_01d5: Expected I, but got Obj
		//IL_0084: Expected Obj, but got VT
		//IL_00c3: Invalid comparison between I4 and F4
		//IL_00d2: Expected F4, but got I4
		//IL_0158: Expected F4, but got I4
		object obj = end - start;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		object obj5 = obj * obj;
		object obj6 = obj2 * obj2;
		object obj7 = obj6 + obj5;
		bool flag = (nint)obj7 <= 0;
		float num = 0f;
		object obj9 = default;
		if (!flag)
		{
			object obj8 = obj9 - obj4;
			object obj10 = point - start;
			object obj11 = obj8 * obj2;
			object obj12 = obj10 * obj;
			object obj13 = obj11 + obj12;
			float num2 = (float)obj13 / (float)obj7;
			bool flag2 = 0f > num2;
			num = 0f;
			if (!flag2)
			{
				bool flag3 = !(1f > num2);
				num = 1f;
				if (!flag3)
				{
					num = num2;
				}
			}
		}
		float num3 = (float)obj * num;
		float num4 = (float)obj2 * num;
		float num5 = num3 + (float)start;
		float num6 = num4 + (float)obj4;
		nint num7 = (nint)typeof(Math);
		float num8 = (float)point - num5;
		float num9 = (float)obj9 - num6;
		float num10 = num8 * num8;
		float num11 = num9 * num9;
		float num12 = num10 + num11;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rcx_v2 (Il2CppClass<System.Math>)+DC]");
		if ((nint)0 <= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
			return 0f;
		}
		double num13 = Math.Sqrt(num12);
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
		return (float)num13;
	}

	private static Vector2 Flat(Vector3 position)
	{
		Vector2 result = default;
		return result;
	}

	private void Reach(int cell, float distance, int parent)
	{
		int[] array = reachedInRun;
		array[cell] = run;
		float[] array2 = distances;
		array2[cell] = distance;
		int[] array3 = parents;
		array3[cell] = parent;
		Push(cell, distance);
	}

	private unsafe void Push(int cell, float distance)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Ref, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Ref, but got Unknown
		//IL_00e2: Expected Obj, but got I4
		//IL_010b: Expected I4, but got Obj
		int[] array = heapCells;
		if (heapCount == array.Length)
		{
			ref int[] array2 = ref *(int[]*)(this + 40);
			int newSize = heapCount + heapCount;
			Array.Resize(ref array2, newSize);
			ref float[] array3 = ref *(float[]*)(this + 48);
			int newSize2 = heapCount + heapCount;
			Array.Resize(ref array3, newSize2);
		}
		int num = heapCount;
		int num2 = heapCount + 1;
		heapCount = num2;
		if (heapCount > 0)
		{
			bool flag;
			do
			{
				float[] array4 = heapDistances;
				object obj = num - 1;
				object obj2 = obj >> 31;
				object obj3 = obj - obj2;
				int num3 = obj3 >> 1;
				if (!(distance < array4[num3]))
				{
					break;
				}
				int[] array5 = heapCells;
				array5[num] = array5[num3];
				float[] array6 = heapDistances;
				array6[num] = array6[num3];
				flag = num3 > 0;
				num = num3;
			}
			while (flag);
		}
		int[] array7 = heapCells;
		int num4 = default;
		array7[num4] = cell;
		float[] array8 = heapDistances;
		array8[num4] = distance;
	}

	private unsafe bool TryPopNearest(out int cell, out float distance)
	{
		//IL_0406: Expected I4, but got Obj
		//IL_00ab: Expected Ref, but got F4
		//IL_015c: Expected Obj, but got I4
		//IL_0173: Expected Obj, but got I4
		//IL_017c: Expected Obj, but got I4
		//IL_0185: Expected Obj, but got I4
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Expected Obj, but got Unknown
		//IL_03ed: Expected F4, but got I
		//IL_025e: Invalid comparison between F4 and I
		//IL_01cd: Invalid comparison between F4 and I
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected Obj, but got Unknown
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected Obj, but got Unknown
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Expected Obj, but got Unknown
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Expected Obj, but got Unknown
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Expected Obj, but got Unknown
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Expected Obj, but got Unknown
		ref int reference = ref *(int*)4294967295L;
		ref float reference2 = ref *(float*)null;
		object obj;
		if (heapCount != 0)
		{
			int[] array = heapCells;
			if (heapCells != null)
			{
				reference = ref *(int*)array[0];
				float[] array2 = heapDistances;
				if (heapDistances != null)
				{
					reference2 = ref *(float*)array2[0];
					int num = heapCount;
					int num2 = --heapCount;
					if (num2 <= 0)
					{
						goto IL_0406;
					}
					int[] array3 = heapCells;
					if (heapCells != null)
					{
						float[] array4 = heapDistances;
						if (heapDistances != null)
						{
							bool flag = num2 <= 1;
							obj = 0;
							if (flag)
							{
								goto IL_0369;
							}
							object obj2 = 0;
							object obj3 = 1;
							object obj4 = 1;
							while (true)
							{
								object obj5 = obj3 + 1;
								object obj6;
								float[] array6;
								if ((nint)obj5 < heapCount)
								{
									float[] array5 = heapDistances;
									if (heapDistances == null)
									{
										break;
									}
									float num3 = array5[obj4];
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r9_v11 (System.Single[])+24+v72 @ r8_v8*4]");
									if (num3 > 0f)
									{
										obj6 = obj3 + 1;
										obj4++;
										array6 = heapDistances;
										goto IL_0245;
									}
								}
								array6 = heapDistances;
								if (heapDistances == null)
								{
									break;
								}
								obj6 = obj3;
								goto IL_0245;
								IL_0245:
								float num4 = array6[obj4];
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rdx_v5 (System.Single[])+1C+v77 @ r9_v3 (System.Int32)*4]");
								if (num4 < 0f)
								{
									int[] array7 = heapCells;
									if (heapCells == null)
									{
										break;
									}
									array7[obj2] = array7[obj4];
									float[] array8 = heapDistances;
									if (heapDistances == null)
									{
										break;
									}
									array8[obj2] = array8[obj4];
									object obj7 = obj6 * 2;
									object obj8 = obj7 + 1;
									object obj9 = obj4 * 2;
									object obj10 = obj9 + 1;
									bool flag2 = (nint)obj8 < heapCount;
									obj2 = obj4;
									obj3 = obj8;
									obj4 = obj10;
									if (flag2)
									{
										continue;
									}
								}
								goto IL_0369;
							}
						}
					}
				}
			}
			goto IL_03f8;
		}
		return false;
		IL_03f8:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0406:
		return true;
		IL_0369:
		int[] array9 = heapCells;
		if (heapCells != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rdx_v4 (System.Int32[])+1C+v77 @ r9_v3 (System.Int32)*4]");
			array9[obj] = 0;
			float[] array10 = heapDistances;
			if (heapDistances != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rdx_v5 (System.Single[])+1C+v77 @ r9_v3 (System.Int32)*4]");
				array10[obj] = 0f;
				goto IL_0406;
			}
		}
		goto IL_03f8;
	}

	private void SiftDown(int cell, float distance)
	{
		//IL_001d: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_003d: Expected Obj, but got I4
		//IL_0046: Expected Obj, but got I4
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Expected Obj, but got Unknown
		//IL_0074: Invalid comparison between F4 and I
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected Obj, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected Obj, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected Obj, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected Obj, but got Unknown
		bool flag = heapCount <= 1;
		object obj = 0;
		if (!flag)
		{
			object obj2 = 0;
			object obj3 = 1;
			object obj4 = 1;
			bool flag2;
			do
			{
				object obj5 = obj4 + 1;
				object obj6;
				float[] array2;
				if ((nint)obj5 < heapCount)
				{
					float[] array = heapDistances;
					float num = array[obj3];
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v137 @ rdx_v11 (System.Single[])+24+v39 @ r9_v6*4]");
					if (num > 0f)
					{
						obj6 = obj4 + 1;
						obj3++;
						array2 = array;
						goto IL_00d0;
					}
				}
				array2 = heapDistances;
				obj6 = obj4;
				goto IL_00d0;
				IL_00d0:
				if (!(array2[obj3] < distance))
				{
					break;
				}
				int[] array3 = heapCells;
				array3[obj2] = array3[obj3];
				float[] array4 = heapDistances;
				array4[obj2] = array4[obj3];
				object obj7 = obj6 * 2;
				object obj8 = obj7 + 1;
				object obj9 = obj3 * 2;
				object obj10 = obj9 + 1;
				flag2 = (nint)obj8 < heapCount;
				obj2 = obj3;
				obj3 = obj10;
				obj4 = obj8;
			}
			while (flag2);
		}
		int[] array5 = heapCells;
		array5[obj] = cell;
		float[] array6 = heapDistances;
		array6[obj] = distance;
	}

	static FloorFlood()
	{
		//IL_006e: Expected I, but got Obj
		//IL_007e: Expected Obj, but got I
		Vector2Int[] array = new Vector2Int[8];
		_ = 1;
		_ = 4294967295L;
		_ = 0;
		_ = 0;
		_ = 1;
		_ = 1;
		_ = 4294967295L;
		_ = -1;
		nint num = (nint)typeof(FloorFlood);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ rax_v13 (Il2CppClass<GameScripts.FloorMaps.FloorFlood>)+98]");
		object obj = 0;
		obj = array;
	}
}
