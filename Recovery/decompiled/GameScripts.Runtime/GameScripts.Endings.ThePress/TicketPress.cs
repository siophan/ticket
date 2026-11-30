using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Endings.ThePress;

public class TicketPress : MonoBehaviour
{
	private struct Flight
	{
		public Vector3 From;

		public Vector3 Velocity;

		public Quaternion Start;

		public Vector3 TumbleAxis;

		public float TumbleSpeed;

		public float Age;

		public int Look;
	}

	private const float LongestFlight = 4f;

	private const float ShortestFlight = 0.1f;

	private const float FlatFlight = 0.15f;

	private Transform mouth;

	private float mouthWidth = 0.45f;

	private float shortestReach = 0.5f;

	private float throwRate = 40f;

	private Vector2 flightTime = (Vector2)1056964608;

	private float landingSpread;

	private float tumbleSpeed;

	private int mostInAir;

	private Flight[] flights;

	private int inAir;

	private float due;

	private TicketFlood flood;

	private bool IsStarted__BackingField;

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

	private unsafe void Update()
	{
		//IL_0060: Expected VT, but got Ref
		if (!IsStarted__BackingField)
		{
			return;
		}
		Vector3 position = mouth.position;
		object obj = default;
		float levelAt = flood.GetLevelAt((Vector3)(&obj));
		if (levelAt < mouth.position.y)
		{
			TicketFlood ticketFlood = flood;
			float deltaTime = Time.deltaTime;
			float num = ticketFlood.FlowShare__BackingField * throwRate;
			float num2 = deltaTime * num;
			if (!((due = num2 + due) < 1f))
			{
				do
				{
					Flight[] array = flights;
					if (inAir >= array.Length)
					{
						break;
					}
					Flight[] array2 = flights;
					int num3 = inAir + 1;
					inAir = num3;
					Flight flight = Launch();
					int num4 = inAir << 6;
					_ = flight.From;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ rax_v18 (GameScripts.Endings.ThePress.TicketPress+Flight)+10]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ rax_v18 (GameScripts.Endings.ThePress.TicketPress+Flight)+20]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ rax_v18 (GameScripts.Endings.ThePress.TicketPress+Flight)+30]");
					_ = 0;
				}
				while (!(--due < 1f));
			}
			float num5 = due;
			if (!(1f > due))
			{
				num5 = 1f;
			}
			due = num5;
		}
		FlyTickets();
	}

	public void StandSilent()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
	}

	public void StartPress(TicketFlood flood)
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		this.flood = flood;
		if (flights == null)
		{
			Flight[] array = new Flight[mostInAir];
			flights = array;
		}
		IsStarted__BackingField = true;
		inAir = 0;
	}

	public void StopPress()
	{
		IsStarted__BackingField = false;
		inAir = 0;
	}

	private unsafe void ThrowTickets()
	{
		//IL_0041: Expected VT, but got Ref
		Vector3 position = mouth.position;
		object obj = default;
		float levelAt = flood.GetLevelAt((Vector3)(&obj));
		if (!(levelAt < mouth.position.y))
		{
			return;
		}
		TicketFlood ticketFlood = flood;
		float deltaTime = Time.deltaTime;
		float num = ticketFlood.FlowShare__BackingField * throwRate;
		float num2 = deltaTime * num;
		if (!((due = num2 + due) < 1f))
		{
			do
			{
				Flight[] array = flights;
				if (inAir >= array.Length)
				{
					break;
				}
				Flight[] array2 = flights;
				int num3 = inAir + 1;
				inAir = num3;
				Flight flight = Launch();
				int num4 = inAir << 6;
				_ = flight.From;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v167 @ rax_v15 (GameScripts.Endings.ThePress.TicketPress+Flight)+10]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v167 @ rax_v15 (GameScripts.Endings.ThePress.TicketPress+Flight)+20]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v167 @ rax_v15 (GameScripts.Endings.ThePress.TicketPress+Flight)+30]");
				_ = 0;
			}
			while (!(--due < 1f));
		}
		float num5 = due;
		if (!(1f > due))
		{
			num5 = 1f;
		}
		due = num5;
	}

	private unsafe Flight Launch()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0435: Expected VT, but got I4
		//IL_0430: Expected native int or pointer, but got VT
		//IL_0427: Expected VT, but got Obj
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_0144: Expected VT, but got Ref
		//IL_0152: Expected VT, but got Ref
		//IL_01cd: Expected VT, but got Ref
		//IL_020b: Expected F4, but got I
		//IL_020b: Expected F4, but got VT
		//IL_0222: Expected VT, but got I4
		//IL_021d: Expected native int or pointer, but got VT
		//IL_0243: Expected native int or pointer, but got VT
		//IL_0251: Expected native int or pointer, but got VT
		//IL_025e: Expected native int or pointer, but got VT
		//IL_02d4: Expected native int or pointer, but got VT
		//IL_031e: Expected VT, but got F4
		//IL_0319: Expected native int or pointer, but got VT
		//IL_033e: Expected VT, but got F4
		//IL_0339: Expected native int or pointer, but got VT
		//IL_0374: Expected native int or pointer, but got VT
		//IL_040f: Expected native int or pointer, but got VT
		object obj2 = default;
		object obj = (object)(&obj2);
		Flight flight = default;
		((Flight*)(nint)flight)->From = (Vector3)0;
		_ = 0;
		_ = 0;
		_ = 0;
		if ((object)mouth != null)
		{
			Vector3 position = mouth.position;
			_ = position.x;
			if ((object)mouth != null)
			{
				Vector3 right = mouth.right;
				float num = UnityEngine.Random.Range(-0.5f, 0.5f);
				float num2 = num * mouthWidth;
				float num3 = right.z * num2;
				float num4 = num3 + position.z;
				_ = right.x;
				Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
				TicketFlood ticketFlood = flood;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1+6B]");
				object obj3 = 0 * landingSpread;
				if ((object)flood != null && (object)ticketFlood.heapMiddle != null)
				{
					Vector3 position2 = ticketFlood.heapMiddle.position;
					Vector3 vector = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 89));
					Vector3 landing = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 73));
					float num5 = position2.z + (float)obj3;
					_ = position2.x;
					Vector3 vector2 = KeepOutInFront(landing, vector);
					_ = vector2.x;
					if ((object)flood != null)
					{
						Vector3 position3 = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 73));
						_ = vector2.x;
						_ = vector2.z;
						float levelAt = flood.GetLevelAt(position3);
						Vector2 vector3 = flightTime;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Endings.ThePress.TicketPress)+38]");
						float num6 = UnityEngine.Random.Range((float)vector3, 0f);
						((Flight*)(nint)flight)->Velocity = (Vector3)0;
						_ = 0;
						_ = 0;
						_ = 0;
						_ = 0;
						((Flight*)(nint)flight)->TumbleSpeed = 0f;
						((Flight*)(nint)flight)->Look = 0;
						Vector3 vector4 = default;
						((Flight*)(nint)flight)->From = vector4;
						float num7 = vector2.z - num4;
						float num8 = num7 / num6;
						Vector3 gravity = Physics.gravity;
						float num9 = num6 * 0.5f;
						float num10 = gravity.z * num9;
						float num11 = num8 - num10;
						((Flight*)(nint)flight)->Velocity = vector4;
						if ((object)mouth != null)
						{
							((Flight*)(nint)flight)->Start = (Quaternion)mouth.rotation.x;
							Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
							((Flight*)(nint)flight)->TumbleAxis = (Vector3)onUnitSphere.x;
							_ = onUnitSphere.z;
							float num12 = UnityEngine.Random.Range(0.3f, 1f);
							float num13 = num12 * tumbleSpeed;
							((Flight*)(nint)flight)->TumbleSpeed = num13;
							if ((object)flood != null)
							{
								FloodCards cards = flood.Cards;
								if ((object)cards != null)
								{
									Material[] looks = cards.looks;
									if (cards.looks != null)
									{
										int look = UnityEngine.Random.Range(0, looks.Length);
										((Flight*)(nint)flight)->Look = look;
										return flight;
									}
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Flight)ex;
	}

	private unsafe Vector3 KeepOutInFront(Vector3 landing, Vector3 from)
	{
		//IL_0301: Expected VT, but got Obj
		//IL_0064: Expected I, but got Obj
		//IL_0074: Expected Obj, but got I
		//IL_0082: Expected I, but got Obj
		//IL_0092: Expected Obj, but got I
		//IL_00af: Expected Obj, but got I
		//IL_00f4: Expected F4, but got Obj
		//IL_010b: Invalid comparison between Obj and F4
		//IL_023b: Expected I, but got Obj
		//IL_024b: Expected Obj, but got I
		//IL_025b: Expected F4, but got I
		//IL_0263: Expected F4, but got Obj
		//IL_02d7: Expected native int or pointer, but got VT
		//IL_02e9: Expected native int or pointer, but got VT
		//IL_02b3: Expected native int or pointer, but got VT
		//IL_02c0: Expected native int or pointer, but got VT
		if ((object)mouth != null)
		{
			Vector3 forward = mouth.forward;
			nint num = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ r9_v1 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj = 0;
			nint num2 = (nint)typeof(Mathf);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v4 (Il2CppClass<UnityEngine.Mathf>)+98]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r8_v2+18]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r8_v2+18]");
			object obj3 = num3 * 0;
			float num5 = default;
			float num4 = num5 * num5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r8_v2+20]");
			float num6 = 0f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r8_v2+20]");
			float num7 = num6 * 0f;
			float num8 = num4 + (float)obj3;
			float num9 = (float)obj2;
			float num10 = num8 + num7;
			object obj4 = default;
			float num21;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num10))
			{
				float num11 = num5 * (float)obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r8_v2+18]");
				float num12 = 0f * forward.x;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r8_v2+20]");
				float num13 = 0f * forward.z;
				float num14 = num11 + num12;
				float num15 = num14 + num13;
				float num16 = num15 / num10;
				num7 = num16 * num5;
				float num17 = num16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r8_v2+20]");
				float num18 = num17 * 0f;
				float num19 = forward.z - num18;
				float num20 = num5;
				num9 = num5;
				num21 = num19;
			}
			else
			{
				float num20 = forward.x;
				num21 = forward.z;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
			float num23;
			float num24;
			if (num9 > 1E-05f)
			{
				float num22 = num21 / num9;
				num23 = num5;
				num24 = num22;
			}
			else
			{
				nint num25 = (nint)typeof(Vector3);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ rax_v10 (Il2CppClass<UnityEngine.Vector3>)+98]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ rcx_v5+8]");
				num24 = 0f;
				num23 = (float)obj5;
			}
			float num26 = landing.x - from.x;
			float num27 = landing.z - from.z;
			float num28 = num5 - num5;
			float num29 = num26 * num23;
			float num30 = num27 * num24;
			float num31 = num28 * (float)obj4;
			float num32 = num31 + num29;
			float num33 = num32 + num30;
			Vector3 vector = default;
			if (shortestReach > num33)
			{
				float num34 = shortestReach - num33;
				float num35 = num34 + num34;
				float num36 = num24 * num35;
				float z = num36 + landing.z;
				((Vector3*)(nint)vector)->x = num5;
				((Vector3*)(nint)vector)->z = z;
			}
			else
			{
				((Vector3*)(nint)vector)->x = landing.x;
				((Vector3*)(nint)vector)->z = landing.z;
			}
			return vector;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	private unsafe void FlyTickets()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0338: Expected Obj, but got I4
		//IL_003b: Expected Obj, but got I4
		//IL_03d1: Invalid comparison between I and F4
		//IL_013f: Invalid comparison between I and F4
		//IL_00f3: Expected VT, but got Ref
		//IL_00df: Expected Obj, but got I4
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected Obj, but got Unknown
		//IL_017c: Invalid comparison between I4 and F4
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Expected Obj, but got Unknown
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Expected Obj, but got Unknown
		//IL_0459: Expected Obj, but got I4
		//IL_01be: Expected I, but got Obj
		//IL_01e6: Expected Obj, but got I
		//IL_019c: Expected F4, but got I4
		//IL_0223: Expected VT, but got Ref
		//IL_0274: Expected VT, but got I
		//IL_0284: Expected VT, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929122]");
		bool flag = (nint)0 < (nint)0;
		object obj3 = inAir - 1;
		if (flag)
		{
			return;
		}
		object obj4 = obj3 << 6;
		object obj5 = 0;
		object obj6 = default;
		object obj7 = default;
		float num16 = default;
		Vector3 axis = default;
		Quaternion q = default;
		Vector3 s = default;
		object obj10;
		do
		{
			Flight[] array = flights;
			float deltaTime = Time.deltaTime;
			float num = deltaTime;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rdi_v4+58+v232 @ rsi_v3 (Flight[])]");
			float num2 = num + 0f;
			float num3 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rdi_v4+34+v232 @ rsi_v3 (Flight[])]");
			float num4 = num3 * 0f;
			float num5 = num2 * (float)obj6;
			float num6 = num5 + (float)obj6;
			float num7 = num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rdi_v4+28+v232 @ rsi_v3 (Flight[])]");
			float num8 = num7 + 0f;
			if (obj5 == null)
			{
				obj5 = 1;
			}
			Vector3 gravity = Physics.gravity;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rdi_v4+58+v232 @ rsi_v3 (Flight[])]");
			float num9 = 0f * 0.5f;
			float num10 = num9;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rdi_v4+58+v232 @ rsi_v3 (Flight[])]");
			float num11 = num10 * 0f;
			float num12 = (float)obj6 * num11;
			float num13 = gravity.z * num11;
			float num14 = num12 + num6;
			float num15 = num13 + num8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rdi_v4+58+v232 @ rsi_v3 (Flight[])]");
			float num17;
			if (0f > 0.1f)
			{
				float levelAt = flood.GetLevelAt((Vector3)(&obj7));
				bool flag2 = levelAt < num14;
				bool flag3 = !flag2;
				num16 = num15;
				num17 = num15;
				if (flag3)
				{
					goto IL_0293;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rdi_v4+58+v232 @ rsi_v3 (Flight[])]");
			bool flag4 = 0f > 4f;
			num17 = num16;
			if (flag4)
			{
				goto IL_0293;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rdi_v4+58+v232 @ rsi_v3 (Flight[])]");
			float num18 = 0f - 0.15f;
			if (0f > num18)
			{
				num18 = 0f;
			}
			float num19 = num18;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rdi_v4+54+v232 @ rsi_v3 (Flight[])]");
			float angle = num19 * 0f;
			Quaternion quaternion = Quaternion.Internal_AngleAxis(angle, ref axis);
			FloodCards cards = flood.Cards;
			nint num20 = (nint)typeof(Vector3);
			ref Vector3 pos = ref System.Runtime.CompilerServices.Unsafe.As<object, Vector3>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 128));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v894 @ rcx_v14 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj8 = 0;
			Matrix4x4 matrix4x = Matrix4x4.Internal_TRS(ref pos, ref q, ref s);
			bool flag5 = (nint)cards < 0;
			Matrix4x4 cardPose = (Matrix4x4)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 96));
			_ = matrix4x.m00;
			_ = matrix4x.m01;
			_ = matrix4x.m02;
			_ = matrix4x.m03;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rdi_v4+5C+v232 @ rsi_v3 (Flight[])]");
			cards.AddCard(cardPose, 0);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rdi_v4+48+v232 @ rsi_v3 (Flight[])]");
			axis = (Vector3)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v897 @ rcx_v15+C]");
			s = (Vector3)0;
			num17 = num16;
			goto IL_0432;
			IL_0293:
			Flight[] array2 = flights;
			int num21 = inAir - 1;
			inAir = num21;
			int num22 = inAir << 6;
			object obj9 = obj3 - array2.Length;
			flag5 = (nint)obj9 < 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v600 @ rax_v15 (System.Int32)+FFFFFFE0+v471 @ rdx_v8 (Flight[])]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v600 @ rax_v15 (System.Int32)+FFFFFFF0+v471 @ rdx_v8 (Flight[])]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v600 @ rax_v15 (System.Int32)+v471 @ rdx_v8 (Flight[])]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v600 @ rax_v15 (System.Int32)+10+v471 @ rdx_v8 (Flight[])]");
			_ = 0;
			goto IL_0432;
			IL_0432:
			obj4 -= 64;
			obj3--;
			obj10 = !flag5;
			num16 = num17;
		}
		while (obj10 != null);
	}

	public TicketPress()
	{
		//IL_002c: Expected VT, but got I4
		_ = 1065353216;
		landingSpread = 1.4f;
		tumbleSpeed = 720f;
		mostInAir = 120;
		base._002Ector();
	}
}
