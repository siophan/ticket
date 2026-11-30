using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.UI.Popups;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Buttons;

public class QuitGameButtonClickHandler : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CAskToQuit_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public QuitGameButtonClickHandler _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask<ConfirmPopup>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_00e9: Expected Obj, but got I
			//IL_0015: Expected Obj, but got I
			//IL_0020: Expected VT, but got I4
			//IL_0035: Expected I4, but got I8
			//IL_0048: Expected VT, but got I4
			//IL_018e: Expected Obj, but got I
			//IL_0134: Expected Obj, but got I
			//IL_005e: Expected Obj, but got I
			//IL_01cd: Expected Obj, but got I
			//IL_046f: Expected Obj, but got I4
			//IL_0078: Expected Obj, but got I
			//IL_04a1: Expected Obj, but got I
			//IL_04aa: Invalid comparison between VT and I4
			//IL_03eb: Expected Obj, but got I4
			//IL_0408: Expected Obj, but got I
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			//IL_0416: Expected Obj, but got Unknown
			//IL_00be: Expected I4, but got I8
			//IL_00c9: Expected Obj, but got Ref
			//IL_0224: Expected Obj, but got I
			//IL_026b: Expected Obj, but got I
			//IL_0281: Expected Obj, but got I
			//IL_029b: Expected Obj, but got I4
			//IL_0384: Invalid comparison between VT and I4
			object obj = _003C_003E4__this;
			UniTask<ConfirmPopup>.Awaiter awaiter;
			object obj2;
			UniTask<ConfirmPopup>.Awaiter awaiter2;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Buttons.QuitGameButtonClickHandler+<AskToQuit>d__10)+30]");
				obj2 = 0;
				_003C_003Eu__1 = (UniTask<ConfirmPopup>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				awaiter2 = (UniTask<ConfirmPopup>.Awaiter)0;
				goto IL_04d6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rdi_v1 (System.Object)+38]");
			object obj3 = 0;
			nint num = 0;
			object obj4 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v8+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0174;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v8+90]");
			object obj5 = 0;
			int num2 = 0;
			while (true)
			{
				object obj6 = num2 + num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v501 @ r8_v10+v342 @ rax_v54*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				num2++;
				int num3 = num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v8+126]");
				if ((nint)num3 < (nint)0)
				{
					continue;
				}
				goto IL_0174;
			}
			object obj7 = num2 + num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v501 @ r8_v10+8+v503 @ rdx_v28*8]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ r14_v9 (Il2CppMethodInfo)+50]");
			object obj8 = num4 + 0;
			object obj9 = obj8 + 19;
			object obj10 = obj9 << 4;
			object obj11 = obj10 + obj4;
			goto IL_0193;
			IL_04d6:
			ConfirmPopup result = awaiter.GetResult();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rdi_v1 (System.Object)+28]");
			string localizedString = ((LocalizedString)0).GetLocalizedString();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rdi_v1 (System.Object)+30]");
			string localizedString2 = ((LocalizedString)0).GetLocalizedString();
			Action onConfirmed = ((QuitGameButtonClickHandler)obj).Quit;
			result.Ask(localizedString, localizedString2, onConfirmed);
			_003C_003E1__state = -2;
			object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
			return;
			IL_0174:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ r14_v9 (Il2CppMethodInfo)+50]");
			obj5 = 0;
			goto IL_0193;
			IL_0193:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v520 @ rax_v24+8] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v596 @ rcx_v22 (Il2CppMethodInfo)+38]");
			object obj13 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v596 @ rcx_v22 (Il2CppMethodInfo)+38]");
			bool flag = (nint)0 != 0;
			UniTask<ConfirmPopup>.Awaiter awaiter4 = default;
			UniTask<ConfirmPopup>.Awaiter awaiter3 = awaiter4;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				awaiter3 = awaiter4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ rax_v29+18]");
			object obj14 = 0;
			bool flag2 = awaiter3 == (UniTask<ConfirmPopup>.Awaiter)(object)0;
			object obj15 = default;
			obj2 = obj15;
			awaiter = awaiter4;
			awaiter2 = awaiter3;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rcx_v23+38]");
				object obj16 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rcx_v23+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v663 @ rax_v31+28]");
				object obj17 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v679 @ rax_v33+12D]");
				object obj18 = (nint)0 & (nint)1;
				bool flag3 = obj18 == null;
				object obj19 = !flag3;
				if (obj19 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj20 = default;
				bool flag4 = obj20 != null;
				obj2 = obj15;
				awaiter = awaiter4;
				awaiter2 = awaiter3;
				if (!flag4)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter4;
					nint num6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v643 @ rdi_v8 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v643 @ rdi_v8 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
					}
					if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CAskToQuit_003Ed__10>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CAskToQuit_003Ed__10, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					nint num7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
					return;
				}
			}
			goto IL_04d6;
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

	private BaseButton button;

	private LocalizedString questionTitle;

	private LocalizedString questionMessage;

	private IUIService uiService;

	private IAnalyticsService analyticsService;

	private UIElementId questionPopupId;

	private void Construct(IUIService uiService, IAnalyticsService analyticsService, IConfigsProvider configsProvider)
	{
		this.uiService = uiService;
		this.analyticsService = analyticsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
		object obj = default;
		bool flag = obj != null;
		UIElementId uIElementId = UIElementId.DemoQuitPopup;
		if (!flag)
		{
			uIElementId = UIElementId.ConfirmPopup;
		}
		questionPopupId = uIElementId;
	}

	private void OnEnable()
	{
		Action value = OnClick;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = OnClick;
		button.OnClickUp -= value;
	}

	private void OnClick()
	{
		CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CAskToQuit_003Ed__10 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private UniTaskVoid AskToQuit(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CAskToQuit_003Ed__10 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private void Quit()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Application.Quit();
	}

	public QuitGameButtonClickHandler()
	{
		LocalizedString localizedString = new LocalizedString();
		questionTitle = localizedString;
		questionMessage = new LocalizedString();
		base._002Ector();
	}
}
