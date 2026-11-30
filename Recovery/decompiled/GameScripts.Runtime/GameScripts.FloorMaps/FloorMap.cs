using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.TicketPiles;
using GameScripts.TicketRooms;
using GameScripts.TicketScanners.Common;
using GameScripts.Tickets;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameScripts.FloorMaps;

public class FloorMap : MonoBehaviour
{
	private static readonly RectInt NoFootprint;

	private const float HalfDiagonal = 0.7071068f;

	private const float Epsilon = 1E-06f;

	private Vector2 areaMin = (Vector2)3231711232L;

	private Vector2 areaMax;

	private float cellSize;

	private float stepHeight;

	private float clearanceHeight;

	private float riderRadius;

	private readonly List<Collider> sceneColliders;

	private readonly List<Vector2Int> riderDisc;

	private readonly Dictionary<TicketPile, RectInt[]> cardFootprints;

	private TicketRoom room;

	private TicketPileCore cone;

	private float coneRadius;

	private bool[] isFurniture;

	private bool[] isUnderCone;

	private int[] cardCounts;

	private int[] blockedNearby;

	private int width;

	private int depth;

	private bool IsBuilt__BackingField;

	public bool IsBuilt
	{
		get
		{
			return IsBuilt__BackingField;
		}
		private set
		{
			IsBuilt__BackingField = value;
		}
	}

	public int Width => width;

	public int Depth => depth;

	public int CellCount => depth * width;

	public float CellSize => cellSize;

	public float FloorHeight
	{
		get
		{
			Transform transform = base.transform;
			return transform.position.y;
		}
	}

	private TicketRoom Room
	{
		get
		{
			if ((bool)room)
			{
				return room;
			}
			return room = GetComponent<TicketRoom>();
		}
	}

	private void OnDestroy()
	{
		StopFollowingPiles();
	}

