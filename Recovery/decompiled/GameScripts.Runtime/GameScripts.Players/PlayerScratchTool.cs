using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Tickets;
using GameScripts.Tools;
using GameScripts.Upgrades;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace GameScripts.Players;

public class PlayerScratchTool : MonoBehaviour, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public PlayerScratchTool _003C_003E4__this;

		public AssetReferenceGameObject oldPrefab;

		internal void _003CSwapInSight_003Eb__0(ScratchTool releasedTool)
		{
			_003C_003E4__this.ReleaseTool(releasedTool, oldPrefab);
		}

		internal void _003CSwapInSight_003Eb__1(ScratchTool releasedTool)
		{
			_003C_003E4__this.ReleaseTool(releasedTool, oldPrefab);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CLoadTool_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public PlayerScratchTool _003C_003E4__this;

		public AssetReferenceGameObject prefab;

		public CancellationToken cancellationToken;

		public bool isSwappedInSight;

		private UniTask<ScratchTool>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_01b3: Expected I, but got Obj
			//IL_002b: Expected VT, but got I
			//IL_0036: Expected VT, but got I4
			//IL_004b: Expected I4, but got I8
			//IL_0054: Expected VT, but got I4
			//IL_005d: Expected VT, but got I4
			//IL_006d: Expected VT, but got I
			//IL_0245: Expected Obj, but got I
			//IL_09aa: Invalid comparison between VT and I4
			//IL_0266: Expected VT, but got Obj
			//IL_0276: Expected VT, but got I
			//IL_01eb: Expected Obj, but got I
			//IL_01f4: Expected VT, but got I4
			//IL_0632: Expected Obj, but got VT
			//IL_0291: Expected Obj, but got I
			//IL_0979: Expected Obj, but got VT
			//IL_0082: Expected Obj, but got I
			//IL_02d8: Expected Obj, but got I
			//IL_02e1: Invalid comparison between VT and I4
			//IL_02fa: Expected VT, but got I4
			//IL_02ff: Expected I, but got Obj
			//IL_0308: Expected VT, but got I4
			//IL_0592: Expected Obj, but got VT
			//IL_05af: Expected Obj, but got I
			//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bd: Expected Obj, but got Unknown
			//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d8: Expected Obj, but got Unknown
			//IL_0642: Expected VT, but got Ref
			//IL_064b: Expected Ref, but got VT
			//IL_00c9: Expected Obj, but got I
			//IL_00df: Expected Obj, but got I
			//IL_00f9: Expected Obj, but got I4
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Expected VT, but got Unknown
			//IL_0217: Invalid comparison between VT and I
			//IL_090f: Expected Obj, but got VT
			//IL_091f: Invalid comparison between VT and I
			//IL_0336: Expected Obj, but got I
			//IL_0393: Expected Obj, but got I
			//IL_03ad: Expected Obj, but got I4
			//IL_012e: Expected VT, but got I
			//IL_03ee: Expected Obj, but got VT
			//IL_0407: Expected VT, but got I4
			//IL_0690: Expected Obj, but got VT
			//IL_0943: Expected Obj, but got VT
			//IL_0a56: Expected I4, but got I8
			//IL_0a61: Expected Obj, but got Ref
			//IL_05ea: Expected Obj, but got VT
			//IL_0600: Expected Obj, but got I
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Expected VT, but got Unknown
			//IL_0159: Invalid comparison between VT and I
			//IL_04af: Invalid comparison between VT and I4
			//IL_0505: Expected Obj, but got I
			//IL_088a: Expected VT, but got I4
			//IL_09cc: Expected I, but got Obj
			//IL_0a0f: Expected Obj, but got I
			//IL_0a1f: Expected Obj, but got I
			//IL_0529: Expected Obj, but got I
			//IL_053f: Expected Obj, but got I
			//IL_0559: Expected Obj, but got I4
			//IL_0813: Expected Obj, but got VT
			PlayerScratchTool playerScratchTool = _003C_003E4__this;
			UniTask<ScratchTool>.Awaiter awaiter;
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder;
			UniTask<ScratchTool>.Awaiter awaiter3;
			UniTask<ScratchTool>.Awaiter awaiter4;
			UniTask<ScratchTool>.Awaiter awaiter2;
			if (_003C_003E1__state == 0)
			{
				awaiter = _003C_003Eu__1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Players.PlayerScratchTool+<LoadTool>d__33)+40]");
				awaiter2 = (UniTask<ScratchTool>.Awaiter)0;
				_003C_003Eu__1 = (UniTask<ScratchTool>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)0;
				awaiter3 = (UniTask<ScratchTool>.Awaiter)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Players.PlayerScratchTool+<LoadTool>d__33)+40]");
				awaiter4 = (UniTask<ScratchTool>.Awaiter)0;
				goto IL_099b;
			}
			playerScratchTool.loadingToolPrefab = prefab;
			IAssetsProvider assetsProvider = playerScratchTool.assetsProvider;
			nint num = 0;
			nint num2 = (nint)assetsProvider;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v327 @ r10_v18 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_022b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v327 @ r10_v18 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+90]");
			object obj = 0;
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder2 = (AsyncUniTaskVoidMethodBuilder)0;
			while (true)
			{
				object obj2 = asyncUniTaskVoidMethodBuilder2 + asyncUniTaskVoidMethodBuilder2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v590 @ r8_v37+v519 @ rax_v133*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				asyncUniTaskVoidMethodBuilder2 = (AsyncUniTaskVoidMethodBuilder)(asyncUniTaskVoidMethodBuilder2 + 1);
				AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder3 = asyncUniTaskVoidMethodBuilder2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v327 @ r10_v18 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
				if (asyncUniTaskVoidMethodBuilder3 < (object)0)
				{
					continue;
				}
				goto IL_022b;
			}
			object obj3 = asyncUniTaskVoidMethodBuilder2 + asyncUniTaskVoidMethodBuilder2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v590 @ r8_v37+8+v592 @ rdx_v66*8]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v325 @ r14_v20 (Il2CppMethodInfo)+50]");
			object obj4 = num3 + 0;
			object obj5 = obj4 + 19;
			object obj6 = obj5 << 4;
			object obj7 = obj6 + num2;
			goto IL_024a;
			IL_016d:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj9 = default;
			object obj8 = obj9;
			goto IL_09d1;
			IL_09d1:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v699 @ r8_v16] (should have been resolved before IL gen)");
			Component component2 = default;
			Component component = component2;
			goto IL_0637;
			IL_024a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v609 @ rax_v91+8] (should have been resolved before IL gen)");
			object obj10 = default;
			awaiter2 = (UniTask<ScratchTool>.Awaiter)obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v689 @ rax_v92+10]");
			awaiter3 = (UniTask<ScratchTool>.Awaiter)0;
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v801 @ rcx_v72 (Il2CppMethodInfo)+38]");
			object obj11 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v801 @ rcx_v72 (Il2CppMethodInfo)+38]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v159 @ rax_v95+18]");
			object obj12 = 0;
			UniTask<ScratchTool>.Awaiter awaiter5 = default;
			bool flag = awaiter5 == (UniTask<ScratchTool>.Awaiter)(object)0;
			AssetReferenceGameObject assetReferenceGameObject = prefab;
			UniTask<ScratchTool>.Awaiter awaiter6 = (UniTask<ScratchTool>.Awaiter)5;
			nint num5 = unchecked((nint)null);
			asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)0;
			awaiter4 = awaiter3;
			awaiter = awaiter5;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rcx_v73+38]");
				object obj13 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rcx_v73+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v947 @ rax_v97+28]");
				nint num6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v971 @ rax_v99 (Il2CppMethodInfo)+12D]");
				object obj14 = (nint)0 & (nint)1;
				bool flag2 = obj14 == null;
				object obj15 = !flag2;
				if (obj15 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj16 = default;
				bool flag3 = obj16 != null;
				assetReferenceGameObject = (AssetReferenceGameObject)awaiter5;
				awaiter6 = awaiter3;
				num5 = num6;
				asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)0;
				awaiter4 = awaiter3;
				awaiter = awaiter5;
				if (!flag3)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter5;
					nint num7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1137 @ rbx_v27 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1137 @ rbx_v27 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
					}
					if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CLoadTool_003Ed__33>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CLoadTool_003Ed__33, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1305 @ rcx_v80 (Il2CppMethodRgctx<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder::AwaitUnsafeOnCompleted>)+18]");
					object obj17 = 0;
					nint num9 = (nint)typeof(Cysharp.Threading.Tasks.AwaiterActions);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1456 @ rax_v108 (Il2CppClass<Cysharp.Threading.Tasks.AwaiterActions>)+98]");
					object obj18 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1114 @ rbx_v28+38]");
					object obj19 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1114 @ rbx_v28+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1545 @ rax_v111+40]");
					object obj20 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1583 @ rax_v113+12D]");
					object obj21 = (nint)0 & (nint)1;
					bool flag4 = obj21 == null;
					object obj22 = !flag4;
					if (obj22 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014D90");
					return;
				}
			}
			goto IL_099b;
			IL_099b:
			nint num10 = 0;
			if (awaiter != (UniTask<ScratchTool>.Awaiter)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v161 @ rcx_v4 (Il2CppMethodInfo)+38]");
				object obj23 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v161 @ rcx_v4 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ rax_v52+40]");
				object obj24 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v470 @ rdx_v36+12D]");
				object obj25 = (nint)0 & (nint)1;
				bool flag5 = obj25 == null;
				object obj26 = !flag5;
				if (obj26 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					object obj27 = default;
					obj24 = obj27;
				}
				object obj28 = awaiter;
				AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder4 = asyncUniTaskVoidMethodBuilder;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v278 @ r10_v4+126]");
				if (asyncUniTaskVoidMethodBuilder4 >= (object)0)
				{
					goto IL_016d;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v278 @ r10_v4+90]");
				awaiter6 = (UniTask<ScratchTool>.Awaiter)0;
				AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder5 = asyncUniTaskVoidMethodBuilder;
				while (true)
				{
					object obj29 = asyncUniTaskVoidMethodBuilder5 + asyncUniTaskVoidMethodBuilder5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ r9_v10 (Cysharp.Threading.Tasks.UniTask`1<GameScripts.Tools.ScratchTool>+Awaiter<GameScripts.Tools.ScratchTool>)+v551 @ rax_v61*8]");
					if (0 == (nint)obj24)
					{
						break;
					}
					asyncUniTaskVoidMethodBuilder5 = (AsyncUniTaskVoidMethodBuilder)(asyncUniTaskVoidMethodBuilder5 + 1);
					AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder6 = asyncUniTaskVoidMethodBuilder5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v278 @ r10_v4+126]");
					if (asyncUniTaskVoidMethodBuilder6 < (object)0)
					{
						continue;
					}
					goto IL_016d;
				}
				object obj30 = asyncUniTaskVoidMethodBuilder5 + asyncUniTaskVoidMethodBuilder5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ r9_v10 (Cysharp.Threading.Tasks.UniTask`1<GameScripts.Tools.ScratchTool>+Awaiter<GameScripts.Tools.ScratchTool>)+8+v694 @ rcx_v50*8]");
				object obj31 = (nint)0 + (nint)19;
				object obj32 = obj31 << 4;
				obj8 = obj32 + obj28;
				goto IL_09d1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm6,8\"");
			component = (Component)awaiter;
			goto IL_0637;
			IL_0637:
			CancellationToken cancellationToken = (CancellationToken)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			if (!((CancellationToken*)cancellationToken)->IsCancellationRequested && playerScratchTool.loadingToolPrefab == prefab)
			{
				playerScratchTool.loadingToolPrefab = (AssetReferenceGameObject)asyncUniTaskVoidMethodBuilder;
				Transform transform = component.transform;
				transform.SetParent(playerScratchTool.toolHolder, worldPositionStays: false);
				if (isSwappedInSight)
				{
					AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder7 = default;
					_003CSwapInSightOnceViewIsClear_003Ed__34 stateMachine = default;
					asyncUniTaskVoidMethodBuilder7.Start(ref stateMachine);
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					IAssetsProvider assetsProvider2 = null;
					AssetReferenceGameObject assetReferenceGameObject2 = null;
					awaiter2 = (UniTask<ScratchTool>.Awaiter)0;
				}
				else
				{
					PlayerScratchToolSwap swap = playerScratchTool.Swap;
					swap.CutShort();
					playerScratchTool.DropWaitingTool();
					bool flag6 = playerScratchTool.tool != null;
					bool flag7 = !flag6;
					UnityEngine.Object obj33 = playerScratchTool.surfaceWaitingForTool;
					AssetReferenceGameObject assetReferenceGameObject2 = null;
					if (!flag7)
					{
						bool isScratching = playerScratchTool.tool.IsScratching;
						bool flag8 = !isScratching;
						obj33 = playerScratchTool.surfaceWaitingForTool;
						if (!flag8)
						{
							ScratchTool tool = playerScratchTool.tool;
							obj33 = tool.surface;
						}
						GameObject gameObject = playerScratchTool.tool.gameObject;
						gameObject.SetActive(value: false);
						playerScratchTool.ReleaseTool(playerScratchTool.tool, playerScratchTool.toolPrefab);
						assetReferenceGameObject2 = null;
					}
					playerScratchTool.tool = (ScratchTool)component;
					playerScratchTool.toolPrefab = prefab;
					playerScratchTool.surfaceWaitingForTool = (ScratchSurface)asyncUniTaskVoidMethodBuilder;
					bool flag9 = obj33 != null;
					bool flag10 = !flag9;
					IAssetsProvider assetsProvider2 = null;
					if (!flag10)
					{
						playerScratchTool.StartToolOn((ScratchSurface)obj33);
						assetsProvider2 = null;
					}
				}
			}
			else
			{
				GameObject gameObject2 = component.gameObject;
				UnityEngine.Object.Destroy(gameObject2);
				IAssetsProvider assetsProvider2 = playerScratchTool.assetsProvider;
				AssetReferenceGameObject assetReferenceGameObject2 = prefab;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			}
			_003C_003E1__state = -2;
			object obj34 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
			return;
			IL_022b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v325 @ r14_v20 (Il2CppMethodInfo)+50]");
			obj = 0;
			goto IL_024a;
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
	private struct _003CSwapInSightOnceViewIsClear_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public PlayerScratchTool _003C_003E4__this;

		public ScratchTool boughtTool;

		public AssetReferenceGameObject prefab;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0037: Expected VT, but got I4
			//IL_0399: Invalid comparison between VT and I4
			//IL_03a7: Expected I, but got VT
			//IL_03fa: Invalid comparison between VT and I4
			//IL_041c: Expected VT, but got Obj
			//IL_014b: Expected I, but got Obj
			//IL_015f: Expected I4, but got I8
			//IL_016a: Expected Obj, but got Ref
			//IL_046c: Expected I, but got Obj
			//IL_0080: Expected Obj, but got I
			//IL_0233: Expected VT, but got Obj
			//IL_0336: Expected Obj, but got I
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0344: Expected Obj, but got Unknown
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Expected Obj, but got Unknown
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Expected Obj, but got Unknown
			//IL_02ce: Invalid comparison between VT and I4
			//IL_0445: Expected I, but got Obj
			//IL_0481: Expected Obj, but got I
			PlayerScratchTool playerScratchTool = _003C_003E4__this;
			UniTask.Awaiter awaiter;
			ScratchTool scratchTool;
			CancellationToken cancellationToken = default;
			if (_003C_003E1__state == 0)
			{
				awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				scratchTool = null;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
			}
			else
			{
				_003C_003E4__this.DropWaitingTool();
				playerScratchTool.waitingTool = boughtTool;
				playerScratchTool.waitingToolPrefab = prefab;
				Func<bool> predicate = () =>
				{
					//IL_0022: Expected I4, but got Obj
					if (_003C_003E4__this.cameraService == null)
					{
						NullReferenceException ex = new NullReferenceException();
						return (byte)(int)ex != 0;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					bool result = default;
					return result;
				};
				bool cancelImmediately = default;
				UniTask uniTask = UniTask.WaitWhile(predicate, PlayerLoopTiming.Update, this.cancellationToken, cancelImmediately);
				UniTask.Awaiter awaiter3 = default;
				bool flag = awaiter3 == (UniTask.Awaiter)(object)0;
				cancellationToken = this.cancellationToken;
				scratchTool = null;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)uniTask.source;
				awaiter = awaiter3;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r12d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj = default;
					bool flag2 = obj != null;
					CancellationToken cancellationToken2 = default;
					cancellationToken = cancellationToken2;
					scratchTool = null;
					awaiter2 = (UniTask.Awaiter)uniTask.source;
					awaiter = awaiter3;
					if (!flag2)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter3;
						nint num = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v384 @ rbx_v7 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v384 @ rbx_v7 (Il2CppMethodInfo)+38]");
							if ((nint)0 == 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
							}
						}
						if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CSwapInSightOnceViewIsClear_003Ed__34>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CSwapInSightOnceViewIsClear_003Ed__34, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						nint num2 = (nint)typeof(Cysharp.Threading.Tasks.AwaiterActions);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v676 @ r9_v12 (Il2CppClass<Cysharp.Threading.Tasks.AwaiterActions>)+98]");
						object obj2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014D90");
						return;
					}
				}
			}
			bool flag3 = awaiter == (UniTask.Awaiter)(object)0;
			nint num3 = (nint)cancellationToken;
			object obj9;
			if (!flag3)
			{
				UniTask task = awaiter.task;
				ScratchTool scratchTool2 = scratchTool;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r10_v2 (Cysharp.Threading.Tasks.UniTask)+126]");
				if ((nint)scratchTool2 >= 0)
				{
					goto IL_00bf;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r10_v2 (Cysharp.Threading.Tasks.UniTask)+90]");
				object obj3 = 0;
				ScratchTool scratchTool3 = scratchTool;
				while (true)
				{
					object obj4 = (object)scratchTool3 + (object)scratchTool3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v338 @ r8_v11+v341 @ rax_v21*8]");
					if (0 == (nint)typeof(IUniTaskSource))
					{
						break;
					}
					scratchTool3 = (ScratchTool)(scratchTool3 + 1);
					ScratchTool scratchTool4 = scratchTool3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r10_v2 (Cysharp.Threading.Tasks.UniTask)+126]");
					if ((nint)scratchTool4 < 0)
					{
						continue;
					}
					goto IL_00bf;
				}
				object obj5 = (object)scratchTool3 + (object)scratchTool3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v338 @ r8_v11+8+v441 @ rcx_v19*8]");
				object obj6 = (nint)0 + (nint)2;
				object obj7 = obj6 + 19;
				object obj8 = obj7 << 4;
				obj9 = obj8 + task;
				goto IL_044a;
			}
			goto IL_00db;
			IL_044a:
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm6,8\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v448 @ r8_v6] (should have been resolved before IL gen)");
			num3 = (nint)typeof(IUniTaskSource);
			goto IL_00db;
			IL_00bf:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj10 = default;
			obj9 = obj10;
			goto IL_044a;
			IL_00db:
			bool flag4 = playerScratchTool.waitingTool == boughtTool;
			ScratchTool scratchTool5 = null;
			if (flag4)
			{
				playerScratchTool.waitingTool = scratchTool;
				playerScratchTool.waitingToolPrefab = (AssetReferenceGameObject)(object)scratchTool;
				scratchTool5 = boughtTool;
				_003C_003E4__this.SwapInSight(prefab, boughtTool);
				num3 = unchecked((nint)null);
			}
			_003C_003E1__state = -2;
			object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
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

	private Transform toolHolder;

	private IAssetsProvider assetsProvider;

	private IUpgradesService upgradesService;

	private ICameraService cameraService;

	private ScratchToolsConfig config;

	private UpgradesConfig upgradesConfig;

	private PlayerScratchToolSwap swap;

	private AssetReferenceGameObject toolPrefab;

	private AssetReferenceGameObject loadingToolPrefab;

	private ScratchTool tool;

	private ScratchTool waitingTool;

	private AssetReferenceGameObject waitingToolPrefab;

	private ScratchSurface surfaceWaitingForTool;

	private AssetReferenceGameObject scriptedToolPrefab;

	private Transform aim;

	private float aimBrushRadius;

	public bool IsToolScripted
	{
		get
		{
			bool flag = (nint)scriptedToolPrefab < 0;
			bool flag2 = scriptedToolPrefab == null;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
	}

	private PlayerScratchToolSwap Swap
	{
		get
		{
			if ((bool)swap)
			{
				return swap;
			}
			return swap = GetComponent<PlayerScratchToolSwap>();
		}
	}

	private void Construct(IAssetsProvider assetsProvider, IUpgradesService upgradesService, ICameraService cameraService, IConfigsProvider configsProvider)
	{
		this.assetsProvider = assetsProvider;
		this.upgradesService = upgradesService;
		this.cameraService = cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		ScratchToolsConfig scratchToolsConfig = default;
		config = scratchToolsConfig;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		UpgradesConfig upgradesConfig = default;
		this.upgradesConfig = upgradesConfig;
	}

	private void Start()
	{
		Action<UpgradeRank> action = TakeToolAfterPurchase;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		TakeToolToHold();
	}

	private void OnDestroy()
	{
		if (upgradesService != null)
		{
			Action<UpgradeRank> action = TakeToolAfterPurchase;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
		if (toolPrefab != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
		if (waitingToolPrefab != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	public void StartScratching(ScratchSurface surface)
	{
		aim = null;
		RaiseToolOver(surface);
	}

	public void StartScratchingAtAim(ScratchSurface surface, Transform aim, float brushRadius)
	{
		this.aim = aim;
		aimBrushRadius = brushRadius;
		RaiseToolOver(surface);
	}

	public void StartScriptedTool(AssetReferenceGameObject toolPrefab)
	{
		scriptedToolPrefab = toolPrefab;
		TakeToolToHold();
	}

	public void StopScriptedTool()
	{
		if ((nint)scriptedToolPrefab > 0)
		{
			scriptedToolPrefab = null;
			TakeToolToHold();
		}
	}

	public void StopScratching()
	{
		surfaceWaitingForTool = null;
		if (tool != null)
		{
			tool.StopScratching();
		}
	}

	private void RaiseToolOver(ScratchSurface surface)
	{
		PlayerScratchToolSwap playerScratchToolSwap = Swap;
		playerScratchToolSwap.CutShort();
		if (!(tool == null))
		{
			StartToolOn(surface);
		}
		else
		{
			surfaceWaitingForTool = surface;
		}
	}

	private void StartToolOn(ScratchSurface surface)
	{
		if (!(aim != null))
		{
			tool.StartScratching(surface);
		}
		else
		{
			tool.StartScratchingAtAim(surface, aim, aimBrushRadius);
		}
	}

	private void TakeToolAfterPurchase(UpgradeRank rank)
	{
		TakeToolToHold(isBought: true);
	}

	private void TakeToolToHold(bool isBought = false)
	{
		//IL_0043: Expected Obj, but got I4
		//IL_007d: Expected Obj, but got I
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		AssetReferenceGameObject assetReferenceGameObject = scriptedToolPrefab;
		ScratchToolsConfig scratchToolsConfig4;
		if (scriptedToolPrefab == null)
		{
			ScratchToolsConfig scratchToolsConfig = config;
			List<ScratchToolsConfig.BoughtToolConfig> list = scratchToolsConfig.BoughtTools__BackingField;
			bool flag = (nint)scratchToolsConfig.BoughtTools__BackingField < 0;
			object obj = list._size - 1;
			if (flag)
			{
				goto IL_00d1;
			}
			ScratchToolsConfig scratchToolsConfig3 = default;
			object obj3 = default;
			while (true)
			{
				ScratchToolsConfig scratchToolsConfig2 = config;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj2 = (nint)((UnityEngine.Object)scratchToolsConfig3).m_CachedPtr >> 32;
				bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2);
				scratchToolsConfig4 = scratchToolsConfig3;
				if (flag2)
				{
					break;
				}
				obj--;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
				{
					continue;
				}
				goto IL_00d1;
			}
			goto IL_00e0;
		}
		goto IL_0211;
		IL_00d1:
		scratchToolsConfig4 = config;
		goto IL_00e0;
		IL_00e0:
		assetReferenceGameObject = scratchToolsConfig4.HerCoin__BackingField;
		goto IL_0211;
		IL_0211:
		AssetReferenceGameObject assetReferenceGameObject2 = loadingToolPrefab;
		if (loadingToolPrefab == null)
		{
			assetReferenceGameObject2 = waitingToolPrefab;
			if (waitingToolPrefab == null)
			{
				assetReferenceGameObject2 = toolPrefab;
			}
		}
		if (assetReferenceGameObject != assetReferenceGameObject2)
		{
			if (!isBought || tool != null)
			{
			}
			CancellationToken cancellationToken = destroyCancellationToken;
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
			_003CLoadTool_003Ed__33 stateMachine = default;
			asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}
	}

	private AssetReferenceGameObject FindBestToolPrefab()
	{
		//IL_005b: Expected Obj, but got I4
		//IL_011a: Expected Obj, but got I
		//IL_01a6: Expected Obj, but got I
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		ScratchToolsConfig scratchToolsConfig = config;
		if ((object)config != null)
		{
			List<ScratchToolsConfig.BoughtToolConfig> list = scratchToolsConfig.BoughtTools__BackingField;
			bool flag = (nint)scratchToolsConfig.BoughtTools__BackingField < 0;
			if (scratchToolsConfig.BoughtTools__BackingField != null)
			{
				object obj = list._size - 1;
				if (flag)
				{
					goto IL_0166;
				}
				object obj2 = default;
				object obj4 = default;
				while (true)
				{
					ScratchToolsConfig scratchToolsConfig2 = config;
					if ((object)config == null || scratchToolsConfig2.BoughtTools__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj2 == null || upgradesService == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rax_v10+10]");
					object obj3 = (nint)0 >> 32;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
					{
						obj--;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
						{
							continue;
						}
						goto IL_0166;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rax_v10+18]");
					return (AssetReferenceGameObject)0;
				}
			}
		}
		goto IL_01a6;
		IL_01a6:
		return (AssetReferenceGameObject)(object)new NullReferenceException();
		IL_0166:
		ScratchToolsConfig scratchToolsConfig3 = config;
		if ((object)config != null)
		{
			return scratchToolsConfig3.HerCoin__BackingField;
		}
		goto IL_01a6;
	}

	private UniTaskVoid LoadTool(AssetReferenceGameObject prefab, bool isSwappedInSight, CancellationToken cancellationToken)
	{
		//IL_0045: Expected VT, but got I4
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CLoadTool_003Ed__33 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private UniTaskVoid SwapInSightOnceViewIsClear(AssetReferenceGameObject prefab, ScratchTool boughtTool, CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CSwapInSightOnceViewIsClear_003Ed__34 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private void SwapInSight(AssetReferenceGameObject prefab, ScratchTool boughtTool)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0178: Expected I, but got Obj
		//IL_0188: Expected Obj, but got I
		//IL_0117: Expected Obj, but got I
		//IL_01e6: Expected I, but got Obj
		//IL_01f6: Expected Obj, but got I
		//IL_023c: Expected F4, but got Obj
		//IL_026a: Expected I, but got Obj
		//IL_027a: Expected Obj, but got I
		//IL_03c1: Expected I, but got Obj
		//IL_03c7: Expected Obj, but got I
		//IL_033b: Expected I, but got Obj
		//IL_0341: Expected Obj, but got I
		_003C_003Ec__DisplayClass35_0 CS_0024_003C_003E8__locals13 = new _003C_003Ec__DisplayClass35_0();
		bool flag = CS_0024_003C_003E8__locals13 == null;
		ScratchTool scratchTool = boughtTool;
		object obj = null;
		_003C_003Ec__DisplayClass35_0 obj2 = CS_0024_003C_003E8__locals13;
		UnityEngine.Object obj3;
		string pocketLine;
		if (!flag)
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this = this;
			obj = toolPrefab;
			obj2 = (_003C_003Ec__DisplayClass35_0)(CS_0024_003C_003E8__locals13 + 24);
			ScratchTool scratchTool2 = tool;
			CS_0024_003C_003E8__locals13.oldPrefab = toolPrefab;
			bool flag2 = (object)tool == null;
			scratchTool = boughtTool;
			if (!flag2)
			{
				obj3 = ((!tool.IsScratching) ? null : scratchTool2.surface);
				tool = boughtTool;
				toolPrefab = prefab;
				bool flag3 = (object)config == null;
				scratchTool = boughtTool;
				obj = prefab;
				obj2 = (_003C_003Ec__DisplayClass35_0)(object)config;
				if (!flag3)
				{
					LocalizedString localizedString = config.FindPocketLine(CS_0024_003C_003E8__locals13.oldPrefab);
					bool flag4 = localizedString == null;
					ScratchTool scratchTool3 = null;
					object[] array = (object[])(object)CS_0024_003C_003E8__locals13.oldPrefab;
					if (!flag4)
					{
						nint num = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ rcx_v44 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
						object obj4 = 0;
						array = (object[])obj4;
						string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(localizedString, (object[])obj4);
						bool flag5 = localizedStringOrEmpty != null;
						scratchTool3 = null;
						pocketLine = localizedStringOrEmpty;
						scratchTool = null;
						obj = obj4;
						if (flag5)
						{
							goto IL_04d0;
						}
					}
					nint num2 = (nint)typeof(string);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v474 @ rax_v46 (Il2CppClass<System.String>)+98]");
					object obj5 = 0;
					pocketLine = (string)obj5;
					scratchTool = scratchTool3;
					obj = array;
					goto IL_04d0;
				}
			}
		}
		goto IL_0409;
		IL_0409:
		throw new NullReferenceException();
		IL_04d0:
		bool flag6 = (object)config == null;
		obj2 = (_003C_003Ec__DisplayClass35_0)(object)config;
		if (!flag6)
		{
			ScratchToolsConfig.BoughtToolConfig boughtToolConfig = config.FindBoughtTool(prefab);
			string gainLine;
			if (boughtToolConfig == null)
			{
				nint num3 = (nint)typeof(string);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v537 @ rax_v43 (Il2CppClass<System.String>)+98]");
				object obj6 = 0;
				gainLine = (string)obj6;
			}
			else
			{
				object[] array2 = new object[1];
				UpgradeRankConfig rank = upgradesConfig.GetRank(boughtToolConfig.Rank__BackingField);
				object obj8 = default;
				_003C_003Ec__DisplayClass35_0 obj7 = (_003C_003Ec__DisplayClass35_0)(object)(float)obj8;
				if (obj7 != null)
				{
					nint num4 = (nint)array2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v608 @ rdx_v30 (Il2CppClass<System.Object[]>)+40]");
					obj = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					object obj9 = default;
					bool flag7 = obj9 == null;
					scratchTool = null;
					obj2 = obj7;
					if (flag7)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						object obj10 = default;
						throw obj10;
					}
				}
				array2[0] = obj7;
				string localizedStringOrEmpty2 = LocalizedStringExtensions.GetLocalizedStringOrEmpty(boughtToolConfig.GainLine__BackingField, array2);
				gainLine = localizedStringOrEmpty2;
			}
			Action<ScratchTool> action2 = default;
			if (!(obj3 == null))
			{
				PlayerScratchToolSwap playerScratchToolSwap = Swap;
				Action<ScratchTool> action = (ScratchTool releasedTool) =>
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.ReleaseTool(releasedTool, CS_0024_003C_003E8__locals13.oldPrefab);
				};
				bool flag8 = (object)playerScratchToolSwap == null;
				nint num5 = unchecked((nint)null);
				scratchTool = (ScratchTool)0;
				obj = CS_0024_003C_003E8__locals13;
				obj2 = (_003C_003Ec__DisplayClass35_0)(object)action;
				if (!flag8)
				{
					playerScratchToolSwap.PlayOffFoil(tool, pocketLine, gainLine, action2);
					StartToolOn((ScratchSurface)obj3);
					return;
				}
			}
			else
			{
				PlayerScratchToolSwap playerScratchToolSwap2 = Swap;
				Action<ScratchTool> action3 = (ScratchTool releasedTool) =>
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.ReleaseTool(releasedTool, CS_0024_003C_003E8__locals13.oldPrefab);
				};
				bool flag9 = (object)playerScratchToolSwap2 == null;
				nint num5 = unchecked((nint)null);
				scratchTool = (ScratchTool)0;
				obj = CS_0024_003C_003E8__locals13;
				obj2 = (_003C_003Ec__DisplayClass35_0)(object)action3;
				if (!flag9)
				{
					Action<ScratchTool> releaseOldTool = default;
					playerScratchToolSwap2.PlayInHand(tool, boughtTool, pocketLine, (string)(object)action2, releaseOldTool);
					return;
				}
			}
		}
		goto IL_0409;
	}

	private string GetGainLine(AssetReferenceGameObject prefab)
	{
		//IL_0046: Expected I, but got Obj
		//IL_0056: Expected Obj, but got I
		//IL_00c6: Expected F4, but got Obj
		//IL_010c: Expected I, but got Obj
		AssetReferenceGameObject assetReferenceGameObject = default;
		ScratchToolsConfig.BoughtToolConfig boughtToolConfig = config.FindBoughtTool(assetReferenceGameObject);
		if (boughtToolConfig == null)
		{
			nint num = (nint)typeof(string);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v18 (Il2CppClass<System.String>)+98]");
			return (string)0;
		}
		object[] array = new object[1];
		if ((object)upgradesConfig != null)
		{
			UpgradeRankConfig rank = upgradesConfig.GetRank(boughtToolConfig.Rank__BackingField);
			if (rank != null)
			{
				object obj = default;
				ScratchToolsConfig scratchToolsConfig = (ScratchToolsConfig)(object)(float)obj;
				if (array != null)
				{
					if ((object)scratchToolsConfig != null)
					{
						nint num2 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						object obj2 = default;
						if (obj2 == null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							object obj3 = default;
							throw obj3;
						}
					}
					array[0] = scratchToolsConfig;
					return LocalizedStringExtensions.GetLocalizedStringOrEmpty(boughtToolConfig.GainLine__BackingField, array);
				}
			}
		}
		return (string)(object)new NullReferenceException();
	}

	private void ReplaceTool(AssetReferenceGameObject prefab, ScratchTool newTool)
	{
		//IL_0093: Expected Obj, but got I
		PlayerScratchToolSwap playerScratchToolSwap = Swap;
		playerScratchToolSwap.CutShort();
		DropWaitingTool();
		bool flag = tool != null;
		bool flag2 = !flag;
		UnityEngine.Object obj = surfaceWaitingForTool;
		if (!flag2)
		{
			bool isScratching = tool.IsScratching;
			Component component = tool;
			if (isScratching)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rcx_v16 (UnityEngine.Component)+A8]");
				obj = (UnityEngine.Object)0;
			}
			else
			{
				obj = surfaceWaitingForTool;
			}
			GameObject gameObject = component.gameObject;
			gameObject.SetActive(value: false);
			ReleaseTool(tool, toolPrefab);
		}
		tool = newTool;
		toolPrefab = prefab;
		surfaceWaitingForTool = null;
		if (obj != null)
		{
			StartToolOn((ScratchSurface)obj);
		}
	}

	private void DropWaitingTool()
	{
		if (waitingTool != null)
		{
			ReleaseTool(waitingTool, waitingToolPrefab);
			waitingTool = null;
			waitingToolPrefab = null;
		}
	}

	private void ReleaseTool(ScratchTool releasedTool, AssetReferenceGameObject prefab)
	{
		if ((bool)releasedTool)
		{
			GameObject obj = releasedTool.gameObject;
			UnityEngine.Object.Destroy(obj);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private bool _003CSwapInSightOnceViewIsClear_003Eb__34_0()
	{
		//IL_0022: Expected I4, but got Obj
		if (cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			bool result = default;
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
