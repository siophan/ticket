using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class RandomExtensions
{
	public unsafe static List<Vector3> GenerateNonOverlappingPoints(int minPointsCount, Vector2 localBoundX, Vector2 localBoundZ, float minRadius)
	{
		//IL_0129: Expected Obj, but got I4
		//IL_0162: Expected F4, but got VT
		//IL_0173: Expected F4, but got VT
		//IL_018f: Expected Obj, but got I4
		//IL_00b4: Expected VT, but got Ref
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		//IL_005e: Invalid comparison between F4 and Obj
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		List<Vector3> list = new List<Vector3>();
		object obj = 0;
		float maxInclusive = default;
		float num3 = default;
		object obj4 = default;
		object obj7 = default;
		object obj8 = default;
		while (true)
		{
			float num = UnityEngine.Random.Range((float)localBoundX, maxInclusive);
			float num2 = UnityEngine.Random.Range((float)localBoundZ, num3);
			bool flag = list == null;
			object obj2 = 0;
			float num4 = num3;
			if (flag)
			{
				break;
			}
			while (true)
			{
				object obj3 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
				if ((nint)obj3 < 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C31790");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804AEA60");
					num4 = minRadius + minRadius;
					bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num4) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
					object obj5 = obj4;
					object obj6 = obj7;
					if (!flag2)
					{
						obj2++;
						obj5 = obj4;
						obj6 = obj7;
						continue;
					}
				}
				else
				{
					list.Add((Vector3)(&obj8));
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]");
					if ((nint)0 == minPointsCount)
					{
						goto IL_0103;
					}
				}
				obj++;
				if ((nint)obj < 100)
				{
					break;
				}
				goto IL_0103;
				IL_0103:
				return list;
			}
		}
		return (List<Vector3>)(object)new NullReferenceException();
	}

	public unsafe static T RandomFrom<T>(T[] from)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_002f: Invalid comparison between VT and I4
		//IL_007f: Expected I, but got VT
		//IL_0095: Expected Obj, but got I
		//IL_015c: Expected VT, but got Obj
		//IL_00f1: Expected I, but got Obj
		//IL_0106: Expected Obj, but got I
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = (object)(&obj2);
		T[] array = default;
		bool flag = array[3] != (T)(object)0;
		T[] array2 = from;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			array2 = array;
		}
		T val = array[3];
		nint num = (nint)val;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ r8_v1 (Il2CppClass<T>)+F4]");
		object obj3 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ r8_v1 (Il2CppClass<T>)+F4]");
		if ((nint)obj3 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		}
		int num2 = UnityEngine.Random.Range(0, from.Length);
		if (num2 < from.Length)
		{
			nint num3 = (nint)from;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v11 (Il2CppClass<T[]>)+FC]");
			object obj4 = (nint)num2 * (nint)0;
			object obj5 = obj4 + 32;
			object obj6 = obj5 + (object)from;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
			T result = default;
			return result;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (T)ex;
	}

	public static Vector2 GetRandomPointOnCircle(Vector2 center, float radius, float angle)
	{
		float num = angle * ((float)Math.PI / 180f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
		float num2 = angle * ((float)Math.PI / 180f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
		Vector2 result = default;
		return result;
	}

	public unsafe static Vector3 RandomAround(Vector3 center, float minDist, float maxDist)
	{
		//IL_0036: Expected VT, but got Ref
		//IL_0036: Expected VT, but got Ref
		//IL_0080: Expected native int or pointer, but got VT
		//IL_008d: Expected native int or pointer, but got VT
		float angle = UnityEngine.Random.Range(0f, 360f);
		Vector3 axis = default;
		Quaternion quaternion = Quaternion.Internal_AngleAxis(angle, ref axis);
		object obj = default;
		object obj2 = default;
		Vector3 vector = (Quaternion)(&obj) * (Vector3)(&obj2);
		float num = UnityEngine.Random.Range(minDist, maxDist);
		float num2 = vector.z * num;
		float z = num2 + center.z;
		Vector3 vector2 = default;
		float x = default;
		((Vector3*)(nint)vector2)->x = x;
		((Vector3*)(nint)vector2)->z = z;
		return vector2;
	}

	public static int RandomInvert()
	{
		//IL_003f: Expected I4, but got I8
		float value = UnityEngine.Random.value;
		bool flag = !(0.5f > value);
		int result = 1;
		if (!flag)
		{
			result = -1;
		}
		return result;
	}

	public static T ReturnRandom<T>(List<T> items) where T : IRandom
	{
		//IL_0437: Expected VT, but got Obj
		//IL_007a: Expected F4, but got I4
		//IL_0365: Expected F4, but got I4
		//IL_0393: Expected I, but got Obj
		//IL_00c8: Expected Obj, but got I
		//IL_014a: Expected Obj, but got I
		//IL_0449: Expected Obj, but got I4
		//IL_015f: Expected Obj, but got I
		//IL_01ab: Expected Obj, but got I4
		//IL_01c1: Expected Obj, but got I
		//IL_01f7: Expected Obj, but got I
		//IL_0490: Expected VT, but got Obj
		//IL_02cc: Expected I, but got Obj
		//IL_0275: Expected Obj, but got I
		//IL_049d: Expected Obj, but got I4
		//IL_0326: Expected Obj, but got I4
		//IL_033c: Expected Obj, but got I
		if (items._size > 0)
		{
			System.Random random = new System.Random();
			List<float> list = new List<float>(items._size);
			bool flag = items._size <= 0;
			int num = 0;
			float num2 = 0f;
			if (flag)
			{
				num2 = 0f;
				nint num3 = 0;
			}
			else
			{
				object obj2 = default;
				float num7 = default;
				object obj13 = default;
				object obj19 = default;
				do
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					object obj = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r10_v5+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_0108;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r10_v5+90]");
					object obj3 = 0;
					int num4 = 0;
					while (true)
					{
						object obj4 = num4 + num4;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v465 @ r8_v21+v468 @ rax_v35*8]");
						if (0 == (nint)typeof(IRandom))
						{
							break;
						}
						num4++;
						int num5 = num4;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r10_v5+126]");
						if ((nint)num5 < (nint)0)
						{
							continue;
						}
						goto IL_0108;
					}
					object obj5 = num4 + num4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v465 @ r8_v21+8+v534 @ rcx_v31*8]");
					object obj6 = (nint)0 + (nint)19;
					object obj7 = obj6 << 4;
					object obj8 = obj7 + obj;
					goto IL_0117;
					IL_0117:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v531 @ rax_v14] (should have been resolved before IL gen)");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ rax_v10 (System.Collections.Generic.List`1<System.Single>)+1C]");
					_ = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ rax_v10 (System.Collections.Generic.List`1<System.Single>)+10]");
					object obj9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ rax_v10 (System.Collections.Generic.List`1<System.Single>)+18]");
					object obj10 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ rax_v10 (System.Collections.Generic.List`1<System.Single>)+18]");
					nint num6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rdx_v11+18]");
					if (num6 >= 0)
					{
						list.AddWithResize(num7);
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ rax_v10 (System.Collections.Generic.List`1<System.Single>)+18]");
						object obj11 = (nint)0 + (nint)1;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ rax_v10 (System.Collections.Generic.List`1<System.Single>)+18]");
						nint num8 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rdx_v11+18]");
						if (num8 >= 0)
						{
							IndexOutOfRangeException ex = new IndexOutOfRangeException();
							return (T)ex;
						}
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					object obj12 = obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v354 @ r10_v6+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_02b5;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v354 @ r10_v6+90]");
					object obj14 = 0;
					int num9 = 0;
					while (true)
					{
						object obj15 = num9 + num9;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v595 @ r8_v16+v598 @ rax_v24*8]");
						if (0 == (nint)typeof(IRandom))
						{
							break;
						}
						num9++;
						int num10 = num9;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v354 @ r10_v6+126]");
						if ((nint)num10 < (nint)0)
						{
							continue;
						}
						goto IL_02b5;
					}
					object obj16 = num9 + num9;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v595 @ r8_v16+8+v656 @ rcx_v24*8]");
					object obj17 = (nint)0 + (nint)19;
					object obj18 = obj17 << 4;
					obj19 = obj18 + obj12;
					goto IL_02c4;
					IL_02b5:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_02c4;
					IL_02c4:
					nint num3 = (nint)obj19;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v653 @ rax_v18] (should have been resolved before IL gen)");
					num++;
					num2 += num7;
					continue;
					IL_0108:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_0117;
				}
				while (num < items._size);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ rax_v10 (System.Collections.Generic.List`1<System.Single>)+18]");
			int num11 = (int)(-1);
			nint num12 = (nint)random;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v399 @ rdx_v19 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm6,xmm0\"");
			float num13 = 0f * num2;
			int num14 = 0;
			while (true)
			{
				int num15 = num14;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ rax_v10 (System.Collections.Generic.List`1<System.Single>)+18]");
				if ((nint)num15 >= (nint)0)
				{
					break;
				}
				float num16 = list.get_Item(num14);
				if (!(num16 > num13))
				{
					float num17 = list.get_Item(num14);
					num13 -= num17;
					num14++;
					continue;
				}
				num11 = num14;
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			T result = default;
			return result;
		}
		return (T)null;
	}

	public unsafe static List<T> ReturnRandom<T>(List<T> items, int numberToSelect) where T : IRandom
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_005b: Expected Obj, but got I
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0401: Expected Obj, but got I
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected Obj, but got Unknown
		//IL_008d: Expected Obj, but got I8
		//IL_0446: Expected Obj, but got I
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Expected Obj, but got Unknown
		//IL_049d: Expected Obj, but got I
		//IL_04a5: Expected Obj, but got Ref
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Expected Obj, but got Unknown
		//IL_04f7: Expected Obj, but got I
		//IL_04ff: Expected Obj, but got Ref
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Expected Obj, but got Unknown
		//IL_009f: Expected Obj, but got I8
		//IL_00b1: Expected Obj, but got I8
		//IL_0104: Expected Obj, but got I
		//IL_0131: Expected F4, but got I4
		//IL_013a: Expected Obj, but got I4
		//IL_0218: Expected F4, but got I4
		//IL_062c: Expected Obj, but got Ref
		//IL_064a: Expected Obj, but got Ref
		//IL_067d: Expected Obj, but got Ref
		//IL_0690: Expected Obj, but got I
		//IL_0246: Expected I, but got Obj
		//IL_028d: Expected Obj, but got I4
		//IL_03d6: Expected Obj, but got I
		//IL_016c: Expected Obj, but got I
		//IL_0340: Expected Obj, but got Ref
		//IL_035e: Expected Obj, but got Ref
		//IL_01ee: Expected Obj, but got I
		//IL_0394: Expected Obj, but got I
		//IL_03ae: Expected Obj, but got Ref
		//IL_06f2: Expected Obj, but got Ref
		//IL_0707: Expected Obj, but got I
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_071f: Expected Obj, but got Unknown
		//IL_056f: Expected Obj, but got Ref
		//IL_0588: Expected Obj, but got Ref
		//IL_05c0: Expected Obj, but got Ref
		//IL_05d3: Expected Obj, but got I
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ r8 (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rcx_v2 (Il2CppClass<T>)+F4]");
		object obj3 = (nint)0 + (nint)16;
		object obj4 = obj3 + 15;
		object obj7;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			_ = ref obj2;
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v108 @ rcx_v4 (Il2CppClass<T>)+F4]");
			object obj5 = (nint)0 + (nint)16;
			object obj6 = obj5 + 15;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rcx_v2 (Il2CppClass<T>)+F4]");
			obj7 = (nint)0 + (nint)15;
			_ = ref obj2;
			object obj8 = obj7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rcx_v2 (Il2CppClass<T>)+F4]");
			if ((nint)obj8 > 0)
			{
				goto IL_046f;
			}
		}
		obj7 = 1152921504606846960L;
		goto IL_046f;
		IL_046f:
		object obj9 = obj7 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rcx_v2 (Il2CppClass<T>)+F4]");
		object obj10 = (nint)0 + (nint)15;
		object obj11 = (object)(&obj2);
		object obj12 = obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rcx_v2 (Il2CppClass<T>)+F4]");
		if ((nint)obj12 <= 0)
		{
			obj10 = 1152921504606846960L;
		}
		object obj13 = obj10 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rcx_v2 (Il2CppClass<T>)+F4]");
		object obj14 = (nint)0 + (nint)15;
		obj = (object)(&obj2);
		object obj15 = obj14;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rcx_v2 (Il2CppClass<T>)+F4]");
		if ((nint)obj15 <= 0)
		{
			obj14 = 1152921504606846960L;
		}
		object obj16 = obj14 & -16;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		System.Random random = new System.Random();
		random._002Ector();
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v222 @ rcx_v21 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
		int capacity = default;
		List<float> list = new List<float>(capacity);
		object obj17 = null;
		nint num4 = 0;
		object obj18 = num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v265 @ r8_v7 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rbp_v1+E0]");
		bool flag = (nint)0 <= (nint)0;
		float num5 = 0f;
		object obj19 = 0;
		if (!flag)
		{
			float num11 = default;
			while (true)
			{
				object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
				_ = ref obj2;
				nint num6 = 0;
				object obj21 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 232));
				nint num7 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v431 @ rdx_v11 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				nint num8 = 0;
				object obj22 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 48));
				nint num9 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v507 @ rdx_v13 (Il2CppMethodRgctx<GameScripts.Utilities.Extensions.RandomExtensions::ReturnRandom>)+28]");
				((List<T>)num9)._002Ector(0);
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v511 @ rax_v48 (System.Collections.Generic.List`1<T>) (should have been resolved before IL gen)");
				if (list != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ rax_v36 (System.Collections.Generic.List`1<System.Single>)+1C]");
					_ = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ rax_v36 (System.Collections.Generic.List`1<System.Single>)+10]");
					object obj23 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ rax_v36 (System.Collections.Generic.List`1<System.Single>)+10]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ rax_v36 (System.Collections.Generic.List`1<System.Single>)+18]");
						nint num10 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v346 @ rdx_v16+18]");
						if (num10 >= 0)
						{
							list.AddWithResize(num11);
							float num12 = num11;
						}
						else
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ rax_v36 (System.Collections.Generic.List`1<System.Single>)+18]");
							object obj24 = (nint)0 + (nint)1;
						}
						object obj25 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 64));
						nint num13 = 0;
						object obj26 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 232));
						nint num14 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v778 @ rdx_v17 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
						nint num15 = 0;
						obj18 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 80));
						nint num16 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v790 @ rdx_v19 (Il2CppMethodRgctx<GameScripts.Utilities.Extensions.RandomExtensions::ReturnRandom>)+28]");
						((List<T>)num16)._002Ector(0);
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v794 @ rax_v58 (System.Collections.Generic.List`1<T>) (should have been resolved before IL gen)");
						obj19++;
						num5 += num11;
						object obj27 = obj19;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rbp_v1+E0]");
						if ((nint)obj27 >= 0)
						{
							break;
						}
						continue;
					}
				}
				return (List<T>)(object)new NullReferenceException();
			}
			nint num17 = (nint)(&obj2);
		}
		else
		{
			num5 = 0f;
			nint num17 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ rax_v36 (System.Collections.Generic.List`1<System.Single>)+18]");
		int num18 = (int)(-1);
		nint num19 = (nint)random;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v512 @ rdx_v23 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm6,xmm0\"");
		float num20 = 0f * num5;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rbp_v1+D8]");
		bool flag2 = (nint)0 <= (nint)0;
		object obj28 = 0;
		if (!flag2)
		{
			object obj35;
			do
			{
				int num21 = 0;
				while (true)
				{
					int num22 = num21;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ rax_v36 (System.Collections.Generic.List`1<System.Single>)+18]");
					if ((nint)num22 >= (nint)0)
					{
						break;
					}
					float num23 = list.get_Item(num21);
					float num11;
					if (!(num23 > num20))
					{
						num11 = list.get_Item(num21);
						num20 -= num11;
						num21++;
						continue;
					}
					num11 = list.get_Item(num21);
					bool flag3 = list.Remove(num11);
					float num12 = num11;
					num18 = num21;
					break;
				}
				object obj29 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 80));
				_ = ref obj2;
				nint num24 = 0;
				object obj30 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 224));
				nint num25 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v261 @ rdx_v28 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
				nint num26 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v740 @ rcx_v50 (Il2CppClass<T>)+28]");
				object obj31 = (nint)0 >> 31;
				bool flag4 = obj31 != null;
				object obj32 = (object)(&obj2);
				if (!flag4)
				{
					obj32 = obj11;
				}
				nint num27 = 0;
				object obj33 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 224));
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v756 @ rax_v75 (Il2CppMethodRgctx<GameScripts.Utilities.Extensions.RandomExtensions::ReturnRandom>)+30]");
				object obj34 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v601 @ rdx_v29+10] (should have been resolved before IL gen)");
				obj28++;
				obj35 = obj28;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rbp_v1+D8]");
			}
			while ((nint)obj35 < 0);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rbp_v1+8]");
		return (List<T>)0;
	}

	public unsafe static List<T> ReturnRandomNoRepeat<T>(List<T> items, int numberToSelect) where T : IRandom
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0029: Expected Obj, but got I
		//IL_0180: Expected Obj, but got I
		//IL_0095: Expected Obj, but got I4
		//IL_01c4: Expected Obj, but got I
		//IL_01cc: Expected Obj, but got Ref
		//IL_0152: Expected Obj, but got I
		//IL_020b: Expected Obj, but got I
		//IL_0213: Expected Obj, but got Ref
		//IL_02e7: Expected Obj, but got Ref
		//IL_00bf: Expected Obj, but got I
		//IL_00d9: Expected Obj, but got Ref
		//IL_0110: Expected Obj, but got I
		//IL_012a: Expected Obj, but got Ref
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = (object)(&obj2);
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r8_v1 (Il2CppClass<T>)+F4]");
		object obj3 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r8_v1 (Il2CppClass<T>)+F4]");
		object obj6 = default;
		object obj8 = default;
		object obj9 = default;
		if ((nint)obj3 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r8_v1 (Il2CppClass<T>)+F4]");
			object obj4 = (nint)0 + (nint)15;
			_ = ref obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r8_v1 (Il2CppClass<T>)+F4]");
			if ((nint)obj4 <= 0)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r8_v1 (Il2CppClass<T>)+F4]");
			object obj5 = (nint)0 + (nint)15;
			obj6 = (object)(&obj2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r8_v1 (Il2CppClass<T>)+F4]");
			if ((nint)obj5 <= 0)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r8_v1 (Il2CppClass<T>)+F4]");
			object obj7 = (nint)0 + (nint)15;
			obj8 = (object)(&obj2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r8_v1 (Il2CppClass<T>)+F4]");
			if ((nint)obj7 <= 0)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
			obj9 = null;
		}
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v145 @ r8_v3 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
		object obj10 = null;
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v154 @ r8_v4 (Il2CppMethodInfo)] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rbp_v1+78]");
		bool flag = (nint)0 <= (nint)0;
		object obj11 = 0;
		if (!flag)
		{
			while (true)
			{
				object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rbp_v1+80]");
				_ = 0;
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v252 @ rdx_v6 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rbp_v1+88]");
				if ((nint)0 != 0)
				{
					nint num5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v320 @ rcx_v17 (Il2CppClass<T>)+28]");
					object obj13 = (nint)0 >> 31;
					bool flag2 = obj13 != null;
					object obj14 = (object)(&obj2);
					if (!flag2)
					{
						obj14 = obj6;
					}
					obj = obj14;
					nint num6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v355 @ rdx_v10 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
					if (obj9 != null)
					{
						nint num7 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ rcx_v20 (Il2CppClass<T>)+28]");
						object obj15 = (nint)0 >> 31;
						bool flag3 = obj15 != null;
						object obj16 = (object)(&obj2);
						if (!flag3)
						{
							obj16 = obj8;
						}
						obj = obj16;
						nint num8 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v181 @ rdx_v12 (Il2CppMethodInfo)+10] (should have been resolved before IL gen)");
						obj11++;
						object obj17 = obj11;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rbp_v1+78]");
						if ((nint)obj17 >= 0)
						{
							break;
						}
						continue;
					}
				}
				return (List<T>)(object)new NullReferenceException();
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rbp_v1+88]");
		return (List<T>)0;
	}

	public unsafe static T PeekRandom<T>(List<T> items)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_006e: Expected Obj, but got I
		//IL_007e: Expected Obj, but got I
		//IL_0094: Expected Obj, but got I
		//IL_00c3: Expected Obj, but got I
		//IL_00f7: Expected Obj, but got I
		//IL_010a: Expected Obj, but got Ref
		//IL_0127: Expected Obj, but got I
		//IL_0153: Expected VT, but got Obj
		object obj2 = default;
		object obj = (object)(&obj2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r8 (System.Collections.Generic.List`1<T>)+38]");
		bool flag = (nint)0 != 0;
		List<T> list = items;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			List<T> list2 = default;
			list = list2;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r8 (System.Collections.Generic.List`1<T>)+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rax_v2+10]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ r9_v1+F4]");
		object obj5 = (nint)0 + (nint)15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ r9_v1+F4]");
		if ((nint)obj5 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803B7FE0");
			if (items == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (T)ex;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r8 (System.Collections.Generic.List`1<T>)+38]");
		object obj6 = 0;
		object obj7 = obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v74 @ rcx_v2] (should have been resolved before IL gen)");
		int maxExclusive = default;
		int num = UnityEngine.Random.Range(0, maxExclusive);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r8 (System.Collections.Generic.List`1<T>)+38]");
		object obj8 = 0;
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 48));
		_ = ref obj2;
		obj = obj9;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rcx_v5+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v87 @ rdx_v3+10] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB860");
		T result = default;
		return result;
	}
}
