using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Levels;
using GameScripts.Owners;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Utilities.Extensions;
using UnityEngine.SceneManagement;

namespace GameScripts.Services.LevelsFactory;

public class LevelsFactory : ILevelsService, IService, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CDestroyCurrentLevel_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LevelsFactory _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0010: Expected VT, but got I4
			//IL_001f: Expected I4, but got I8
			//IL_00fc: Expected VT, but got I4
			//IL_010b: Expected I4, but got I8
			//IL_03b1: Expected I4, but got I8
			//IL_0319: Expected VT, but got Ref
			//IL_0322: Expected Ref, but got VT
			//IL_0284: Expected VT, but got Ref
			//IL_0292: Expected Ref, but got VT
			//IL_013f: Expected VT, but got Ref
			//IL_014d: Expected Ref, but got VT
			LevelsFactory levelsFactory = _003C_003E4__this;
			TaskAwaiter awaiter = default;
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
			}
			else
			{
				if (_003C_003E1__state == 1)
				{
					goto IL_00d1;
				}
				if (_003C_003E4__this == null)
				{
					throw new NullReferenceException();
				}
				Task task = levelsFactory.levelOperationLock.WaitAsync();
				TaskAwaiter awaiter2 = task.GetAwaiter();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDD0");
				object obj = default;
				if (obj == null)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181BC2410");
			goto IL_00d1;
			IL_00d1:
			object obj2 = default;
			LevelsFactory levelsFactory2 = default;
			if ((nint)obj2 == 1)
			{
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
			}
			else
			{
				if (levelsFactory2 == null)
				{
					throw new NullReferenceException();
				}
				Task task2 = levelsFactory2.UnloadCurrentLevel();
				if (task2 == null)
				{
					throw new NullReferenceException();
				}
				TaskAwaiter awaiter3 = task2.GetAwaiter();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDD0");
				object obj3 = default;
				if (obj3 == null)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					if (1 < 0)
					{
						if (levelsFactory2 == null)
						{
							throw new NullReferenceException();
						}
						if (levelsFactory2.levelOperationLock == null)
						{
							throw new NullReferenceException();
						}
						int num = levelsFactory2.levelOperationLock.Release();
					}
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181BC2410");
			if (4294967295L < 0L)
			{
				if (levelsFactory2 == null)
				{
					throw new NullReferenceException();
				}
				if (levelsFactory2.levelOperationLock == null)
				{
					throw new NullReferenceException();
				}
				int num2 = levelsFactory2.levelOperationLock.Release();
			}
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_0010: Expected VT, but got Ref
			//IL_001d: Expected Ref, but got VT
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CRespawnCurrentLevel_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LevelsFactory _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0141: Expected I4, but got I8
			//IL_0010: Expected VT, but got I4
			//IL_001f: Expected I4, but got I8
			//IL_0151: Expected VT, but got Ref
			//IL_015a: Expected Ref, but got VT
			//IL_011f: Expected VT, but got Ref
			//IL_012d: Expected Ref, but got VT
			LevelsFactory levelsFactory = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				TaskAwaiter taskAwaiter = _003C_003Eu__1;
				goto IL_00eb;
			}
			if (!_003C_003E4__this.IsEmpty)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				LevelsConfig levelsConfig = levelsFactory.levelsConfig;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v292 @ rax_v16+14]");
				if (levelsConfig.TryGetLevelToSpawnConfig(0, out var levelConfig))
				{
					Task task = _003C_003E4__this.SpawnLevel(levelConfig);
					TaskAwaiter awaiter = task.GetAwaiter();
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDD0");
					object obj = default;
					if (obj != null)
					{
						goto IL_00eb;
					}
					_003C_003E1__state = 0;
					TaskAwaiter taskAwaiter = default;
					_003C_003Eu__1 = taskAwaiter;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
					return;
				}
			}
			goto IL_0132;
			IL_0132:
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetResult();
			return;
			IL_00eb:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181BC2410");
			goto IL_0132;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_0010: Expected VT, but got Ref
			//IL_001d: Expected Ref, but got VT
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CSpawnLevel_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LevelsFactory _003C_003E4__this;

		public LevelConfig levelConfig;

		private TaskAwaiter _003C_003Eu__1;

		private UniTask<Scene>.Awaiter _003C_003Eu__2;

		private unsafe void MoveNext()
		{
			//IL_003e: Expected Obj, but got I4
			//IL_0010: Expected VT, but got I4
			//IL_001f: Expected I4, but got I8
			//IL_00ee: Expected I, but got Obj
			//IL_011e: Expected VT, but got I4
			//IL_012d: Expected I4, but got I8
			//IL_013a: Expected Obj, but got I8
			//IL_01b1: Expected VT, but got I
			//IL_01bc: Expected VT, but got I4
			//IL_01d1: Expected I4, but got I8
			//IL_01e4: Expected VT, but got I4
			//IL_01f4: Expected VT, but got I
			//IL_0201: Expected Obj, but got I8
			//IL_0aa9: Invalid comparison between VT and I4
			//IL_05dd: Expected Obj, but got I
			//IL_0624: Expected Obj, but got I
			//IL_063a: Expected Obj, but got I
			//IL_0654: Expected Obj, but got I4
			//IL_016e: Expected VT, but got Ref
			//IL_017c: Expected Ref, but got VT
			//IL_0934: Expected VT, but got Ref
			//IL_0942: Expected Ref, but got VT
			//IL_0311: Expected I, but got Obj
			//IL_0689: Expected Obj, but got I
			//IL_0b46: Expected Obj, but got I4
			//IL_0b7f: Expected VT, but got I
			//IL_0b99: Expected VT, but got I
			//IL_0baf: Expected Obj, but got I
			//IL_0349: Expected Obj, but got I
			//IL_073e: Expected Obj, but got I4
			//IL_0754: Expected Obj, but got I
			//IL_076a: Unknown result type (might be due to invalid IL or missing references)
			//IL_076f: Expected Obj, but got Unknown
			//IL_03bf: Expected Obj, but got I
			//IL_03c8: Invalid comparison between VT and I4
			//IL_03f3: Expected VT, but got Obj
			//IL_03f8: Expected I, but got Obj
			//IL_0ada: Expected Obj, but got I4
			//IL_06ed: Expected Obj, but got I4
			//IL_0703: Expected Obj, but got I
			//IL_070c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0711: Expected Obj, but got Unknown
			//IL_0727: Unknown result type (might be due to invalid IL or missing references)
			//IL_072c: Expected Obj, but got Unknown
			//IL_0416: Expected Obj, but got I
			//IL_0473: Expected Obj, but got I
			//IL_048d: Expected Obj, but got I4
			//IL_0890: Expected Obj, but got I
			//IL_04fe: Expected VT, but got Ref
			//IL_050c: Expected Ref, but got VT
			//IL_0c28: Expected I4, but got I8
			//IL_0544: Expected Obj, but got VT
			//IL_09c9: Expected VT, but got Ref
			//IL_09d2: Expected Ref, but got VT
			LevelsFactory levelsFactory = _003C_003E4__this;
			TaskAwaiter awaiter = default;
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
			}
			else
			{
				object obj = _003C_003E1__state - 1;
				if ((nint)obj <= 1)
				{
					goto IL_00f3;
				}
				if (_003C_003E4__this == null)
				{
					throw new NullReferenceException();
				}
				SemaphoreSlim levelOperationLock = levelsFactory.levelOperationLock;
				Task task = levelsFactory.levelOperationLock.WaitAsync();
				TaskAwaiter awaiter2 = task.GetAwaiter();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDD0");
				object obj2 = default;
				if (obj2 == null)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181BC2410");
			nint num = unchecked((nint)null);
			goto IL_00f3;
			IL_0389:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj4 = default;
			object obj3 = obj4;
			goto IL_0b6f;
			IL_0781:
			Scene scene;
			bool flag = SceneManager.SetActiveScene(scene);
			Level componentInTopChildren = AssetsExtensions.GetComponentInTopChildren<Level>(scene);
			LevelsFactory levelsFactory2 = default;
			object obj5 = default;
			if ((object)componentInTopChildren != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058BAE0");
				if (levelsFactory2 != null)
				{
					((Level)(object)levelsFactory2).portraits = (OwnerPortrait[])(object)componentInTopChildren;
					componentInTopChildren.Initialize();
					if (levelsFactory2 != null)
					{
						levelsFactory2.IsLevelSpawned__BackingField = true;
						if (levelsFactory2 != null)
						{
							SemaphoreSlim levelOperationLock = (SemaphoreSlim)(object)levelsFactory2.m_OnLevelSpawned;
							bool flag2 = levelsFactory2.m_OnLevelSpawned == null;
							LevelsFactory levelsFactory3 = levelsFactory2;
							if (!flag2)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v751 @ rcx_v13 (System.Threading.SemaphoreSlim)+40]");
								levelOperationLock = (SemaphoreSlim)0;
								Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v751.m_waitCount (System.Int32) (should have been resolved before IL gen)");
								levelsFactory3 = levelsFactory2;
							}
							if ((nint)obj5 < 0)
							{
								if (levelsFactory3 == null)
								{
									throw new NullReferenceException();
								}
								levelOperationLock = levelsFactory3.levelOperationLock;
								if (levelsFactory3.levelOperationLock == null)
								{
									throw new NullReferenceException();
								}
								int num2 = levelsFactory3.levelOperationLock.Release();
							}
							_003C_003E1__state = -2;
							AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetResult();
							return;
						}
						throw new NullReferenceException();
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
			IL_0bd7:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1474 @ r8_v22] (should have been resolved before IL gen)");
			Scene scene2 = default;
			scene = scene2;
			goto IL_0781;
			IL_0b6f:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1442 @ r9_v21+8]");
			UniTask<Scene>.Awaiter awaiter3 = (UniTask<Scene>.Awaiter)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1442 @ r9_v21] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1461 @ rax_v80+10]");
			UniTask<Scene>.Awaiter awaiter4 = (UniTask<Scene>.Awaiter)0;
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1491 @ rcx_v51 (Il2CppMethodInfo)+38]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1491 @ rcx_v51 (Il2CppMethodInfo)+38]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v438 @ rax_v83+18]");
			object obj7 = 0;
			UniTask<Scene>.Awaiter awaiter5 = default;
			bool flag3 = awaiter5 == (UniTask<Scene>.Awaiter)(object)0;
			UniTask<Scene>.Awaiter awaiter6 = awaiter5;
			UniTask<Scene>.Awaiter awaiter7 = awaiter4;
			UniTask<Scene>.Awaiter awaiter8 = awaiter5;
			LevelConfig levelConfig;
			UniTask<Scene>.Awaiter awaiter9 = (UniTask<Scene>.Awaiter)levelConfig.Scene__BackingField;
			num = unchecked((nint)null);
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v441 @ rcx_v52+38]");
				object obj8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v441 @ rcx_v52+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1579 @ rax_v85+28]");
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1592 @ rax_v87 (Il2CppMethodInfo)+12D]");
				object obj9 = (nint)0 & (nint)1;
				bool flag4 = obj9 == null;
				object obj10 = !flag4;
				if (obj10 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj11 = default;
				if (obj11 == null)
				{
					_003C_003E1__state = 2;
					_003C_003Eu__2 = awaiter5;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					UniTask<Scene>.Awaiter awaiter10 = default;
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter10, ref this);
					if (2 < 0)
					{
						bool flag5 = levelsFactory2 == null;
						SemaphoreSlim levelOperationLock = (SemaphoreSlim)asyncTaskMethodBuilder3;
						if (flag5)
						{
							throw new NullReferenceException();
						}
						levelOperationLock = levelsFactory2.levelOperationLock;
						if (levelsFactory2.levelOperationLock == null)
						{
							throw new NullReferenceException();
						}
						int num5 = levelsFactory2.levelOperationLock.Release();
					}
					return;
				}
				awaiter6 = awaiter5;
				awaiter7 = awaiter4;
				awaiter8 = awaiter5;
				awaiter9 = awaiter5;
				awaiter3 = awaiter4;
				num = num4;
			}
			goto IL_0a9a;
			IL_0a9a:
			nint num6 = 0;
			object obj22;
			if (awaiter6 != (UniTask<Scene>.Awaiter)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v475 @ rcx_v20 (Il2CppMethodInfo)+38]");
				object obj12 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v475 @ rcx_v20 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v858 @ rax_v62+40]");
				object obj13 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1074 @ rdx_v33+12D]");
				object obj14 = (nint)0 & (nint)1;
				bool flag6 = obj14 == null;
				object obj15 = !flag6;
				if (obj15 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					object obj16 = default;
					obj13 = obj16;
				}
				awaiter3 = awaiter6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v580 @ r9_v18 (Cysharp.Threading.Tasks.UniTask`1<UnityEngine.SceneManagement.Scene>+Awaiter<UnityEngine.SceneManagement.Scene>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_06c9;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v580 @ r9_v18 (Cysharp.Threading.Tasks.UniTask`1<UnityEngine.SceneManagement.Scene>+Awaiter<UnityEngine.SceneManagement.Scene>)+90]");
				object obj17 = 0;
				int num7 = 0;
				while (true)
				{
					object obj18 = num7 + num7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1191 @ r8_v27+v1196 @ rax_v71*8]");
					if (0 == (nint)obj13)
					{
						break;
					}
					num7++;
					int num8 = num7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v580 @ r9_v18 (Cysharp.Threading.Tasks.UniTask`1<UnityEngine.SceneManagement.Scene>+Awaiter<UnityEngine.SceneManagement.Scene>)+126]");
					if ((nint)num8 < (nint)0)
					{
						continue;
					}
					goto IL_06c9;
				}
				object obj19 = num7 + num7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1191 @ r8_v27+8+v1468 @ rcx_v43*8]");
				object obj20 = (nint)0 + (nint)19;
				object obj21 = obj20 << 4;
				obj22 = obj21 + awaiter3;
				goto IL_0bd7;
			}
			Scene scene3 = default;
			scene = scene3;
			goto IL_0781;
			IL_06c9:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj23 = default;
			obj22 = obj23;
			goto IL_0bd7;
			IL_00f3:
			if ((nint)obj5 == 1)
			{
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				obj5 = 4294967295L;
				awaiter = _003C_003Eu__1;
			}
			else
			{
				if ((nint)obj5 == 2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v1 (GameScripts.Services.LevelsFactory.LevelsFactory+<SpawnLevel>d__37)+48]");
					awaiter8 = (UniTask<Scene>.Awaiter)0;
					_003C_003Eu__2 = (UniTask<Scene>.Awaiter)0;
					_ = 0;
					_003C_003E1__state = -1;
					awaiter6 = _003C_003Eu__2;
					awaiter4 = (UniTask<Scene>.Awaiter)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v1 (GameScripts.Services.LevelsFactory.LevelsFactory+<SpawnLevel>d__37)+48]");
					awaiter7 = (UniTask<Scene>.Awaiter)0;
					obj5 = 4294967295L;
					goto IL_0a9a;
				}
				if (levelsFactory2 == null)
				{
					throw new NullReferenceException();
				}
				Task task2 = levelsFactory2.UnloadCurrentLevel();
				if (task2 == null)
				{
					throw new NullReferenceException();
				}
				TaskAwaiter awaiter11 = task2.GetAwaiter();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDD0");
				object obj24 = default;
				if (obj24 == null)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder4)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					if (1 < 0)
					{
						if (levelsFactory2 == null)
						{
							throw new NullReferenceException();
						}
						if (levelsFactory2.levelOperationLock == null)
						{
							throw new NullReferenceException();
						}
						int num9 = levelsFactory2.levelOperationLock.Release();
					}
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181BC2410");
			if (levelsFactory2 != null)
			{
				IAssetsProvider assetsProvider = levelsFactory2.assetsProvider;
				levelConfig = this.levelConfig;
				if (this.levelConfig != null)
				{
					if (levelsFactory2.assetsProvider != null)
					{
						nint num10 = (nint)assetsProvider;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v18 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_0389;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v18 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+90]");
						object obj25 = 0;
						int num11 = 0;
						while (true)
						{
							object obj26 = num11 + num11;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1147 @ r8_v38+v1150 @ rax_v103*8]");
							if (0 == (nint)typeof(IAssetsProvider))
							{
								break;
							}
							num11++;
							int num12 = num11;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v18 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
							if ((nint)num12 < (nint)0)
							{
								continue;
							}
							goto IL_0389;
						}
						object obj27 = num11 + num11;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1147 @ r8_v38+8+v1434 @ rcx_v65*8]");
						object obj28 = (nint)0 + (nint)10;
						object obj29 = obj28 + 19;
						object obj30 = obj29 << 4;
						obj3 = obj30 + num10;
						goto IL_0b6f;
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_0010: Expected VT, but got Ref
			//IL_001d: Expected Ref, but got VT
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CSpawnNextLevel_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LevelsFactory _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0010: Expected VT, but got I4
			//IL_001f: Expected I4, but got I8
			//IL_0062: Expected Obj, but got I4
			//IL_01b6: Expected I4, but got I8
			//IL_0080: Expected Obj, but got I
			//IL_01c6: Expected VT, but got Ref
			//IL_01cf: Expected Ref, but got VT
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Expected Obj, but got Unknown
			//IL_0194: Expected VT, but got Ref
			//IL_01a2: Expected Ref, but got VT
			LevelsFactory levelsFactory = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				TaskAwaiter taskAwaiter = _003C_003Eu__1;
				goto IL_0160;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ rax_v15+14]");
			bool flag = (nint)0 < (nint)0;
			object obj = 0;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ rax_v15+14]");
				obj = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj2 = obj + 1;
			if (!levelsFactory.IsEmpty)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				LevelsConfig levelsConfig = levelsFactory.levelsConfig;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v461 @ rax_v29+14]");
				if (levelsConfig.TryGetLevelToSpawnConfig(0, out var levelConfig))
				{
					Task task = levelsFactory.SpawnLevel(levelConfig);
					TaskAwaiter awaiter = task.GetAwaiter();
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDD0");
					object obj3 = default;
					if (obj3 != null)
					{
						goto IL_0160;
					}
					_003C_003E1__state = 0;
					TaskAwaiter taskAwaiter = default;
					_003C_003Eu__1 = taskAwaiter;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
					return;
				}
			}
			goto IL_01a7;
			IL_0160:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181BC2410");
			goto IL_01a7;
			IL_01a7:
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_0010: Expected VT, but got Ref
			//IL_001d: Expected Ref, but got VT
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CSpawnRandomLevel_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LevelsFactory _003C_003E4__this;

		public int randomLevelIndex;

		private TaskAwaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_015d: Expected I4, but got I8
			//IL_0010: Expected VT, but got I4
			//IL_001f: Expected I4, but got I8
			//IL_016d: Expected VT, but got Ref
			//IL_0176: Expected Ref, but got VT
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Expected I4, but got Unknown
			//IL_00c9: Expected Obj, but got I4
			//IL_013b: Expected VT, but got Ref
			//IL_0149: Expected Ref, but got VT
			LevelsFactory levelsFactory = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				TaskAwaiter taskAwaiter = _003C_003Eu__1;
			}
			else
			{
				if (_003C_003E4__this.IsEmpty || !levelsFactory.levelsConfig.TryGetRandomLevelToSpawnConfig(randomLevelIndex, out var levelConfig))
				{
					goto IL_014e;
				}
				LevelsConfig levelsConfig = levelsFactory.levelsConfig;
				if ((object)levelsFactory.levelsConfig != null)
				{
					int startingLevelsCount = levelsFactory.levelsConfig.StartingLevelsCount;
					levelsConfig = (LevelsConfig)startingLevelsCount;
				}
				int currentLevelIndex = randomLevelIndex + levelsConfig;
				_003C_003E4__this.CurrentLevelIndex = currentLevelIndex;
				Task task = _003C_003E4__this.SpawnLevel(levelConfig);
				TaskAwaiter awaiter = task.GetAwaiter();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDD0");
				object obj = default;
				if (obj == null)
				{
					_003C_003E1__state = 0;
					TaskAwaiter taskAwaiter = default;
					_003C_003Eu__1 = taskAwaiter;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181BC2410");
			goto IL_014e;
			IL_014e:
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_0010: Expected VT, but got Ref
			//IL_001d: Expected Ref, but got VT
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CSpawnStartingLevel_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LevelsFactory _003C_003E4__this;

		public int startingLevelIndex;

		private TaskAwaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_015c: Expected I4, but got I8
			//IL_0010: Expected VT, but got I4
			//IL_001f: Expected I4, but got I8
			//IL_016c: Expected VT, but got Ref
			//IL_0175: Expected Ref, but got VT
			//IL_013a: Expected VT, but got Ref
			//IL_0148: Expected Ref, but got VT
			LevelsFactory levelsFactory = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				TaskAwaiter taskAwaiter = _003C_003Eu__1;
			}
			else
			{
				if (_003C_003E4__this.IsEmpty || !levelsFactory.levelsConfig.TryGetStartingLevelToSpawnConfig(startingLevelIndex, out var levelConfig))
				{
					goto IL_014d;
				}
				_003C_003E4__this.CurrentLevelIndex = startingLevelIndex;
				int currentLevelNumber = startingLevelIndex + 1;
				_003C_003E4__this.CurrentLevelNumber = currentLevelNumber;
				Task task = _003C_003E4__this.SpawnLevel(levelConfig);
				TaskAwaiter awaiter = task.GetAwaiter();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDD0");
				object obj = default;
				if (obj == null)
				{
					_003C_003E1__state = 0;
					TaskAwaiter taskAwaiter = default;
					_003C_003Eu__1 = taskAwaiter;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181BC2410");
			goto IL_014d;
			IL_014d:
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_0010: Expected VT, but got Ref
			//IL_001d: Expected Ref, but got VT
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CUnloadCurrentLevel_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LevelsFactory _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0010: Expected VT, but got I4
			//IL_001f: Expected I4, but got I8
			//IL_0028: Expected VT, but got I4
			//IL_034e: Expected I4, but got I8
			//IL_035e: Expected VT, but got Ref
			//IL_0367: Expected Ref, but got VT
			//IL_0485: Invalid comparison between VT and I4
			//IL_00f2: Expected I, but got Obj
			//IL_024f: Expected Obj, but got I
			//IL_0434: Expected Obj, but got I4
			//IL_012a: Expected Obj, but got I
			//IL_02fb: Expected Obj, but got I4
			//IL_0311: Expected Obj, but got I
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_031f: Expected Obj, but got Unknown
			//IL_0335: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Expected Obj, but got Unknown
			//IL_03bd: Expected Obj, but got I4
			//IL_02aa: Expected Obj, but got I4
			//IL_02c0: Expected Obj, but got I
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Expected Obj, but got Unknown
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Expected Obj, but got Unknown
			//IL_03f5: Invalid comparison between VT and I4
			//IL_01da: Expected VT, but got Ref
			//IL_01e8: Expected Ref, but got VT
			LevelsFactory levelsFactory = _003C_003E4__this;
			UniTask.Awaiter awaiter2;
			int num;
			UniTask.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				awaiter = (UniTask.Awaiter)0;
				awaiter2 = _003C_003Eu__1;
				num = 0;
				goto IL_047c;
			}
			if (!levelsFactory.CurrentLevel__BackingField)
			{
				goto IL_033f;
			}
			Action<Level> onLevelUnloading = levelsFactory.m_OnLevelUnloading;
			if (levelsFactory.m_OnLevelUnloading != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v405 @ rcx_v21 (System.Action`1<GameScripts.Levels.Level>)+18] (should have been resolved before IL gen)");
			}
			Level level = levelsFactory.CurrentLevel__BackingField;
			LevelConfig levelConfig = level.Config__BackingField;
			levelsFactory.CurrentLevel__BackingField = null;
			levelsFactory.IsLevelSpawned__BackingField = false;
			IAssetsProvider assetsProvider = levelsFactory.assetsProvider;
			nint num2 = (nint)assetsProvider;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v4 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_016a;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v4 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+90]");
			object obj = 0;
			int num3 = 0;
			while (true)
			{
				object obj2 = num3 + num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v557 @ r8_v23+v560 @ rax_v53*8]");
				if (0 == (nint)typeof(IAssetsProvider))
				{
					break;
				}
				num3++;
				int num4 = num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ r10_v4 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
				if ((nint)num4 < (nint)0)
				{
					continue;
				}
				goto IL_016a;
			}
			object obj3 = num3 + num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v557 @ r8_v23+8+v617 @ rcx_v45*8]");
			object obj4 = (nint)0 + (nint)11;
			object obj5 = obj4 + 19;
			object obj6 = obj5 << 4;
			object obj7 = obj6 + num2;
			goto IL_045e;
			IL_046d:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v473 @ r8_v3] (should have been resolved before IL gen)");
			goto IL_033f;
			IL_016a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj8 = default;
			obj7 = obj8;
			goto IL_045e;
			IL_047c:
			object obj15;
			if (awaiter2 != (UniTask.Awaiter)(object)0)
			{
				UniTask task = awaiter2.task;
				int num5 = num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r9_v3 (Cysharp.Threading.Tasks.UniTask)+126]");
				if ((nint)num5 >= (nint)0)
				{
					goto IL_0286;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r9_v3 (Cysharp.Threading.Tasks.UniTask)+90]");
				object obj9 = 0;
				while (true)
				{
					object obj10 = num + num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v337 @ r8_v8+v342 @ rax_v13*8]");
					if (0 == (nint)typeof(IUniTaskSource))
					{
						break;
					}
					num++;
					int num6 = num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r9_v3 (Cysharp.Threading.Tasks.UniTask)+126]");
					if ((nint)num6 < (nint)0)
					{
						continue;
					}
					goto IL_0286;
				}
				object obj11 = num + num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v337 @ r8_v8+8+v466 @ rcx_v10*8]");
				object obj12 = (nint)0 + (nint)2;
				object obj13 = obj12 + 19;
				object obj14 = obj13 << 4;
				obj15 = obj14 + task;
				goto IL_046d;
			}
			goto IL_033f;
			IL_045e:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v624 @ r9_v7] (should have been resolved before IL gen)");
			UniTask.Awaiter awaiter3 = default;
			bool flag = awaiter3 == (UniTask.Awaiter)(object)0;
			awaiter = awaiter3;
			awaiter2 = awaiter3;
			num = 0;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj16 = default;
				if (obj16 == null)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter3;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					UniTask.Awaiter awaiter4 = default;
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter4, ref this);
					return;
				}
				awaiter = awaiter3;
				awaiter2 = awaiter3;
				num = 0;
			}
			goto IL_047c;
			IL_0286:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj17 = default;
			obj15 = obj17;
			goto IL_046d;
			IL_033f:
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_0010: Expected VT, but got Ref
			//IL_001d: Expected Ref, but got VT
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private IPlayerProgressService playerProgressService;

	private IAssetsProvider assetsProvider;

	private LevelsConfig levelsConfig;

	private readonly SemaphoreSlim levelOperationLock;

	private bool IsLevelSpawned__BackingField;

	private Level CurrentLevel__BackingField;

	private Action<Level> m_OnLevelSpawned;

	private Action<Level> m_OnLevelUnloading;

	private int CurrentLevelIndex
	{
		get
		{
			//IL_0047: Expected I4, but got Obj
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+14]");
					return 0;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
		set
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		}
	}

	private int CurrentLevelNumber
	{
		get
		{
			//IL_0047: Expected I4, but got Obj
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+10]");
					return 0;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
		set
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		}
	}

	public int StartingLevelsCount
	{
		get
		{
			if ((object)levelsConfig != null)
			{
				return levelsConfig.StartingLevelsCount;
			}
			return 0;
		}
	}

	public int RandomLevelsCount
	{
		get
		{
			if ((object)levelsConfig != null)
			{
				return levelsConfig.RandomLevelsCount;
			}
			return 0;
		}
	}

	public bool IsEmpty
	{
		get
		{
			//IL_0075: Expected I4, but got Obj
			if (levelsConfig == null)
			{
				return true;
			}
			if ((object)levelsConfig != null)
			{
				return levelsConfig.IsEmpty;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsLevelSpawned
	{
		get
		{
			return IsLevelSpawned__BackingField;
		}
		private set
		{
			IsLevelSpawned__BackingField = value;
		}
	}

	public Level CurrentLevel
	{
		get
		{
			return CurrentLevel__BackingField;
		}
		private set
		{
			CurrentLevel__BackingField = value;
		}
	}

	public event Action<Level> OnLevelSpawned
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnLevelSpawned;
			Action<Level> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<Level> onLevelSpawned;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onLevelSpawned = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<Level>);
					onLevelSpawned = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnLevelSpawned;
				Delegate obj3;
				if ((object)obj == this.m_OnLevelSpawned)
				{
					this.m_OnLevelSpawned = onLevelSpawned;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnLevelSpawned;
				}
				object obj4 = this + 64;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnLevelSpawned;
			Action<Level> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<Level> onLevelSpawned;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onLevelSpawned = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<Level>);
					onLevelSpawned = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnLevelSpawned;
				Delegate obj3;
				if ((object)obj == this.m_OnLevelSpawned)
				{
					this.m_OnLevelSpawned = onLevelSpawned;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnLevelSpawned;
				}
				object obj4 = this + 64;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public event Action<Level> OnLevelUnloading
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnLevelUnloading;
			Action<Level> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<Level> onLevelUnloading;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onLevelUnloading = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<Level>);
					onLevelUnloading = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnLevelUnloading;
				Delegate obj3;
				if ((object)obj == this.m_OnLevelUnloading)
				{
					this.m_OnLevelUnloading = onLevelUnloading;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnLevelUnloading;
				}
				object obj4 = this + 72;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnLevelUnloading;
			Action<Level> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<Level> onLevelUnloading;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onLevelUnloading = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<Level>);
					onLevelUnloading = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnLevelUnloading;
				Delegate obj3;
				if ((object)obj == this.m_OnLevelUnloading)
				{
					this.m_OnLevelUnloading = onLevelUnloading;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnLevelUnloading;
				}
				object obj4 = this + 72;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Construct(IPlayerProgressService playerProgressService, IAssetsProvider assetsProvider, IConfigsProvider configsProvider)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00f3: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.playerProgressService = playerProgressService;
		this.assetsProvider = assetsProvider;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r8_v5+v71 @ rax_v13*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r8_v5+8+v127 @ rdx_v10*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rdi_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ rax_v5+8]");
		LevelsConfig config = ((IConfigsProvider)0).GetConfig<LevelsConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v144 @ rax_v6 (GameScripts.Levels.LevelsConfig)+8] (should have been resolved before IL gen)");
		LevelsConfig levelsConfig = default;
		this.levelsConfig = levelsConfig;
	}

	public Task RespawnCurrentLevel()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = default;
		_003CRespawnCurrentLevel_003Ed__31 stateMachine = default;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return asyncTaskMethodBuilder.Task;
	}

	public Task SpawnNextLevel()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = default;
		_003CSpawnNextLevel_003Ed__32 stateMachine = default;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return asyncTaskMethodBuilder.Task;
	}

	public Task SpawnStartingLevel(int startingLevelIndex)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = default;
		_003CSpawnStartingLevel_003Ed__33 stateMachine = default;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return asyncTaskMethodBuilder.Task;
	}

	public Task SpawnRandomLevel(int randomLevelIndex)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = default;
		_003CSpawnRandomLevel_003Ed__34 stateMachine = default;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return asyncTaskMethodBuilder.Task;
	}

	public void IncrementCurrentLevelNumber()
	{
		//IL_002a: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v4+10]");
		object obj = (nint)0 + (nint)1;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
	}

	public void AdvanceToNextLevelIndex()
	{
		//IL_0034: Expected Obj, but got I4
		//IL_0052: Expected Obj, but got I
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v4+14]");
		bool flag = (nint)0 < (nint)0;
		object obj = 0;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v4+14]");
			obj = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj2 = obj + 1;
	}

	private Task SpawnLevel(LevelConfig levelConfig)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = default;
		_003CSpawnLevel_003Ed__37 stateMachine = default;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return asyncTaskMethodBuilder.Task;
	}

	public Task DestroyCurrentLevel()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = default;
		_003CDestroyCurrentLevel_003Ed__38 stateMachine = default;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return asyncTaskMethodBuilder.Task;
	}

	private Task UnloadCurrentLevel()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = default;
		_003CUnloadCurrentLevel_003Ed__39 stateMachine = default;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return asyncTaskMethodBuilder.Task;
	}

	public LevelsFactory()
	{
		SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1, 1);
		levelOperationLock = semaphoreSlim;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
