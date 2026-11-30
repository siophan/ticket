using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using GameScripts.Vaults;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

namespace GameScripts.TicketPiles;

public class TicketPileCore : MonoBehaviour, IInjectable
{
	internal struct SlideModelsJob : IJobParallelForTransform
	{
		public NativeArray<Vector3> Rests;

		public NativeArray<Vector3> Drops;

		public float Shift;

		public unsafe void Execute(int index, TransformAccess model)
		{
			//IL_0009: Expected Ref, but got VT
			//IL_0037: Expected VT, but got Ref
			//IL_0037: Expected Ref, but got VT
			if (((TransformAccess*)model)->isValid)
			{
				object obj = default;
				((TransformAccess*)model)->localPosition = (Vector3)(&obj);
			}
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Comparison<PileTicket> _003C_003E9__98_0;

		public static Comparison<PileTicket> _003C_003E9__106_0;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.TicketPiles.TicketPileCore+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal int _003CFindCardsRestingOnCone_003Eb__98_0(PileTicket card, PileTicket other)
		{
			//IL_0082: Expected I4, but got Obj
			if ((object)card != null)
			{
				Vector3 centre = card.Centre;
				float num = default;
				if ((object)other != null)
				{
					return num.CompareTo(other.Centre.y);
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}

		internal int _003CFindCarriedCards_003Eb__106_0(PileTicket card, PileTicket other)
		{
			//IL_0082: Expected I4, but got Obj
			if ((object)card != null)
			{
				Vector3 centre = card.Centre;
				float num = default;
				if ((object)other != null)
				{
					return num.CompareTo(other.Centre.y);
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CLandCarriedCards_003Ed__123 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TicketPileCore _003C_003E4__this;

		public Vector3 drop;

		public CancellationToken cancellationToken;

		private int _003Clanded_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0082: Expected Obj, but got I4
			//IL_008b: Expected Obj, but got I4
			//IL_0094: Expected Obj, but got I4
			//IL_0035: Expected VT, but got I4
			//IL_0044: Expected I4, but got I8
			//IL_004d: Expected Obj, but got I4
			//IL_0056: Expected Obj, but got I4
			//IL_005f: Expected Obj, but got I4
			//IL_02df: Expected I4, but got I8
			//IL_03c2: Expected VT, but got Ref
			//IL_03cb: Expected Ref, but got VT
			//IL_03f3: Invalid comparison between VT and I4
			//IL_028e: Expected Obj, but got I4
			//IL_032a: Expected F8, but got VT
			//IL_0341: Expected VT, but got Ref
			//IL_0138: Expected Obj, but got I4
			//IL_01df: Expected VT, but got Ref
			//IL_01e7: Expected VT, but got F8
			//IL_0240: Expected VT, but got I4
			//IL_02b8: Expected VT, but got Ref
			//IL_02c6: Expected Ref, but got VT
			//IL_0223: Expected Obj, but got I4
			TicketPileCore ticketPileCore = _003C_003E4__this;
			object obj;
			object obj2;
			object obj3;
			UniTask.Awaiter awaiter2 = default;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				obj = 0;
				obj2 = 0;
				obj3 = 0;
				awaiter2 = _003C_003Eu__1;
				goto IL_0256;
			}
			_003Clanded_003E5__2 = 0;
			obj = 0;
			obj2 = 0;
			obj3 = 0;
			goto IL_0099;
			IL_02d0:
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_0099:
			List<PileTicket> carried = ticketPileCore.carried;
			if (_003Clanded_003E5__2 < carried._size)
			{
				double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
				double num3;
				double num4 = default;
				List<PileTicket> carried3;
				do
				{
					List<PileTicket> carried2 = ticketPileCore.carried;
					int num = carried2._size;
					int num2 = _003Clanded_003E5__2 + 250;
					if (carried2._size >= num2)
					{
						num = num2;
					}
					num3 = (double)drop;
					ticketPileCore.LandCarriedCards(_003Clanded_003E5__2, num, (Vector3)(&num4));
					_003Clanded_003E5__2 = num;
					if (obj3 == null)
					{
						obj3 = 1;
					}
					Physics.SyncTransforms();
					carried3 = ticketPileCore.carried;
					if (_003Clanded_003E5__2 >= carried3._size)
					{
						break;
					}
					num3 = Time.realtimeSinceStartupAsDouble;
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm0,xmm6\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"mulsd xmm0,xmm7\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm8,xmm0\"");
				}
				while (_003Clanded_003E5__2 > carried3._size);
				List<PileTicket> carried4 = ticketPileCore.carried;
				bool flag = _003Clanded_003E5__2 >= carried4._size;
				Vector3 vector = (Vector3)(&num4);
				UniTask.Awaiter awaiter = (UniTask.Awaiter)num3;
				if (!flag)
				{
					if (obj2 == null)
					{
						obj2 = 1;
					}
					UniTask uniTask = UniTask.NextFrame(this.cancellationToken);
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
					object obj4 = default;
					bool flag2 = obj4 == null;
					vector = (Vector3)0;
					awaiter = awaiter;
					if (!flag2)
					{
						goto IL_0256;
					}
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
			}
			goto IL_02d0;
			IL_0256:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			if (obj == null)
			{
				obj = 1;
			}
			CancellationToken cancellationToken = (CancellationToken)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			if (!((CancellationToken*)cancellationToken)->IsCancellationRequested)
			{
				goto IL_0099;
			}
			goto IL_02d0;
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
	private struct _003CSink_003Ed__121 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TicketPileCore _003C_003E4__this;

		public float distance;

		public CancellationToken cancellationToken;

		private TaskAwaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private unsafe void MoveNext()
		{
			//IL_0039: Expected VT, but got I4
			//IL_0048: Expected I4, but got I8
			//IL_0055: Expected Obj, but got I8
			//IL_008f: Expected VT, but got I4
			//IL_009e: Expected I4, but got I8
			//IL_00a7: Expected Obj, but got I4
			//IL_00b0: Expected F4, but got I4
			//IL_00c4: Expected F4, but got VT
			//IL_00d1: Expected Obj, but got I8
			//IL_0176: Expected Obj, but got I
			//IL_030d: Expected VT, but got Ref
			//IL_0316: Expected Ref, but got VT
			//IL_00e6: Expected VT, but got Ref
			//IL_00ef: Expected Ref, but got VT
			//IL_01d4: Expected F4, but got I
			//IL_0b21: Expected I4, but got I8
			//IL_0ad3: Invalid comparison between VT and I4
			//IL_0205: Expected Obj, but got I
			//IL_0aa8: Expected Obj, but got VT
			//IL_03ba: Expected VT, but got Ref
			//IL_03f4: Expected Obj, but got I
			//IL_041b: Expected Obj, but got I
			//IL_043f: Expected Obj, but got I
			//IL_045e: Expected Obj, but got I
			//IL_02d2: Expected F4, but got I
			//IL_02e5: Expected F4, but got I4
			//IL_047e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0483: Expected Obj, but got Unknown
			//IL_07c3: Invalid comparison between VT and I4
			//IL_07d4: Expected Obj, but got I
			//IL_04b5: Expected VT, but got I
			//IL_0811: Invalid comparison between VT and I4
			//IL_07b3: Expected I, but got Obj
			//IL_0916: Expected VT, but got Obj
			//IL_04f2: Expected VT, but got I
			//IL_0801: Expected Obj, but got Ref
			//IL_0879: Expected VT, but got Ref
			//IL_0a0f: Invalid comparison between VT and I4
			//IL_0a2e: Expected Obj, but got I4
			//IL_0a37: Expected F4, but got I4
			//IL_0a40: Expected F4, but got I4
			//IL_056f: Expected Obj, but got I4
			//IL_0578: Expected F4, but got I4
			//IL_0581: Expected F4, but got I4
			//IL_05fb: Invalid comparison between VT and I4
			//IL_0649: Invalid comparison between VT and I4
			//IL_05eb: Expected I, but got Obj
			//IL_0a80: Expected VT, but got Ref
			//IL_06ae: Expected VT, but got Ref
			TicketPileCore ticketPileCore = _003C_003E4__this;
			if (_003C_003E1__state > 1)
			{
				ticketPileCore.IsSinking__BackingField = true;
			}
			object obj = default;
			TaskAwaiter taskAwaiter = default;
			object obj2;
			UniTask.Awaiter awaiter = default;
			Component component = default;
			CancellationToken cancellationToken;
			if (obj == null)
			{
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				obj = 4294967295L;
				taskAwaiter = _003C_003Eu__1;
			}
			else
			{
				float num;
				float num2;
				if ((nint)obj == 1)
				{
					_003C_003Eu__2 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					obj2 = 0;
					num = 0f;
					awaiter = _003C_003Eu__2;
					num2 = (float)_003C_003Eu__2;
					obj = 4294967295L;
					goto IL_0a4e;
				}
				if ((object)component == null)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_20_v3 (UnityEngine.Component)+A8]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_20_v3 (UnityEngine.Component)+A8]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				TweenCallback<float> onVirtualUpdate = ((TicketPileCore)component).MoveModels;
				float to = distance;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ rax_v73+1C]");
				Tweener tweener = DOVirtual.Float(0f, to, 0f, onVirtualUpdate);
				if ((object)component == null)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_20_v3 (UnityEngine.Component)+A8]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_20_v3 (UnityEngine.Component)+A8]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				if ((object)component == null)
				{
					throw new NullReferenceException();
				}
				GameObject gameObject = component.gameObject;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
				Tween t = default;
				Task task = DOTweenModuleUnityVersion.AsyncWaitForCompletion(t);
				if (task == null)
				{
					throw new NullReferenceException();
				}
				TaskAwaiter awaiter2 = task.GetAwaiter();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDD0");
				object obj5 = default;
				bool flag = obj5 == null;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ rax_v73+1C]");
				float num3 = 0f;
				num = distance;
				num2 = 0f;
				if (flag)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = taskAwaiter;
					nint num4 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					nint num5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1343 @ rbx_v12 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
						num4 = (nint)typeof(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise);
					}
					bool flag2 = _003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0;
					Component component2 = (Component)num4;
					if (!flag2)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSink_003Ed__121>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CSink_003Ed__121, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						component2 = (Component)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
					}
					if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						Action continuation = default;
						taskAwaiter.UnsafeOnCompleted(continuation);
						if (0 < 0)
						{
							bool flag3 = (object)component == null;
							cancellationToken = (CancellationToken)(&taskAwaiter);
							if (flag3)
							{
								throw new NullReferenceException();
							}
							_ = 0;
						}
						return;
					}
					cancellationToken = (CancellationToken)component2;
					throw new NullReferenceException();
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181BC2410");
			cancellationToken = (CancellationToken)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			CancellationToken cancellationToken2;
			if (!((CancellationToken*)cancellationToken)->IsCancellationRequested)
			{
				object obj6 = default;
				float num6 = (float)obj6 * distance;
				bool flag4 = (object)component == null;
				Component component2 = component;
				if (!flag4)
				{
					Transform transform = component.transform;
					bool flag5 = (object)transform == null;
					component2 = component;
					if (!flag5)
					{
						Vector3 position = transform.position;
						float num3 = (float)obj6 + num6;
						object obj7 = default;
						transform.position = (Vector3)(&obj7);
						bool flag6 = (object)component == null;
						component2 = transform;
						if (!flag6)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_20_v3 (UnityEngine.Component)+30]");
							TicketPileCoreLining ticketPileCoreLining = (TicketPileCoreLining)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_20_v3 (UnityEngine.Component)+30]");
							bool flag7 = (nint)0 == 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_20_v3 (UnityEngine.Component)+30]");
							component2 = (Component)0;
							if (!flag7)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_20_v3 (UnityEngine.Component)+30]");
								((TicketPileCoreLining)0).Lower(0f);
								bool flag8 = (object)component == null;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_20_v3 (UnityEngine.Component)+30]");
								component2 = (Component)0;
								if (!flag8)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_20_v3 (UnityEngine.Component)+E4]");
									object obj8 = 0 + distance;
									if ((object)component != null)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_20_v3 (UnityEngine.Component)+F8]");
										cancellationToken2 = (CancellationToken)0;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_20_v3 (UnityEngine.Component)+F8]");
										bool flag9 = (nint)0 == 0;
										Component component3 = component;
										if (!flag9)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v764 @ rcx_v2 (System.Threading.CancellationToken)+40]");
											cancellationToken2 = (CancellationToken)0;
											Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v764 @ rcx_v2 (System.Threading.CancellationToken)+18] (should have been resolved before IL gen)");
											component3 = component;
										}
										if ((object)component3 != null)
										{
											_003CLandCarriedCards_003Ed__123 obj9 = default;
											obj9.MoveNext();
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
											bool flag10 = awaiter == (UniTask.Awaiter)(object)0;
											object obj10 = obj6;
											UniTask.Awaiter awaiter3 = awaiter;
											obj2 = 1;
											float num = 0f;
											float num2 = 0f;
											if (!flag10)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
												Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
												object obj11 = default;
												bool flag11 = obj11 != null;
												obj10 = obj6;
												awaiter3 = awaiter;
												obj2 = 1;
												num = 0f;
												num2 = 0f;
												if (!flag11)
												{
													_003C_003E1__state = 1;
													_003C_003Eu__2 = awaiter;
													nint num7 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
													nint num8 = 0;
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ rbx_v9 (Il2CppMethodInfo)+38]");
													if ((nint)0 == 0)
													{
														num7 = (nint)typeof(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise);
													}
													bool flag12 = _003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0;
													ref _003CSink_003Ed__121 reference = ref *(_003CSink_003Ed__121*)num7;
													if (!flag12)
													{
														Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSink_003Ed__121>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CSink_003Ed__121, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
														reference = ref this;
													}
													if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
													{
														Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
														Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
														if (1 < 0)
														{
															bool flag13 = (object)component == null;
															cancellationToken2 = (CancellationToken)(&awaiter);
															if (flag13)
															{
																throw new NullReferenceException();
															}
															_ = 0;
														}
														return;
													}
													cancellationToken2 = (CancellationToken)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
													throw new NullReferenceException();
												}
											}
											goto IL_0a4e;
										}
										throw new NullReferenceException();
									}
									component2 = ticketPileCoreLining;
									throw new NullReferenceException();
								}
								throw new NullReferenceException();
							}
							throw new NullReferenceException();
						}
						throw new NullReferenceException();
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
			}
			if ((nint)obj < 0)
			{
				if ((object)component == null)
				{
					throw new NullReferenceException();
				}
				_ = 0;
			}
			goto IL_0b12;
			IL_0b12:
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_0a4e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			if (obj2 == null)
			{
			}
			cancellationToken2 = (CancellationToken)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			if (!((CancellationToken*)cancellationToken2)->IsCancellationRequested)
			{
				if ((nint)obj < 0)
				{
					if ((object)component == null)
					{
						throw new NullReferenceException();
					}
					_ = 0;
				}
				((TicketPileCore)component).LookAgainAtCardsChangedWhileSinking();
				((TicketPileCore)component).ReturnCardsGoneUnder();
				((TicketPileCore)component).SettleLeaningCards();
			}
			else if ((nint)obj < 0)
			{
				if ((object)component == null)
				{
					TicketPileCoreLining ticketPileCoreLining = (TicketPileCoreLining)cancellationToken2;
					throw new NullReferenceException();
				}
				_ = 0;
			}
			goto IL_0b12;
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
	private struct _003CWaitForFallsToEnd_003Ed__120 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TicketPileCore _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask<int>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0032: Expected VT, but got I4
			//IL_04e1: Invalid comparison between VT and I4
			//IL_04cd: Expected I4, but got I8
			//IL_0172: Expected Obj, but got I
			//IL_0513: Invalid comparison between VT and I4
			//IL_0047: Expected Obj, but got I
			//IL_008e: Expected Obj, but got I
			//IL_00a4: Expected Obj, but got I
			//IL_00be: Expected Obj, but got I4
			//IL_018d: Expected F8, but got I
			//IL_01ac: Expected VT, but got I4
			//IL_01c8: Expected Obj, but got Ref
			//IL_01ef: Expected Obj, but got I
			//IL_0236: Expected Obj, but got I
			//IL_023f: Invalid comparison between VT and I4
			//IL_0253: Expected I, but got Obj
			//IL_025c: Expected VT, but got I4
			//IL_0282: Expected Obj, but got I
			//IL_02df: Expected Obj, but got I
			//IL_02f9: Expected Obj, but got I4
			//IL_0344: Expected I4, but got Obj
			//IL_03bc: Invalid comparison between VT and I4
			//IL_0412: Expected Obj, but got I
			//IL_0503: Expected I, but got Obj
			//IL_0537: Expected Obj, but got I
			//IL_0547: Expected Obj, but got I
			//IL_0436: Expected Obj, but got I
			//IL_044c: Expected Obj, but got I
			//IL_0466: Expected Obj, but got I4
			object obj = _003C_003E4__this;
			UniTask<int>.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask<int>.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask<int>.Awaiter awaiter2 = (UniTask<int>.Awaiter)0;
			}
			else
			{
				UniTask[] array = new UniTask[2];
				Func<bool> func = _003C_003E4__this.IsRoomStill;
				bool flag = default;
				_ = UniTask.WaitUntil(func, PlayerLoopTiming.Update, cancellationToken, flag).source;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r14_v1 (System.Object)+A8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v473 @ rax_v32+24]");
				TimeSpan delayTimeSpan = TimeSpan.FromSeconds(0.0);
				bool cancelImmediately = default;
				_ = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, (CancellationToken)flag, cancelImmediately).source;
				UniTask<int>.Awaiter awaiter3 = default;
				UniTask<int> uniTask = UniTask.WhenAny((UniTask[])(&awaiter3));
				UniTask<int>.Awaiter awaiter2 = (UniTask<int>.Awaiter)uniTask;
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v579 @ rcx_v28 (Il2CppMethodInfo)+38]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v579 @ rcx_v28 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rax_v40+18]");
				object obj4 = 0;
				bool flag2 = awaiter3 == (UniTask<int>.Awaiter)(object)0;
				PlayerLoopTiming playerLoopTiming = PlayerLoopTiming.Update;
				nint num2 = unchecked((nint)null);
				UniTask<int>.Awaiter awaiter4 = (UniTask<int>.Awaiter)0;
				awaiter = awaiter3;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rcx_v29+38]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rcx_v29+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v605 @ rax_v42+28]");
					nint num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v618 @ rax_v44 (Il2CppMethodInfo)+12D]");
					object obj6 = (nint)0 & (nint)1;
					bool flag3 = obj6 == null;
					object obj7 = !flag3;
					if (obj7 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r15d,xmm6,6\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					int num4 = default;
					bool flag4 = num4 != 0;
					playerLoopTiming = (PlayerLoopTiming)func;
					num2 = num3;
					awaiter4 = awaiter3;
					awaiter = awaiter3;
					if (!flag4)
					{
						_003C_003E1__state = num4;
						_003C_003Eu__1 = awaiter3;
						nint num5 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ rbx_v8 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CWaitForFallsToEnd_003Ed__120>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CWaitForFallsToEnd_003Ed__120, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						nint num6 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v707 @ rcx_v36 (Il2CppMethodRgctx<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder::AwaitUnsafeOnCompleted>)+18]");
						object obj8 = 0;
						nint num7 = (nint)typeof(Cysharp.Threading.Tasks.AwaiterActions);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v737 @ rax_v52 (Il2CppClass<Cysharp.Threading.Tasks.AwaiterActions>)+98]");
						object obj9 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rbx_v9+38]");
						object obj10 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rbx_v9+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v752 @ rax_v55+40]");
						object obj11 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v758 @ rax_v57+12D]");
						object obj12 = (nint)0 & (nint)1;
						bool flag5 = obj12 == null;
						object obj13 = !flag5;
						if (obj13 == null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014D90");
						return;
					}
				}
			}
			nint num8 = 0;
			if (awaiter != (UniTask<int>.Awaiter)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rcx_v3 (Il2CppMethodInfo)+38]");
				object obj14 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rcx_v3 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ rax_v9+40]");
				object obj15 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ rax_v11+12D]");
				object obj16 = (nint)0 & (nint)1;
				bool flag6 = obj16 == null;
				object obj17 = !flag6;
				if (obj17 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,6\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
			}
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
	private struct _003CWatch_003Ed__119 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public TicketPileCore _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0149: Expected Obj, but got I4
			//IL_0152: Expected Obj, but got I4
			//IL_0021: Expected VT, but got I4
			//IL_0030: Expected I4, but got I8
			//IL_0039: Expected Obj, but got I4
			//IL_0042: Expected Obj, but got I4
			//IL_004b: Expected VT, but got I4
			//IL_0055: Expected F4, but got VT
			//IL_016b: Expected VT, but got I4
			//IL_017a: Expected I4, but got I8
			//IL_0183: Expected Obj, but got I4
			//IL_018c: Expected Obj, but got I4
			//IL_0195: Expected VT, but got I4
			//IL_019f: Expected F4, but got VT
			//IL_0260: Invalid comparison between F4 and I4
			//IL_0621: Expected VT, but got Ref
			//IL_062a: Expected Ref, but got VT
			//IL_0647: Expected VT, but got Ref
			//IL_0650: Expected Ref, but got VT
			//IL_067c: Expected I4, but got I8
			//IL_0068: Expected Obj, but got I4
			//IL_077e: Invalid comparison between VT and I4
			//IL_0240: Invalid comparison between F4 and I4
			//IL_01b2: Expected Obj, but got I4
			//IL_05e4: Expected VT, but got I4
			//IL_02bd: Expected Obj, but got I4
			//IL_0694: Invalid comparison between VT and I4
			//IL_06ab: Expected VT, but got I4
			//IL_06b4: Expected F4, but got I4
			//IL_045d: Expected F4, but got I4
			//IL_0440: Invalid comparison between F4 and I4
			//IL_02fe: Expected VT, but got I4
			//IL_0307: Expected F4, but got I4
			//IL_071b: Invalid comparison between VT and I4
			//IL_0732: Expected VT, but got I4
			//IL_073b: Expected F4, but got I4
			//IL_0113: Invalid comparison between F4 and I4
			//IL_04a8: Expected Obj, but got I4
			//IL_04e9: Expected VT, but got I4
			//IL_04f2: Expected F4, but got I4
			//IL_0368: Invalid comparison between VT and I4
			//IL_0553: Invalid comparison between VT and I4
			TicketPileCore ticketPileCore = _003C_003E4__this;
			object obj;
			object obj2;
			UniTask.Awaiter awaiter;
			float num;
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				obj = 0;
				obj2 = 0;
				awaiter = (UniTask.Awaiter)0;
				num = (float)_003C_003Eu__1;
				goto IL_06c2;
			}
			bool flag = _003C_003E1__state != 1;
			obj = 0;
			obj2 = 0;
			if (flag)
			{
				goto IL_01bc;
			}
			_003C_003Eu__1 = (UniTask.Awaiter)0;
			_003C_003E1__state = -1;
			obj = 0;
			obj2 = 0;
			awaiter = (UniTask.Awaiter)0;
			num = (float)_003C_003Eu__1;
			goto IL_0749;
			IL_01bc:
			float num2 = _003C_003E4__this.TargetDepth();
			num = num2 - ticketPileCore.SunkDepth__BackingField;
			TicketPileCoreConfig config = ticketPileCore.config;
			UniTask.Awaiter awaiter2 = default;
			UniTask.Awaiter awaiter3;
			if ((!(num < config.SinkStep__BackingField) || (ticketPileCore.cardsLeft <= 0 && num > 0f)) && num > 0f)
			{
				_003CWaitForFallsToEnd_003Ed__120 obj3 = default;
				obj3.MoveNext();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
				if (obj == null)
				{
					obj = 1;
				}
				bool flag2 = awaiter2 == (UniTask.Awaiter)(object)0;
				awaiter3 = awaiter2;
				awaiter = (UniTask.Awaiter)0;
				num = 0f;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj4 = default;
					bool flag3 = obj4 != null;
					awaiter3 = awaiter2;
					awaiter = (UniTask.Awaiter)0;
					num = 0f;
					if (!flag3)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter2;
						nint num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v787 @ rbx_v17 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CWatch_003Ed__119>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CWatch_003Ed__119, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
						return;
					}
				}
				goto IL_06c2;
			}
			_003C_003E4__this.StopWatching();
			goto IL_066d;
			IL_0712:
			bool flag4 = awaiter2 == (UniTask.Awaiter)(object)0;
			awaiter3 = awaiter2;
			awaiter = (UniTask.Awaiter)0;
			num = 0f;
			if (!flag4)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj5 = default;
				bool flag5 = obj5 != null;
				awaiter3 = awaiter2;
				awaiter = (UniTask.Awaiter)0;
				num = 0f;
				if (!flag5)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter2;
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v788 @ rbx_v5 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CWatch_003Ed__119>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CWatch_003Ed__119, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
					return;
				}
			}
			goto IL_0749;
			IL_0749:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			if (obj2 == null)
			{
				obj2 = 1;
			}
			CancellationToken cancellationToken = (CancellationToken)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			if (!((CancellationToken*)cancellationToken)->IsCancellationRequested)
			{
				goto IL_01bc;
			}
			goto IL_066d;
			IL_06c2:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			if (obj2 == null)
			{
				obj2 = 1;
			}
			CancellationToken cancellationToken2 = (CancellationToken)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			if (!((CancellationToken*)cancellationToken2)->IsCancellationRequested)
			{
				if (ticketPileCore.cardsLeft <= 0)
				{
					float num5 = _003C_003E4__this.TargetDepth();
					float num6 = num5 - ticketPileCore.SunkDepth__BackingField;
					TicketPileCoreConfig config2 = ticketPileCore.config;
					if (num6 < config2.SinkStep__BackingField && ticketPileCore.cardsLeft <= 0 && num6 > 0f)
					{
					}
				}
				else
				{
					float num7 = _003C_003E4__this.TargetDepth();
					float num8 = num7 - ticketPileCore.SunkDepth__BackingField;
					TicketPileCoreConfig config3 = ticketPileCore.config;
					if (num8 < config3.SinkStep__BackingField && (ticketPileCore.cardsLeft > 0 || !(num8 > 0f)))
					{
						num8 = 0f;
					}
					if (!(config3.SinkStep__BackingField > num8))
					{
						goto IL_0712;
					}
				}
				_003CSink_003Ed__121 obj6 = default;
				obj6.MoveNext();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
				if (obj == null)
				{
					obj = 1;
				}
				goto IL_0712;
			}
			goto IL_066d;
			IL_066d:
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskVoidMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				Action continuation = default;
				PlayerLoopHelper.AddContinuation(PlayerLoopTiming.LastPostLateUpdate, continuation);
				_003C_003Et__builder = (AsyncUniTaskVoidMethodBuilder)0;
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

	private const float LooseReach = 2.5f;

	private const float LooseRestingHeight = 0.1f;

	private const float GoingUnderDepth = 0.01f;

	private const float UnderFloorMargin = 0.005f;

	private const double LandingMillisecondsPerFrame = 2.0;

	private const int LandingBatch = 250;

	private const float SupportReach = 0.02f;

	private const float SupportInset = 0.001f;

	private const int OnConePasses = 4;

	private const int CarriedCapacity = 50000;

	private static readonly RaycastHit[] SupportHits;

	private static readonly Collider[] CardsAround;

	private float footRadius = 8.28f;

	private float height = 22.9f;

	private float roundTopRadius = 0.7f;

	private int stepCount = 38;

	private TicketPileCoreLining lining;

	private readonly Dictionary<TicketPile, bool[]> lyingOnCone;

	private readonly Dictionary<TicketPile, bool[]> startingInside;

	private readonly List<PileTicket> carried;

	private readonly Dictionary<PileTicket, int> carriedSlots;

	private readonly List<float> carriedTops;

	private TransformAccessArray carriedModels;

	private NativeList<Vector3> carriedModelRests;

	private NativeList<Vector3> carriedModelDrops;

	private readonly HashSet<PileTicket> leaning;

	private readonly List<PileTicket> settling;

	private readonly HashSet<PileTicket> changedWhileSinking;

	private readonly Stack<PileTicket> cardsToLookAt;

	private readonly List<PileTicket> goneUnder;

	private readonly Dictionary<TicketPile, List<PileTicket>> shiftedByPile;

	private TicketPileCoreConfig config;

	private TicketRoom room;

	private CodeTicketDealer codeTicketDealer;

	private MeshCollider coneCollider;

	private float floorHeight;

	private CancellationTokenSource watching;

	private int[] cardsAboveStep;

	private int cardsLeft;

	private float SunkDepth__BackingField;

	private bool IsSinking__BackingField;

	private TicketPile HiddenTickets__BackingField;

	private Action m_OnSunk;

	public float SunkDepth
	{
		get
		{
			return SunkDepth__BackingField;
		}
		private set
		{
			SunkDepth__BackingField = value;
		}
	}

	public bool IsSinking
	{
		get
		{
			return IsSinking__BackingField;
		}
		private set
		{
			IsSinking__BackingField = value;
		}
	}

	public float FloorRadius
	{
		get
		{
			//IL_005c: Invalid comparison between I4 and F4
			//IL_006b: Expected F4, but got I4
			Transform transform = base.transform;
			Vector3 position = transform.position;
			float num = floorHeight - position.y;
			float num2 = num / height;
			float num3 = 1f - num2;
			bool flag = 0f > num3;
			float num4 = 0f;
			if (!flag)
			{
				bool flag2 = !(1f > num3);
				num4 = 1f;
				if (!flag2)
				{
					num4 = num3;
				}
			}
			return num4 * footRadius;
		}
	}

	public TicketPile HiddenTickets
	{
		get
		{
			return HiddenTickets__BackingField;
		}
		private set
		{
			HiddenTickets__BackingField = value;
		}
	}

	internal float FootRadius => footRadius;

	internal float Height => height;

	internal MeshCollider ConeCollider
	{
		get
		{
			if ((bool)coneCollider)
			{
				return coneCollider;
			}
			return coneCollider = GetComponent<MeshCollider>();
		}
	}

	internal unsafe Vector3 Tip
	{
		get
		{
			//IL_0081: Expected VT, but got Obj
			//IL_0046: Expected VT, but got Ref
			//IL_0057: Expected native int or pointer, but got VT
			//IL_0069: Expected native int or pointer, but got VT
			Transform transform = base.transform;
			float slopeLength = SlopeLength;
			if ((object)transform != null)
			{
				object obj = default;
				Vector3 vector = transform.TransformPoint((Vector3)(&obj));
				Vector3 vector2 = default;
				((Vector3*)(nint)vector2)->x = vector.x;
				((Vector3*)(nint)vector2)->z = vector.z;
				return vector2;
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
	}

	internal float TopHeight
	{
		get
		{
			float slopeLength = SlopeLength;
			float num = roundTopRadius * slopeLength;
			float num2 = num / footRadius;
			float num3 = height - num2;
			return num3 + roundTopRadius;
		}
	}

	internal float RoundTopRadius => roundTopRadius;

	internal float RoundTopCentreHeight
	{
		get
		{
			float slopeLength = SlopeLength;
			float num = roundTopRadius * slopeLength;
			float num2 = num / footRadius;
			return height - num2;
		}
	}

	internal float RoundTopMeetsSlope
	{
		get
		{
			float slopeLength = SlopeLength;
			float num = roundTopRadius * slopeLength;
			float num2 = num / footRadius;
			float num3 = height - num2;
			float num4 = roundTopRadius * footRadius;
			float slopeLength2 = SlopeLength;
			float num5 = num4 / slopeLength2;
			return num5 + num3;
		}
	}

	private float SlopeLength
	{
		get
		{
			//IL_006e: Expected I, but got Obj
			//IL_0044: Expected F4, but got I4
			nint num = (nint)typeof(Math);
			float num2 = footRadius * footRadius;
			float num3 = height * height;
			float num4 = num2 + num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rcx_v2 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
				return 0f;
			}
			float result = (float)Math.Sqrt(num4);
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
			return result;
		}
	}

	public int HiddenCardCount
	{
		get
		{
			//IL_0254: Expected I4, but got Obj
			//IL_0057: Expected I, but got Obj
			//IL_00e2: Expected Obj, but got I4
			//IL_008f: Expected Obj, but got I
			//IL_0288: Expected Obj, but got I4
			//IL_00f7: Expected I, but got Obj
			//IL_01c8: Expected Obj, but got I4
			//IL_01de: Expected Obj, but got I
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Expected Obj, but got Unknown
			//IL_012f: Expected Obj, but got I
			//IL_02bf: Expected Obj, but got I4
			//IL_020b: Expected Obj, but got I4
			//IL_0221: Expected Obj, but got I
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Expected Obj, but got Unknown
			TicketRoom ticketRoom = Room;
			if ((object)ticketRoom != null)
			{
				List<TicketPile> piles = ticketRoom.piles;
				bool flag = ticketRoom.piles == null;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				if (!flag)
				{
					object obj7 = default;
					TicketPile ticketPile = default;
					object obj14 = default;
					object obj15 = default;
					while (true)
					{
						nint num4 = (nint)piles;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_00cf;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
						object obj = 0;
						int num5 = 0;
						while (true)
						{
							object obj2 = num5 + num5;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ r8_v3+v149 @ rax_v23*8]");
							if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
							{
								break;
							}
							num5++;
							int num6 = num5;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
							if ((nint)num6 < (nint)0)
							{
								continue;
							}
							goto IL_00cf;
						}
						object obj3 = num5 + num5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ r8_v3+8+v247 @ rcx_v22*8]");
						object obj4 = (nint)0 + (nint)19;
						object obj5 = obj4 << 4;
						object obj6 = obj5 + num4;
						goto IL_02e9;
						IL_02e9:
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v252 @ rdx_v5] (should have been resolved before IL gen)");
						object obj13;
						if (num2 < (nint)obj7)
						{
							nint num7 = (nint)piles;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
							if ((nint)0 >= (nint)0)
							{
								goto IL_016f;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
							object obj8 = 0;
							int num8 = 0;
							while (true)
							{
								object obj9 = num8 + num8;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v281 @ r8_v9+v286 @ rcx_v15*8]");
								if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
								{
									break;
								}
								num8++;
								int num9 = num8;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
								if ((nint)num9 < (nint)0)
								{
									continue;
								}
								goto IL_016f;
							}
							object obj10 = num8 + num8;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v281 @ r8_v9+8+v340 @ rcx_v17*8]");
							object obj11 = (nint)0 + (nint)19;
							object obj12 = obj11 << 4;
							obj13 = obj12 + num7;
							goto IL_0312;
						}
						return num;
						IL_0312:
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v345 @ r8_v4] (should have been resolved before IL gen)");
						if ((object)ticketPile == null)
						{
							break;
						}
						int hiddenCardCount = ticketPile.HiddenCardCount;
						num += hiddenCardCount;
						num3++;
						num2 = num3;
						continue;
						IL_016f:
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
						obj13 = obj14;
						goto IL_0312;
						IL_00cf:
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
						obj = 0;
						obj6 = obj15;
						goto IL_02e9;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public TicketPile PileGivingOutNext
	{
		get
		{
			//IL_0022: Expected Obj, but got I4
			//IL_002b: Expected Obj, but got I4
			//IL_0034: Expected Obj, but got I4
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Expected Obj, but got Unknown
			//IL_007a: Expected Obj, but got I4
			TicketRoom ticketRoom = Room;
			if ((object)ticketRoom != null)
			{
				bool flag = ticketRoom.piles == null;
				object obj = 0;
				object obj2 = 0;
				object obj3 = 0;
				if (!flag)
				{
					object obj4 = default;
					UnityEngine.Object obj5 = default;
					TicketPile ticketPile = default;
					TicketPile result = default;
					while (true)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
							if (obj == null)
							{
								obj = 1;
							}
							bool flag2 = obj5 != HiddenTickets__BackingField;
							bool flag3 = !flag2;
							object obj6 = obj3;
							if (!flag3)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
								if ((object)ticketPile == null)
								{
									break;
								}
								int hiddenCardCount = ticketPile.HiddenCardCount;
								bool flag4 = hiddenCardCount > 0;
								obj6 = obj3;
								if (flag4)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
									return result;
								}
							}
							obj3++;
							obj2 = obj3;
							continue;
						}
						return HiddenTickets__BackingField;
					}
				}
			}
			return (TicketPile)(object)new NullReferenceException();
		}
	}

	private float StepHeight => height / (float)stepCount;

	private float FloorInCone
	{
		get
		{
			Transform transform = base.transform;
			Vector3 position = transform.position;
			return floorHeight - position.y;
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
			return room = GetComponentInParent<TicketRoom>();
		}
	}

	private CodeTicketDealer CodeTicketDealer
	{
		get
		{
			if ((bool)codeTicketDealer)
			{
				return codeTicketDealer;
			}
			return codeTicketDealer = GetComponentInParent<CodeTicketDealer>();
		}
	}

	public event Action OnSunk
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSunk;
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
				bool flag3 = (object)obj == this.m_OnSunk;
				Delegate obj4;
				if ((object)obj == this.m_OnSunk)
				{
					this.m_OnSunk = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnSunk;
				}
				object obj5 = this + 248;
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
			Delegate obj = this.m_OnSunk;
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
				bool flag3 = (object)obj == this.m_OnSunk;
				Delegate obj4;
				if ((object)obj == this.m_OnSunk)
				{
					this.m_OnSunk = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnSunk;
				}
				object obj5 = this + 248;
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

	private void Construct(IConfigsProvider configsProvider)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		TicketPileCoreConfig ticketPileCoreConfig = default;
		config = ticketPileCoreConfig;
	}

	private void Awake()
	{
		//IL_0042: Expected I4, but got I8
		//IL_0052: Expected VT, but got I4
		Transform transform = base.transform;
		floorHeight = transform.position.y;
		TransformAccessArray transformAccessArray = new TransformAccessArray(50000, -1);
		carriedModels = (TransformAccessArray)0;
		AllocatorManager.AllocatorHandle allocator = Allocator.Persistent;
		NativeList<Vector3> nativeList = new NativeList<Vector3>(50000, allocator);
		carriedModelRests = nativeList;
		AllocatorManager.AllocatorHandle allocator2 = Allocator.Persistent;
		NativeList<Vector3> nativeList2 = new NativeList<Vector3>(50000, allocator2);
		carriedModelDrops = nativeList2;
	}

	private void Start()
	{
		//IL_001b: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I4
		//IL_0651: Expected I, but got Obj
		//IL_0039: Expected Obj, but got I
		//IL_0042: Expected Obj, but got I4
		//IL_00b9: Expected I, but got Obj
		//IL_03fa: Expected Obj, but got I
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_00f1: Expected Obj, but got I
		//IL_00fa: Expected Obj, but got I4
		//IL_0175: Expected I, but got Obj
		//IL_0198: Expected Obj, but got I4
		//IL_043d: Expected Obj, but got I
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Expected Obj, but got Unknown
		//IL_01b6: Expected Obj, but got I
		//IL_01bf: Expected Obj, but got I4
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_023a: Expected I, but got Obj
		//IL_025d: Expected Obj, but got I4
		//IL_0480: Expected Obj, but got I
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Expected Obj, but got Unknown
		//IL_027b: Expected Obj, but got I
		//IL_0284: Expected Obj, but got I4
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected Obj, but got Unknown
		//IL_02ff: Expected I, but got Obj
		//IL_0322: Expected Obj, but got I4
		//IL_04c3: Expected Obj, but got I
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Expected Obj, but got Unknown
		//IL_0340: Expected Obj, but got I
		//IL_0349: Expected Obj, but got I4
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Expected Obj, but got Unknown
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Expected Obj, but got Unknown
		//IL_0506: Expected Obj, but got I
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Expected Obj, but got Unknown
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Expected Obj, but got Unknown
		TicketRoom ticketRoom = Room;
		List<TicketPile> piles = ticketRoom.piles;
		object obj = 0;
		object obj2 = 0;
		TicketPile ticketPile = default;
		TicketPile ticketPile2 = default;
		object obj19 = default;
		TicketPile ticketPile3 = default;
		TicketPile ticketPile4 = default;
		while (true)
		{
			nint num = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0079;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ r8_v32+v218 @ rax_v68*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_0079;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ r8_v32+8+v322 @ rcx_v60*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_0088;
			IL_0140:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v411 @ rax_v9] (should have been resolved before IL gen)");
			Action<PileTicket, Ticket> value = CountTakenCard;
			ticketPile.OnCardTaken += value;
			nint num2 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag = (nint)0 >= (nint)0;
			object obj11 = 0;
			if (flag)
			{
				goto IL_01f6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj11 = 0;
			object obj12 = 0;
			while (true)
			{
				object obj13 = obj12 + obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v455 @ r9_v20+v457 @ rax_v51*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj12++;
				object obj14 = obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj14 < 0)
				{
					continue;
				}
				goto IL_01f6;
			}
			object obj15 = obj12 + obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v455 @ r9_v20+8+v515 @ rcx_v47*8]");
			object obj16 = (nint)0 + (nint)19;
			object obj17 = obj16 << 4;
			object obj18 = obj17 + num2;
			goto IL_0205;
			IL_038f:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v714 @ rax_v24] (should have been resolved before IL gen)");
			Action<PileTicket> value2 = LookAtFrozenCard;
			ticketPile2.OnCardFrozen += value2;
			obj2++;
			obj = obj2;
			continue;
			IL_0380:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_038f;
			IL_0079:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0088;
			IL_0088:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v319 @ rax_v6] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19))
			{
				break;
			}
			nint num3 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0131;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj20 = 0;
			object obj21 = 0;
			while (true)
			{
				object obj22 = obj21 + obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ r8_v29+v358 @ rcx_v53*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj21++;
				object obj23 = obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj23 < 0)
				{
					continue;
				}
				goto IL_0131;
			}
			object obj24 = obj21 + obj21;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ r8_v29+8+v414 @ rcx_v55*8]");
			object obj25 = (nint)0 + (nint)19;
			object obj26 = obj25 << 4;
			object obj27 = obj26 + num3;
			goto IL_0140;
			IL_02bb:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_02ca;
			IL_01f6:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0205;
			IL_0205:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v512 @ rax_v14] (should have been resolved before IL gen)");
			Action<PileTicket> value3 = Forget;
			ticketPile3.OnCardWoken += value3;
			nint num4 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag2 = (nint)0 >= (nint)0;
			object obj28 = 0;
			if (flag2)
			{
				goto IL_02bb;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj28 = 0;
			object obj29 = 0;
			while (true)
			{
				object obj30 = obj29 + obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v556 @ r9_v18+v558 @ rax_v42*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				obj29++;
				object obj31 = obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)obj31 < 0)
				{
					continue;
				}
				goto IL_02bb;
			}
			object obj32 = obj29 + obj29;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v556 @ r9_v18+8+v616 @ rcx_v41*8]");
			object obj33 = (nint)0 + (nint)19;
			object obj34 = obj33 << 4;
			object obj35 = obj34 + num4;
			goto IL_02ca;
			IL_02ca:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v613 @ rax_v19] (should have been resolved before IL gen)");
			Action<PileTicket> value4 = Forget;
			ticketPile4.OnCardReturnedToCone += value4;
			nint num5 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag3 = (nint)0 >= (nint)0;
			object obj36 = 0;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
				obj36 = 0;
				object obj37 = 0;
				while (true)
				{
					object obj38 = obj37 + obj37;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v657 @ r9_v16+v659 @ rax_v33*8]");
					if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
					{
						break;
					}
					obj37++;
					object obj39 = obj37;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
					if ((nint)obj39 < 0)
					{
						continue;
					}
					goto IL_0380;
				}
				object obj40 = obj37 + obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v657 @ r9_v16+8+v717 @ rcx_v35*8]");
				object obj41 = (nint)0 + (nint)19;
				object obj42 = obj41 << 4;
				object obj43 = obj42 + num5;
				goto IL_038f;
			}
			goto IL_0380;
			IL_0131:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0140;
		}
	}

	private unsafe void OnDestroy()
	{
		//IL_0736: Expected I, but got Obj
		//IL_0067: Expected Obj, but got I
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Expected Obj, but got Unknown
		//IL_0596: Invalid comparison between VT and I4
		//IL_00e3: Expected I, but got Obj
		//IL_0414: Expected Obj, but got I
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Expected Obj, but got Unknown
		//IL_05ce: Invalid comparison between VT and I4
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Expected VT, but got Unknown
		//IL_0586: Expected Ref, but got VT
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Expected VT, but got Unknown
		//IL_05be: Expected Ref, but got VT
		//IL_011b: Expected Obj, but got I
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Expected VT, but got Unknown
		//IL_05f6: Expected Ref, but got VT
		//IL_019b: Expected I, but got Obj
		//IL_01be: Expected Obj, but got I4
		//IL_0457: Expected Obj, but got I
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Expected Obj, but got Unknown
		//IL_01dc: Expected Obj, but got I
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_025c: Expected I, but got Obj
		//IL_027f: Expected Obj, but got I4
		//IL_049a: Expected Obj, but got I
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Expected Obj, but got Unknown
		//IL_029d: Expected Obj, but got I
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Expected Obj, but got Unknown
		//IL_031d: Expected I, but got Obj
		//IL_0340: Expected Obj, but got I4
		//IL_04dd: Expected Obj, but got I
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Expected Obj, but got Unknown
		//IL_035e: Expected Obj, but got I
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected Obj, but got Unknown
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Expected Obj, but got Unknown
		//IL_0520: Expected Obj, but got I
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Expected Obj, but got Unknown
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Expected Obj, but got Unknown
		if (watching != null)
		{
			watching.Cancel();
			watching.Dispose();
			watching = null;
		}
		TicketRoom ticketRoom = Room;
		List<TicketPile> piles = ticketRoom.piles;
		CancellationTokenSource cancellationTokenSource = null;
		CancellationTokenSource cancellationTokenSource2 = null;
		TicketPile ticketPile = default;
		TicketPile ticketPile2 = default;
		object obj13 = default;
		TicketPile ticketPile3 = default;
		TicketPile ticketPile4 = default;
		while (true)
		{
			nint num = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00a3;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj = 0;
			CancellationTokenSource cancellationTokenSource3 = null;
			while (true)
			{
				object obj2 = (object)cancellationTokenSource3 + (object)cancellationTokenSource3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ r8_v32+v304 @ rax_v76*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				cancellationTokenSource3 = (CancellationTokenSource)(cancellationTokenSource3 + 1);
				CancellationTokenSource cancellationTokenSource4 = cancellationTokenSource3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)cancellationTokenSource4 < 0)
				{
					continue;
				}
				goto IL_00a3;
			}
			object obj3 = (object)cancellationTokenSource3 + (object)cancellationTokenSource3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ r8_v32+8+v362 @ rcx_v68*8]");
			object obj4 = (nint)0 + (nint)19;
			object obj5 = obj4 << 4;
			object obj6 = obj5 + num;
			goto IL_00b2;
			IL_0166:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v477 @ rax_v16] (should have been resolved before IL gen)");
			Action<PileTicket, Ticket> value = CountTakenCard;
			ticketPile.OnCardTaken -= value;
			nint num2 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag = (nint)0 >= (nint)0;
			object obj7 = 0;
			if (flag)
			{
				goto IL_0218;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj7 = 0;
			CancellationTokenSource cancellationTokenSource5 = null;
			while (true)
			{
				object obj8 = (object)cancellationTokenSource5 + (object)cancellationTokenSource5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v546 @ r9_v20+v548 @ rax_v58*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				cancellationTokenSource5 = (CancellationTokenSource)(cancellationTokenSource5 + 1);
				CancellationTokenSource cancellationTokenSource6 = cancellationTokenSource5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)cancellationTokenSource6 < 0)
				{
					continue;
				}
				goto IL_0218;
			}
			object obj9 = (object)cancellationTokenSource5 + (object)cancellationTokenSource5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v546 @ r9_v20+8+v606 @ rcx_v56*8]");
			object obj10 = (nint)0 + (nint)19;
			object obj11 = obj10 << 4;
			object obj12 = obj11 + num2;
			goto IL_0227;
			IL_03a9:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v805 @ rax_v31] (should have been resolved before IL gen)");
			Action<PileTicket> value2 = LookAtFrozenCard;
			ticketPile2.OnCardFrozen -= value2;
			cancellationTokenSource2 = (CancellationTokenSource)(cancellationTokenSource2 + 1);
			cancellationTokenSource = cancellationTokenSource2;
			continue;
			IL_039a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_03a9;
			IL_00a3:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00b2;
			IL_00b2:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v359 @ rax_v7] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<CancellationTokenSource, UIntPtr>(ref cancellationTokenSource) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13))
			{
				break;
			}
			nint num3 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0157;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj14 = 0;
			CancellationTokenSource cancellationTokenSource7 = null;
			while (true)
			{
				object obj15 = (object)cancellationTokenSource7 + (object)cancellationTokenSource7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v409 @ r8_v29+v412 @ rax_v67*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				cancellationTokenSource7 = (CancellationTokenSource)(cancellationTokenSource7 + 1);
				CancellationTokenSource cancellationTokenSource8 = cancellationTokenSource7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)cancellationTokenSource8 < 0)
				{
					continue;
				}
				goto IL_0157;
			}
			object obj16 = (object)cancellationTokenSource7 + (object)cancellationTokenSource7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v409 @ r8_v29+8+v480 @ rcx_v62*8]");
			object obj17 = (nint)0 + (nint)19;
			object obj18 = obj17 << 4;
			object obj19 = obj18 + num3;
			goto IL_0166;
			IL_02d9:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_02e8;
			IL_0218:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0227;
			IL_0227:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v603 @ rax_v21] (should have been resolved before IL gen)");
			Action<PileTicket> value3 = Forget;
			ticketPile3.OnCardWoken -= value3;
			nint num4 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag2 = (nint)0 >= (nint)0;
			object obj20 = 0;
			if (flag2)
			{
				goto IL_02d9;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			obj20 = 0;
			CancellationTokenSource cancellationTokenSource9 = null;
			while (true)
			{
				object obj21 = (object)cancellationTokenSource9 + (object)cancellationTokenSource9;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v647 @ r9_v18+v649 @ rax_v49*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				cancellationTokenSource9 = (CancellationTokenSource)(cancellationTokenSource9 + 1);
				CancellationTokenSource cancellationTokenSource10 = cancellationTokenSource9;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)cancellationTokenSource10 < 0)
				{
					continue;
				}
				goto IL_02d9;
			}
			object obj22 = (object)cancellationTokenSource9 + (object)cancellationTokenSource9;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v647 @ r9_v18+8+v707 @ rcx_v50*8]");
			object obj23 = (nint)0 + (nint)19;
			object obj24 = obj23 << 4;
			object obj25 = obj24 + num4;
			goto IL_02e8;
			IL_02e8:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v704 @ rax_v26] (should have been resolved before IL gen)");
			Action<PileTicket> value4 = Forget;
			ticketPile4.OnCardReturnedToCone -= value4;
			nint num5 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			bool flag3 = (nint)0 >= (nint)0;
			object obj26 = 0;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
				obj26 = 0;
				CancellationTokenSource cancellationTokenSource11 = null;
				while (true)
				{
					object obj27 = (object)cancellationTokenSource11 + (object)cancellationTokenSource11;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v748 @ r9_v16+v750 @ rax_v40*8]");
					if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
					{
						break;
					}
					cancellationTokenSource11 = (CancellationTokenSource)(cancellationTokenSource11 + 1);
					CancellationTokenSource cancellationTokenSource12 = cancellationTokenSource11;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
					if ((nint)cancellationTokenSource12 < 0)
					{
						continue;
					}
					goto IL_039a;
				}
				object obj28 = (object)cancellationTokenSource11 + (object)cancellationTokenSource11;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v748 @ r9_v16+8+v808 @ rcx_v44*8]");
				object obj29 = (nint)0 + (nint)19;
				object obj30 = obj29 << 4;
				object obj31 = obj30 + num5;
				goto IL_03a9;
			}
			goto IL_039a;
			IL_0157:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0166;
		}
		object obj32 = this + 96;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BABF40");
		object obj33 = default;
		if (obj33 != null)
		{
			TransformAccessArray transformAccessArray = (TransformAccessArray)(this + 96);
			((TransformAccessArray*)transformAccessArray)->Dispose();
		}
		if (carriedModelRests != (NativeList<Vector3>)(object)0)
		{
			NativeList<Vector3> nativeList = (NativeList<Vector3>)(this + 104);
			((NativeList<Vector3>*)nativeList)->Dispose();
		}
		if (carriedModelDrops != (NativeList<Vector3>)(object)0)
		{
			NativeList<Vector3> nativeList2 = (NativeList<Vector3>)(this + 112);
			((NativeList<Vector3>*)nativeList2)->Dispose();
		}
	}

	public void FindCardsOnCone()
	{
		//IL_0036: Expected Obj, but got I4
		//IL_003b: Expected I, but got Obj
		//IL_0040: Expected I, but got Obj
		//IL_04d2: Expected I, but got Obj
		//IL_057b: Expected Obj, but got I
		//IL_058b: Expected Obj, but got I
		//IL_0091: Expected Obj, but got I4
		//IL_0319: Expected Obj, but got I4
		//IL_0504: Expected Obj, but got I4
		//IL_02e1: Expected I, but got Obj
		//IL_02f1: Expected Obj, but got I
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		//IL_03b6: Expected Obj, but got I4
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Expected Obj, but got Unknown
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Expected Obj, but got Unknown
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Expected Obj, but got Unknown
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Expected Obj, but got Unknown
		//IL_01d6: Expected Obj, but got I4
		//IL_0259: Expected Obj, but got I4
		HideTicketsNotPoured();
		FindCardsKeptInside();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1816A5440");
		List<PileTicket> list = new List<PileTicket>();
		TicketRoom ticketRoom = Room;
		object obj = 0;
		nint num = unchecked((nint)null);
		nint num2 = unchecked((nint)null);
		TicketPileCore ticketPileCore = this;
		object obj2 = default;
		UnityEngine.Object obj3 = default;
		TicketPile ticketPile = default;
		TicketPile key = default;
		System.__Canon key2 = default;
		TicketPile ticketPile2 = default;
		TicketPile ticketPile3 = default;
		while (true)
		{
			((Dictionary<TicketPile, bool[]>)null).set_Item((TicketPile)(object)typeof(IReadOnlyCollection<TicketPile>), (bool[])(object)ticketRoom.piles);
			if (num >= (nint)obj2)
			{
				break;
			}
			((Dictionary<TicketPile, bool[]>)null).set_Item((TicketPile)(object)typeof(IReadOnlyList<TicketPile>), (bool[])(object)ticketRoom.piles);
			if (obj == null)
			{
				obj = 1;
			}
			if (obj3 != ticketPileCore.HiddenTickets__BackingField)
			{
				((Dictionary<TicketPile, bool[]>)null).set_Item((TicketPile)(object)typeof(IReadOnlyList<TicketPile>), (bool[])(object)ticketRoom.piles);
				int cardCount = ticketPile.CardCount;
				bool[] array = new bool[cardCount];
				((Dictionary<TicketPile, bool[]>)null).set_Item((TicketPile)(object)typeof(IReadOnlyList<TicketPile>), (bool[])(object)ticketRoom.piles);
				bool[] array2 = ticketPileCore.startingInside.get_Item(key);
				((Dictionary<TicketPile, bool[]>)null).set_Item((TicketPile)(object)typeof(IReadOnlyList<TicketPile>), (bool[])(object)ticketRoom.piles);
				((Dictionary<System.__Canon, System.__Canon>)(object)lyingOnCone).set_Item(key2, (System.__Canon)(object)array);
				object obj4 = array + 32;
				object obj5 = (object)array2 - (object)array;
				object obj6 = obj4;
				int num3 = 0;
				object obj7 = obj5;
				while (num3 < array.Length)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v784 @ rcx_v53+v148 @ rax_v55]");
					if ((nint)0 == 0)
					{
						((Dictionary<TicketPile, bool[]>)null).set_Item((TicketPile)(object)typeof(IReadOnlyList<TicketPile>), (bool[])(object)ticketRoom.piles);
						bool flag = ticketPile2.WasPouredGripping(num3);
						obj6 = flag;
						((Dictionary<TicketPile, bool[]>)null).set_Item((TicketPile)(object)typeof(IReadOnlyList<TicketPile>), (bool[])(object)ticketRoom.piles);
						PileTicket card = ticketPile3.GetCard(num3);
						if (obj6 == null)
						{
							if (obj == null)
							{
								obj = 1;
							}
							if (card != null)
							{
								list.Add(card);
							}
						}
						obj7 = obj5;
					}
					num3++;
					obj6++;
					obj4 = obj6;
				}
				ticketPileCore = this;
			}
			num2++;
			num = num2;
		}
		Predicate<PileTicket> isOnCone = IsOnConeAsPoured;
		Action<PileTicket> action = (PileTicket pileTicket2) =>
		{
			TicketPile pile = pileTicket2.Pile;
			bool[] array3 = lyingOnCone.get_Item(pile);
			int num8 = pileTicket2.Index__BackingField;
			_ = 1;
		};
		nint num4 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v625 @ rcx_v18 (Il2CppClass<GameScripts.TicketPiles.TicketPileCore+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v627 @ rax_v20+8]");
		Comparison<PileTicket> comparison = (Comparison<PileTicket>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v627 @ rax_v20+8]");
		if ((nint)0 == 0)
		{
			Comparison<PileTicket> comparison2 = (PileTicket pileTicket2, PileTicket other) =>
			{
				//IL_0082: Expected I4, but got Obj
				if ((object)pileTicket2 != null)
				{
					Vector3 centre = pileTicket2.Centre;
					float num8 = default;
					if ((object)other != null)
					{
						return num8.CompareTo(other.Centre.y);
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (int)ex;
			};
			nint num5 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v658 @ rax_v35 (Il2CppClass<GameScripts.TicketPiles.TicketPileCore+<>c>)+98]");
			object obj8 = 0;
			comparison = comparison2;
		}
		((List<System.__Canon>)(object)list).Sort((Comparison<System.__Canon>)comparison);
		object obj9 = 0;
		PileTicket pileTicket = default;
		do
		{
			object obj10 = 0;
			int num6 = 0;
			while ((nint)obj10 < list._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				if (!RestsOnCone(pileTicket, isOnCone))
				{
					int num7 = num6 + 1;
					((List<System.__Canon>)(object)list).set_Item(num6, (System.__Canon)(object)pileTicket);
					obj10++;
					num6 = num7;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v560 @ rax_v16 (System.Action`1<GameScripts.TicketPiles.PileTicket>)+18] (should have been resolved before IL gen)");
					obj10++;
				}
			}
			object obj11 = list._size - num6;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF0690");
			if (num6 >= list._size)
			{
				break;
			}
			obj9++;
		}
		while ((nint)obj9 < 4);
		FindCardsPouredBesideCone();
		CountCardsAboveSteps();
	}

	private void HideTicketsNotPoured()
	{
		//IL_0427: Expected I, but got Obj
		//IL_0036: Expected Obj, but got I
		//IL_00b2: Expected I, but got Obj
		//IL_01c6: Expected Obj, but got I
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_00ea: Expected Obj, but got I
		//IL_0209: Expected Obj, but got I
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected Obj, but got Unknown
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Expected Obj, but got Unknown
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Expected I4, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected Obj, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected Obj, but got Unknown
		//IL_0341: Expected I4, but got Obj
		//IL_0353: Expected I4, but got Obj
		HiddenTickets__BackingField = null;
		TicketRoom ticketRoom = Room;
		List<TicketPile> piles = ticketRoom.piles;
		TicketPile ticketPile = null;
		TicketPile ticketPile2 = null;
		TicketPile ticketPile3 = null;
		object obj7 = default;
		TicketPile ticketPile8 = default;
		TicketPile ticketPile9 = default;
		TicketPile ticketPile10 = default;
		while (true)
		{
			nint num = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0072;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj = 0;
			TicketPile ticketPile4 = null;
			while (true)
			{
				object obj2 = (object)ticketPile4 + (object)ticketPile4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r8_v20+v248 @ rax_v54*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				ticketPile4 = (TicketPile)(ticketPile4 + 1);
				TicketPile ticketPile5 = ticketPile4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ r10_v4 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)ticketPile5 < 0)
				{
					continue;
				}
				goto IL_0072;
			}
			object obj3 = (object)ticketPile4 + (object)ticketPile4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r8_v20+8+v346 @ rcx_v48*8]");
			object obj4 = (nint)0 + (nint)19;
			object obj5 = obj4 << 4;
			object obj6 = obj5 + num;
			goto IL_0081;
			IL_0081:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v343 @ rax_v9] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<TicketPile, UIntPtr>(ref ticketPile) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7))
			{
				break;
			}
			nint num2 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0126;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj8 = 0;
			TicketPile ticketPile6 = null;
			while (true)
			{
				object obj9 = (object)ticketPile6 + (object)ticketPile6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v455 @ r8_v17+v458 @ rax_v45*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				ticketPile6 = (TicketPile)(ticketPile6 + 1);
				TicketPile ticketPile7 = ticketPile6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)ticketPile7 < 0)
				{
					continue;
				}
				goto IL_0126;
			}
			object obj10 = (object)ticketPile6 + (object)ticketPile6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v455 @ r8_v17+8+v519 @ rcx_v42*8]");
			object obj11 = (nint)0 + (nint)19;
			object obj12 = obj11 << 4;
			object obj13 = obj12 + num2;
			goto IL_0135;
			IL_0126:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0135;
			IL_0135:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v516 @ rax_v34] (should have been resolved before IL gen)");
			if (!ticketPile8.HoldsHiddenCards)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				int pouredCardCount = ticketPile9.PouredCardCount;
				ticketPile3 = (TicketPile)(ticketPile3 + pouredCardCount);
				ticketPile2 = (TicketPile)(ticketPile2 + 1);
				ticketPile = ticketPile2;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				HiddenTickets__BackingField = ticketPile10;
				ticketPile2 = (TicketPile)(ticketPile2 + 1);
				ticketPile = ticketPile2;
			}
			continue;
			IL_0072:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0081;
		}
		if (HiddenTickets__BackingField != null)
		{
			TicketPileCoreConfig ticketPileCoreConfig = config;
			CodeTicketDealer codeTicketDealer = ((!this.codeTicketDealer) ? (this.codeTicketDealer = GetComponentInParent<CodeTicketDealer>()) : this.codeTicketDealer);
			int codeTicketCount = codeTicketDealer.CodeTicketCount;
			object obj14 = ticketPileCoreConfig.TicketCount__BackingField - ticketPile3;
			int num3 = codeTicketCount + obj14;
			if (num3 < 0)
			{
				object obj15 = default;
				object arg = (int)obj15;
				object obj16 = default;
				object arg2 = (int)obj16;
				string message = $"The piles were poured with {arg} cards, more than the {arg2} tickets the room should hold in all.";
				Debug.LogError(message, this);
			}
			HiddenTickets__BackingField.HoldHiddenCards(num3);
		}
	}

	private void FindCardsKeptInside()
	{
		//IL_0034: Expected Obj, but got I4
		//IL_07e2: Expected I, but got Obj
		//IL_0053: Expected Obj, but got I
		//IL_0907: Expected I, but got Obj
		//IL_00cf: Expected I, but got Obj
		//IL_021d: Expected Obj, but got I
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_02a9: Expected Obj, but got I
		//IL_0107: Expected Obj, but got I
		//IL_0328: Expected I, but got Obj
		//IL_061e: Expected Obj, but got I
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Expected Obj, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected Obj, but got Unknown
		//IL_0260: Expected Obj, but got I
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Expected Obj, but got Unknown
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Expected Obj, but got Unknown
		//IL_018a: Expected Obj, but got I4
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected Obj, but got Unknown
		//IL_035f: Expected Obj, but got I
		//IL_0661: Expected Obj, but got I
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Expected Obj, but got Unknown
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Expected Obj, but got Unknown
		//IL_03ef: Expected Obj, but got I4
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Expected Obj, but got Unknown
		//IL_0723: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Expected Obj, but got Unknown
		//IL_0482: Expected Obj, but got I4
		//IL_0493: Expected Obj, but got I4
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Expected Obj, but got Unknown
		//IL_0507: Expected Obj, but got I
		//IL_0522: Expected Obj, but got I4
		//IL_057c: Expected Obj, but got I
		//IL_0592: Expected Obj, but got I
		//IL_059b: Expected Obj, but got I4
		//IL_06e9: Expected Obj, but got I4
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Expected Obj, but got Unknown
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1816A5440");
		TicketRoom ticketRoom = Room;
		List<TicketPile> piles = ticketRoom.piles;
		object obj = 0;
		TicketPileCoreCover ticketPileCoreCover = null;
		TicketPileCoreCover ticketPileCoreCover2 = null;
		object obj8 = default;
		UnityEngine.Object obj15 = default;
		TicketPile ticketPile = default;
		System.__Canon key = default;
		while (true)
		{
			nint num = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_008f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj2 = 0;
			TicketPileCoreCover ticketPileCoreCover3 = null;
			while (true)
			{
				object obj3 = (object)ticketPileCoreCover3 + (object)ticketPileCoreCover3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v338 @ r8_v48+v341 @ rax_v96*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				ticketPileCoreCover3 = (TicketPileCoreCover)(ticketPileCoreCover3 + 1);
				TicketPileCoreCover ticketPileCoreCover4 = ticketPileCoreCover3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)ticketPileCoreCover4 < 0)
				{
					continue;
				}
				goto IL_008f;
			}
			object obj4 = (object)ticketPileCoreCover3 + (object)ticketPileCoreCover3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v338 @ r8_v48+8+v399 @ rcx_v83*8]");
			object obj5 = (nint)0 + (nint)19;
			object obj6 = obj5 << 4;
			object obj7 = obj6 + num;
			goto IL_009e;
			IL_009e:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v396 @ rax_v7] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<TicketPileCoreCover, UIntPtr>(ref ticketPileCoreCover) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8))
			{
				break;
			}
			nint num2 = (nint)piles;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0143;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj9 = 0;
			TicketPileCoreCover ticketPileCoreCover5 = null;
			while (true)
			{
				object obj10 = (object)ticketPileCoreCover5 + (object)ticketPileCoreCover5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v447 @ r8_v45+v450 @ rax_v87*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				ticketPileCoreCover5 = (TicketPileCoreCover)(ticketPileCoreCover5 + 1);
				TicketPileCoreCover ticketPileCoreCover6 = ticketPileCoreCover5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ r10_v7 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)ticketPileCoreCover6 < 0)
				{
					continue;
				}
				goto IL_0143;
			}
			object obj11 = (object)ticketPileCoreCover5 + (object)ticketPileCoreCover5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v447 @ r8_v45+8+v583 @ rcx_v77*8]");
			object obj12 = (nint)0 + (nint)19;
			object obj13 = obj12 << 4;
			object obj14 = obj13 + num2;
			goto IL_0152;
			IL_0143:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0152;
			IL_0152:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v580 @ rax_v71] (should have been resolved before IL gen)");
			if (obj == null)
			{
				obj = 1;
			}
			if (obj15 != HiddenTickets__BackingField)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				int cardCount = ticketPile.CardCount;
				bool[] value = new bool[cardCount];
				((Dictionary<System.__Canon, System.__Canon>)(object)startingInside).set_Item(key, (System.__Canon)(object)value);
			}
			ticketPileCoreCover2 = (TicketPileCoreCover)(ticketPileCoreCover2 + 1);
			ticketPileCoreCover = ticketPileCoreCover2;
			continue;
			IL_008f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_009e;
		}
		TicketPile ticketPile2 = null;
		TicketPileCoreCover component = null;
		TicketPileCoreCover ticketPileCoreCover7 = null;
		TicketPileCoreCover ticketPileCoreCover8 = null;
		object obj22 = default;
		UnityEngine.Object obj30 = default;
		TicketPile pile = default;
		Component component2 = default;
		object obj33 = default;
		while (true)
		{
			nint num3 = (nint)piles;
			TicketPile ticketPile3 = ticketPile2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)ticketPile3 >= 0)
			{
				goto IL_02e8;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj16 = 0;
			TicketPile ticketPile4 = ticketPile2;
			while (true)
			{
				object obj17 = (object)ticketPile4 + (object)ticketPile4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v613 @ r8_v35+v616 @ rax_v66*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketPile>))
				{
					break;
				}
				ticketPile4 = (TicketPile)(ticketPile4 + 1);
				TicketPile ticketPile5 = ticketPile4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v5 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)ticketPile5 < 0)
				{
					continue;
				}
				goto IL_02e8;
			}
			object obj18 = (object)ticketPile4 + (object)ticketPile4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v613 @ r8_v35+8+v709 @ rcx_v59*8]");
			object obj19 = (nint)0 + (nint)19;
			object obj20 = obj19 << 4;
			object obj21 = obj20 + num3;
			goto IL_02f7;
			IL_02f7:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v706 @ rax_v10] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<TicketPileCoreCover, UIntPtr>(ref ticketPileCoreCover8) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj22))
			{
				break;
			}
			nint num4 = (nint)piles;
			TicketPile ticketPile6 = ticketPile2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
			if ((nint)ticketPile6 >= 0)
			{
				goto IL_039e;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
			object obj23 = 0;
			TicketPile ticketPile7 = ticketPile2;
			while (true)
			{
				object obj24 = (object)ticketPile7 + (object)ticketPile7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v762 @ r8_v32+v765 @ rax_v57*8]");
				if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
				{
					break;
				}
				ticketPile7 = (TicketPile)(ticketPile7 + 1);
				TicketPile ticketPile8 = ticketPile7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r10_v6 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
				if ((nint)ticketPile8 < 0)
				{
					continue;
				}
				goto IL_039e;
			}
			object obj25 = (object)ticketPile7 + (object)ticketPile7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v762 @ r8_v32+8+v823 @ rcx_v53*8]");
			object obj26 = (nint)0 + (nint)19;
			object obj27 = obj26 << 4;
			object obj28 = obj27 + num4;
			goto IL_03ad;
			IL_039e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_03ad;
			IL_03ad:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v820 @ rax_v12] (should have been resolved before IL gen)");
			UnityEngine.Object obj29 = HiddenTickets__BackingField;
			if (obj == null)
			{
				obj = 1;
			}
			if (obj30 != obj29)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v129 @ rax_v17+100]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					KeepGrippingCardsInside(pile);
					ticketPileCoreCover7 = (TicketPileCoreCover)(ticketPileCoreCover7 + 1);
					ticketPileCoreCover8 = ticketPileCoreCover7;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				if (component2.TryGetComponent<TicketPileCoreCover>(out component))
				{
					System.__Canon value2 = (System.__Canon)(object)ticketPile2;
					TicketPile pile2 = ticketPile2;
					object obj31 = 0;
					string text = (string)(object)ticketPileCoreCover7;
					object obj32 = 0;
					while (true)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj31) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj33))
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1011 @ rax_v27+10]");
						bool flag = TryFindPile(0, out pile2);
						bool flag2 = !flag;
						text = null;
						if (!flag2)
						{
							bool flag3 = ((Dictionary<System.__Canon, System.__Canon>)(object)startingInside).TryGetValue((System.__Canon)(object)ticketPile2, out value2);
							bool flag4 = !flag3;
							text = (string)0;
							if (!flag4)
							{
								obj29 = (UnityEngine.Object)ticketPile2.pourFingerprint;
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
								int pourFingerprint = ticketPile2.pourFingerprint;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1014 @ rax_v32+14]");
								if ((nint)pourFingerprint == 0)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1015 @ rax_v40+18]");
									text = (string)0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1015 @ rax_v40+18]");
									object obj34 = (nint)0 + (nint)32;
									object obj35 = 0;
									while (true)
									{
										object obj36 = obj35;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v907 @ r9_v12 (System.String)+18]");
										if ((nint)obj36 >= 0)
										{
											break;
										}
										object obj37 = obj34;
										obj35++;
										_ = 1;
										obj34 += 4;
									}
								}
								else
								{
									string text2 = ticketPile2.name;
									string text3 = component.name;
									string text4 = text2 + " was poured anew since " + text3 + " was laid over it, so the cover no longer fits it: lay the cover again.";
									if (obj32 == null)
									{
										obj32 = 1;
									}
									Debug.LogError(text4, component);
									text = " was laid over it, so the cover no longer fits it: lay the cover again.";
									obj29 = (UnityEngine.Object)(object)text4;
								}
							}
						}
						obj31++;
					}
					ticketPile2 = null;
				}
			}
			ticketPileCoreCover7 = (TicketPileCoreCover)(ticketPileCoreCover7 + 1);
			ticketPileCoreCover8 = ticketPileCoreCover7;
			continue;
			IL_02e8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_02f7;
		}
	}

	private void KeepGrippingCardsInside(TicketPile pile)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_006e: Expected Obj, but got I4
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		bool[] array = startingInside.get_Item(pile);
		object obj = array + 32;
		int num = 0;
		int num2 = 0;
		while (num < array.Length)
		{
			bool flag = pile.WasPouredGripping(num2);
			num2++;
			obj = flag;
			obj++;
			num = num2;
		}
	}

	private void KeepCardsPutAwayInside(TicketPileCoreCover cover)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected Obj, but got Unknown
		//IL_00dd: Expected Obj, but got I
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Expected Obj, but got Unknown
		//IL_0148: Expected Obj, but got I
		//IL_015e: Expected Obj, but got I
		//IL_0167: Expected Obj, but got I4
		//IL_0208: Expected Obj, but got I4
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected Obj, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected Obj, but got Unknown
		object obj = 0;
		System.__Canon value = null;
		System.__Canon _Canon = null;
		System.__Canon _Canon2 = null;
		object obj2 = default;
		object obj3 = default;
		System.__Canon _Canon3 = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			if (System.Runtime.CompilerServices.Unsafe.As<System.__Canon, UIntPtr>(ref _Canon) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			TicketRoom ticketRoom = Room;
			string text = (string)(object)_Canon2;
			string text2 = null;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				if (System.Runtime.CompilerServices.Unsafe.As<string, UIntPtr>(ref text2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v129 @ rax_v14+20]");
					nint num = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ rax_v7+10]");
					if (num != 0)
					{
						string text3 = text2 + 1;
						text = text2;
						text2 = text3;
						continue;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)startingInside).TryGetValue(_Canon3, out value);
					bool flag2 = !flag;
					text = (string)0;
					if (!flag2)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ stack_10_v7 (System.__Canon)+B0]");
						nint num2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v132 @ rax_v19+14]");
						if (num2 != 0)
						{
							string text4 = ((UnityEngine.Object)(object)_Canon3).name;
							string text5 = cover.name;
							string message = text4 + " was poured anew since " + text5 + " was laid over it, so the cover no longer fits it: lay the cover again.";
							if (obj == null)
							{
								obj = 1;
							}
							Debug.LogError(message, cover);
							_Canon2 = (System.__Canon)(_Canon2 + 1);
							text = " was laid over it, so the cover no longer fits it: lay the cover again.";
							_Canon = _Canon2;
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ rax_v27+18]");
						text = (string)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ rax_v27+18]");
						object obj4 = (nint)0 + (nint)32;
						object obj5 = 0;
						while (true)
						{
							object obj6 = obj5;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v293 @ r9_v2 (System.String)+18]");
							if ((nint)obj6 >= 0)
							{
								break;
							}
							object obj7 = obj4;
							obj5++;
							_ = 1;
							obj4 += 4;
						}
					}
				}
				_Canon2 = (System.__Canon)(_Canon2 + 1);
				_Canon = _Canon2;
				break;
			}
		}
	}

	private unsafe bool TryFindPile(int pileId, out TicketPile pile)
	{
		//IL_00e9: Expected I4, but got Obj
		//IL_001e: Expected I, but got Obj
		//IL_0023: Expected I, but got Obj
		TicketRoom ticketRoom = Room;
		if ((object)ticketRoom != null)
		{
			bool flag = ticketRoom.piles == null;
			nint num = unchecked((nint)null);
			nint num2 = unchecked((nint)null);
			if (!flag)
			{
				object obj = default;
				object obj2 = default;
				object obj3 = default;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					ref TicketPile reference;
					if (num < (nint)obj)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
						if (obj2 == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rax_v10+20]");
						if ((nint)0 != pileId)
						{
							nint num3 = num2 + 1;
							num = num3;
							num2 = num3;
							continue;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
						reference = ref *(TicketPile*)obj3;
						return true;
					}
					reference = ref *(TicketPile*)null;
					return false;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe void FindCardsPouredBesideCone()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_001d: Expected I, but got Obj
		//IL_0088: Expected Obj, but got I4
		//IL_0137: Expected I, but got Obj
		//IL_0164: Expected I, but got Obj
		//IL_02fd: Expected I, but got Obj
		//IL_01a0: Expected Obj, but got I4
		//IL_01df: Expected VT, but got Ref
		//IL_0201: Expected VT, but got F4
		//IL_020a: Expected Obj, but got I4
		//IL_020f: Expected I, but got Obj
		//IL_0252: Expected VT, but got F4
		//IL_025b: Expected Obj, but got I4
		//IL_0260: Expected I, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1815598D0");
		object obj = 0;
		nint num = unchecked((nint)null);
		TicketPileCore ticketPileCore = this;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = default;
		KeyValuePair<System.__Canon, System.__Canon> keyValuePair = default;
		KeyValuePair<System.__Canon, System.__Canon> keyValuePair2 = default;
		while (true)
		{
			if (enumerator.MoveNext())
			{
				keyValuePair.Deconstruct(out var key, out var value);
				if (ticketPileCore.startingInside == null)
				{
					break;
				}
				bool[] array = ticketPileCore.startingInside.get_Item((TicketPile)(object)key);
				bool flag = value == null;
				object obj2 = 0;
				num = 0;
				int num2 = 0;
				if (!flag)
				{
					while (true)
					{
						int num3 = num2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ stack_20_v4 (System.__Canon)+18]");
						if ((nint)num3 >= (nint)0)
						{
							break;
						}
						if (key != null)
						{
							PileTicket card = ((TicketPile)(object)key).GetCard(num2);
							if (array != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v359 @ rsi_v8 (System.Int32)+20+v287 @ rax_v14 (System.Boolean[])]");
								bool flag2 = (nint)0 != 0;
								num = unchecked((nint)null);
								if (!flag2)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v359 @ rsi_v8 (System.Int32)+20+v91 @ stack_20_v4 (System.__Canon)]");
									bool flag3 = (nint)0 != 0;
									num = unchecked((nint)null);
									if (!flag3)
									{
										if (obj == null)
										{
											obj = 1;
										}
										bool flag4 = card != null;
										bool flag5 = !flag4;
										num = unchecked((nint)null);
										if (!flag5)
										{
											if ((object)card == null)
											{
												throw new NullReferenceException();
											}
											Vector3 centre = card.Centre;
											bool flag6 = LiesWithin((Vector3)(&keyValuePair2), 2.5f);
											bool flag7 = !flag6;
											keyValuePair2 = (KeyValuePair<System.__Canon, System.__Canon>)centre.x;
											obj2 = 0;
											num = unchecked((nint)null);
											if (!flag7)
											{
												if (num2 >= array.Length)
												{
													throw new IndexOutOfRangeException();
												}
												_ = 1;
												keyValuePair2 = (KeyValuePair<System.__Canon, System.__Canon>)centre.x;
												obj2 = 0;
												num = unchecked((nint)null);
											}
										}
									}
								}
								num2++;
								continue;
							}
							throw new NullReferenceException();
						}
						throw new NullReferenceException();
					}
					ticketPileCore = this;
					continue;
				}
				throw new NullReferenceException();
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			return;
		}
		throw new NullReferenceException();
	}

	private unsafe void CountCardsAboveSteps()
	{
		//IL_00d0: Expected I, but got Obj
		//IL_00d9: Expected Obj, but got I4
		//IL_098e: Expected Obj, but got I4
		//IL_09b5: Expected Obj, but got I4
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Expected Obj, but got Unknown
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Expected Obj, but got Unknown
		//IL_0154: Expected Obj, but got I4
		//IL_0585: Expected Obj, but got I4
		//IL_058e: Expected Obj, but got I4
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Expected I4, but got Unknown
		//IL_0a1e: Expected I, but got Obj
		//IL_050f: Expected Obj, but got I
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Expected Obj, but got Unknown
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Expected Obj, but got Unknown
		//IL_05f2: Expected Obj, but got Ref
		//IL_0912: Expected I, but got Obj
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0793: Expected Obj, but got Unknown
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Expected Obj, but got Unknown
		//IL_07c7: Expected Obj, but got Ref
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Expected Obj, but got Unknown
		//IL_01f4: Expected Obj, but got I4
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Expected Obj, but got Unknown
		//IL_048f: Expected I, but got Obj
		//IL_02bd: Expected I, but got Obj
		//IL_0323: Expected Obj, but got Ref
		//IL_033f: Expected VT, but got Ref
		//IL_0368: Expected VT, but got F4
		//IL_0387: Expected Obj, but got I4
		//IL_0970: Expected Obj, but got Ref
		//IL_03b0: Expected Obj, but got I4
		//IL_0404: Expected Obj, but got Ref
		//IL_0429: Expected Obj, but got I4
		//IL_043a: Expected I4, but got Obj
		//IL_0458: Expected Obj, but got I4
		int[] array = new int[stepCount];
		int num;
		TicketPile ticketPile;
		if (HiddenTickets__BackingField != null)
		{
			ticketPile = HiddenTickets__BackingField;
			if ((object)HiddenTickets__BackingField == null)
			{
				goto IL_0829;
			}
			int hiddenCardCount = HiddenTickets__BackingField.HiddenCardCount;
			num = hiddenCardCount;
		}
		else
		{
			num = 0;
			ticketPile = HiddenTickets__BackingField;
		}
		TicketPile ticketPile2;
		int[] key2;
		if (lyingOnCone != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1815598D0");
			int num2 = num;
			KeyValuePair<System.__Canon, System.__Canon> keyValuePair2 = default;
			KeyValuePair<System.__Canon, System.__Canon> keyValuePair = keyValuePair2;
			nint num3 = unchecked((nint)null);
			object obj = 1;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = default;
			bool flag2;
			KeyValuePair<System.__Canon, System.__Canon> keyValuePair3 = default;
			KeyValuePair<System.__Canon, System.__Canon> keyValuePair4 = default;
			object obj3 = default;
			float x = default;
			object obj5 = default;
			object obj7 = default;
			while (true)
			{
				bool flag = enumerator.MoveNext();
				flag2 = (flag ? 1 : 0) < (false ? 1 : 0);
				if (!flag)
				{
					break;
				}
				keyValuePair3.Deconstruct(out var key, out var value);
				Dictionary<TicketPile, bool[]> dictionary = startingInside;
				if (startingInside != null)
				{
					bool[] array2 = startingInside.get_Item((TicketPile)(object)key);
					bool flag3 = value == null;
					int num4 = 0;
					System.__Canon _Canon = value;
					object obj2 = 0;
					keyValuePair = keyValuePair4;
					num3 = 0;
					if (!flag3)
					{
						while (true)
						{
							int num5 = num4;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1026 @ r14_v13 (System.__Canon)+18]");
							if ((nint)num5 >= (nint)0)
							{
								break;
							}
							if (key != null)
							{
								PileTicket card = ((TicketPile)(object)key).GetCard(num4);
								if (obj == null)
								{
									obj = 1;
								}
								bool flag4 = card != null;
								num3 = unchecked((nint)null);
								dictionary = (Dictionary<TicketPile, bool[]>)(object)card;
								if (flag4)
								{
									bool flag5 = array2 == null;
									ticketPile = (TicketPile)(object)array2;
									if (flag5)
									{
										throw new NullReferenceException();
									}
									bool flag6 = num4 >= (nint)((MonoBehaviour)(object)array2).m_CancellationTokenSource;
									ticketPile = (TicketPile)(object)array2;
									if (flag6)
									{
										throw new IndexOutOfRangeException();
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v326 @ rsi_v12 (System.Int32)+20+v842 @ rax_v41 (System.Boolean[])]");
									if ((nint)0 != 0)
									{
										num = num2 + 1;
										num4++;
										num2 = num;
										num3 = unchecked((nint)null);
										dictionary = (Dictionary<TicketPile, bool[]>)(object)array2;
										continue;
									}
									int num6 = num4;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1026 @ r14_v13 (System.__Canon)+18]");
									bool flag7 = (nint)num6 >= (nint)0;
									ticketPile = (TicketPile)(object)array2;
									if (flag7)
									{
										throw new IndexOutOfRangeException();
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v326 @ rsi_v12 (System.Int32)+20+v1026 @ r14_v13 (System.__Canon)]");
									bool flag8 = (nint)0 == 0;
									num3 = unchecked((nint)null);
									dictionary = (Dictionary<TicketPile, bool[]>)(object)array2;
									if (!flag8)
									{
										Transform transform = base.transform;
										bool flag9 = (object)card == null;
										ticketPile = (TicketPile)(object)this;
										if (flag9)
										{
											throw new NullReferenceException();
										}
										Vector3 centre = card.Centre;
										bool flag10 = (object)transform == null;
										ticketPile = (TicketPile)(&obj3);
										if (flag10)
										{
											throw new NullReferenceException();
										}
										Vector3 vector = transform.InverseTransformPoint((Vector3)(&x));
										float num7 = height / (float)stepCount;
										keyValuePair = (KeyValuePair<System.__Canon, System.__Canon>)(vector.y / num7);
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F1570");
										object obj4 = stepCount - 1;
										object obj6;
										if ((nint)obj5 < 0)
										{
											obj6 = 0;
										}
										else
										{
											bool flag11 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
											obj6 = obj5;
											if (!flag11)
											{
												obj6 = obj4;
											}
										}
										bool flag12 = array == null;
										ticketPile = (TicketPile)(&obj7);
										if (flag12)
										{
											throw new NullReferenceException();
										}
										bool flag13 = (nint)obj6 >= array.Length;
										ticketPile = (TicketPile)(&obj7);
										if (flag13)
										{
											throw new IndexOutOfRangeException();
										}
										dictionary = (Dictionary<TicketPile, bool[]>)(array[obj6] + 1);
										array[obj6] = (int)dictionary;
										x = centre.x;
										_Canon = value;
										obj2 = 0;
										num3 = (nint)(&x);
									}
								}
								num4++;
								num = num2;
								continue;
							}
							throw new NullReferenceException();
						}
						continue;
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			object obj8 = stepCount + 1;
			int[] array3 = (cardsAboveStep = new int[obj8]);
			ticketPile2 = (TicketPile)(stepCount - 1);
			key2 = array3;
			if (flag2)
			{
				goto IL_055a;
			}
			object obj9 = ticketPile2 * 4;
			int[] array4 = (int[])(obj9 + 36);
			ticketPile = ticketPile2;
			while (true)
			{
				int[] array5 = cardsAboveStep;
				if (cardsAboveStep == null || array == null)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rax_v4 (System.Int32[])+FFFFFFFC+v206 @ rdx_v20 (System.Int32[])]");
				nint num8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v206 @ rdx_v20 (System.Int32[])+v112 @ r10_v6 (System.Int32[])]");
				object obj10 = num8 + 0;
				key2 = (int[])(array4 - 4);
				ticketPile2 = (TicketPile)(ticketPile - 1);
				bool flag14 = (nint)ticketPile >= array5.Length;
				ticketPile = ticketPile2;
				if (flag14)
				{
					continue;
				}
				goto IL_055a;
			}
		}
		goto IL_0829;
		IL_055a:
		if (stepCount <= 0)
		{
			goto IL_07e3;
		}
		object obj11 = 0;
		object obj12 = 32;
		ticketPile = ticketPile2;
		double num13 = default;
		while (true)
		{
			int[] array6 = cardsAboveStep;
			if (cardsAboveStep == null)
			{
				break;
			}
			int num9 = obj11 / stepCount;
			float num10 = 1f - (float)num9;
			bool[] array7 = ((Dictionary<TicketPile, bool[]>)(object)ticketPile).get_Item((TicketPile)(object)key2);
			float num11 = num10 * (float)num;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
			nint num12 = (nint)typeof(Math);
			bool[] array8 = ((Dictionary<TicketPile, bool[]>)(object)typeof(Math)).get_Item((TicketPile)(&num13));
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm6,xmm9\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1144 @ rcx_v21 (Il2CppClass<System.Math>)+DC]");
			double num14;
			if ((nint)0 >= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm7\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018068E53Fh\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1144 @ rcx_v21 (Il2CppClass<System.Math>)+DC]");
				if ((nint)0 == 0)
				{
					object obj13 = num13 & 1;
					bool flag15 = obj13 == null;
					num14 = num13;
					if (!flag15)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,xmm8\"");
						num14 = num13;
					}
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm6,xmm7\"");
					num14 = Math.Floor(num11);
				}
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm10\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018068E56Fh\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1144 @ rcx_v21 (Il2CppClass<System.Math>)+DC]");
				if ((nint)0 == 0)
				{
					object obj14 = num13 & 1;
					bool flag16 = obj14 == null;
					num14 = num13;
					if (!flag16)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm0,xmm8\"");
						num14 = num13;
					}
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm6,xmm7\"");
					num14 = Math.Ceiling(num11);
				}
			}
			double num15 = num14;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ rdi_v9+v214 @ rbx_v9 (System.Int32[])]");
			double num16 = num15 + 0.0;
			obj11++;
			obj12 += 4;
			bool flag17 = (nint)obj11 < stepCount;
			ticketPile2 = (TicketPile)(object)typeof(Math);
			key2 = (int[])(&num13);
			ticketPile = (TicketPile)(object)typeof(Math);
			if (flag17)
			{
				continue;
			}
			goto IL_07e3;
		}
		goto IL_0829;
		IL_07e3:
		int[] array9 = cardsAboveStep;
		bool flag18 = cardsAboveStep == null;
		ticketPile = ticketPile2;
		if (!flag18)
		{
			cardsLeft = array9[0];
			return;
		}
		goto IL_0829;
		IL_0829:
		throw new NullReferenceException();
	}

	internal void FindCardsRestingOnCone(List<PileTicket> loose, Predicate<PileTicket> isOnCone, Action<PileTicket> markOnCone)
	{
		//IL_0169: Expected I, but got Obj
		//IL_01b9: Expected Obj, but got I
		//IL_01c9: Expected Obj, but got I
		//IL_0064: Expected Obj, but got I4
		//IL_01a4: Expected Obj, but got I4
		//IL_002c: Expected I, but got Obj
		//IL_003c: Expected Obj, but got I
		//IL_0101: Expected Obj, but got I4
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		nint num = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v3 (Il2CppClass<GameScripts.TicketPiles.TicketPileCore+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v3+8]");
		Comparison<PileTicket> comparison = (Comparison<PileTicket>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v3+8]");
		if ((nint)0 == 0)
		{
			Comparison<PileTicket> comparison2 = (PileTicket card, PileTicket other) =>
			{
				//IL_0082: Expected I4, but got Obj
				if ((object)card != null)
				{
					Vector3 centre = card.Centre;
					float num5 = default;
					if ((object)other != null)
					{
						return num5.CompareTo(other.Centre.y);
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (int)ex;
			};
			nint num2 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ rax_v19 (Il2CppClass<GameScripts.TicketPiles.TicketPileCore+<>c>)+98]");
			object obj = 0;
			comparison = comparison2;
		}
		((List<System.__Canon>)(object)loose).Sort((Comparison<System.__Canon>)comparison);
		object obj2 = 0;
		PileTicket pileTicket = default;
		do
		{
			int num3 = 0;
			object obj3 = 0;
			while ((nint)obj3 < loose._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				if (!RestsOnCone(pileTicket, isOnCone))
				{
					int num4 = num3 + 1;
					((List<System.__Canon>)(object)loose).set_Item(num3, (System.__Canon)(object)pileTicket);
					obj3++;
					num3 = num4;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [markOnCone @ r9 (System.Action`1<GameScripts.TicketPiles.PileTicket>)+18] (should have been resolved before IL gen)");
					obj3++;
				}
			}
			object obj4 = loose._size - num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF0690");
			if (num3 < loose._size)
			{
				obj2++;
				continue;
			}
			break;
		}
		while ((nint)obj2 < 4);
	}

	private unsafe bool RestsOnCone(PileTicket card, Predicate<PileTicket> isOnCone)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0059: Expected I, but got Obj
		//IL_0069: Expected Obj, but got I
		//IL_012b: Expected I, but got Obj
		//IL_013b: Expected Obj, but got I
		//IL_0156: Expected I, but got Obj
		//IL_03c4: Expected Obj, but got I
		//IL_017b: Expected VT, but got Ref
		//IL_0189: Expected VT, but got Ref
		//IL_01d7: Expected VT, but got Ref
		//IL_01f6: Expected Obj, but got I4
		//IL_01ff: Expected Obj, but got I4
		//IL_043b: Expected I, but got Obj
		//IL_044b: Expected Obj, but got I
		//IL_03e4: Expected I4, but got Obj
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Expected Obj, but got Unknown
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Expected Obj, but got Unknown
		//IL_027d: Expected VT, but got Obj
		//IL_0286: Expected Ref, but got VT
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Expected Obj, but got Unknown
		//IL_02ca: Expected Obj, but got I4
		//IL_0393: Expected Obj, but got I
		//IL_0327: Expected Obj, but got I4
		object obj2 = default;
		object obj = (object)(&obj2);
		BoxCollider collider = card.Collider;
		Vector3 size = collider.size;
		Transform transform = collider.transform;
		Vector3 lossyScale = transform.lossyScale;
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v447 @ rax_v10 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj3 = 0;
		_ = lossyScale.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v451 @ rcx_v8+C]");
		_ = 0;
		float num2 = size.z * lossyScale.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v451 @ rcx_v8+14]");
		float num3 = 0f * 0.001f;
		float num4 = num2 * 0.5f;
		float num5 = num4 - num3;
		GameObject gameObject = card.gameObject;
		int layer = gameObject.layer;
		GameObject gameObject2 = base.gameObject;
		int layer2 = gameObject2.layer;
		Vector3 centre = card.Centre;
		nint num6 = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v491 @ rax_v18 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v492 @ rcx_v15+2C]");
		_ = 0;
		nint num7 = (nint)typeof(TicketPileCore);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v507 @ rax_v21 (Il2CppClass<GameScripts.TicketPiles.TicketPileCore>)+98]");
		object results = 0;
		Transform transform2 = collider.transform;
		Quaternion rotation = transform2.rotation;
		Vector3 halfExtents = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 128));
		Vector3 center = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 112));
		_ = centre.z;
		_ = rotation.x;
		_ = centre.x;
		object obj5 = default;
		Quaternion orientation = default;
		float maxDistance = default;
		int layerMask = default;
		QueryTriggerInteraction queryTriggerInteraction = default;
		int num8 = Physics.BoxCastNonAlloc(center, halfExtents, (Vector3)(&obj5), (RaycastHit[])results, orientation, maxDistance, layerMask, queryTriggerInteraction);
		bool flag = num8 <= 0;
		object obj6 = 0;
		object obj7 = 0;
		TicketPileCore ticketPileCore = this;
		if (!flag)
		{
			object obj15 = default;
			while (true)
			{
				nint num9 = (nint)typeof(TicketPileCore);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v197 @ rcx_v23 (Il2CppClass<GameScripts.TicketPiles.TicketPileCore>)+98]");
				object obj8 = 0;
				object obj9 = obj8;
				object obj10 = obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ r8_v10+18]");
				if ((nint)obj10 < 0)
				{
					object obj11 = obj9 + 32;
					object obj12 = obj6 * 2;
					object obj13 = obj6 + obj12;
					object obj14 = obj13 << 4;
					RaycastHit raycastHit = (RaycastHit)(obj14 + obj11);
					Collider collider2 = ((RaycastHit*)raycastHit)->collider;
					MeshCollider meshCollider = ticketPileCore.ConeCollider;
					if (obj7 == null)
					{
						obj7 = 1;
					}
					if (collider2 != meshCollider)
					{
						if (collider2.TryGetComponent<PileTicket>(out var component))
						{
							if (obj7 == null)
							{
								obj7 = 1;
							}
							if (component != card)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [isOnCone @ r8 (System.Predicate`1<GameScripts.TicketPiles.PileTicket>)+18] (should have been resolved before IL gen)");
								if (obj15 != null)
								{
									goto IL_0398;
								}
							}
						}
						obj6++;
						if ((nint)obj6 >= num8)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ rbp_v1+50]");
						ticketPileCore = (TicketPileCore)0;
						continue;
					}
					goto IL_0398;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (byte)(int)ex != 0;
				IL_0398:
				return true;
			}
		}
		return false;
	}

	private bool IsOnConeAsPoured(PileTicket card)
	{
		//IL_00ba: Expected I4, but got Obj
		TicketPile pile = card.Pile;
		int num = card.Index__BackingField;
		if (lyingOnCone != null)
		{
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)lyingOnCone).TryGetValue((System.__Canon)(object)pile, out System.__Canon value);
			if (!flag)
			{
				return flag;
			}
			if (value != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rbx_v4 (System.Int32)+20+v61 @ stack_10_v4 (System.__Canon)]");
				bool flag2 = (nint)0 == 0;
				return !flag2;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private bool IsOnConeAsPoured(TicketPile pile, int cardIndex)
	{
		//IL_008b: Expected I4, but got Obj
		bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)lyingOnCone).TryGetValue((System.__Canon)(object)pile, out System.__Canon _);
		if (!flag)
		{
			return flag;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ stack_8_v4 (System.__Canon)+18]");
		if ((nint)cardIndex < (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [cardIndex @ r8 (System.Int32)+20+v47 @ stack_8_v4 (System.__Canon)]");
			bool flag2 = (nint)0 == 0;
			return !flag2;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
	}

	private bool IsCarried(PileTicket card)
	{
		//IL_002b: Expected I4, but got Obj
		if (carriedSlots != null)
		{
			return carriedSlots.ContainsKey(card);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public unsafe void RestoreSunkDepth(float depth, int steps)
	{
		//IL_02d8: Invalid comparison between I4 and F4
		//IL_02e6: Expected I4, but got F4
		//IL_0305: Invalid comparison between I4 and F4
		//IL_0030: Invalid comparison between I4 and F4
		//IL_00a8: Expected I, but got Obj
		//IL_00b8: Expected Obj, but got I
		//IL_00c8: Expected F4, but got I
		//IL_0058: Expected F4, but got I4
		//IL_0106: Expected F4, but got I4
		//IL_010f: Expected Obj, but got I4
		//IL_0114: Expected I, but got Obj
		//IL_0124: Expected F4, but got I
		//IL_0129: Expected I, but got Obj
		//IL_02bb: Expected VT, but got Ref
		//IL_01b6: Expected Obj, but got I4
		//IL_0242: Expected I4, but got F4
		//IL_024f: Expected VT, but got Ref
		bool flag = 0f < depth;
		int num = (int)depth;
		float num2 = depth;
		float num4;
		if (!flag)
		{
			float num3 = height / (float)stepCount;
			num2 = num3 * (float)steps;
			bool flag2 = !(0f > num2);
			num = steps;
			if (!flag2)
			{
				num4 = 0f;
				num = steps;
				goto IL_02fc;
			}
		}
		num4 = height;
		if (!(num2 > height))
		{
			num4 = num2;
		}
		goto IL_02fc;
		IL_02fc:
		if (!(0f < num4))
		{
			return;
		}
		nint num5 = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v141 @ rax_v3 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rcx_v3+24]");
		float num6 = 0f;
		float num8 = default;
		float num7 = num8 * num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rcx_v3+2C]");
		float num9 = 0f * num4;
		TicketRoom ticketRoom = Room;
		float num10 = 0f;
		object obj2 = 0;
		nint num11 = unchecked((nint)null);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rcx_v3+24]");
		float num12 = 0f;
		nint num13 = unchecked((nint)null);
		object obj3 = default;
		TicketPile ticketPile = default;
		TicketPile ticketPile2 = default;
		TicketPile pile = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			if (num13 >= (nint)obj3)
			{
				break;
			}
			int num14 = 0;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				int pouredCardCount = ticketPile.PouredCardCount;
				if (num14 >= pouredCardCount)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				PileTicket card = ticketPile2.GetCard(num14);
				if (obj2 == null)
				{
					obj2 = 1;
				}
				if (card != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					if (Rides(pile, num14))
					{
						Transform transform = card.transform;
						Vector3 position = transform.position;
						num6 = position.x;
						num10 = num8 + num7;
						num = (int)(position.z + num9);
						transform.position = (Vector3)(&num12);
						num12 = num8;
					}
				}
				num14++;
			}
			nint num15 = num11 + 1;
			num11 = num15;
			num13 = num15;
		}
		Transform transform2 = base.transform;
		Vector3 position2 = transform2.position;
		transform2.position = (Vector3)(&num12);
		SunkDepth__BackingField = num4;
	}

	public void ReturnCardsToCone()
	{
		//IL_0034: Expected Obj, but got I4
		//IL_003d: Expected Obj, but got I4
		//IL_0046: Expected Obj, but got I4
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected Obj, but got Unknown
		//IL_00d3: Expected Obj, but got I4
		//IL_013d: Expected Obj, but got I4
		//IL_0146: Expected Obj, but got I4
		TicketRoom ticketRoom = Room;
		int ticketsInPiles = ticketRoom.TicketsInPiles;
		cardsLeft = ticketsInPiles;
		TicketRoom ticketRoom2 = Room;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = default;
		TicketPile ticketPile = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			int num = 0;
			object obj5 = obj3;
			while (true)
			{
				int placedCardCount = ticketPile.PlacedCardCount;
				if (num >= placedCardCount)
				{
					break;
				}
				PileTicket card = ticketPile.GetCard(num);
				if (obj == null)
				{
					obj = 1;
				}
				if (card != null && !card.IsAwake)
				{
					bool flag = IsAllUnderFloor(card);
					object obj6 = obj5;
					if (!flag)
					{
						bool flag2 = StartsInside(ticketPile, num);
						bool flag3 = !flag2;
						obj6 = 0;
						obj5 = 0;
						if (flag3)
						{
							goto IL_016e;
						}
					}
					ticketPile.ReturnToCone(card);
					obj5 = obj6;
				}
				goto IL_016e;
				IL_016e:
				num++;
			}
			obj3++;
			obj2 = obj3;
		}
		FindCarriedCards();
		WatchIfOwed();
	}

	private bool StartsInside(TicketPile pile, int cardIndex)
	{
		//IL_00e0: Expected I4, but got Obj
		if (((Dictionary<System.__Canon, System.__Canon>)(object)startingInside).TryGetValue((System.__Canon)(object)pile, out System.__Canon _))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ stack_8_v4 (System.__Canon)+18]");
			if ((nint)cardIndex < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ stack_8_v4 (System.__Canon)+18]");
				if ((nint)cardIndex >= (nint)0)
				{
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					return (byte)(int)ex != 0;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [cardIndex @ r8 (System.Int32)+20+v47 @ stack_8_v4 (System.__Canon)]");
				if ((nint)0 != 0)
				{
					bool flag = pile.HasMoved(cardIndex);
					return (byte)((flag ? 1u : 0u) ^ 1u) != 0;
				}
			}
		}
		return false;
	}

	private unsafe void FindCarriedCards()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_01f6: Expected I, but got Obj
		//IL_032d: Expected Obj, but got I
		//IL_033d: Expected Obj, but got I
		//IL_0222: Expected I, but got Obj
		//IL_0232: Expected Obj, but got I
		//IL_00ad: Expected Obj, but got I4
		//IL_0135: Expected VT, but got Ref
		List<PileTicket> list = new List<PileTicket>();
		TicketRoom ticketRoom = Room;
		object obj = 0;
		int num = 0;
		int num2 = 0;
		object obj2 = default;
		TicketPile ticketPile = default;
		TicketPile ticketPile2 = default;
		TicketPile pile = default;
		float x = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			if (num >= (nint)obj2)
			{
				break;
			}
			int num3 = 0;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				int placedCardCount = ticketPile.PlacedCardCount;
				if (num3 >= placedCardCount)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				PileTicket card = ticketPile2.GetCard(num3);
				if (obj == null)
				{
					obj = 1;
				}
				if (card != null && !card.IsAwake && !IsCarried(card))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					if (!Rides(pile, num3))
					{
						Vector3 centre = card.Centre;
						bool flag = LiesWithin((Vector3)(&x), 2.5f);
						bool flag2 = !flag;
						x = centre.x;
						float num4 = 2.5f;
						if (!flag2)
						{
							list.Add(card);
							num3++;
							x = centre.x;
							num4 = 2.5f;
							continue;
						}
					}
					else
					{
						Carry(card);
					}
				}
				num3++;
			}
			int num5 = num2 + 1;
			num = num5;
			num2 = num5;
		}
		nint num6 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rcx_v9 (Il2CppClass<GameScripts.TicketPiles.TicketPileCore+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v384 @ rax_v10+10]");
		Comparison<PileTicket> comparison = (Comparison<PileTicket>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v384 @ rax_v10+10]");
		if ((nint)0 == 0)
		{
			Comparison<PileTicket> comparison2 = (PileTicket pileTicket, PileTicket other) =>
			{
				//IL_0082: Expected I4, but got Obj
				if ((object)pileTicket != null)
				{
					Vector3 centre2 = pileTicket.Centre;
					float num9 = default;
					if ((object)other != null)
					{
						return num9.CompareTo(other.Centre.y);
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (int)ex;
			};
			nint num7 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v410 @ rax_v19 (Il2CppClass<GameScripts.TicketPiles.TicketPileCore+<>c>)+98]");
			object obj3 = 0;
			comparison = comparison2;
		}
		((List<System.__Canon>)(object)list).Sort((Comparison<System.__Canon>)comparison);
		PileTicket card2 = default;
		for (int num8 = 0; num8 < list._size; num8++)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			LookAt(card2);
		}
	}

	private void CountTakenCard(PileTicket card, Ticket ticket)
	{
		int num = cardsLeft - 1;
		cardsLeft = num;
		if (!IsSinking__BackingField)
		{
			bool flag = ((HashSet<System.__Canon>)(object)leaning).Remove((System.__Canon)(object)card);
			StopCarrying(card);
		}
		else
		{
			bool flag2 = changedWhileSinking.Add(card);
		}
		WatchIfOwed();
	}

	private void Forget(PileTicket card)
	{
		if (!IsSinking__BackingField)
		{
			bool flag = ((HashSet<System.__Canon>)(object)leaning).Remove((System.__Canon)(object)card);
			StopCarrying(card);
		}
		else
		{
			bool flag2 = changedWhileSinking.Add(card);
		}
	}

	private void LookAtFrozenCard(PileTicket card)
	{
		bool flag = IsSinking__BackingField;
		TicketPileCore ticketPileCore = this;
		PileTicket item = card;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 40 Invalid \"Jump target not found in method: 0x180691380\"");
			TicketPileCore ticketPileCore2 = default;
			ticketPileCore = ticketPileCore2;
			PileTicket pileTicket = default;
			item = pileTicket;
		}
		bool flag2 = ticketPileCore.changedWhileSinking.Add(item);
	}

	private unsafe void LookAt(PileTicket card)
	{
		//IL_002c: Expected Obj, but got I4
		//IL_006e: Expected Obj, but got I4
		//IL_0133: Expected VT, but got Ref
		((Stack<System.__Canon>)(object)cardsToLookAt).Push((System.__Canon)(object)card);
		Stack<PileTicket> stack = cardsToLookAt;
		object obj = 0;
		float x = default;
		object obj2 = default;
		for (; stack._size > 0; stack = cardsToLookAt)
		{
			System.__Canon _Canon = ((Stack<System.__Canon>)(object)cardsToLookAt).Pop();
			if (obj == null)
			{
				obj = 1;
			}
			if (!((UnityEngine.Object)(object)_Canon != null))
			{
				continue;
			}
			GameObject gameObject = ((Component)(object)_Canon).gameObject;
			if (!gameObject.activeInHierarchy || ((PileTicket)(object)_Canon).IsAwake || IsCarried((PileTicket)(object)_Canon))
			{
				continue;
			}
			bool flag = ((HashSet<System.__Canon>)(object)leaning).Remove(_Canon);
			if (!IsAllUnderFloor((PileTicket)(object)_Canon))
			{
				Vector3 centre = ((PileTicket)(object)_Canon).Centre;
				bool flag2 = LiesWithin((Vector3)(&x), 2.5f);
				bool flag3 = !flag2;
				x = centre.x;
				float x2 = centre.x;
				if (flag3)
				{
					continue;
				}
				x2 = LowestCornerHeight((PileTicket)(object)_Canon);
				if (!(-0.01f > x2))
				{
					Predicate<PileTicket> isOnCone = IsCarried;
					bool flag4 = RestsOnCone((PileTicket)(object)_Canon, isOnCone);
					bool flag5 = !flag4;
					x = centre.x;
					if (flag5)
					{
						continue;
					}
					x2 = (float)obj2 - floorHeight;
					if (!(x2 > 0.1f))
					{
						bool flag6 = leaning.Add((PileTicket)(object)_Canon);
						x = centre.x;
						continue;
					}
				}
				Carry((PileTicket)(object)_Canon);
				x = centre.x;
			}
			else
			{
				TicketPile pile = ((PileTicket)(object)_Canon).Pile;
				pile.ReturnToCone((PileTicket)(object)_Canon);
			}
		}
	}

	private unsafe void Carry(PileTicket card)
	{
		//IL_0130: Expected VT, but got Ref
		//IL_017a: Expected Obj, but got I
		//IL_01fb: Expected Obj, but got I
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Expected VT, but got Unknown
		//IL_0352: Expected Ref, but got VT
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Expected VT, but got Unknown
		//IL_036a: Expected Ref, but got VT
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected VT, but got Unknown
		//IL_026e: Expected Ref, but got VT
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Expected VT, but got Unknown
		//IL_029e: Expected Ref, but got VT
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected VT, but got Unknown
		//IL_0223: Expected Ref, but got VT
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected VT, but got Unknown
		//IL_024c: Expected Ref, but got VT
		//IL_02c7: Expected VT, but got Ref
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected VT, but got Unknown
		//IL_02e3: Expected Ref, but got VT
		List<PileTicket> list = carried;
		((Dictionary<System.__Canon, int>)(object)carriedSlots).set_Item((System.__Canon)(object)card, list._size);
		List<System.__Canon> list2 = (List<System.__Canon>)(object)carried;
		int version = list2._version + 1;
		list2._version = version;
		System.__Canon[] items = list2._items;
		if (list2._size >= items.Length)
		{
			list2.AddWithResize((System.__Canon)(object)card);
		}
		else
		{
			int size = list2._size + 1;
			list2._size = size;
			int num = default;
			items[num] = (System.__Canon)(object)card;
		}
		List<float> list3 = carriedTops;
		Vector3 centre = card.Centre;
		BoxCollider collider = card.Collider;
		Transform transform = card.transform;
		Quaternion rotation = transform.rotation;
		float num3 = default;
		float num2 = HalfHeight(collider, (Quaternion)(&num3));
		Transform transform2 = base.transform;
		Vector3 position = transform2.position;
		float num4 = num2 + centre.y;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rbx_v3 (System.Collections.Generic.List`1<System.Single>)+10]");
		object obj = 0;
		float item = num4 - position.y;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rbx_v3 (System.Collections.Generic.List`1<System.Single>)+1C]");
		_ = (nint)0 + (nint)1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rbx_v3 (System.Collections.Generic.List`1<System.Single>)+18]");
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rdx_v13+18]");
		if (num5 >= 0)
		{
			list3.AddWithResize(item);
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rbx_v3 (System.Collections.Generic.List`1<System.Single>)+18]");
			object obj2 = (nint)0 + (nint)1;
		}
		TransformAccessArray transformAccessArray = (TransformAccessArray)(this + 96);
		int length = ((TransformAccessArray*)transformAccessArray)->length;
		TransformAccessArray transformAccessArray2 = (TransformAccessArray)(this + 96);
		int capacity = ((TransformAccessArray*)transformAccessArray2)->capacity;
		if (length == capacity)
		{
			TransformAccessArray transformAccessArray3 = (TransformAccessArray)(this + 96);
			int capacity2 = ((TransformAccessArray*)transformAccessArray3)->capacity;
			TransformAccessArray transformAccessArray4 = (TransformAccessArray)(this + 96);
			int capacity3 = capacity2 + capacity2;
			((TransformAccessArray*)transformAccessArray4)->capacity = capacity3;
		}
		TransformAccessArray transformAccessArray5 = (TransformAccessArray)(this + 96);
		((TransformAccessArray*)transformAccessArray5)->Add(card.Model__BackingField);
		Vector3 localPosition = card.Model__BackingField.localPosition;
		NativeList<Vector3> nativeList = (NativeList<Vector3>)(this + 104);
		Vector3 value = default;
		((NativeList<Vector3>*)nativeList)->Add(ref value);
		Transform parent = card.Model__BackingField.parent;
		object obj3 = default;
		Vector3 vector = parent.InverseTransformVector((Vector3)(&obj3));
		NativeList<Vector3> nativeList2 = (NativeList<Vector3>)(this + 112);
		((NativeList<Vector3>*)nativeList2)->Add(ref value);
		TicketPile pile = card.Pile;
		if (!Rides(pile, card.Index__BackingField))
		{
			QueueCardsLyingOn(card);
		}
	}

	private unsafe void QueueCardsLyingOn(PileTicket card)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_006d: Expected I, but got Obj
		//IL_007d: Expected Obj, but got I
		//IL_0125: Expected I, but got Obj
		//IL_03ab: Expected Obj, but got I
		//IL_0169: Expected VT, but got Ref
		//IL_0184: Expected VT, but got Ref
		//IL_0197: Expected VT, but got Ref
		//IL_01d5: Expected Obj, but got I
		//IL_0208: Expected Obj, but got I4
		//IL_0211: Expected Obj, but got I4
		//IL_021a: Expected Obj, but got I4
		//IL_03f5: Expected I, but got Obj
		//IL_0405: Expected Obj, but got I
		//IL_0415: Expected Obj, but got I
		//IL_024a: Expected Obj, but got I
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Expected Obj, but got Unknown
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Expected Obj, but got Unknown
		//IL_0277: Expected Obj, but got I
		//IL_02bb: Expected Obj, but got I
		//IL_02a5: Expected Obj, but got I4
		//IL_02df: Expected Obj, but got I
		//IL_0302: Expected Obj, but got I
		//IL_031b: Invalid comparison between F4 and I
		//IL_0349: Expected Obj, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		BoxCollider collider = card.Collider;
		Vector3 size = collider.size;
		_ = size.x;
		_ = size.z;
		Transform transform = collider.transform;
		Vector3 lossyScale = transform.lossyScale;
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v405 @ rax_v11 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj3 = 0;
		Vector3 centre = card.Centre;
		_ = centre.x;
		_ = centre.z;
		_ = centre.z;
		_ = lossyScale.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v406 @ rcx_v8+C]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+6F]");
		float num2 = 0f * lossyScale.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v406 @ rcx_v8+14]");
		float num3 = 0f * 0.02f;
		float num4 = num2 * 0.5f;
		float num5 = num4 + num3;
		nint num6 = (nint)typeof(TicketPileCore);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v449 @ rax_v14 (Il2CppClass<GameScripts.TicketPiles.TicketPileCore>)+98]");
		object obj4 = 0;
		Transform transform2 = collider.transform;
		Quaternion rotation = transform2.rotation;
		GameObject gameObject = card.gameObject;
		int layer = gameObject.layer;
		Quaternion orientation = (Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 57));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+7F]");
		_ = 0;
		Vector3 halfExtents = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 105));
		Vector3 center = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 89));
		_ = rotation.x;
		_ = centre.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v452 @ rax_v15+8]");
		int mask = default;
		QueryTriggerInteraction queryTriggerInteraction = default;
		int num7 = Physics.OverlapBoxNonAlloc(center, halfExtents, (Collider[])0, orientation, mask, queryTriggerInteraction);
		if (num7 <= 0)
		{
			return;
		}
		object obj5 = 0;
		object obj6 = 0;
		object obj7 = 32;
		BoxCollider boxCollider = collider;
		object obj10;
		do
		{
			nint num8 = (nint)typeof(TicketPileCore);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v545 @ rax_v27 (Il2CppClass<GameScripts.TicketPiles.TicketPileCore>)+98]");
			object obj8 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v163 @ rcx_v21+8]");
			object obj9 = 0;
			ref PileTicket component = ref System.Runtime.CompilerServices.Unsafe.As<object, PileTicket>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 121));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v155 @ rax_v28+v122 @ rsi_v8]");
			if (((Component)0).TryGetComponent<PileTicket>(out component))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-79]");
				boxCollider = (BoxCollider)0;
				if (obj5 == null)
				{
					obj5 = 1;
				}
				if (boxCollider != card)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-79]");
					if (!((PileTicket)0).IsAwake)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-79]");
						if (!IsCarried((PileTicket)0))
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-79]");
							float y = ((PileTicket)0).Centre.y;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-45]");
							if (y > 0f)
							{
								Stack<PileTicket> stack = cardsToLookAt;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-79]");
								((Stack<System.__Canon>)(object)stack).Push((System.__Canon)0);
							}
						}
					}
				}
			}
			obj6++;
			obj7 += 8;
			obj10 = obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+6F]");
		}
		while ((nint)obj10 < 0);
	}

	private unsafe void StopCarrying(PileTicket card)
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected VT, but got Unknown
		//IL_0113: Expected Ref, but got VT
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		if (carriedSlots.Remove(card, out var value))
		{
			List<PileTicket> list = carried;
			int num = list._size - 1;
			if (value != num)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				System.__Canon _Canon = default;
				((List<System.__Canon>)(object)carried).set_Item(value, _Canon);
				float value2 = carriedTops.get_Item(num);
				carriedTops.set_Item(value, value2);
				((Dictionary<System.__Canon, int>)(object)carriedSlots).set_Item(_Canon, value);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
			carriedTops.RemoveAt(num);
			TransformAccessArray transformAccessArray = (TransformAccessArray)(this + 96);
			((TransformAccessArray*)transformAccessArray)->RemoveAtSwapBack(value);
			object obj = this + 104;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E28D70");
			object obj2 = this + 112;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E28D70");
		}
	}

	private void WatchIfOwed()
	{
		//IL_00b8: Invalid comparison between F4 and I4
		//IL_0098: Invalid comparison between F4 and I4
		if (watching == null)
		{
			float num = TargetDepth();
			TicketPileCoreConfig ticketPileCoreConfig = config;
			float num2 = num - SunkDepth__BackingField;
			if ((!(num2 < ticketPileCoreConfig.SinkStep__BackingField) || (cardsLeft <= 0 && num2 > 0f)) && num2 > 0f)
			{
				CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
				watching = cancellationTokenSource;
				CancellationToken token = watching.Token;
				AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
				_003CWatch_003Ed__119 stateMachine = default;
				asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			}
		}
	}

	private float SinkOwed()
	{
		//IL_0093: Expected F4, but got I4
		//IL_0076: Invalid comparison between F4 and I4
		float num = TargetDepth();
		TicketPileCoreConfig ticketPileCoreConfig = config;
		float num2 = num - SunkDepth__BackingField;
		if (num2 < ticketPileCoreConfig.SinkStep__BackingField && (cardsLeft > 0 || !(num2 > 0f)))
		{
			num2 = 0f;
		}
		return num2;
	}

	private float TargetDepth()
	{
		//IL_0213: Expected F4, but got I4
		//IL_008b: Expected Obj, but got I4
		//IL_00a6: Expected Obj, but got I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_00cb: Expected Obj, but got I4
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected Obj, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		//IL_01b0: Expected Obj, but got I4
		//IL_01cf: Expected Obj, but got I4
		if (cardsAboveStep != null)
		{
			int[] array = cardsAboveStep;
			if (cardsLeft < array[0])
			{
				if (cardsLeft > 0)
				{
					object obj = stepCount - 1;
					bool flag = (nint)obj <= 0;
					object obj2 = 0;
					if (!flag)
					{
						object obj3 = array + 36;
						object obj4 = 0;
						bool flag3;
						do
						{
							bool flag2 = cardsLeft > (nint)obj3;
							obj2 = obj4;
							if (flag2)
							{
								break;
							}
							obj2 = obj4 + 1;
							obj3 += 4;
							flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
							obj4 = obj2;
						}
						while (flag3);
					}
					int[] array2 = cardsAboveStep;
					int[] array3 = cardsAboveStep;
					object obj5 = obj2 + 1;
					float num;
					if (array2[obj2] > array3[obj5])
					{
						object obj6 = array2[obj2] - cardsLeft;
						object obj7 = array2[obj2] - array3[obj5];
						num = (float)obj6 / (float)obj7;
					}
					else
					{
						num = 1f;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,dword ptr [rdi+2Ch]\"");
					float num2 = height / 0f;
					float slopeLength = SlopeLength;
					float num3 = roundTopRadius * slopeLength;
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,dword ptr [rdi+2Ch]\"");
					float num4 = num3 / footRadius;
					float num5 = height / 0f;
					float num6 = height - num4;
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,ebx\"");
					float num7 = num6 + roundTopRadius;
					float num8 = num7 - num5;
					float num9 = num * num2;
					if (!(num8 > num9))
					{
						num9 = num8;
					}
					return num9;
				}
				return TopHeight;
			}
		}
		return 0f;
	}

	private void StartWatching()
	{
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		watching = cancellationTokenSource;
		CancellationToken token = watching.Token;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CWatch_003Ed__119 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private void StopWatching()
	{
		if (watching != null)
		{
			watching.Cancel();
			watching.Dispose();
			watching = null;
		}
	}

	private UniTaskVoid Watch(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CWatch_003Ed__119 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private unsafe UniTask WaitForFallsToEnd(CancellationToken cancellationToken)
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CWaitForFallsToEnd_003Ed__120 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private unsafe UniTask Sink(float distance, CancellationToken cancellationToken)
	{
		//IL_0052: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CSink_003Ed__121 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private void MoveModels(float shift)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		object obj = this + 104;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E204E0");
		object obj2 = this + 112;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E204E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180964D70");
		JobHandle jobHandle = default;
		jobHandle.Complete();
		lining.Lower(shift);
	}

	private unsafe UniTask LandCarriedCards(Vector3 drop, CancellationToken cancellationToken)
	{
		//IL_004c: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CLandCarriedCards_003Ed__123 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private unsafe void LandCarriedCards(int first, int end, Vector3 drop)
	{
		//IL_0395: Expected VT, but got I4
		//IL_0102: Expected Obj, but got I4
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected Obj, but got Unknown
		//IL_012b: Expected VT, but got I4
		//IL_013b: Expected Obj, but got F4
		//IL_0143: Expected F4, but got Ref
		//IL_008c: Expected I4, but got Obj
		//IL_016b: Invalid comparison between VT and I4
		//IL_03c2: Expected Obj, but got Ref
		//IL_00d7: Expected I4, but got Obj
		//IL_00d7: Expected Obj, but got I
		//IL_00e0: Expected VT, but got I4
		//IL_01a7: Expected Obj, but got VT
		//IL_03f3: Expected VT, but got I4
		//IL_03fb: Expected VT, but got Ref
		//IL_01bc: Expected Obj, but got I
		//IL_01d2: Expected VT, but got Ref
		//IL_01d2: Expected Obj, but got I
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Expected Obj, but got Unknown
		//IL_0190: Expected VT, but got I4
		//IL_01f4: Expected Obj, but got I
		//IL_0438: Expected VT, but got Ref
		//IL_0441: Expected VT, but got I4
		//IL_0449: Expected VT, but got Ref
		//IL_023c: Expected Obj, but got I
		//IL_0286: Expected VT, but got Ref
		//IL_02ba: Expected VT, but got I
		//IL_032c: Expected F4, but got Obj
		//IL_030a: Expected VT, but got I
		Dictionary<TicketPile, List<PileTicket>>.ValueCollection values = shiftedByPile.Values;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
		Vector3 vector = drop;
		int num = 0;
		object obj = default;
		TicketPile ticketPile = default;
		object obj2 = default;
		float num2 = default;
		object obj7 = default;
		UnityEngine.Object obj8 = default;
		object obj10 = default;
		float num4 = default;
		Vector3 vector4 = default;
		object obj11 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = default;
		KeyValuePair<System.__Canon, System.__Canon> keyValuePair2 = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
			if (obj != null)
			{
				if ((object)ticketPile == null)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v193 @ stack_-128 (GameScripts.TicketPiles.TicketPile)+1C]");
				_ = (nint)0 + (nint)1;
				num = (int)((MonoBehaviour)ticketPile).m_CancellationTokenSource;
				((MonoBehaviour)ticketPile).m_CancellationTokenSource = null;
				if ((nint)((MonoBehaviour)ticketPile).m_CancellationTokenSource > 0)
				{
					Array.Clear((Array)(nint)((UnityEngine.Object)ticketPile).m_CachedPtr, 0, (int)((MonoBehaviour)ticketPile).m_CancellationTokenSource);
					vector = (Vector3)0;
				}
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			if (first < (nint)obj2)
			{
				object obj3 = first * 2;
				object obj4 = first + obj3;
				object obj5 = obj4 << 2;
				System.__Canon value = null;
				KeyValuePair<System.__Canon, System.__Canon> keyValuePair = (KeyValuePair<System.__Canon, System.__Canon>)0;
				Vector3 vector2 = vector;
				object obj6 = num2;
				num2 = (nint)(&obj7);
				int num3 = first;
				Vector3 vector3 = drop;
				bool flag3;
				do
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (keyValuePair == (KeyValuePair<System.__Canon, System.__Canon>)(object)0)
					{
						keyValuePair = (KeyValuePair<System.__Canon, System.__Canon>)1;
					}
					if (obj8 != null)
					{
						NativeList<Vector3> nativeList = carriedModelRests;
						object obj9 = nativeList;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v396 @ rax_v32+v183 @ r14_v9]");
						obj6 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v736 @ rax_v27 (UnityEngine.Object)+28]");
						((Transform)0).localPosition = (Vector3)(&obj10);
						bool isAwake = ((PileTicket)obj8).IsAwake;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v396 @ rax_v32+v183 @ r14_v9]");
						obj10 = 0;
						if (!isAwake)
						{
							GameObject gameObject = ((Component)obj8).gameObject;
							bool activeInHierarchy = gameObject.activeInHierarchy;
							bool flag = !activeInHierarchy;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v396 @ rax_v32+v183 @ r14_v9]");
							obj10 = 0;
							if (!flag)
							{
								Transform transform = ((Component)obj8).transform;
								float x = vector3.x;
								Vector3 position = transform.position;
								transform.position = (Vector3)(&num4);
								TicketPile pile = ((PileTicket)obj8).Pile;
								bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)(object)shiftedByPile).TryGetValue((System.__Canon)(object)pile, out value);
								vector2 = (Vector3)0;
								if (!flag2)
								{
									TicketPile pile2 = ((PileTicket)obj8).Pile;
									List<PileTicket> list = new List<PileTicket>();
									((Dictionary<System.__Canon, System.__Canon>)(object)shiftedByPile).set_Item((System.__Canon)(object)pile2, (System.__Canon)(object)list);
									value = (System.__Canon)(object)list;
									vector2 = (Vector3)0;
									vector3 = vector4;
								}
								((List<PileTicket>)(object)value).Add((PileTicket)obj8);
								num4 = (float)obj11;
								obj10 = obj6;
								obj6 = obj11;
							}
						}
					}
					num3++;
					obj5 += 12;
					flag3 = num3 < (nint)obj2;
					vector = vector2;
				}
				while (flag3);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1815598D0");
			Vector3 vector5 = (Vector3)0;
			while (true)
			{
				if (enumerator.MoveNext())
				{
					keyValuePair2.Deconstruct(out var key, out var value2);
					bool flag4 = value2 == null;
					TicketPile ticketPile2 = (TicketPile)(&keyValuePair2);
					if (!flag4)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v586 @ stack_-E8_v6 (System.__Canon)+18]");
						bool flag5 = (nint)0 <= (nint)0;
						vector = (Vector3)0;
						vector5 = (Vector3)(&value2);
						if (!flag5)
						{
							if (key == null)
							{
								break;
							}
							((TicketPile)(object)key).ReportShifted((IReadOnlyList<PileTicket>)value2, (Vector3)(&num4));
							vector = (Vector3)0;
							vector5 = (Vector3)(&num4);
						}
						continue;
					}
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				return;
			}
			throw new NullReferenceException();
		}
		throw new NullReferenceException();
	}

	private void LookAgainAtCardsChangedWhileSinking()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0093: Expected Obj, but got I4
		//IL_0067: Expected Obj, but got I4
		//IL_01a9: Expected Obj, but got I4
		//IL_00db: Expected Obj, but got I4
		//IL_00c6: Expected Obj, but got I4
		if (changedWhileSinking != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818E97E0");
			object obj = 0;
			HashSet<System.__Canon>.Enumerator enumerator = default;
			System.__Canon _Canon = default;
			while (enumerator.MoveNext())
			{
				if (leaning != null)
				{
					bool flag = ((HashSet<System.__Canon>)(object)leaning).Remove(_Canon);
					StopCarrying((PileTicket)(object)_Canon);
					obj = 0;
					continue;
				}
				throw new NullReferenceException();
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			if (changedWhileSinking != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818E97E0");
				UnityEngine.Object obj2 = null;
				object obj3 = 0;
				while (enumerator.MoveNext())
				{
					if ((object)obj2 == null)
					{
						obj2 = (UnityEngine.Object)1;
					}
					bool flag2 = (UnityEngine.Object)null != (UnityEngine.Object)null;
					bool flag3 = !flag2;
					obj3 = 0;
					if (!flag3)
					{
						LookAt(null);
						obj3 = 0;
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				if (changedWhileSinking != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818FF890");
					return;
				}
			}
		}
		throw new NullReferenceException();
	}

	private void ReturnCardsGoneUnder()
	{
		//IL_0149: Expected Obj, but got I4
		//IL_0198: Expected Obj, but got I4
		List<PileTicket> list = goneUnder;
		float num = SunkDepth__BackingField - 0.005f;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		List<PileTicket> list2 = carried;
		int num2 = 0;
		int num3 = 0;
		PileTicket item = default;
		bool flag;
		UnityEngine.Object obj2 = default;
		do
		{
			if (num3 < list2._size)
			{
				float num4 = carriedTops.get_Item(num2);
				if (num > num4)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					goneUnder.Add(item);
				}
				list2 = carried;
				num2++;
				flag = carried != null;
				num3 = num2;
				continue;
			}
			List<PileTicket> list3 = goneUnder;
			object obj = 0;
			int num5 = 0;
			for (int num6 = 0; num6 < list3._size; num6 = num5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				if (obj == null)
				{
					obj = 1;
				}
				if (obj2 != null)
				{
					GameObject gameObject = ((Component)obj2).gameObject;
					if (gameObject.activeInHierarchy && !((PileTicket)obj2).IsAwake)
					{
						TicketPile pile = ((PileTicket)obj2).Pile;
						pile.ReturnToCone((PileTicket)obj2);
					}
				}
				list3 = goneUnder;
				num5++;
			}
			return;
		}
		while (flag);
		throw new NullReferenceException();
	}

	private void SettleLeaningCards()
	{
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected Obj, but got Unknown
		HashSet<PileTicket> hashSet = leaning;
		if (hashSet._count == 0)
		{
			return;
		}
		List<PileTicket> list = settling;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		((List<System.__Canon>)(object)settling).AddRange((IEnumerable<System.__Canon>)leaning);
		List<PileTicket> list2 = settling;
		TicketPileCascade ticketPileCascade = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		ticketPileCascade.Taker__BackingField = null;
		int wakesLeft = list2._size + list2._size;
		ticketPileCascade.IsFromTake__BackingField = false;
		ticketPileCascade.wakesLeft = wakesLeft;
		List<PileTicket> list3 = settling;
		bool flag = false;
		Collider collider = null;
		Collider collider2 = null;
		UnityEngine.Object obj = default;
		Component component = default;
		PileTicket pileTicket = default;
		while ((nint)collider < list3._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if (!flag)
			{
				flag = true;
			}
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				GameObject gameObject = component.gameObject;
				if (gameObject.activeInHierarchy)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					pileTicket.Wake(ticketPileCascade);
				}
			}
			list3 = settling;
			collider2 = (Collider)(collider2 + 1);
			collider = collider2;
		}
	}

	private bool IsRoomStill()
	{
		//IL_00c7: Expected I4, but got Obj
		//IL_0022: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		TicketRoom ticketRoom = Room;
		if ((object)ticketRoom != null)
		{
			bool flag = ticketRoom.piles == null;
			object obj = 0;
			object obj2 = 0;
			if (!flag)
			{
				object obj3 = default;
				TicketPile ticketPile = default;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
						if ((object)ticketPile == null)
						{
							break;
						}
						int movingCardCount = ticketPile.MovingCardCount;
						if (movingCardCount <= 0)
						{
							object obj4 = obj2 + 1;
							obj = obj4;
							obj2 = obj4;
							continue;
						}
						return false;
					}
					return true;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private bool Rides(TicketPile pile, int cardIndex)
	{
		//IL_00e0: Expected I4, but got Obj
		if (((Dictionary<System.__Canon, System.__Canon>)(object)lyingOnCone).TryGetValue((System.__Canon)(object)pile, out System.__Canon _))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ stack_8_v4 (System.__Canon)+18]");
			if ((nint)cardIndex < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ stack_8_v4 (System.__Canon)+18]");
				if ((nint)cardIndex >= (nint)0)
				{
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					return (byte)(int)ex != 0;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [cardIndex @ r8 (System.Int32)+20+v47 @ stack_8_v4 (System.__Canon)]");
				if ((nint)0 != 0)
				{
					bool flag = pile.HasMoved(cardIndex);
					return (byte)((flag ? 1u : 0u) ^ 1u) != 0;
				}
			}
		}
		return false;
	}

	private unsafe bool LiesWithin(Vector3 point, float distanceOutside)
	{
		//IL_0120: Expected I4, but got Obj
		//IL_0034: Expected VT, but got Ref
		//IL_012e: Expected I, but got Obj
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_00bf: Invalid comparison between I4 and F4
		//IL_00ce: Expected F4, but got I4
		//IL_019d: Invalid comparison between F4 and I4
		//IL_01ac: Invalid comparison between F4 and I4
		Transform transform = base.transform;
		if ((object)transform != null)
		{
			object obj = default;
			Vector3 vector = transform.InverseTransformPoint((Vector3)(&obj));
			nint num = (nint)typeof(Math);
			float num2 = vector.z * vector.z;
			float num3 = vector.x * vector.x;
			float num4 = num2 + num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rcx_v3 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
			}
			else
			{
				double num5 = Math.Sqrt(num4);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm3,xmm0\"");
			object obj3 = default;
			object obj2 = obj3 / height;
			float num6 = 1f - (float)obj2;
			bool flag = 0f > num6;
			float num7 = 0f;
			if (!flag)
			{
				bool flag2 = !(1f > num6);
				num7 = 1f;
				if (!flag2)
				{
					num7 = num6;
				}
			}
			float num8 = num7 * footRadius;
			float num9 = num8 + distanceOutside;
			bool flag3 = num9 < 0f;
			bool flag4 = num9 == 0f;
			bool flag5 = !flag3;
			bool flag6 = !flag4;
			return flag6 & flag5;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	internal unsafe bool LiesBesideCone(PileTicket card)
	{
		//IL_0055: Expected I4, but got Obj
		//IL_0039: Expected VT, but got Ref
		if ((object)card != null)
		{
			Vector3 centre = card.Centre;
			object obj = default;
			return LiesWithin((Vector3)(&obj), 2.5f);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private float RadiusAt(float coneHeight)
	{
		//IL_002a: Invalid comparison between I4 and F4
		//IL_0039: Expected F4, but got I4
		float num = coneHeight / height;
		float num2 = 1f - num;
		bool flag = 0f > num2;
		float num3 = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > num2);
			num3 = 1f;
			if (!flag2)
			{
				num3 = num2;
			}
		}
		return num3 * footRadius;
	}

	private unsafe float LowestCornerHeight(PileTicket card)
	{
		//IL_0056: Expected VT, but got Ref
		Vector3 centre = card.Centre;
		BoxCollider collider = card.Collider;
		Transform transform = card.transform;
		Quaternion rotation = transform.rotation;
		float num2 = default;
		float num = HalfHeight(collider, (Quaternion)(&num2));
		float num3 = centre.y - num;
		return num3 - floorHeight;
	}

	private unsafe bool IsAllUnderFloor(PileTicket card)
	{
		//IL_00fa: Expected I4, but got Obj
		//IL_006e: Expected VT, but got Ref
		//IL_00be: Invalid comparison between F4 and I4
		if ((object)card != null)
		{
			Vector3 centre = card.Centre;
			BoxCollider collider = card.Collider;
			Transform transform = card.transform;
			if ((object)transform != null)
			{
				Quaternion rotation = transform.rotation;
				float num2 = default;
				float num = HalfHeight(collider, (Quaternion)(&num2));
				float num3 = num + centre.y;
				float num4 = floorHeight - 0.005f;
				bool flag = num4 < num3;
				float num5 = num4 - num3;
				bool flag2 = num5 == 0f;
				bool flag3 = !flag;
				bool flag4 = !flag2;
				return flag4 & flag3;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe static float HalfHeight(BoxCollider box, Quaternion rotation)
	{
		//IL_0032: Expected VT, but got Ref
		//IL_0032: Expected VT, but got Ref
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_0066: Expected VT, but got Ref
		//IL_0066: Expected VT, but got Ref
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_0091: Expected VT, but got Ref
		//IL_0091: Expected VT, but got Ref
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected Obj, but got Unknown
		Vector3 size = box.size;
		float num = default;
		object obj = default;
		float y = ((Quaternion)(&num) * (Vector3)(&obj)).y;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj2 = y & 0;
		float y2 = ((Quaternion)(&num) * (Vector3)(&obj)).y;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj3 = y2 & 0;
		float y3 = ((Quaternion)(&num) * (Vector3)(&obj)).y;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj4 = y3 & 0;
		float num2 = size.x * 0.5f;
		float num3 = size.z * 0.5f;
		float num4 = num2 * (float)obj2;
		float num5 = (float)obj4 * num3;
		object obj5 = default;
		float num6 = (float)obj5 * 0.5f;
		float num7 = num6 * (float)obj3;
		float num8 = num4 + num7;
		return num5 + num8;
	}

	internal unsafe bool TryFindFaceNear(Vector3 point, out Vector3 facePoint, out Vector3 outward, out float distanceOut)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_04ae: Expected I4, but got Obj
		//IL_0060: Expected VT, but got Ref
		//IL_04bc: Expected I, but got Obj
		//IL_050b: Expected I, but got Obj
		//IL_009e: Invalid comparison between I4 and F4
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Expected Obj, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_0182: Invalid comparison between I4 and F4
		//IL_01a2: Expected F4, but got I4
		//IL_030c: Expected Obj, but got I
		//IL_0315: Expected F4, but got I4
		//IL_06b1: Expected Obj, but got I
		//IL_0705: Expected Obj, but got F4
		//IL_022d: Expected Obj, but got I4
		//IL_02c2: Expected I, but got Obj
		//IL_02d2: Expected Obj, but got I
		//IL_02e2: Expected F4, but got I
		//IL_0334: Expected VT, but got Ref
		//IL_0345: Expected Ref, but got F4
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Expected Obj, but got Unknown
		//IL_066c: Expected F4, but got I
		//IL_067c: Expected F4, but got I
		//IL_068c: Expected F4, but got I
		//IL_069c: Expected Obj, but got I
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Expected Obj, but got Unknown
		//IL_0388: Expected VT, but got Ref
		//IL_03fc: Expected I, but got Obj
		//IL_040c: Expected Obj, but got I
		//IL_0414: Expected F4, but got Obj
		//IL_0424: Expected F4, but got I
		//IL_0734: Expected Ref, but got F4
		//IL_0472: Invalid comparison between F4 and I4
		object obj2 = default;
		object obj = obj2 - 79;
		Transform transform = base.transform;
		if ((object)transform != null)
		{
			float num = default;
			Vector3 vector = transform.InverseTransformPoint((Vector3)(&num));
			nint num2 = (nint)typeof(Math);
			float num3 = vector.z * vector.z;
			float num4 = vector.x * vector.x;
			float num5 = num3 + num4;
			nint num6 = (nint)typeof(Math);
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ rdi_v4 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
			}
			else
			{
				double num7 = Math.Sqrt(num5);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm9,xmm0\"");
			if (0f > 0.0001f)
			{
			}
			float num8 = footRadius;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
			object obj3 = num8 ^ 0;
			float num9 = height * height;
			object obj4 = obj3 * obj3;
			float num10 = num9 + (float)obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm8\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v199 @ rdi_v6 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm8\"");
			}
			else
			{
				double num11 = Math.Sqrt(num10);
			}
			object obj5 = 0 - footRadius;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm1,xmm0\"");
			object obj6 = default;
			float num12 = height * (float)obj6;
			object obj7 = obj5 * obj3;
			float num13 = 0f * 0f;
			float num14 = (float)obj7 + num12;
			float num15 = num14 / num13;
			if (0f > num15)
			{
				num15 = 0f;
			}
			else if (num15 > 1f)
			{
				num15 = 1f;
			}
			float num16 = 1f - num15;
			float num17 = num15 * height;
			float num18 = num16 * footRadius;
			float num19 = footRadius / 0f;
			float num20 = height / 0f;
			float slopeLength = SlopeLength;
			float num21 = roundTopRadius * slopeLength;
			float num22 = num21 / footRadius;
			float num23 = height - num22;
			float num24 = roundTopRadius * footRadius;
			float slopeLength2 = SlopeLength;
			float num25 = num24 / slopeLength2;
			float num26 = num25 + num23;
			float num36 = default;
			object obj12;
			if (num17 > num26)
			{
				_ = 0;
				float slopeLength3 = SlopeLength;
				float num27 = slopeLength3 * roundTopRadius;
				float num28 = num27 / footRadius;
				_ = 0;
				float num29 = height - num28;
				object obj8 = 0 * 0;
				float num30 = (float)obj6 - num29;
				float num31 = num30 * num30;
				float num32 = num31 + (float)obj8;
				float num35;
				if (num32 > 1E-08f)
				{
					object obj9 = obj + 95;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AE7860");
					float num34 = default;
					float num33 = num34;
					num35 = num36;
					num = num34;
				}
				else
				{
					nint num37 = (nint)typeof(Vector2);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v570 @ rax_v29 (Il2CppClass<UnityEngine.Vector2>)+98]");
					object obj10 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v571 @ rcx_v23+14]");
					num35 = 0f;
					float num33 = num36;
					num = vector.x;
				}
				object obj11 = obj - 121;
				float num38 = num35 * roundTopRadius;
				_ = 0;
				float num39 = num38 + num29;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD1940");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-79]");
				num18 = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-75]");
				num17 = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-71]");
				num20 = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-6D]");
				obj12 = 0;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+5F]");
				obj12 = 0;
				float num39 = 0f;
				num = vector.x;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+77]");
			object obj13 = 0;
			float num40 = 0f - num18;
			float num41 = (float)obj6 - num17;
			float num42 = num40 * num20;
			float num43 = num41 * (float)obj12;
			float num44 = num42 + num43;
			obj13 = num44;
			Transform transform2 = base.transform;
			if ((object)transform2 != null)
			{
				Vector3 vector2 = transform2.TransformPoint((Vector3)(&num));
				ref Vector3 reference = ref *(Vector3*)vector2.x;
				_ = vector2.z;
				Transform transform3 = base.transform;
				if ((object)transform3 != null)
				{
					Vector3 vector3 = transform3.TransformDirection((Vector3)(&num));
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
					float num46;
					if (vector3.x > 1E-05f)
					{
						float num45 = vector3.z / vector3.x;
						num46 = num36;
						float num47 = num45;
					}
					else
					{
						nint num48 = (nint)typeof(Vector3);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v659 @ rax_v23 (Il2CppClass<UnityEngine.Vector3>)+98]");
						object obj14 = 0;
						num46 = (float)obj14;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v660 @ rcx_v19+8]");
						float num47 = 0f;
					}
					ref Vector3 reference2 = ref *(Vector3*)num46;
					Transform transform4 = base.transform;
					if ((object)transform4 != null)
					{
						Vector3 position = transform4.position;
						float num49 = floorHeight - position.y;
						bool flag = num17 < num49;
						float num50 = num17 - num49;
						bool flag2 = num50 == 0f;
						bool flag3 = !flag;
						bool flag4 = !flag2;
						return flag4 & flag3;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private (Vector2, Vector2) NearestOnRoundTop(Vector2 point)
	{
		//IL_0009: Expected Obj, but got VT
		//IL_006e: Expected Obj, but got I
		//IL_00d9: Expected Obj, but got I4
		//IL_00e5: Expected VT, but got Obj
		float slopeLength = ((TicketPileCore)point).SlopeLength;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [point @ rdx (UnityEngine.Vector2)+28]");
		float num = 0f * slopeLength;
		float num2 = num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [point @ rdx (UnityEngine.Vector2)+20]");
		float num3 = num2 / 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [point @ rdx (UnityEngine.Vector2)+24]");
		float num4 = 0f - num3;
		object obj = default;
		float num5 = (float)obj - num4;
		nint num6 = default;
		object obj2 = num6 * num6;
		float num7 = num5 * num5;
		float num8 = num7 + (float)obj2;
		if (num8 > 1E-08f)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AE7860");
			object obj4 = default;
			object obj3 = obj4;
		}
		else
		{
			object obj5 = default;
			object obj3 = obj5;
		}
		TicketPileCore ticketPileCore = (TicketPileCore)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BD1940");
		return ((Vector2, Vector2))this;
	}

	public TicketPileCore()
	{
		Dictionary<TicketPile, bool[]> dictionary = new Dictionary<TicketPile, bool[]>();
		lyingOnCone = dictionary;
		startingInside = new Dictionary<TicketPile, bool[]>();
		carried = new List<PileTicket>();
		carriedSlots = new Dictionary<PileTicket, int>();
		carriedTops = new List<float>();
		leaning = (HashSet<PileTicket>)(object)new HashSet<System.__Canon>();
		settling = new List<PileTicket>();
		changedWhileSinking = (HashSet<PileTicket>)(object)new HashSet<System.__Canon>();
		cardsToLookAt = new Stack<PileTicket>();
		goneUnder = new List<PileTicket>();
		shiftedByPile = new Dictionary<TicketPile, List<PileTicket>>();
		base._002Ector();
	}

	static TicketPileCore()
	{
		//IL_0045: Expected I, but got Obj
		//IL_0055: Expected Obj, but got I
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		RaycastHit[] array = new RaycastHit[32];
		nint num = (nint)typeof(TicketPileCore);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rcx_v3 (Il2CppClass<GameScripts.TicketPiles.TicketPileCore>)+98]");
		object obj = 0;
		obj = array;
		Collider[] array2 = new Collider[64];
		nint num2 = (nint)typeof(TicketPileCore);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rcx_v7 (Il2CppClass<GameScripts.TicketPiles.TicketPileCore>)+98]");
		object obj2 = 0;
	}

	private void _003CFindCardsOnCone_003Eb__90_0(PileTicket card)
	{
		TicketPile pile = card.Pile;
		bool[] array = lyingOnCone.get_Item(pile);
		int num = card.Index__BackingField;
		_ = 1;
	}
}
