using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.InputService;
using GameScripts.Utilities.Easing;
using UnityEngine;

namespace GameScripts.Cameras;

public class CameraTargetMover : MonoBehaviour, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		private sealed class _003C_003CMoveToWithTime_003Eg__Movement_007C0_003Ed : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public _003C_003Ec__DisplayClass10_0 _003C_003E4__this;

			private bool _003CwasActive_003E5__2;

			private Vector3 _003Cfrom_003E5__3;

			private float _003CcurrentTime_003E5__4;

			object IEnumerator<object>.Current => _003C_003E2__current;

			object IEnumerator.Current => _003C_003E2__current;

			public _003C_003CMoveToWithTime_003Eg__Movement_007C0_003Ed(int _003C_003E1__state)
			{
				((IDisposable)this).Dispose();
				this._003C_003E1__state = _003C_003E1__state;
			}

			void IDisposable.Dispose()
			{
			}

			private unsafe bool MoveNext()
			{
				//IL_003b: Expected I4, but got I8
				//IL_02c1: Expected I4, but got I8
				//IL_049e: Expected I4, but got Obj
				//IL_0390: Invalid comparison between I4 and F4
				//IL_03cc: Expected VT, but got Ref
				//IL_019c: Expected VT, but got Ref
				//IL_0276: Expected VT, but got F4
				_003C_003Ec__DisplayClass10_0 obj = _003C_003E4__this;
				if (_003C_003E1__state == 0)
				{
					_003C_003E1__state = -1;
					if (_003C_003E4__this != null)
					{
						CameraTargetMover cameraTargetMover = obj._003C_003E4__this;
						if ((object)obj._003C_003E4__this != null)
						{
							_003CwasActive_003E5__2 = cameraTargetMover.IsActive__BackingField;
							CameraTargetMover cameraTargetMover2 = obj._003C_003E4__this;
							if ((object)obj._003C_003E4__this != null)
							{
								cameraTargetMover2.IsActive__BackingField = false;
								CameraTargetMover cameraTargetMover3 = obj._003C_003E4__this;
								if ((object)obj._003C_003E4__this != null && (object)cameraTargetMover3.rigidbody != null)
								{
									cameraTargetMover3.rigidbody.isKinematic = true;
									CameraTargetMover cameraTargetMover4 = obj._003C_003E4__this;
									if ((object)obj._003C_003E4__this != null && (object)cameraTargetMover4.rigidbody != null)
									{
										object obj2 = default;
										cameraTargetMover4.rigidbody.linearVelocity = (Vector3)(&obj2);
										CameraTargetMover cameraTargetMover5 = obj._003C_003E4__this;
										if ((object)obj._003C_003E4__this != null && (object)cameraTargetMover5.rigidbody != null)
										{
											_ = cameraTargetMover5.rigidbody.position.y;
											if ((object)obj._003C_003E4__this != null)
											{
												Transform transform = obj._003C_003E4__this.transform;
												if ((object)transform != null)
												{
													Vector3 position = transform.position;
													_003Cfrom_003E5__3 = (Vector3)position.x;
													_ = position.z;
													_003CcurrentTime_003E5__4 = 0f;
													goto IL_02e0;
												}
											}
										}
									}
								}
							}
						}
					}
				}
				else
				{
					if (_003C_003E1__state != 1)
					{
						goto IL_049e;
					}
					_003C_003E1__state = -1;
					if (_003C_003E4__this != null)
					{
						goto IL_02e0;
					}
				}
				goto IL_0490;
				IL_02e0:
				if (obj.duration > _003CcurrentTime_003E5__4)
				{
					float deltaTime = Time.deltaTime;
					float num = deltaTime + _003CcurrentTime_003E5__4;
					_003CcurrentTime_003E5__4 = num;
					if ((object)obj._003C_003E4__this != null)
					{
						Transform transform2 = obj._003C_003E4__this.transform;
						float t = _003CcurrentTime_003E5__4 / obj.duration;
						float num2 = EasingFunctionsSingle.EaseInOutSine(t);
						if ((!(0f > num2) && 1f > num2) || (object)transform2 != null)
						{
							Vector3 vector = default;
							transform2.position = (Vector3)(&vector);
							_003C_003E2__current = null;
							_003C_003E1__state = 1;
							return true;
						}
					}
				}
				else
				{
					CameraTargetMover cameraTargetMover6 = obj._003C_003E4__this;
					if ((object)obj._003C_003E4__this != null && (object)cameraTargetMover6.rigidbody != null)
					{
						cameraTargetMover6.rigidbody.isKinematic = false;
						CameraTargetMover cameraTargetMover7 = obj._003C_003E4__this;
						if ((object)obj._003C_003E4__this != null)
						{
							cameraTargetMover7.IsActive__BackingField = _003CwasActive_003E5__2;
							goto IL_049e;
						}
					}
				}
				goto IL_0490;
				IL_049e:
				return false;
				IL_0490:
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			void IEnumerator.Reset()
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				NotSupportedException ex = new NotSupportedException();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				throw ex;
			}
		}

		public CameraTargetMover _003C_003E4__this;

		public Vector3 targetPosition;

		public float duration;

		internal IEnumerator _003CMoveToWithTime_003Eg__Movement_007C0()
		{
			_003C_003CMoveToWithTime_003Eg__Movement_007C0_003Ed obj = new _003C_003CMoveToWithTime_003Eg__Movement_007C0_003Ed(0);
			obj._003C_003E1__state = 0;
			obj._003C_003E4__this = this;
			return obj;
		}
	}

	private sealed class _003C_003Ec__DisplayClass11_0
	{
		private sealed class _003C_003CMoveToWithSpeed_003Eg__Movement_007C0_003Ed : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public _003C_003Ec__DisplayClass11_0 _003C_003E4__this;

			private bool _003CwasActive_003E5__2;

			object IEnumerator<object>.Current => _003C_003E2__current;

			object IEnumerator.Current => _003C_003E2__current;

			public _003C_003CMoveToWithSpeed_003Eg__Movement_007C0_003Ed(int _003C_003E1__state)
			{
				((IDisposable)this).Dispose();
				this._003C_003E1__state = _003C_003E1__state;
			}

			void IDisposable.Dispose()
			{
			}

			private unsafe bool MoveNext()
			{
				//IL_003b: Expected I4, but got I8
				//IL_023f: Expected I4, but got I8
				//IL_05cc: Expected I4, but got Obj
				//IL_030b: Expected Obj, but got VT
				//IL_057b: Expected Obj, but got I
				//IL_019c: Expected VT, but got Ref
				//IL_066e: Invalid comparison between F4 and I4
				//IL_0436: Invalid comparison between F4 and I4
				//IL_0488: Expected I, but got Obj
				//IL_04f9: Expected VT, but got Ref
				_003C_003Ec__DisplayClass11_0 obj = _003C_003E4__this;
				if (_003C_003E1__state == 0)
				{
					_003C_003E1__state = -1;
					if (_003C_003E4__this != null)
					{
						CameraTargetMover cameraTargetMover = obj._003C_003E4__this;
						if ((object)obj._003C_003E4__this != null)
						{
							_003CwasActive_003E5__2 = cameraTargetMover.IsActive__BackingField;
							CameraTargetMover cameraTargetMover2 = obj._003C_003E4__this;
							if ((object)obj._003C_003E4__this != null)
							{
								cameraTargetMover2.IsActive__BackingField = false;
								CameraTargetMover cameraTargetMover3 = obj._003C_003E4__this;
								if ((object)obj._003C_003E4__this != null && (object)cameraTargetMover3.rigidbody != null)
								{
									cameraTargetMover3.rigidbody.isKinematic = true;
									CameraTargetMover cameraTargetMover4 = obj._003C_003E4__this;
									if ((object)obj._003C_003E4__this != null && (object)cameraTargetMover4.rigidbody != null)
									{
										object obj2 = default;
										cameraTargetMover4.rigidbody.linearVelocity = (Vector3)(&obj2);
										CameraTargetMover cameraTargetMover5 = obj._003C_003E4__this;
										if ((object)obj._003C_003E4__this != null && (object)cameraTargetMover5.rigidbody != null)
										{
											_ = cameraTargetMover5.rigidbody.position.y;
											goto IL_025e;
										}
									}
								}
							}
						}
					}
				}
				else
				{
					if (_003C_003E1__state != 1)
					{
						goto IL_05cc;
					}
					_003C_003E1__state = -1;
					if (_003C_003E4__this != null)
					{
						goto IL_025e;
					}
				}
				goto IL_05be;
				IL_05be:
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
				IL_05cc:
				return false;
				IL_068c:
				Transform transform;
				if ((object)transform != null)
				{
					Vector3 vector = default;
					transform.position = (Vector3)(&vector);
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_05be;
				IL_025e:
				if ((object)obj._003C_003E4__this != null)
				{
					Transform transform2 = obj._003C_003E4__this.transform;
					if ((object)transform2 != null)
					{
						Vector3 position = transform2.position;
						float num = position.x - (float)obj.targetPosition;
						float num2 = position.z;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rbx_v1 (GameScripts.Cameras.CameraTargetMover+<>c__DisplayClass11_0)+20]");
						float num3 = num2 - 0f;
						Component component = obj._003C_003E4__this;
						Vector3 vector2 = default;
						object obj3 = vector2 - vector2;
						float num4 = num * num;
						float num5 = num3 * num3;
						object obj4 = obj3 * obj3;
						float num6 = (float)obj4 + num4;
						float num7 = num6 + num5;
						if (num7 > 0.001f)
						{
							if ((object)obj._003C_003E4__this != null)
							{
								transform = obj._003C_003E4__this.transform;
								if ((object)obj._003C_003E4__this != null)
								{
									Transform transform3 = obj._003C_003E4__this.transform;
									if ((object)transform3 != null)
									{
										Vector3 position2 = transform3.position;
										float deltaTime = Time.deltaTime;
										float num8 = deltaTime * obj.speed;
										float num9 = (float)obj.targetPosition - position2.x;
										object obj6 = default;
										object obj7 = default;
										object obj5 = obj6 - obj7;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rbx_v1 (GameScripts.Cameras.CameraTargetMover+<>c__DisplayClass11_0)+20]");
										float num10 = 0f - position2.z;
										float num11 = num9 * num9;
										object obj8 = obj5 * obj5;
										float num12 = num10 * num10;
										float num13 = (float)obj8 + num11;
										float num14 = num13 + num12;
										bool flag = num14 == 0f;
										Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001806081F3h\"");
										if (!flag)
										{
											if (!(num8 < 0f))
											{
												float num15 = num8 * num8;
												if (!(num15 < num14))
												{
													goto IL_068c;
												}
											}
											nint num16 = (nint)typeof(Math);
											Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm10\"");
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v662 @ rcx_v17 (Il2CppClass<System.Math>)+DC]");
											if ((nint)0 <= (nint)0)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm10\"");
											}
											else
											{
												double num17 = Math.Sqrt(num14);
											}
											Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
										}
										goto IL_068c;
									}
								}
							}
						}
						else if ((object)obj._003C_003E4__this != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v366 @ rax_v10 (UnityEngine.Component)+20]");
							if ((nint)0 != 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v366 @ rax_v10 (UnityEngine.Component)+20]");
								((Rigidbody)0).isKinematic = false;
								CameraTargetMover cameraTargetMover6 = obj._003C_003E4__this;
								if ((object)obj._003C_003E4__this != null)
								{
									cameraTargetMover6.IsActive__BackingField = _003CwasActive_003E5__2;
									goto IL_05cc;
								}
							}
						}
					}
				}
				goto IL_05be;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			void IEnumerator.Reset()
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				NotSupportedException ex = new NotSupportedException();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				throw ex;
			}
		}

		public CameraTargetMover _003C_003E4__this;

		public Vector3 targetPosition;

		public float speed;

		internal IEnumerator _003CMoveToWithSpeed_003Eg__Movement_007C0()
		{
			_003C_003CMoveToWithSpeed_003Eg__Movement_007C0_003Ed obj = new _003C_003CMoveToWithSpeed_003Eg__Movement_007C0_003Ed(0);
			obj._003C_003E1__state = 0;
			obj._003C_003E4__this = this;
			return obj;
		}
	}

	private Rigidbody rigidbody;

	private ICameraService cameraService;

	private IInputService inputService;

	private Coroutine movement;

	private bool IsActive__BackingField = true;

	public bool IsActive
	{
		get
		{
			return IsActive__BackingField;
		}
		private set
		{
			IsActive__BackingField = value;
		}
	}

	private void Construct(ICameraService cameraService, IInputService inputService)
	{
		this.inputService = inputService;
		this.cameraService = cameraService;
	}

	private unsafe void Update()
	{
		//IL_001c: Expected I, but got Obj
		//IL_0054: Expected Obj, but got I
		//IL_005d: Expected Obj, but got I4
		//IL_01d3: Expected Obj, but got I
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected Obj, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0100: Expected I, but got Obj
		//IL_0138: Expected Obj, but got I
		//IL_0141: Expected Obj, but got I4
		//IL_01ab: Expected VT, but got Ref
		//IL_0224: Expected Obj, but got I
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected Obj, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected Obj, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		if (!IsActive__BackingField)
		{
			return;
		}
		IInputService inputService = this.inputService;
		nint num = (nint)inputService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0094;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v314 @ r8_v15+v317 @ rax_v29*8]");
			if (0 == (nint)typeof(IInputService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0094;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v314 @ r8_v15+8+v375 @ rcx_v20*8]");
		object obj6 = (nint)0 + (nint)5;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00a3;
		IL_0178:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0187;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00a3;
		IL_00a3:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v372 @ rax_v5] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v6+23]");
		if ((nint)0 != 0)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		IInputService inputService2 = this.inputService;
		nint num2 = (nint)inputService2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v178 @ r9_v6 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0178;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v178 @ r9_v6 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v430 @ r8_v12+v435 @ rax_v18*8]");
			if (0 == (nint)typeof(IInputService))
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v178 @ r9_v6 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_0178;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v430 @ r8_v12+8+v489 @ rcx_v15*8]");
		object obj15 = (nint)0 + (nint)8;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num2;
		goto IL_0187;
		IL_0187:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v486 @ rax_v10] (should have been resolved before IL gen)");
		object obj19 = default;
		rigidbody.AddForce((Vector3)(&obj19));
	}

	public unsafe void MoveToWithTime(Vector3 targetPosition, float duration)
	{
		//IL_0021: Expected VT, but got F4
		//IL_0041: Invalid comparison between I4 and F4
		//IL_00c7: Expected VT, but got Ref
		_003C_003Ec__DisplayClass10_0 obj = new _003C_003Ec__DisplayClass10_0();
		obj._003C_003E4__this = this;
		obj.targetPosition = (Vector3)targetPosition.x;
		_ = targetPosition.z;
		obj.duration = duration;
		if (0f < duration)
		{
			if (movement != null)
			{
				StopCoroutine(movement);
			}
			_003C_003Ec__DisplayClass10_0._003C_003CMoveToWithTime_003Eg__Movement_007C0_003Ed obj2 = new _003C_003Ec__DisplayClass10_0._003C_003CMoveToWithTime_003Eg__Movement_007C0_003Ed(0);
			obj2._003C_003E1__state = 0;
			obj2._003C_003E4__this = obj;
			Coroutine coroutine = StartCoroutine(obj2);
			movement = coroutine;
		}
		else
		{
			Transform transform = base.transform;
			object obj3 = default;
			transform.position = (Vector3)(&obj3);
		}
	}

	public void MoveToWithSpeed(Vector3 targetPosition, float speed)
	{
		//IL_0021: Expected VT, but got F4
		_003C_003Ec__DisplayClass11_0 obj = new _003C_003Ec__DisplayClass11_0();
		obj._003C_003E4__this = this;
		obj.targetPosition = (Vector3)targetPosition.x;
		_ = targetPosition.z;
		obj.speed = speed;
		if (movement != null)
		{
			StopCoroutine(movement);
		}
		_003C_003Ec__DisplayClass11_0._003C_003CMoveToWithSpeed_003Eg__Movement_007C0_003Ed obj2 = new _003C_003Ec__DisplayClass11_0._003C_003CMoveToWithSpeed_003Eg__Movement_007C0_003Ed(0);
		obj2._003C_003E1__state = 0;
		obj2._003C_003E4__this = obj;
		Coroutine coroutine = StartCoroutine(obj2);
		movement = coroutine;
	}

	private void StopMoveTo()
	{
		if (movement != null)
		{
			StopCoroutine(movement);
		}
	}

	public void Activate()
	{
		IsActive__BackingField = true;
	}

	public void Deactivate()
	{
		IsActive__BackingField = false;
	}
}
