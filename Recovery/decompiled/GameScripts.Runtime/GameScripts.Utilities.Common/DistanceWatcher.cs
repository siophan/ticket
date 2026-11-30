using System;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Common;

public class DistanceWatcher
{
	private readonly UnityEngine.Transform m_From;

	private readonly UnityEngine.Transform m_To;

	private readonly float m_MinDistance;

	private bool m_IsReached;

	private Action m_OnReached;

	private Action m_OnAway;

	public event Action OnReached
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnReached;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnReached;
				Delegate obj4;
				if ((object)obj == this.m_OnReached)
				{
					this.m_OnReached = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnReached;
				}
				object obj5 = this + 40;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnReached;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnReached;
				Delegate obj4;
				if ((object)obj == this.m_OnReached)
				{
					this.m_OnReached = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnReached;
				}
				object obj5 = this + 40;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public event Action OnAway
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnAway;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnAway;
				Delegate obj4;
				if ((object)obj == this.m_OnAway)
				{
					this.m_OnAway = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnAway;
				}
				object obj5 = this + 48;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnAway;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnAway;
				Delegate obj4;
				if ((object)obj == this.m_OnAway)
				{
					this.m_OnAway = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnAway;
				}
				object obj5 = this + 48;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public DistanceWatcher(UnityEngine.Transform from, UnityEngine.Transform to, float minDistance)
	{
		m_From = from;
		m_To = to;
		m_MinDistance = minDistance;
	}

