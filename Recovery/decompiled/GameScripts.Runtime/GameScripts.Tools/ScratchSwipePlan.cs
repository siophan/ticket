using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Tools;

public class ScratchSwipePlan
{
	public class Move
	{
		private readonly Vector2[] points;

		private readonly Vector2 foilSize;

		private readonly int Row__BackingField;

		public int Row => Row__BackingField;

		public Vector2 Start
		{
			get
			{
				//IL_0044: Expected VT, but got Obj
				Vector2[] array = points;
				Vector2 result = default;
				if (array.Length > 0)
				{
					return result;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (Vector2)ex;
			}
		}

		public Move(Vector2[] points, int row, Vector2 foilSize)
		{
			this.points = points;
			this.foilSize = foilSize;
			Row__BackingField = row;
		}

		public Vector2 GetPointAlong(float share, Vector2 from)
		{
			//IL_03fb: Expected VT, but got Obj
			//IL_006a: Expected Obj, but got I4
			//IL_0073: Expected Obj, but got I4
			//IL_007c: Expected F4, but got I4
			//IL_0171: Invalid comparison between I4 and F4
			//IL_0450: Expected Obj, but got I4
			//IL_0459: Expected Obj, but got I4
			//IL_0191: Expected F4, but got I4
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Expected Obj, but got Unknown
			//IL_03c3: Expected Obj, but got I4
			//IL_0307: Invalid comparison between F4 and I4
			//IL_02ad: Expected Obj, but got I4
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Expected Obj, but got Unknown
			Vector2[] array = points;
			if (points != null)
			{
				Vector2[] array2 = points;
				object obj = 1;
				object obj2 = 1;
				float num = 0f;
				Vector2 vector2 = default;
				bool flag;
				do
				{
					if ((nint)obj < array.Length)
					{
						Vector2 vector;
						if ((nint)obj2 == 1)
						{
							if (array2 == null)
							{
								break;
							}
							vector = from;
						}
						else
						{
							if (array2 == null)
							{
								break;
							}
							vector = vector2;
						}
						float length = GetLength(vector, vector2);
						array2 = points;
						num += length;
						obj2++;
						flag = points != null;
						obj = obj2;
						array = points;
						continue;
					}
					float num2;
					if (0f > share)
					{
						num2 = 0f;
					}
					else
					{
						bool flag2 = share > 1f;
						num2 = 1f;
						if (!flag2)
						{
							num2 = share;
						}
					}
					Vector2[] array3 = points;
					float num3 = num2 * num;
					bool flag3 = points == null;
					object obj3 = 1;
					object obj4 = 1;
					if (flag3)
					{
						break;
					}
					while (true)
					{
						if ((nint)obj3 < array3.Length)
						{
							Vector2 vector3;
							if ((nint)obj4 == 1)
							{
								vector3 = from;
							}
							else
							{
								if (points == null)
								{
									break;
								}
								vector3 = vector2;
							}
							if (points == null)
							{
								break;
							}
							float length2 = GetLength(vector3, vector2);
							if (length2 < num3)
							{
								Vector2[] array4 = points;
								if (points == null)
								{
									break;
								}
								object obj5 = array4.Length - 1;
								if (obj4 != obj5)
								{
									array3 = points;
									num3 -= length2;
									obj4++;
									obj3 = obj4;
									continue;
								}
							}
							if (length2 > 0f)
							{
								if (points == null)
								{
									break;
								}
								float t = num3 / length2;
								return Vector2.Lerp(vector3, vector2, t);
							}
							if (points == null)
							{
								break;
							}
						}
						else
						{
							Vector2[] array5 = points;
							if (points == null)
							{
								break;
							}
							object obj6 = array5.Length - 1;
							if ((nint)obj6 >= array5.Length)
							{
								throw new IndexOutOfRangeException();
							}
						}
						return vector2;
					}
					break;
				}
				while (flag);
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector2)ex;
		}

		private float GetLength(Vector2 from, Vector2 to)
		{
			//IL_000d: Expected Obj, but got VT
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			//IL_00ac: Expected I, but got Obj
			//IL_0082: Expected F4, but got I4
			object obj = to - from;
			object obj3 = default;
			object obj4 = default;
			object obj2 = obj3 - obj4;
			object obj5 = obj * foilSize;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Tools.ScratchSwipePlan+Move)+1C]");
			object obj6 = obj2 * 0;
			nint num = (nint)typeof(Math);
			object obj7 = obj6 * obj6;
			object obj8 = obj5 * obj5;
			double d = (double)obj7 + (double)obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rcx_v2 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
				return 0f;
			}
			float result = (float)Math.Sqrt(d);
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
			return result;
		}
	}

	private const float OpenRowShare = 0.95f;

	private const float RowMiddleHalfHeightPerBand = 0.35f;

	private const float RowMiddleEdgeMargin = 0.15f;

	private readonly List<Move> moves;

	private Vector2 foilSize;

	private float bandWidth;

	private int rowCount;

	public int MoveCount
	{
		get
		{
			//IL_0041: Expected I4, but got Obj
			List<Move> list = moves;
			if (moves != null)
			{
				return list._size;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public Move GetMove(int index)
	{
		if (moves != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Move result = default;
			return result;
		}
		return (Move)(object)new NullReferenceException();
	}

	public void Build(Vector2 foilSize, float bandWidth, int passes, float edgeOvershoot, float turnShare)
	{
		//IL_00d1: Invalid comparison between F8 and I4
		//IL_02c3: Expected I4, but got F8
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Expected F4, but got Unknown
		//IL_035f: Expected VT, but got F4
		//IL_04cf: Expected Obj, but got I4
		//IL_04d9: Expected F4, but got I4
		//IL_00f9: Expected F8, but got I4
		//IL_036d: Invalid comparison between F4 and VT
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Expected Obj, but got Unknown
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Expected Obj, but got Unknown
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Expected F4, but got Unknown
		//IL_0516: Expected I, but got Obj
		//IL_0536: Expected Obj, but got I
		//IL_0546: Expected F4, but got I
		//IL_0556: Invalid comparison between F4 and I
		//IL_0128: Invalid comparison between VT and F4
		//IL_01d4: Expected F4, but got I
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Expected Obj, but got Unknown
		List<Move> list = moves;
		this.bandWidth = bandWidth;
		this.foilSize = foilSize;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		bool flag = list._size <= 0;
		int num = passes;
		if (!flag)
		{
			Array.Clear(list._items, 0, list._size);
			num = 0;
		}
		float num3 = default;
		float num2 = num3 / bandWidth;
		double num4 = Math.Ceiling(num2);
		object obj = default;
		float num5 = (float)obj * 0.5f;
		bool flag2 = !(num4 < 1.0);
		double num6 = num4;
		if (!flag2)
		{
			num6 = 1.0;
		}
		float num7 = num5 * bandWidth;
		rowCount = (int)num6;
		float num8 = num7 / (float)foilSize;
		float num9 = num8 + 1f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		float num10 = num8 ^ 0;
		double num11 = (double)num3 / num6;
		object obj2 = default;
		double num12 = num11 * (double)obj2;
		double num13 = num12 / (double)foilSize;
		float num14 = 0.5f / (float)num6;
		float num15 = 1f - num14;
		int num16 = 0;
		float num17 = 1f;
		Vector2 vector = (Vector2)num10;
		bool flag5;
		do
		{
			float num18 = (float)num16 + 0.5f;
			float num19 = num18 / (float)rowCount;
			float num20 = num17 - num19;
			bool flag3 = passes <= 0;
			object obj3 = 0;
			float num21 = rowCount;
			float num22 = num17;
			int num23 = num;
			float num24 = num15;
			Vector2 vector2 = vector;
			if (!flag3)
			{
				Vector2 vector4;
				bool flag4;
				do
				{
					if (obj3 == null && num16 > 0 && vector > (object)0.5f)
					{
						Vector2[] points = new Vector2[2];
						Vector2 vector3 = AddMove(num16, points);
						num = 0;
						num15 = num3;
						vector = vector3;
					}
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.5f) > System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref vector))
					{
						float num25 = num9;
					}
					else
					{
						float num25 = num10;
					}
					float num26 = num20 - num15;
					float num27 = num15;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj4 = num27 & 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj5 = num20 & 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					num19 = num26 & 0;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
					{
						obj4 = obj5;
					}
					nint num28 = (nint)typeof(Mathf);
					num21 = (float)obj4 * 1E-06f;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v633 @ rax_v16 (Il2CppClass<UnityEngine.Mathf>)+98]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v635 @ rcx_v13+4]");
					num17 = 0f;
					float num29 = num21;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v635 @ rcx_v13+4]");
					if (!(num29 > 0f))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v635 @ rcx_v13+4]");
						num21 = 0f;
					}
					Vector2[] points2;
					if (num21 > num19)
					{
						points2 = new Vector2[2];
					}
					else
					{
						points2 = new Vector2[3];
						double num30 = (double)vector + num13;
					}
					vector4 = AddMove(num16, points2);
					obj3++;
					flag4 = (nint)obj3 < passes;
					num = 0;
					num15 = num3;
					vector = vector4;
				}
				while (flag4);
				num22 = 1f;
				num23 = 0;
				num24 = num3;
				vector2 = vector4;
			}
			num16++;
			flag5 = num16 < rowCount;
			num17 = num22;
			num = num23;
			num15 = num24;
			vector = vector2;
		}
		while (flag5);
	}

	public int FindFirstMoveOfCoveredRow(ScratchSurface surface)
	{
		//IL_01a1: Expected I4, but got Obj
		List<Move> list = moves;
		if (moves != null)
		{
			int num = 0;
			int num2 = 0;
			object obj = default;
			Vector2 vector = default;
			while (true)
			{
				List<Move> list2 = moves;
				if (num < list._size)
				{
					if (moves == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,dword ptr [rax+20h]\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,dword ptr [rdi+24h]\"");
					if ((object)surface == null)
					{
						break;
					}
					float uncoveredShare = surface.GetUncoveredShare(vector, vector);
					if (!(uncoveredShare < 0.95f))
					{
						list = moves;
						num2++;
						if (moves == null)
						{
							break;
						}
						num = num2;
						continue;
					}
					return num2;
				}
				if (moves == null)
				{
					break;
				}
				return list2._size;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	private bool IsRowOpen(ScratchSurface surface, int row)
	{
		//IL_0073: Expected I4, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,dword ptr [rcx+24h]\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,r8d\"");
		if ((object)surface != null)
		{
			Vector2 vector = default;
			float uncoveredShare = surface.GetUncoveredShare(vector, vector);
			bool flag = uncoveredShare < 0.95f;
			return !flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private float GetRowY(int row)
	{
		float num = (float)row + 0.5f;
		float num2 = num / (float)rowCount;
		return 1f - num2;
	}

	private Vector2 AddMove(int row, Vector2[] points)
	{
		//IL_0146: Expected VT, but got I
		//IL_0146: Expected I4, but got Obj
		//IL_016b: Expected VT, but got Obj
		//IL_0108: Expected Obj, but got I4
		List<System.__Canon> list = (List<System.__Canon>)(object)moves;
		IntPtr intPtr = default;
		Move move = new Move(null, (int)points, (Vector2)(nint)intPtr);
		move.points = points;
		move.foilSize = foilSize;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Tools.ScratchSwipePlan)+1C]");
		_ = 0;
		move.Row__BackingField = row;
		int version = list._version + 1;
		list._version = version;
		System.__Canon[] items = list._items;
		if (list._size >= items.Length)
		{
			list.AddWithResize((System.__Canon)(object)move);
		}
		else
		{
			int size = list._size + 1;
			list._size = size;
			if (list._size >= items.Length)
			{
				goto IL_015d;
			}
			int num = default;
			items[num] = (System.__Canon)(object)move;
		}
		object obj = points.Length - 1;
		Vector2 result = default;
		if ((nint)obj < points.Length)
		{
			return result;
		}
		goto IL_015d;
		IL_015d:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (Vector2)ex;
	}

	public ScratchSwipePlan()
	{
		List<Move> list = new List<Move>();
		moves = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