	public unsafe void EnsureBuilt()
	{
		//IL_0593: Expected Obj, but got VT
		//IL_0049: Expected I4, but got F8
		//IL_0066: Expected Obj, but got I
		//IL_0093: Expected I4, but got F8
		//IL_00d1: Expected Obj, but got I4
		//IL_00fe: Expected Obj, but got I4
		//IL_012b: Expected Obj, but got I4
		//IL_0193: Expected I4, but got F8
		//IL_019b: Invalid comparison between I4 and F8
		//IL_0257: Expected VT, but got Ref
		//IL_0261: Expected VT, but got Ref
		//IL_0270: Expected VT, but got Ref
		//IL_027a: Expected VT, but got Ref
		//IL_01b8: Expected VT, but got F8
		//IL_0605: Expected Obj, but got I4
		//IL_0624: Expected VT, but got Obj
		//IL_05cf: Expected Obj, but got VT
		//IL_05e4: Invalid comparison between F4 and Obj
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected VT, but got Unknown
		//IL_01f9: Invalid comparison between VT and F8
		//IL_0226: Invalid comparison between I4 and F8
		//IL_023f: Expected Obj, but got VT
		//IL_045b: Expected Obj, but got I4
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Expected Obj, but got Unknown
		//IL_03d7: Expected Obj, but got I4
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Expected I4, but got Unknown
		if (IsBuilt__BackingField)
		{
			return;
		}
		IsBuilt__BackingField = true;
		object obj = areaMax - areaMin;
		double a = (double)obj / (double)cellSize;
		double num = Math.Ceiling(a);
		width = (int)num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.FloorMaps.FloorMap)+2C]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.FloorMaps.FloorMap)+24]");
		object obj2 = num2 - 0;
		double a2 = (double)obj2 / (double)cellSize;
		double num3 = Math.Ceiling(a2);
		depth = (int)num3;
		double num4 = num3 * (double)width;
		bool[] array = new bool[num4];
		isFurniture = array;
		object obj3 = depth * width;
		bool[] array2 = new bool[obj3];
		isUnderCone = array2;
		object obj4 = depth * width;
		int[] array3 = new int[obj4];
		cardCounts = array3;
		object obj5 = depth * width;
		int[] array4 = new int[obj5];
		blockedNearby = array4;
		List<Vector2Int> list = riderDisc;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v696 @ rdx_v42 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		float num5 = riderRadius / cellSize;
		double num6 = Math.Ceiling(num5);
		int num7 = (int)(0.0 - num6);
		if (!((double)num7 > num6))
		{
			Vector2Int vector2Int = (Vector2Int)(0.0 - num6);
			int num8 = num7;
			bool flag;
			do
			{
				bool[] array5 = (bool[])(num8 * num8);
				float num9 = num5 * num5;
				Vector2Int vector2Int2 = vector2Int;
				Vector2Int vector2Int3 = (Vector2Int)list;
				do
				{
					object obj6 = vector2Int2 * vector2Int2;
					object obj7 = obj6 + (object)array5;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num9) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7))
					{
						riderDisc.Add(vector2Int2);
						vector2Int3 = vector2Int2;
					}
					vector2Int2++;
				}
				while (vector2Int2 <= (object)num6);
				num7 = num8 + 1;
				flag = !((double)num7 > num6);
				num8 = num7;
				list = (List<Vector2Int>)vector2Int3;
			}
			while (flag);
		}
		int num10 = default;
		MarkFurniture((RectInt)(&num10));
		MarkFurniture((RectInt)(&num10));
		MarkFurniture((RectInt)(&num10));
		MarkFurniture((RectInt)(&num10));
		MarkFurniture();
		TicketRoom ticketRoom = Room;
		TicketPileCore componentInChildren = ticketRoom.GetComponentInChildren<TicketPileCore>();
		cone = componentInChildren;
		if (cone != null)
		{
			RectInt rectInt = ToConeRect(coneRadius = cone.FloorRadius);
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm6,4\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,0Ch\"");
			int num11 = rectInt.m_XMin + rectInt.m_XMin;
			bool flag2 = rectInt.m_XMin < num11;
			int i = rectInt.m_XMin;
			if (!flag2)
			{
				i = num11;
			}
			int num12 = rectInt.m_XMin + rectInt.m_XMin;
			bool flag3 = rectInt.m_XMin > num12;
			int num13 = rectInt.m_XMin;
			if (!flag3)
			{
				num13 = num12;
			}
			for (; i < num13; i++)
			{
				int num14 = 1 + rectInt.m_XMin;
				bool flag4 = rectInt.m_XMin < num14;
				int j = rectInt.m_XMin;
				if (!flag4)
				{
					j = num14;
				}
				int num15 = 1 + rectInt.m_XMin;
				bool flag5 = rectInt.m_XMin > num15;
				int num16 = rectInt.m_XMin;
				if (!flag5)
				{
					num16 = num15;
				}
				for (; j < num16; j++)
				{
					object obj8 = i * width;
					bool[] array5 = isUnderCone;
					num7 = obj8 + j;
					bool flag6 = IsUnderCone(num7, coneRadius);
				}
			}
		}
		MarkPileCards();
		int[] array6 = blockedNearby;
		int k = 0;
		object obj9 = 32;
		int l = 0;
		for (int num17 = 0; num17 < array6.Length; array6 = blockedNearby, l++, k++, obj9 += 4, num17 = l)
		{
			bool[] array7 = isFurniture;
			if (!array7[k])
			{
				bool[] array8 = isUnderCone;
				if (!array8[k])
				{
					int[] array9 = cardCounts;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v410 @ rsi_v9+v445 @ rax_v54 (System.Int32[])]");
					if ((nint)0 <= (nint)0)
					{
						continue;
					}
				}
			}
			MarkRiderDisc(l, 1);
		}
		FollowPiles();
	}

	public unsafe bool TryGetCell(Vector3 position, out int cell)
	{
		//IL_000a: Expected VT, but got Ref
		//IL_001c: Expected Obj, but got VT
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0049: Invalid comparison between VT and I4
		//IL_0067: Invalid comparison between VT and I4
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected I4, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected I4, but got Unknown
		object obj = default;
		Vector2Int coordinates = GetCoordinates((Vector3)(&obj));
		object obj2 = coordinates >> 32;
		object obj3 = obj2 * width;
		object obj4 = obj3 + coordinates;
		ref int reference = ref *(int*)obj4;
		if (coordinates >= (object)0 && coordinates < (object)width && (nint)obj2 >= 0)
		{
			object obj5 = obj2 - depth;
			int num = obj2 ^ depth;
			object obj6 = obj2 ^ obj5;
			int num2 = num & obj6;
			bool flag = num2 < 0;
			bool flag2 = (nint)obj5 < 0;
			return flag2 != flag;
		}
		return false;
	}

	public int GetCell(int x, int z)
	{
		//IL_000f: Expected Obj, but got I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected I4, but got Unknown
		object obj = z * width;
		return x + obj;
	}

	public Vector2Int GetCoordinates(int cell)
	{
		//IL_0014: Expected VT, but got I4
		int num = cell % width;
		return (Vector2Int)num;
	}

	public Vector2Int GetCoordinates(Vector3 position)
	{
		//IL_003e: Expected VT, but got F8
		float num = position.x - (float)areaMin;
		float num2 = num / cellSize;
		double num3 = Math.Floor(num2);
		float num4 = position.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.FloorMaps.FloorMap)+24]");
		float num5 = num4 - 0f;
		float num6 = num5 / cellSize;
		double num7 = Math.Floor(num6);
		return (Vector2Int)num3;
	}

	public unsafe Vector3 GetCellCentre(int cell)
	{
		//IL_00fb: Expected VT, but got Obj
		//IL_006f: Expected native int or pointer, but got VT
		//IL_009e: Expected native int or pointer, but got VT
		//IL_00e3: Expected native int or pointer, but got VT
		int num = cell / width;
		int num2 = cell % width;
		Transform transform = base.transform;
		if ((object)transform != null)
		{
			Vector3 position = transform.position;
			float num3 = (float)num2 + 0.5f;
			Vector3 vector = default;
			((Vector3*)(nint)vector)->y = position.y;
			float num4 = num3 * cellSize;
			float x = num4 + (float)areaMin;
			((Vector3*)(nint)vector)->x = x;
			float num5 = (float)num + 0.5f;
			float num6 = num5 * cellSize;
			float num7 = num6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.FloorMaps.FloorMap)+24]");
			float z = num7 + 0f;
			((Vector3*)(nint)vector)->z = z;
			return vector;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	public bool IsInside(int x, int z)
	{
		//IL_006a: Expected Obj, but got I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected I4, but got Unknown
		if (x >= 0 && x < width && z >= 0)
		{
			object obj = z - depth;
			int num = z ^ depth;
			int num2 = z ^ obj;
			int num3 = num & num2;
			bool flag = num3 < 0;
			bool flag2 = (nint)obj < 0;
			return flag2 != flag;
		}
		return false;
	}

	public bool IsFree(int cell)
	{
		//IL_005b: Expected I4, but got Obj
		int[] array = blockedNearby;
		if (cell < array.Length)
		{
			return array[cell] == 0;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
	}

	public unsafe bool IsFree(Vector3 position)
	{
		//IL_000a: Expected VT, but got Ref
		//IL_001c: Expected Obj, but got VT
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0041: Invalid comparison between VT and I4
		//IL_005f: Invalid comparison between VT and I4
		//IL_010e: Expected I4, but got Obj
		object obj = default;
		Vector2Int coordinates = GetCoordinates((Vector3)(&obj));
		object obj2 = coordinates >> 32;
		object obj3 = obj2 * width;
		object obj4 = obj3 + coordinates;
		if (coordinates >= (object)0 && coordinates < (object)width && (nint)obj2 >= 0 && (nint)obj2 < depth)
		{
			int[] array = blockedNearby;
			if (blockedNearby != null)
			{
				return array[obj4] == 0;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	public unsafe bool IsLineFree(Vector3 from, Vector3 to)
	{
		//IL_019d: Expected I4, but got Obj
		//IL_01ab: Expected I, but got Obj
		//IL_00da: Invalid comparison between F8 and I4
		//IL_00f7: Expected Obj, but got I4
		//IL_029b: Invalid comparison between F8 and I4
		//IL_0254: Invalid comparison between I4 and F8
		//IL_0105: Expected F8, but got I4
		//IL_0275: Expected VT, but got Ref
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected Obj, but got Unknown
		//IL_0154: Invalid comparison between Obj and F8
		Transform transform = base.transform;
		if ((object)transform != null)
		{
			Vector3 position = transform.position;
			Transform transform2 = base.transform;
			if ((object)transform2 != null)
			{
				Vector3 position2 = transform2.position;
				nint num = (nint)typeof(Math);
				float num2 = from.x - to.x;
				float num3 = position.y - position2.y;
				float num4 = from.z - to.z;
				float num5 = num2 * num2;
				float num6 = num3 * num3;
				float num7 = num4 * num4;
				float num8 = num5 + num6;
				float num9 = num8 + num7;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v200 @ rbx_v2 (Il2CppClass<System.Math>)+DC]");
				if ((nint)0 <= (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
				}
				else
				{
					double num10 = Math.Sqrt(num9);
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm6,xmm0\"");
				float num11 = cellSize * 0.5f;
				float num12 = 0f / num11;
				double num13 = Math.Ceiling(num12);
				if (!(num13 < 0.0))
				{
					object obj = 0;
					object obj2 = default;
					bool flag;
					object obj3 = default;
					do
					{
						double num14 = ((num13 != 0.0) ? ((double)obj / num13) : 0.0);
						if ((!(0.0 > num14) && num14 > 1.0) || IsFree((Vector3)(&obj2)))
						{
							obj++;
							flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num13);
							obj2 = obj3;
							continue;
						}
						return false;
					}
					while (flag);
				}
				return true;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe bool IsWayFree(Vector3 from, Vector3 to)
	{
		//IL_0193: Expected I4, but got Obj
		//IL_01a1: Expected I, but got Obj
		//IL_00da: Invalid comparison between F8 and I4
		//IL_00f7: Expected Obj, but got I4
		//IL_0100: Expected Obj, but got I4
		//IL_02ea: Invalid comparison between F8 and I4
		//IL_024a: Invalid comparison between I4 and F8
		//IL_010e: Expected F8, but got I4
		//IL_026b: Expected VT, but got Ref
		//IL_0172: Expected Obj, but got I4
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Expected Obj, but got Unknown
		//IL_0293: Invalid comparison between Obj and F8
		Transform transform = base.transform;
		bool flag = default;
		if ((object)transform != null)
		{
			Vector3 position = transform.position;
			Transform transform2 = base.transform;
			if ((object)transform2 != null)
			{
				Vector3 position2 = transform2.position;
				nint num = (nint)typeof(Math);
				float num2 = from.x - to.x;
				float num3 = position.y - position2.y;
				float num4 = from.z - to.z;
				float num5 = num2 * num2;
				float num6 = num3 * num3;
				float num7 = num4 * num4;
				float num8 = num5 + num6;
				float num9 = num8 + num7;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v206 @ rbx_v2 (Il2CppClass<System.Math>)+DC]");
				if ((nint)0 <= (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
				}
				else
				{
					double num10 = Math.Sqrt(num9);
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm6,xmm0\"");
				float num11 = cellSize * 0.5f;
				float num12 = 0f / num11;
				double num13 = Math.Ceiling(num12);
				if (!(num13 < 0.0))
				{
					object obj = 0;
					object obj2 = 0;
					object obj3 = default;
					object obj4 = default;
					while (true)
					{
						double num14 = ((num13 != 0.0) ? ((double)obj2 / num13) : 0.0);
						if (0.0 > num14 || !(num14 > 1.0))
						{
							flag = IsFree((Vector3)(&obj3));
							if (flag)
							{
								obj = 1;
								goto IL_027d;
							}
						}
						if (obj != null)
						{
							break;
						}
						goto IL_027d;
						IL_027d:
						obj2++;
						bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num13);
						obj3 = obj4;
						if (flag2)
						{
							continue;
						}
						goto IL_0177;
					}
					goto IL_0164;
				}
				goto IL_0177;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0164:
		return flag;
		IL_0177:
		flag = true;
		goto IL_0164;
	}

	public unsafe bool TryFindFreeCellNear(Vector3 position, float reach, out int freeCell)
	{
		//IL_0017: Expected VT, but got Ref
		//IL_0029: Expected Obj, but got VT
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_004e: Invalid comparison between VT and I4
		//IL_006c: Invalid comparison between VT and I4
		//IL_03b2: Expected I4, but got Obj
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected I4, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected I4, but got Unknown
		//IL_0161: Expected Obj, but got F8
		//IL_0169: Invalid comparison between Obj and F8
		//IL_0375: Expected Obj, but got I4
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Expected I4, but got Unknown
		//IL_0186: Expected Obj, but got F8
		//IL_01a5: Expected I, but got Obj
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Expected Obj, but got Unknown
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Expected Obj, but got Unknown
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Expected Obj, but got Unknown
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Expected Obj, but got Unknown
		//IL_03ed: Invalid comparison between Obj and F8
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Expected Obj, but got Unknown
		//IL_034b: Invalid comparison between Obj and F8
		//IL_0213: Expected I, but got Obj
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected Obj, but got Unknown
		//IL_02a5: Expected I4, but got Obj
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Expected Ref, but got Unknown
		//IL_02ba: Invalid comparison between Ref and F4
		//IL_02e8: Invalid comparison between Ref and F8
		//IL_02f6: Expected I4, but got F8
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Expected Obj, but got Unknown
		//IL_0320: Expected I4, but got Obj
		//IL_0330: Expected F4, but got Ref
		ref int reference = ref *(int*)4294967295L;
		object obj = default;
		Vector2Int coordinates = GetCoordinates((Vector3)(&obj));
		object obj2 = coordinates >> 32;
		object obj3 = obj2 * width;
		object obj4 = obj3 + coordinates;
		if (coordinates >= (object)0 && coordinates < (object)width && (nint)obj2 >= 0 && (nint)obj2 < depth)
		{
			int[] array = blockedNearby;
			if ((nint)obj4 < array.Length)
			{
				if (array[obj4] == 0)
				{
					reference = ref *(int*)obj4;
					return true;
				}
				float num = reach / cellSize;
				int num2 = obj4 / width;
				int num3 = obj4 % width;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
				int num4 = num2;
				double num5 = Math.Ceiling(num);
				object obj5 = 0.0 - num5;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5))
				{
					goto IL_0362;
				}
				object obj6 = 0.0 - num5;
				ref int reference2 = ref freeCell;
				float num6 = 3.4028235E+38f;
				nint num7 = (nint)typeof(Math);
				while (true)
				{
					object obj7 = num2 + obj5;
					object obj8 = num3 + obj6;
					object obj9 = obj6;
					while (true)
					{
						if ((nint)obj8 >= 0 && (nint)obj8 < width && (nint)obj7 >= 0 && (nint)obj7 < depth)
						{
							num7 = (nint)blockedNearby;
							object obj10 = obj7 * width;
							reference2 = ref *(int*)(obj10 + obj8);
							ref int reference3 = ref reference2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v374 @ rcx_v10 (Il2CppClass<System.Math>)+18]");
							if ((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3) >= unchecked((nint)null))
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v374 @ rcx_v10 (Il2CppClass<System.Math>)+20+v371 @ r9_v7 (System.Int32&)*4]");
							bool flag = (nint)0 != 0;
							num4 = (int)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
							if (!flag)
							{
								object obj11 = obj9 * obj9;
								num4 = obj5 * obj5;
								reference2 = ref *(int*)(obj11 + num4);
								if (System.Runtime.CompilerServices.Unsafe.IsAddressLessThan(ref System.Runtime.CompilerServices.Unsafe.As<int, byte>(ref reference2), ref *(byte*)num6))
								{
									double num8 = num5 * num5;
									bool flag2 = System.Runtime.CompilerServices.Unsafe.IsAddressGreaterThan(ref System.Runtime.CompilerServices.Unsafe.As<int, byte>(ref reference2), ref *(byte*)num8);
									num4 = (int)num8;
									if (!flag2)
									{
										object obj12 = obj7 * width;
										num4 = (int)(obj12 + obj8);
										reference = ref *(int*)num4;
										num6 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
									}
								}
							}
						}
						obj9++;
						obj8++;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5))
						{
							continue;
						}
						goto IL_0335;
					}
					break;
					IL_0335:
					obj5++;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5))
					{
						continue;
					}
					goto IL_0362;
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (byte)(int)ex != 0;
		}
		return false;
		IL_0362:
		object obj13 = freeCell >> 31;
		return (byte)(obj13 ^ 1) != 0;
	}

	private void CreateCells()
	{
		//IL_012c: Expected Obj, but got VT
		//IL_001c: Expected I4, but got F8
		//IL_0039: Expected Obj, but got I
		//IL_0066: Expected I4, but got F8
		//IL_00a4: Expected Obj, but got I4
		//IL_00d1: Expected Obj, but got I4
		//IL_00fe: Expected Obj, but got I4
		object obj = areaMax - areaMin;
		double a = (double)obj / (double)cellSize;
		double num = Math.Ceiling(a);
		width = (int)num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.FloorMaps.FloorMap)+2C]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.FloorMaps.FloorMap)+24]");
		object obj2 = num2 - 0;
		double a2 = (double)obj2 / (double)cellSize;
		double num3 = Math.Ceiling(a2);
		depth = (int)num3;
		double num4 = num3 * (double)width;
		bool[] array = new bool[num4];
		isFurniture = array;
		object obj3 = depth * width;
		bool[] array2 = new bool[obj3];
		isUnderCone = array2;
		object obj4 = depth * width;
		int[] array3 = new int[obj4];
		cardCounts = array3;
		object obj5 = depth * width;
		int[] array4 = new int[obj5];
		blockedNearby = array4;
	}

	private void CollectRiderDisc()
	{
		//IL_004c: Expected Obj, but got F8
		//IL_0054: Invalid comparison between Obj and F8
		//IL_0071: Expected VT, but got F8
		//IL_0108: Expected Obj, but got VT
		//IL_011d: Invalid comparison between F4 and Obj
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected VT, but got Unknown
		//IL_00a2: Invalid comparison between VT and F8
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_00cf: Invalid comparison between Obj and F8
		List<Vector2Int> list = riderDisc;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v27 @ rcx_v2 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		float num = riderRadius / cellSize;
		double num2 = Math.Ceiling(num);
		object obj = 0.0 - num2;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2))
		{
			return;
		}
		Vector2Int vector2Int = (Vector2Int)(0.0 - num2);
		do
		{
			object obj2 = obj * obj;
			float num3 = num * num;
			Vector2Int vector2Int2 = vector2Int;
			do
			{
				object obj3 = vector2Int2 * vector2Int2;
				object obj4 = obj3 + obj2;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num3) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
				{
					riderDisc.Add(vector2Int2);
				}
				vector2Int2++;
			}
			while (vector2Int2 <= (object)num2);
			obj++;
		}
		while (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2));
	}

	private unsafe void MarkAreaBorder()
	{
		//IL_000a: Expected VT, but got Ref
		//IL_0014: Expected VT, but got Ref
		//IL_0023: Expected VT, but got Ref
		//IL_002d: Expected VT, but got Ref
		object obj = default;
		MarkFurniture((RectInt)(&obj));
		MarkFurniture((RectInt)(&obj));
		MarkFurniture((RectInt)(&obj));
		MarkFurniture((RectInt)(&obj));
	}

	private unsafe void MarkFurniture()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_003b: Expected VT, but got I4
		//IL_0044: Expected VT, but got I4
		//IL_004d: Expected Obj, but got I4
		//IL_0056: Expected Obj, but got I4
		//IL_005f: Expected Obj, but got I4
		//IL_0080: Expected I4, but got VT
		//IL_0089: Expected Obj, but got I4
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected Obj, but got Unknown
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Expected Obj, but got Unknown
		//IL_028f: Expected VT, but got I4
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Expected Obj, but got Unknown
		//IL_017e: Expected Obj, but got I4
		//IL_01b1: Expected Obj, but got I4
		//IL_01f3: Expected VT, but got Ref
		//IL_020c: Expected I4, but got VT
		//IL_01e4: Expected Obj, but got I4
		//IL_0224: Expected VT, but got Ref
		//IL_0243: Expected VT, but got Ref
		GameObject gameObject = base.gameObject;
		Scene scene = gameObject.scene;
		Scene scene2 = default;
		GameObject[] rootGameObjects = scene2.GetRootGameObjects();
		object obj = rootGameObjects + 32;
		Bounds bounds = (Bounds)0;
		Bounds bounds2 = (Bounds)0;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		Collider collider = default;
		int xMin = default;
		Bounds bounds3 = default;
		Bounds bounds4 = default;
		while ((nint)obj4 < rootGameObjects.Length)
		{
			((GameObject)obj).GetComponentsInChildren(true, sceneColliders);
			int num = (int)bounds2;
			object obj5 = 0;
			while (true)
			{
				List<Collider> list = sceneColliders;
				if ((nint)obj5 >= list._size)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				if (!collider.isTrigger && collider.enabled)
				{
					Transform transform = collider.transform;
					TicketRoom ticketRoom = Room;
					Transform parent = ticketRoom.transform;
					if (!transform.IsChildOf(parent))
					{
						if (obj2 == null)
						{
							obj2 = 1;
						}
						if (!IsMoving(collider))
						{
							if (obj2 == null)
							{
								obj2 = 1;
							}
							if (IsStanding(collider))
							{
								if (obj2 == null)
								{
									obj2 = 1;
								}
								if (TryGetBounds(collider, out bounds))
								{
									bool flag = IsInRiderHeight((Bounds)(&xMin));
									bool flag2 = !flag;
									num = (int)bounds;
									if (!flag2)
									{
										RectInt rectInt = ToCellRect((Bounds)(&bounds3));
										num = rectInt.m_XMin;
										MarkFurniture(collider, (RectInt)(&bounds4));
										xMin = rectInt.m_XMin;
									}
								}
							}
						}
					}
				}
				obj5++;
			}
			obj3++;
			obj += 8;
			bounds2 = (Bounds)num;
			obj4 = obj3;
		}
		List<Collider> list2 = sceneColliders;
		int version = list2._version + 1;
		list2._version = version;
		list2._size = 0;
		if (list2._size > 0)
		{
			Array.Clear(list2._items, 0, list2._size);
		}
	}

	private void MarkFurniture(RectInt rect)
	{
		//IL_0119: Expected Obj, but got I4
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		int num = rect.m_Height + rect.m_YMin;
		int num2 = rect.m_YMin + rect.m_Height;
		bool flag = rect.m_YMin < num;
		int num3 = rect.m_YMin;
		if (!flag)
		{
			num3 = num;
		}
		while (true)
		{
			bool flag2 = rect.m_YMin <= num2;
			int num4 = num2;
			if (!flag2)
			{
				num4 = rect.m_YMin;
			}
			if (num3 >= num4)
			{
				break;
			}
			int num5 = rect.m_Width + rect.m_XMin;
			int num6 = rect.m_XMin + rect.m_Width;
			bool flag3 = rect.m_XMin < num5;
			int num7 = rect.m_XMin;
			if (!flag3)
			{
				num7 = num5;
			}
			while (true)
			{
				bool flag4 = rect.m_XMin <= num6;
				int num8 = num6;
				if (!flag4)
				{
					num8 = rect.m_XMin;
				}
				if (num7 >= num8)
				{
					break;
				}
				bool[] array = isFurniture;
				object obj = num3 * width;
				object obj2 = obj + num7;
				num7++;
				_ = 1;
			}
			num3++;
		}
	}

	private unsafe void MarkFurniture(Collider sceneCollider, RectInt rect)
	{
		//IL_0080: Expected Obj, but got I4
		//IL_00cd: Expected I4, but got Obj
		//IL_00fd: Expected Obj, but got I4
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected I4, but got Unknown
		//IL_0154: Expected VT, but got Ref
		int num = rect.m_Height + rect.m_YMin;
		bool flag = rect.m_YMin < num;
		int num2 = rect.m_YMin;
		if (!flag)
		{
			num2 = num;
		}
		int num3 = rect.m_Height + rect.m_YMin;
		float x = default;
		while (true)
		{
			bool flag2 = rect.m_YMin <= num3;
			int num4 = num3;
			if (!flag2)
			{
				num4 = rect.m_YMin;
			}
			if (num2 >= num4)
			{
				break;
			}
			Collider collider = (Collider)(rect.m_Width + rect.m_XMin);
			int num5 = rect.m_XMin + rect.m_Width;
			bool flag3 = rect.m_XMin < (nint)collider;
			int num6 = rect.m_XMin;
			if (!flag3)
			{
				num6 = (int)collider;
			}
			while (true)
			{
				bool flag4 = rect.m_XMin <= num5;
				int num7 = num5;
				if (!flag4)
				{
					num7 = rect.m_XMin;
				}
				if (num6 >= num7)
				{
					break;
				}
				bool[] array = isFurniture;
				object obj = num2 * width;
				int cell = obj + num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rbx_v3 (System.Int32)+20+v275 @ rcx_v9 (System.Boolean[])]");
				if ((nint)0 == 0)
				{
					Vector3 cellCentre = GetCellCentre(cell);
					bool flag5 = IsInShape(sceneCollider, (Vector3)(&x));
					bool flag6 = !flag5;
					x = cellCentre.x;
					collider = sceneCollider;
					if (!flag6)
					{
						bool[] array2 = isFurniture;
						_ = 1;
						x = cellCentre.x;
						collider = sceneCollider;
					}
				}
				num6++;
			}
			num2++;
		}
	}

	private unsafe bool IsInShape(Collider sceneCollider, Vector3 cellCentre)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_04ca: Expected I4, but got Obj
		//IL_0090: Expected I, but got Obj
		//IL_0098: Expected I, but got Obj
		//IL_00a8: Expected Obj, but got I
		//IL_0181: Expected I, but got Obj
		//IL_0191: Expected Obj, but got I
		//IL_0265: Expected I, but got Obj
		//IL_0275: Expected Obj, but got I
		//IL_00e4: Expected Obj, but got I
		//IL_01cd: Expected Obj, but got I
		//IL_02b1: Expected Obj, but got I
		//IL_0124: Expected VT, but got Ref
		//IL_0132: Expected VT, but got Ref
		//IL_020d: Expected VT, but got Ref
		//IL_021b: Expected VT, but got Ref
		//IL_0321: Expected Obj, but got I
		//IL_033e: Expected Obj, but got I
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Expected Obj, but got Unknown
		//IL_03b4: Expected VT, but got Ref
		//IL_03e7: Expected VT, but got Ref
		//IL_03ff: Expected VT, but got Ref
		//IL_040d: Expected VT, but got Ref
		//IL_0448: Expected VT, but got Ref
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = (object)(&obj2);
		Transform transform = base.transform;
		if ((object)transform != null)
		{
			Vector3 position = transform.position;
			Transform transform2 = base.transform;
			if ((object)transform2 != null)
			{
				Vector3 position2 = transform2.position;
				float num = cellSize * 0.7071068f;
				if ((object)sceneCollider != null)
				{
					nint num2 = (nint)typeof(BoxCollider);
					nint num3 = (nint)sceneCollider;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ rdx_v8 (Il2CppClass<UnityEngine.BoxCollider>)+128]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r8_v6 (Il2CppClass<UnityEngine.Collider>)+128]");
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ rdx_v8 (Il2CppClass<UnityEngine.BoxCollider>)+128]");
					if (num4 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r8_v6 (Il2CppClass<UnityEngine.Collider>)+A8]");
						object obj4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ rax_v33+FFFFFFF8+v254 @ rax_v11*8]");
						if (0 == (nint)typeof(BoxCollider))
						{
							Vector3 top = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 105));
							Vector3 bottom = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 89));
							_ = cellCentre.z;
							_ = cellCentre.z;
							return IsColumnInBox((BoxCollider)sceneCollider, bottom, top, num);
						}
					}
					nint num5 = (nint)typeof(CapsuleCollider);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v336 @ rdx_v9 (Il2CppClass<UnityEngine.CapsuleCollider>)+128]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r8_v6 (Il2CppClass<UnityEngine.Collider>)+128]");
					nint num6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v336 @ rdx_v9 (Il2CppClass<UnityEngine.CapsuleCollider>)+128]");
					if (num6 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r8_v6 (Il2CppClass<UnityEngine.Collider>)+A8]");
						object obj6 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v426 @ rax_v29+FFFFFFF8+v337 @ rax_v13*8]");
						if (0 == (nint)typeof(CapsuleCollider))
						{
							Vector3 top2 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 89));
							Vector3 bottom2 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 105));
							_ = cellCentre.z;
							_ = cellCentre.z;
							return IsColumnInCapsule((CapsuleCollider)sceneCollider, bottom2, top2, num);
						}
					}
					nint num7 = (nint)typeof(SphereCollider);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ rdx_v10 (Il2CppClass<UnityEngine.SphereCollider>)+128]");
					object obj7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r8_v6 (Il2CppClass<UnityEngine.Collider>)+128]");
					nint num8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ rdx_v10 (Il2CppClass<UnityEngine.SphereCollider>)+128]");
					if (num8 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r8_v6 (Il2CppClass<UnityEngine.Collider>)+A8]");
						object obj8 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ rax_v16+FFFFFFF8+v271 @ rax_v15*8]");
						if (0 == (nint)typeof(SphereCollider))
						{
							Transform transform3 = sceneCollider.transform;
							if ((object)transform3 != null)
							{
								Vector3 lossyScale = transform3.lossyScale;
								_ = lossyScale.x;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-59]");
								nint num9 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
								object obj9 = num9 & 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-55]");
								nint num10 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
								object obj10 = num10 & 0;
								float z = lossyScale.z;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
								object obj11 = z & 0;
								float radius = ((SphereCollider)sceneCollider).radius;
								Transform transform4 = sceneCollider.transform;
								Vector3 center = ((SphereCollider)sceneCollider).center;
								if ((object)transform4 != null)
								{
									Vector3 position3 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 89));
									_ = center.z;
									_ = center.x;
									Vector3 vector = transform4.TransformPoint(position3);
									Vector3 otherEnd = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 89));
									_ = cellCentre.z;
									Vector3 otherStart = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 105));
									Vector3 end = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 73));
									_ = vector.x;
									_ = vector.x;
									_ = vector.z;
									_ = vector.z;
									Vector3 start = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 57));
									_ = cellCentre.z;
									float num11 = SegmentDistance(start, end, otherStart, otherEnd);
									if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
									{
										obj10 = obj11;
									}
									if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10))
									{
										obj9 = obj10;
									}
									object obj12 = obj9;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+77]");
									object obj13 = obj12 * 0;
									float num12 = (float)obj13 + num;
									bool flag = num12 < num11;
									return !flag;
								}
							}
							goto IL_04bc;
						}
					}
				}
				return true;
			}
		}
		goto IL_04bc;
		IL_04bc:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe static bool IsColumnInBox(BoxCollider box, Vector3 bottom, Vector3 top, float margin)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0032: Expected VT, but got I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected F4, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected F4, but got Unknown
		//IL_00ad: Expected VT, but got Ref
		//IL_0111: Expected VT, but got Ref
		//IL_0176: Expected F4, but got I4
		//IL_05cc: Expected VT, but got F4
		//IL_0219: Expected F4, but got I
		//IL_01a3: Expected Obj, but got I4
		//IL_01cc: Expected Obj, but got I4
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Expected Obj, but got Unknown
		//IL_0559: Invalid comparison between F4 and Obj
		//IL_0247: Expected Obj, but got I4
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Expected Obj, but got Unknown
		//IL_03e9: Invalid comparison between Obj and F4
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Expected Obj, but got Unknown
		//IL_0270: Expected Obj, but got I4
		//IL_0281: Expected VT, but got I4
		//IL_029f: Expected F4, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		if ((object)box != null)
		{
			Transform transform = box.transform;
			bool flag = (object)transform == null;
			Vector3 vector = (Vector3)0;
			if (!flag)
			{
				Vector3 lossyScale = transform.lossyScale;
				float x = lossyScale.x;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj3 = x & 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj4 = default;
				float num = obj4 & 0;
				float z = lossyScale.z;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				float num2 = z & 0;
				float num3 = default;
				Vector3 vector2 = transform.InverseTransformPoint((Vector3)(&num3));
				Vector3 center = box.center;
				float num4 = vector2.z - center.z;
				float num5 = vector2.x - center.x;
				object obj5 = default;
				float num6 = (float)obj5 - (float)obj5;
				object obj6 = default;
				Vector3 vector3 = transform.InverseTransformPoint((Vector3)(&obj6));
				Vector3 center2 = box.center;
				float num7 = vector3.x - center2.x;
				float num8 = vector3.z - center2.z;
				float num9 = (float)obj5 - (float)obj5;
				float num10 = 0f;
				float num11 = 1f;
				float num12 = num5;
				int num13 = 0;
				float num16 = default;
				Vector3 vector5 = default;
				while (true)
				{
					Vector3 size = box.size;
					float x2 = size.x;
					vector = (Vector3)size.z;
					bool flag2 = num13 == 0;
					float num14;
					float num15;
					if (!flag2)
					{
						object obj7 = num13 - 1;
						if (!flag2)
						{
							bool flag3 = (nint)obj7 != 1;
							object obj8 = 0;
							if (flag3)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
								IndexOutOfRangeException ex = new IndexOutOfRangeException("Invalid Vector3 index!");
								ex._002Ector("Invalid Vector3 index!");
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
								throw ex;
							}
							num14 = size.z;
							num15 = num2;
						}
						else
						{
							num14 = num16;
							num15 = num;
						}
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-80]");
						num15 = 0f;
						num14 = size.x;
					}
					if (!(num15 > 1E-06f))
					{
						num15 = 1E-06f;
					}
					num8 = num14 * 0.5f;
					float num17 = margin / num15;
					float num18 = num17 + num8;
					bool flag4 = num13 == 0;
					float num19;
					float num20;
					if (!flag4)
					{
						object obj9 = num13 - 1;
						if (!flag4)
						{
							bool flag5 = (nint)obj9 != 1;
							object obj8 = 0;
							x2 = num15;
							Vector3 vector4 = (Vector3)0;
							if (flag5)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1+50]");
							num19 = 0f;
							num20 = num4;
						}
						else
						{
							num19 = num9;
							num20 = num6;
						}
					}
					else
					{
						num19 = num7;
						num20 = num12;
					}
					float num21 = num19 - num20;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
					object obj10 = num21 & 0;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1E-06f) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
						object obj11 = num18 ^ 0;
						float num22 = vector5.get_Item(num13);
						float num23 = (float)obj11 - num22;
						float num24 = num23 / num21;
						float num25 = vector5.get_Item(num13);
						float num26 = num18 - num25;
						float num27 = num26 / num21;
						float num28 = ((!(num27 > num24)) ? num27 : num24);
						if (!(num10 > num28))
						{
							num10 = num28;
						}
						if (!(num24 > num27))
						{
							num24 = num27;
						}
						if (!(num24 > num11))
						{
							num11 = num24;
						}
						if (!(num10 > num11))
						{
							num12 = num5;
							goto IL_03fd;
						}
					}
					else
					{
						float num29 = vector5.get_Item(num13);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
						object obj12 = num29 & 0;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num18))
						{
							goto IL_03fd;
						}
					}
					return false;
					IL_03fd:
					num13++;
					if (num13 < 3)
					{
						continue;
					}
					return true;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				IndexOutOfRangeException ex2 = new IndexOutOfRangeException("Invalid Vector3 index!");
				ex2._002Ector("Invalid Vector3 index!");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				throw ex2;
			}
		}
		throw new NullReferenceException();
	}

	private unsafe static bool IsColumnInCapsule(CapsuleCollider capsule, Vector3 bottom, Vector3 top, float margin)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0032: Expected VT, but got I4
		//IL_005b: Expected I, but got Obj
		//IL_009e: Expected Obj, but got I
		//IL_00bb: Expected Obj, but got I
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		//IL_0102: Expected Obj, but got I4
		//IL_011b: Expected Obj, but got I4
		//IL_0128: Expected VT, but got Obj
		//IL_0455: Expected Obj, but got I4
		//IL_046e: Expected Obj, but got I4
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected VT, but got Unknown
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected Obj, but got Unknown
		//IL_0178: Invalid comparison between VT and I4
		//IL_0192: Expected VT, but got I4
		//IL_0206: Expected Obj, but got I4
		//IL_0519: Invalid comparison between I4 and F4
		//IL_052b: Expected F4, but got I4
		//IL_0256: Expected Obj, but got I4
		//IL_06b6: Expected VT, but got Ref
		//IL_06f3: Expected I, but got Obj
		//IL_0703: Expected Obj, but got I
		//IL_028f: Expected Obj, but got I4
		//IL_0343: Expected Obj, but got I
		//IL_0353: Expected Obj, but got I
		//IL_02d9: Expected Obj, but got I
		//IL_02e9: Expected Obj, but got I
		//IL_054c: Expected VT, but got Ref
		//IL_0570: Expected VT, but got Ref
		//IL_057e: Expected VT, but got Ref
		//IL_058c: Expected VT, but got Ref
		//IL_05ae: Expected VT, but got Ref
		//IL_031e: Expected Obj, but got I
		//IL_032e: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		bool flag = (object)capsule == null;
		Vector3 vector = bottom;
		if (!flag)
		{
			Transform transform = capsule.transform;
			bool flag2 = (object)transform == null;
			vector = (Vector3)0;
			if (!flag2)
			{
				Vector3 lossyScale = transform.lossyScale;
				nint num = (nint)typeof(FloorMap);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rcx_v26 (Il2CppClass<GameScripts.FloorMaps.FloorMap>)+DC]");
				bool flag3 = (nint)0 == 0;
				_ = lossyScale.x;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-51]");
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj3 = num2 & 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1-4D]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj4 = num3 & 0;
				float z = lossyScale.z;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj5 = z & 0;
				int direction = capsule.direction;
				float radius = capsule.radius;
				object obj6 = direction + 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul r8d\"");
				object obj7 = 0 * 2;
				Vector3 vector2 = (Vector3)(obj6 - obj7);
				object obj9;
				if (!flag3)
				{
					vector2--;
					if (!flag3)
					{
						object obj8 = vector2 - 1;
						flag3 = obj8 == null;
						bool flag4 = vector2 != (Vector3)(object)1;
						float num4 = radius;
						vector = (Vector3)0;
						if (flag4)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
							IndexOutOfRangeException ex = new IndexOutOfRangeException("Invalid Vector3 index!");
							ex._002Ector("Invalid Vector3 index!");
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
							throw ex;
						}
						obj9 = obj5;
					}
					else
					{
						obj9 = obj4;
					}
				}
				else
				{
					obj9 = obj3;
				}
				object obj10 = direction + 2;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul ecx\"");
				object obj11 = 0 * 2;
				object obj12 = obj10 - obj11;
				object obj15;
				if (!flag3)
				{
					object obj13 = obj12 - 1;
					if (!flag3)
					{
						bool flag5 = (nint)obj13 != 1;
						float num4 = radius;
						object obj14 = 0;
						if (flag5)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
							IndexOutOfRangeException ex2 = new IndexOutOfRangeException("Invalid Vector3 index!");
							ex2._002Ector("Invalid Vector3 index!");
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
							throw ex2;
						}
						obj15 = obj5;
					}
					else
					{
						obj15 = obj4;
					}
				}
				else
				{
					obj15 = obj3;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15))
				{
					obj9 = obj15;
				}
				float num5 = (float)obj9 * radius;
				float height = capsule.height;
				bool flag6 = direction == 0;
				if (!flag6)
				{
					object obj16 = direction - 1;
					if (!flag6)
					{
						bool flag7 = (nint)obj16 != 1;
						float num4 = radius;
						radius = height;
						object obj17 = 0;
						if (flag7)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
							IndexOutOfRangeException ex3 = new IndexOutOfRangeException("Invalid Vector3 index!");
							ex3._002Ector("Invalid Vector3 index!");
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
							throw ex3;
						}
					}
					else
					{
						obj5 = obj4;
					}
				}
				else
				{
					obj5 = obj3;
				}
				float num6 = height * 0.5f;
				float num7 = num6 * (float)obj5;
				float num8 = num7 - num5;
				bool flag8 = !(0f < num8);
				float num9 = 0f;
				if (!flag8)
				{
					num9 = num8;
				}
				Vector3 center = capsule.center;
				Vector3 position = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 81));
				_ = center.x;
				_ = center.z;
				Vector3 vector3 = transform.TransformPoint(position);
				_ = vector3.x;
				nint num10 = (nint)typeof(Vector3);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v410 @ rax_v38 (Il2CppClass<UnityEngine.Vector3>)+98]");
				object obj18 = 0;
				switch (direction)
				{
				case 0:
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v411 @ rcx_v39+3C]");
					object obj19 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v411 @ rcx_v39+44]");
					object obj20 = 0;
					break;
				}
				case 1:
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v411 @ rcx_v39+18]");
					object obj19 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v411 @ rcx_v39+20]");
					object obj20 = 0;
					break;
				}
				default:
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v411 @ rcx_v39+48]");
					object obj19 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v411 @ rcx_v39+50]");
					object obj20 = 0;
					break;
				}
				}
				Vector3 direction2 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 81));
				Vector3 vector4 = transform.TransformDirection(direction2);
				Vector3 otherEnd = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 65));
				Vector3 otherStart = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 81));
				Vector3 end = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 49));
				float num11 = num9 * vector4.z;
				Vector3 start = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 33));
				_ = top.z;
				_ = bottom.z;
				_ = vector4.x;
				float num12 = vector3.z - num11;
				float num13 = num11 + vector3.z;
				_ = top.x;
				_ = bottom.x;
				float num14 = SegmentDistance(start, end, otherStart, otherEnd);
				float num15 = num5 + margin;
				bool flag9 = num15 < num14;
				return !flag9;
			}
		}
		throw new NullReferenceException();
	}

	private unsafe static bool IsColumnInSphere(SphereCollider sphere, Vector3 bottom, Vector3 top, float margin)
	{
		//IL_014a: Expected I4, but got Obj
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_00e1: Expected VT, but got Ref
		//IL_00fa: Expected VT, but got Ref
		//IL_00fa: Expected VT, but got Ref
		//IL_00fa: Expected VT, but got Ref
		//IL_00fa: Expected VT, but got Ref
		if ((object)sphere != null)
		{
			Transform transform = sphere.transform;
			if ((object)transform != null)
			{
				Vector3 lossyScale = transform.lossyScale;
				float x = lossyScale.x;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj = x & 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj3 = default;
				object obj2 = obj3 & 0;
				float z = lossyScale.z;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj4 = z & 0;
				float radius = sphere.radius;
				Transform transform2 = sphere.transform;
				Vector3 center = sphere.center;
				if ((object)transform2 != null)
				{
					float num = default;
					Vector3 vector = transform2.TransformPoint((Vector3)(&num));
					object obj5 = default;
					object obj6 = default;
					object obj7 = default;
					float num2 = SegmentDistance((Vector3)(&obj5), (Vector3)(&obj6), (Vector3)(&obj7), (Vector3)(&num));
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
					{
						obj2 = obj4;
					}
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
					{
						obj = obj2;
					}
					float num3 = (float)obj * radius;
					float num4 = num3 + margin;
					bool flag = num4 < num2;
					return !flag;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private static float SegmentDistance(Vector3 start, Vector3 end, Vector3 otherStart, Vector3 otherEnd)
	{
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Expected Obj, but got Unknown
		//IL_04a9: Invalid comparison between I4 and F4
		//IL_04e9: Expected F4, but got I4
		//IL_04c9: Expected F4, but got I4
		//IL_04d2: Expected F4, but got I4
		//IL_0352: Expected F4, but got I4
		//IL_068b: Invalid comparison between I4 and F4
		//IL_02ff: Invalid comparison between I4 and F4
		//IL_06ad: Expected I, but got Obj
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Expected Obj, but got Unknown
		//IL_0437: Invalid comparison between I4 and F4
		//IL_0477: Expected F4, but got I4
		//IL_0457: Expected F4, but got I4
		//IL_0460: Expected F4, but got I4
		//IL_053a: Expected F4, but got I4
		//IL_03a6: Invalid comparison between I4 and F4
		//IL_03c6: Expected F4, but got I4
		float num = start.z - otherStart.z;
		float num2 = end.x - start.x;
		float num3 = start.x - otherStart.x;
		float num4 = end.z - start.z;
		float num5 = otherEnd.x - otherStart.x;
		float num6 = otherEnd.z - otherStart.z;
		object obj2 = default;
		object obj = obj2 - obj2;
		object obj3 = obj2 - obj2;
		object obj4 = obj2 - obj2;
		float num7 = num4 * num4;
		float num8 = num2 * num2;
		object obj5 = obj * obj;
		object obj6 = obj3 * obj3;
		float num9 = (float)obj5 + num8;
		object obj7 = obj4 * obj3;
		object obj8 = obj4 * obj;
		float num10 = num5 * num5;
		float num11 = num9 + num7;
		float num12 = num6 * num6;
		float num13 = (float)obj6 + num10;
		float num14 = num3 * num5;
		float num15 = num3 * num2;
		float num16 = num13 + num12;
		float num17 = (float)obj7 + num14;
		float num18 = num * num4;
		float num19 = (float)obj8 + num15;
		float num20 = num * num6;
		float num21 = num17 + num20;
		float num22 = num19 + num18;
		float num27;
		float num34;
		if (1E-06f < num16)
		{
			float num23 = num2 * num5;
			object obj9 = obj * obj3;
			float num24 = num6 * num4;
			float num25 = num23 + (float)obj9;
			float num26 = num16 * num11;
			num27 = num25 + num24;
			float num28 = num27 * num27;
			float num29 = num26 - num28;
			if (num29 > 1E-06f)
			{
				float num30 = num27 * num21;
				float num31 = num22 * num16;
				float num32 = num30 - num31;
				float num33 = num32 / num29;
				if (!(0f > num33))
				{
					bool flag = !(1f > num33);
					num34 = 1f;
					if (!flag)
					{
						num34 = num33;
					}
					goto IL_0655;
				}
			}
			num34 = 0f;
			goto IL_0655;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj10 = num22 ^ 0;
		float num35 = (float)obj10 / num11;
		float num36;
		float num37;
		if (0f > num35)
		{
			num36 = 0f;
			num37 = 0f;
			goto IL_055b;
		}
		num36 = 1f;
		num37 = 0f;
		goto IL_0636;
		IL_0655:
		float num38 = num34 * num27;
		float num39 = num38 + num21;
		num37 = num39 / num16;
		if (!(0f > num37))
		{
			bool flag2 = !(num37 > 1f);
			num36 = num34;
			if (!flag2)
			{
				float num40 = num27 - num22;
				float num41 = num40 / num11;
				if (0f > num41)
				{
					num36 = 0f;
					num37 = 1f;
				}
				else
				{
					bool flag3 = !(1f > num41);
					num36 = 1f;
					if (!flag3)
					{
						num36 = num41;
					}
					num37 = 1f;
				}
			}
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
			object obj11 = num22 ^ 0;
			num35 = (float)obj11 / num11;
			if (!(0f > num35))
			{
				num36 = 1f;
				num37 = 0f;
				goto IL_0636;
			}
			num36 = 0f;
			num37 = 0f;
		}
		goto IL_055b;
		IL_055b:
		float num42 = num2 * num36;
		float num43 = (float)obj * num36;
		float num44 = num42 + start.x;
		float num45 = num4 * num36;
		float num46 = num43 + (float)obj2;
		float num47 = num5 * num37;
		float num48 = num45 + start.z;
		float num49 = (float)obj3 * num37;
		float num50 = num6 * num37;
		float num51 = num47 + otherStart.x;
		float num52 = num49 + (float)obj2;
		float num53 = num50 + otherStart.z;
		nint num54 = (nint)typeof(Math);
		float num55 = num44 - num51;
		float num56 = num46 - num52;
		float num57 = num48 - num53;
		float num58 = num55 * num55;
		float num59 = num56 * num56;
		float num60 = num57 * num57;
		float num61 = num58 + num59;
		float num62 = num61 + num60;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ rcx_v2 (Il2CppClass<System.Math>)+DC]");
		if ((nint)0 <= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
			return 0f;
		}
		float result = (float)Math.Sqrt(num62);
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
		return result;
		IL_0636:
		if (num36 > num35)
		{
			num36 = num35;
		}
		goto IL_055b;
	}

	private unsafe static Vector3 Abs(Vector3 vector)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected F4, but got Unknown
		//IL_0022: Expected native int or pointer, but got VT
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected F4, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected F4, but got Unknown
		//IL_0063: Expected native int or pointer, but got VT
		//IL_0070: Expected native int or pointer, but got VT
		float x = vector.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		float x2 = x & 0;
		Vector3 vector2 = default;
		((Vector3*)(nint)vector2)->x = x2;
		float z = vector.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		float z2 = z & 0;
		float y = vector.y;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		float y2 = y & 0;
		((Vector3*)(nint)vector2)->z = z2;
		((Vector3*)(nint)vector2)->y = y2;
		return vector2;
	}

	private void MarkCone()
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected I4, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected I4, but got Unknown
		//IL_0152: Expected Obj, but got I4
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected I4, but got Unknown
		TicketRoom ticketRoom = Room;
		TicketPileCore componentInChildren = ticketRoom.GetComponentInChildren<TicketPileCore>();
		cone = componentInChildren;
		if (!(cone != null))
		{
			return;
		}
		RectInt rectInt = ToConeRect(coneRadius = cone.FloorRadius);
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm6,4\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,0Ch\"");
		int num = rectInt.m_XMin + rectInt.m_XMin;
		bool flag = rectInt.m_XMin < num;
		int i = rectInt.m_XMin;
		if (!flag)
		{
			i = num;
		}
		int num2 = rectInt.m_XMin + rectInt.m_XMin;
		bool flag2 = rectInt.m_XMin > num2;
		int num3 = rectInt.m_XMin;
		if (!flag2)
		{
			num3 = num2;
		}
		object obj = default;
		for (; i < num3; i++)
		{
			int num4 = obj + rectInt.m_XMin;
			bool flag3 = rectInt.m_XMin < num4;
			int j = rectInt.m_XMin;
			if (!flag3)
			{
				j = num4;
			}
			int num5 = obj + rectInt.m_XMin;
			bool flag4 = rectInt.m_XMin > num5;
			int num6 = rectInt.m_XMin;
			if (!flag4)
			{
				num6 = num5;
			}
			for (; j < num6; j++)
			{
				object obj2 = i * width;
				bool[] array = isUnderCone;
				int cell = obj2 + j;
				bool flag5 = IsUnderCone(cell, coneRadius);
			}
		}
	}

	private void NarrowCone()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected I4, but got Unknown
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Expected I4, but got Unknown
		//IL_00ff: Expected Obj, but got I4
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected I4, but got Unknown
		//IL_01b7: Expected I4, but got I8
		RectInt rectInt = ToConeRect(coneRadius);
		float floorRadius = cone.FloorRadius;
		coneRadius = floorRadius;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm6,4\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,0Ch\"");
		int num = rectInt.m_XMin + rectInt.m_XMin;
		bool flag = rectInt.m_XMin < num;
		int i = rectInt.m_XMin;
		if (!flag)
		{
			i = num;
		}
		int num2 = rectInt.m_XMin + rectInt.m_XMin;
		bool flag2 = rectInt.m_XMin > num2;
		int num3 = rectInt.m_XMin;
		if (!flag2)
		{
			num3 = num2;
		}
		object obj = default;
		for (; i < num3; i++)
		{
			int num4 = obj + rectInt.m_XMin;
			bool flag3 = rectInt.m_XMin < num4;
			int j = rectInt.m_XMin;
			if (!flag3)
			{
				j = num4;
			}
			int num5 = obj + rectInt.m_XMin;
			bool flag4 = rectInt.m_XMin > num5;
			int num6 = rectInt.m_XMin;
			if (!flag4)
			{
				num6 = num5;
			}
			for (; j < num6; j++)
			{
				object obj2 = i * width;
				int cell = obj2 + j;
				bool flag5 = IsUnderCone(cell, coneRadius);
				bool[] array = isUnderCone;
				bool flag6 = flag5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ rbx_v4 (System.Int32)+20+v95 @ rdx_v10 (System.Boolean[])]");
				if ((nint)(flag6 ? 1 : 0) == 0)
				{
					continue;
				}
				bool flag7 = IsBlocked(cell);
				bool[] array2 = isUnderCone;
				bool flag8 = IsBlocked(cell);
				bool flag9 = flag8 == flag7;
				int num7 = 0;
				if (!flag9)
				{
					num7 = -1;
					if (!flag7)
					{
						num7 = 1;
					}
					MarkRiderDisc(cell, num7);
				}
			}
		}
	}

	private bool IsUnderCone(int cell, float radius)
	{
		//IL_0170: Expected I4, but got Obj
		//IL_00a1: Invalid comparison between F4 and I4
		//IL_017e: Expected I, but got Obj
		//IL_014c: Invalid comparison between F4 and I4
		Vector3 cellCentre = GetCellCentre(cell);
		if ((object)cone != null)
		{
			Transform transform = cone.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				float num = cellCentre.x - position.x;
				float num2 = cellCentre.z - position.z;
				if (!(radius > 0f))
				{
					return false;
				}
				nint num3 = (nint)typeof(Math);
				float num4 = num2 * num2;
				float num5 = num * num;
				float num6 = num4 + num5;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v162 @ rcx_v6 (Il2CppClass<System.Math>)+DC]");
				if ((nint)0 <= (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
				}
				else
				{
					double num7 = Math.Sqrt(num6);
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm1,xmm0\"");
				float num8 = cellSize * 0.7071068f;
				float num9 = num8 + radius;
				bool flag = num9 < 0f;
				return !flag;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe RectInt ToConeRect(float radius)
	{
		//IL_00ca: Expected VT, but got Obj
		//IL_009c: Expected VT, but got Ref
		//IL_00b2: Expected native int or pointer, but got VT
		if ((object)cone != null)
		{
			Transform transform = cone.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				Transform transform2 = base.transform;
				if ((object)transform2 != null)
				{
					Vector3 position2 = transform2.position;
					RectInt rectInt = default;
					float num = default;
					((RectInt*)(nint)rectInt)->m_XMin = ToCellRect((Bounds)(&num)).m_XMin;
					return rectInt;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (RectInt)ex;
	}

	private unsafe void MarkPileCards()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_0029: Expected Obj, but got I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected Obj, but got Unknown
		//IL_017c: Expected I, but got Obj
		//IL_024f: Expected VT, but got I
		//IL_0129: Expected Obj, but got I4
		//IL_01aa: Expected Obj, but got I4
		//IL_0198: Expected I, but got Obj
		//IL_01be: Expected VT, but got Ref
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected Obj, but got Unknown
		//IL_025d: Expected Obj, but got I4
		TicketRoom ticketRoom = Room;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		List<TicketPile> piles = ticketRoom.piles;
		object obj5 = default;
		TicketPile ticketPile = default;
		System.__Canon key = default;
		TicketPile ticketPile2 = default;
		int num3 = default;
		while (true)
		{
			((Dictionary<TicketPile, RectInt[]>)null).set_Item((TicketPile)(object)typeof(IReadOnlyCollection<TicketPile>), (RectInt[])(object)piles);
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			int cardCount = ticketPile.CardCount;
			RectInt[] array = new RectInt[cardCount];
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			((Dictionary<System.__Canon, System.__Canon>)(object)cardFootprints).set_Item(key, (System.__Canon)(object)array);
			object obj6 = array + 32;
			int num = 0;
			while (num < array.Length)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				PileTicket card = ticketPile2.GetCard(num);
				if (obj2 == null)
				{
					obj2 = 1;
				}
				RectInt rectInt;
				if (card != null && !card.IsAwake)
				{
					rectInt = MeasureFootprint(card);
				}
				else
				{
					bool flag = obj != null;
					nint num2 = (nint)typeof(FloorMap);
					if (!flag)
					{
						num2 = (nint)typeof(FloorMap);
						obj = 1;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v450 @ rax_v22 (Il2CppClass<GameScripts.FloorMaps.FloorMap>)+98]");
					rectInt = (RectInt)0;
				}
				obj6 = rectInt.m_XMin;
				CountCards((RectInt)(&num3), 1);
				num++;
				obj6 += 16;
				piles = ticketRoom.piles;
			}
			obj4++;
			obj3 = obj4;
		}
	}

	private void MarkCellsNearBlocked()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected Obj, but got Unknown
		int[] array = blockedNearby;
		object obj = 32;
		int i = 0;
		int num = 0;
		for (int j = 0; num < array.Length; array = blockedNearby, j++, i++, obj += 4, num = j)
		{
			bool[] array2 = isFurniture;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rsi_v4 (System.Int32)+20+v100 @ rax_v7 (System.Boolean[])]");
			if ((nint)0 == 0)
			{
				bool[] array3 = isUnderCone;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rsi_v4 (System.Int32)+20+v101 @ rax_v12 (System.Boolean[])]");
				if ((nint)0 == 0)
				{
					int[] array4 = cardCounts;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rax_v13 (System.Int32[])+v44 @ rbp_v4]");
					if ((nint)0 <= (nint)0)
					{
						continue;
					}
				}
			}
			MarkRiderDisc(j, 1);
		}
	}

	private void FollowPiles()
	{
		//IL_001b: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I4
		//IL_07e8: Expected I, but got Obj
		//IL_0039: Expected Obj, but got I
		//IL_0042: Expected Obj, but got I4
		//IL_00b9: Expected I, but got Obj
		//IL_04bf: Expected Obj, but got I
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_00f1: Expected Obj, but got I
		//IL_00fa: Expected Obj, but got I4
		//IL_0175: Expected I, but got Obj
		//IL_0198: Expected Obj, but got I4
		//IL_0502: Expected Obj, but got I
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Expected Obj, but got Unknown
		//IL_01b6: Expected Obj, but got I
		//IL_01bf: Expected Obj, but got I4
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_023a: Expected I, but got Obj
		//IL_025d: Expected Obj, but got I4
		//IL_0545: Expected Obj, but got I
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Expected Obj, but got Unknown
		//IL_027b: Expected Obj, but got I
		//IL_0284: Expected Obj, but got I4
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected Obj, but got Unknown
		//IL_02ff: Expected I, but got Obj
		//IL_0322: Expected Obj, but got I4
		//IL_0588: Expected Obj, but got I
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Expected Obj, but got Unknown
		//IL_0340: Expected Obj, but got I
		//IL_0349: Expected Obj, but got I4
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Expected Obj, but got Unknown
		//IL_03c4: Expected I, but got Obj
		//IL_03e7: Expected Obj, but got I4
		//IL_05cb: Expected Obj, but got I
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Expected Obj, but got Unknown
		//IL_0405: Expected Obj, but got I
		//IL_040e: Expected Obj, but got I4
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Expected Obj, but got Unknown
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Expected Obj, but got Unknown
		//IL_060e: Expected Obj, but got I
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Expected Obj, but got Unknown
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Expected Obj, but got Unknown
		TicketRoom ticketRoom = Room;
		List<TicketPile> piles = ticketRoom.piles;
		object obj = 0;
		object obj2 = 0;
		TicketPile ticketPile = default;
		TicketPile ticketPile2 = default;
		object obj27 = default;
		TicketPile ticketPile3 = default;
		TicketPile ticketPile4 = default;
		TicketPile ticketPile5 = default;
		while (true)
		{
			nint num = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0079;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r8_v42+v255 @ rax_v89*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_0079;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r8_v42+8+v359 @ rcx_v78*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_0088;
			IL_02ca:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v711 @ rax_v25] (should have been resolved before IL gen)");
			Action<PileTicket> value = PlaceCard;
			ticketPile.OnCardFrozen += value;
			nint num2 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag = (nint)0 >= (nint)0;
			object obj11 = 0;
			if (flag)
			{
				goto IL_0380;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj11 = 0;
			object obj12 = 0;
			while (true)
			{
				object obj13 = obj12 + obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v755 @ r9_v23+v757 @ rax_v53*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj12++;
				object obj14 = obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj14 < 0)
				{
					continue;
				}
				goto IL_0380;
			}
			object obj15 = obj12 + obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v755 @ r9_v23+8+v815 @ rcx_v54*8]");
			object obj16 = (nint)0 + (nint)19;
			object obj17 = obj16 << 4;
			object obj18 = obj17 + num2;
			goto IL_038f;
			IL_038f:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v812 @ rax_v30] (should have been resolved before IL gen)");
			Action<IReadOnlyList<PileTicket>, Vector3> value2 = (Action<IReadOnlyList<PileTicket>, Vector3>)new Action<System.__Canon, Vector3>(PlaceShiftedCards);
			ticketPile2.OnCardsShifted += value2;
			nint num3 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r10_v8 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag2 = (nint)0 >= (nint)0;
			object obj19 = 0;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r10_v8 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
				obj19 = 0;
				object obj20 = 0;
				while (true)
				{
					object obj21 = obj20 + obj20;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v856 @ r9_v21+v858 @ rax_v44*8]");
					if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
					{
						break;
					}
					obj20++;
					object obj22 = obj20;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r10_v8 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
					if ((nint)obj22 < 0)
					{
						continue;
					}
					goto IL_0445;
				}
				object obj23 = obj20 + obj20;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v856 @ r9_v21+8+v916 @ rcx_v48*8]");
				object obj24 = (nint)0 + (nint)19;
				object obj25 = obj24 << 4;
				object obj26 = obj25 + num3;
				goto IL_0454;
			}
			goto IL_0445;
			IL_01f6:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0205;
			IL_0079:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0088;
			IL_0088:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v356 @ rax_v6] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj27))
			{
				break;
			}
			nint num4 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0131;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj28 = 0;
			object obj29 = 0;
			while (true)
			{
				object obj30 = obj29 + obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v421 @ r8_v39+v424 @ rax_v80*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj29++;
				object obj31 = obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj31 < 0)
				{
					continue;
				}
				goto IL_0131;
			}
			object obj32 = obj29 + obj29;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v421 @ r8_v39+8+v490 @ rcx_v72*8]");
			object obj33 = (nint)0 + (nint)19;
			object obj34 = obj33 << 4;
			object obj35 = obj34 + num4;
			goto IL_0140;
			IL_0205:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v610 @ rax_v20] (should have been resolved before IL gen)");
			Action<PileTicket> value3 = ForgetCard;
			ticketPile3.OnCardWoken += value3;
			nint num5 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag3 = (nint)0 >= (nint)0;
			object obj36 = 0;
			if (flag3)
			{
				goto IL_02bb;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj36 = 0;
			object obj37 = 0;
			while (true)
			{
				object obj38 = obj37 + obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v654 @ r9_v25+v656 @ rax_v62*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj37++;
				object obj39 = obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj39 < 0)
				{
					continue;
				}
				goto IL_02bb;
			}
			object obj40 = obj37 + obj37;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v654 @ r9_v25+8+v714 @ rcx_v60*8]");
			object obj41 = (nint)0 + (nint)19;
			object obj42 = obj41 << 4;
			object obj43 = obj42 + num5;
			goto IL_02ca;
			IL_0454:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v913 @ rax_v35] (should have been resolved before IL gen)");
			Action<PileTicket> value4 = ForgetCard;
			ticketPile4.OnCardReturnedToCone += value4;
			obj2++;
			obj = obj2;
			continue;
			IL_0445:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0454;
			IL_0380:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_038f;
			IL_0131:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0140;
			IL_0140:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v487 @ rax_v15] (should have been resolved before IL gen)");
			Action<PileTicket, Ticket> value5 = ForgetTakenCard;
			ticketPile5.OnCardTaken += value5;
			nint num6 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag4 = (nint)0 >= (nint)0;
			object obj44 = 0;
			if (flag4)
			{
				goto IL_01f6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj44 = 0;
			object obj45 = 0;
			while (true)
			{
				object obj46 = obj45 + obj45;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v553 @ r9_v27+v555 @ rax_v71*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj45++;
				object obj47 = obj45;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj47 < 0)
				{
					continue;
				}
				goto IL_01f6;
			}
			object obj48 = obj45 + obj45;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v553 @ r9_v27+8+v613 @ rcx_v66*8]");
			object obj49 = (nint)0 + (nint)19;
			object obj50 = obj49 << 4;
			object obj51 = obj50 + num6;
			goto IL_0205;
			IL_02bb:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_02ca;
		}
		if (cone != null)
		{
			Action value6 = NarrowCone;
			cone.OnSunk += value6;
		}
	}

	private void StopFollowingPiles()
	{
		//IL_002a: Expected Obj, but got I4
		//IL_0033: Expected Obj, but got I4
		//IL_0806: Expected I, but got Obj
		//IL_0048: Expected Obj, but got I
		//IL_0051: Expected Obj, but got I4
		//IL_00c8: Expected I, but got Obj
		//IL_04ce: Expected Obj, but got I
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_0100: Expected Obj, but got I
		//IL_0109: Expected Obj, but got I4
		//IL_0184: Expected I, but got Obj
		//IL_01a7: Expected Obj, but got I4
		//IL_0511: Expected Obj, but got I
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Expected Obj, but got Unknown
		//IL_01c5: Expected Obj, but got I
		//IL_01ce: Expected Obj, but got I4
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0249: Expected I, but got Obj
		//IL_026c: Expected Obj, but got I4
		//IL_0554: Expected Obj, but got I
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Expected Obj, but got Unknown
		//IL_028a: Expected Obj, but got I
		//IL_0293: Expected Obj, but got I4
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected Obj, but got Unknown
		//IL_030e: Expected I, but got Obj
		//IL_0331: Expected Obj, but got I4
		//IL_0597: Expected Obj, but got I
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Expected Obj, but got Unknown
		//IL_034f: Expected Obj, but got I
		//IL_0358: Expected Obj, but got I4
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected Obj, but got Unknown
		//IL_03d3: Expected I, but got Obj
		//IL_03f6: Expected Obj, but got I4
		//IL_05da: Expected Obj, but got I
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Expected Obj, but got Unknown
		//IL_0414: Expected Obj, but got I
		//IL_041d: Expected Obj, but got I4
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Expected Obj, but got Unknown
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Expected Obj, but got Unknown
		//IL_061d: Expected Obj, but got I
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Expected Obj, but got Unknown
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Expected Obj, but got Unknown
		if (!IsBuilt__BackingField)
		{
			return;
		}
		TicketRoom ticketRoom = Room;
		List<TicketPile> piles = ticketRoom.piles;
		object obj = 0;
		object obj2 = 0;
		TicketPile ticketPile = default;
		TicketPile ticketPile2 = default;
		object obj27 = default;
		TicketPile ticketPile3 = default;
		TicketPile ticketPile4 = default;
		TicketPile ticketPile5 = default;
		while (true)
		{
			nint num = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0088;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v345 @ r8_v43+v348 @ rax_v90*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_0088;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v345 @ r8_v43+8+v408 @ rcx_v79*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_0097;
			IL_02d9:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v758 @ rax_v26] (should have been resolved before IL gen)");
			Action<PileTicket> value = PlaceCard;
			ticketPile.OnCardFrozen -= value;
			nint num2 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v203 @ r10_v8 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag = (nint)0 >= (nint)0;
			object obj11 = 0;
			if (flag)
			{
				goto IL_038f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v203 @ r10_v8 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj11 = 0;
			object obj12 = 0;
			while (true)
			{
				object obj13 = obj12 + obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v802 @ r9_v24+v804 @ rax_v54*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj12++;
				object obj14 = obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v203 @ r10_v8 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj14 < 0)
				{
					continue;
				}
				goto IL_038f;
			}
			object obj15 = obj12 + obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v802 @ r9_v24+8+v862 @ rcx_v55*8]");
			object obj16 = (nint)0 + (nint)19;
			object obj17 = obj16 << 4;
			object obj18 = obj17 + num2;
			goto IL_039e;
			IL_039e:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v859 @ rax_v31] (should have been resolved before IL gen)");
			Action<IReadOnlyList<PileTicket>, Vector3> value2 = (Action<IReadOnlyList<PileTicket>, Vector3>)new Action<System.__Canon, Vector3>(PlaceShiftedCards);
			ticketPile2.OnCardsShifted -= value2;
			nint num3 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ r10_v9 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag2 = (nint)0 >= (nint)0;
			object obj19 = 0;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ r10_v9 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
				obj19 = 0;
				object obj20 = 0;
				while (true)
				{
					object obj21 = obj20 + obj20;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v903 @ r9_v22+v905 @ rax_v45*8]");
					if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
					{
						break;
					}
					obj20++;
					object obj22 = obj20;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ r10_v9 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
					if ((nint)obj22 < 0)
					{
						continue;
					}
					goto IL_0454;
				}
				object obj23 = obj20 + obj20;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v903 @ r9_v22+8+v963 @ rcx_v49*8]");
				object obj24 = (nint)0 + (nint)19;
				object obj25 = obj24 << 4;
				object obj26 = obj25 + num3;
				goto IL_0463;
			}
			goto IL_0454;
			IL_0205:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0214;
			IL_0088:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0097;
			IL_0097:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v405 @ rax_v7] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj27))
			{
				break;
			}
			nint num4 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v200 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0140;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v200 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj28 = 0;
			object obj29 = 0;
			while (true)
			{
				object obj30 = obj29 + obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v470 @ r8_v40+v473 @ rax_v81*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj29++;
				object obj31 = obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v200 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj31 < 0)
				{
					continue;
				}
				goto IL_0140;
			}
			object obj32 = obj29 + obj29;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v470 @ r8_v40+8+v539 @ rcx_v73*8]");
			object obj33 = (nint)0 + (nint)19;
			object obj34 = obj33 << 4;
			object obj35 = obj34 + num4;
			goto IL_014f;
			IL_0214:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v657 @ rax_v21] (should have been resolved before IL gen)");
			Action<PileTicket> value3 = ForgetCard;
			ticketPile3.OnCardWoken -= value3;
			nint num5 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag3 = (nint)0 >= (nint)0;
			object obj36 = 0;
			if (flag3)
			{
				goto IL_02ca;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj36 = 0;
			object obj37 = 0;
			while (true)
			{
				object obj38 = obj37 + obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v701 @ r9_v26+v703 @ rax_v63*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj37++;
				object obj39 = obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj39 < 0)
				{
					continue;
				}
				goto IL_02ca;
			}
			object obj40 = obj37 + obj37;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v701 @ r9_v26+8+v761 @ rcx_v61*8]");
			object obj41 = (nint)0 + (nint)19;
			object obj42 = obj41 << 4;
			object obj43 = obj42 + num5;
			goto IL_02d9;
			IL_0463:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v960 @ rax_v36] (should have been resolved before IL gen)");
			Action<PileTicket> value4 = ForgetCard;
			ticketPile4.OnCardReturnedToCone -= value4;
			obj2++;
			obj = obj2;
			continue;
			IL_0454:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0463;
			IL_038f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_039e;
			IL_0140:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_014f;
			IL_014f:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v536 @ rax_v16] (should have been resolved before IL gen)");
			Action<PileTicket, Ticket> value5 = ForgetTakenCard;
			ticketPile5.OnCardTaken -= value5;
			nint num6 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag4 = (nint)0 >= (nint)0;
			object obj44 = 0;
			if (flag4)
			{
				goto IL_0205;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj44 = 0;
			object obj45 = 0;
			while (true)
			{
				object obj46 = obj45 + obj45;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v600 @ r9_v28+v602 @ rax_v72*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj45++;
				object obj47 = obj45;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj47 < 0)
				{
					continue;
				}
				goto IL_0205;
			}
			object obj48 = obj45 + obj45;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v600 @ r9_v28+8+v660 @ rcx_v67*8]");
			object obj49 = (nint)0 + (nint)19;
			object obj50 = obj49 << 4;
			object obj51 = obj50 + num6;
			goto IL_0214;
			IL_02ca:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_02d9;
		}
		if (cone != null)
		{
			Action value6 = NarrowCone;
			cone.OnSunk -= value6;
		}
	}

	private unsafe void ForgetTakenCard(PileTicket card, Ticket ticket)
	{
		//IL_0018: Expected VT, but got Ref
		object obj = default;
		ReplaceFootprint(card, (RectInt)(&obj));
	}

	private unsafe void ForgetCard(PileTicket card)
	{
		//IL_0018: Expected VT, but got Ref
		object obj = default;
		ReplaceFootprint(card, (RectInt)(&obj));
	}

	private unsafe void PlaceCard(PileTicket card)
	{
		//IL_001c: Expected VT, but got Ref
		RectInt rectInt = MeasureFootprint(card);
		object obj = default;
		ReplaceFootprint(card, (RectInt)(&obj));
	}

	private unsafe void PlaceShiftedCards(IReadOnlyList<PileTicket> cards, Vector3 shift)
	{
		//IL_01ff: Expected Obj, but got I4
		//IL_0208: Expected Obj, but got I4
		//IL_0283: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_001e: Expected Obj, but got I4
		//IL_0095: Expected I, but got Obj
		//IL_0192: Expected Obj, but got I
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0142: Expected VT, but got Ref
		//IL_00cd: Expected Obj, but got I
		//IL_00d6: Expected Obj, but got I4
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected Obj, but got Unknown
		//IL_01d5: Expected Obj, but got I
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		object obj = 0;
		object obj2 = 0;
		object obj11 = default;
		PileTicket card = default;
		int xMin = default;
		while (true)
		{
			nint num = (nint)cards;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketPiles.PileTicket>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0055;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketPiles.PileTicket>>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ r8_v13+v114 @ rax_v22*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<PileTicket>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketPiles.PileTicket>>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_0055;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ r8_v13+8+v216 @ rcx_v21*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_0064;
			IL_0064:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v213 @ rax_v3] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
			{
				break;
			}
			nint num2 = (nint)cards;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketPiles.PileTicket>>)+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketPiles.PileTicket>>)+90]");
				object obj12 = 0;
				object obj13 = 0;
				while (true)
				{
					object obj14 = obj13 + obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r8_v10+v252 @ rcx_v14*8]");
					if (0 == (nint)typeof(IReadOnlyList<PileTicket>))
					{
						break;
					}
					obj13++;
					object obj15 = obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketPiles.PileTicket>>)+126]");
					if ((nint)obj15 < 0)
					{
						continue;
					}
					goto IL_010d;
				}
				object obj16 = obj13 + obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r8_v10+8+v308 @ rcx_v16*8]");
				object obj17 = (nint)0 + (nint)19;
				object obj18 = obj17 << 4;
				object obj19 = obj18 + num2;
				goto IL_011c;
			}
			goto IL_010d;
			IL_010d:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_011c;
			IL_011c:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v305 @ rax_v6] (should have been resolved before IL gen)");
			RectInt rectInt = MeasureFootprint(card);
			ReplaceFootprint(card, (RectInt)(&xMin));
			obj++;
			xMin = rectInt.m_XMin;
			obj2 = obj;
			continue;
			IL_0055:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0064;
		}
	}

	private unsafe void ReplaceFootprint(PileTicket card, RectInt footprint)
	{
		//IL_0045: Expected I4, but got I8
		//IL_0045: Expected VT, but got Ref
		//IL_005d: Expected Obj, but got I4
		//IL_0083: Expected VT, but got Ref
		TicketPile pile = card.Pile;
		RectInt[] array = cardFootprints.get_Item(pile);
		RectInt rectInt = default;
		UpdateCards((RectInt)(&rectInt), -1);
		object obj = card.Index__BackingField + 2;
		object obj2 = obj + obj;
		_ = footprint.m_XMin;
		UpdateCards((RectInt)(&rectInt), 1);
	}

	private void CountCards(RectInt footprint, int change)
	{
		//IL_0129: Expected Obj, but got I4
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		int num = footprint.m_Height + footprint.m_YMin;
		int num2 = footprint.m_YMin + footprint.m_Height;
		bool flag = footprint.m_YMin < num;
		int num3 = change;
		int num4 = footprint.m_YMin;
		if (!flag)
		{
			num3 = change;
			num4 = num;
		}
		while (true)
		{
			bool flag2 = footprint.m_YMin <= num2;
			int num5 = num2;
			if (!flag2)
			{
				num5 = footprint.m_YMin;
			}
			if (num4 >= num5)
			{
				break;
			}
			int num6 = footprint.m_Width + footprint.m_XMin;
			int num7 = footprint.m_XMin + footprint.m_Width;
			bool flag3 = footprint.m_XMin < num6;
			int num8 = footprint.m_XMin;
			if (!flag3)
			{
				num8 = num6;
			}
			while (true)
			{
				bool flag4 = footprint.m_XMin <= num7;
				int num9 = num7;
				if (!flag4)
				{
					num9 = footprint.m_XMin;
				}
				if (num8 >= num9)
				{
					break;
				}
				int[] array = cardCounts;
				object obj = num4 * width;
				object obj2 = obj + num8;
				num3 = array[obj2] + change;
				num8++;
				array[obj2] = num3;
			}
			num4++;
		}
	}

	private void UpdateCards(RectInt footprint, int change)
	{
		//IL_00ee: Expected Obj, but got I4
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected I4, but got Unknown
		//IL_0113: Expected I, but got Obj
		//IL_012d: Expected Obj, but got I
		//IL_020b: Expected I, but got Obj
		//IL_0189: Expected I4, but got I8
		int num = footprint.m_Height + footprint.m_YMin;
		bool flag = footprint.m_YMin < num;
		int num2 = footprint.m_YMin;
		if (!flag)
		{
			num2 = num;
		}
		int num3 = footprint.m_Height + footprint.m_YMin;
		int num4 = change;
		int yMin = footprint.m_YMin;
		while (true)
		{
			bool flag2 = yMin <= num3;
			int num5 = num3;
			if (!flag2)
			{
				num5 = yMin;
			}
			if (num2 >= num5)
			{
				break;
			}
			int num6 = footprint.m_Width + footprint.m_XMin;
			int num7 = footprint.m_XMin + footprint.m_Width;
			bool flag3 = footprint.m_XMin < num6;
			int num8 = footprint.m_XMin;
			if (!flag3)
			{
				num8 = num6;
			}
			while (true)
			{
				bool flag4 = footprint.m_XMin <= num7;
				int num9 = num7;
				if (!flag4)
				{
					num9 = footprint.m_XMin;
				}
				if (num8 >= num9)
				{
					break;
				}
				object obj = num2 * width;
				int cell = obj + num8;
				bool flag5 = IsBlocked(cell);
				nint num10 = (nint)cardCounts;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r9_v2 (Il2CppMethodInfo)+20+v86 @ rbx_v3 (System.Int32)*4]");
				object obj2 = (nint)change + (nint)0;
				bool flag6 = IsBlocked(cell);
				bool flag7 = flag6 == flag5;
				num4 = 0;
				if (!flag7)
				{
					num4 = 1;
					if (!flag6)
					{
						num4 = -1;
					}
					MarkRiderDisc(cell, num4);
					num10 = unchecked((nint)null);
				}
				num8++;
			}
			yMin = footprint.m_YMin;
			num2++;
		}
	}

	private bool IsBlocked(int cell)
	{
		//IL_0193: Expected I4, but got Obj
		//IL_00ff: Expected Obj, but got I4
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		bool[] array = isFurniture;
		if (cell < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [cell @ rdx (System.Int32)+20+v0 @ r8_v1 (System.Boolean[])]");
			if ((nint)0 != 0)
			{
				goto IL_017f;
			}
			bool[] array2 = isUnderCone;
			if (cell < array2.Length)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [cell @ rdx (System.Int32)+20+v65 @ r8_v5 (System.Boolean[])]");
				if ((nint)0 != 0)
				{
					goto IL_017f;
				}
				int[] array3 = cardCounts;
				if (cell < array3.Length)
				{
					object obj = array3[cell] ^ array3[cell];
					object obj2 = array3[cell] & obj;
					bool flag = (nint)obj2 < 0;
					bool flag2 = array3[cell] < 0;
					bool flag3 = array3[cell] == 0;
					bool flag4 = flag2 == flag;
					bool flag5 = !flag3;
					return flag5 & flag4;
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
		IL_017f:
		return true;
	}

	private void MarkRiderDisc(int cell, int change)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0085: Expected Obj, but got VT
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_0154: Expected Obj, but got I4
		//IL_0165: Expected I4, but got Obj
		int num = cell / width;
		int num2 = cell % width;
		List<Vector2Int> list = riderDisc;
		int num3 = 0;
		int num4 = 0;
		while (true)
		{
			int num5 = num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v138 @ rcx_v2 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
			if ((nint)num5 < (nint)0)
			{
				Vector2Int vector2Int = riderDisc.get_Item(num4);
				object obj = num2 + vector2Int;
				Vector2Int vector2Int2 = riderDisc.get_Item(num4);
				object obj2 = vector2Int2 >> 32;
				object obj3 = obj2 + num;
				if ((nint)obj >= 0 && (nint)obj < width && (nint)obj3 >= 0 && (nint)obj3 < depth)
				{
					int[] array = blockedNearby;
					object obj4 = obj3 * width;
					object obj5 = obj4 + obj;
					object obj6 = array[obj5] + change;
					array[obj5] = (int)obj6;
				}
				list = riderDisc;
				num4++;
				num3 = num4;
				continue;
			}
			break;
		}
	}

	private unsafe RectInt MeasureFootprint(PileTicket card)
	{
		//IL_01dd: Expected VT, but got Obj
		//IL_006e: Expected VT, but got Ref
		//IL_0090: Expected Obj, but got I
		//IL_00e7: Invalid comparison between Obj and F4
		//IL_01b2: Expected I, but got Obj
		//IL_01c2: Expected Obj, but got I
		//IL_01ca: Expected I4, but got Obj
		//IL_0202: Expected native int or pointer, but got VT
		//IL_011b: Expected Obj, but got I
		//IL_016d: Invalid comparison between F4 and Obj
		//IL_018e: Expected VT, but got Ref
		int xMin;
		if ((object)card != null)
		{
			BoxCollider collider = card.Collider;
			if ((object)collider != null)
			{
				Transform frame = collider.transform;
				Vector3 center = collider.center;
				Vector3 size = collider.size;
				float num = default;
				Bounds bounds = TransformBounds(frame, (Bounds)(&num));
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v306 @ rax_v9 (UnityEngine.Bounds)+10]");
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v306 @ rax_v9 (UnityEngine.Bounds)+4]");
				object obj = num2 + 0;
				Transform transform = base.transform;
				if ((object)transform != null)
				{
					float num3 = transform.position.y + stepHeight;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num3))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v306 @ rax_v9 (UnityEngine.Bounds)+4]");
						nint num4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v306 @ rax_v9 (UnityEngine.Bounds)+10]");
						object obj2 = num4 - 0;
						Transform transform2 = base.transform;
						if ((object)transform2 == null)
						{
							goto IL_01cf;
						}
						float num5 = transform2.position.y + clearanceHeight;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
						{
							Vector3 vector = default;
							xMin = ToCellRect((Bounds)(&vector)).m_XMin;
							goto IL_01fa;
						}
					}
					nint num6 = (nint)typeof(FloorMap);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v357 @ rax_v15 (Il2CppClass<GameScripts.FloorMaps.FloorMap>)+98]");
					object obj3 = 0;
					xMin = (int)obj3;
					goto IL_01fa;
				}
			}
		}
		goto IL_01cf;
		IL_01cf:
		NullReferenceException ex = new NullReferenceException();
		return (RectInt)ex;
		IL_01fa:
		RectInt rectInt = default;
		((RectInt*)(nint)rectInt)->m_XMin = xMin;
		return rectInt;
	}

	private bool IsInRiderHeight(Bounds bounds)
	{
		//IL_001d: Expected Obj, but got I
		//IL_0152: Expected I4, but got Obj
		//IL_006f: Invalid comparison between Obj and F4
		//IL_00a6: Expected Obj, but got I
		//IL_00f8: Invalid comparison between F4 and Obj
		//IL_0116: Invalid comparison between F4 and I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [bounds @ rdx (UnityEngine.Bounds)+10]");
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [bounds @ rdx (UnityEngine.Bounds)+4]");
		object obj = num + 0;
		Transform transform = base.transform;
		if ((object)transform != null)
		{
			float num2 = transform.position.y + stepHeight;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2))
			{
				return false;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [bounds @ rdx (UnityEngine.Bounds)+4]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [bounds @ rdx (UnityEngine.Bounds)+10]");
			object obj2 = num3 - 0;
			Transform transform2 = base.transform;
			if ((object)transform2 != null)
			{
				float num4 = transform2.position.y + clearanceHeight;
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2);
				float num5 = num4 - (float)obj2;
				bool flag2 = num5 == 0f;
				bool flag3 = !flag;
				bool flag4 = !flag2;
				return flag4 & flag3;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe RectInt ToCellRect(Bounds bounds)
	{
		//IL_0017: Expected Obj, but got VT
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_01d1: Expected I, but got Obj
		//IL_036f: Invalid comparison between F8 and I4
		//IL_0054: Invalid comparison between F8 and I4
		//IL_01ed: Expected Obj, but got VT
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected Obj, but got Unknown
		//IL_0045: Expected F8, but got I4
		//IL_007d: Expected F8, but got I4
		//IL_009a: Invalid comparison between F8 and I4
		//IL_0274: Expected Obj, but got I
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected Obj, but got Unknown
		//IL_008b: Expected F8, but got I4
		//IL_00bb: Expected F8, but got I4
		//IL_02b5: Invalid comparison between F8 and I4
		//IL_00d8: Invalid comparison between F8 and I4
		//IL_02e9: Expected Obj, but got I
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Expected Obj, but got Unknown
		//IL_00c9: Expected F8, but got I4
		//IL_0101: Expected F8, but got I4
		//IL_0173: Invalid comparison between F8 and I4
		//IL_0183: Invalid comparison between F8 and I4
		//IL_032c: Expected F8, but got I4
		//IL_0154: Expected F8, but got I4
		//IL_03c8: Expected I4, but got F8
		//IL_03c3: Expected native int or pointer, but got VT
		//IL_03d5: Expected I4, but got F8
		//IL_03d0: Expected native int or pointer, but got VT
		//IL_03de: Expected F8, but got I4
		//IL_01a4: Expected F8, but got I4
		//IL_0347: Expected I4, but got F8
		//IL_0342: Expected native int or pointer, but got VT
		//IL_0354: Expected I4, but got F8
		//IL_034f: Expected native int or pointer, but got VT
		object obj = bounds.m_Center - bounds.m_Extents;
		object obj2 = obj - areaMin;
		double d = (double)obj2 / (double)cellSize;
		nint num = (nint)typeof(Math);
		double num2 = Math.Floor(d);
		double num3;
		if (num2 < 0.0)
		{
			num3 = 0.0;
		}
		else
		{
			bool flag = !(num2 > (double)width);
			num3 = num2;
			if (!flag)
			{
				num3 = width;
			}
		}
		object obj3 = bounds.m_Extents + bounds.m_Center;
		object obj4 = obj3 - areaMin;
		double d2 = (double)obj4 / (double)cellSize;
		double num4 = Math.Floor(d2);
		double num5 = num4 + 1.0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v297 @ rbx_v7 (Il2CppClass<System.Math>)+DC]");
		if ((nint)0 < (nint)0)
		{
			num5 = 0.0;
		}
		else if (num5 > (double)width)
		{
			num5 = width;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [bounds @ r8 (UnityEngine.Bounds)+8]");
		nint num6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [bounds @ r8 (UnityEngine.Bounds)+14]");
		object obj5 = num6 - 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.FloorMaps.FloorMap)+24]");
		object obj6 = obj5 - 0;
		double d3 = (double)obj6 / (double)cellSize;
		double num7 = Math.Floor(d3);
		double num8;
		if (num7 < 0.0)
		{
			num8 = 0.0;
		}
		else
		{
			bool flag2 = !(num7 > (double)depth);
			num8 = num7;
			if (!flag2)
			{
				num8 = depth;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [bounds @ r8 (UnityEngine.Bounds)+14]");
		nint num9 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [bounds @ r8 (UnityEngine.Bounds)+8]");
		object obj7 = num9 + 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.FloorMaps.FloorMap)+24]");
		object obj8 = obj7 - 0;
		double d4 = (double)obj8 / (double)cellSize;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v297 @ rbx_v7 (Il2CppClass<System.Math>)+DC]");
		bool flag3 = (nint)0 < (nint)0;
		double num10 = Math.Floor(d4);
		double num11 = num10 + 1.0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v297 @ rbx_v7 (Il2CppClass<System.Math>)+DC]");
		if ((nint)0 < (nint)0)
		{
			num11 = 0.0;
		}
		else
		{
			double num12 = num11 - (double)depth;
			flag3 = num12 < 0.0;
			if (num11 > (double)depth)
			{
				num11 = depth;
			}
		}
		double num13 = num5 - num3;
		double num14 = 0.0;
		if (!flag3)
		{
			num14 = num13;
		}
		double num15 = num11 - num8;
		RectInt rectInt = default;
		((RectInt*)(nint)rectInt)->m_Width = (int)num14;
		((RectInt*)(nint)rectInt)->m_XMin = (int)num3;
		double num16 = 0.0;
		if (!flag3)
		{
			num16 = num15;
		}
		((RectInt*)(nint)rectInt)->m_YMin = (int)num8;
		((RectInt*)(nint)rectInt)->m_Height = (int)num16;
		return rectInt;
	}

	private static bool IsMoving(Collider sceneCollider)
	{
		//IL_00d2: Expected I4, but got Obj
		//IL_0013: Expected I, but got Obj
		//IL_001b: Expected I, but got Obj
		//IL_002b: Expected Obj, but got I
		//IL_0067: Expected Obj, but got I
		if ((object)sceneCollider != null)
		{
			nint num = (nint)typeof(CharacterController);
			nint num2 = (nint)sceneCollider;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rdx_v1 (Il2CppClass<UnityEngine.CharacterController>)+128]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r8_v1 (Il2CppClass<UnityEngine.Collider>)+128]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rdx_v1 (Il2CppClass<UnityEngine.CharacterController>)+128]");
			if (num3 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r8_v1 (Il2CppClass<UnityEngine.Collider>)+A8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v9+FFFFFFF8+v43 @ rax_v3*8]");
				if (0 == (nint)typeof(CharacterController))
				{
					return true;
				}
			}
			Rigidbody componentInParent = sceneCollider.GetComponentInParent<Rigidbody>(includeInactive: true);
			return componentInParent != null;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private static bool IsStanding(Collider sceneCollider)
	{
		//IL_0093: Expected I4, but got Obj
		if ((object)sceneCollider != null)
		{
			GameObject gameObject = sceneCollider.gameObject;
			if ((object)gameObject != null)
			{
				if (gameObject.activeInHierarchy)
				{
					return true;
				}
				TicketScanner componentInParent = sceneCollider.GetComponentInParent<TicketScanner>(includeInactive: true);
				return componentInParent != null;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe static bool TryGetBounds(Collider sceneCollider, out Bounds bounds)
	{
		//IL_02ce: Expected I4, but got Obj
		//IL_02a5: Expected Ref, but got VT
		//IL_0058: Expected I, but got Obj
		//IL_0060: Expected I, but got Obj
		//IL_0070: Expected Obj, but got I
		//IL_0152: Expected I, but got Obj
		//IL_0162: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I
		//IL_019e: Expected Obj, but got I
		//IL_0118: Expected VT, but got Ref
		//IL_0129: Expected Ref, but got VT
		//IL_0260: Expected VT, but got Ref
		Bounds bounds3;
		ref Bounds reference;
		if ((object)sceneCollider != null)
		{
			GameObject gameObject = sceneCollider.gameObject;
			if ((object)gameObject != null)
			{
				if (!gameObject.activeInHierarchy)
				{
					nint num = (nint)typeof(BoxCollider);
					nint num2 = (nint)sceneCollider;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ rdx_v7 (Il2CppClass<UnityEngine.BoxCollider>)+128]");
					object obj = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v199 @ r8_v5 (Il2CppClass<UnityEngine.Collider>)+128]");
					nint num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ rdx_v7 (Il2CppClass<UnityEngine.BoxCollider>)+128]");
					if (num3 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v199 @ r8_v5 (Il2CppClass<UnityEngine.Collider>)+A8]");
						object obj2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ rax_v26+FFFFFFF8+v200 @ rax_v10*8]");
						if (0 == (nint)typeof(BoxCollider))
						{
							Transform frame = sceneCollider.transform;
							Vector3 center = ((BoxCollider)sceneCollider).center;
							Vector3 size = ((BoxCollider)sceneCollider).size;
							float num4 = default;
							reference = ref *(Bounds*)TransformBounds(frame, (Bounds)(&num4)).m_Center;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v442 @ rax_v31 (UnityEngine.Bounds)+10]");
							_ = 0;
							return true;
						}
					}
					nint num5 = (nint)typeof(MeshCollider);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ rdx_v8 (Il2CppClass<UnityEngine.MeshCollider>)+128]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v199 @ r8_v5 (Il2CppClass<UnityEngine.Collider>)+128]");
					nint num6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ rdx_v8 (Il2CppClass<UnityEngine.MeshCollider>)+128]");
					if (num6 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v199 @ r8_v5 (Il2CppClass<UnityEngine.Collider>)+A8]");
						object obj4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v306 @ rax_v15+FFFFFFF8+v244 @ rax_v12*8]");
						if (0 == (nint)typeof(MeshCollider))
						{
							Mesh sharedMesh = ((MeshCollider)sceneCollider).sharedMesh;
							if (sharedMesh != null)
							{
								Transform frame2 = sceneCollider.transform;
								Mesh sharedMesh2 = ((MeshCollider)sceneCollider).sharedMesh;
								if ((object)sharedMesh2 != null)
								{
									Bounds bounds2 = sharedMesh2.bounds;
									Vector3 vector = default;
									bounds3 = TransformBounds(frame2, (Bounds)(&vector));
									goto IL_0298;
								}
								goto IL_02c0;
							}
						}
					}
					reference = ref *(Bounds*)null;
					_ = 0;
					return false;
				}
				bounds3 = sceneCollider.bounds;
				goto IL_0298;
			}
		}
		goto IL_02c0;
		IL_02c0:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0298:
		reference = ref *(Bounds*)bounds3.m_Center;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ rax_v7 (UnityEngine.Bounds)+10]");
		_ = 0;
		return true;
	}

	private unsafe static Bounds TransformBounds(Transform frame, Bounds local)
	{
		//IL_0018: Expected VT, but got I4
		//IL_0013: Expected native int or pointer, but got VT
		//IL_0197: Expected VT, but got Obj
		//IL_0075: Expected VT, but got Ref
		//IL_0087: Expected I, but got Obj
		//IL_0097: Expected Obj, but got I
		//IL_00a9: Expected VT, but got F4
		//IL_00a4: Expected native int or pointer, but got VT
		//IL_00e5: Expected VT, but got F4
		//IL_00e0: Expected native int or pointer, but got VT
		//IL_011d: Expected Obj, but got I4
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Expected Obj, but got Unknown
		//IL_032a: Expected Obj, but got I4
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected Obj, but got Unknown
		//IL_01bf: Expected Obj, but got I4
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Expected Obj, but got Unknown
		//IL_035b: Expected Obj, but got I4
		//IL_01d5: Expected VT, but got Ref
		//IL_020f: Expected Obj, but got I
		//IL_02a1: Expected Obj, but got I
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Expected Obj, but got Unknown
		//IL_0417: Expected VT, but got F4
		//IL_0412: Expected native int or pointer, but got VT
		//IL_046a: Expected VT, but got F4
		//IL_0465: Expected native int or pointer, but got VT
		Bounds bounds = default;
		((Bounds*)(nint)bounds)->m_Center = (Vector3)0;
		_ = 0;
		if ((object)frame != null)
		{
			object obj = default;
			Vector3 vector = frame.TransformPoint((Vector3)(&obj));
			nint num = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rcx_v2 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj2 = 0;
			((Bounds*)(nint)bounds)->m_Center = (Vector3)vector.x;
			Vector3 vector2 = default;
			float num2 = (float)vector2 * 0.5f;
			_ = vector.z;
			float num3 = (float)obj2 * 0.5f;
			((Bounds*)(nint)bounds)->m_Extents = (Vector3)num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rdx_v1+8]");
			float num4 = 0f * 0.5f;
			Vector3 vector3 = local.m_Extents;
			object obj3 = 0;
			Vector3 vector4 = default;
			float num5 = default;
			object obj11 = default;
			float num11 = default;
			object obj13 = default;
			bool flag4;
			do
			{
				object obj4 = obj3 & 1;
				bool flag = obj4 == null;
				object obj5 = !flag;
				if (obj5 != null)
				{
					object obj6 = obj3 & 2;
					bool flag2 = obj6 == null;
					object obj7 = !flag2;
					if (obj7 == null)
					{
						goto IL_01c8;
					}
				}
				object obj8 = obj3 & 4;
				bool flag3 = obj8 == null;
				object obj9 = !flag3;
				if (obj9 != null)
				{
					goto IL_01c8;
				}
				goto IL_0364;
				IL_0364:
				if (!(vector4.z > num5))
				{
					num5 = vector4.z;
				}
				float num6 = (float)bounds.m_Center + (float)bounds.m_Extents;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+10]");
				nint num7 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+4]");
				object obj10 = num7 + 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+14]");
				float num8 = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+8]");
				float num9 = num8 + 0f;
				if (!(num6 > vector4.x))
				{
					num6 = vector4.x;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
				{
					obj10 = obj11;
				}
				if (!(num9 > vector4.z))
				{
					num9 = vector4.z;
				}
				float num10 = num6 - num11;
				obj3++;
				object obj12 = obj10 - obj13;
				float num12 = num9 - num5;
				float num13 = num10 * 0.5f;
				float num14 = (float)obj12 * 0.5f;
				float num15 = num12 * 0.5f;
				((Bounds*)(nint)bounds)->m_Extents = (Vector3)num13;
				float num16 = num14 + (float)obj13;
				float num17 = num15 + num5;
				float num18 = num11 + (float)bounds.m_Extents;
				((Bounds*)(nint)bounds)->m_Center = (Vector3)num18;
				flag4 = (nint)obj3 < 8;
				vector3 = vector2;
				continue;
				IL_01c8:
				vector4 = frame.TransformPoint((Vector3)(&vector3));
				num11 = (float)bounds.m_Center - (float)bounds.m_Extents;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+4]");
				nint num19 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+10]");
				obj13 = num19 - 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+8]");
				float num20 = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Bounds)+14]");
				num5 = num20 - 0f;
				if (!(vector4.x > num11))
				{
					num11 = vector4.x;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13))
				{
					obj13 = obj11;
				}
				goto IL_0364;
			}
			while (flag4);
			return bounds;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Bounds)ex;
	}

	public FloorMap()
	{
		//IL_0052: Expected VT, but got I8
		//IL_0067: Expected VT, but got I4
		_ = 3231711232L;
		areaMax = (Vector2)1084227584;
		_ = 1103626240;
		cellSize = 0.1f;
		stepHeight = 0.06f;
		clearanceHeight = 1.15f;
		riderRadius = 0.4f;
		List<Collider> list = new List<Collider>();
		sceneColliders = list;
		riderDisc = new List<Vector2Int>();
		cardFootprints = new Dictionary<TicketPile, RectInt[]>();
		base._002Ector();
	}

	static FloorMap()
	{
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		//IL_002c: Expected Obj, but got I4
		nint num = (nint)typeof(FloorMap);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v24 @ rax_v2 (Il2CppClass<GameScripts.FloorMaps.FloorMap>)+98]");
		object obj = 0;
		obj = 0;
	}
}
