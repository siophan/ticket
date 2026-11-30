using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Endings.ThePress;

public class TicketFlood : MonoBehaviour, IInjectable
{
	private struct Card
	{
		public Vector2 Place;

		public float Lump;

		public Vector2 LumpSlope;

		public Quaternion Turn;

		public float Depth;

		public float DealtLevel;

		public int Look;
	}

	private const int LevelSearchSteps = 14;

	private const float LumpSlopeStep = 0.05f;

	private Vector2 floorSize = (Vector2)1086953882;

	private float ceilingHeight;

	private Transform heapMiddle;

	private float squareSize;

	private int cardsPerSquare;

	private float redealRise;

	private float cardDepth;

	private float cardTilt;

	private float lumpHeight;

	private float lumpWidth;

	private ThePressConfig config;

	private FloodCards cards;

	private TicketWading wading;

	private Card[] dealtCards;

	private Vector2[] squareMiddles;

	private float[] squareHeapDistances;

	private float[] squareLumps;

	private float squareArea;

	private Vector2 heapPoint;

	private Vector2 lumpSeed;

	private float farthestHeapDistance;

	private float elapsed;

	private float pouredVolume;

	private float slope;

	private float peak;

	private bool IsStarted__BackingField;

	private float FlowShare__BackingField;

	public bool IsStarted
	{
		get
		{
			return IsStarted__BackingField;
		}
		private set
		{
			IsStarted__BackingField = value;
		}
	}

	public float FlowShare
	{
		get
		{
			return FlowShare__BackingField;
		}
		private set
		{
			FlowShare__BackingField = value;
		}
	}

	public Transform HeapMiddle => heapMiddle;

	public FloodCards Cards
	{
		get
		{
			if ((bool)cards)
			{
				return cards;
			}
			return cards = GetComponent<FloodCards>();
		}
	}

	public TicketWading Wading
	{
		get
		{
			if ((bool)wading)
			{
				return wading;
			}
			return wading = GetComponent<TicketWading>();
		}
	}

