using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.UIService;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows.Settings;
using UnityEngine;

namespace GameScripts.UI.Buttons;

public class SettingsButtonClickHandler : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003COpenSettings_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public SettingsButtonClickHandler _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask<SettingsPopup>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_00a1: Expected I, but got Obj
			//IL_0020: Expected VT, but got I4
			//IL_0035: Expected I4, but got I8
			//IL_0048: Expected VT, but got I4
			//IL_0133: Expected Obj, but got I
			//IL_00d9: Expected Obj, but got I
			//IL_017c: Expected Obj, but got I
			//IL_0457: Expected Obj, but got I4
			//IL_0430: Expected I4, but got I8
			//IL_043b: Expected Obj, but got Ref
			//IL_0489: Expected Obj, but got I
			//IL_0492: Invalid comparison between VT and I4
			//IL_03aa: Expected Obj, but got I4
			//IL_03c7: Expected Obj, but got I
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Expected Obj, but got Unknown
			//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f0: Expected Obj, but got Unknown
			//IL_01d3: Expected Obj, but got I
			//IL_021a: Expected Obj, but got I
			//IL_0230: Expected Obj, but got I
			//IL_024a: Expected Obj, but got I4
			//IL_0343: Invalid comparison between VT and I4
			SettingsButtonClickHandler settingsButtonClickHandler = _003C_003E4__this;
			UniTask<SettingsPopup>.Awaiter awaiter;
			nint num;
			UniTask<SettingsPopup>.Awaiter awaiter2;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Buttons.SettingsButtonClickHandler+<OpenSettings>d__6)+30]");
				num = 0;
				_003C_003Eu__1 = (UniTask<SettingsPopup>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				awaiter2 = (UniTask<SettingsPopup>.Awaiter)0;
				goto IL_04c4;
			}
			IUIService uiFactory = settingsButtonClickHandler.uiFactory;
			nint num2 = 0;
			nint num3 = (nint)uiFactory;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v5 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0119;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v5 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
			object obj = 0;
			int num4 = 0;
			while (true)
			{
				object obj2 = num4 + num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v427 @ r8_v5+v307 @ rax_v45*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				num4++;
				int num5 = num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v5 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
				if ((nint)num5 < (nint)0)
				{
					continue;
				}
				goto IL_0119;
			}
			object obj3 = num4 + num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v427 @ r8_v5+8+v429 @ rdx_v23*8]");
			nint num6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rsi_v5 (Il2CppMethodInfo)+50]");
			object obj4 = num6 + 0;
			object obj5 = obj4 + 19;
			object obj6 = obj5 << 4;
			object obj7 = obj6 + num3;
			goto IL_0138;
			IL_04c4:
			SettingsPopup result = awaiter.GetResult();
			if (!((UIPopup)result).IsOpen__BackingField)
			{
				result.Show();
			}
			_003C_003E1__state = -2;
			object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
			return;
			IL_0119:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rsi_v5 (Il2CppMethodInfo)+50]");
			obj = 0;
			goto IL_0138;
			IL_0138:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v446 @ rax_v15+8] (should have been resolved before IL gen)");
			UniTask<SettingsPopup>.Awaiter awaiter3 = (UniTask<SettingsPopup>.Awaiter)cancellationToken;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
			nint num7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v480 @ rcx_v17 (Il2CppMethodInfo)+38]");
			object obj9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v480 @ rcx_v17 (Il2CppMethodInfo)+38]");
			bool flag = (nint)0 != 0;
			UniTask<SettingsPopup>.Awaiter awaiter5 = default;
			UniTask<SettingsPopup>.Awaiter awaiter4 = awaiter5;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				awaiter4 = awaiter5;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rax_v20+18]");
			object obj10 = 0;
			bool flag2 = awaiter4 == (UniTask<SettingsPopup>.Awaiter)(object)0;
			nint num8 = 0;
			IntPtr intPtr = default;
			num = intPtr;
			awaiter = awaiter5;
			awaiter2 = awaiter4;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ rcx_v18+38]");
				object obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ rcx_v18+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v507 @ rax_v22+28]");
				object obj12 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ rax_v24+12D]");
				object obj13 = (nint)0 & (nint)1;
				bool flag3 = obj13 == null;
				object obj14 = !flag3;
				if (obj14 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj15 = default;
				bool flag4 = obj15 != null;
				awaiter3 = awaiter4;
				num8 = intPtr;
				num = intPtr;
				awaiter = awaiter5;
				awaiter2 = awaiter4;
				if (!flag4)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter5;
					nint num9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v287 @ rdi_v7 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v287 @ rdi_v7 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
					}
					if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003COpenSettings_003Ed__6>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003COpenSettings_003Ed__6, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num10 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
					return;
				}
			}
			goto IL_04c4;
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

	private CubequadButton button;

	private IUIService uiFactory;

	private void Construct(IUIService uiFactory)
	{
		this.uiFactory = uiFactory;
	}

	private unsafe void Awake()
	{
		CubequadButton component = GetComponent<CubequadButton>();
		button = component;
		Action action = ButtonOnOnClickUp;
		action._002Ector(this, (nint)__ldftn(SettingsButtonClickHandler.ButtonOnOnClickUp));
		button.OnClickUp += action;
	}

	private void OnDestroy()
	{
		Action value = ButtonOnOnClickUp;
		button.OnClickUp -= value;
	}

	private void ButtonOnOnClickUp()
	{
		CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003COpenSettings_003Ed__6 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private UniTaskVoid OpenSettings(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003COpenSettings_003Ed__6 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}
}
