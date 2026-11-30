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
using GameScripts.Core.Common;
using GameScripts.Levels;
using GameScripts.Owners;
using GameScripts.Players;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Endings.TheMasks;

public class TheMasksEnding : VaultEndingContent, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public CinemachineBrain brain;

		internal bool _003CLookOutOfPortraitAsync_003Eb__0()
		{
			//IL_0041: Expected I4, but got Obj
			if ((object)brain != null)
			{
				return brain.IsBlending;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CLookOutOfPortraitAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TheMasksEnding _003C_003E4__this;

		public CancellationToken cancellationToken;

		public OwnerId owner;

		public Player player;

		private _003C_003Ec__DisplayClass15_0 _003C_003E8__1;

		private EyeHolesView _003CeyeHoles_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_027a: Expected VT, but got I4
			//IL_0289: Expected I4, but got I8
			//IL_029c: Expected Obj, but got I4
			//IL_02a5: Expected F4, but got I4
			//IL_0015: Expected Obj, but got I4
			//IL_0230: Expected VT, but got I4
			//IL_023f: Expected I4, but got I8
			//IL_0257: Expected Obj, but got I4
			//IL_0260: Expected F4, but got I4
			//IL_02c4: Expected I, but got Obj
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_034b: Expected Obj, but got I4
			//IL_01de: Expected VT, but got I4
			//IL_01ed: Expected I4, but got I8
			//IL_0205: Expected Obj, but got I4
			//IL_020e: Expected F4, but got I4
			//IL_0216: Expected I4, but got VT
			//IL_02fc: Expected Obj, but got I
			//IL_0460: Expected I, but got Obj
			//IL_04e9: Expected Obj, but got I4
			//IL_019d: Expected VT, but got I4
			//IL_01ac: Expected I4, but got I8
			//IL_01c4: Expected F4, but got I4
			//IL_06d3: Expected Obj, but got I
			//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e1: Expected Obj, but got Unknown
			//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06fc: Expected Obj, but got Unknown
			//IL_0497: Expected Obj, but got I
			//IL_0682: Expected I4, but got I8
			//IL_03b9: Expected F4, but got I4
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Expected Obj, but got Unknown
			//IL_050b: Expected Obj, but got I
			//IL_0724: Expected Obj, but got I
			//IL_073a: Unknown result type (might be due to invalid IL or missing references)
			//IL_073f: Expected Obj, but got Unknown
			//IL_0905: Invalid comparison between VT and I4
			//IL_088a: Expected VT, but got I4
			//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b2: Expected Obj, but got Unknown
			//IL_065b: Expected VT, but got I4
			//IL_009b: Expected Obj, but got I
			//IL_07d4: Expected VT, but got Ref
			//IL_07e2: Expected Ref, but got VT
			//IL_0764: Expected VT, but got Ref
			//IL_0772: Expected Ref, but got VT
			//IL_0428: Expected Obj, but got I4
			//IL_079c: Expected VT, but got Ref
			//IL_07aa: Expected Ref, but got VT
			//IL_0554: Expected Obj, but got I4
			//IL_0139: Expected Obj, but got I4
			//IL_0142: Expected VT, but got I4
			//IL_0170: Expected VT, but got Ref
			//IL_017e: Expected Ref, but got VT
			TheMasksEnding theMasksEnding = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			_003C_003Ec__DisplayClass15_0 obj2;
			object obj3;
			UniTask.Awaiter awaiter2 = default;
			UniTask.Awaiter awaiter3;
			PlayerLoopTiming playerLoopTiming;
			float num;
			UniTask.Awaiter awaiter;
			CancellationToken cancellationToken = default;
			float num2;
			UniTask.Awaiter awaiter4;
			CancellationToken cancellationToken2;
			if (!flag)
			{
				object obj = _003C_003E1__state - 1;
				if (flag)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					obj2 = null;
					awaiter2 = _003C_003Eu__1;
					obj3 = 0;
					num = 0f;
					goto IL_042d;
				}
				object obj4 = obj - 1;
				if (flag)
				{
					awaiter3 = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					obj2 = null;
					awaiter2 = _003C_003Eu__1;
					obj3 = 0;
					num = 0f;
					playerLoopTiming = (PlayerLoopTiming)cancellationToken;
					goto IL_0591;
				}
				if ((nint)obj4 == 1)
				{
					awaiter4 = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					obj2 = null;
					awaiter2 = _003C_003Eu__1;
					num2 = 0f;
					goto IL_0669;
				}
				_003C_003Ec__DisplayClass15_0 obj5 = new _003C_003Ec__DisplayClass15_0();
				_003C_003E8__1 = obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1199 @ rax_v104+B8]");
				_003CeyeHoles_003E5__2 = (EyeHolesView)0;
				TheMasksConfig config = theMasksEnding.config;
				_003CeyeHoles_003E5__2.ShutHoles(config.BlinkShutDuration__BackingField);
				TheMasksConfig config2 = theMasksEnding.config;
				cancellationToken = this.cancellationToken;
				float num3 = config2.BlinkShutDuration__BackingField;
				UniTask uniTask = DelayAsync(config2.BlinkShutDuration__BackingField, this.cancellationToken);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj6 = default;
				bool flag2 = obj6 != null;
				UniTask.Awaiter awaiter5 = awaiter2;
				obj3 = 1;
				cancellationToken2 = (CancellationToken)0;
				if (!flag2)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter2;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
			}
			else
			{
				UniTask.Awaiter awaiter5 = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				awaiter2 = _003C_003Eu__1;
				obj3 = 0;
				float num3 = 0f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			ILevelsService levelsService = theMasksEnding.levelsService;
			nint num4 = (nint)levelsService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v142 @ r10_v1 (Il2CppClass<GameScripts.Services.LevelsFactory.ILevelsService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0338;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v142 @ r10_v1 (Il2CppClass<GameScripts.Services.LevelsFactory.ILevelsService>)+90]");
			object obj7 = 0;
			_003C_003Ec__DisplayClass15_0 obj8 = null;
			while (true)
			{
				object obj9 = (object)obj8 + (object)obj8;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1169 @ r8_v2+v702 @ rax_v23*8]");
				if (0 == (nint)typeof(ILevelsService))
				{
					break;
				}
				obj8 = (_003C_003Ec__DisplayClass15_0)(obj8 + 1);
				_003C_003Ec__DisplayClass15_0 obj10 = obj8;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v142 @ r10_v1 (Il2CppClass<GameScripts.Services.LevelsFactory.ILevelsService>)+126]");
				if ((nint)obj10 < 0)
				{
					continue;
				}
				goto IL_0338;
			}
			object obj11 = (object)obj8 + (object)obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1169 @ r8_v2+8+v1162 @ rcx_v22*8]");
			object obj12 = (nint)0 + (nint)10;
			object obj13 = obj12 + 19;
			object obj14 = obj13 << 4;
			object obj15 = obj14 + num4;
			goto IL_0919;
			IL_0928:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1251 @ rdx_v50] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v870 @ rax_v80+20]");
			_003C_003Ec__DisplayClass15_0 obj16;
			obj16.brain = (CinemachineBrain)0;
			Func<bool> predicate = () =>
			{
				//IL_0041: Expected I4, but got Obj
				if ((object)_003C_003E8__1.brain == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				return _003C_003E8__1.brain.IsBlending;
			};
			if (obj3 == null)
			{
				obj3 = 1;
			}
			bool flag3 = default;
			UniTask uniTask2 = UniTask.WaitWhile(predicate, PlayerLoopTiming.Update, this.cancellationToken, flag3);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj17 = default;
			bool flag4 = obj17 == null;
			awaiter3 = awaiter2;
			cancellationToken2 = this.cancellationToken;
			playerLoopTiming = PlayerLoopTiming.Update;
			if (!flag4)
			{
				goto IL_0591;
			}
			_003C_003E1__state = 2;
			_003C_003Eu__1 = awaiter2;
			AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
			return;
			IL_0919:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1170 @ rdx_v4] (should have been resolved before IL gen)");
			Level level = default;
			OwnerPortrait portrait = level.GetPortrait(owner);
			PlayerLook look = player.Look;
			TheMasksConfig config3 = theMasksEnding.config;
			theMasksEnding.portraitView.Take(portrait.Eyes__BackingField, look, config3.TurnYawLimit__BackingField, flag3 ? 1 : 0);
			TheMasksConfig config4 = theMasksEnding.config;
			cancellationToken = this.cancellationToken;
			num = config4.DarkTime__BackingField;
			UniTask uniTask3 = DelayAsync(config4.DarkTime__BackingField, this.cancellationToken);
			if (obj3 == null)
			{
				obj3 = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj18 = default;
			bool flag5 = obj18 == null;
			obj2 = null;
			awaiter = awaiter2;
			cancellationToken2 = (CancellationToken)0;
			if (flag5)
			{
				_003C_003E1__state = 1;
				_003C_003Eu__1 = awaiter2;
				AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder3 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
				return;
			}
			goto IL_042d;
			IL_04d6:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			object obj19 = 0;
			object obj21 = default;
			object obj20 = obj21;
			goto IL_0928;
			IL_042d:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			obj16 = _003C_003E8__1;
			ICameraService cameraService = theMasksEnding.cameraService;
			nint num5 = (nint)cameraService;
			_003C_003Ec__DisplayClass15_0 obj22 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v22 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj22 >= 0)
			{
				goto IL_04d6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v22 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
			obj19 = 0;
			_003C_003Ec__DisplayClass15_0 obj23 = obj2;
			while (true)
			{
				object obj24 = (object)obj23 + (object)obj23;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v865 @ r8_v34+v899 @ rax_v96*8]");
				if (0 == (nint)typeof(ICameraService))
				{
					break;
				}
				obj23 = (_003C_003Ec__DisplayClass15_0)(obj23 + 1);
				_003C_003Ec__DisplayClass15_0 obj25 = obj23;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v22 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
				if ((nint)obj25 < 0)
				{
					continue;
				}
				goto IL_04d6;
			}
			object obj26 = (object)obj23 + (object)obj23;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v865 @ r8_v34+8+v1246 @ rcx_v79*8]");
			object obj27 = (nint)0 + (nint)19;
			object obj28 = obj27 << 4;
			obj20 = obj28 + num5;
			goto IL_0928;
			IL_0338:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			obj7 = 10;
			object obj29 = default;
			obj15 = obj29;
			goto IL_0919;
			IL_0669:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			_003C_003E1__state = -2;
			_003C_003E8__1 = obj2;
			_003CeyeHoles_003E5__2 = (EyeHolesView)(object)obj2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_0591:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			TheMasksConfig config5 = theMasksEnding.config;
			_003CeyeHoles_003E5__2.OpenHoles(config5.BlinkOpenDuration__BackingField);
			TheMasksConfig config6 = theMasksEnding.config;
			cancellationToken = this.cancellationToken;
			num2 = config6.PortraitViewTime__BackingField;
			UniTask uniTask4 = DelayAsync(config6.PortraitViewTime__BackingField, this.cancellationToken);
			if (obj3 == null)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj30 = default;
			bool flag6 = obj30 == null;
			awaiter4 = awaiter2;
			cancellationToken2 = (CancellationToken)0;
			if (!flag6)
			{
				goto IL_0669;
			}
			_003C_003E1__state = 3;
			_003C_003Eu__1 = awaiter2;
			AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder4 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder4)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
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
	private struct _003CPlayAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TheMasksEnding _003C_003E4__this;

		public CancellationToken cancellationToken;

		public Player player;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0213: Expected VT, but got I4
			//IL_0222: Expected I4, but got I8
			//IL_0235: Expected Obj, but got I4
			//IL_0026: Expected Obj, but got I4
			//IL_01ce: Expected VT, but got I4
			//IL_01dd: Expected I4, but got I8
			//IL_01e6: Expected VT, but got I4
			//IL_01f9: Expected Obj, but got I4
			//IL_0474: Expected Obj, but got I
			//IL_0192: Expected VT, but got I4
			//IL_01a1: Expected I4, but got I8
			//IL_01aa: Expected VT, but got I4
			//IL_0392: Expected I4, but got I8
			//IL_0280: Expected Obj, but got I
			//IL_04c5: Invalid comparison between VT and I4
			//IL_0450: Expected Obj, but got I
			//IL_049b: Expected VT, but got I4
			//IL_03ff: Expected VT, but got Ref
			//IL_040d: Expected Ref, but got VT
			//IL_03c7: Expected VT, but got Ref
			//IL_03d5: Expected Ref, but got VT
			//IL_02eb: Expected Obj, but got I4
			//IL_009d: Expected Obj, but got I
			//IL_012e: Expected Obj, but got I4
			//IL_0165: Expected VT, but got Ref
			//IL_0173: Expected Ref, but got VT
			object CS_0024_003C_003E8__locals1 = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			object obj2;
			UniTask.Awaiter awaiter3 = default;
			UniTask.Awaiter awaiter2;
			UniTask.Awaiter awaiter;
			UniTask.Awaiter awaiter4;
			PlayerLoopTiming playerLoopTiming;
			if (!flag)
			{
				object obj = _003C_003E1__state - 1;
				if (flag)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					obj2 = 0;
					goto IL_02f0;
				}
				if ((nint)obj == 1)
				{
					awaiter4 = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					goto IL_0379;
				}
				_ = 0;
				int num = 0;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r14_v1 (System.Object)+28]");
					object obj3 = 0;
					int num2 = num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v613 @ rax_v64+18]");
					if ((nint)num2 >= (nint)0)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v613 @ rax_v64+20+v232 @ rbx_v20 (System.Int32)*8]");
					HandsClickTarget clickTarget = ((OwnerMask)0).ClickTarget;
					clickTarget.EnableClicking();
					num++;
				}
				Func<bool> predicate = () => ((TheMasksEnding)CS_0024_003C_003E8__locals1).pickedMask != null;
				bool cancelImmediately = default;
				UniTask uniTask = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj4 = default;
				bool flag2 = obj4 != null;
				UniTask.Awaiter awaiter5 = awaiter3;
				obj2 = 1;
				playerLoopTiming = PlayerLoopTiming.Update;
				if (!flag2)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			else
			{
				UniTask.Awaiter awaiter5 = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				awaiter3 = _003C_003Eu__1;
				obj2 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			int num3 = 0;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r14_v1 (System.Object)+28]");
				object obj5 = 0;
				int num4 = num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v453 @ rax_v6+18]");
				if ((nint)num4 >= (nint)0)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v453 @ rax_v6+20+v425 @ rbx_v3 (System.Int32)*8]");
				HandsClickTarget clickTarget2 = ((OwnerMask)0).ClickTarget;
				clickTarget2.DisableClicking();
				num3++;
			}
			_003CPutOnAsync_003Ed__14 obj6 = default;
			obj6.MoveNext();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
			if (obj2 == null)
			{
				obj2 = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj7 = default;
			bool flag3 = obj7 == null;
			awaiter2 = (UniTask.Awaiter)0;
			awaiter = awaiter3;
			playerLoopTiming = PlayerLoopTiming.Initialization;
			if (flag3)
			{
				_003C_003E1__state = 1;
				_003C_003Eu__1 = awaiter3;
				AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
				return;
			}
			goto IL_02f0;
			IL_02f0:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			_003CLookOutOfPortraitAsync_003Ed__15 obj8 = default;
			obj8.MoveNext();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
			if (obj2 == null)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj9 = default;
			bool flag4 = obj9 == null;
			awaiter4 = awaiter3;
			playerLoopTiming = PlayerLoopTiming.Initialization;
			if (!flag4)
			{
				goto IL_0379;
			}
			_003C_003E1__state = 2;
			_003C_003Eu__1 = awaiter3;
			AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder3 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
			return;
			IL_0379:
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
	private struct _003CPutOnAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TheMasksEnding _003C_003E4__this;

		public Player player;

		public OwnerMask mask;

		public CancellationToken cancellationToken;

		private float _003CcloseInDuration_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_03d5: Expected VT, but got I4
			//IL_03e4: Expected I4, but got I8
			//IL_03f7: Expected F4, but got I4
			//IL_0409: Expected Obj, but got I4
			//IL_002b: Expected Obj, but got I4
			//IL_0387: Expected VT, but got I4
			//IL_0396: Expected I4, but got I8
			//IL_03a9: Expected F4, but got I4
			//IL_03bb: Expected Obj, but got I4
			//IL_0456: Expected Obj, but got I
			//IL_034b: Expected VT, but got I4
			//IL_035a: Expected I4, but got I8
			//IL_036d: Expected F4, but got I4
			//IL_064e: Expected I4, but got I8
			//IL_07a2: Expected Obj, but got I4
			//IL_0502: Expected I, but got Obj
			//IL_07fa: Invalid comparison between VT and I4
			//IL_070c: Expected VT, but got Ref
			//IL_071a: Expected Ref, but got VT
			//IL_04b2: Expected Obj, but got I4
			//IL_0539: Expected Obj, but got I
			//IL_07c5: Expected Obj, but got I4
			//IL_0670: Expected Obj, but got I4
			//IL_0686: Expected Obj, but got I
			//IL_068f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0694: Expected Obj, but got Unknown
			//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_06af: Expected Obj, but got Unknown
			//IL_061f: Expected Obj, but got I4
			//IL_06d4: Expected VT, but got Ref
			//IL_06e2: Expected Ref, but got VT
			//IL_0127: Expected Obj, but got I
			//IL_016d: Expected VT, but got Ref
			//IL_016d: Expected VT, but got Ref
			//IL_018c: Expected VT, but got Ref
			//IL_01e3: Expected VT, but got Ref
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Expected Obj, but got Unknown
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Expected Obj, but got Unknown
			//IL_0755: Expected F4, but got Obj
			//IL_075f: Expected F4, but got Obj
			//IL_02c9: Expected Obj, but got I4
			//IL_02f0: Expected Obj, but got I4
			//IL_031e: Expected VT, but got Ref
			//IL_032c: Expected Ref, but got VT
			TheMasksEnding theMasksEnding = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			int num2;
			object obj2;
			UniTask.Awaiter awaiter2 = default;
			float num6;
			float num;
			UniTask.Awaiter awaiter;
			CancellationToken cancellationToken;
			float num3;
			float num7;
			object obj7;
			UniTask.Awaiter awaiter3;
			if (!flag)
			{
				object obj = _003C_003E1__state - 1;
				if (flag)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter2 = _003C_003Eu__1;
					num = 0f;
					num2 = 0;
					obj2 = 0;
					goto IL_04b7;
				}
				if ((nint)obj == 1)
				{
					awaiter3 = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter2 = _003C_003Eu__1;
					num3 = 0f;
					goto IL_0635;
				}
				theMasksEnding.wearer = player;
				PlayerMovement movement = player.Movement;
				movement.DisableMoveInput();
				PlayerLook look = player.Look;
				look.DisableLookInput();
				Component component = mask;
				PlayerLook look2 = player.Look;
				Vector3 eyePosition = look2.EyePosition;
				PlayerLook look3 = player.Look;
				Quaternion eyeRotation = look3.EyeRotation;
				TheMasksConfig config = theMasksEnding.config;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1325 @ rbx_v24 (UnityEngine.Component)+38]");
				((Collider)0).enabled = false;
				Transform transform = component.transform;
				int num4 = ShortcutExtensions.DOKill(transform);
				Transform transform2 = component.transform;
				float x = default;
				object obj3 = default;
				Vector3 vector = (Quaternion)(&x) * (Vector3)(&obj3);
				float num5 = default;
				TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOMove(transform2, (Vector3)(&num5), config.RiseDuration__BackingField);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				GameObject gameObject = component.gameObject;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
				Transform transform3 = component.transform;
				TweenerCore<Quaternion, Quaternion, NoOptions> tweenerCore2 = ShortcutExtensions.DORotateQuaternion(transform3, (Quaternion)(&x), config.RiseDuration__BackingField);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				GameObject gameObject2 = component.gameObject;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
				object obj4 = theMasksEnding.config + 36;
				object obj5 = theMasksEnding.config + 24;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
				{
					obj4 = obj5;
				}
				num6 = (float)obj4;
				_003CcloseInDuration_003E5__2 = (float)obj4;
				TheMasksConfig config2 = theMasksEnding.config;
				float seconds = config2.RiseDuration__BackingField - (float)obj4;
				cancellationToken = this.cancellationToken;
				UniTask uniTask = DelayAsync(seconds, this.cancellationToken);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj6 = default;
				bool flag2 = obj6 != null;
				float num8 = default;
				num7 = num8;
				obj7 = 0;
				x = eyeRotation.x;
				num2 = 0;
				UniTask.Awaiter awaiter4 = awaiter2;
				obj2 = 1;
				if (!flag2)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter2;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
			}
			else
			{
				UniTask.Awaiter awaiter4 = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				awaiter2 = _003C_003Eu__1;
				float seconds = 0f;
				num2 = 0;
				obj2 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			OwnerMask ownerMask = mask;
			num6 = _003CcloseInDuration_003E5__2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v662 @ rax_v5+B8]");
			((EyeHolesView)0).Show(ownerMask.EyeHoles__BackingField, _003CcloseInDuration_003E5__2);
			cancellationToken = this.cancellationToken;
			num = _003CcloseInDuration_003E5__2;
			UniTask uniTask2 = DelayAsync(_003CcloseInDuration_003E5__2, this.cancellationToken);
			if (obj2 == null)
			{
				obj2 = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj8 = default;
			bool flag3 = obj8 == null;
			obj7 = 0;
			awaiter = awaiter2;
			if (flag3)
			{
				_003C_003E1__state = 1;
				_003C_003Eu__1 = awaiter2;
				AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
				return;
			}
			goto IL_04b7;
			IL_04b7:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			OwnerMask ownerMask2 = mask;
			ownerMask2.model.SetActive(value: false);
			IAudioService audioService = theMasksEnding.audioService;
			nint num9 = (nint)audioService;
			int num10 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1150 @ r9_v18 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)num10 >= (nint)0)
			{
				goto IL_0570;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1150 @ r9_v18 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
			object obj9 = 0;
			while (true)
			{
				object obj10 = num2 + num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1206 @ r8_v26+v1233 @ rax_v61*8]");
				if (0 == (nint)typeof(IAudioService))
				{
					break;
				}
				num2++;
				int num11 = num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1150 @ r9_v18 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
				if ((nint)num11 < (nint)0)
				{
					continue;
				}
				goto IL_0570;
			}
			object obj11 = num2 + num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1206 @ r8_v26+8+v1275 @ rcx_v45*8]");
			object obj12 = (nint)0 + (nint)8;
			object obj13 = obj12 + 19;
			object obj14 = obj13 << 4;
			object obj15 = obj14 + num9;
			goto IL_057f;
			IL_0635:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_057f:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1286 @ rax_v46] (should have been resolved before IL gen)");
			TheMasksConfig config3 = theMasksEnding.config;
			cancellationToken = this.cancellationToken;
			num3 = config3.VaultLookTime__BackingField;
			UniTask uniTask3 = DelayAsync(config3.VaultLookTime__BackingField, this.cancellationToken);
			if (obj2 == null)
			{
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj16 = default;
			bool flag4 = obj16 == null;
			num7 = 1f;
			obj7 = 0;
			awaiter3 = awaiter2;
			if (!flag4)
			{
				goto IL_0635;
			}
			_003C_003E1__state = 2;
			_003C_003Eu__1 = awaiter2;
			AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder3 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
			return;
			IL_0570:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_057f;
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

	private OwnerMask[] masks;

	private PortraitEyesView portraitView;

	private TheMasksConfig config;

	private IUIService uiService;

	private IAudioService audioService;

	private ICameraService cameraService;

	private ILevelsService levelsService;

	private OwnerMask pickedMask;

	private Player wearer;

	private void Construct(IConfigsProvider configsProvider, IUIService uiService, IAudioService audioService, ICameraService cameraService, ILevelsService levelsService)
	{
		//IL_000d: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_0125: Expected Obj, but got I
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		nint num = (nint)configsProvider;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r8_v5+v71 @ rcx_v14*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ r8_v5+8+v124 @ rdx_v12*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rsi_v1 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rax_v4+8]");
		TheMasksConfig theMasksConfig = ((IConfigsProvider)0).GetConfig<TheMasksConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v141 @ rax_v5 (GameScripts.Endings.TheMasks.TheMasksConfig)+8] (should have been resolved before IL gen)");
		TheMasksConfig theMasksConfig2 = default;
		config = theMasksConfig2;
		this.uiService = uiService;
		this.audioService = audioService;
		ICameraService cameraService2 = default;
		this.cameraService = cameraService2;
		ILevelsService levelsService2 = default;
		this.levelsService = levelsService2;
	}

	private void Awake()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_004e: Expected Obj, but got I
		//IL_0064: Expected Obj, but got I
		//IL_0096: Expected Obj, but got I
		//IL_00b1: Expected Obj, but got I
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		OwnerMask[] array = masks;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			OwnerMask[] array2 = masks;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rsi_v4+v125 @ rax_v7 (GameScripts.Endings.TheMasks.OwnerMask[])]");
			Component component = (Component)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rsi_v4+v125 @ rax_v7 (GameScripts.Endings.TheMasks.OwnerMask[])]");
			GameObject gameObject = ((Component)0).gameObject;
			gameObject.SetActive(value: true);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rbx_v5 (UnityEngine.Component)+30]");
			((GameObject)0).SetActive(value: true);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rbx_v5 (UnityEngine.Component)+38]");
			((Collider)0).enabled = true;
			array = masks;
			obj3++;
			obj += 8;
			obj2 = obj3;
		}
	}

	private void OnEnable()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_005e: Expected Obj, but got I
		//IL_026a: Expected Obj, but got I
		//IL_00e5: Expected I, but got Obj
		//IL_0103: Expected I, but got Obj
		//IL_027c: Expected Obj, but got I
		//IL_00a7: Expected I, but got Obj
		//IL_00b0: Expected Obj, but got I4
		//IL_0171: Expected Obj, but got I
		//IL_0298: Expected Obj, but got I
		//IL_019d: Expected Obj, but got I
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected Obj, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected Obj, but got Unknown
		//IL_01ea: Expected I, but got Obj
		//IL_0183: Expected Obj, but got I
		//IL_020f: Expected I, but got Obj
		OwnerMask[] array = masks;
		if (masks != null)
		{
			object obj = 0;
			object obj2 = 32;
			object obj3 = 0;
			object obj8 = default;
			while (true)
			{
				if ((nint)obj3 >= array.Length)
				{
					return;
				}
				OwnerMask[] array2 = masks;
				if (masks == null)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r12_v5+v90 @ rax_v10 (GameScripts.Endings.TheMasks.OwnerMask[])]");
				object obj4 = 0;
				Action<OwnerMask> action = Pick;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r12_v5+v90 @ rax_v10 (GameScripts.Endings.TheMasks.OwnerMask[])]");
				if ((nint)0 == 0)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rdi_v6+48]");
				Delegate obj5 = (Delegate)0;
				Delegate obj6;
				nint num;
				TheMasksEnding theMasksEnding;
				Delegate obj9;
				nint num2;
				while (true)
				{
					obj6 = Delegate.Combine(obj5, action);
					if ((object)obj6 == null)
					{
						num = (nint)action;
						object obj7 = 0;
					}
					else
					{
						((TheMasksEnding)(object)obj6).Pick((OwnerMask)(object)typeof(Action<OwnerMask>));
						bool flag = obj8 == null;
						num = (nint)typeof(Action<OwnerMask>);
						object obj7 = obj8;
						obj9 = obj6;
						num2 = (nint)typeof(Action<OwnerMask>);
						if (flag)
						{
							((TheMasksEnding)(object)obj9).Pick((OwnerMask)num2);
							throw new IndexOutOfRangeException();
						}
					}
					Delegate obj10 = obj5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rdi_v6+48]");
					bool flag2 = (object)obj10 == null;
					Delegate obj11 = obj5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rdi_v6+48]");
					Delegate obj12;
					if ((object)obj11 == null)
					{
						obj12 = obj5;
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rdi_v6+48]");
						obj12 = (Delegate)0;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r12_v5+v90 @ rax_v10 (GameScripts.Endings.TheMasks.OwnerMask[])]");
					theMasksEnding = (TheMasksEnding)((nint)0 + (nint)72);
					if (flag2)
					{
						break;
					}
					theMasksEnding.Pick((OwnerMask)num);
					obj5 = obj12;
				}
				theMasksEnding.Pick((OwnerMask)num);
				array = masks;
				obj++;
				obj2 += 8;
				bool flag3 = masks == null;
				obj9 = obj6;
				num2 = (nint)typeof(Action<OwnerMask>);
				if (flag3)
				{
					break;
				}
				obj9 = obj6;
				num2 = (nint)typeof(Action<OwnerMask>);
				obj3 = obj;
			}
		}
		throw new NullReferenceException();
	}

	private void OnDisable()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_005e: Expected Obj, but got I
		//IL_0276: Expected Obj, but got I4
		//IL_00e1: Expected I, but got Obj
		//IL_00ff: Expected I, but got Obj
		//IL_0468: Expected Obj, but got I
		//IL_00a7: Expected I, but got Obj
		//IL_0307: Expected Obj, but got I
		//IL_0484: Expected Obj, but got I
		//IL_0198: Expected Obj, but got I
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected Obj, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected Obj, but got Unknown
		//IL_01e5: Expected I, but got Obj
		//IL_017e: Expected Obj, but got I
		//IL_020a: Expected I, but got Obj
		OwnerMask[] array = masks;
		if (masks != null)
		{
			object obj = 0;
			object obj2 = 32;
			object obj3 = 0;
			Action<OwnerMask> action2 = default;
			UnityEngine.Object obj8 = default;
			while (true)
			{
				if ((nint)obj3 < array.Length)
				{
					OwnerMask[] array2 = masks;
					if (masks == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rax_v24 (GameScripts.Endings.TheMasks.OwnerMask[])+v98 @ r13_v5]");
					OwnerMask ownerMask = (OwnerMask)0;
					Action<OwnerMask> action = Pick;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rax_v24 (GameScripts.Endings.TheMasks.OwnerMask[])+v98 @ r13_v5]");
					if ((nint)0 == 0)
					{
						break;
					}
					Delegate obj4 = ownerMask.OnPicked;
					Delegate obj5;
					nint num;
					TheMasksEnding theMasksEnding;
					Delegate obj6;
					nint num2;
					while (true)
					{
						obj5 = Delegate.Remove(obj4, action);
						Action<OwnerMask> onPicked;
						if ((object)obj5 == null)
						{
							num = (nint)action;
							onPicked = null;
						}
						else
						{
							((TheMasksEnding)(object)obj5).Pick((OwnerMask)(object)typeof(Action<OwnerMask>));
							bool flag = action2 == null;
							num = (nint)typeof(Action<OwnerMask>);
							onPicked = action2;
							obj6 = obj5;
							num2 = (nint)typeof(Action<OwnerMask>);
							if (flag)
							{
								((TheMasksEnding)(object)obj6).Pick((OwnerMask)num2);
								throw new IndexOutOfRangeException();
							}
						}
						bool flag2 = (object)obj4 == ownerMask.OnPicked;
						Delegate obj7;
						if ((object)obj4 == ownerMask.OnPicked)
						{
							ownerMask.OnPicked = onPicked;
							obj7 = obj4;
						}
						else
						{
							obj7 = ownerMask.OnPicked;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rax_v24 (GameScripts.Endings.TheMasks.OwnerMask[])+v98 @ r13_v5]");
						theMasksEnding = (TheMasksEnding)((nint)0 + (nint)72);
						if (flag2)
						{
							break;
						}
						theMasksEnding.Pick((OwnerMask)num);
						obj4 = obj7;
					}
					theMasksEnding.Pick((OwnerMask)num);
					array = masks;
					obj++;
					obj2 += 8;
					bool flag3 = masks == null;
					obj6 = obj5;
					num2 = (nint)typeof(Action<OwnerMask>);
					if (flag3)
					{
						break;
					}
					obj6 = obj5;
					num2 = (nint)typeof(Action<OwnerMask>);
					obj3 = obj;
					continue;
				}
				if ((object)portraitView == null)
				{
					break;
				}
				portraitView.GiveBack();
				if (uiService == null)
				{
					break;
				}
				((TheMasksEnding)7).Pick((OwnerMask)(object)typeof(IUIService));
				if (obj8 != null)
				{
					bool flag4 = (object)obj8 == null;
					Delegate obj6 = (Delegate)(object)obj8;
					if (flag4)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v11 (UnityEngine.Object)+B8]");
					bool flag5 = (nint)0 == 0;
					obj6 = (Delegate)(object)obj8;
					if (flag5)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rax_v11 (UnityEngine.Object)+B8]");
					((EyeHolesView)0).HideNow();
				}
				if ((bool)wearer)
				{
					bool flag6 = (object)wearer == null;
					Delegate obj6 = (Delegate)(object)obj8;
					if (flag6)
					{
						break;
					}
					PlayerMovement movement = wearer.Movement;
					bool flag7 = (object)movement == null;
					obj6 = (Delegate)(object)obj8;
					if (flag7)
					{
						break;
					}
					movement.EnableMoveInput();
					bool flag8 = (object)wearer == null;
					obj6 = (Delegate)(object)obj8;
					if (flag8)
					{
						break;
					}
					PlayerLook look = wearer.Look;
					bool flag9 = (object)look == null;
					obj6 = (Delegate)(object)obj8;
					if (flag9)
					{
						break;
					}
					look.EnableLookInput();
				}
				wearer = null;
				return;
			}
		}
		throw new NullReferenceException();
	}

	public unsafe override UniTask PlayAsync(Player player, CancellationToken cancellationToken)
	{
		//IL_004c: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CPlayAsync_003Ed__13 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private unsafe UniTask PutOnAsync(Player player, OwnerMask mask, CancellationToken cancellationToken)
	{
		//IL_004c: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CPutOnAsync_003Ed__14 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private unsafe UniTask LookOutOfPortraitAsync(Player player, OwnerId owner, CancellationToken cancellationToken)
	{
		//IL_003a: Expected native int or pointer, but got VT
		_ = 0;
		_003CLookOutOfPortraitAsync_003Ed__15 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private void EnablePicking()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_004f: Expected Obj, but got I
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		OwnerMask[] array = masks;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			OwnerMask[] array2 = masks;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rdi_v4+v91 @ rax_v7 (GameScripts.Endings.TheMasks.OwnerMask[])]");
			HandsClickTarget clickTarget = ((OwnerMask)0).ClickTarget;
			clickTarget.EnableClicking();
			array = masks;
			obj3++;
			obj += 8;
			obj2 = obj3;
		}
	}

	private void DisablePicking()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_004f: Expected Obj, but got I
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		OwnerMask[] array = masks;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			OwnerMask[] array2 = masks;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rdi_v4+v91 @ rax_v7 (GameScripts.Endings.TheMasks.OwnerMask[])]");
			HandsClickTarget clickTarget = ((OwnerMask)0).ClickTarget;
			clickTarget.DisableClicking();
			array = masks;
			obj3++;
			obj += 8;
			obj2 = obj3;
		}
	}

	private void Pick(OwnerMask mask)
	{
		if (pickedMask == null)
		{
			pickedMask = mask;
		}
	}

	private unsafe static UniTask DelayAsync(float seconds, CancellationToken cancellationToken)
	{
		//IL_0043: Expected native int or pointer, but got VT
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
		TimeSpan delayTimeSpan = TimeSpan.FromSeconds(seconds);
		UniTask uniTask = default;
		CancellationToken cancellationToken2 = default;
		bool cancelImmediately = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken2, cancelImmediately).source);
		return uniTask;
	}

	private bool _003CPlayAsync_003Eb__13_0()
	{
		return pickedMask != null;
	}
}
