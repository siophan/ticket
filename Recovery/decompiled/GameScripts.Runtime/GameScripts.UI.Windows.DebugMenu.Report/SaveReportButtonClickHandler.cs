using System;
using System.IO;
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

namespace GameScripts.UI.Windows.DebugMenu.Report;

public class SaveReportButtonClickHandler : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CSaveReportAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public SaveReportButtonClickHandler _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask<string>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0946: Expected Obj, but got Ref
			//IL_0212: Expected Obj, but got I
			//IL_021d: Expected VT, but got I4
			//IL_0232: Expected I4, but got I8
			//IL_0245: Expected VT, but got I4
			//IL_09bc: Expected VT, but got Ref
			//IL_0257: Expected Obj, but got F4
			//IL_0071: Expected I, but got Obj
			//IL_0277: Invalid comparison between F4 and I4
			//IL_0285: Expected VT, but got Obj
			//IL_038c: Expected VT, but got Obj
			//IL_039c: Expected Obj, but got I
			//IL_03b7: Expected Obj, but got I
			//IL_03fe: Expected Obj, but got I
			//IL_0407: Invalid comparison between VT and I4
			//IL_0423: Expected I, but got Obj
			//IL_098a: Expected VT, but got Obj
			//IL_00d9: Expected Obj, but got I
			//IL_0441: Expected Obj, but got I
			//IL_02b5: Expected I, but got Obj
			//IL_010f: Expected Obj, but got I
			//IL_0124: Expected Obj, but got I
			//IL_0488: Expected Obj, but got I
			//IL_049e: Expected Obj, but got I
			//IL_04b8: Expected Obj, but got I4
			//IL_0509: Expected I, but got VT
			//IL_02cb: Expected I, but got Obj
			//IL_0151: Expected I, but got Obj
			//IL_0161: Expected Obj, but got I
			//IL_017b: Expected Obj, but got I
			//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06dc: Expected VT, but got Unknown
			//IL_02fa: Expected I, but got Obj
			//IL_01a8: Expected I, but got Obj
			//IL_0588: Invalid comparison between VT and I4
			//IL_0716: Expected Obj, but got I
			//IL_072b: Expected VT, but got I
			//IL_05d6: Invalid comparison between VT and I4
			//IL_0578: Expected I, but got Obj
			//IL_0758: Expected Obj, but got VT
			//IL_079f: Expected Obj, but got I
			//IL_07b7: Expected Obj, but got F4
			//IL_0a2f: Expected I4, but got I8
			//IL_0a3a: Expected Obj, but got Ref
			//IL_068b: Expected Obj, but got VT
			//IL_0818: Expected I, but got Obj
			SaveReportButtonClickHandler saveReportButtonClickHandler = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			UIPanel uIPanel = (UIPanel)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			if (!flag)
			{
				bool flag2 = (object)_003C_003E4__this == null;
				SaveReportButtonClickHandler saveReportButtonClickHandler2 = _003C_003E4__this;
				if (flag2)
				{
					ref _003CSaveReportAsync_003Ed__8 reference = ref *(_003CSaveReportAsync_003Ed__8*)saveReportButtonClickHandler2;
					throw new NullReferenceException();
				}
				saveReportButtonClickHandler2 = (SaveReportButtonClickHandler)(object)saveReportButtonClickHandler.button;
				if ((object)saveReportButtonClickHandler.button == null)
				{
					throw new NullReferenceException();
				}
				nint num = (nint)saveReportButtonClickHandler2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v241 @ rdx_v53 (Il2CppClass<GameScripts.UI.Windows.DebugMenu.Report.SaveReportButtonClickHandler>)+480] (should have been resolved before IL gen)");
				if ((object)_003C_003E4__this == null)
				{
					throw new NullReferenceException();
				}
				UIPanel status = saveReportButtonClickHandler.status;
				if ((object)saveReportButtonClickHandler.status == null)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rdi_v32 (GameScripts.UI.Common.UIPanel)+80]");
				LocalizedString localizedString = (LocalizedString)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rdi_v32 (GameScripts.UI.Common.UIPanel)+80]");
				if ((nint)0 == 0)
				{
					saveReportButtonClickHandler2 = (SaveReportButtonClickHandler)(object)localizedString;
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rdi_v32 (GameScripts.UI.Common.UIPanel)+80]");
				string localizedString2 = ((LocalizedString)0).GetLocalizedString();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rdi_v32 (GameScripts.UI.Common.UIPanel)+48]");
				localizedString = (LocalizedString)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rdi_v32 (GameScripts.UI.Common.UIPanel)+48]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				nint num2 = (nint)localizedString;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1139 @ r8_v40 (Il2CppClass<UnityEngine.Localization.LocalizedString>)+530]");
				Tween tween = (Tween)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1139 @ r8_v40 (Il2CppClass<UnityEngine.Localization.LocalizedString>)+530] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rdi_v32 (GameScripts.UI.Common.UIPanel)+48]");
				localizedString = (LocalizedString)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rdi_v32 (GameScripts.UI.Common.UIPanel)+48]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				nint num3 = (nint)localizedString;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1281 @ r8_v42 (Il2CppClass<UnityEngine.Localization.LocalizedString>)+2A8]");
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1281 @ r8_v42 (Il2CppClass<UnityEngine.Localization.LocalizedString>)+2A0] (should have been resolved before IL gen)");
				((UIPanel)saveReportButtonClickHandler.status).ShowRoot();
				uIPanel = saveReportButtonClickHandler.status;
			}
			object obj = default;
			UniTask<string>.Awaiter awaiter;
			UIPanel uIPanel2 = default;
			if (obj == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v36 @ rcx_v1 (GameScripts.UI.Windows.DebugMenu.Report.SaveReportButtonClickHandler+<SaveReportAsync>d__8)+30]");
				Tween tween2 = (Tween)0;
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
				Tween tween = uIPanel2.fade;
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
				object obj2 = default;
				UniTask<string>.Awaiter awaiter2 = (UniTask<string>.Awaiter)obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v906 @ rax_v83+10]");
				Tween tween2 = (Tween)0;
				nint num5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1126 @ rcx_v48 (Il2CppMethodInfo)+38]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1126 @ rcx_v48 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v416 @ rax_v86+18]");
				object obj4 = 0;
				UniTask<string>.Awaiter awaiter3 = default;
				bool flag3 = awaiter3 == (UniTask<string>.Awaiter)(object)0;
				awaiter = awaiter3;
				nint num4 = (nint)typeof(IBugReportService);
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ rcx_v49+38]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ rcx_v49+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1381 @ rax_v88+28]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1406 @ rax_v90+12D]");
					object obj7 = (nint)0 & (nint)1;
					bool flag4 = obj7 == null;
					object obj8 = !flag4;
					if (obj8 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj9 = default;
					bool flag5 = obj9 != null;
					awaiter = awaiter3;
					tween = tween2;
					num4 = (nint)awaiter3;
					if (!flag5)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter3;
						nint num6 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
						nint num7 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v328 @ rdi_v30 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							num6 = (nint)typeof(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner);
						}
						bool flag6 = _003C_003Et__builder != (AsyncUniTaskVoidMethodBuilder)(object)0;
						ref _003CSaveReportAsync_003Ed__8 reference = ref *(_003CSaveReportAsync_003Ed__8*)num6;
						if (!flag6)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CSaveReportAsync_003Ed__8>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CSaveReportAsync_003Ed__8, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
							reference = ref this;
						}
						if (_003C_003Et__builder != (AsyncUniTaskVoidMethodBuilder)(object)0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							nint num8 = 0;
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
								object obj10 = reference;
								Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1652 @ rdx_v50+470] (should have been resolved before IL gen)");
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
				string fileName = Path.GetFileName(result);
				bool flag9 = uIPanel2.fadeDuration == 0f;
				awaiter4 = (UniTask<string>.Awaiter)result;
				if (flag9)
				{
					throw new NullReferenceException();
				}
				object[] array = new object[1];
				bool flag10 = array == null;
				awaiter4 = (UniTask<string>.Awaiter)typeof(object[]);
				if (!flag10)
				{
					bool flag11 = fileName == null;
					nint num9 = (nint)typeof(object[]);
					if (!flag11)
					{
						nint num10 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						object obj11 = default;
						if (obj11 == null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							LocalizedString localizedString3 = default;
							LocalizedString localizedString = localizedString3;
							throw localizedString3;
						}
						num9 = (nint)fileName;
					}
					if (array.Length > 0)
					{
						array[0] = fileName;
						awaiter4 = (UniTask<string>.Awaiter)(array + 32);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v674 @ rsi_v25 (GameScripts.UI.Common.UIPanel)+88]");
						if ((nint)0 != 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v674 @ rsi_v25 (GameScripts.UI.Common.UIPanel)+88]");
							string localizedString4 = ((LocalizedString)0).GetLocalizedString(array);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v674 @ rsi_v25 (GameScripts.UI.Common.UIPanel)+48]");
							awaiter4 = (UniTask<string>.Awaiter)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v674 @ rsi_v25 (GameScripts.UI.Common.UIPanel)+48]");
							if ((nint)0 != 0)
							{
								object obj12 = awaiter4;
								Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1576 @ r8_v26+530] (should have been resolved before IL gen)");
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v674 @ rsi_v25 (GameScripts.UI.Common.UIPanel)+48]");
								num9 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v674 @ rsi_v25 (GameScripts.UI.Common.UIPanel)+48]");
								if ((nint)0 != 0)
								{
									object obj13 = num9;
									Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1584 @ r8_v28+2A0] (should have been resolved before IL gen)");
									((UIPanel)uIPanel2.fadeDuration).ShowRoot();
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
										nint num11 = (nint)uIPanel;
										Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1654 @ rdx_v36 (Il2CppClass<GameScripts.UI.Common.UIPanel>)+470] (should have been resolved before IL gen)");
									}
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
					throw new IndexOutOfRangeException();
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

	private ReportStatusView status;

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
