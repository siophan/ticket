using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.UI.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameScripts.UI.Windows.DebugMenu.Common;

public class DebugMenuKeyHandler : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003COpenOverScreenshot_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public DebugMenuKeyHandler _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<DebugMenuPopup>.Awaiter _003C_003Eu__2;

		private unsafe void MoveNext()
		{
			//IL_0054: Expected VT, but got I4
			//IL_0063: Expected I4, but got I8
			//IL_0070: Expected Obj, but got I8
			//IL_0451: Expected VT, but got I4
			//IL_0466: Expected I4, but got I8
			//IL_047d: Expected Obj, but got I8
			//IL_0486: Expected VT, but got I4
			//IL_0881: Expected VT, but got Ref
			//IL_008f: Expected Obj, but got I
			//IL_00ae: Expected VT, but got Ref
			//IL_015c: Expected Obj, but got I
			//IL_081c: Expected I4, but got I8
			//IL_0827: Expected Obj, but got Ref
			//IL_0102: Expected Obj, but got I
			//IL_0844: Invalid comparison between VT and I4
			//IL_01a5: Expected Obj, but got I
			//IL_0790: Expected Obj, but got I4
			//IL_01ec: Expected Obj, but got I
			//IL_01f5: Invalid comparison between VT and I4
			//IL_06a8: Expected Obj, but got I4
			//IL_06c5: Expected Obj, but got I
			//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d3: Expected Obj, but got Unknown
			//IL_0237: Expected Obj, but got I
			//IL_027e: Expected Obj, but got I
			//IL_0294: Expected Obj, but got I
			//IL_02ae: Expected Obj, but got I4
			//IL_05e3: Invalid comparison between VT and I4
			//IL_0624: Invalid comparison between VT and I4
			//IL_0377: Invalid comparison between VT and I4
			DebugMenuKeyHandler debugMenuKeyHandler = _003C_003E4__this;
			if (_003C_003E1__state > 1)
			{
				if ((object)_003C_003E4__this == null)
				{
					throw new NullReferenceException();
				}
				debugMenuKeyHandler.isOpening = true;
			}
			object obj = default;
			UniTask.Awaiter awaiter = default;
			UniTask<DebugMenuPopup>.Awaiter awaiter2;
			object obj2 = default;
			UniTask<DebugMenuPopup>.Awaiter awaiter4;
			nint num2;
			nint num;
			UniTask<DebugMenuPopup>.Awaiter awaiter3;
			if (obj == null)
			{
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				obj = 4294967295L;
				awaiter = _003C_003Eu__1;
			}
			else
			{
				if ((nint)obj == 1)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rcx_v1 (GameScripts.UI.Windows.DebugMenu.Common.DebugMenuKeyHandler+<OpenOverScreenshot>d__7)+40]");
					num = 0;
					_003C_003Eu__2 = (UniTask<DebugMenuPopup>.Awaiter)0;
					_ = 0;
					_003C_003E1__state = -1;
					awaiter2 = _003C_003Eu__2;
					obj = 4294967295L;
					awaiter3 = (UniTask<DebugMenuPopup>.Awaiter)0;
					goto IL_07b2;
				}
				if (obj2 == null)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ stack_20_v2+30]");
				num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ stack_20_v2+30]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800165E0");
				bool flag = awaiter == (UniTask.Awaiter)(object)0;
				awaiter4 = (UniTask<DebugMenuPopup>.Awaiter)awaiter;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj3 = default;
					bool flag2 = obj3 != null;
					awaiter4 = (UniTask<DebugMenuPopup>.Awaiter)awaiter;
					if (!flag2)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						nint num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rdi_v11 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003COpenOverScreenshot_003Ed__7>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003COpenOverScreenshot_003Ed__7, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						if (_003C_003Et__builder != (AsyncUniTaskVoidMethodBuilder)(object)0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
							if (0 < 0)
							{
								if (obj2 == null)
								{
									throw new NullReferenceException();
								}
								_ = 0;
							}
							return;
						}
						throw new NullReferenceException();
					}
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			bool flag3 = obj2 == null;
			_003COpenOverScreenshot_003Ed__7 obj4 = (_003COpenOverScreenshot_003Ed__7)(&awaiter);
			object obj7;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ stack_20_v2+28]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ stack_20_v2+28]");
				bool flag4 = (nint)0 == 0;
				obj4 = (_003COpenOverScreenshot_003Ed__7)(&awaiter);
				if (!flag4)
				{
					nint num4 = 0;
					object obj6 = obj5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v749 @ r9_v2+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_0142;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v749 @ r9_v2+90]");
					obj7 = 0;
					int num5 = 0;
					while (true)
					{
						object obj8 = num5 + num5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v901 @ r8_v2+v852 @ rax_v45*8]");
						if ((nint)0 == 0)
						{
							break;
						}
						num5++;
						int num6 = num5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v749 @ r9_v2+126]");
						if ((nint)num6 < (nint)0)
						{
							continue;
						}
						goto IL_0142;
					}
					object obj9 = num5 + num5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v901 @ r8_v2+8+v903 @ rdx_v16*8]");
					nint num7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v141 @ r14_v1 (Il2CppMethodInfo)+50]");
					object obj10 = num7 + 0;
					object obj11 = obj10 + 19;
					object obj12 = obj11 << 4;
					object obj13 = obj12 + obj6;
					goto IL_0161;
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
			IL_0142:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v141 @ r14_v1 (Il2CppMethodInfo)+50]");
			obj7 = 0;
			goto IL_0161;
			IL_0161:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v920 @ rax_v13+8] (should have been resolved before IL gen)");
			awaiter4 = (UniTask<DebugMenuPopup>.Awaiter)cancellationToken;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
			nint num8 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1102 @ rcx_v10 (Il2CppMethodInfo)+38]");
			object obj14 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1102 @ rcx_v10 (Il2CppMethodInfo)+38]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v452 @ rax_v18+18]");
			object obj15 = 0;
			UniTask<DebugMenuPopup>.Awaiter awaiter5 = default;
			bool flag5 = awaiter5 == (UniTask<DebugMenuPopup>.Awaiter)(object)0;
			awaiter2 = awaiter5;
			num2 = 0;
			IntPtr intPtr = default;
			num = intPtr;
			UniTask<DebugMenuPopup>.Awaiter awaiter6 = default;
			awaiter3 = awaiter6;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v416 @ rcx_v11+38]");
				object obj16 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v416 @ rcx_v11+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1130 @ rax_v20+28]");
				object obj17 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1146 @ rax_v22+12D]");
				object obj18 = (nint)0 & (nint)1;
				bool flag6 = obj18 == null;
				object obj19 = !flag6;
				if (obj19 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj20 = default;
				bool flag7 = obj20 != null;
				awaiter2 = awaiter5;
				awaiter4 = awaiter5;
				num2 = intPtr;
				num = intPtr;
				awaiter3 = awaiter6;
				if (!flag7)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__2 = awaiter5;
					nint num9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v130 @ rdi_v4 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003COpenOverScreenshot_003Ed__7>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003COpenOverScreenshot_003Ed__7, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num10 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
					if (1 < 0)
					{
						if (obj2 == null)
						{
							throw new NullReferenceException();
						}
						_ = 0;
					}
					return;
				}
			}
			goto IL_07b2;
			IL_07b2:
			DebugMenuPopup result = awaiter2.GetResult();
			if ((object)result != null)
			{
				if (!((UIPopup)result).IsOpen__BackingField)
				{
					result.Show();
				}
				if ((nint)obj < 0)
				{
					if (obj2 == null)
					{
						throw new NullReferenceException();
					}
					_ = 0;
				}
				_003C_003E1__state = -2;
				object obj21 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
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

	private IInputService inputService;

	private IUIService uiService;

	private IBugReportService bugReportService;

	private bool isOpening;

	private void Construct(IInputService inputService, IUIService uiService, IBugReportService bugReportService)
	{
		this.inputService = inputService;
		this.uiService = uiService;
		this.bugReportService = bugReportService;
	}

	private void Update()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj != null)
		{
			EventSystem current = EventSystem.current;
			bool flag = current;
			bool flag2 = !flag;
			UnityEngine.Object obj2 = null;
			if (!flag2)
			{
				EventSystem current2 = EventSystem.current;
				obj2 = current2.m_CurrentSelected;
			}
			if (!obj2 || !((GameObject)obj2).TryGetComponent(out TMP_InputField component) || !component.m_AllowInput)
			{
				ToggleMenu();
			}
		}
	}

	private void ToggleMenu()
	{
		//IL_000d: Expected I, but got Obj
		//IL_00a5: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected VT, but got I4
		//IL_01e3: Expected Obj, but got VT
		//IL_012a: Expected Obj, but got VT
		//IL_0147: Expected Obj, but got I
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected Obj, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected VT, but got Unknown
		//IL_0077: Invalid comparison between VT and I
		IUIService iUIService = uiService;
		nint num = (nint)iUIService;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
		object obj = 0;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)0;
		while (true)
		{
			object obj2 = asyncUniTaskVoidMethodBuilder + asyncUniTaskVoidMethodBuilder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v165 @ r8_v2+v112 @ rax_v22*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)(asyncUniTaskVoidMethodBuilder + 1);
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder2 = asyncUniTaskVoidMethodBuilder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if (asyncUniTaskVoidMethodBuilder2 < (object)0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj3 = asyncUniTaskVoidMethodBuilder + asyncUniTaskVoidMethodBuilder;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v165 @ r8_v2+8+v167 @ rdx_v17*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rsi_v2 (Il2CppMethodInfo)+50]");
		object obj4 = num3 + 0;
		object obj5 = obj4 + 19;
		object obj6 = obj5 << 4;
		object obj7 = obj6 + num;
		goto IL_00aa;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rsi_v2 (Il2CppMethodInfo)+50]");
		obj = 0;
		goto IL_00aa;
		IL_00aa:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v184 @ rax_v5+8] (should have been resolved before IL gen)");
		UnityEngine.Object obj8 = default;
		if ((bool)obj8)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ rax_v6 (UnityEngine.Object)+59]");
			if ((nint)0 != 0)
			{
				((UIPopup)obj8).Hide();
				return;
			}
		}
		if (!isOpening)
		{
			CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder3 = default;
			_003COpenOverScreenshot_003Ed__7 stateMachine = default;
			asyncUniTaskVoidMethodBuilder3.Start(ref stateMachine);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}
	}

	private UniTaskVoid OpenOverScreenshot(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003COpenOverScreenshot_003Ed__7 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private static bool IsTyping()
	{
		//IL_00f8: Expected I4, but got Obj
		EventSystem current = EventSystem.current;
		bool flag = current;
		bool flag2 = !flag;
		UnityEngine.Object obj = null;
		if (!flag2)
		{
			EventSystem current2 = EventSystem.current;
			if ((object)current2 == null)
			{
				goto IL_00ea;
			}
			obj = current2.m_CurrentSelected;
		}
		if (!obj)
		{
			goto IL_00e4;
		}
		if ((object)obj != null)
		{
			if (!((GameObject)obj).TryGetComponent(out TMP_InputField component))
			{
				goto IL_00e4;
			}
			if ((object)component != null)
			{
				return component.m_AllowInput;
			}
		}
		goto IL_00ea;
		IL_00e4:
		return false;
		IL_00ea:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