	public void Update()
	{
		//IL_018e: Expected I, but got Obj
		//IL_006a: Expected F8, but got I4
		//IL_011d: Invalid comparison between F4 and I4
		//IL_00b5: Invalid comparison between I4 and F4
		Vector3 position = m_From.position;
		Vector3 position2 = m_To.position;
		float num = position.x - position2.x;
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 - obj3;
		nint num2 = (nint)typeof(Math);
		float num3 = num * num;
		object obj4 = obj * obj;
		float num4 = position.z - position2.z;
		float num5 = num3 + (float)obj4;
		float num6 = num4 * num4;
		float num7 = num5 + num6;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v145 @ rcx_v5 (Il2CppClass<System.Math>)+DC]");
		double num8;
		if ((nint)0 <= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
			num8 = 0.0;
		}
		else
		{
			num8 = Math.Sqrt(num7);
		}
		bool flag = !m_IsReached;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm1,xmm0\"");
		Action action;
		if (!flag)
		{
			if (0f > m_MinDistance)
			{
				action = this.m_OnAway;
				m_IsReached = false;
				goto IL_01f5;
			}
			if (m_IsReached)
			{
				return;
			}
		}
		num8 = m_MinDistance;
		if (!(m_MinDistance < 0f))
		{
			action = this.m_OnReached;
			m_IsReached = true;
			goto IL_01f5;
		}
		return;
		IL_01f5:
		if (action != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v237.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private void onAway()
	{
		Action action = this.m_OnAway;
		if (this.m_OnAway != null)
		{
			IntPtr invoke_impl = ((Delegate)action).invoke_impl;
			IntPtr method = ((Delegate)action).method;
			IntPtr method_code = ((Delegate)action).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private void onReached()
	{
		Action action = this.m_OnReached;
		if (this.m_OnReached != null)
		{
			IntPtr invoke_impl = ((Delegate)action).invoke_impl;
			IntPtr method = ((Delegate)action).method;
			IntPtr method_code = ((Delegate)action).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	public unsafe override string ToString()
	{
		//IL_04a1: Expected I4, but got Obj
		//IL_04a5: Expected I, but got Obj
		//IL_04bc: Expected Obj, but got Ref
		//IL_04ca: Expected I, but got Obj
		//IL_002a: Expected I, but got Obj
		//IL_003a: Expected Obj, but got I
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected I, but got Unknown
		//IL_00ab: Expected Obj, but got I
		//IL_0114: Expected Obj, but got I4
		//IL_0540: Expected I, but got Obj
		//IL_01aa: Expected F4, but got Obj
		//IL_0180: Expected F8, but got I4
		//IL_01d3: Expected I, but got Obj
		//IL_01e3: Expected Obj, but got I
		//IL_020d: Expected Obj, but got I4
		//IL_026a: Expected F4, but got Obj
		//IL_0298: Expected I, but got Obj
		//IL_02a8: Expected Obj, but got I
		//IL_02ca: Expected Obj, but got I4
		//IL_033b: Expected I, but got Obj
		//IL_034b: Expected Obj, but got I
		//IL_036d: Expected Obj, but got I4
		//IL_03e2: Expected I, but got Obj
		//IL_03f2: Expected Obj, but got I
		//IL_0414: Expected Obj, but got I4
		object[] array = new object[5];
		object obj = default;
		nint num = (nint)(object)((byte)(int)obj != 0);
		bool flag = array == null;
		UnityEngine.Transform transform = (UnityEngine.Transform)(&obj);
		nint num2 = (nint)typeof(bool);
		if (!flag)
		{
			if (num != 0)
			{
				nint num3 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v117 @ rdx_v38 (Il2CppClass<System.Object[]>)+40]");
				transform = (UnityEngine.Transform)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj2 = default;
				bool flag2 = obj2 == null;
				num2 = num;
				if (flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object obj3 = default;
					throw obj3;
				}
			}
			if (array.Length <= 0)
			{
				goto IL_04fe;
			}
			num2 = (nint)(array + 32);
			array[0] = num;
			transform = m_From;
			if ((object)m_From != null)
			{
				Vector3 position = m_From.position;
				transform = m_To;
				float x = position.x;
				bool flag3 = (object)m_To == null;
				object obj4 = 0;
				object obj5 = default;
				num2 = (nint)(&obj5);
				if (!flag3)
				{
					Vector3 position2 = m_To.position;
					float num4 = position.x - position2.x;
					object obj7 = default;
					object obj8 = default;
					object obj6 = obj7 - obj8;
					nint num5 = (nint)typeof(Math);
					float num6 = num4 * num4;
					object obj9 = obj6 * obj6;
					float num7 = position.z - position2.z;
					float num8 = num6 + (float)obj9;
					float num9 = num7 * num7;
					float num10 = num8 + num9;
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v419 @ rcx_v22 (Il2CppClass<System.Math>)+DC]");
					double num11;
					if ((nint)0 <= (nint)0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
						num11 = 0.0;
					}
					else
					{
						num11 = Math.Sqrt(num10);
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
					object obj11 = default;
					object obj10 = (float)obj11;
					if (obj10 != null)
					{
						nint num12 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v545 @ rdx_v36 (Il2CppClass<System.Object[]>)+40]");
						object obj12 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						object obj13 = default;
						bool flag4 = obj13 == null;
						x = (float)num11;
						obj4 = 0;
						object obj14 = obj10;
						if (flag4)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							object obj15 = default;
							throw obj15;
						}
					}
					if (array.Length > 1)
					{
						array[1] = obj10;
						x = m_MinDistance;
						object obj17 = default;
						object obj16 = (float)obj17;
						if (obj16 != null)
						{
							nint num13 = (nint)array;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v590 @ rdx_v34 (Il2CppClass<System.Object[]>)+40]");
							object obj18 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							object obj19 = default;
							bool flag5 = obj19 == null;
							obj4 = 0;
							object obj20 = obj16;
							if (flag5)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								UnityEngine.Transform transform2 = default;
								throw transform2;
							}
						}
						if (array.Length > 2)
						{
							array[2] = obj16;
							if ((object)m_From != null)
							{
								nint num14 = (nint)array;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v615 @ rdx_v32 (Il2CppClass<System.Object[]>)+40]");
								object obj21 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
								object obj22 = default;
								bool flag6 = obj22 == null;
								obj4 = 0;
								UnityEngine.Transform transform3 = m_From;
								if (flag6)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
									UnityEngine.Transform transform4 = default;
									throw transform4;
								}
							}
							if (array.Length > 3)
							{
								array[3] = m_From;
								if ((object)m_To != null)
								{
									nint num15 = (nint)array;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v641 @ rdx_v30 (Il2CppClass<System.Object[]>)+40]");
									object obj23 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
									object obj24 = default;
									bool flag7 = obj24 == null;
									obj4 = 0;
									UnityEngine.Transform to = m_To;
									if (flag7)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
										object obj25 = default;
										throw obj25;
									}
								}
								if (array.Length > 4)
								{
									array[4] = m_To;
									return string.Format("IsReached = {0}, CurrentDist = {1}, MinDistance = {2}, From = {3}, To = {4}", array);
								}
							}
						}
					}
					goto IL_04fe;
				}
			}
		}
		throw new NullReferenceException();
		IL_04fe:
		return (string)(object)new IndexOutOfRangeException();
	}
}