	private float FloorArea
	{
		get
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+24]");
			return 0f * (float)floorSize;
		}
	}

	private void Construct(IConfigsProvider configsProvider)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		ThePressConfig thePressConfig = default;
		config = thePressConfig;
	}

	private void Update()
	{
		if (IsStarted__BackingField)
		{
			Pour();
			Spread();
			DrawSurface();
		}
	}

	public unsafe void StartFlood()
	{
		//IL_0063: Expected VT, but got Ref
		//IL_0076: Expected VT, but got F4
		//IL_00b5: Expected VT, but got F4
		//IL_00db: Expected Obj, but got I4
		//IL_010a: Expected F4, but got I4
		//IL_0113: Expected F4, but got I4
		//IL_01e6: Invalid comparison between F4 and I4
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected I4, but got Unknown
		//IL_0164: Expected Obj, but got F4
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		elapsed = 0f;
		peak = 0f;
		Transform transform = base.transform;
		Vector3 position = heapMiddle.position;
		object obj = default;
		Vector3 vector = transform.InverseTransformPoint((Vector3)(&obj));
		heapPoint = (Vector2)vector.x;
		_ = vector.z;
		float num = UnityEngine.Random.Range(0f, 1000f);
		float num2 = UnityEngine.Random.Range(0f, 1000f);
		lumpSeed = (Vector2)num;
		LayOutSquares();
		Vector2[] array = squareMiddles;
		object obj2 = array.Length * cardsPerSquare;
		Card[] array2 = new Card[obj2];
		dealtCards = array2;
		Card[] array3 = dealtCards;
		float num3 = 0f;
		for (float num4 = 0f; num4 < (float)array3.Length; num4 = num3)
		{
			object obj3 = dealtCards + 32;
			int square = (int)(num3 / cardsPerSquare);
			float num5 = num3 * 2f;
			float num6 = num3 + num5;
			object obj4 = num6 << 4;
			Deal(ref *(Card*)(obj4 + obj3), square, 0f);
			array3 = dealtCards;
			num3++;
		}
		IsStarted__BackingField = true;
		Pour();
		Spread();
	}

	public unsafe float GetLevelAt(Vector3 position)
	{
		//IL_0057: Expected VT, but got Ref
		//IL_0296: Invalid comparison between I4 and F4
		//IL_02a5: Expected F4, but got I4
		Transform transform = base.transform;
		Vector3 position2 = transform.position;
		if (IsStarted__BackingField)
		{
			Transform transform2 = base.transform;
			object obj = default;
			Vector3 vector = transform2.InverseTransformPoint((Vector3)(&obj));
			float num = (float)floorSize * 0.5f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+24]");
			float num2 = 0f * 0.5f;
			float num3 = num ^ -0f;
			if (!(num3 > vector.x))
			{
				bool flag = !(num > vector.x);
				num3 = num;
				if (!flag)
				{
					num3 = vector.x;
				}
			}
			float num4 = num2 ^ -0f;
			if (!(num4 > vector.z))
			{
				bool flag2 = !(num2 > vector.z);
				num4 = num2;
				if (!flag2)
				{
					num4 = vector.z;
				}
			}
			float num5 = num4 / lumpWidth;
			float num6 = num3 / lumpWidth;
			float num7 = num5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+A0]");
			float y = num7 + 0f;
			float x = num6 + (float)lumpSeed;
			float num8 = Mathf.PerlinNoise(x, y);
			float num9 = num8 - 0.5f;
			float num10 = num9 + num9;
			float num11 = num10 * lumpHeight;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B7A0");
			object obj2 = default;
			float num12 = (float)obj2 * slope;
			float num13 = peak - num12;
			float num14 = num13 + num11;
			bool flag3 = 0f > num14;
			float num15 = 0f;
			if (!flag3)
			{
				num15 = ceilingHeight;
				if (ceilingHeight > num14)
				{
					num15 = num14;
				}
			}
			return num15 + position2.y;
		}
		return position2.y;
	}

	private void Pour()
	{
		//IL_0041: Invalid comparison between F4 and I4
		//IL_0075: Invalid comparison between I4 and F4
		//IL_00e7: Invalid comparison between I4 and F4
		//IL_00f6: Expected F4, but got I4
		//IL_0095: Expected F4, but got I4
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected Obj, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected Obj, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected Obj, but got Unknown
		float deltaTime = Time.deltaTime;
		ThePressConfig thePressConfig = config;
		float num = (elapsed = deltaTime + elapsed);
		float lifetimePercentage;
		if (thePressConfig.FullFlowTime__BackingField > 0f)
		{
			float num2 = num / thePressConfig.FullFlowTime__BackingField;
			if (0f > num2)
			{
				lifetimePercentage = 0f;
			}
			else
			{
				bool flag = !(1f > num2);
				lifetimePercentage = 1f;
				if (!flag)
				{
					lifetimePercentage = num2;
				}
			}
		}
		else
		{
			lifetimePercentage = 1f;
		}
		float num3 = DOVirtual.EasedValue(0f, 1f, lifetimePercentage, thePressConfig.FlowEase__BackingField);
		ThePressConfig thePressConfig2 = config;
		bool flag2 = 0f > num3;
		float num4 = 0f;
		if (!flag2)
		{
			bool flag3 = !(1f > num3);
			num4 = 1f;
			if (!flag3)
			{
				num4 = num3;
			}
		}
		float num5 = 1f - thePressConfig2.StartFlowShare__BackingField;
		float num6 = num5 * num4;
		float num7 = (FlowShare__BackingField = num6 + thePressConfig2.StartFlowShare__BackingField);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+24]");
		object obj = 0 * floorSize;
		float num8 = num7 * thePressConfig2.LevelRiseSpeed__BackingField;
		Vector2 vector = floorSize;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+24]");
		object obj2 = vector * 0;
		float num9 = (float)obj * num8;
		object obj3 = obj2 * ceilingHeight;
		float num10 = (float)obj3 * 0.99f;
		float deltaTime2 = Time.deltaTime;
		float num11 = deltaTime2 * num9;
		float num12 = num11 + pouredVolume;
		if (num12 > num10)
		{
			num12 = num10;
		}
		pouredVolume = num12;
	}

	private void Spread()
	{
		//IL_001d: Invalid comparison between F4 and I4
		//IL_0053: Invalid comparison between I4 and F4
		//IL_00af: Invalid comparison between I4 and F4
		//IL_0073: Expected F4, but got I4
		//IL_0325: Expected Obj, but got I4
		//IL_0336: Expected F4, but got I4
		//IL_00cf: Expected F4, but got I4
		//IL_03e9: Expected Obj, but got I4
		//IL_03f2: Expected F4, but got I4
		//IL_03fb: Expected Obj, but got I4
		//IL_0111: Expected I, but got Obj
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Expected Obj, but got Unknown
		//IL_016b: Invalid comparison between I4 and F4
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Expected Obj, but got Unknown
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Expected Obj, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected Obj, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		ThePressConfig thePressConfig = config;
		if (!(thePressConfig.SpreadTime__BackingField > 0f))
		{
			goto IL_0098;
		}
		float num = elapsed / thePressConfig.SpreadTime__BackingField;
		if (0f > num)
		{
			num = 0f;
		}
		else if (num > 1f)
		{
			goto IL_0098;
		}
		goto IL_024b;
		IL_0098:
		num = 1f;
		goto IL_024b;
		IL_024b:
		float num2 = DOVirtual.EasedValue(0f, 1f, num, thePressConfig.SpreadEase__BackingField);
		ThePressConfig thePressConfig2 = config;
		float num3;
		if (0f > num2)
		{
			num3 = 0f;
		}
		else
		{
			bool flag = num2 > 1f;
			num3 = 1f;
			if (!flag)
			{
				num3 = num2;
			}
		}
		float num4 = thePressConfig2.SpreadSlope__BackingField - thePressConfig2.HeapSlope__BackingField;
		float num5 = num4 * num3;
		float num6 = num5 + thePressConfig2.HeapSlope__BackingField;
		float num7 = num6 * ((float)Math.PI / 180f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C1D90");
		Vector2[] array = squareMiddles;
		float num8 = num7 * farthestHeapDistance;
		float num9 = num8 + ceilingHeight;
		slope = num7;
		float num10 = num9 + lumpHeight;
		TicketFlood ticketFlood = this;
		object obj = 0;
		float num11 = num7;
		float num12 = 0f;
		do
		{
			float num13 = num10 + num12;
			float num14 = (peak = num13 * 0.5f);
			object obj2 = 32;
			float num15 = 0f;
			object obj3 = 0;
			while ((nint)obj3 < array.Length)
			{
				nint num16 = (nint)squareHeapDistances;
				ticketFlood = (TicketFlood)(object)squareLumps;
				float num17 = num7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r8_v5+v277 @ rdx_v4 (Il2CppMethodInfo)]");
				float num18 = num17 * 0f;
				float num19 = num14 - num18;
				float num20 = num19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r8_v5+v51 @ rcx_v4 (GameScripts.Endings.ThePress.TicketFlood)]");
				num11 = num20 + 0f;
				if (0f > num11)
				{
					obj3++;
					obj2 += 4;
					continue;
				}
				bool flag2 = num11 > ceilingHeight;
				float num21 = ceilingHeight;
				if (!flag2)
				{
					num21 = num11;
				}
				obj3++;
				num15 += num21;
				obj2 += 4;
			}
			float num22 = num15 * squareArea;
			if (!(pouredVolume > num22))
			{
				num10 = num14;
			}
			else
			{
				num12 = num14;
			}
			obj++;
		}
		while ((nint)obj < 14);
		float num23 = num10 + num12;
		float num24 = num23 * 0.5f;
		peak = num24;
	}

	private float GetVolumeHeld()
	{
		//IL_0032: Expected Obj, but got I4
		//IL_003b: Expected F4, but got I4
		//IL_0044: Expected Obj, but got I4
		//IL_004d: Expected Obj, but got I4
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected Obj, but got Unknown
		//IL_014c: Invalid comparison between I4 and F4
		Vector2[] array = squareMiddles;
		if (squareMiddles != null)
		{
			object obj = 0;
			float num = 0f;
			object obj2 = 32;
			object obj3 = 0;
			while (true)
			{
				if ((nint)obj < array.Length)
				{
					float[] array2 = squareHeapDistances;
					if (squareHeapDistances == null)
					{
						break;
					}
					if ((nint)obj3 < array2.Length)
					{
						float[] array3 = squareLumps;
						if (squareLumps == null)
						{
							break;
						}
						if ((nint)obj3 < array3.Length)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rcx_v5+v37 @ r9_v4 (System.Single[])]");
							float num2 = 0f * slope;
							float num3 = peak - num2;
							float num4 = num3;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rcx_v5+v72 @ rdx_v5 (System.Single[])]");
							float num5 = num4 + 0f;
							obj3++;
							obj2 += 4;
							if (0f > num5)
							{
								obj = obj3;
								continue;
							}
							num2 = ceilingHeight;
							if (num5 > ceilingHeight)
							{
								num += ceilingHeight;
								obj = obj3;
							}
							else
							{
								num = num5 + num;
								obj = obj3;
							}
							continue;
						}
					}
					throw new IndexOutOfRangeException();
				}
				return num * squareArea;
			}
		}
		throw new NullReferenceException();
	}

	private float GetLevel(Vector2 place, float lump)
	{
		//IL_0044: Invalid comparison between I4 and F4
		//IL_0053: Expected F4, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B7A0");
		object obj = default;
		float num = (float)obj * slope;
		float num2 = peak - num;
		float num3 = num2 + lump;
		bool flag = 0f > num3;
		float result = 0f;
		if (!flag)
		{
			result = ceilingHeight;
			if (ceilingHeight > num3)
			{
				result = num3;
			}
		}
		return result;
	}

	private float GetLump(Vector2 place)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = obj2 / lumpWidth;
		object obj3 = place / lumpWidth;
		float num = (float)obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+A0]");
		float y = num + 0f;
		float x = (float)obj3 + (float)lumpSeed;
		float num2 = Mathf.PerlinNoise(x, y);
		float num3 = num2 - 0.5f;
		float num4 = num3 + num3;
		return num4 * lumpHeight;
	}

	private Vector2 GetLumpSlope(Vector2 place)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0065: Expected I, but got Obj
		//IL_0075: Expected Obj, but got I
		//IL_0131: Expected I, but got Obj
		//IL_0141: Expected Obj, but got I
		object obj2 = default;
		object obj = obj2 / lumpWidth;
		object obj3 = place / lumpWidth;
		float num = (float)obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+A0]");
		float y = num + 0f;
		float x = (float)obj3 + (float)lumpSeed;
		float num2 = Mathf.PerlinNoise(x, y);
		nint num3 = (nint)typeof(Vector2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v21 @ rax_v1 (Il2CppClass<UnityEngine.Vector2>)+98]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rcx_v1+2C]");
		float num4 = 0f * 0.05f;
		float num5 = num4 + (float)obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rcx_v1+28]");
		float num6 = 0f * 0.05f;
		float num7 = num6 + (float)place;
		float num8 = num5 / lumpWidth;
		float num9 = num7 / lumpWidth;
		float num10 = num8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+A0]");
		float y2 = num10 + 0f;
		float x2 = num9 + (float)lumpSeed;
		float num11 = Mathf.PerlinNoise(x2, y2);
		nint num12 = (nint)typeof(Vector2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v2 (Il2CppClass<UnityEngine.Vector2>)+98]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rcx_v2+14]");
		float num13 = 0f * 0.05f;
		float num14 = num13 + (float)obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rcx_v2+10]");
		float num15 = 0f * 0.05f;
		float num16 = num15 + (float)place;
		float num17 = num14 / lumpWidth;
		float num18 = num16 / lumpWidth;
		float num19 = num17;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+A0]");
		float y3 = num19 + 0f;
		float x3 = num18 + (float)lumpSeed;
		float num20 = Mathf.PerlinNoise(x3, y3);
		Vector2 result = default;
		return result;
	}

	private void LayOutSquares()
	{
		//IL_0243: Expected Obj, but got I
		//IL_039b: Expected I, but got Obj
		//IL_028a: Invalid comparison between F8 and I4
		//IL_000e: Expected F8, but got I4
		//IL_0029: Invalid comparison between F8 and I4
		//IL_0051: Expected F8, but got I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		//IL_00c0: Invalid comparison between F8 and I4
		//IL_00dd: Expected F4, but got I4
		//IL_00e6: Expected F4, but got I4
		//IL_00ef: Expected F4, but got I4
		//IL_0379: Invalid comparison between F8 and I4
		//IL_011b: Expected I, but got F4
		//IL_0168: Expected VT, but got F8
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392674D]");
		float[] array = (float[])0;
		double a = (double)floorSize / (double)squareSize;
		nint num = (nint)typeof(Math);
		double num2 = Math.Ceiling(a);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+24]");
		double a2 = 0.0 / (double)squareSize;
		bool flag = !(num2 < 1.0);
		double num3 = num2;
		if (!flag)
		{
			num3 = 1.0;
		}
		double num4 = Math.Ceiling(a2);
		bool flag2 = !(num4 < 1.0);
		double num5 = num4;
		if (!flag2)
		{
			num5 = 1.0;
		}
		double num6 = num5 * num3;
		double num7 = (double)floorSize / num3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+24]");
		double num8 = 0.0 / num5;
		double num9 = num7 * num8;
		squareArea = (float)num9;
		Vector2[] array2 = new Vector2[num6];
		squareMiddles = array2;
		Vector2[] array3 = squareMiddles;
		float[] array4 = new float[array3.Length];
		squareHeapDistances = array4;
		Vector2[] array5 = squareMiddles;
		float[] array6 = new float[array5.Length];
		float[] array7 = (float[])(this + 136);
		squareLumps = array6;
		farthestHeapDistance = 0f;
		if (num5 == 0.0)
		{
			return;
		}
		float num10 = 0f;
		float num11 = 0f;
		float num12 = 0f;
		double num23 = default;
		bool flag4;
		do
		{
			if (num3 != 0.0)
			{
				float num13 = num11 + 0.5f;
				float num14 = num13 * (float)num8;
				nint num15 = (nint)num10;
				bool flag3;
				do
				{
					float num16 = num12 + (float)num15;
					Vector2[] array8 = squareMiddles;
					float num17 = (float)floorSize * 0.5f;
					float num18 = num16 + 0.5f;
					float num19 = num18 * (float)num7;
					float num20 = num19 - num17;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+24]");
					float num21 = 0f * 0.5f;
					float num22 = num14 - num21;
					float[] array9 = squareHeapDistances;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B7A0");
					array9[num15] = (float)num23;
					array = squareLumps;
					float lump = GetLump((Vector2)num23);
					array[num15] = lump;
					array7 = squareHeapDistances;
					num9 = farthestHeapDistance;
					if (!(farthestHeapDistance > array7[num15]))
					{
						num9 = array7[num15];
					}
					num = num15 + 1;
					farthestHeapDistance = (float)num9;
					float num24 = num12 + (float)num;
					flag3 = (double)num24 < num3;
					num15 = num;
				}
				while (flag3);
			}
			num11++;
			double num25 = (double)num10 + num3;
			double num26 = (double)num12 - num3;
			flag4 = (double)num11 < num5;
			num10 = (float)num25;
			num12 = (float)num26;
		}
		while (flag4);
	}

	private unsafe void DealCards()
	{
		//IL_0016: Expected Obj, but got I4
		//IL_0045: Expected Obj, but got I4
		//IL_004e: Expected Obj, but got I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected I4, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		Vector2[] array = squareMiddles;
		object obj = cardsPerSquare * array.Length;
		Card[] array2 = new Card[obj];
		dealtCards = array2;
		Card[] array3 = dealtCards;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj3 < array3.Length)
		{
			object obj4 = dealtCards + 32;
			int square = obj2 / cardsPerSquare;
			object obj5 = obj2 * 2;
			object obj6 = obj2 + obj5;
			object obj7 = obj6 << 4;
			Deal(ref *(Card*)(obj7 + obj4), square, 0f);
			array3 = dealtCards;
			obj2++;
			obj3 = obj2;
		}
	}

	private unsafe void Deal(ref Card card, int square, float level)
	{
		//IL_000b: Invalid comparison between I4 and F4
		//IL_0032: Expected F4, but got I4
		//IL_042b: Expected Ref, but got F4
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Expected Obj, but got Unknown
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Expected Obj, but got Unknown
		//IL_0532: Expected I, but got Obj
		//IL_0552: Expected Obj, but got I
		//IL_019b: Expected I, but got Obj
		//IL_01bb: Expected Obj, but got I
		float num;
		if (!(0f > squareArea))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm10,xmm1\"");
			num = 0f;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
			num = squareArea;
		}
		Vector2[] array = squareMiddles;
		float num2 = UnityEngine.Random.Range(-0.5f, 0.5f);
		float num3 = UnityEngine.Random.Range(-0.5f, 0.5f);
		float num4 = num2 * num;
		float num5 = (float)floorSize * 0.5f;
		float num6 = num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rcx_v1 (UnityEngine.Vector2[])+20+square @ r8 (System.Int32)*8]");
		float num7 = num6 + 0f;
		float num8 = num3 * num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+24]");
		float num9 = 0f * 0.5f;
		float num10 = num5 ^ -0f;
		float num11 = num8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rcx_v1 (UnityEngine.Vector2[])+24+square @ r8 (System.Int32)*8]");
		float num12 = num11 + 0f;
		if (!(num10 > num7))
		{
			num10 = ((!(num7 > num5)) ? num7 : num5);
		}
		float num13 = num9 ^ -0f;
		if (!(num13 > num12))
		{
			num13 = ((!(num12 > num9)) ? num12 : num9);
		}
		ref Card reference = ref *(Card*)num10;
		float num14 = num10 / lumpWidth;
		float num15 = num13 / lumpWidth;
		float x = num14 + (float)lumpSeed;
		float num16 = num15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+A0]");
		float y = num16 + 0f;
		float num17 = Mathf.PerlinNoise(x, y);
		float num18 = num17 - 0.5f;
		float num19 = num18 + num18;
		float num20 = num19 * lumpHeight;
		object obj = card / lumpWidth;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [card @ rdx (Card&)+4]");
		object obj2 = 0 / lumpWidth;
		float x2 = (float)obj + (float)lumpSeed;
		float num21 = (float)obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+A0]");
		float y2 = num21 + 0f;
		float num22 = Mathf.PerlinNoise(x2, y2);
		nint num23 = (nint)typeof(Vector2);
		float num24 = num22 - 0.5f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v417 @ rax_v6 (Il2CppClass<UnityEngine.Vector2>)+98]");
		object obj3 = 0;
		float num25 = num24 + num24;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v422 @ rcx_v4+2C]");
		float num26 = 0f * 0.05f;
		float num27 = num25 * lumpHeight;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v422 @ rcx_v4+28]");
		float num28 = 0f * 0.05f;
		float num29 = num26;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [card @ rdx (Card&)+4]");
		float num30 = num29 + 0f;
		float num31 = num28 + (float)card;
		float num32 = num30 / lumpWidth;
		float num33 = num31 / lumpWidth;
		float num34 = num32;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+A0]");
		float y3 = num34 + 0f;
		float x3 = num33 + (float)lumpSeed;
		float num35 = Mathf.PerlinNoise(x3, y3);
		nint num36 = (nint)typeof(Vector2);
		float num37 = num35 - 0.5f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ rax_v7 (Il2CppClass<UnityEngine.Vector2>)+98]");
		object obj4 = 0;
		float num38 = num37 + num37;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v440 @ rcx_v5+14]");
		float num39 = 0f * 0.05f;
		float num40 = num38 * lumpHeight;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v440 @ rcx_v5+10]");
		float num41 = 0f * 0.05f;
		float num42 = num39;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [card @ rdx (Card&)+4]");
		float num43 = num42 + 0f;
		float num44 = num40 - num27;
		float num45 = num41 + (float)card;
		float num46 = num43 / lumpWidth;
		float num47 = num45 / lumpWidth;
		float num48 = num46;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+A0]");
		float y4 = num48 + 0f;
		float x4 = num47 + (float)lumpSeed;
		float num49 = Mathf.PerlinNoise(x4, y4);
		float num50 = num49 - 0.5f;
		float num51 = num44 / 0.05f;
		float num52 = num50 + num50;
		float num53 = num52 * lumpHeight;
		float num54 = num53 - num27;
		float num55 = num54 / 0.05f;
		float num56 = UnityEngine.Random.Range(0f, 360f);
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
		float minInclusive = cardTilt ^ -0f;
		float num57 = UnityEngine.Random.Range(minInclusive, cardTilt);
		float minInclusive2 = cardTilt ^ -0f;
		float num58 = UnityEngine.Random.Range(minInclusive2, cardTilt);
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(ref euler);
		float num59 = UnityEngine.Random.Range(0f, cardDepth);
		FloodCards floodCards = Cards;
		Material[] looks = floodCards.looks;
		int num60 = UnityEngine.Random.Range(0, looks.Length);
	}

	private unsafe void DrawSurface()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_00a6: Expected Obj, but got I4
		//IL_00af: Expected Obj, but got I4
		//IL_00b8: Expected Obj, but got I4
		//IL_0127: Invalid comparison between I4 and F4
		//IL_0376: Invalid comparison between I4 and F4
		//IL_0147: Expected F4, but got I4
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Expected Obj, but got Unknown
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Expected Obj, but got Unknown
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Expected Ref, but got Unknown
		//IL_03da: Invalid comparison between I4 and F4
		//IL_03fd: Expected Obj, but got I
		//IL_040b: Expected I, but got Obj
		//IL_041b: Expected Obj, but got I
		//IL_043b: Expected I, but got Obj
		//IL_044b: Expected Obj, but got I
		//IL_0458: Expected Obj, but got VT
		//IL_0465: Expected Obj, but got VT
		//IL_0486: Expected Obj, but got VT
		//IL_0493: Expected Obj, but got VT
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Expected Obj, but got Unknown
		//IL_04ed: Expected Obj, but got VT
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected I4, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected Ref, but got Unknown
		//IL_01fe: Expected F4, but got I
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Expected VT, but got Unknown
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected VT, but got Unknown
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected VT, but got Unknown
		//IL_0301: Expected VT, but got I
		//IL_030e: Expected VT, but got F4
		//IL_032e: Expected VT, but got I
		object obj2 = default;
		object obj = obj2 - 360;
		Transform transform = base.transform;
		Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
		_ = localToWorldMatrix.m00;
		_ = localToWorldMatrix.m01;
		_ = localToWorldMatrix.m02;
		Card[] array = dealtCards;
		_ = localToWorldMatrix.m03;
		object obj3 = 0;
		object obj4 = 0;
		object obj5 = 0;
		Vector2 vector = default;
		Vector3 fromDirection = default;
		Vector3 toDirection = default;
		Vector3 pos = default;
		Quaternion q = default;
		Vector3 s = default;
		while ((nint)obj5 < array.Length)
		{
			Card[] array2 = dealtCards;
			object obj6 = obj3 + (object)dealtCards;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B7A0");
			float num = (float)vector * slope;
			float num2 = peak - num;
			float num3 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ rsi_v4+28+v198 @ rdi_v5 (Card[])]");
			float num4 = num3 + 0f;
			float num5;
			if (0f > num4)
			{
				num5 = 0f;
			}
			else
			{
				num5 = ceilingHeight;
				if (!(num4 > ceilingHeight))
				{
					num5 = num4;
				}
			}
			if (0f < num5)
			{
				float num6 = num5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ r14_v5+48]");
				float num7 = num6 - 0f;
				if (num7 > redealRise)
				{
					int square = obj4 / cardsPerSquare;
					Deal(ref *(Card*)(obj6 + 32), square, num5);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ r14_v5+28]");
					float level = GetLevel(vector, 0f);
					num5 = level;
				}
				Vector3 surfaceUp = GetSurfaceUp(ref *(Card*)(obj6 + 32), num5);
				float num8 = num5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ r14_v5+44]");
				float num9 = num8 - 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ rsi_v4+20+v198 @ rdi_v5 (Card[])]");
				_ = 0;
				if (0f > num9)
				{
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ r14_v5+24]");
				object obj7 = 0;
				nint num10 = (nint)typeof(Vector3);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v644 @ rax_v16 (Il2CppClass<UnityEngine.Vector3>)+98]");
				object obj8 = 0;
				Quaternion quaternion = Quaternion.Internal_FromToRotation(ref fromDirection, ref toDirection);
				nint num11 = (nint)typeof(Vector3);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v650 @ rax_v20 (Il2CppClass<UnityEngine.Vector3>)+98]");
				object obj9 = 0;
				object obj10 = vector * vector;
				object obj11 = vector * vector;
				float num12 = (float)vector * quaternion.x;
				object obj12 = vector * vector;
				object obj13 = vector * vector;
				object obj14 = obj10 + obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ r14_v5+34]");
				object obj15 = vector * 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ r14_v5+34]");
				float num13 = 0f * quaternion.x;
				float num14 = (float)obj14 + num12;
				object obj16 = vector * vector;
				float num15 = (float)obj11 - num13;
				float num16 = num14 - (float)obj15;
				float num17 = num15 - (float)obj16;
				float num18 = num17 - (float)obj13;
				Matrix4x4 matrix4x = Matrix4x4.Internal_TRS(ref pos, ref q, ref s);
				FloodCards floodCards = Cards;
				Matrix4x4 matrix4x2 = (Matrix4x4)(obj + 16);
				Matrix4x4 matrix4x3 = (Matrix4x4)(obj - 128);
				_ = matrix4x.m00;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1-40]");
				_ = 0;
				_ = matrix4x.m01;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1-30]");
				_ = 0;
				_ = matrix4x.m02;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1-20]");
				_ = 0;
				_ = matrix4x.m03;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1-10]");
				_ = 0;
				Matrix4x4 matrix4x4 = matrix4x3 * matrix4x2;
				Matrix4x4 cardPose = (Matrix4x4)(obj - 128);
				_ = matrix4x4.m00;
				_ = matrix4x4.m01;
				_ = matrix4x4.m02;
				_ = matrix4x4.m03;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ r14_v5+4C]");
				floodCards.AddCard(cardPose, 0);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v645 @ rax_v17+18]");
				fromDirection = (Vector3)0;
				toDirection = (Vector3)surfaceUp.x;
				pos = vector;
				q = (Quaternion)vector;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v668 @ rax_v21+C]");
				s = (Vector3)0;
			}
			array = dealtCards;
			obj4++;
			obj3 += 48;
			obj5 = obj4;
		}
	}

	private unsafe Vector3 GetSurfaceUp([In] ref Card card, float level)
	{
		//IL_0196: Expected I, but got Obj
		//IL_01a6: Expected Obj, but got I
		//IL_01bb: Expected F4, but got I
		//IL_01b6: Expected native int or pointer, but got VT
		//IL_01d0: Expected F4, but got I
		//IL_01cb: Expected native int or pointer, but got VT
		//IL_0035: Expected Obj, but got VT
		//IL_0052: Expected Obj, but got I
		//IL_01e3: Expected I, but got Obj
		//IL_00bb: Invalid comparison between I4 and F4
		//IL_0104: Expected I, but got Obj
		//IL_0114: Expected Obj, but got I
		//IL_0124: Expected F4, but got I
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected Obj, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		//IL_015b: Expected I, but got Obj
		//IL_016b: Expected Obj, but got I
		//IL_0173: Expected F4, but got Obj
		//IL_0183: Expected F4, but got I
		//IL_026f: Expected native int or pointer, but got VT
		//IL_027c: Expected native int or pointer, but got VT
		Vector3 vector = default;
		if (level < ceilingHeight)
		{
			object obj = card - heapPoint;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [card @ r8 (Card&)+4]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Endings.ThePress.TicketFlood)+98]");
			object obj2 = num - 0;
			nint num2 = (nint)typeof(Math);
			object obj3 = obj2 * obj2;
			object obj4 = obj * obj;
			double d = (double)obj3 + (double)obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm8\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rcx_v3 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm8\"");
			}
			else
			{
				double num3 = Math.Sqrt(d);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm1,xmm0\"");
			float num4;
			if (0f > 0.001f)
			{
				object obj5 = obj2 / 0;
				num4 = (float)obj5 * slope;
			}
			else
			{
				nint num5 = (nint)typeof(Vector2);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ rax_v14 (Il2CppClass<UnityEngine.Vector2>)+98]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ rcx_v8+4]");
				num4 = 0f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [card @ r8 (Card&)+10]");
			float num6 = 0f - num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
			object obj7 = num6 ^ 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
			float num7 = default;
			float x;
			float z;
			if (num7 > 1E-05f)
			{
				float num8 = (float)obj7 / num7;
				x = num7;
				z = num8;
			}
			else
			{
				nint num9 = (nint)typeof(Vector3);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ rax_v11 (Il2CppClass<UnityEngine.Vector3>)+98]");
				object obj8 = 0;
				x = (float)obj8;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v223 @ rcx_v7+8]");
				z = 0f;
			}
			((Vector3*)(nint)vector)->x = x;
			((Vector3*)(nint)vector)->z = z;
		}
		else
		{
			nint num10 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rax_v3 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v4+18]");
			((Vector3*)(nint)vector)->x = 0f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v4+20]");
			((Vector3*)(nint)vector)->z = 0f;
		}
		return vector;
	}

	private Vector2 ClampToFloor(Vector2 place)
	{
		//IL_0038: Expected Obj, but got F4
		//IL_0040: Invalid comparison between Obj and VT
		//IL_0096: Expected Obj, but got F4
		//IL_005c: Invalid comparison between F4 and VT
		//IL_0076: Invalid comparison between F4 and Obj
		float num = (float)floorSize * 0.5f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.TicketFlood)+24]");
		float num2 = 0f * 0.5f;
		object obj = num ^ -0f;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) <= System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref place) && System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num) > System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref place))
		{
			goto IL_006e;
		}
		goto IL_0088;
		IL_00b2:
		Vector2 result = default;
		return result;
		IL_006e:
		object obj2 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
		{
			goto IL_0088;
		}
		goto IL_00b2;
		IL_0088:
		object obj3 = num2 ^ -0f;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
		{
			goto IL_006e;
		}
		goto IL_00b2;
	}

	private static Vector2 Flatten(Vector3 point)
	{
		Vector2 result = default;
		return result;
	}

	public TicketFlood()
	{
		//IL_000b: Expected VT, but got I4
		_ = 1091829760;
		ceilingHeight = 4.15f;
		squareSize = 0.2f;
		cardsPerSquare = 2;
		redealRise = 0.03f;
		cardDepth = 0.05f;
		cardTilt = 15f;
		lumpHeight = 0.05f;
		lumpWidth = 0.8f;
		base._002Ector();
	}
}
