using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows.DebugMenu.Common;
using GameScripts.UI.Windows.DebugMenu.Report;
using GameScripts.UI.Windows.Pause;
using GameScripts.UI.Windows.Settings;
using UnityEngine;

namespace GameScripts.UI.Windows.Upgrades;

public class UpgradeBoardKeyHandler : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003COpenBoard_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public UpgradeBoardKeyHandler _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask<UpgradeBoard>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Expected I, but got Obj
			//IL_002a: Expected VT, but got I4
			//IL_003f: Expected I4, but got I8
			//IL_0048: Expected VT, but got I4
			//IL_0051: Expected VT, but got I4
			//IL_0118: Expected Obj, but got I
			//IL_07b9: Invalid comparison between VT and I4
			//IL_00be: Expected Obj, but got I
			//IL_0719: Expected Obj, but got VT
			//IL_0161: Expected Obj, but got I
			//IL_07da: Expected Obj, but got I4
			//IL_05c2: Expected Obj, but got I
			//IL_080c: Expected Obj, but got I
			//IL_0815: Invalid comparison between VT and I4
			//IL_0820: Expected I, but got Obj
			//IL_082f: Expected VT, but got I4
			//IL_083f: Expected I, but got VT
			//IL_0847: Expected I, but got VT
			//IL_048f: Expected Obj, but got I4
			//IL_04ac: Expected Obj, but got I
			//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ba: Expected Obj, but got Unknown
			//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d5: Expected Obj, but got Unknown
			//IL_09e8: Expected I4, but got I8
			//IL_0609: Expected Obj, but got I
			//IL_061f: Expected Obj, but got I
			//IL_0639: Expected Obj, but got I4
			//IL_0a40: Invalid comparison between VT and I4
			//IL_0972: Expected Obj, but got VT
			//IL_0982: Invalid comparison between VT and I
			//IL_01b8: Expected Obj, but got I
			//IL_01ff: Expected Obj, but got I
			//IL_0215: Expected Obj, but got I
			//IL_022f: Expected Obj, but got I4
			//IL_085d: Expected Obj, but got VT
			//IL_09a6: Expected Obj, but got VT
			//IL_06d1: Expected Obj, but got VT
			//IL_06e7: Expected Obj, but got I
			//IL_0940: Expected VT, but got I
			//IL_0684: Unknown result type (might be due to invalid IL or missing references)
			//IL_0689: Expected VT, but got Unknown
			//IL_0699: Invalid comparison between VT and I
			//IL_0584: Expected I, but got VT
			//IL_058d: Expected VT, but got I4
			//IL_059d: Expected I, but got VT
			//IL_05a5: Expected I, but got VT
			//IL_0898: Expected Obj, but got I4
			//IL_04e7: Expected Obj, but got I4
			//IL_04fd: Expected Obj, but got I
			//IL_0506: Unknown result type (might be due to invalid IL or missing references)
			//IL_050b: Expected Obj, but got Unknown
			//IL_0345: Invalid comparison between VT and I4
			//IL_039b: Expected Obj, but got I
			//IL_08ca: Expected I, but got Obj
			//IL_09fd: Expected Obj, but got I
			//IL_0a0d: Expected Obj, but got I
			//IL_03bf: Expected Obj, but got I
			//IL_03d5: Expected Obj, but got I
			//IL_03ef: Expected Obj, but got I4
			//IL_08d7: Expected Obj, but got VT
			//IL_0424: Expected Obj, but got I
			//IL_090c: Expected Obj, but got I4
			//IL_0538: Expected Obj, but got I4
			//IL_054e: Expected Obj, but got I
			//IL_0557: Unknown result type (might be due to invalid IL or missing references)
			//IL_055c: Expected Obj, but got Unknown
			UpgradeBoardKeyHandler upgradeBoardKeyHandler = _003C_003E4__this;
			UniTask<UpgradeBoard>.Awaiter awaiter;
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder;
			UniTask<UpgradeBoard>.Awaiter awaiter2;
			nint num2;
			nint num;
			if (_003C_003E1__state == 0)
			{
				awaiter = _003C_003Eu__1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Windows.Upgrades.UpgradeBoardKeyHandler+<OpenBoard>d__8)+30]");
				num = 0;
				_003C_003Eu__1 = (UniTask<UpgradeBoard>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)0;
				awaiter2 = (UniTask<UpgradeBoard>.Awaiter)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Windows.Upgrades.UpgradeBoardKeyHandler+<OpenBoard>d__8)+30]");
				num2 = 0;
				goto IL_07aa;
			}
			IUIService uiService = upgradeBoardKeyHandler.uiService;
			nint num3 = 0;
			nint num4 = (nint)uiService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ r10_v8 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00fe;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ r10_v8 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
			object obj = 0;
			int num5 = 0;
			while (true)
			{
				object obj2 = num5 + num5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ r8_v18+v353 @ rax_v99*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				num5++;
				int num6 = num5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ r10_v8 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
				if ((nint)num6 < (nint)0)
				{
					continue;
				}
				goto IL_00fe;
			}
			object obj3 = num5 + num5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ r8_v18+8+v522 @ rdx_v36*8]");
			nint num7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ r14_v7 (Il2CppMethodInfo)+50]");
			object obj4 = num7 + 0;
			object obj5 = obj4 + 19;
			object obj6 = obj5 << 4;
			object obj7 = obj6 + num4;
			goto IL_011d;
			IL_02a4:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj9 = default;
			object obj8 = obj9;
			goto IL_0930;
			IL_0473:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1081 @ rax_v62] (should have been resolved before IL gen)");
			return;
			IL_09ca:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v659 @ r8_v7] (should have been resolved before IL gen)");
			goto IL_071e;
			IL_0930:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v842 @ r8_v22+8]");
			CancellationToken cancellationToken = (CancellationToken)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v842 @ r8_v22] (should have been resolved before IL gen)");
			object obj10 = default;
			UniTask<UpgradeBoard>.Awaiter awaiter3 = default;
			if (obj10 == null)
			{
				_003C_003E1__state = 0;
				_003C_003Eu__1 = awaiter3;
				nint num8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v480 @ rsi_v10 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v480 @ rsi_v10 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
				}
				if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
				{
					Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003COpenBoard_003Ed__8>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003COpenBoard_003Ed__8, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				nint num9 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v946 @ rax_v54 (Il2CppMethodRgctx<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder::AwaitUnsafeOnCompleted>)+18]");
				object obj11 = 0;
				nint num10 = (nint)typeof(Cysharp.Threading.Tasks.AwaiterActions);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v976 @ rax_v57 (Il2CppClass<Cysharp.Threading.Tasks.AwaiterActions>)+98]");
				object obj12 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v710 @ rdi_v4+38]");
				object obj13 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v710 @ rdi_v4+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v994 @ rax_v60+40]");
				object obj14 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1008 @ rdx_v29+12D]");
				object obj15 = (nint)0 & (nint)1;
				bool flag = obj15 == null;
				object obj16 = !flag;
				if (obj16 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					object obj17 = default;
					obj14 = obj17;
				}
				object obj18 = awaiter;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1012 @ r9_v14+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0464;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1012 @ r9_v14+90]");
				object obj19 = 0;
				int num11 = 0;
				while (true)
				{
					object obj20 = num11 + num11;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1025 @ r8_v30+v1030 @ rax_v69*8]");
					if (0 == (nint)obj14)
					{
						break;
					}
					num11++;
					int num12 = num11;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1012 @ r9_v14+126]");
					if ((nint)num12 < (nint)0)
					{
						continue;
					}
					goto IL_0464;
				}
				object obj21 = num11 + num11;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1025 @ r8_v30+8+v1084 @ rcx_v55*8]");
				object obj22 = (nint)0 + (nint)2;
				object obj23 = obj22 + 19;
				object obj24 = obj23 << 4;
				object obj25 = obj24 + obj18;
				goto IL_0473;
			}
			UniTask<UpgradeBoard>.Awaiter awaiter4 = default;
			nint num13 = (nint)awaiter4;
			asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)0;
			awaiter2 = awaiter4;
			num2 = (nint)awaiter4;
			num = (nint)awaiter4;
			awaiter = awaiter3;
			goto IL_07aa;
			IL_071e:
			UIPopup uIPopup = default;
			if (!uIPopup.IsOpen__BackingField)
			{
				uIPopup.Show();
			}
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskVoidMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				Action continuation = default;
				PlayerLoopHelper.AddContinuation(PlayerLoopTiming.LastPostLateUpdate, continuation);
				_003C_003Et__builder = asyncUniTaskVoidMethodBuilder;
			}
			return;
			IL_00fe:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ r14_v7 (Il2CppMethodInfo)+50]");
			obj = 0;
			goto IL_011d;
			IL_011d:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v539 @ rax_v37+8] (should have been resolved before IL gen)");
			cancellationToken = this.cancellationToken;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
			nint num14 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v715 @ rcx_v36 (Il2CppMethodInfo)+38]");
			object obj26 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v715 @ rcx_v36 (Il2CppMethodInfo)+38]");
			bool flag2 = (nint)0 != 0;
			awaiter = awaiter3;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				awaiter = awaiter3;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rax_v42+18]");
			object obj27 = 0;
			bool flag3 = awaiter == (UniTask<UpgradeBoard>.Awaiter)(object)0;
			num13 = unchecked((nint)null);
			nint num15 = 0;
			asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)0;
			awaiter2 = awaiter4;
			num2 = (nint)awaiter4;
			num = (nint)awaiter4;
			if (flag3)
			{
				goto IL_07aa;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ rcx_v37+38]");
			object obj28 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ rcx_v37+38]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v747 @ rax_v44+28]");
			object obj29 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v760 @ rdx_v23+12D]");
			object obj30 = (nint)0 & (nint)1;
			bool flag4 = obj30 == null;
			object obj31 = !flag4;
			if (obj31 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				object obj32 = default;
				obj29 = obj32;
			}
			object obj33 = awaiter;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ r10_v10+126]");
			bool flag5 = (nint)0 >= (nint)0;
			num15 = 0;
			if (flag5)
			{
				goto IL_02a4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ r10_v10+90]");
			num15 = 0;
			int num16 = 0;
			while (true)
			{
				object obj34 = num16 + num16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ r9_v4 (Il2CppMethodInfo)+v780 @ rax_v91*8]");
				if (0 == (nint)obj29)
				{
					break;
				}
				num16++;
				int num17 = num16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ r10_v10+126]");
				if ((nint)num17 < (nint)0)
				{
					continue;
				}
				goto IL_02a4;
			}
			object obj35 = num16 + num16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ r9_v4 (Il2CppMethodInfo)+8+v835 @ rcx_v68*8]");
			object obj36 = (nint)0 + (nint)1;
			object obj37 = obj36 + 19;
			object obj38 = obj37 << 4;
			obj8 = obj38 + obj33;
			goto IL_0930;
			IL_07aa:
			nint num18 = 0;
			object obj49;
			if (awaiter != (UniTask<UpgradeBoard>.Awaiter)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rcx_v5 (Il2CppMethodInfo)+38]");
				object obj39 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rcx_v5 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rax_v19+40]");
				object obj40 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v450 @ rdx_v10+12D]");
				object obj41 = (nint)0 & (nint)1;
				bool flag6 = obj41 == null;
				object obj42 = !flag6;
				if (obj42 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					object obj43 = default;
					obj40 = obj43;
				}
				object obj44 = awaiter;
				AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder2 = asyncUniTaskVoidMethodBuilder;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ r10_v4+126]");
				if (asyncUniTaskVoidMethodBuilder2 >= (object)0)
				{
					goto IL_06ad;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ r10_v4+90]");
				num15 = 0;
				AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder3 = asyncUniTaskVoidMethodBuilder;
				while (true)
				{
					object obj45 = asyncUniTaskVoidMethodBuilder3 + asyncUniTaskVoidMethodBuilder3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ r9_v4 (Il2CppMethodInfo)+v543 @ rax_v28*8]");
					if (0 == (nint)obj40)
					{
						break;
					}
					asyncUniTaskVoidMethodBuilder3 = (AsyncUniTaskVoidMethodBuilder)(asyncUniTaskVoidMethodBuilder3 + 1);
					AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder4 = asyncUniTaskVoidMethodBuilder3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ r10_v4+126]");
					if (asyncUniTaskVoidMethodBuilder4 < (object)0)
					{
						continue;
					}
					goto IL_06ad;
				}
				object obj46 = asyncUniTaskVoidMethodBuilder3 + asyncUniTaskVoidMethodBuilder3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v313 @ r9_v4 (Il2CppMethodInfo)+8+v654 @ rcx_v24*8]");
				object obj47 = (nint)0 + (nint)19;
				object obj48 = obj47 << 4;
				obj49 = obj48 + obj44;
				goto IL_09ca;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm2,8\"");
			uIPopup = (UIPopup)awaiter;
			goto IL_071e;
			IL_0464:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0473;
			IL_06ad:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj50 = default;
			obj49 = obj50;
			goto IL_09ca;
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

	private IInputService inputService;

	private IUIService uiService;

	private GameStateMachine gameStateMachine;

	private void Construct(IInputService inputService, IUIService uiService, GameStateMachine gameStateMachine)
	{
		this.inputService = inputService;
		this.uiService = uiService;
		this.gameStateMachine = gameStateMachine;
	}

	private void Update()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj != null)
		{
			ToggleBoard();
		}
	}

	private void ToggleBoard()
	{
		//IL_000d: Expected I, but got Obj
		//IL_00a5: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected VT, but got I4
		//IL_0356: Expected Obj, but got VT
		//IL_0161: Expected Obj, but got VT
		//IL_017e: Expected Obj, but got I
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected Obj, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected VT, but got Unknown
		//IL_0077: Invalid comparison between VT and I
		//IL_0214: Expected I, but got Obj
		//IL_021c: Expected I, but got Obj
		//IL_022c: Expected Obj, but got I
		//IL_0268: Expected Obj, but got I
		IUIService iUIService = uiService;
		nint num = (nint)iUIService;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
		object obj = 0;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)0;
		while (true)
		{
			object obj2 = asyncUniTaskVoidMethodBuilder + asyncUniTaskVoidMethodBuilder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v205 @ r8_v2+v152 @ rax_v39*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)(asyncUniTaskVoidMethodBuilder + 1);
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder2 = asyncUniTaskVoidMethodBuilder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if (asyncUniTaskVoidMethodBuilder2 < (object)0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj3 = asyncUniTaskVoidMethodBuilder + asyncUniTaskVoidMethodBuilder;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v205 @ r8_v2+8+v207 @ rdx_v25*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rsi_v2 (Il2CppMethodInfo)+50]");
		object obj4 = num3 + 0;
		object obj5 = obj4 + 19;
		object obj6 = obj5 << 4;
		object obj7 = obj6 + num;
		goto IL_00aa;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rsi_v2 (Il2CppMethodInfo)+50]");
		obj = 0;
		goto IL_00aa;
		IL_00aa:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v224 @ rax_v5+8] (should have been resolved before IL gen)");
		UnityEngine.Object obj8 = default;
		if ((bool)obj8)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v321 @ rax_v6 (UnityEngine.Object)+59]");
			if ((nint)0 != 0)
			{
				UpgradeBoardGuide guide = ((UpgradeBoard)obj8).Guide;
				if (!guide.IsShown__BackingField)
				{
					((UIPopup)obj8).Hide();
					return;
				}
				UpgradeBoardGuide guide2 = ((UpgradeBoard)obj8).Guide;
				guide2.Refuse();
				return;
			}
		}
		GameStateMachine gameStateMachine = this.gameStateMachine;
		IState state = gameStateMachine.CurrentState__BackingField;
		if (gameStateMachine.CurrentState__BackingField == null)
		{
			return;
		}
		nint num4 = (nint)typeof(LevelLoopState);
		nint num5 = (nint)state;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v376 @ rdx_v7 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
		object obj9 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v377 @ r8_v4 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
		nint num6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v376 @ rdx_v7 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
		if (num6 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v377 @ r8_v4 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
			object obj10 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v402 @ rax_v11+FFFFFFF8+v378 @ rax_v10*8]");
			if (0 == (nint)typeof(LevelLoopState) && !IsOpen<PausePopup>(UIElementId.PausePopup) && !IsOpen<SettingsPopup>(UIElementId.SettingsPopup) && !IsOpen<ConfirmPopup>(UIElementId.ConfirmPopup) && !IsOpen<DebugMenuPopup>(UIElementId.DebugMenu) && !IsOpen<CrashReportPopup>(UIElementId.CrashReportPopup))
			{
				CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
				AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder3 = default;
				_003COpenBoard_003Ed__8 stateMachine = default;
				asyncUniTaskVoidMethodBuilder3.Start(ref stateMachine);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			}
		}
	}

	private bool IsAnotherMenuOpen()
	{
		if (!IsOpen<PausePopup>(UIElementId.PausePopup) && !IsOpen<SettingsPopup>(UIElementId.SettingsPopup) && !IsOpen<ConfirmPopup>(UIElementId.ConfirmPopup) && !IsOpen<DebugMenuPopup>(UIElementId.DebugMenu))
		{
			return IsOpen<CrashReportPopup>(UIElementId.CrashReportPopup);
		}
		return true;
	}

	private bool IsOpen<T>(UIElementId id) where T : UIPopup
	{
		//IL_01cc: Expected I4, but got Obj
		//IL_005e: Expected I, but got Obj
		//IL_0074: Expected Obj, but got I
		//IL_00fe: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I
		//IL_00b5: Expected Obj, but got I4
		//IL_0166: Expected Obj, but got I
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected Obj, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ r8 (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		IUIService iUIService = uiService;
		object obj;
		if (uiService != null)
		{
			nint num = (nint)iUIService;
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00e4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
			object obj2 = 0;
			object obj3 = 0;
			while (true)
			{
				object obj4 = obj3 + obj3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ r9_v2+v128 @ rax_v16*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				obj3++;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
				{
					continue;
				}
				goto IL_00e4;
			}
			object obj5 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ r9_v2+8+v182 @ rdx_v8*8]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rbx_v3 (Il2CppMethodInfo)+50]");
			object obj6 = num3 + 0;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_0103;
		}
		goto IL_01be;
		IL_00e4:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rbx_v3 (Il2CppMethodInfo)+50]");
		obj = 0;
		goto IL_0103;
		IL_0103:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v200 @ rax_v6+8] (should have been resolved before IL gen)");
		UnityEngine.Object obj10 = default;
		bool flag = obj10;
		if (!flag)
		{
			return flag;
		}
		if ((object)obj10 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ rax_v7 (UnityEngine.Object)+59]");
			return false;
		}
		goto IL_01be;
		IL_01be:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private UniTaskVoid OpenBoard(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003COpenBoard_003Ed__8 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}
}
