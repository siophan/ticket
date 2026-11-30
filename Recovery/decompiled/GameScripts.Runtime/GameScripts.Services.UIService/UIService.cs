using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using GameScripts.UI.Common;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows;
using GameScripts.UI.Windows.MainMenu;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace GameScripts.Services.UIService;

public class UIService : IUIService, IService, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003C_003CGetUIElement_003Eg__SpawnAndPublish_007C15_0_003Ed<T> : IAsyncStateMachine where T : Component
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public UIService _003C_003E4__this;

		public UIElementId id;

		public UniTaskCompletionSource<Component> source;

		private UniTask<Component>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0015: Expected Obj, but got I
			//IL_0025: Expected Obj, but got I
			//IL_003e: Expected VT, but got I8
			//IL_005b: Expected Obj, but got I
			//IL_008d: Expected Obj, but got I
			//IL_009a: Expected Obj, but got Ref
			//IL_00c6: Expected Obj, but got I
			//IL_0487: Expected Obj, but got I
			//IL_04a0: Expected I, but got Obj
			//IL_0321: Expected Obj, but got I
			//IL_0368: Expected Obj, but got I
			//IL_037e: Expected Obj, but got I
			//IL_0398: Expected Obj, but got I4
			//IL_011d: Expected Obj, but got I
			//IL_017a: Expected Obj, but got I
			//IL_0194: Expected Obj, but got I4
			//IL_052f: Expected VT, but got I8
			//IL_01e4: Expected VT, but got I4
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Expected Obj, but got Unknown
			//IL_02be: Expected Obj, but got I
			//IL_0295: Expected Obj, but got I
			object obj = default;
			object obj2;
			IUniTaskSource<Component> uniTaskSource3;
			if (obj == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ stack_8_v2 (GameScripts.Services.UIService.UIService+<<GetUIElement>g__SpawnAndPublish|15_0>d`1<T>)+28]");
				obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ stack_8_v2 (GameScripts.Services.UIService.UIService+<<GetUIElement>g__SpawnAndPublish|15_0>d`1<T>)+38]");
				IUniTaskSource<Component> uniTaskSource = (IUniTaskSource<Component>)0;
				_ = 0;
				_ = 0;
				_003C_003CGetUIElement_003Eg__SpawnAndPublish_007C15_0_003Ed<T> obj3 = (_003C_003CGetUIElement_003Eg__SpawnAndPublish_007C15_0_003Ed<T>)4294967295L;
				IntPtr intPtr = default;
				nint num = intPtr;
				IUniTaskSource<Component> uniTaskSource2 = null;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ stack_8_v2 (GameScripts.Services.UIService.UIService+<<GetUIElement>g__SpawnAndPublish|15_0>d`1<T>)+38]");
				uniTaskSource3 = (IUniTaskSource<Component>)0;
			}
			else
			{
				UIElementId uIElementId = default;
				if (uIElementId == UIElementId.None)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ stack_8_v2 (GameScripts.Services.UIService.UIService+<<GetUIElement>g__SpawnAndPublish|15_0>d`1<T>)+18]");
				object obj4 = 0;
				object obj5 = default;
				IUniTaskSource<Component> uniTaskSource2 = ((UIService)(&obj5)).SpawnUIElement(uIElementId).source;
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rcx_v22 (Il2CppMethodInfo)+38]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rcx_v22 (Il2CppMethodInfo)+38]");
				bool flag = (nint)0 != 0;
				object obj7 = default;
				obj2 = obj7;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					obj2 = obj7;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v41+18]");
				object obj8 = 0;
				bool flag2 = obj2 == null;
				IUniTaskSource<Component> uniTaskSource4 = null;
				nint num = unchecked((nint)null);
				uniTaskSource3 = uniTaskSource2;
				IUniTaskSource<Component> uniTaskSource = uniTaskSource2;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ rcx_v23+38]");
					object obj9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ rcx_v23+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v354 @ rax_v43+28]");
					nint num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v423 @ rax_v45 (Il2CppMethodInfo)+12D]");
					object obj10 = (nint)0 & (nint)1;
					bool flag3 = obj10 == null;
					object obj11 = !flag3;
					if (obj11 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj12 = default;
					if (obj12 == null)
					{
						_003C_003CGetUIElement_003Eg__SpawnAndPublish_007C15_0_003Ed<T> obj3 = (_003C_003CGetUIElement_003Eg__SpawnAndPublish_007C15_0_003Ed<T>)0;
						object obj13 = obj3 + 8;
						_003C_003CGetUIElement_003Eg__SpawnAndPublish_007C15_0_003Ed<T> obj14 = obj3;
						nint num4 = 0;
						IntPtr intPtr2 = num4;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v315 @ rbx_v6 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v315 @ rbx_v6 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>)+38]");
							if ((nint)0 == 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
							}
						}
						if (obj13 == null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v315 @ rbx_v6 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>)+38]");
							object obj15 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181034230");
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v315 @ rbx_v6 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>)+38]");
						object obj16 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B1BF60");
						return;
					}
					obj4 = obj2;
					uniTaskSource4 = uniTaskSource2;
					num = num3;
					uniTaskSource3 = uniTaskSource2;
					uniTaskSource = uniTaskSource2;
					obj2 = obj7;
				}
			}
			nint num5 = 0;
			if (obj2 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v161 @ rcx_v4 (Il2CppMethodInfo)+38]");
				object obj17 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v161 @ rcx_v4 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ rax_v26+40]");
				object obj18 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v310 @ rax_v28+12D]");
				object obj19 = (nint)0 & (nint)1;
				bool flag4 = obj19 == null;
				object obj20 = !flag4;
				if (obj20 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				IUniTaskSource<Component> uniTaskSource4 = uniTaskSource3;
				object obj22 = default;
				object obj21 = obj22;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm2,8\"");
				object obj21 = obj2;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ stack_8_v2 (GameScripts.Services.UIService.UIService+<<GetUIElement>g__SpawnAndPublish|15_0>d`1<T>)+20]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1811551E0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B1BF60");
				_003C_003CGetUIElement_003Eg__SpawnAndPublish_007C15_0_003Ed<T> obj3 = (_003C_003CGetUIElement_003Eg__SpawnAndPublish_007C15_0_003Ed<T>)4294967294L;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ stack_8_v2 (GameScripts.Services.UIService.UIService+<<GetUIElement>g__SpawnAndPublish|15_0>d`1<T>)+8]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					Action continuation = default;
					PlayerLoopHelper.AddContinuation(PlayerLoopTiming.LastPostLateUpdate, continuation);
					_ = 0;
				}
				return;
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
	private struct _003CGetUIElement_003Ed__15<T> : IAsyncStateMachine where T : Component
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public UIService _003C_003E4__this;

		public UIElementId id;

		private UniTask<Component>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_076e: Expected Obj, but got I
			//IL_0153: Expected Obj, but got I
			//IL_001e: Expected VT, but got I8
			//IL_0033: Expected VT, but got I
			//IL_0681: Expected Obj, but got I
			//IL_0181: Expected Obj, but got Ref
			//IL_0820: Expected Obj, but got I
			//IL_06f7: Expected VT, but got I8
			//IL_006f: Expected I, but got Obj
			//IL_06cb: Expected Obj, but got I4
			//IL_06d3: Expected Obj, but got Ref
			//IL_01bf: Expected Obj, but got Ref
			//IL_00f2: Expected VT, but got I8
			//IL_0041: Expected Obj, but got I4
			//IL_0047: Expected Obj, but got I
			//IL_079c: Expected VT, but got Ref
			//IL_07a9: Expected Ref, but got VT
			//IL_074e: Expected I4, but got Obj
			//IL_00a8: Expected I4, but got Obj
			//IL_00bf: Expected Obj, but got I4
			//IL_00c7: Expected I, but got Obj
			//IL_01fe: Expected Obj, but got Ref
			//IL_0217: Expected Obj, but got I
			//IL_07c9: Expected Obj, but got I
			//IL_07d2: Invalid comparison between VT and I4
			//IL_0327: Expected Obj, but got I
			//IL_02b5: Expected Obj, but got I4
			//IL_0386: Expected Obj, but got I
			//IL_039c: Expected Obj, but got I
			//IL_03b6: Expected Obj, but got I4
			//IL_03be: Expected I4, but got Obj
			//IL_03f6: Expected Ref, but got VT
			//IL_03f6: Expected Obj, but got I4
			//IL_0402: Expected Obj, but got VT
			//IL_0422: Expected VT, but got I4
			//IL_0488: Expected Obj, but got I
			//IL_04ed: Expected Obj, but got VT
			//IL_054b: Expected Obj, but got I
			//IL_04c2: Expected Ref, but got VT
			//IL_059b: Expected Obj, but got I
			//IL_05b1: Expected Obj, but got I
			//IL_05cb: Expected Obj, but got I4
			//IL_05d3: Expected I4, but got Obj
			//IL_0625: Expected Obj, but got I
			//IL_063e: Expected Obj, but got Ref
			//IL_0519: Expected Obj, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.UIService.UIService+<GetUIElement>d__15`1<T>)+20]");
			UIService uIService = (UIService)0;
			UniTask<Component>.Awaiter awaiter;
			System.__Canon result;
			Component component3 = default;
			UniTaskCompletionSource<Component> uniTaskCompletionSource3;
			nint num4;
			Component component;
			_003CGetUIElement_003Ed__15<T> obj;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref this) == null)
			{
				_ = 0;
				_ = 0;
				obj = (_003CGetUIElement_003Ed__15<T>)4294967295L;
				component = null;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.UIService.UIService+<GetUIElement>d__15`1<T>)+30]");
				awaiter = (UniTask<Component>.Awaiter)0;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.UIService.UIService+<GetUIElement>d__15`1<T>)+20]");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.UIService.UIService+<GetUIElement>d__15`1<T>)+28]");
				UniTaskCompletionSource<Component> uniTaskCompletionSource;
				if (((UIService)num).TryGetAliveUIElement(UIElementId.None, out var element))
				{
					nint num2 = 0;
					uIService = (UIService)num2;
					bool flag = (object)element == null;
					result = null;
					if (!flag)
					{
						bool flag2 = ((Dictionary<UIElementId, UniTaskCompletionSource<Component>>)(object)element).TryGetValue((UIElementId)num2, out *(UniTaskCompletionSource<Component>*)(&element));
						bool flag3 = !flag2;
						result = (System.__Canon)flag2;
						uniTaskCompletionSource = (UniTaskCompletionSource<Component>)(&element);
						component = element;
						if (flag3)
						{
							bool flag4 = ((Dictionary<UIElementId, UniTaskCompletionSource<Component>>)(object)component).TryGetValue((UIElementId)uIService, out *(UniTaskCompletionSource<Component>*)uniTaskCompletionSource);
							throw new NullReferenceException();
						}
					}
					obj = (_003CGetUIElement_003Ed__15<T>)4294967294L;
					goto IL_0791;
				}
				bool flag5 = uIService.spawningTasks == null;
				uniTaskCompletionSource = (UniTaskCompletionSource<Component>)(&element);
				component = null;
				if (flag5)
				{
					throw new NullReferenceException();
				}
				Dictionary<UIElementId, UniTaskCompletionSource<Component>> spawningTasks = uIService.spawningTasks;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.UIService.UIService+<GetUIElement>d__15`1<T>)+28]");
				bool flag6 = ((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)spawningTasks).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0, out System.__Canon value);
				uniTaskCompletionSource = (UniTaskCompletionSource<Component>)(&value);
				component = null;
				UniTaskCompletionSource<Component> uniTaskCompletionSource2 = default;
				if (!flag6)
				{
					uniTaskCompletionSource2 = new UniTaskCompletionSource<Component>();
					bool flag7 = uIService.spawningTasks == null;
					uniTaskCompletionSource = (UniTaskCompletionSource<Component>)(&value);
					uniTaskCompletionSource3 = uniTaskCompletionSource2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.UIService.UIService+<GetUIElement>d__15`1<T>)+20]");
					Component component2 = (Component)0;
					if (flag7)
					{
						throw new NullReferenceException();
					}
					Dictionary<UIElementId, UniTaskCompletionSource<Component>> spawningTasks2 = uIService.spawningTasks;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.UIService.UIService+<GetUIElement>d__15`1<T>)+28]");
					((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)spawningTasks2).set_Item((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0, (System.__Canon)(object)uniTaskCompletionSource2);
					nint num3 = 0;
					UIService uIService2 = uIService;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.UIService.UIService+<GetUIElement>d__15`1<T>)+28]");
					UniTaskVoid uniTaskVoid = uIService2._003CGetUIElement_003Eg__SpawnAndPublish_007C15_0<T>(UIElementId.None, uniTaskCompletionSource2);
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					uniTaskCompletionSource = uniTaskCompletionSource2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.UIService.UIService+<GetUIElement>d__15`1<T>)+28]");
					num4 = 0;
					component = (Component)1;
				}
				if (uniTaskCompletionSource2 == null)
				{
					goto IL_0727;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181155AA0");
				nint num5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v827 @ rcx_v30 (Il2CppMethodInfo)+38]");
				bool flag8 = false;
				UniTask<Component>.Awaiter awaiter3 = default;
				UniTask<Component>.Awaiter awaiter2 = awaiter3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v827 @ rcx_v30 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					flag8 = ((Dictionary<UIElementId, UniTaskCompletionSource<Component>>)0).TryGetValue(UIElementId.None, out *(UniTaskCompletionSource<Component>*)null);
					awaiter2 = awaiter3;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rax_v40 (System.Boolean)+18]");
				Dictionary<UIElementId, UniTaskCompletionSource<Component>> dictionary = (Dictionary<UIElementId, UniTaskCompletionSource<Component>>)0;
				bool flag9 = awaiter2 == (UniTask<Component>.Awaiter)(object)0;
				component3 = null;
				awaiter = awaiter3;
				if (!flag9)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ rcx_v31 (System.Collections.Generic.Dictionary`2<GameScripts.UI.Common.UIElementId, Cysharp.Threading.Tasks.UniTaskCompletionSource`1<UnityEngine.Component>>)+38]");
					bool flag10 = false;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ rcx_v31 (System.Collections.Generic.Dictionary`2<GameScripts.UI.Common.UIElementId, Cysharp.Threading.Tasks.UniTaskCompletionSource`1<UnityEngine.Component>>)+38]");
					if ((nint)0 == 0)
					{
						flag10 = dictionary.TryGetValue(UIElementId.None, out *(UniTaskCompletionSource<Component>*)null);
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v862 @ rax_v42 (System.Boolean)+28]");
					Dictionary<UIElementId, UniTaskCompletionSource<Component>> dictionary2 = (Dictionary<UIElementId, UniTaskCompletionSource<Component>>)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v863 @ rax_v43 (System.Collections.Generic.Dictionary`2<GameScripts.UI.Common.UIElementId, Cysharp.Threading.Tasks.UniTaskCompletionSource`1<UnityEngine.Component>>)+12D]");
					object obj2 = (nint)0 & (nint)1;
					bool flag11 = obj2 == null;
					object obj3 = !flag11;
					bool key = (byte)(int)dictionary2 != 0;
					if (obj3 == null)
					{
						key = dictionary2.TryGetValue(UIElementId.None, out *(UniTaskCompletionSource<Component>*)null);
					}
					bool flag12 = ((Dictionary<UIElementId, UniTaskCompletionSource<Component>>)1).TryGetValue(key ? UIElementId.UIRoot : UIElementId.None, out *(UniTaskCompletionSource<Component>*)awaiter2);
					component3 = (Component)awaiter2;
					awaiter = awaiter3;
					if (!flag12)
					{
						obj = (_003CGetUIElement_003Ed__15<T>)0;
						bool flag13 = (object)component != null;
						bool flag14 = false;
						if (!flag13)
						{
							flag14 = false;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v904 @ rax_v48 (System.Boolean)+10]");
						UniTaskCompletionSource<Component> uniTaskCompletionSource4 = (UniTaskCompletionSource<Component>)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v764 @ rbx_v17 (Cysharp.Threading.Tasks.UniTaskCompletionSource`1<UnityEngine.Component>)+38]");
						if ((nint)0 == 0)
						{
							bool flag15 = ((Dictionary<UIElementId, UniTaskCompletionSource<Component>>)(object)uniTaskCompletionSource4).TryGetValue(UIElementId.None, out *(UniTaskCompletionSource<Component>*)awaiter2);
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.UIService.UIService+<GetUIElement>d__15`1<T>)+8]");
						bool flag16 = (nint)0 != 0;
						UniTaskCompletionSource<Component> uniTaskCompletionSource5 = (UniTaskCompletionSource<Component>)awaiter2;
						UIElementId key2 = UIElementId.None;
						if (!flag16)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v764 @ rbx_v17 (Cysharp.Threading.Tasks.UniTaskCompletionSource`1<UnityEngine.Component>)+38]");
							object obj4 = 0;
							uniTaskCompletionSource5 = (UniTaskCompletionSource<Component>)obj4;
							key2 = (UIElementId)(int)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181115630");
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v764 @ rbx_v17 (Cysharp.Threading.Tasks.UniTaskCompletionSource`1<UnityEngine.Component>)+20]");
						object obj5 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v976 @ rax_v52+A0]");
						bool flag17 = false;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v976 @ rax_v52+A0]");
						if ((nint)0 == 0)
						{
							flag17 = ((Dictionary<UIElementId, UniTaskCompletionSource<Component>>)(object)uniTaskCompletionSource4).TryGetValue(key2, out *(UniTaskCompletionSource<Component>*)uniTaskCompletionSource5);
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v988 @ rax_v54 (System.Boolean)+10]");
						Dictionary<UIElementId, UniTaskCompletionSource<Component>> dictionary3 = (Dictionary<UIElementId, UniTaskCompletionSource<Component>>)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v990 @ rax_v55 (System.Collections.Generic.Dictionary`2<GameScripts.UI.Common.UIElementId, Cysharp.Threading.Tasks.UniTaskCompletionSource`1<UnityEngine.Component>>)+12D]");
						object obj6 = (nint)0 & (nint)1;
						bool flag18 = obj6 == null;
						object obj7 = !flag18;
						bool flag19 = (byte)(int)dictionary3 != 0;
						if (obj7 == null)
						{
							flag19 = dictionary3.TryGetValue(key2, out *(UniTaskCompletionSource<Component>*)uniTaskCompletionSource5);
						}
						bool key3 = flag19;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.UIService.UIService+<GetUIElement>d__15`1<T>)+8]");
						bool flag20 = ((Dictionary<UIElementId, UniTaskCompletionSource<Component>>)null).TryGetValue(key3 ? UIElementId.UIRoot : UIElementId.None, out *(UniTaskCompletionSource<Component>*)null);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v764 @ rbx_v17 (Cysharp.Threading.Tasks.UniTaskCompletionSource`1<UnityEngine.Component>)+38]");
						object obj8 = 0;
						bool key4 = flag20;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1000 @ r8_v19+18]");
						bool flag21 = ((Dictionary<UIElementId, UniTaskCompletionSource<Component>>)(&awaiter)).TryGetValue(key4 ? UIElementId.UIRoot : UIElementId.None, out *(UniTaskCompletionSource<Component>*)null);
						return;
					}
				}
			}
			Component result2 = awaiter.GetResult();
			bool flag22 = (object)component != null;
			uniTaskCompletionSource3 = (UniTaskCompletionSource<Component>)(object)component;
			Component component4 = (Component)0;
			if (!flag22)
			{
				uniTaskCompletionSource3 = (UniTaskCompletionSource<Component>)1;
				component4 = (Component)0;
			}
			num4 = (nint)component4;
			bool flag23 = (object)result2 == null;
			result = null;
			nint num6 = 0;
			if (!flag23)
			{
				bool flag24 = ((Dictionary<UIElementId, UniTaskCompletionSource<Component>>)(object)result2).TryGetValue((UIElementId)component4, out *(UniTaskCompletionSource<Component>*)component3);
				bool flag25 = !flag24;
				result = (System.__Canon)flag24;
				num6 = (nint)component4;
				UniTaskCompletionSource<Component> uniTaskCompletionSource = (UniTaskCompletionSource<Component>)(object)component3;
				Component component2 = result2;
				if (flag25)
				{
					bool flag26 = ((Dictionary<UIElementId, UniTaskCompletionSource<Component>>)(object)component2).TryGetValue((UIElementId)num4, out *(UniTaskCompletionSource<Component>*)uniTaskCompletionSource);
					component = (Component)(object)uniTaskCompletionSource3;
					uIService = (UIService)(object)component2;
					goto IL_0727;
				}
			}
			obj = (_003CGetUIElement_003Ed__15<T>)4294967294L;
			if (uniTaskCompletionSource3 != null)
			{
			}
			goto IL_0791;
			IL_0791:
			AsyncUniTaskMethodBuilder<System.__Canon> asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskMethodBuilder<System.__Canon>*)asyncUniTaskMethodBuilder)->SetResult(result);
			return;
			IL_0727:
			throw new NullReferenceException();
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
	private struct _003CInitialize_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UIService _003C_003E4__this;

		public Action onComplete;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0032: Expected Obj, but got I4
			//IL_003b: Expected VT, but got I4
			//IL_0081: Expected VT, but got I4
			//IL_0090: Expected I4, but got I8
			//IL_0099: Expected VT, but got I4
			//IL_046a: Expected I4, but got I8
			//IL_0106: Expected Obj, but got I
			//IL_0447: Invalid comparison between VT and I4
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0380: Expected Obj, but got Unknown
			//IL_0409: Invalid comparison between VT and I4
			//IL_0420: Expected VT, but got I4
			//IL_0429: Expected VT, but got I4
			//IL_0293: Expected VT, but got I4
			//IL_029c: Expected VT, but got I4
			//IL_03ab: Invalid comparison between VT and I4
			//IL_03c2: Expected Obj, but got I4
			//IL_03cb: Expected VT, but got I4
			//IL_03d4: Expected VT, but got I4
			//IL_02ca: Expected VT, but got Ref
			//IL_02d8: Expected Ref, but got VT
			//IL_019b: Expected Obj, but got I4
			//IL_01a4: Expected VT, but got I4
			//IL_01ad: Expected VT, but got I4
			//IL_01db: Expected VT, but got Ref
			//IL_01e9: Expected Ref, but got VT
			UIService uIService = _003C_003E4__this;
			object obj;
			UniTask.Awaiter awaiter3 = default;
			UniTask.Awaiter awaiter6;
			UniTask.Awaiter awaiter5;
			UniTask.Awaiter awaiter4;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				obj = 0;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				awaiter3 = _003C_003Eu__1;
			}
			else
			{
				if (_003C_003E1__state == 1)
				{
					awaiter4 = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter5 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					goto IL_02e2;
				}
				if (_003C_003E4__this == null)
				{
					throw new NullReferenceException();
				}
				Dictionary<UIElementId, Component>.KeyCollection keys = uIService.spawnedUIElements.Keys;
				List<UIElementId> list = (List<UIElementId>)(object)new List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>((IEnumerable<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)keys);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v477 @ rax_v48 (System.Collections.Generic.List`1<GameScripts.UI.Common.UIElementId>)+18]");
				object obj2 = 0;
				UIElementId id = default;
				while (true)
				{
					obj2--;
					if ((nint)obj2 < 0)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
					_003C_003E4__this.DestroyUIElement(id);
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1816A5440");
				_003CSpawnUIRoot_003Ed__18 obj3 = default;
				obj3.MoveNext();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
				bool flag = awaiter3 == (UniTask.Awaiter)(object)0;
				awaiter6 = awaiter3;
				obj = 1;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				UniTask.Awaiter awaiter = (UniTask.Awaiter)0;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj4 = default;
					bool flag2 = obj4 != null;
					awaiter6 = awaiter3;
					obj = 1;
					awaiter2 = (UniTask.Awaiter)0;
					awaiter = (UniTask.Awaiter)0;
					if (!flag2)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter3;
						AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			GameScripts.UI.Common.UI uIElementSync = _003C_003E4__this.GetUIElementSync<GameScripts.UI.Common.UI>(UIElementId.UIRoot);
			uIElementSync.Initialize();
			_003CPrewarmUIElements_003Ed__21 obj5 = default;
			obj5.MoveNext();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
			if (obj == null)
			{
			}
			bool flag3 = awaiter3 == (UniTask.Awaiter)(object)0;
			awaiter6 = awaiter3;
			awaiter5 = (UniTask.Awaiter)0;
			awaiter4 = (UniTask.Awaiter)0;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj6 = default;
				bool flag4 = obj6 != null;
				awaiter6 = awaiter3;
				awaiter5 = (UniTask.Awaiter)0;
				awaiter4 = (UniTask.Awaiter)0;
				if (!flag4)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			goto IL_02e2;
			IL_02e2:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Action action = onComplete;
			if (onComplete != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v337.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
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
	private struct _003CPrewarmUIElements_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UIService _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0032: Expected VT, but got I4
			//IL_0083: Expected Obj, but got I
			//IL_0391: Expected I4, but got I8
			//IL_009e: Expected Obj, but got Ref
			//IL_00a3: Expected I, but got Obj
			//IL_0301: Invalid comparison between VT and I4
			//IL_00b9: Invalid comparison between VT and I4
			//IL_00c7: Expected Obj, but got Ref
			//IL_00f4: Expected I, but got VT
			//IL_0115: Expected VT, but got Ref
			//IL_012b: Expected VT, but got Ref
			//IL_034f: Invalid comparison between VT and I4
			//IL_036a: Expected VT, but got Obj
			//IL_01c9: Expected VT, but got Obj
			//IL_0229: Invalid comparison between VT and I4
			UIService uIService = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				UniTask.Awaiter awaiter3 = _003C_003Eu__1;
			}
			else
			{
				List<UniTask> list = new List<UniTask>();
				UIConfig uiConfig = uIService.uiConfig;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ rax_v13 (GameScripts.UI.Common.UIConfig)+18]");
				Dictionary<UIElementId, UIElementConfig>.ValueCollection values = ((Dictionary<UIElementId, UIElementConfig>)0).Values;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
				int num = default;
				object obj = (object)(&num);
				nint num2 = unchecked((nint)null);
				UniTask.Awaiter awaiter4 = default;
				UniTask.Awaiter awaiter2 = awaiter4;
				object obj2 = default;
				object obj4 = default;
				object obj5 = default;
				object obj6 = default;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
					if (obj2 == null)
					{
						break;
					}
					bool flag = awaiter4 == (UniTask.Awaiter)(object)0;
					object obj3 = (object)(&obj4);
					if (!flag)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v518 @ stack_-C8 (Cysharp.Threading.Tasks.UniTask+Awaiter)+2C]");
						bool flag2 = (nint)0 == 0;
						num2 = (nint)awaiter4;
						if (!flag2)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180AB8AF0");
							UniTask uniTask = (UniTask<System.__Canon>)(&obj5);
							list.Add((UniTask)(&obj6));
							num2 = 0;
							awaiter2 = awaiter4;
						}
						continue;
					}
					throw new NullReferenceException();
				}
				if ((nint)obj < 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				}
				UniTask uniTask2 = UniTask.WhenAll(list);
				UniTask.Awaiter awaiter3 = default;
				bool flag3 = awaiter3 == (UniTask.Awaiter)(object)0;
				UniTask.Awaiter awaiter5 = awaiter3;
				UniTask.Awaiter awaiter = (UniTask.Awaiter)uniTask2.source;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					int num3 = default;
					bool flag4 = num3 != 0;
					awaiter5 = awaiter3;
					awaiter = (UniTask.Awaiter)uniTask2.source;
					if (!flag4)
					{
						_003C_003E1__state = num3;
						_003C_003Eu__1 = awaiter3;
						nint num4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v309 @ rbx_v8 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CPrewarmUIElements_003Ed__21>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CPrewarmUIElements_003Ed__21, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
						return;
					}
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

	[StructLayout((LayoutKind)3)]
	private struct _003CSpawnUIElement_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Component> _003C_003Et__builder;

		public UIService _003C_003E4__this;

		public UIElementId id;

		private UIElementConfig _003Cconfig_003E5__2;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0020: Expected VT, but got I4
			//IL_0035: Expected I4, but got I8
			//IL_004d: Expected VT, but got I4
			//IL_032c: Expected VT, but got I4
			//IL_036d: Expected VT, but got I4
			//IL_0b26: Expected I4, but got Obj
			//IL_0b45: Expected I4, but got Obj
			//IL_0b45: Expected Obj, but got I
			//IL_039a: Expected VT, but got I4
			//IL_03b2: Expected I, but got Obj
			//IL_0a10: Expected I4, but got Obj
			//IL_0469: Expected Obj, but got I
			//IL_03ea: Expected Obj, but got I
			//IL_0c9f: Expected Obj, but got I
			//IL_0ca8: Invalid comparison between VT and I4
			//IL_0cc4: Expected VT, but got Obj
			//IL_0c65: Expected Obj, but got I4
			//IL_0bb6: Expected I, but got Obj
			//IL_04ae: Expected Obj, but got I
			//IL_074f: Expected Obj, but got I4
			//IL_0765: Expected Obj, but got I
			//IL_076e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0773: Expected Obj, but got Unknown
			//IL_0789: Unknown result type (might be due to invalid IL or missing references)
			//IL_078e: Expected Obj, but got Unknown
			//IL_09e3: Expected Obj, but got I
			//IL_04cb: Expected Obj, but got I
			//IL_051f: Expected Obj, but got I
			//IL_0535: Expected Obj, but got I
			//IL_054f: Expected Obj, but got I4
			//IL_0557: Expected I4, but got Obj
			//IL_0c01: Expected Obj, but got I4
			//IL_0593: Expected Obj, but got VT
			//IL_0593: Expected Obj, but got I4
			//IL_013b: Expected Obj, but got I4
			//IL_0602: Invalid comparison between VT and I4
			//IL_0613: Expected I, but got VT
			//IL_017c: Expected I, but got Obj
			//IL_018c: Expected Obj, but got I
			//IL_0669: Expected Obj, but got I
			//IL_06b5: Expected Obj, but got I
			//IL_06cb: Expected Obj, but got I
			//IL_06e5: Expected Obj, but got I4
			//IL_01c1: Expected I, but got Obj
			//IL_0719: Expected Obj, but got VT
			//IL_0719: Expected I4, but got Obj
			//IL_0738: Expected Obj, but got I
			//IL_0738: Expected Obj, but got Ref
			//IL_06a0: Expected Obj, but got I
			//IL_06a0: Expected I4, but got Obj
			//IL_06a0: Expected Obj, but got I
			//IL_064e: Expected Obj, but got Ref
			//IL_0704: Expected Obj, but got I
			//IL_0704: Expected I4, but got Obj
			//IL_020c: Expected I, but got Obj
			//IL_0211: Expected I, but got Obj
			//IL_0241: Expected I, but got Obj
			//IL_024f: Expected I, but got Obj
			//IL_025f: Expected Obj, but got I
			//IL_07a1: Expected I, but got Obj
			//IL_07b1: Expected Obj, but got I
			//IL_0c29: Expected I4, but got I8
			//IL_0c44: Invalid comparison between VT and I4
			//IL_029b: Expected Obj, but got I
			//IL_07ed: Expected Obj, but got I
			//IL_0846: Expected Obj, but got I
			//IL_08a9: Expected Obj, but got I
			//IL_08c3: Expected Obj, but got I4
			//IL_0d1e: Expected Obj, but got VT
			//IL_087e: Expected Obj, but got I
			//IL_087e: Expected Obj, but got I
			//IL_08e2: Expected Obj, but got I
			//IL_08e2: Expected Obj, but got I4
			//IL_08ff: Expected Obj, but got I
			//IL_0977: Expected Obj, but got I
			//IL_0980: Unknown result type (might be due to invalid IL or missing references)
			//IL_0985: Expected Obj, but got Unknown
			//IL_090d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0912: Expected Obj, but got Unknown
			UIService uIService = _003C_003E4__this;
			UIElementConfig uIElementConfig;
			UniTask<GameObject>.Awaiter awaiter;
			nint num;
			UniTask<GameObject>.Awaiter awaiter2;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.UIService.UIService+<SpawnUIElement>d__19)+48]");
				num = 0;
				_003C_003Eu__1 = (UniTask<GameObject>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				uIElementConfig = null;
				awaiter = _003C_003Eu__1;
				awaiter2 = (UniTask<GameObject>.Awaiter)0;
				goto IL_0ce7;
			}
			UIElementConfig config = uIService.uiConfig.GetConfig(id);
			_003Cconfig_003E5__2 = config;
			Type scriptType = _003Cconfig_003E5__2.ScriptType;
			bool flag = ((object)scriptType).Equals((object)null);
			UniTask<GameObject>.Awaiter awaiter3 = (UniTask<GameObject>.Awaiter)0;
			UIElementConfig uIElementConfig2;
			if (!flag)
			{
				IAssetsProvider assetsProvider = uIService.assetsProvider;
				uIElementConfig2 = _003Cconfig_003E5__2;
				bool flag2 = _003Cconfig_003E5__2 == null;
				awaiter3 = (UniTask<GameObject>.Awaiter)0;
				if (!flag2)
				{
					bool flag3 = uIService.assetsProvider == null;
					awaiter3 = (UniTask<GameObject>.Awaiter)0;
					if (!flag3)
					{
						nint num2 = (nint)assetsProvider;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v778 @ r10_v19 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_042a;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v778 @ r10_v19 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+90]");
						object obj = 0;
						int num3 = 0;
						while (true)
						{
							object obj2 = num3 + num3;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v832 @ r8_v49+v835 @ rax_v145*8]");
							if (0 == (nint)typeof(IAssetsProvider))
							{
								break;
							}
							num3++;
							int num4 = num3;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v778 @ r10_v19 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
							if ((nint)num4 < (nint)0)
							{
								continue;
							}
							goto IL_042a;
						}
						object obj3 = num3 + num3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v832 @ r8_v49+8+v909 @ rcx_v103*8]");
						object obj4 = (nint)0 + (nint)9;
						object obj5 = obj4 + 19;
						object obj6 = obj5 << 4;
						object obj7 = obj6 + num2;
						goto IL_0439;
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
			}
			GameObject result = ((UniTask<GameObject>.Awaiter*)typeof(UIElementId))->GetResult();
			Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_value_box\"");
			object obj8 = default;
			string text = $"UI element {obj8} has no Script configured.";
			((Dictionary<UIElementId, Component>)(object)typeof(InvalidOperationException)).set_Item((UIElementId)obj8, (Component)null);
			InvalidOperationException ex = new InvalidOperationException(text);
			((Dictionary<UIElementId, Component>)0).set_Item((UIElementId)text, (Component)null);
			throw ex;
			IL_0439:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v906 @ rax_v109] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v924 @ rax_v111+10]");
			num = 0;
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v950 @ rcx_v82 (Il2CppMethodInfo)+38]");
			object obj9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v950 @ rcx_v82 (Il2CppMethodInfo)+38]");
			bool flag4 = (nint)0 != 0;
			UniTask<GameObject>.Awaiter awaiter5 = default;
			UniTask<GameObject>.Awaiter awaiter4 = awaiter5;
			if (!flag4)
			{
				((Dictionary<UIElementId, Component>)0).set_Item(UIElementId.None, (Component)(object)uIElementConfig2.Prefab__BackingField);
				awaiter4 = awaiter5;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rax_v114+18]");
			Dictionary<UIElementId, Component> dictionary = (Dictionary<UIElementId, Component>)0;
			bool flag5 = awaiter4 == (UniTask<GameObject>.Awaiter)(object)0;
			nint num6 = 5;
			awaiter3 = (UniTask<GameObject>.Awaiter)uIElementConfig2.Prefab__BackingField;
			uIElementConfig = null;
			awaiter = awaiter5;
			awaiter2 = awaiter4;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v83 (System.Collections.Generic.Dictionary`2<GameScripts.UI.Common.UIElementId, UnityEngine.Component>)+38]");
				object obj10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v83 (System.Collections.Generic.Dictionary`2<GameScripts.UI.Common.UIElementId, UnityEngine.Component>)+38]");
				if ((nint)0 == 0)
				{
					dictionary.set_Item(UIElementId.None, (Component)(object)uIElementConfig2.Prefab__BackingField);
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1067 @ rax_v116+28]");
				Dictionary<UIElementId, Component> dictionary2 = (Dictionary<UIElementId, Component>)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1068 @ rax_v117 (System.Collections.Generic.Dictionary`2<GameScripts.UI.Common.UIElementId, UnityEngine.Component>)+12D]");
				object obj11 = (nint)0 & (nint)1;
				bool flag6 = obj11 == null;
				object obj12 = !flag6;
				UIElementId key = (UIElementId)dictionary2;
				if (obj12 == null)
				{
					dictionary2.set_Item(UIElementId.None, (Component)(object)uIElementConfig2.Prefab__BackingField);
				}
				((Dictionary<UIElementId, Component>)1).set_Item(key, (Component)awaiter4);
				object obj13 = default;
				bool flag7 = obj13 != null;
				num6 = num;
				awaiter3 = awaiter4;
				uIElementConfig = null;
				awaiter = awaiter5;
				awaiter2 = awaiter4;
				if (!flag7)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter5;
					bool flag8 = _003C_003Et__builder != (AsyncUniTaskMethodBuilder<Component>)(object)0;
					nint num7 = (nint)awaiter4;
					UnityEngine.Object obj14 = null;
					if (!flag8)
					{
						ref Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon> reference = ref System.Runtime.CompilerServices.Unsafe.As<_003CSpawnUIElement_003Ed__19, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSpawnUIElement_003Ed__19, System.__Canon>.SetStateMachine(ref this, ref reference);
						num7 = 0;
						obj14 = (UnityEngine.Object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
					}
					nint num8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1268 @ rax_v124 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<UnityEngine.Component>>)+A0]");
					object obj15 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1268 @ rax_v124 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<UnityEngine.Component>>)+A0]");
					if ((nint)0 == 0)
					{
						((Dictionary<UIElementId, Component>)0).set_Item((UIElementId)obj14, (Component)num7);
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1298 @ rax_v126+10]");
					Dictionary<UIElementId, Component> dictionary3 = (Dictionary<UIElementId, Component>)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1352 @ rax_v128 (System.Collections.Generic.Dictionary`2<GameScripts.UI.Common.UIElementId, UnityEngine.Component>)+12D]");
					object obj16 = (nint)0 & (nint)1;
					bool flag9 = obj16 == null;
					object obj17 = !flag9;
					if (obj17 == null)
					{
						dictionary3.set_Item((UIElementId)obj14, (Component)num7);
					}
					((Dictionary<UIElementId, Component>)null).set_Item((UIElementId)dictionary3, (Component)_003C_003Et__builder);
					nint num9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1389 @ r8_v43 (Il2CppMethodRgctx<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<UnityEngine.Component>::AwaitUnsafeOnCompleted>)+18]");
					UIElementId key2 = default;
					((Dictionary<UIElementId, Component>)(&awaiter)).set_Item(key2, (Component)0);
					return;
				}
			}
			goto IL_0ce7;
			IL_0c1a:
			_003C_003E1__state = -2;
			_003Cconfig_003E5__2 = uIElementConfig;
			nint num10 = 0;
			if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder<Component>)(object)0)
			{
				return;
			}
			AsyncUniTaskMethodBuilder<Component> asyncUniTaskMethodBuilder = _003C_003Et__builder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1394 @ rcx_v20 (Il2CppMethodInfo)+38]");
			object obj18 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1394 @ rcx_v20 (Il2CppMethodInfo)+38]");
			nint num11;
			if ((nint)0 == 0)
			{
				((Dictionary<UIElementId, Component>)0).set_Item(UIElementId.None, (Component)num11);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1444 @ rax_v24+10]");
			UIElementId uIElementId = UIElementId.None;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1457 @ rdx_v19 (GameScripts.UI.Common.UIElementId)+12D]");
			object obj19 = (nint)0 & (nint)1;
			bool flag10 = obj19 == null;
			object obj20 = !flag10;
			if (obj20 == null)
			{
				((Dictionary<UIElementId, Component>)uIElementId).set_Item(uIElementId, (Component)num11);
				UIElementId uIElementId2 = default;
				uIElementId = uIElementId2;
			}
			object obj21 = asyncUniTaskMethodBuilder;
			UIElementConfig uIElementConfig3 = uIElementConfig;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1461 @ r9_v5+126]");
			if ((nint)uIElementConfig3 >= 0)
			{
				goto IL_0936;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1461 @ r9_v5+90]");
			object obj22 = 0;
			while (true)
			{
				object obj23 = (object)uIElementConfig + (object)uIElementConfig;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1474 @ r8_v15+v1479 @ rax_v32*8]");
				if ((nint)0 == (nint)uIElementId)
				{
					break;
				}
				uIElementConfig = (UIElementConfig)(uIElementConfig + 1);
				UIElementConfig uIElementConfig4 = uIElementConfig;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1461 @ r9_v5+126]");
				if ((nint)uIElementConfig4 < 0)
				{
					continue;
				}
				goto IL_0936;
			}
			object obj24 = (object)uIElementConfig + (object)uIElementConfig;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1474 @ r8_v15+8+v1533 @ rcx_v28*8]");
			object obj25 = (nint)0 + (nint)2;
			object obj26 = obj25 + 19;
			object obj27 = obj26 << 4;
			object obj28 = obj27 + obj21;
			goto IL_0945;
			IL_0936:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0945;
			IL_042a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0439;
			IL_0945:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1530 @ rax_v26] (should have been resolved before IL gen)");
			return;
			IL_0ce7:
			GameObject result2 = awaiter.GetResult();
			if (_003Cconfig_003E5__2 != null)
			{
				Type scriptType2 = _003Cconfig_003E5__2.ScriptType;
				if ((object)result2 != null)
				{
					Component component = result2.GetComponent(scriptType2);
					bool flag11 = component != null;
					Component value = null;
					Type type = scriptType2;
					UnityEngine.Object obj29 = null;
					if (flag11)
					{
						type = (Type)(object)_003Cconfig_003E5__2;
						bool flag12 = uIService == null;
						value = null;
						obj29 = null;
						if (flag12)
						{
							throw new NullReferenceException();
						}
						bool flag13 = uIService.spawnedUIElements == null;
						nint num12 = unchecked((nint)null);
						obj29 = null;
						if (!flag13)
						{
							((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)uIService.spawnedUIElements).set_Item((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id, (System.__Canon)(object)component);
							GameScripts.UI.Common.UI uIElementSync = uIService.GetUIElementSync<GameScripts.UI.Common.UI>(UIElementId.UIRoot);
							bool flag14 = _003Cconfig_003E5__2 == null;
							num6 = 0;
							num12 = 0;
							obj29 = (UnityEngine.Object)1;
							if (!flag14)
							{
								bool flag15 = (object)uIElementSync == null;
								num6 = 0;
								num12 = 0;
								obj29 = (UnityEngine.Object)1;
								if (!flag15)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1153 @ r14_v6 (System.Type)+1C]");
									RectTransform parent = uIElementSync.GetParent(UIElementParent.None);
									bool flag16 = (object)component == null;
									num6 = 0;
									num12 = unchecked((nint)null);
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1153 @ r14_v6 (System.Type)+1C]");
									obj29 = (UnityEngine.Object)0;
									if (!flag16)
									{
										Transform transform = component.transform;
										bool flag17 = (object)transform == null;
										num6 = 0;
										num12 = unchecked((nint)null);
										obj29 = null;
										if (!flag17)
										{
											transform.SetParent(parent, worldPositionStays: false);
											Transform transform2 = component.transform;
											bool flag18 = (object)transform2 == null;
											num6 = unchecked((nint)null);
											num12 = unchecked((nint)null);
											obj29 = null;
											if (!flag18)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1153 @ r14_v6 (System.Type)+28]");
												transform2.SetSiblingIndex(0);
												num11 = (nint)component;
												nint num13 = (nint)typeof(UIWindow);
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1282 @ rdx_v14 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+128]");
												object obj30 = 0;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1281 @ r8_v10 (Il2CppClass<UnityEngine.Component>)+128]");
												nint num14 = 0;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1282 @ rdx_v14 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+128]");
												if (num14 >= 0)
												{
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1281 @ r8_v10 (Il2CppClass<UnityEngine.Component>)+A8]");
													object obj31 = 0;
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1311 @ rax_v45+FFFFFFF8+v1283 @ rax_v19*8]");
													if (0 == (nint)typeof(UIWindow))
													{
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1153 @ r14_v6 (System.Type)+2D]");
														_ = 0;
														goto IL_0c1a;
													}
												}
												nint num15 = (nint)typeof(UIPopup);
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1336 @ rdx_v22 (Il2CppClass<GameScripts.UI.Popups.UIPopup>)+128]");
												object obj32 = 0;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1281 @ r8_v10 (Il2CppClass<UnityEngine.Component>)+128]");
												nint num16 = 0;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1336 @ rdx_v22 (Il2CppClass<GameScripts.UI.Popups.UIPopup>)+128]");
												if (num16 >= 0)
												{
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1281 @ r8_v10 (Il2CppClass<UnityEngine.Component>)+A8]");
													object obj33 = 0;
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1360 @ rax_v43+FFFFFFF8+v1337 @ rax_v42*8]");
													if (0 == (nint)typeof(UIPopup))
													{
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1153 @ r14_v6 (System.Type)+2D]");
														_ = 0;
													}
												}
												goto IL_0c1a;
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
						value = (Component)num12;
						throw new NullReferenceException();
					}
					((Dictionary<UIElementId, Component>)(object)typeof(UIElementId)).set_Item((UIElementId)obj29, value);
					Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_value_box\"");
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
	private struct _003CSpawnUIRoot_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UIService _003C_003E4__this;

		private UniTask<GameScripts.UI.Common.UI>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0010: Expected VT, but got I4
			//IL_0025: Expected I4, but got I8
			//IL_00de: Expected I, but got Obj
			//IL_0170: Expected Obj, but got I
			//IL_0116: Expected Obj, but got I
			//IL_01a4: Expected Obj, but got I
			//IL_045d: Expected Obj, but got I4
			//IL_007a: Expected I4, but got I8
			//IL_048f: Expected Obj, but got I
			//IL_0498: Invalid comparison between VT and I4
			//IL_03ba: Expected Obj, but got I4
			//IL_03d7: Expected Obj, but got I
			//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e5: Expected Obj, but got Unknown
			//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0400: Expected Obj, but got Unknown
			//IL_043c: Invalid comparison between VT and I4
			//IL_01fb: Expected Obj, but got I
			//IL_0099: Expected Obj, but got VT
			//IL_0099: Expected I4, but got Obj
			//IL_0099: Expected Obj, but got I4
			//IL_0242: Expected Obj, but got I
			//IL_0258: Expected Obj, but got I
			//IL_0272: Expected Obj, but got I4
			//IL_0353: Invalid comparison between VT and I4
			UIService uIService = _003C_003E4__this;
			UniTask<GameScripts.UI.Common.UI>.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (UniTask<GameScripts.UI.Common.UI>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				goto IL_04b4;
			}
			UIConfig uiConfig = uIService.uiConfig;
			UIElementConfig uIElementConfig = uiConfig.UIRootConfig__BackingField;
			IAssetsProvider assetsProvider = uIService.assetsProvider;
			nint num = 0;
			nint num2 = (nint)assetsProvider;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v491 @ r10_v9 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0156;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v491 @ r10_v9 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+90]");
			object obj = 0;
			int num3 = 0;
			while (true)
			{
				object obj2 = num3 + num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v595 @ r8_v11+v518 @ rax_v58*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				num3++;
				int num4 = num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v491 @ r10_v9 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
				if ((nint)num4 < (nint)0)
				{
					continue;
				}
				goto IL_0156;
			}
			object obj3 = num3 + num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v595 @ r8_v11+8+v594 @ rdx_v27*8]");
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ r14_v9 (Il2CppMethodInfo)+50]");
			object obj4 = num5 + 0;
			object obj5 = obj4 + 19;
			object obj6 = obj5 << 4;
			object obj7 = obj6 + num2;
			goto IL_0175;
			IL_04b4:
			GameScripts.UI.Common.UI result = awaiter.GetResult();
			((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)uIService.spawnedUIElements).set_Item((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)1, (System.__Canon)(object)result);
			GameObject gameObject = result.gameObject;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				((Dictionary<UIElementId, Component>)2).set_Item((UIElementId)typeof(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise), (Component)_003C_003Et__builder);
			}
			return;
			IL_0156:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ r14_v9 (Il2CppMethodInfo)+50]");
			obj = 0;
			goto IL_0175;
			IL_0175:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v612 @ rax_v29+8] (should have been resolved before IL gen)");
			nint num6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v645 @ rcx_v24 (Il2CppMethodInfo)+38]");
			object obj8 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v645 @ rcx_v24 (Il2CppMethodInfo)+38]");
			bool flag = (nint)0 != 0;
			UniTask<GameScripts.UI.Common.UI>.Awaiter awaiter3 = default;
			UniTask<GameScripts.UI.Common.UI>.Awaiter awaiter2 = awaiter3;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				awaiter2 = awaiter3;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rax_v33+18]");
			object obj9 = 0;
			bool flag2 = awaiter2 == (UniTask<GameScripts.UI.Common.UI>.Awaiter)(object)0;
			awaiter = awaiter3;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ rcx_v25+38]");
				object obj10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ rcx_v25+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v710 @ rax_v35+28]");
				object obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v723 @ rax_v37+12D]");
				object obj12 = (nint)0 & (nint)1;
				bool flag3 = obj12 == null;
				object obj13 = !flag3;
				if (obj13 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj14 = default;
				bool flag4 = obj14 != null;
				awaiter = awaiter3;
				if (!flag4)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v635 @ rax_v30+10]");
					_ = 0;
					nint num7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v552 @ rdi_v13 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v552 @ rdi_v13 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
					}
					if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSpawnUIRoot_003Ed__18>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CSpawnUIRoot_003Ed__18, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
					return;
				}
			}
			goto IL_04b4;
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

	private readonly Dictionary<UIElementId, Component> spawnedUIElements;

	private readonly Dictionary<UIElementId, UniTaskCompletionSource<Component>> spawningTasks;

	private UIConfig uiConfig;

	private IAssetsProvider assetsProvider;

	public GameScripts.UI.Common.UI UI => GetUIElementSync<GameScripts.UI.Common.UI>(UIElementId.UIRoot);

	public HUD HUD => GetUIElementSync<HUD>(UIElementId.HUD);

	public MainMenu MainMenu => GetUIElementSync<MainMenu>(UIElementId.MainMenu);

	private void Construct(IAssetsProvider assetsProvider, IConfigsProvider configsProvider)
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
		this.assetsProvider = assetsProvider;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+v66 @ rax_v12*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+8+v122 @ rdx_v9*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rbx_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v4+8]");
		UIConfig config = ((IConfigsProvider)0).GetConfig<UIConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v139 @ rax_v5 (GameScripts.UI.Common.UIConfig)+8] (should have been resolved before IL gen)");
		UIConfig uIConfig = default;
		uiConfig = uIConfig;
	}

	public unsafe UniTask Initialize(Action onComplete = null)
	{
		//IL_0047: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CInitialize_003Ed__11 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	public bool IsUIElementSpawned(UIElementId id)
	{
		//IL_00a7: Expected I4, but got Obj
		if (spawnedUIElements != null)
		{
			if (((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)spawnedUIElements).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id, out System.__Canon value))
			{
				if (!((UnityEngine.Object)(object)value == null))
				{
					return true;
				}
				if (spawnedUIElements == null)
				{
					goto IL_0099;
				}
				bool flag = ((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)spawnedUIElements).Remove((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id);
			}
			return false;
		}
		goto IL_0099;
		IL_0099:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe bool TryGetAliveUIElement(UIElementId id, out Component element)
	{
		//IL_00b1: Expected I4, but got Obj
		if (spawnedUIElements != null)
		{
			if (((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)spawnedUIElements).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id, out System.Runtime.CompilerServices.Unsafe.As<Component, System.__Canon>(ref element)))
			{
				if (!(element == null))
				{
					return true;
				}
				if (spawnedUIElements == null)
				{
					goto IL_00a3;
				}
				bool flag = ((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)spawnedUIElements).Remove((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id);
				ref Component reference = ref *(Component*)null;
			}
			return false;
		}
		goto IL_00a3;
		IL_00a3:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public void DestroyUIElement(UIElementId id)
	{
		//IL_0064: Expected I, but got Obj
		//IL_009c: Expected Obj, but got I
		//IL_00a5: Expected Obj, but got I4
		//IL_0156: Expected Obj, but got I
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected Obj, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		if (!((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)spawnedUIElements).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id, out System.__Canon value))
		{
			return;
		}
		IAssetsProvider assetsProvider = this.assetsProvider;
		UIElementConfig config = uiConfig.GetConfig(id);
		nint num = (nint)assetsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r9_v4 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00dc;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r9_v4 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r8_v10+v229 @ rax_v18*8]");
			if (0 == (nint)typeof(IAssetsProvider))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r9_v4 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00dc;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r8_v10+8+v283 @ rcx_v15*8]");
		object obj6 = (nint)0 + (nint)3;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00eb;
		IL_00eb:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v280 @ rax_v7] (should have been resolved before IL gen)");
		GameObject gameObject = ((Component)(object)value).gameObject;
		UnityEngine.Object.Destroy(gameObject);
		bool flag = ((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)spawnedUIElements).Remove((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id);
		return;
		IL_00dc:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00eb;
	}

	public UniTask<T> GetUIElement<T>(UIElementId id) where T : Component
	{
		//IL_0047: Expected Obj, but got I
		//IL_0057: Expected Obj, but got I
		//IL_009e: Expected Obj, but got I
		//IL_00b8: Expected Obj, but got I
		//IL_00d8: Expected VT, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r9+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r9+38]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rax_v5+8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rsi_v2+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rsi_v2+38]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180FD79D0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ r9+38]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805EE020");
		object obj5 = default;
		UIService uIService = (UIService)obj5;
		spawnedUIElements = null;
		return (UniTask<T>)this;
	}

	public T GetUIElement<T>(UIElementId id, Action<T> onComplete) where T : Component
	{
		_003C_003Ec__DisplayClass16_0<T> obj = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F3A20");
		obj._003C_003E4__this = this;
		obj.id = id;
		Action<T> onComplete2 = default;
		obj.onComplete = onComplete2;
		if (!TryGetAliveUIElement(obj.id, out var element))
		{
			UniTask uniTask = obj._003CGetUIElement_003Eg__Await_007C0();
			return null;
		}
		bool flag = (object)element == null;
		T result = null;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
			T val = default;
			bool flag2 = (object)val == null;
			result = val;
			if (flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				T result2 = default;
				return result2;
			}
		}
		Action<T> onComplete3 = obj.onComplete;
		if (obj.onComplete != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v198 @ rcx_v12 (System.Action`1<T>)+18] (should have been resolved before IL gen)");
		}
		return result;
	}

	public T GetUIElementSync<T>(UIElementId id) where T : Component
	{
		if (TryGetAliveUIElement(id, out var _))
		{
			return null;
		}
		return null;
	}

	private unsafe UniTask SpawnUIRoot()
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CSpawnUIRoot_003Ed__18 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private UniTask<Component> SpawnUIElement(UIElementId id)
	{
		//IL_0020: Expected VT, but got Obj
		_003CSpawnUIElement_003Ed__19 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805EE020");
		object obj2 = default;
		UIService uIService = (UIService)obj2;
		spawnedUIElements = null;
		return (UniTask<Component>)this;
	}

	private Component SetupUIElement(UIElementId id, UIElementConfig config, Component clone)
	{
		//IL_00f8: Expected I, but got Obj
		//IL_0100: Expected I, but got Obj
		//IL_0110: Expected Obj, but got I
		//IL_0196: Expected I, but got Obj
		//IL_01a6: Expected Obj, but got I
		//IL_014c: Expected Obj, but got I
		//IL_01e2: Expected Obj, but got I
		if (spawnedUIElements != null)
		{
			((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)spawnedUIElements).set_Item((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id, (System.__Canon)(object)clone);
			GameScripts.UI.Common.UI uIElementSync = GetUIElementSync<GameScripts.UI.Common.UI>(UIElementId.UIRoot);
			if (config != null && (object)uIElementSync != null)
			{
				RectTransform parent = uIElementSync.GetParent(config.Parent__BackingField);
				if ((object)clone != null)
				{
					Transform transform = clone.transform;
					if ((object)transform != null)
					{
						transform.SetParent(parent, worldPositionStays: false);
						Transform transform2 = clone.transform;
						if ((object)transform2 != null)
						{
							transform2.SetSiblingIndex(config.Order__BackingField);
							nint num = (nint)typeof(UIWindow);
							nint num2 = (nint)clone;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v199 @ rdx_v9 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+128]");
							object obj = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r8_v7 (Il2CppClass<UnityEngine.Component>)+128]");
							nint num3 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v199 @ rdx_v9 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+128]");
							if (num3 >= 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r8_v7 (Il2CppClass<UnityEngine.Component>)+A8]");
								object obj2 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rax_v19+FFFFFFF8+v200 @ rax_v12*8]");
								if (0 == (nint)typeof(UIWindow))
								{
									_ = config.PauseTimeOnOpen__BackingField;
									goto IL_0277;
								}
							}
							nint num4 = (nint)typeof(UIPopup);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ rdx_v11 (Il2CppClass<GameScripts.UI.Popups.UIPopup>)+128]");
							object obj3 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r8_v7 (Il2CppClass<UnityEngine.Component>)+128]");
							nint num5 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ rdx_v11 (Il2CppClass<GameScripts.UI.Popups.UIPopup>)+128]");
							if (num5 >= 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r8_v7 (Il2CppClass<UnityEngine.Component>)+A8]");
								object obj4 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ rax_v17+FFFFFFF8+v240 @ rax_v16*8]");
								if (0 == (nint)typeof(UIPopup))
								{
									_ = config.PauseTimeOnOpen__BackingField;
								}
							}
							goto IL_0277;
						}
					}
				}
			}
		}
		return (Component)(object)new NullReferenceException();
		IL_0277:
		return clone;
	}

	private unsafe UniTask PrewarmUIElements()
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CPrewarmUIElements_003Ed__21 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private void Clear()
	{
		//IL_0051: Expected Obj, but got I
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_0097: Expected Obj, but got I4
		Dictionary<UIElementId, Component>.KeyCollection keys = spawnedUIElements.Keys;
		List<UIElementId> list = (List<UIElementId>)(object)new List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>((IEnumerable<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)keys);
		bool flag = (nint)list < 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v5 (System.Collections.Generic.List`1<GameScripts.UI.Common.UIElementId>)+18]");
		object obj = -1;
		if (!flag)
		{
			UIElementId id = default;
			object obj2;
			do
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
				DestroyUIElement(id);
				obj--;
				obj2 = !flag;
			}
			while (obj2 != null);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1816A5440");
	}

	public UIService()
	{
		Dictionary<UIElementId, Component> dictionary = new Dictionary<UIElementId, Component>();
		spawnedUIElements = dictionary;
		Dictionary<UIElementId, UniTaskCompletionSource<Component>> dictionary2 = new Dictionary<UIElementId, UniTaskCompletionSource<Component>>();
		spawningTasks = dictionary2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private UniTaskVoid _003CGetUIElement_003Eg__SpawnAndPublish_007C15_0<T>(UIElementId id, UniTaskCompletionSource<Component> source) where T : Component
	{
		//IL_001d: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003C_003CGetUIElement_003Eg__SpawnAndPublish_007C15_0_003Ed<T> stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}
}
