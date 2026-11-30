using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Endings.ThePress;

public class FloodCards : MonoBehaviour
{
	private Mesh cardMesh;

	private Transform cardModelPose;

	private Material[] looks;

	private Vector3 drawBounds;

	private List<Matrix4x4>[] posesByLook;

	private Matrix4x4 modelPose;

	public int LookCount
	{
		get
		{
			//IL_003e: Expected I4, but got Obj
			Material[] array = looks;
			if (looks != null)
			{
				return array.Length;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	private unsafe void Awake()
	{
		//IL_02b8: Expected I4, but got Obj
		//IL_004c: Expected I4, but got Obj
		//IL_0068: Expected Obj, but got I4
		//IL_01ba: Expected I4, but got Obj
		//IL_01f3: Expected I4, but got Obj
		//IL_01fb: Expected Obj, but got Ref
		//IL_0235: Expected I4, but got Obj
		//IL_023d: Expected Obj, but got Ref
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected Obj, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected Obj, but got Unknown
		//IL_017b: Expected I4, but got Obj
		//IL_00eb: Expected I, but got Obj
		//IL_0283: Expected VT, but got F4
		int num = (int)looks;
		bool flag = looks == null;
		List<Matrix4x4> list = (List<Matrix4x4>)(object)this;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ rdx_v3 (System.Int32)+18]");
			List<Matrix4x4>[] array = (posesByLook = new List<Matrix4x4>[0]);
			Material[] array2 = looks;
			bool flag2 = looks == null;
			num = (int)array;
			list = null;
			if (!flag2)
			{
				object obj = 32;
				List<Matrix4x4> list2 = null;
				list = null;
				List<Matrix4x4> list4 = default;
				List<Matrix4x4> list5 = default;
				Vector3 pos = default;
				Quaternion q = default;
				Vector3 s = default;
				while (true)
				{
					if ((nint)list < array2.Length)
					{
						List<Matrix4x4>[] array3 = posesByLook;
						List<Matrix4x4> list3 = new List<Matrix4x4>(1024);
						bool flag3 = posesByLook == null;
						num = 1024;
						list = list3;
						if (flag3)
						{
							break;
						}
						if (list3 != null)
						{
							nint num2 = (nint)array3;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v346 @ rdx_v16 (Il2CppClass<System.Collections.Generic.List`1<UnityEngine.Matrix4x4>[]>)+40]");
							num = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v346 @ rdx_v16 (Il2CppClass<System.Collections.Generic.List`1<UnityEngine.Matrix4x4>[]>)+40]");
							list3._002Ector(0);
							bool flag4 = list4 == null;
							list = list3;
							if (flag4)
							{
								list._002Ector(num);
								throw list5;
							}
						}
						array2 = looks;
						list2 = (List<Matrix4x4>)(list2 + 1);
						obj += 8;
						bool flag5 = looks == null;
						num = (int)list3;
						list = list2;
						if (flag5)
						{
							break;
						}
						list = list2;
						continue;
					}
					bool flag6 = (object)cardModelPose == null;
					num = (int)cardModelPose;
					if (flag6)
					{
						break;
					}
					Vector3 localPosition = cardModelPose.localPosition;
					bool flag7 = (object)cardModelPose == null;
					num = (int)cardModelPose;
					list = (List<Matrix4x4>)(&pos);
					if (flag7)
					{
						break;
					}
					Quaternion localRotation = cardModelPose.localRotation;
					bool flag8 = (object)cardModelPose == null;
					num = (int)cardModelPose;
					list = (List<Matrix4x4>)(&q);
					if (flag8)
					{
						break;
					}
					Vector3 localScale = cardModelPose.localScale;
					Matrix4x4 matrix4x = Matrix4x4.Internal_TRS(ref pos, ref q, ref s);
					modelPose = (Matrix4x4)matrix4x.m00;
					_ = matrix4x.m01;
					_ = matrix4x.m02;
					_ = matrix4x.m03;
					return;
				}
			}
		}
		throw new NullReferenceException();
	}

