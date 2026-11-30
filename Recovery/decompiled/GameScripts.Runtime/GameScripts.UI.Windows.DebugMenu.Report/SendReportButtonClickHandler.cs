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

namespace GameScripts.UI.Windows.DebugMenu.Report;

public class SendReportButtonClickHandler : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CSendReportAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public SendReportButtonClickHandler _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask<string>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private unsafe void MoveNext()
		{
			//IL_0c17: Expected Obj, but got Ref
			//IL_0027: Expected VT, but got Ref
			//IL_0262: Expected VT, but got I
			//IL_026d: Expected VT, but got I4
			//IL_0282: Expected I4, but got I8
			//IL_0295: Expected VT, but got I4
			//IL_02a2: Expected Obj, but got I8
			//IL_0517: Expected VT, but got I4
			//IL_0526: Expected I4, but got I8
			//IL_052f: Expected VT, but got I4
			//IL_053c: Expected Obj, but got I8
			//IL_005e: Expected VT, but got Obj
			//IL_0c83: Expected Obj, but got Ref
			//IL_0070: Expected native int or pointer, but got Obj
			//IL_007d: Expected native int or pointer, but got Obj
			//IL_0087: Invalid comparison between VT and I4
			//IL_0558: Expected Obj, but got F4
			//IL_0566: Invalid comparison between F4 and I4
			//IL_0574: Expected Obj, but got Ref
			//IL_02fb: Expected Obj, but got I
			//IL_06ee: Expected VT, but got Obj
			//IL_06fe: Expected VT, but got I
			//IL_0592: Expected Obj, but got I
			//IL_0719: Expected Obj, but got I
			//IL_0760: Expected Obj, but got I
			//IL_0787: Expected VT, but got I
			//IL_05c8: Expected Obj, but got I
			//IL_05dd: Expected Obj, but got I
			//IL_0127: Expected VT, but got I
			//IL_07a5: Expected Obj, but got I
			//IL_060a: Expected I, but got Obj
			//IL_0624: Expected Obj, but got I
			//IL_07ec: Expected Obj, but got I
			//IL_0802: Expected Obj, but got I
			//IL_081c: Expected Obj, but got I4
			//IL_0c3e: Invalid comparison between VT and I4
			//IL_0146: Expected Obj, but got I
			//IL_015a: Expected VT, but got I
			//IL_0865: Expected VT, but got I
			//IL_0651: Expected I, but got Obj
			//IL_0669: Expected Obj, but got F4
			//IL_019c: Expected Obj, but got I
			//IL_01b6: Expected VT, but got I
			//IL_0890: Expected VT, but got I
			//IL_08ec: Invalid comparison between VT and I4
			//IL_08fd: Expected VT, but got I
			//IL_0d28: Expected I4, but got I8
			//IL_0d33: Expected Obj, but got Ref
			//IL_0a4d: Expected Obj, but got F4
			//IL_01f8: Expected VT, but got I
			//IL_0220: Expected VT, but got I
			//IL_093a: Invalid comparison between VT and I4
			//IL_08dc: Expected I, but got Obj
			//IL_03cf: Invalid comparison between VT and I4
			//IL_092a: Expected VT, but got Ref
			//IL_0456: Expected VT, but got Ref
			//IL_09a5: Expected VT, but got Ref
			//IL_0ac5: Expected I, but got Obj
			//IL_0489: Expected VT, but got Obj
			//IL_09d8: Expected VT, but got Obj
			//IL_049b: Expected native int or pointer, but got Obj
			//IL_04a8: Expected native int or pointer, but got Obj
			//IL_04b2: Invalid comparison between VT and I4
			//IL_09ea: Expected native int or pointer, but got Obj
			//IL_09f7: Expected native int or pointer, but got Obj
			//IL_0a01: Invalid comparison between VT and I4
			SendReportButtonClickHandler sendReportButtonClickHandler = _003C_003E4__this;
			bool flag = _003C_003E1__state <= 1;
			UIPanel uIPanel = (UIPanel)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			if (!flag)
			{
				bool flag2 = (object)_003C_003E4__this == null;
				_003CSendReportAsync_003Ed__9 obj = (_003CSendReportAsync_003Ed__9)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (flag2)
				{
					throw new NullReferenceException();
				}
				sendReportButtonClickHandler.isSending = true;
				bool flag3 = (object)_003C_003E4__this == null;
				obj = (_003CSendReportAsync_003Ed__9)_003C_003E4__this;
				if (flag3)
				{
					throw new NullReferenceException();
				}
				obj = (_003CSendReportAsync_003Ed__9)((_003CSendReportAsync_003Ed__9*)(nint)sendReportButtonClickHandler)->_003C_003Eu__1;
				if (((_003CSendReportAsync_003Ed__9*)(nint)sendReportButtonClickHandler)->_003C_003Eu__1 == (UniTask<string>.Awaiter)(object)0)
				{
					throw new NullReferenceException();
				}
				int num = obj._003C_003E1__state;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v427 @ rdx_v67 (System.Int32)+480] (should have been resolved before IL gen)");
				if ((object)_003C_003E4__this == null)
				{
					throw new NullReferenceException();
				}
				UIPanel status = sendReportButtonClickHandler.status;
				if ((object)sendReportButtonClickHandler.status == null)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v41 (GameScripts.UI.Common.UIPanel)+90]");
				bool flag4 = (nint)0 == 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v41 (GameScripts.UI.Common.UIPanel)+90]");
				obj = (_003CSendReportAsync_003Ed__9)0;
				if (flag4)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v41 (GameScripts.UI.Common.UIPanel)+90]");
				string localizedString = ((LocalizedString)0).GetLocalizedString();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v41 (GameScripts.UI.Common.UIPanel)+48]");
				obj = (_003CSendReportAsync_003Ed__9)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v41 (GameScripts.UI.Common.UIPanel)+48]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				int num2 = obj._003C_003E1__state;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1544 @ r8_v55 (System.Int32)+530]");
				Tween tween = (Tween)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1544 @ r8_v55 (System.Int32)+530] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v41 (GameScripts.UI.Common.UIPanel)+48]");
				obj = (_003CSendReportAsync_003Ed__9)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v41 (GameScripts.UI.Common.UIPanel)+48]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				int num3 = obj._003C_003E1__state;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1649 @ r8_v57 (System.Int32)+2A8]");
				UniTask.Awaiter awaiter = (UniTask.Awaiter)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1649 @ r8_v57 (System.Int32)+2A0] (should have been resolved before IL gen)");
				((UIPanel)sendReportButtonClickHandler.status).ShowRoot();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v41 (GameScripts.UI.Common.UIPanel)+50]");
				UniTask<string>.Awaiter awaiter2 = (UniTask<string>.Awaiter)0;
				uIPanel = sendReportButtonClickHandler.status;
			}
			object obj2 = default;
			UniTask<string>.Awaiter awaiter4;
			UniTask<string>.Awaiter awaiter5;
			UniTask.Awaiter awaiter7 = default;
			UIPanel uIPanel2 = default;
			if (obj2 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v1 (GameScripts.UI.Windows.DebugMenu.Report.SendReportButtonClickHandler+<SendReportAsync>d__9)+30]");
				UniTask.Awaiter awaiter3 = (UniTask.Awaiter)0;
				_003C_003Eu__1 = (UniTask<string>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter4 = _003C_003Eu__1;
				awaiter5 = (UniTask<string>.Awaiter)0;
				obj2 = 4294967295L;
			}
			else
			{
				UniTask.Awaiter awaiter3;
				if ((nint)obj2 == 1)
				{
					UniTask.Awaiter awaiter6 = _003C_003Eu__2;
					_003C_003Eu__2 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter3 = (UniTask.Awaiter)0;
					obj2 = 4294967295L;
					awaiter7 = _003C_003Eu__2;
					goto IL_0c62;
				}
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
				object obj3 = default;
				awaiter5 = (UniTask<string>.Awaiter)obj3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1189 @ rax_v118+10]");
				awaiter3 = (UniTask.Awaiter)0;
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1531 @ rcx_v71 (Il2CppMethodInfo)+38]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1531 @ rcx_v71 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v405 @ rax_v121+18]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v41 (GameScripts.UI.Common.UIPanel)+50]");
				bool flag5 = (nint)0 == 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v41 (GameScripts.UI.Common.UIPanel)+50]");
				awaiter4 = (UniTask<string>.Awaiter)0;
				if (!flag5)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v369 @ rcx_v72+38]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v369 @ rcx_v72+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1766 @ rax_v123+28]");
					object obj7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1793 @ rax_v125+12D]");
					object obj8 = (nint)0 & (nint)1;
					bool flag6 = obj8 == null;
					object obj9 = !flag6;
					if (obj9 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj10 = default;
					bool flag7 = obj10 != null;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v41 (GameScripts.UI.Common.UIPanel)+50]");
					awaiter4 = (UniTask<string>.Awaiter)0;
					if (!flag7)
					{
						_003C_003E1__state = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdi_v41 (GameScripts.UI.Common.UIPanel)+50]");
						_003C_003Eu__1 = (UniTask<string>.Awaiter)0;
						nint num5 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
						nint num6 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ rdi_v39 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							num5 = (nint)typeof(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner);
						}
						bool flag8 = _003C_003Et__builder != (AsyncUniTaskVoidMethodBuilder)(object)0;
						_003CSendReportAsync_003Ed__9 obj = (_003CSendReportAsync_003Ed__9)num5;
						if (!flag8)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CSendReportAsync_003Ed__9>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CSendReportAsync_003Ed__9, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
							obj = (_003CSendReportAsync_003Ed__9)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
						}
						if (_003C_003Et__builder != (AsyncUniTaskVoidMethodBuilder)(object)0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							nint num7 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
							if (0 < 0)
							{
								bool flag9 = (object)uIPanel2 == null;
								obj = (_003CSendReportAsync_003Ed__9)(&awaiter4);
								if (flag9)
								{
									throw new NullReferenceException();
								}
								uIPanel2.IsVisible__BackingField = false;
								bool flag10 = (object)uIPanel2 == null;
								obj = (_003CSendReportAsync_003Ed__9)uIPanel2;
								if (flag10)
								{
									throw new NullReferenceException();
								}
								obj = (_003CSendReportAsync_003Ed__9)((_003CSendReportAsync_003Ed__9*)(nint)uIPanel2)->_003C_003Eu__1;
								if (((_003CSendReportAsync_003Ed__9*)(nint)uIPanel2)->_003C_003Eu__1 == (UniTask<string>.Awaiter)(object)0)
								{
									throw new NullReferenceException();
								}
								int num8 = obj._003C_003E1__state;
								Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2128 @ rdx_v64 (System.Int32)+470] (should have been resolved before IL gen)");
							}
							return;
						}
						throw new NullReferenceException();
					}
				}
			}
			string result = awaiter4.GetResult();
			bool flag11 = (object)uIPanel2 == null;
			uIPanel = uIPanel2;
			if (!flag11)
			{
				Tween tween = uIPanel2.fade;
				CanvasGroup canvasGroup = uIPanel2.canvasGroup;
				bool flag12 = (object)uIPanel2.canvasGroup == null;
				uIPanel = uIPanel2;
				if (!flag12)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v777 @ rdx_v33 (UnityEngine.CanvasGroup)+210]");
					uIPanel = (UIPanel)0;
					if (uIPanel2.fade != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180016760");
						bool flag13 = awaiter7 == (UniTask.Awaiter)(object)0;
						UniTask.Awaiter awaiter6 = (UniTask.Awaiter)awaiter5;
						UniTask.Awaiter awaiter = awaiter7;
						if (!flag13)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
							object obj11 = default;
							bool flag14 = obj11 != null;
							awaiter6 = (UniTask.Awaiter)awaiter5;
							awaiter = awaiter7;
							if (!flag14)
							{
								_003C_003E1__state = 1;
								_003C_003Eu__2 = awaiter7;
								nint num9 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1295 @ rdi_v32 (Il2CppMethodInfo)+38]");
								if ((nint)0 == 0)
								{
								}
								if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
								{
									Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CSendReportAsync_003Ed__9>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CSendReportAsync_003Ed__9, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
								if (1 < 0)
								{
									bool flag15 = (object)uIPanel2 == null;
									UniTask.Awaiter awaiter8 = default;
									_003CSendReportAsync_003Ed__9 obj = (_003CSendReportAsync_003Ed__9)(&awaiter8);
									if (flag15)
									{
										throw new NullReferenceException();
									}
									uIPanel2.IsVisible__BackingField = false;
									bool flag16 = (object)uIPanel2 == null;
									obj = (_003CSendReportAsync_003Ed__9)uIPanel2;
									if (flag16)
									{
										throw new NullReferenceException();
									}
									obj = (_003CSendReportAsync_003Ed__9)((_003CSendReportAsync_003Ed__9*)(nint)uIPanel2)->_003C_003Eu__1;
									if (((_003CSendReportAsync_003Ed__9*)(nint)uIPanel2)->_003C_003Eu__1 == (UniTask<string>.Awaiter)(object)0)
									{
										throw new NullReferenceException();
									}
									int num10 = obj._003C_003E1__state;
									Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2130 @ rdx_v42 (System.Int32)+470] (should have been resolved before IL gen)");
								}
								return;
							}
						}
						goto IL_0c62;
					}
					throw new NullReferenceException();
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
			IL_0c62:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			bool flag17 = (object)uIPanel2 == null;
			uIPanel = (UIPanel)(&awaiter7);
			if (!flag17)
			{
				UIPanel uIPanel3 = (UIPanel)uIPanel2.fadeDuration;
				bool flag18 = uIPanel2.fadeDuration == 0f;
				LocalizedString localizedString2 = (LocalizedString)(&awaiter7);
				if (!flag18)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v938 @ rdi_v35 (GameScripts.UI.Common.UIPanel)+98]");
					localizedString2 = (LocalizedString)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v938 @ rdi_v35 (GameScripts.UI.Common.UIPanel)+98]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v938 @ rdi_v35 (GameScripts.UI.Common.UIPanel)+98]");
						string localizedString3 = ((LocalizedString)0).GetLocalizedString();
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v938 @ rdi_v35 (GameScripts.UI.Common.UIPanel)+48]");
						localizedString2 = (LocalizedString)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v938 @ rdi_v35 (GameScripts.UI.Common.UIPanel)+48]");
						if ((nint)0 != 0)
						{
							nint num11 = (nint)localizedString2;
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1728 @ r8_v41 (Il2CppClass<UnityEngine.Localization.LocalizedString>)+530] (should have been resolved before IL gen)");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v938 @ rdi_v35 (GameScripts.UI.Common.UIPanel)+48]");
							localizedString2 = (LocalizedString)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v938 @ rdi_v35 (GameScripts.UI.Common.UIPanel)+48]");
							if ((nint)0 != 0)
							{
								nint num12 = (nint)localizedString2;
								Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1761 @ r8_v43 (Il2CppClass<UnityEngine.Localization.LocalizedString>)+2A0] (should have been resolved before IL gen)");
								((UIPanel)uIPanel2.fadeDuration).ShowRoot();
								if ((nint)obj2 < 0)
								{
									bool flag19 = (object)uIPanel2 == null;
									uIPanel = (UIPanel)uIPanel2.fadeDuration;
									if (flag19)
									{
										throw new NullReferenceException();
									}
									uIPanel2.IsVisible__BackingField = false;
									bool flag20 = (object)uIPanel2 == null;
									uIPanel = uIPanel2;
									if (flag20)
									{
										throw new NullReferenceException();
									}
									uIPanel = (UIPanel)(object)uIPanel2.root;
									if ((object)uIPanel2.root == null)
									{
										throw new NullReferenceException();
									}
									nint num13 = (nint)uIPanel;
									Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1990 @ rdx_v53 (Il2CppClass<GameScripts.UI.Common.UIPanel>)+470] (should have been resolved before IL gen)");
								}
								_003C_003E1__state = -2;
								object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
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

	private ReportStatusView status;

	private IBugReportService bugReportService;

	private bool isSending;

	private void Construct(IBugReportService bugReportService)
	{
		this.bugReportService = bugReportService;
	}

	private void OnEnable()
	{
		//IL_0084: Expected I, but got Obj
		Action value = SendReport;
		button.OnClickUp += value;
		Action value2 = ExplainCannotSend;
		button.OnClickUpInactive += value2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			CubequadButton cubequadButton = button;
			nint num = (nint)cubequadButton;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v174 @ rdx_v8 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480] (should have been resolved before IL gen)");
		}
	}

	private void OnDisable()
	{
		Action value = SendReport;
		button.OnClickUp -= value;
		Action value2 = ExplainCannotSend;
		button.OnClickUpInactive -= value2;
	}

	private void SendReport()
	{
		CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CSendReportAsync_003Ed__9 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private UniTaskVoid SendReportAsync(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CSendReportAsync_003Ed__9 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private void ExplainCannotSend()
	{
		//IL_005d: Expected I, but got Obj
		//IL_0081: Expected I, but got Obj
		if (!isSending)
		{
			ReportStatusView reportStatusView = status;
			string localizedString = reportStatusView.cannotSendText.GetLocalizedString();
			TMP_Text label = reportStatusView.label;
			nint num = (nint)label;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v142 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
			TMP_Text label2 = reportStatusView.label;
			nint num2 = (nint)label2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v143 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
			((UIPanel)reportStatusView).ShowRoot();
		}
	}
}
