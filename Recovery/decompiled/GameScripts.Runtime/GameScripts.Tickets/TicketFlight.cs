using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Effects;
using UnityEngine;

namespace GameScripts.Tickets;

public class TicketFlight : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public TicketFlight _003C_003E4__this;

		public Vector3 startPosition;

		public Vector3 apex;

		public Quaternion startRotation;

		public Transform target;

		internal unsafe void _003CFlyTo_003Eb__0(float progress)
		{
			//IL_001f: Expected VT, but got Ref
			//IL_001f: Expected VT, but got Ref
			object obj = default;
			object obj2 = default;
			Quaternion quaternion = default;
			Transform transform = default;
			_003C_003E4__this.PlaceOnArc(progress, (Vector3)(&obj), (Vector3)(&obj2), quaternion, transform);
		}

		internal bool _003CFlyTo_003Eb__1()
		{
			//IL_004e: Expected I4, but got Obj
			TicketFlight ticketFlight = _003C_003E4__this;
			if ((object)_003C_003E4__this != null)
			{
				return TweenExtensions.IsActive(ticketFlight.move);
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CFlyTo_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TicketFlight _003C_003E4__this;

		public Transform target;

		public Transform newParent;

		public float duration;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0032: Expected F4, but got I4
			//IL_03cc: Expected Obj, but got I
			//IL_0089: Expected Obj, but got I
			//IL_03ec: Expected Obj, but got I
			//IL_03fb: Expected I4, but got I8
			//IL_04f3: Invalid comparison between VT and I4
			//IL_00b6: Expected Obj, but got I
			//IL_016b: Expected VT, but got F4
			//IL_01a6: Expected VT, but got F4
			//IL_01cb: Expected I, but got Obj
			//IL_01db: Expected Obj, but got I
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Expected Obj, but got Unknown
			//IL_0222: Expected Obj, but got I
			//IL_0259: Expected Obj, but got I
			//IL_0274: Expected Obj, but got I
			//IL_028a: Expected Obj, but got I
			//IL_02c5: Expected Obj, but got I
			//IL_0463: Invalid comparison between VT and I4
			Component component = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				float num = 0f;
				UniTask.Awaiter awaiter2 = _003C_003Eu__1;
			}
			else
			{
				_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass13_0();
				CS_0024_003C_003E8__locals9._003C_003E4__this = _003C_003E4__this;
				CS_0024_003C_003E8__locals9.target = target;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rdi_v1 (UnityEngine.Component)+48]");
				Ticket ticket;
				if ((bool)(UnityEngine.Object)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rdi_v1 (UnityEngine.Component)+48]");
					ticket = (Ticket)0;
				}
				else
				{
					Ticket component2 = component.GetComponent<Ticket>();
					ticket = component2;
				}
				if (ticket.bringUp != null)
				{
					TweenExtensions.Kill(ticket.bringUp);
				}
				Transform transform = component.transform;
				transform.SetParent(newParent, worldPositionStays: true);
				Transform transform2 = component.transform;
				Vector3 position = transform2.position;
				CS_0024_003C_003E8__locals9.startPosition = (Vector3)position.x;
				_ = position.z;
				Transform transform3 = component.transform;
				CS_0024_003C_003E8__locals9.startRotation = (Quaternion)transform3.rotation.x;
				Vector3 position2 = CS_0024_003C_003E8__locals9.target.position;
				nint num2 = (nint)typeof(Vector3);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v612 @ rax_v55 (Il2CppClass<UnityEngine.Vector3>)+98]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rax_v38 (GameScripts.Tickets.TicketFlight+<>c__DisplayClass13_0)+20]");
				object obj2 = 0 + position2.z;
				float num3 = (float)obj2 * 0.5f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v940 @ rcx_v40+20]");
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rdi_v1 (UnityEngine.Component)+38]");
				object obj3 = num4 * 0;
				float num5 = num3 + (float)obj3;
				Vector3 apex = default;
				CS_0024_003C_003E8__locals9.apex = apex;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rdi_v1 (UnityEngine.Component)+20]");
				((TrailRenderer)0).Clear();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rdi_v1 (UnityEngine.Component)+20]");
				((TrailRenderer)0).emitting = true;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rdi_v1 (UnityEngine.Component)+28]");
				((ParticleSystem)0).Play();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rdi_v1 (UnityEngine.Component)+50]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rdi_v1 (UnityEngine.Component)+50]");
					TweenExtensions.Kill((Tween)0);
				}
				TweenCallback<float> onVirtualUpdate = (float progress) =>
				{
					//IL_001f: Expected VT, but got Ref
					//IL_001f: Expected VT, but got Ref
					object obj5 = default;
					object obj6 = default;
					Quaternion startRotation = default;
					Transform transform4 = default;
					CS_0024_003C_003E8__locals9._003C_003E4__this.PlaceOnArc(progress, (Vector3)(&obj5), (Vector3)(&obj6), startRotation, transform4);
				};
				Tweener tweener = DOVirtual.Float(0f, 1f, duration, onVirtualUpdate);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				GameObject gameObject = component.gameObject;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
				Func<bool> predicate = () =>
				{
					//IL_004e: Expected I4, but got Obj
					TicketFlight ticketFlight = CS_0024_003C_003E8__locals9._003C_003E4__this;
					if ((object)CS_0024_003C_003E8__locals9._003C_003E4__this == null)
					{
						NullReferenceException ex = new NullReferenceException();
						return (byte)(int)ex != 0;
					}
					return TweenExtensions.IsActive(ticketFlight.move);
				};
				bool cancelImmediately = default;
				UniTask uniTask = UniTask.WaitWhile(predicate, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj4 = default;
				bool flag = obj4 == null;
				float num = 1f;
				UniTask.Awaiter awaiter2 = default;
				UniTask.Awaiter awaiter = awaiter2;
				if (flag)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter2;
					nint num6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ rbx_v17 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CFlyTo_003Ed__13>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CFlyTo_003Ed__13, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rdi_v1 (UnityEngine.Component)+20]");
			((TrailRenderer)0).emitting = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rdi_v1 (UnityEngine.Component)+28]");
			((ParticleSystem)0).Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_000b: Expected Obj, but got Ref
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CSlideTo_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TicketFlight _003C_003E4__this;

		public Transform target;

		public float duration;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0073: Expected Obj, but got I
			//IL_01ef: Expected I4, but got I8
			//IL_00c0: Expected VT, but got Ref
			//IL_02e2: Invalid comparison between VT and I4
			//IL_011e: Expected VT, but got Ref
			//IL_0257: Invalid comparison between VT and I4
			Component CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask.Awaiter awaiter2 = _003C_003Eu__1;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rbx_v1 (UnityEngine.Component)+50]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rbx_v1 (UnityEngine.Component)+50]");
					TweenExtensions.Kill((Tween)0);
				}
				Sequence s = DOTween.Sequence();
				Transform transform = CS_0024_003C_003E8__locals4.transform;
				Vector3 position = target.position;
				float num = default;
				TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOMove(transform, (Vector3)(&num), duration);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				Tween t = default;
				Sequence s2 = TweenSettingsExtensions.Join(s, t);
				Transform transform2 = CS_0024_003C_003E8__locals4.transform;
				Quaternion rotation = target.rotation;
				float num2 = default;
				TweenerCore<Quaternion, Quaternion, NoOptions> tweenerCore2 = ShortcutExtensions.DORotateQuaternion(transform2, (Quaternion)(&num2), duration);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				Tween t2 = default;
				Sequence sequence = TweenSettingsExtensions.Join(s2, t2);
				GameObject gameObject = CS_0024_003C_003E8__locals4.gameObject;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
				Func<bool> predicate = () => TweenExtensions.IsActive(((TicketFlight)CS_0024_003C_003E8__locals4).move);
				bool cancelImmediately = default;
				UniTask uniTask = UniTask.WaitWhile(predicate, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj = default;
				bool flag = obj == null;
				UniTask.Awaiter awaiter2 = default;
				UniTask.Awaiter awaiter = awaiter2;
				if (flag)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter2;
					nint num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ rbx_v9 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSlideTo_003Ed__14>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CSlideTo_003Ed__14, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_000b: Expected Obj, but got Ref
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private TrailRenderer trail;

	private ParticleSystem glitter;

	private ParticlesBoxCollision glitterCollision;

	private float arcHeight = 0.35f;

	private float rollDegrees = 60f;

	private Ease flightEase = Ease.InOutSine;

	private Ease slideEase = Ease.InQuad;

	private Ticket ticket;

	private Tween move;

	private Ticket Ticket
	{
		get
		{
			if ((bool)ticket)
			{
				return ticket;
			}
			return ticket = GetComponent<Ticket>();
		}
	}

	private void Awake()
	{
		ParticlesBoxCollision particlesBoxCollision = glitterCollision;
		BoxCollider component = GetComponent<BoxCollider>();
		particlesBoxCollision.box = component;
	}

	private void OnDestroy()
	{
		if (move != null)
		{
			TweenExtensions.Kill(move);
		}
	}

	public unsafe UniTask FlyTo(Transform target, Transform newParent, float duration, CancellationToken cancellationToken)
	{
		//IL_004c: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CFlyTo_003Ed__13 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	public unsafe UniTask SlideTo(Transform target, float duration, CancellationToken cancellationToken)
	{
		//IL_0052: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CSlideTo_003Ed__14 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private unsafe void PlaceOnArc(float progress, Vector3 start, Vector3 apex, Quaternion startRotation, Transform target)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_00d9: Expected Obj, but got I
		//IL_0149: Expected Obj, but got I
		//IL_0183: Invalid comparison between VT and F4
		//IL_01c4: Expected I, but got Obj
		//IL_01d4: Expected Obj, but got I
		//IL_01e5: Expected F4, but got I
		//IL_045c: Expected Obj, but got I
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Expected Ref, but got Unknown
		//IL_025d: Expected Obj, but got VT
		//IL_026a: Expected Obj, but got VT
		//IL_0277: Expected Obj, but got VT
		//IL_0293: Expected Obj, but got VT
		//IL_02af: Expected Obj, but got VT
		//IL_0341: Expected Obj, but got VT
		//IL_034e: Expected Obj, but got VT
		//IL_036d: Expected Obj, but got VT
		//IL_03cf: Expected Obj, but got VT
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Expected VT, but got Unknown
		//IL_0419: Expected VT, but got Ref
		object obj2 = default;
		object obj = obj2 - 71;
		float num = 1f - progress;
		float num2 = num * num;
		float num3 = num + num;
		float num4 = num2 * start.z;
		float num5 = num3 * progress;
		float num6 = num5 * apex.z;
		float num7 = num6 + num4;
		Vector3 vector = default;
		float num8 = num2 * (float)vector;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rbp_v1+77]");
		Vector3 position = ((Transform)0).position;
		float num9 = progress * progress;
		_ = position.x;
		float num10 = num9 * position.z;
		float num11 = progress * (float)Math.PI;
		float num12 = num10 + num7;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BEA40");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rbp_v1+77]");
		float num13 = ((Transform)0).position.z - start.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		if (vector > (object)1E-05f)
		{
			float num14 = num13 / (float)vector;
			float num15 = num14;
		}
		else
		{
			nint num16 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v309 @ rax_v14 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v310 @ rcx_v12+8]");
			float num15 = 0f;
		}
		float angle = num11 * rollDegrees;
		Vector3 axis = default;
		Quaternion quaternion = Quaternion.Internal_AngleAxis(angle, ref axis);
		Transform transform = base.transform;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rbp_v1+77]");
		Quaternion rotation = ((Transform)0).rotation;
		ref Quaternion b = ref *(Quaternion*)(obj - 113);
		_ = rotation.x;
		Quaternion a = default;
		Quaternion quaternion2 = Quaternion.Internal_Slerp(ref a, ref b, progress);
		float num17 = (float)vector * quaternion2.x;
		float num18 = quaternion.x * (float)vector;
		float num19 = num18 + num17;
		object obj4 = vector * vector;
		object obj5 = vector * vector;
		object obj6 = vector * vector;
		float num20 = num19 + (float)obj5;
		object obj7 = vector * vector;
		float num21 = num20 - (float)obj7;
		object obj8 = vector * vector;
		object obj9 = obj4 + obj8;
		float num22 = quaternion.x * (float)vector;
		float num23 = (float)vector * quaternion2.x;
		float num24 = (float)obj9 + num23;
		float num25 = quaternion.x * (float)vector;
		float num26 = quaternion.x * quaternion2.x;
		float num27 = num24 - num22;
		object obj10 = vector * vector;
		object obj11 = vector * vector;
		object obj12 = obj6 + obj10;
		object obj13 = vector * vector;
		float num28 = (float)vector * quaternion2.x;
		float num29 = (float)obj11 - num26;
		float num30 = (float)obj12 + num25;
		float num31 = num30 - num28;
		float num32 = num29 - (float)obj13;
		object obj14 = vector * vector;
		float num33 = num32 - (float)obj14;
		Quaternion rotation2 = (Quaternion)(obj - 113);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rbp_v1-71]");
		_ = 0;
		float num34 = default;
		transform.SetPositionAndRotation((Vector3)(&num34), rotation2);
	}

	private bool _003CSlideTo_003Eb__14_0()
	{
		return TweenExtensions.IsActive(move);
	}
}
