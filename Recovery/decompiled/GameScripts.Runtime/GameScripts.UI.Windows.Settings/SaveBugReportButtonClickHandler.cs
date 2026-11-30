using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.UI.Buttons;
using GameScripts.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Settings;

public class SaveBugReportButtonClickHandler : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CSaveReportAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public SaveBugReportButtonClickHandler _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask<string>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_07ec: Expected Obj, but got Ref
			//IL_01b3: Expected Obj, but got I
			//IL_01be: Expected VT, but got I4
			//IL_01d3: Expected I4, but got I8
			//IL_01e6: Expected VT, but got I4
			//IL_0859: Expected VT, but got Ref
			//IL_01f8: Expected Obj, but got F4
			//IL_0206: Invalid comparison between F4 and I4
			//IL_0214: Expected VT, but got Ref
			//IL_0076: Expected I, but got Obj
			//IL_03aa: Expected VT, but got Obj
			//IL_03ba: Expected Obj, but got I
			//IL_0233: Expected Obj, but got I
			//IL_025a: Expected VT, but got I
			//IL_03d5: Expected Obj, but got I
			//IL_041c: Expected Obj, but got I
			//IL_0425: Invalid comparison between VT and I4
			//IL_0279: Expected Obj, but got I
			//IL_02a4: Expected VT, but got I
			//IL_00df: Expected Obj, but got I
			//IL_0716: Expected Obj, but got I
			//IL_0451: Expected Obj, but got I
			//IL_02d4: Expected VT, but got I
			//IL_0115: Expected Obj, but got I
			//IL_0498: Expected Obj, but got I
			//IL_04ae: Expected Obj, but got I
			//IL_04c8: Expected Obj, but got I4
			//IL_0301: Expected Obj, but got VT
			//IL_031f: Expected Obj, but got F4
			//IL_0160: Expected Obj, but got I
			//IL_016d: Expected I, but got Obj
			//IL_0588: Invalid comparison between VT and I4
			//IL_089c: Expected I4, but got I8
			//IL_08a7: Expected Obj, but got Ref
			//IL_05d6: Invalid comparison between VT and I4
			//IL_0578: Expected I, but got Obj
			//IL_06f6: Expected I, but got Obj
			//IL_068b: Expected Obj, but got VT
			SaveBugReportButtonClickHandler saveBugReportButtonClickHandler = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			UIPanel uIPanel = (UIPanel)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			if (!flag)
			{
				bool flag2 = (object)_003C_003E4__this == null;
				SaveBugReportButtonClickHandler saveBugReportButtonClickHandler2 = _003C_003E4__this;
				if (flag2)
				{
					throw new NullReferenceException();
				}
				saveBugReportButtonClickHandler2 = (SaveBugReportButtonClickHandler)(object)saveBugReportButtonClickHandler.button;
				if ((object)saveBugReportButtonClickHandler.button == null)
				{
					throw new NullReferenceException();
				}
				nint num = (nint)saveBugReportButtonClickHandler2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v193 @ rdx_v39 (Il2CppClass<GameScripts.UI.Windows.Settings.SaveBugReportButtonClickHandler>)+480] (should have been resolved before IL gen)");
				if ((object)_003C_003E4__this == null)
				{
					throw new NullReferenceException();
				}
				UIPanel status = saveBugReportButtonClickHandler.status;
				if ((object)saveBugReportButtonClickHandler.status == null)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v26 (GameScripts.UI.Common.UIPanel)+48]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v26 (GameScripts.UI.Common.UIPanel)+80]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v26 (GameScripts.UI.Common.UIPanel)+80]");
					saveBugReportButtonClickHandler2 = (SaveBugReportButtonClickHandler)0;
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v26 (GameScripts.UI.Common.UIPanel)+80]");
				string localizedString = ((LocalizedString)0).GetLocalizedString();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v26 (GameScripts.UI.Common.UIPanel)+48]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				object obj2 = obj;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1032 @ r8_v36+530] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v26 (GameScripts.UI.Common.UIPanel)+48]");
				LocalizedString localizedString2 = (LocalizedString)0;
				nint num2 = (nint)localizedString2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1042 @ r8_v38 (Il2CppClass<UnityEngine.Localization.LocalizedString>)+2A0] (should have been resolved before IL gen)");
				_ = 1;
				((UIPanel)saveBugReportButtonClickHandler.status).ShowRoot();
				_ = 0;
				uIPanel = saveBugReportButtonClickHandler.status;
			}
			object obj3 = default;
			UniTask<string>.Awaiter awaiter;
			UIPanel uIPanel2 = default;
			if (obj3 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rcx_v1 (GameScripts.UI.Windows.Settings.SaveBugReportButtonClickHandler+<SaveReportAsync>d__8)+30]");
				object obj4 = 0;
				_003C_003Eu__1 = (UniTask<string>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				UniTask<string>.Awaiter awaiter2 = (UniTask<string>.Awaiter)0;
			}
			else
			{
				if ((object)uIPanel2 == null)
				{
					throw new NullReferenceException();
				}
				uIPanel = (UIPanel)(object)uIPanel2.canvasGroup;
				if ((object)uIPanel2.canvasGroup == null)
				{
					throw new NullReferenceException();
				}
				if (uIPanel2.fade == null)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180016690");
				object obj5 = default;
				UniTask<string>.Awaiter awaiter2 = (UniTask<string>.Awaiter)obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v793 @ rax_v22+10]");
				object obj4 = 0;
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1019 @ rcx_v17 (Il2CppMethodInfo)+38]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1019 @ rcx_v17 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v357 @ rax_v25+18]");
				object obj7 = 0;
				UniTask<string>.Awaiter awaiter3 = default;
				bool flag3 = awaiter3 == (UniTask<string>.Awaiter)(object)0;
				awaiter = awaiter3;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v321 @ rcx_v18+38]");
					object obj8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v321 @ rcx_v18+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1067 @ rax_v27+28]");
					object obj9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1081 @ rax_v29+12D]");
					object obj10 = (nint)0 & (nint)1;
					bool flag4 = obj10 == null;
					object obj11 = !flag4;
					if (obj11 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj12 = default;
					bool flag5 = obj12 != null;
					awaiter = awaiter3;
					if (!flag5)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter3;
						nint num4 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
						nint num5 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v269 @ rdi_v8 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							num4 = (nint)typeof(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner);
						}
						bool flag6 = _003C_003Et__builder != (AsyncUniTaskVoidMethodBuilder)(object)0;
						ref _003CSaveReportAsync_003Ed__8 reference = ref *(_003CSaveReportAsync_003Ed__8*)num4;
						if (!flag6)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CSaveReportAsync_003Ed__8>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CSaveReportAsync_003Ed__8, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
							reference = ref this;
						}
						if (_003C_003Et__builder != (AsyncUniTaskVoidMethodBuilder)(object)0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							nint num6 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
							if (0 < 0)
							{
								bool flag7 = (object)uIPanel2 == null;
								reference = ref *(_003CSaveReportAsync_003Ed__8*)uIPanel2;
								if (flag7)
								{
									throw new NullReferenceException();
								}
								reference = ref *(_003CSaveReportAsync_003Ed__8*)uIPanel2.root;
								if ((object)uIPanel2.root == null)
								{
									throw new NullReferenceException();
								}
								object obj13 = reference;
								Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1305 @ rdx_v21+470] (should have been resolved before IL gen)");
							}
							return;
						}
						throw new NullReferenceException();
					}
				}
			}
			string result = awaiter.GetResult();
			bool flag8 = (object)uIPanel2 == null;
			UniTask<string>.Awaiter awaiter4 = (UniTask<string>.Awaiter)(&awaiter);
			if (!flag8)
			{
				UIPanel uIPanel3 = (UIPanel)uIPanel2.fadeDuration;
				bool flag9 = uIPanel2.fadeDuration == 0f;
				awaiter4 = (UniTask<string>.Awaiter)(&awaiter);
				if (!flag9)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v607 @ rdi_v4 (GameScripts.UI.Common.UIPanel)+48]");
					object obj14 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v607 @ rdi_v4 (GameScripts.UI.Common.UIPanel)+88]");
					bool flag10 = (nint)0 == 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v607 @ rdi_v4 (GameScripts.UI.Common.UIPanel)+88]");
					awaiter4 = (UniTask<string>.Awaiter)0;
					if (!flag10)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v607 @ rdi_v4 (GameScripts.UI.Common.UIPanel)+88]");
						string localizedString3 = ((LocalizedString)0).GetLocalizedString();
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v607 @ rdi_v4 (GameScripts.UI.Common.UIPanel)+48]");
						bool flag11 = (nint)0 == 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v607 @ rdi_v4 (GameScripts.UI.Common.UIPanel)+88]");
						awaiter4 = (UniTask<string>.Awaiter)0;
						if (!flag11)
						{
							object obj15 = obj14;
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1046 @ r8_v3+530] (should have been resolved before IL gen)");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v607 @ rdi_v4 (GameScripts.UI.Common.UIPanel)+48]");
							awaiter4 = (UniTask<string>.Awaiter)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v607 @ rdi_v4 (GameScripts.UI.Common.UIPanel)+48]");
							if ((nint)0 != 0)
							{
								object obj16 = awaiter4;
								Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1061 @ r8_v5+2A0] (should have been resolved before IL gen)");
								_ = 1;
								((UIPanel)uIPanel2.fadeDuration).ShowRoot();
								_ = 0;
								if (4294967295L < 0L)
								{
									bool flag12 = (object)uIPanel2 == null;
									uIPanel = uIPanel2;
									if (flag12)
									{
										throw new NullReferenceException();
									}
									uIPanel = (UIPanel)(object)uIPanel2.root;
									if ((object)uIPanel2.root == null)
									{
										throw new NullReferenceException();
									}
									nint num7 = (nint)uIPanel;
									Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1195 @ rdx_v10 (Il2CppClass<GameScripts.UI.Common.UIPanel>)+470] (should have been resolved before IL gen)");
								}
								_003C_003E1__state = -2;
								object obj17 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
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

	private void Construct(IBugReportService bugReportService)
	{
		this.bugReportService = bugReportService;
	}

	private void OnEnable()
	{
		Action value = SaveReport;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = SaveReport;
		button.OnClickUp -= value;
	}

	private void SaveReport()
	{
		CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CSaveReportAsync_003Ed__8 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private UniTaskVoid SaveReportAsync(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CSaveReportAsync_003Ed__8 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}
}
