using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.UI.Buttons;
using GameScripts.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Settings;

public class SendBugReportButtonClickHandler : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CSendReportAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public SendBugReportButtonClickHandler _003C_003E4__this;

		public string noteText;

		public CancellationToken cancellationToken;

		private UniTask<string>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private unsafe void MoveNext()
		{
			//IL_002c: Expected VT, but got Ref
			//IL_0251: Expected VT, but got I
			//IL_025c: Expected VT, but got I4
			//IL_0271: Expected I4, but got I8
			//IL_0284: Expected VT, but got I4
			//IL_03fe: Expected VT, but got I4
			//IL_040d: Expected I4, but got I8
			//IL_0416: Expected VT, but got I4
			//IL_0063: Expected VT, but got Obj
			//IL_0918: Expected Obj, but got Ref
			//IL_0075: Expected native int or pointer, but got Obj
			//IL_0082: Expected native int or pointer, but got Obj
			//IL_008c: Invalid comparison between VT and I4
			//IL_055c: Expected VT, but got Obj
			//IL_056c: Expected VT, but got I
			//IL_0442: Expected VT, but got Ref
			//IL_0587: Expected Obj, but got I
			//IL_05ce: Expected Obj, but got I
			//IL_05f5: Expected VT, but got I
			//IL_045e: Expected I, but got Obj
			//IL_046e: Expected Obj, but got I
			//IL_048f: Expected VT, but got Obj
			//IL_0613: Expected Obj, but got I
			//IL_065a: Expected Obj, but got I
			//IL_0670: Expected Obj, but got I
			//IL_068a: Expected Obj, but got I4
			//IL_08d3: Invalid comparison between VT and I4
			//IL_0115: Expected Obj, but got I
			//IL_013c: Expected VT, but got I
			//IL_06d3: Expected VT, but got I
			//IL_04da: Invalid comparison between F4 and I4
			//IL_015b: Expected Obj, but got I
			//IL_0186: Expected VT, but got I
			//IL_06fe: Expected VT, but got I
			//IL_04fc: Expected Obj, but got F4
			//IL_0743: Invalid comparison between VT and I4
			//IL_01ac: Expected Obj, but got I
			//IL_01c6: Expected VT, but got I
			//IL_0784: Invalid comparison between VT and I4
			//IL_0979: Expected I4, but got I8
			//IL_0984: Expected Obj, but got Ref
			//IL_036b: Invalid comparison between VT and I4
			//IL_0208: Expected VT, but got I
			//IL_023c: Expected VT, but got I
			SendBugReportButtonClickHandler sendBugReportButtonClickHandler = _003C_003E4__this;
			if (_003C_003E1__state > 1)
			{
				bool flag = (object)_003C_003E4__this == null;
				_003CSendReportAsync_003Ed__10 obj = (_003CSendReportAsync_003Ed__10)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (flag)
				{
					throw new NullReferenceException();
				}
				sendBugReportButtonClickHandler.isSending = true;
				bool flag2 = (object)_003C_003E4__this == null;
				obj = (_003CSendReportAsync_003Ed__10)_003C_003E4__this;
				if (flag2)
				{
					throw new NullReferenceException();
				}
				obj = (_003CSendReportAsync_003Ed__10)((_003CSendReportAsync_003Ed__10*)(nint)sendBugReportButtonClickHandler)->cancellationToken;
				if (((_003CSendReportAsync_003Ed__10*)(nint)sendBugReportButtonClickHandler)->cancellationToken == (CancellationToken)(object)0)
				{
					throw new NullReferenceException();
				}
				int num = obj._003C_003E1__state;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v434 @ rdx_v45 (System.Int32)+480] (should have been resolved before IL gen)");
				if ((object)_003C_003E4__this == null)
				{
					throw new NullReferenceException();
				}
				UIPanel status = sendBugReportButtonClickHandler.status;
				if ((object)sendBugReportButtonClickHandler.status == null)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdi_v28 (GameScripts.UI.Common.UIPanel)+48]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdi_v28 (GameScripts.UI.Common.UIPanel)+98]");
				bool flag3 = (nint)0 == 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdi_v28 (GameScripts.UI.Common.UIPanel)+98]");
				obj = (_003CSendReportAsync_003Ed__10)0;
				if (flag3)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdi_v28 (GameScripts.UI.Common.UIPanel)+98]");
				string localizedString = ((LocalizedString)0).GetLocalizedString();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdi_v28 (GameScripts.UI.Common.UIPanel)+48]");
				bool flag4 = (nint)0 == 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdi_v28 (GameScripts.UI.Common.UIPanel)+98]");
				obj = (_003CSendReportAsync_003Ed__10)0;
				if (flag4)
				{
					throw new NullReferenceException();
				}
				object obj3 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1156 @ r8_v40+530]");
				Tween tween = (Tween)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1156 @ r8_v40+530] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdi_v28 (GameScripts.UI.Common.UIPanel)+48]");
				obj = (_003CSendReportAsync_003Ed__10)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdi_v28 (GameScripts.UI.Common.UIPanel)+48]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				int num2 = obj._003C_003E1__state;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1222 @ r8_v42 (System.Int32)+2A8]");
				UniTask.Awaiter awaiter = (UniTask.Awaiter)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1222 @ r8_v42 (System.Int32)+2A0] (should have been resolved before IL gen)");
				_ = 1;
				((UIPanel)sendBugReportButtonClickHandler.status).ShowRoot();
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdi_v28 (GameScripts.UI.Common.UIPanel)+50]");
				UniTask<string>.Awaiter awaiter2 = (UniTask<string>.Awaiter)0;
			}
			object obj4 = default;
			UniTask<string>.Awaiter awaiter4;
			UniTask<string>.Awaiter awaiter5;
			UniTask.Awaiter awaiter7 = default;
			UIPanel uIPanel = default;
			UIPanel uIPanel2;
			if (obj4 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rcx_v1 (GameScripts.UI.Windows.Settings.SendBugReportButtonClickHandler+<SendReportAsync>d__10)+38]");
				UniTask.Awaiter awaiter3 = (UniTask.Awaiter)0;
				_003C_003Eu__1 = (UniTask<string>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter4 = _003C_003Eu__1;
				awaiter5 = (UniTask<string>.Awaiter)0;
			}
			else
			{
				UniTask.Awaiter awaiter3;
				if ((nint)obj4 == 1)
				{
					UniTask.Awaiter awaiter6 = _003C_003Eu__2;
					_003C_003Eu__2 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter3 = (UniTask.Awaiter)0;
					awaiter7 = _003C_003Eu__2;
					goto IL_08f7;
				}
				if ((object)uIPanel == null)
				{
					throw new NullReferenceException();
				}
				uIPanel2 = (UIPanel)(object)noteText;
				if (uIPanel.fade == null)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180016690");
				object obj5 = default;
				awaiter5 = (UniTask<string>.Awaiter)obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v886 @ rax_v49+10]");
				awaiter3 = (UniTask.Awaiter)0;
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1126 @ rcx_v36 (Il2CppMethodInfo)+38]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1126 @ rcx_v36 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v412 @ rax_v52+18]");
				object obj7 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdi_v28 (GameScripts.UI.Common.UIPanel)+50]");
				bool flag5 = (nint)0 == 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdi_v28 (GameScripts.UI.Common.UIPanel)+50]");
				awaiter4 = (UniTask<string>.Awaiter)0;
				if (!flag5)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v376 @ rcx_v37+38]");
					object obj8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v376 @ rcx_v37+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1262 @ rax_v54+28]");
					object obj9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1289 @ rax_v56+12D]");
					object obj10 = (nint)0 & (nint)1;
					bool flag6 = obj10 == null;
					object obj11 = !flag6;
					if (obj11 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj12 = default;
					bool flag7 = obj12 != null;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdi_v28 (GameScripts.UI.Common.UIPanel)+50]");
					awaiter4 = (UniTask<string>.Awaiter)0;
					if (!flag7)
					{
						_003C_003E1__state = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdi_v28 (GameScripts.UI.Common.UIPanel)+50]");
						_003C_003Eu__1 = (UniTask<string>.Awaiter)0;
						nint num4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v324 @ rdi_v8 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CSendReportAsync_003Ed__10>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CSendReportAsync_003Ed__10, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						if (_003C_003Et__builder != (AsyncUniTaskVoidMethodBuilder)(object)0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							nint num5 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180614410");
							return;
						}
						throw new NullReferenceException();
					}
				}
			}
			string result = awaiter4.GetResult();
			if ((object)uIPanel != null)
			{
				Tween tween = uIPanel.fade;
				if (uIPanel.fade != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180016760");
					bool flag8 = awaiter7 == (UniTask.Awaiter)(object)0;
					UniTask.Awaiter awaiter6 = (UniTask.Awaiter)awaiter5;
					UniTask.Awaiter awaiter = awaiter7;
					if (!flag8)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
						object obj13 = default;
						bool flag9 = obj13 != null;
						awaiter6 = (UniTask.Awaiter)awaiter5;
						awaiter = awaiter7;
						if (!flag9)
						{
							_003C_003E1__state = 1;
							_003C_003Eu__2 = awaiter7;
							nint num6 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1228 @ rdi_v3 (Il2CppMethodInfo)+38]");
							if ((nint)0 == 0)
							{
							}
							if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
							{
								Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CSendReportAsync_003Ed__10>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CSendReportAsync_003Ed__10, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180614410");
							return;
						}
					}
					goto IL_08f7;
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
			IL_08f7:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			bool flag10 = (object)uIPanel == null;
			uIPanel2 = (UIPanel)(&awaiter7);
			if (!flag10)
			{
				_ = 1;
				bool flag11 = (object)uIPanel == null;
				_003CSendReportAsync_003Ed__10 obj = (_003CSendReportAsync_003Ed__10)(&awaiter7);
				if (!flag11)
				{
					nint num7 = (nint)typeof(string);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v982 @ rax_v40 (Il2CppClass<System.String>)+98]");
					object text = 0;
					bool flag12 = (object)uIPanel.canvasGroup == null;
					obj = (_003CSendReportAsync_003Ed__10)uIPanel.canvasGroup;
					if (!flag12)
					{
						((TMP_InputField)(object)uIPanel.canvasGroup).text = (string)text;
						if ((object)uIPanel != null)
						{
							if (uIPanel.fadeDuration != 0f)
							{
								((BugReportStatusView)uIPanel.fadeDuration).ShowSent();
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180614410");
								_003C_003E1__state = -2;
								object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
								return;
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

	private TMP_InputField note;

	private BugReportStatusView status;

	private IBugReportService bugReportService;

	private bool isSending;

	private bool wasSent;

	private void Construct(IBugReportService bugReportService)
	{
		this.bugReportService = bugReportService;
	}

	private void OnEnable()
	{
		//IL_00cf: Expected I, but got Obj
		//IL_00df: Expected Obj, but got I
		//IL_00ef: Expected Obj, but got I
		//IL_00ae: Expected I, but got Obj
		object obj = default;
		while (true)
		{
			Action value = SendReport;
			button.OnClickUp += value;
			Action value2 = ExplainWhyInactive;
			button.OnClickUpInactive += value2;
			wasSent = false;
			bool flag = isSending;
			IBugReportService bugReportService = null;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				if (obj != null)
				{
					CubequadButton cubequadButton = button;
					nint num = (nint)cubequadButton;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v202 @ rdx_v10 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+470] (should have been resolved before IL gen)");
				}
			}
			CubequadButton cubequadButton2 = button;
			nint num2 = (nint)cubequadButton2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ rdx_v7 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ rdx_v7 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+488]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v152 @ rax_v11 (should have been resolved before IL gen)");
		}
	}

	private void OnDisable()
	{
		Action value = SendReport;
		button.OnClickUp -= value;
		Action value2 = ExplainWhyInactive;
		button.OnClickUpInactive -= value2;
	}

	private void SendReport()
	{
		_ = 0;
		CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CSendReportAsync_003Ed__10 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private UniTaskVoid SendReportAsync(string noteText, CancellationToken cancellationToken)
	{
		//IL_003a: Expected VT, but got I4
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CSendReportAsync_003Ed__10 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private void ExplainWhyInactive()
	{
		//IL_007a: Expected Obj, but got I
		//IL_0090: Expected Obj, but got I
		//IL_00bb: Expected Obj, but got I
		if (isSending)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj != null)
		{
			if (wasSent)
			{
				status.ShowSent();
			}
			return;
		}
		UIPanel uIPanel = status;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rbx_v4 (GameScripts.UI.Common.UIPanel)+48]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rbx_v4 (GameScripts.UI.Common.UIPanel)+B0]");
		string localizedString = ((LocalizedString)0).GetLocalizedString();
		object obj3 = obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v225 @ r8_v4+530] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rbx_v4 (GameScripts.UI.Common.UIPanel)+48]");
		object obj4 = 0;
		object obj5 = obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v227 @ r8_v6+2A0] (should have been resolved before IL gen)");
		_ = 1;
		uIPanel.ShowRoot();
		_ = 0;
	}
}