	private void LateUpdate()
	{
		//IL_001e: Expected Obj, but got I4
		//IL_0027: Expected Obj, but got I4
		//IL_003a: Expected Obj, but got I4
		//IL_004f: Expected Obj, but got I
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		DrawCards();
		List<Matrix4x4>[] array = posesByLook;
		object obj = 32;
		object obj2 = 0;
		List<Matrix4x4>[] array2 = posesByLook;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ r9_v4+v80 @ rax_v7 (System.Collections.Generic.List`1<UnityEngine.Matrix4x4>[])]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v23 @ rcx_v4+1C]");
			_ = (nint)0 + (nint)1;
			_ = 0;
			array2 = posesByLook;
			obj3++;
			obj += 8;
			obj2 = obj3;
			array = posesByLook;
		}
	}

	public unsafe void AddCard(Matrix4x4 cardPose, int look)
	{
		//IL_0024: Expected VT, but got Ref
		//IL_0024: Expected VT, but got Ref
		//IL_003e: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I
		//IL_00cc: Expected Obj, but got I
		//IL_0090: Expected VT, but got Ref
		List<Matrix4x4>[] array = posesByLook;
		List<Matrix4x4> list = array[look];
		float num = default;
		object obj = default;
		Matrix4x4 matrix4x = (Matrix4x4)(&num) * (Matrix4x4)(&obj);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rbx_v4 (System.Collections.Generic.List`1<UnityEngine.Matrix4x4>)+10]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rbx_v4 (System.Collections.Generic.List`1<UnityEngine.Matrix4x4>)+1C]");
		_ = (nint)0 + (nint)1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rbx_v4 (System.Collections.Generic.List`1<UnityEngine.Matrix4x4>)+18]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rdx_v4+18]");
		if (num2 >= 0)
		{
			list.AddWithResize((Matrix4x4)(&num));
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rbx_v4 (System.Collections.Generic.List`1<UnityEngine.Matrix4x4>)+18]");
		object obj3 = (nint)0 + (nint)1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rbx_v4 (System.Collections.Generic.List`1<UnityEngine.Matrix4x4>)+18]");
		object obj4 = (nint)0 << 6;
		_ = matrix4x.m00;
		_ = matrix4x.m01;
		_ = matrix4x.m02;
		_ = matrix4x.m03;
	}

	private unsafe void DrawCards()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0266: Expected Obj, but got I4
		//IL_0028: Expected I, but got Obj
		//IL_0050: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I4
		//IL_00b5: Expected VT, but got I4
		//IL_00be: Expected Obj, but got I4
		//IL_00c7: Expected Obj, but got I4
		//IL_00d1: Expected Obj, but got I4
		//IL_00f5: Expected Obj, but got I
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Expected Obj, but got Unknown
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected Obj, but got Unknown
		//IL_0143: Expected Obj, but got I
		//IL_01a3: Expected Obj, but got I4
		//IL_02ea: Expected VT, but got I4
		//IL_021f: Expected Obj, but got I4
		object obj2 = default;
		object obj = (object)(&obj2);
		obj = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.FloodCards)+3C]");
		float num2 = 0f * 0.5f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ rcx_v6 (Il2CppClass<UnityEngine.Vector3>)+98]");
		Mesh mesh = (Mesh)0;
		float num3 = num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v162 @ rdx_v7 (UnityEngine.Mesh)+18]");
		float num4 = num3 * 0f;
		Material[] array = looks;
		float num5 = num4 + position.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Endings.ThePress.FloodCards)+3C]");
		float num6 = 0f * 0.5f;
		object obj3 = 0;
		RenderParams renderParams = (RenderParams)0;
		object obj4 = 32;
		object obj5 = 0;
		object obj6 = 0;
		while ((nint)obj6 < array.Length)
		{
			List<Matrix4x4>[] array2 = posesByLook;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ r15_v4+v169 @ rax_v11 (System.Collections.Generic.List`1<UnityEngine.Matrix4x4>[])]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r14_v5+18]");
			if ((nint)0 != 0)
			{
				Material[] array3 = looks;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ r15_v4+v160 @ rdx_v8 (UnityEngine.Material[])]");
				renderParams = new RenderParams((Material)0);
				_ = 0;
				_ = 1;
				_ = 1;
				_ = 0;
				GameObject gameObject = base.gameObject;
				int layer = gameObject.layer;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-80]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-60]");
				_ = 0;
				obj = layer;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-70]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-50]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-30]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-40]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-10]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-20]");
				_ = 0;
				if (obj3 == null)
				{
					obj3 = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1809514E0");
				renderParams = (RenderParams)layer;
			}
			array = looks;
			obj5++;
			obj4 += 8;
			obj6 = obj5;
		}
	}

	private void ClearCards()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_0049: Expected Obj, but got I
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		List<Matrix4x4>[] array = posesByLook;
		object obj = 32;
		List<Matrix4x4>[] array2 = posesByLook;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ r9_v4+v33 @ rax_v6 (System.Collections.Generic.List`1<UnityEngine.Matrix4x4>[])]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v22 @ rcx_v4+1C]");
			_ = (nint)0 + (nint)1;
			_ = 0;
			array2 = posesByLook;
			obj3++;
			obj += 8;
			obj2 = obj3;
			array = posesByLook;
		}
	}

	public FloodCards()
	{
		Vector3 vector = default;
		drawBounds = vector;
		_ = 11f;
		base._002Ector();
	}
}
