using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Core.States;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.AnalyticsService.CubequadAnalytics.Client;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SaveGameService;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace GameScripts.BugReports;

public class BugReportService : IBugReportService, IService, IInjectable
{
	private struct ReportFile
	{
		private readonly string EntryName__BackingField;

		private readonly string SourcePath__BackingField;

		private readonly bool IsLog__BackingField;

		public string EntryName => EntryName__BackingField;

		public string SourcePath => SourcePath__BackingField;

		public bool IsLog => IsLog__BackingField;

		public ReportFile(string entryName, string sourcePath, bool isLog)
		{
			EntryName__BackingField = entryName;
			SourcePath__BackingField = sourcePath;
			IsLog__BackingField = isLog;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Comparison<DirectoryInfo> _003C_003E9__47_1;

		public static Comparison<FileInfo> _003C_003E9__47_0;

		public static Comparison<FileInfo> _003C_003E9__50_0;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.BugReports.BugReportService+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal int _003CCollectCrashFiles_003Eb__47_1(DirectoryInfo a, DirectoryInfo b)
		{
			//IL_0065: Expected I4, but got Obj
			if (b != null)
			{
				DateTime lastWriteTimeUtc = b.LastWriteTimeUtc;
				if (a != null)
				{
					DateTime lastWriteTimeUtc2 = a.LastWriteTimeUtc;
					DateTime dateTime = default;
					return dateTime.CompareTo(lastWriteTimeUtc2);
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}

		internal int _003CCollectCrashFiles_003Eb__47_0(FileInfo a, FileInfo b)
		{
			//IL_0065: Expected I4, but got Obj
			if (b != null)
			{
				DateTime lastWriteTimeUtc = b.LastWriteTimeUtc;
				if (a != null)
				{
					DateTime lastWriteTimeUtc2 = a.LastWriteTimeUtc;
					DateTime dateTime = default;
					return dateTime.CompareTo(lastWriteTimeUtc2);
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}

		internal int _003CDeleteOldReports_003Eb__50_0(FileInfo a, FileInfo b)
		{
			//IL_0065: Expected I4, but got Obj
			if (b != null)
			{
				DateTime creationTimeUtc = b.CreationTimeUtc;
				if (a != null)
				{
					DateTime creationTimeUtc2 = a.CreationTimeUtc;
					DateTime dateTime = default;
					return dateTime.CompareTo(creationTimeUtc2);
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public string path;

		public string summary;

		public string recordedLog;

		public byte[] screenshotBytes;

		public List<ReportFile> files;

		public long logTailBytes;

		internal void _003CSaveReport_003Eb__0()
		{
			List<ReportFile> list = default;
			long num = default;
			WriteZip(path, summary, recordedLog, screenshotBytes, list, num);
		}
	}

	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public string reportPath;

		internal byte[] _003CSendReport_003Eb__0()
		{
			return File.ReadAllBytes(reportPath);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CKeepThisFrame_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public BugReportService _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_02a2: Invalid comparison between VT and I4
			//IL_02bd: Expected VT, but got Obj
			//IL_0089: Expected I, but got Obj
			//IL_0131: Expected VT, but got Obj
			//IL_028f: Expected Obj, but got I
			//IL_009f: Expected Obj, but got I
			//IL_0191: Invalid comparison between VT and I4
			//IL_0239: Expected I4, but got I8
			//IL_02e5: Invalid comparison between VT and I4
			BugReportService bugReportService = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask.Awaiter awaiter2 = _003C_003Eu__1;
			}
			else
			{
				UniTask uniTask = UniTask.WaitForEndOfFrame(cancellationToken);
				UniTask.Awaiter awaiter2 = default;
				bool flag = awaiter2 == (UniTask.Awaiter)(object)0;
				UniTask.Awaiter awaiter3 = awaiter2;
				UniTask.Awaiter awaiter = (UniTask.Awaiter)uniTask.source;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					int num = default;
					bool flag2 = num != 0;
					awaiter3 = awaiter2;
					awaiter = (UniTask.Awaiter)uniTask.source;
					if (!flag2)
					{
						_003C_003E1__state = num;
						_003C_003Eu__1 = awaiter2;
						nint num2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v374 @ rbx_v8 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CKeepThisFrame_003Ed__30>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CKeepThisFrame_003Ed__30, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
						return;
					}
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			if ((bool)bugReportService.screenshot)
			{
				UnityEngine.Object.Destroy(bugReportService.screenshot);
			}
			nint num3 = (nint)typeof(HDROutputSettings);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ rax_v13 (Il2CppClass<UnityEngine.HDROutputSettings>)+98]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v356 @ rax_v14+8]");
			Texture2D screenshot = ((!(bugReportService.isScreenshotSkippedForHdr = ((HDROutputSettings)0).active)) ? ScreenCapture.CaptureScreenshotAsTexture() : null);
			bugReportService.screenshot = screenshot;
			bugReportService.screenshotJpg = null;
			DateTime now = DateTime.Now;
			bugReportService.screenshotTakenAt = now;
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
	private struct _003CSaveReport_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public BugReportService _003C_003E4__this;

		public string note;

		public CancellationToken cancellationToken;

		private _003C_003Ec__DisplayClass32_0 _003C_003E8__1;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_005f: Expected I4, but got I8
			//IL_0077: Invalid comparison between VT and I4
			//IL_00a5: Expected Obj, but got I
			//IL_0100: Expected Obj, but got I
			//IL_011a: Expected Obj, but got I4
			//IL_066b: Expected Obj, but got VT
			//IL_0268: Expected Obj, but got I4
			//IL_0152: Expected Obj, but got I
			//IL_041a: Expected I8, but got I4
			//IL_02d6: Expected I, but got Obj
			//IL_05fa: Expected Obj, but got I
			//IL_0603: Unknown result type (might be due to invalid IL or missing references)
			//IL_0608: Expected Obj, but got Unknown
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Expected Obj, but got Unknown
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Expected Obj, but got Unknown
			//IL_02c9: Expected Obj, but got I4
			//IL_070e: Invalid comparison between VT and I4
			//IL_0722: Expected VT, but got Obj
			//IL_049b: Expected VT, but got Obj
			//IL_04ce: Invalid comparison between VT and I4
			//IL_0521: Expected Obj, but got I
			//IL_057f: Expected Obj, but got I
			//IL_0599: Expected Obj, but got I4
			BugReportService bugReportService = _003C_003E4__this;
			UniTask.Awaiter stateMachine = default;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				stateMachine = _003C_003Eu__1;
			}
			else
			{
				_003C_003Ec__DisplayClass32_0 obj = new _003C_003Ec__DisplayClass32_0();
				_003C_003E8__1 = obj;
				bugReportService.saveGameService.SaveAll();
				_003C_003Ec__DisplayClass32_0 obj2 = _003C_003E8__1;
				string summary = bugReportService.WriteSummary(note);
				obj2.summary = summary;
				_003C_003Ec__DisplayClass32_0 obj3 = _003C_003E8__1;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
				object obj4 = default;
				_003C_003Ec__DisplayClass32_0 recordedLog = default;
				if (obj4 != null)
				{
					LogRecorder.CopyEntries(bugReportService.entries);
					StringBuilder stringBuilder = new StringBuilder();
					object obj5 = 0;
					_003C_003Ec__DisplayClass32_0 obj6 = null;
					LogEntry entry = default;
					while (true)
					{
						List<LogEntry> entries = bugReportService.entries;
						if ((nint)obj6 >= entries._size)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						AppendEntry(stringBuilder, entry);
						obj6 = (_003C_003Ec__DisplayClass32_0)(obj6 + 1);
						obj5 = 0;
					}
					nint num = (nint)stringBuilder;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1097 @ rdx_v53 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)");
				}
				else
				{
					recordedLog = null;
				}
				obj3.recordedLog = (string)(object)recordedLog;
				_003C_003Ec__DisplayClass32_0 obj7 = _003C_003E8__1;
				List<ReportFile> files = bugReportService.CollectFiles();
				obj7.files = files;
				_003C_003Ec__DisplayClass32_0 obj8 = _003C_003E8__1;
				if (bugReportService.screenshotJpg == null && (bool)bugReportService.screenshot)
				{
					BugReportsConfig config = bugReportService.config;
					byte[] screenshotJpg = ImageConversion.EncodeToJPG(bugReportService.screenshot, config.ScreenshotQuality__BackingField);
					bugReportService.screenshotJpg = screenshotJpg;
				}
				obj8.screenshotBytes = bugReportService.screenshotJpg;
				_003C_003Ec__DisplayClass32_0 obj9 = _003C_003E8__1;
				string freeReportPath = bugReportService.GetFreeReportPath();
				obj9.path = freeReportPath;
				_003C_003Ec__DisplayClass32_0 obj10 = _003C_003E8__1;
				BugReportsConfig config2 = bugReportService.config;
				int num2 = config2.LogTailKilobytes__BackingField << 10;
				obj10.logTailBytes = num2;
				Action action = () =>
				{
					List<ReportFile> files2 = default;
					long logTailBytes = default;
					WriteZip(_003C_003E8__1.path, _003C_003E8__1.summary, _003C_003E8__1.recordedLog, _003C_003E8__1.screenshotBytes, files2, logTailBytes);
				};
				UniTask uniTask = UniTask.RunOnThreadPool(action, configureAwait: true, cancellationToken);
				bool flag = stateMachine == (UniTask.Awaiter)(object)0;
				UniTask.Awaiter awaiter = (UniTask.Awaiter)uniTask.source;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSaveReport_003Ed__32, string>.SetStateMachine(ref *(_003CSaveReport_003Ed__32*)null, ref *(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<string>*)typeof(IUniTaskSource));
					object obj11 = default;
					bool flag2 = obj11 != null;
					awaiter = (UniTask.Awaiter)uniTask.source;
					if (!flag2)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = stateMachine;
						bool flag3 = _003C_003Et__builder != (AsyncUniTaskMethodBuilder<string>)(object)0;
						ref Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon> runnerPromiseFieldRef = ref *(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>*)null;
						if (!flag3)
						{
							runnerPromiseFieldRef = ref System.Runtime.CompilerServices.Unsafe.As<_003CSaveReport_003Ed__32, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSaveReport_003Ed__32, System.__Canon>.SetStateMachine(ref this, ref runnerPromiseFieldRef);
						}
						nint num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1240 @ rax_v82 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<System.String>>)+A0]");
						object obj12 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1240 @ rax_v82 (Il2CppClass<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder`1<System.String>>)+A0]");
						if ((nint)0 == 0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSaveReport_003Ed__32, string>.SetStateMachine(ref *(_003CSaveReport_003Ed__32*)null, ref System.Runtime.CompilerServices.Unsafe.As<Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<string>>(ref runnerPromiseFieldRef));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1252 @ rax_v84+10]");
						ref _003CSaveReport_003Ed__32 stateMachine2 = ref *(_003CSaveReport_003Ed__32*)null;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1258 @ rax_v86 (<SaveReport>d__32&)+12D]");
						object obj13 = (nint)0 & (nint)1;
						bool flag4 = obj13 == null;
						object obj14 = !flag4;
						if (obj14 == null)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSaveReport_003Ed__32, string>.SetStateMachine(ref stateMachine2, ref System.Runtime.CompilerServices.Unsafe.As<Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<System.__Canon>, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<string>>(ref runnerPromiseFieldRef));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
						return;
					}
				}
			}
			Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSaveReport_003Ed__32, string>.SetStateMachine(ref *(_003CSaveReport_003Ed__32*)(&stateMachine), ref *(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<string>*)null);
			bugReportService.DeleteOldReports();
			_003C_003Ec__DisplayClass32_0 obj15 = _003C_003E8__1;
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			nint num4 = 0;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder<string>)(object)0)
			{
				AsyncUniTaskMethodBuilder<string> asyncUniTaskMethodBuilder = _003C_003Et__builder;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v425 @ rcx_v7 (Il2CppMethodInfo)+38]");
				object obj16 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v425 @ rcx_v7 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSaveReport_003Ed__32, string>.SetStateMachine(ref *(_003CSaveReport_003Ed__32*)null, ref *(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<string>*)null);
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v600 @ rax_v11+10]");
				ref Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<string> reference = ref *(Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<string>*)null;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v684 @ rdx_v8 (Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise`1<System.String>&)+12D]");
				object obj17 = (nint)0 & (nint)1;
				bool flag5 = obj17 == null;
				object obj18 = !flag5;
				if (obj18 == null)
				{
					Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSaveReport_003Ed__32, string>.SetStateMachine(ref System.Runtime.CompilerServices.Unsafe.As<Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<string>, _003CSaveReport_003Ed__32>(ref reference), ref reference);
					ref Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<string> reference2 = default;
					reference = ref reference2;
				}
				object obj19 = asyncUniTaskMethodBuilder;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v688 @ r9_v3+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_018e;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v688 @ r9_v3+90]");
				object obj20 = 0;
				_003C_003Ec__DisplayClass32_0 obj21 = null;
				while (true)
				{
					object obj22 = (object)obj21 + (object)obj21;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v769 @ r8_v7+v774 @ rax_v19*8]");
					if (null == System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference))
					{
						break;
					}
					obj21 = (_003C_003Ec__DisplayClass32_0)(obj21 + 1);
					_003C_003Ec__DisplayClass32_0 obj23 = obj21;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v688 @ r9_v3+126]");
					if ((nint)obj23 < 0)
					{
						continue;
					}
					goto IL_018e;
				}
				object obj24 = (object)obj21 + (object)obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v769 @ r8_v7+8+v834 @ rcx_v15*8]");
				object obj25 = (nint)0 + (nint)2;
				object obj26 = obj25 + 19;
				object obj27 = obj26 << 4;
				object obj28 = obj27 + obj19;
				goto IL_019d;
			}
			_ = obj15.path;
			return;
			IL_018e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_019d;
			IL_019d:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v831 @ rax_v13] (should have been resolved before IL gen)");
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
	private struct _003CSendReport_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string reportPath;

		public CancellationToken cancellationToken;

		public BugReportService _003C_003E4__this;

		public string note;

		private _003C_003Ec__DisplayClass33_0 _003C_003E8__1;

		private UniTask<byte[]>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0021: Expected VT, but got I
			//IL_002c: Expected VT, but got I4
			//IL_0041: Expected I4, but got I8
			//IL_004a: Expected Obj, but got I4
			//IL_0203: Expected VT, but got I4
			//IL_0212: Expected I4, but got I8
			//IL_0225: Expected VT, but got I4
			//IL_054b: Expected I4, but got I8
			//IL_0562: Invalid comparison between VT and I4
			//IL_02b6: Expected Obj, but got I
			//IL_02fd: Expected Obj, but got I
			//IL_0306: Invalid comparison between VT and I4
			//IL_031f: Expected Obj, but got I4
			//IL_034d: Expected Obj, but got I
			//IL_0394: Expected Obj, but got I
			//IL_03aa: Expected Obj, but got I
			//IL_03c4: Expected Obj, but got I4
			//IL_040e: Expected Obj, but got I4
			//IL_050d: Invalid comparison between VT and I4
			//IL_0524: Expected VT, but got I4
			//IL_0117: Expected VT, but got I4
			//IL_0483: Invalid comparison between VT and I4
			//IL_0178: Invalid comparison between VT and I4
			object obj;
			UniTask<byte[]>.Awaiter awaiter2;
			UniTask.Awaiter awaiter4 = default;
			UniTask.Awaiter awaiter3;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.BugReports.BugReportService+<SendReport>d__33)+50]");
				UniTask.Awaiter awaiter = (UniTask.Awaiter)0;
				_003C_003Eu__1 = (UniTask<byte[]>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				obj = 0;
				awaiter2 = _003C_003Eu__1;
			}
			else
			{
				UniTask.Awaiter awaiter;
				if (_003C_003E1__state == 1)
				{
					awaiter3 = _003C_003Eu__2;
					_003C_003Eu__2 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter4 = _003C_003Eu__2;
					awaiter = (UniTask.Awaiter)0;
					goto IL_0532;
				}
				_003C_003Ec__DisplayClass33_0 obj2 = new _003C_003Ec__DisplayClass33_0();
				_003C_003E8__1 = obj2;
				_003C_003Ec__DisplayClass33_0 obj3 = _003C_003E8__1;
				obj3.reportPath = reportPath;
				Func<byte[]> func = () => File.ReadAllBytes(_003C_003E8__1.reportPath);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABB240");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v849 @ rcx_v61 (Il2CppMethodInfo)+38]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v849 @ rcx_v61 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v76+18]");
				object obj5 = 0;
				UniTask<byte[]>.Awaiter awaiter5 = default;
				bool flag = awaiter5 == (UniTask<byte[]>.Awaiter)(object)0;
				CancellationToken cancellationToken = this.cancellationToken;
				obj = 1;
				UniTask.Awaiter awaiter6 = default;
				awaiter = awaiter6;
				awaiter2 = awaiter5;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rcx_v62+38]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rcx_v62+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v882 @ rax_v78+28]");
					object obj7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v898 @ rax_v80+12D]");
					object obj8 = (nint)0 & (nint)1;
					bool flag2 = obj8 == null;
					object obj9 = !flag2;
					if (obj9 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					int num2 = default;
					bool flag3 = num2 != 0;
					cancellationToken = (CancellationToken)awaiter6;
					obj = 1;
					awaiter = awaiter6;
					awaiter2 = awaiter5;
					if (!flag3)
					{
						_003C_003E1__state = num2;
						_003C_003Eu__1 = awaiter5;
						nint num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v705 @ rbx_v18 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSendReport_003Ed__33>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CSendReport_003Ed__33, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						nint num4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
						return;
					}
				}
			}
			byte[] result = awaiter2.GetResult();
			string text = _003C_003E4__this.WriteDiscordMessage(note);
			_003C_003Ec__DisplayClass33_0 obj10 = _003C_003E8__1;
			string fileName = Path.GetFileName(obj10.reportPath);
			BugReportEndpoint._003CPost_003Ed__1 obj11 = default;
			obj11.MoveNext();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
			if (obj == null)
			{
			}
			bool flag4 = awaiter4 == (UniTask.Awaiter)(object)0;
			UniTask.Awaiter awaiter7 = awaiter4;
			awaiter3 = (UniTask.Awaiter)0;
			if (!flag4)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj12 = default;
				bool flag5 = obj12 != null;
				awaiter7 = awaiter4;
				awaiter3 = (UniTask.Awaiter)0;
				if (!flag5)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__2 = awaiter4;
					nint num5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v704 @ rbx_v4 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
					}
					if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CSendReport_003Ed__33>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CSendReport_003Ed__33, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
					return;
				}
			}
			goto IL_0532;
			IL_0532:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private const string ReportsFolderName = "BugReports";

	private const string ReportNamePrefix = "Report ";

	private const string SessionMarkerName = "Session.running";

	private readonly Dictionary<string, int> cheatsUsed;

	private readonly List<LogEntry> entries;

	private BugReportsConfig config;

	private CubequadAnalyticsConfig analyticsConfig;

	private GameConfig gameConfig;

	private GameStateMachine gameStateMachine;

	private IPlayerProgressService playerProgressService;

	private ICurrencyService currencyService;

	private SaveGameService saveGameService;

	private IAnalyticsService analyticsService;

	private Texture2D screenshot;

	private byte[] screenshotJpg;

	private DateTime screenshotTakenAt;

	private bool isScreenshotSkippedForHdr;

	private bool DidLastSessionEndUnexpectedly__BackingField;

	public bool CanSend
	{
		get
		{
			//IL_00f4: Expected I4, but got Obj
			BugReportsConfig bugReportsConfig = config;
			if ((object)config != null)
			{
				if (string.IsNullOrWhiteSpace(bugReportsConfig.ReportEndpointUrl__BackingField))
				{
					goto IL_00e0;
				}
				CubequadAnalyticsConfig cubequadAnalyticsConfig = analyticsConfig;
				if ((object)analyticsConfig != null)
				{
					if (string.IsNullOrWhiteSpace(cubequadAnalyticsConfig.GameId__BackingField))
					{
						goto IL_00e0;
					}
					CubequadAnalyticsConfig cubequadAnalyticsConfig2 = analyticsConfig;
					if ((object)analyticsConfig != null)
					{
						bool flag = string.IsNullOrWhiteSpace(cubequadAnalyticsConfig2.IngestKey__BackingField);
						return (byte)((flag ? 1u : 0u) ^ 1u) != 0;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_00e0:
			return false;
		}
	}

	public bool DidLastSessionEndUnexpectedly
	{
		get
		{
			return DidLastSessionEndUnexpectedly__BackingField;
		}
		private set
		{
			DidLastSessionEndUnexpectedly__BackingField = value;
		}
	}

	public string ReportsFolder
	{
		get
		{
			string persistentDataPath = Application.persistentDataPath;
			return Path.Combine(persistentDataPath, "BugReports");
		}
	}

	private static string SessionMarkerPath
	{
		get
		{
			string persistentDataPath = Application.persistentDataPath;
			return Path.Combine(persistentDataPath, "Session.running");
		}
	}

	private void Construct(IConfigsProvider configsProvider, GameStateMachine gameStateMachine, IPlayerProgressService playerProgressService, ICurrencyService currencyService, SaveGameService saveGameService, IAnalyticsService analyticsService)
	{
		//IL_000d: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00d6: Expected I, but got Obj
		//IL_02a2: Expected Obj, but got I
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected Obj, but got Unknown
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Expected Obj, but got Unknown
		//IL_0174: Expected Obj, but got I
		//IL_011d: Expected Obj, but got I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_02fa: Expected Obj, but got I
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Expected Obj, but got Unknown
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Expected Obj, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected Obj, but got Unknown
		nint num = (nint)configsProvider;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r8_v13+v76 @ rax_v58*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r8_v13+8+v131 @ rdx_v29*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rsi_v1 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v132 @ rax_v3+8]");
		BugReportsConfig bugReportsConfig = ((IConfigsProvider)0).GetConfig<BugReportsConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v148 @ rax_v4 (GameScripts.BugReports.BugReportsConfig)+8] (should have been resolved before IL gen)");
		BugReportsConfig bugReportsConfig2 = default;
		config = bugReportsConfig2;
		nint num4 = 0;
		nint num5 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		bool flag = (nint)0 >= (nint)0;
		nint num6 = 0;
		if (flag)
		{
			goto IL_0154;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		num6 = 0;
		object obj10 = 0;
		while (true)
		{
			object obj11 = obj10 + obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v291 @ r9_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+v237 @ rax_v47*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj10++;
			object obj12 = obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj12 < 0)
			{
				continue;
			}
			goto IL_0154;
		}
		object obj13 = obj10 + obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v291 @ r9_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+8+v293 @ rdx_v26*8]");
		nint num7 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ rsi_v2 (Il2CppMethodInfo)+50]");
		object obj14 = num7 + 0;
		object obj15 = obj14 + 19;
		object obj16 = obj15 << 4;
		object obj17 = obj16 + num5;
		goto IL_0163;
		IL_0163:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ rax_v7+8]");
		CubequadAnalyticsConfig cubequadAnalyticsConfig = ((IConfigsProvider)0).GetConfig<CubequadAnalyticsConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v310 @ rax_v8 (GameScripts.Services.AnalyticsService.CubequadAnalytics.Client.CubequadAnalyticsConfig)+8] (should have been resolved before IL gen)");
		CubequadAnalyticsConfig cubequadAnalyticsConfig2 = default;
		analyticsConfig = cubequadAnalyticsConfig2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		GameConfig gameConfig = default;
		this.gameConfig = gameConfig;
		this.gameStateMachine = gameStateMachine;
		this.playerProgressService = playerProgressService;
		ICurrencyService currencyService2 = default;
		this.currencyService = currencyService2;
		SaveGameService saveGameService2 = default;
		this.saveGameService = saveGameService2;
		IAnalyticsService analyticsService2 = default;
		this.analyticsService = analyticsService2;
		string sessionMarkerPath = SessionMarkerPath;
		bool flag2 = File.Exists(sessionMarkerPath);
		DidLastSessionEndUnexpectedly__BackingField = flag2;
		string sessionMarkerPath2 = SessionMarkerPath;
		DateTime now = DateTime.Now;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		DateTime dateTime = default;
		string contents = dateTime.ToString("o", invariantCulture);
		File.WriteAllText(sessionMarkerPath2, contents);
		Action value = RemoveSessionMarker;
		Application.quitting -= value;
		Action value2 = RemoveSessionMarker;
		Application.quitting += value2;
		return;
		IL_0154:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0163;
	}

	private void MarkSessionRunning()
	{
		string sessionMarkerPath = SessionMarkerPath;
		bool flag = File.Exists(sessionMarkerPath);
		DidLastSessionEndUnexpectedly__BackingField = flag;
		string sessionMarkerPath2 = SessionMarkerPath;
		DateTime now = DateTime.Now;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		DateTime dateTime = default;
		string contents = dateTime.ToString("o", invariantCulture);
		File.WriteAllText(sessionMarkerPath2, contents);
		Action value = RemoveSessionMarker;
		Application.quitting -= value;
		Action value2 = RemoveSessionMarker;
		Application.quitting += value2;
	}

	private static void RemoveSessionMarker()
	{
		string sessionMarkerPath = SessionMarkerPath;
		File.Delete(sessionMarkerPath);
	}

	public unsafe UniTask KeepThisFrame(CancellationToken cancellationToken)
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CKeepThisFrame_003Ed__30 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	public void NoteCheat(string cheat)
	{
		//IL_0059: Expected I, but got Obj
		//IL_0091: Expected Obj, but got I
		//IL_009a: Expected Obj, but got I4
		//IL_010e: Expected Obj, but got I
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		bool flag = cheatsUsed.TryGetValue(cheat, out var value);
		int value2 = value + 1;
		((Dictionary<System.__Canon, int>)(object)cheatsUsed).set_Item((System.__Canon)(object)cheat, value2);
		IAnalyticsService analyticsService = this.analyticsService;
		nint num = (nint)analyticsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v138 @ r9_v4 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00d1;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v138 @ r9_v4 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ r8_v9+v157 @ rax_v12*8]");
			if (0 == (nint)typeof(IAnalyticsManager))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v138 @ r9_v4 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00d1;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ r8_v9+8+v212 @ rcx_v10*8]");
		object obj6 = (nint)0 + (nint)19;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00e0;
		IL_00d1:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00e0;
		IL_00e0:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v209 @ rax_v6] (should have been resolved before IL gen)");
	}

	public UniTask<string> SaveReport(string note, CancellationToken cancellationToken)
	{
		//IL_002e: Expected VT, but got Obj
		_003CSaveReport_003Ed__32 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805EE020");
		object obj2 = default;
		BugReportService bugReportService = (BugReportService)obj2;
		cheatsUsed = null;
		return (UniTask<string>)this;
	}

	public unsafe UniTask SendReport(string reportPath, string note, CancellationToken cancellationToken)
	{
		//IL_0040: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_003CSendReport_003Ed__33 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	public void OpenReportsFolder()
	{
		string reportsFolder = ReportsFolder;
		DirectoryInfo directoryInfo = Directory.CreateDirectory(reportsFolder);
		string reportsFolder2 = ReportsFolder;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181C1D6C0");
		string text = default;
		string uriString = reportsFolder2 + text;
		Uri uri = new Uri(uriString);
		string absoluteUri = uri.AbsoluteUri;
		Application.OpenURL(absoluteUri);
	}

	public unsafe string WriteSummary(string note)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_0075: Expected VT, but got Obj
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_009a: Expected VT, but got Obj
		//IL_00d2: Expected Obj, but got I4
		//IL_00da: Expected I, but got Obj
		//IL_013a: Expected Obj, but got I4
		//IL_013f: Expected I, but got Obj
		//IL_0196: Expected Obj, but got I4
		//IL_019b: Expected I, but got Obj
		//IL_01f8: Expected Obj, but got I4
		//IL_01fd: Expected I, but got Obj
		//IL_0260: Expected Obj, but got I4
		//IL_0265: Expected I, but got Obj
		//IL_026e: Expected Obj, but got I4
		//IL_02a6: Expected I, but got Obj
		//IL_02b6: Expected Obj, but got I
		//IL_02d8: Expected Obj, but got I4
		//IL_02dd: Expected I, but got Obj
		//IL_035a: Expected I, but got Obj
		//IL_036a: Expected Obj, but got I
		//IL_038c: Expected Obj, but got I4
		//IL_0391: Expected I, but got Obj
		//IL_040e: Expected I, but got Obj
		//IL_041e: Expected Obj, but got I
		//IL_0440: Expected Obj, but got I4
		//IL_0445: Expected I, but got Obj
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Expected Obj, but got Unknown
		//IL_04b9: Expected I4, but got Obj
		//IL_04e2: Expected I, but got Obj
		//IL_04f2: Expected Obj, but got I
		//IL_0514: Expected Obj, but got I4
		//IL_0519: Expected I, but got Obj
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Expected Obj, but got Unknown
		//IL_058d: Expected I4, but got Obj
		//IL_05b6: Expected I, but got Obj
		//IL_05c6: Expected Obj, but got I
		//IL_05e8: Expected Obj, but got I4
		//IL_05ed: Expected I, but got Obj
		//IL_0667: Expected Obj, but got I4
		//IL_066c: Expected I, but got Obj
		//IL_06cc: Expected Obj, but got I4
		//IL_06d1: Expected I, but got Obj
		//IL_0734: Expected Obj, but got I4
		//IL_0739: Expected I, but got Obj
		//IL_0742: Expected Obj, but got I4
		//IL_077a: Expected I, but got Obj
		//IL_078a: Expected Obj, but got I
		//IL_07ac: Expected Obj, but got I4
		//IL_07b1: Expected I, but got Obj
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_0817: Expected Obj, but got Unknown
		//IL_0825: Expected I4, but got Obj
		//IL_084e: Expected I, but got Obj
		//IL_085e: Expected Obj, but got I
		//IL_0880: Expected Obj, but got I4
		//IL_0885: Expected I, but got Obj
		//IL_0902: Expected I, but got Obj
		//IL_0912: Expected Obj, but got I
		//IL_0934: Expected Obj, but got I4
		//IL_0939: Expected I, but got Obj
		//IL_099a: Unknown result type (might be due to invalid IL or missing references)
		//IL_099f: Expected Obj, but got Unknown
		//IL_09ad: Expected I4, but got Obj
		//IL_09d6: Expected I, but got Obj
		//IL_09e6: Expected Obj, but got I
		//IL_0a08: Expected Obj, but got I4
		//IL_0a0d: Expected I, but got Obj
		//IL_0a87: Expected Obj, but got I4
		//IL_0a8c: Expected I, but got Obj
		//IL_0aec: Expected Obj, but got I4
		//IL_0af1: Expected I, but got Obj
		//IL_0b47: Expected Obj, but got I4
		//IL_0b4c: Expected I, but got Obj
		//IL_0bac: Expected Obj, but got I4
		//IL_0bb1: Expected I, but got Obj
		//IL_0bee: Expected I, but got Obj
		//IL_1489: Expected Obj, but got I
		//IL_149e: Expected VT, but got I
		//IL_14ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b0: Expected Obj, but got Unknown
		//IL_14be: Expected VT, but got Obj
		//IL_0c0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0f: Expected VT, but got Unknown
		//IL_0c18: Expected Ref, but got VT
		//IL_0c45: Expected Obj, but got I4
		//IL_0c4a: Expected I, but got Obj
		//IL_1504: Expected Obj, but got I
		//IL_0da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da6: Expected Obj, but got Unknown
		//IL_0db6: Expected VT, but got Obj
		//IL_0d63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d68: Expected Obj, but got Unknown
		//IL_0d78: Expected VT, but got Obj
		//IL_0f67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6c: Expected Obj, but got Unknown
		//IL_0f7a: Expected I4, but got Obj
		//IL_0f95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9a: Expected Obj, but got Unknown
		//IL_0fa8: Expected I4, but got Obj
		//IL_0fc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc8: Expected Obj, but got Unknown
		//IL_0fd6: Expected I4, but got Obj
		//IL_1068: Expected Obj, but got I
		//IL_10a9: Expected Obj, but got I
		//IL_112a: Expected Obj, but got I4
		//IL_1133: Expected Obj, but got I4
		//IL_113c: Expected Obj, but got I4
		//IL_12ee: Expected Obj, but got I4
		//IL_12fb: Expected I, but got Obj
		//IL_11a0: Expected Obj, but got I4
		//IL_1298: Unknown result type (might be due to invalid IL or missing references)
		//IL_129d: Expected Obj, but got Unknown
		//IL_12a6: Expected Obj, but got I4
		//IL_11e7: Expected Obj, but got I4
		//IL_154a: Unknown result type (might be due to invalid IL or missing references)
		//IL_154f: Expected Obj, but got Unknown
		//IL_155a: Expected Obj, but got I4
		//IL_122b: Expected Obj, but got I4
		//IL_125a: Expected Obj, but got I4
		_ = 0;
		DateTime now = DateTime.Now;
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = stringBuilder == null;
		object obj = null;
		StringBuilder stringBuilder2 = stringBuilder;
		object obj3 = default;
		string name;
		object obj47 = default;
		StringBuilder stringBuilder14;
		if (!flag)
		{
			StringBuilder stringBuilder3 = stringBuilder.AppendLine("100,000 TICKETS BUG REPORT");
			object obj2 = obj3 - 40;
			object obj4 = (DateTime)obj2;
			object obj5 = obj3 - 32;
			object obj6 = (DateTime)obj5;
			string value = $"{obj4:yyyy-MM-dd HH:mm:ss} (UTC{obj6:zzz})";
			bool flag2 = "Saved" == null;
			object obj7 = 0;
			nint num = (nint)obj6;
			obj = obj4;
			stringBuilder2 = (StringBuilder)(object)"Saved";
			if (!flag2)
			{
				string text = "Saved".PadRight(11);
				StringBuilder stringBuilder4 = stringBuilder.Append(text);
				bool flag3 = stringBuilder4 == null;
				obj7 = 0;
				num = unchecked((nint)null);
				obj = text;
				stringBuilder2 = stringBuilder;
				if (!flag3)
				{
					StringBuilder stringBuilder5 = stringBuilder4.AppendLine(value);
					string value2 = DescribeBuild();
					bool flag4 = "Game" == null;
					obj7 = 0;
					num = unchecked((nint)null);
					obj = null;
					stringBuilder2 = (StringBuilder)(object)"Game";
					if (!flag4)
					{
						string text2 = "Game".PadRight(11);
						StringBuilder stringBuilder6 = stringBuilder.Append(text2);
						bool flag5 = stringBuilder6 == null;
						obj7 = 0;
						num = unchecked((nint)null);
						obj = text2;
						stringBuilder2 = stringBuilder;
						if (!flag5)
						{
							StringBuilder stringBuilder7 = stringBuilder6.AppendLine(value2);
							object[] array = new object[5];
							string operatingSystem = SystemInfo.operatingSystem;
							bool flag6 = array == null;
							obj7 = 0;
							num = unchecked((nint)null);
							obj = 5;
							stringBuilder2 = null;
							if (!flag6)
							{
								if (operatingSystem != null)
								{
									nint num2 = (nint)array;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v606 @ rdx_v156 (Il2CppClass<System.Object[]>)+40]");
									obj = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
									object obj8 = default;
									bool flag7 = obj8 == null;
									obj7 = 0;
									num = unchecked((nint)null);
									stringBuilder2 = (StringBuilder)(object)operatingSystem;
									if (flag7)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
										string text3 = default;
										throw text3;
									}
								}
								if (array.Length > 0)
								{
									array[0] = operatingSystem;
									string deviceModel = SystemInfo.deviceModel;
									if (deviceModel != null)
									{
										nint num3 = (nint)array;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v893 @ rdx_v154 (Il2CppClass<System.Object[]>)+40]");
										object obj9 = 0;
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
										object obj10 = default;
										bool flag8 = obj10 == null;
										obj7 = 0;
										num = unchecked((nint)null);
										string text4 = deviceModel;
										if (flag8)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
											string text5 = default;
											throw text5;
										}
									}
									if (array.Length > 1)
									{
										array[1] = deviceModel;
										string processorType = SystemInfo.processorType;
										if (processorType != null)
										{
											nint num4 = (nint)array;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v989 @ rdx_v152 (Il2CppClass<System.Object[]>)+40]");
											object obj11 = 0;
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
											object obj12 = default;
											bool flag9 = obj12 == null;
											obj7 = 0;
											num = unchecked((nint)null);
											string text6 = processorType;
											if (flag9)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
												object obj13 = default;
												throw obj13;
											}
										}
										if (array.Length > 2)
										{
											array[2] = processorType;
											int processorCount = SystemInfo.processorCount;
											object obj14 = obj3 + 72;
											object obj15 = (int)obj14;
											if (obj15 != null)
											{
												nint num5 = (nint)array;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1345 @ rdx_v150 (Il2CppClass<System.Object[]>)+40]");
												object obj16 = 0;
												Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
												object obj17 = default;
												bool flag10 = obj17 == null;
												obj7 = 0;
												num = unchecked((nint)null);
												object obj18 = obj15;
												if (flag10)
												{
													Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
													object obj19 = default;
													throw obj19;
												}
											}
											if (array.Length > 3)
											{
												array[3] = obj15;
												int systemMemorySize = SystemInfo.systemMemorySize;
												object obj20 = obj3 - 72;
												object obj21 = (int)obj20;
												if (obj21 != null)
												{
													nint num6 = (nint)array;
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1375 @ rdx_v148 (Il2CppClass<System.Object[]>)+40]");
													object obj22 = 0;
													Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
													object obj23 = default;
													bool flag11 = obj23 == null;
													obj7 = 0;
													num = unchecked((nint)null);
													object obj24 = obj21;
													if (flag11)
													{
														Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
														string text7 = default;
														throw text7;
													}
												}
												if (array.Length > 4)
												{
													array[4] = obj21;
													string value3 = string.Format("{0} ({1}), {2} x{3}, {4} MB RAM", array);
													bool flag12 = "System" == null;
													obj7 = 0;
													num = unchecked((nint)null);
													obj = array;
													stringBuilder2 = (StringBuilder)(object)"System";
													if (!flag12)
													{
														string text8 = "System".PadRight(11);
														StringBuilder stringBuilder8 = stringBuilder.Append(text8);
														bool flag13 = stringBuilder8 == null;
														obj7 = 0;
														num = unchecked((nint)null);
														obj = text8;
														stringBuilder2 = stringBuilder;
														if (!flag13)
														{
															StringBuilder stringBuilder9 = stringBuilder8.AppendLine(value3);
															object[] array2 = new object[4];
															string graphicsDeviceName = SystemInfo.graphicsDeviceName;
															bool flag14 = array2 == null;
															obj7 = 0;
															num = unchecked((nint)null);
															obj = 4;
															stringBuilder2 = null;
															if (!flag14)
															{
																if (graphicsDeviceName != null)
																{
																	nint num7 = (nint)array2;
																	Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1409 @ rdx_v146 (Il2CppClass<System.Object[]>)+40]");
																	object obj25 = 0;
																	Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
																	object obj26 = default;
																	bool flag15 = obj26 == null;
																	obj7 = 0;
																	num = unchecked((nint)null);
																	string text9 = graphicsDeviceName;
																	if (flag15)
																	{
																		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
																		object obj27 = default;
																		throw obj27;
																	}
																}
																if (array2.Length > 0)
																{
																	array2[0] = graphicsDeviceName;
																	GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
																	object obj28 = obj3 - 68;
																	object obj29 = (GraphicsDeviceType)obj28;
																	if (obj29 != null)
																	{
																		nint num8 = (nint)array2;
																		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1439 @ rdx_v144 (Il2CppClass<System.Object[]>)+40]");
																		object obj30 = 0;
																		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
																		object obj31 = default;
																		bool flag16 = obj31 == null;
																		obj7 = 0;
																		num = unchecked((nint)null);
																		object obj32 = obj29;
																		if (flag16)
																		{
																			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
																			string text10 = default;
																			throw text10;
																		}
																	}
																	if (array2.Length > 1)
																	{
																		array2[1] = obj29;
																		string graphicsDeviceVersion = SystemInfo.graphicsDeviceVersion;
																		if (graphicsDeviceVersion != null)
																		{
																			nint num9 = (nint)array2;
																			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1466 @ rdx_v142 (Il2CppClass<System.Object[]>)+40]");
																			object obj33 = 0;
																			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
																			object obj34 = default;
																			bool flag17 = obj34 == null;
																			obj7 = 0;
																			num = unchecked((nint)null);
																			string text11 = graphicsDeviceVersion;
																			if (flag17)
																			{
																				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
																				object obj35 = default;
																				throw obj35;
																			}
																		}
																		if (array2.Length > 2)
																		{
																			array2[2] = graphicsDeviceVersion;
																			int graphicsMemorySize = SystemInfo.graphicsMemorySize;
																			object obj36 = obj3 - 64;
																			object obj37 = (int)obj36;
																			if (obj37 != null)
																			{
																				nint num10 = (nint)array2;
																				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1496 @ rdx_v140 (Il2CppClass<System.Object[]>)+40]");
																				object obj38 = 0;
																				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
																				object obj39 = default;
																				bool flag18 = obj39 == null;
																				obj7 = 0;
																				num = unchecked((nint)null);
																				object obj40 = obj37;
																				if (flag18)
																				{
																					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
																					object obj41 = default;
																					throw obj41;
																				}
																			}
																			if (array2.Length > 3)
																			{
																				array2[3] = obj37;
																				string text12 = string.Format("{0}, {1} ({2}), {3} MB", array2);
																				bool flag19 = "Graphics" == null;
																				obj7 = 0;
																				num = unchecked((nint)null);
																				obj = array2;
																				stringBuilder2 = (StringBuilder)(object)"Graphics";
																				if (!flag19)
																				{
																					string text13 = "Graphics".PadRight(11);
																					StringBuilder stringBuilder10 = stringBuilder.Append(text13);
																					bool flag20 = stringBuilder10 == null;
																					obj7 = 0;
																					num = unchecked((nint)null);
																					obj = text13;
																					stringBuilder2 = stringBuilder;
																					if (!flag20)
																					{
																						StringBuilder stringBuilder11 = stringBuilder10.AppendLine(text12);
																						string value4 = DescribeScreen();
																						bool flag21 = "Screen" == null;
																						obj7 = 0;
																						num = unchecked((nint)null);
																						obj = text12;
																						stringBuilder2 = (StringBuilder)(object)"Screen";
																						if (!flag21)
																						{
																							string text14 = "Screen".PadRight(11);
																							StringBuilder stringBuilder12 = stringBuilder.Append(text14);
																							bool flag22 = stringBuilder12 == null;
																							obj7 = 0;
																							num = unchecked((nint)null);
																							obj = text14;
																							stringBuilder2 = stringBuilder;
																							if (!flag22)
																							{
																								StringBuilder stringBuilder13 = stringBuilder12.AppendLine(value4);
																								nint num11 = (nint)typeof(LogRecorder);
																								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1573 @ rdx_v73 (Il2CppClass<GameScripts.BugReports.LogRecorder>)+98]");
																								object obj42 = 0;
																								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1577 @ rdx_v74+28]");
																								TimeSpan timeSpan = now - (DateTime)0;
																								object obj43 = obj3 - 24;
																								object obj44 = (TimeSpan)obj43;
																								Scene activeScene = SceneManager.GetActiveScene();
																								Scene scene = (Scene)(obj3 - 48);
																								name = ((Scene*)scene)->name;
																								stringBuilder2 = (StringBuilder)(object)gameStateMachine;
																								bool flag23 = (object)gameStateMachine == null;
																								obj7 = 0;
																								num = unchecked((nint)null);
																								obj = null;
																								if (!flag23)
																								{
																									if (stringBuilder2.m_MaxCapacity != 0)
																									{
																										Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_vm_object_is_inst\"");
																										object obj46 = default;
																										object obj45 = obj46;
																										Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1642 @ rdx_v135+1B0] (should have been resolved before IL gen)");
																										bool flag24 = obj47 == null;
																										stringBuilder14 = stringBuilder;
																										if (!flag24)
																										{
																											stringBuilder14 = stringBuilder;
																											goto IL_14e6;
																										}
																									}
																									else
																									{
																										stringBuilder14 = stringBuilder;
																									}
																									obj47 = "none";
																									goto IL_14e6;
																								}
																							}
																						}
																					}
																				}
																				goto IL_130a;
																			}
																		}
																	}
																}
																goto IL_1347;
															}
														}
													}
													goto IL_130a;
												}
											}
										}
									}
								}
								goto IL_1347;
							}
						}
					}
				}
			}
		}
		goto IL_130a;
		IL_0dc8:
		string value5 = "Screenshot".PadRight(11);
		StringBuilder stringBuilder15 = stringBuilder.Append(value5);
		string value6;
		StringBuilder stringBuilder16 = stringBuilder15.AppendLine(value6);
		bool flag25 = DidLastSessionEndUnexpectedly__BackingField;
		string value7 = "ended unexpectedly: a crash or a forced close; its log is Player-prev.log";
		if (!flag25)
		{
			value7 = "quit normally";
		}
		string value8 = "Last run".PadRight(11);
		StringBuilder stringBuilder17 = stringBuilder.Append(value8);
		StringBuilder stringBuilder18 = stringBuilder17.AppendLine(value7);
		string value9 = DescribeProgress();
		string value10 = "Progress".PadRight(11);
		StringBuilder stringBuilder19 = stringBuilder.Append(value10);
		StringBuilder stringBuilder20 = stringBuilder19.AppendLine(value9);
		string value11 = DescribeCheats();
		string value12 = "Cheats".PadRight(11);
		StringBuilder stringBuilder21 = stringBuilder.Append(value12);
		StringBuilder stringBuilder22 = stringBuilder21.AppendLine(value11);
		string value13 = DescribeAnalyticsId();
		string value14 = "Analytics".PadRight(11);
		StringBuilder stringBuilder23 = stringBuilder.Append(value14);
		StringBuilder stringBuilder24 = stringBuilder23.AppendLine(value13);
		int errorCount = LogRecorder.ErrorCount;
		object obj48 = obj3 - 60;
		object arg = (int)obj48;
		int warningCount = LogRecorder.WarningCount;
		object obj49 = obj3 - 56;
		object arg2 = (int)obj49;
		int messageCount = LogRecorder.MessageCount;
		object obj50 = obj3 - 80;
		object arg3 = (int)obj50;
		string value15 = $"errors {arg}, warnings {arg2}, messages {arg3}";
		string value16 = "Log".PadRight(11);
		StringBuilder stringBuilder25 = stringBuilder.Append(value16);
		StringBuilder stringBuilder26 = stringBuilder25.AppendLine(value15);
		StringBuilder stringBuilder27 = stringBuilder.AppendLine();
		StringBuilder stringBuilder28 = stringBuilder.AppendLine("Note");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ rsp+38]");
		string value17;
		if (string.IsNullOrWhiteSpace((string)0))
		{
			value17 = "(none)";
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ rsp+38]");
			value17 = ((string)0).Trim();
		}
		StringBuilder stringBuilder29 = stringBuilder.AppendLine(value17);
		LogRecorder.CopyEntries(entries);
		StringBuilder stringBuilder30 = stringBuilder.AppendLine();
		StringBuilder stringBuilder31 = stringBuilder.AppendLine("Latest errors and warnings, newest first");
		List<LogEntry> list = entries;
		bool flag26 = (nint)entries < 0;
		object obj51 = list._size - 1;
		object obj52 = 0;
		object obj53 = 0;
		object obj55;
		if (!flag26)
		{
			object obj54;
			LogEntry logEntry = default;
			object obj59;
			do
			{
				BugReportsConfig bugReportsConfig = config;
				bool flag27 = (nint)obj52 >= bugReportsConfig.SummaryProblemCount__BackingField;
				obj54 = obj52;
				obj55 = obj53;
				if (flag27)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				object obj56 = logEntry.Type__BackingField - 1;
				bool flag28 = (nint)obj56 < 0;
				bool flag30;
				if (logEntry.Type__BackingField > LogType.Assert)
				{
					object obj57 = logEntry.Type__BackingField - 4;
					flag28 = (nint)obj57 < 0;
					if (logEntry.Type__BackingField != LogType.Exception)
					{
						object obj58 = logEntry.Type__BackingField - 2;
						flag28 = (nint)obj58 < 0;
						bool flag29 = logEntry.Type__BackingField != LogType.Warning;
						obj55 = 0;
						flag30 = flag28;
						if (flag29)
						{
							goto IL_1541;
						}
					}
				}
				StringBuilder stringBuilder32 = stringBuilder.AppendLine();
				AppendEntry(stringBuilder, logEntry);
				obj52++;
				obj55 = 0;
				flag30 = flag28;
				goto IL_1541;
				IL_1541:
				obj51--;
				obj59 = !flag30;
				obj54 = obj52;
				obj53 = obj55;
			}
			while (obj59 != null);
			if (obj54 != null)
			{
				goto IL_12f3;
			}
		}
		StringBuilder stringBuilder33 = stringBuilder.AppendLine("(none)");
		obj55 = 0;
		goto IL_12f3;
		IL_14e6:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ rsp-50]");
		string value18 = $"{0:hh\\:mm\\:ss} since launch, scene {name}, state {obj47}";
		string value19 = "Session".PadRight(11);
		StringBuilder stringBuilder34 = stringBuilder14.Append(value19);
		StringBuilder stringBuilder35 = stringBuilder34.AppendLine(value18);
		object arg4;
		string format;
		if (!screenshot)
		{
			if (!isScreenshotSkippedForHdr)
			{
				value6 = "none";
				goto IL_0dc8;
			}
			object obj60 = obj3 - 80;
			_ = screenshotTakenAt;
			arg4 = (DateTime)obj60;
			format = "skipped at {0:HH:mm:ss}, as the last pause or debug menu opened: HDR output was on, and Unity can't capture an HDR screen";
		}
		else
		{
			object obj61 = obj3 - 56;
			_ = screenshotTakenAt;
			arg4 = (DateTime)obj61;
			format = "taken {0:HH:mm:ss}, as the last pause or debug menu opened";
		}
		string text15 = string.Format(format, arg4);
		value6 = text15;
		goto IL_0dc8;
		IL_130a:
		throw new NullReferenceException();
		IL_12f3:
		nint num12 = (nint)stringBuilder;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1984 @ rdx_v125 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)");
		string result = default;
		return result;
		IL_1347:
		return (string)(object)new IndexOutOfRangeException();
	}

	private string DescribeBuild()
	{
		//IL_00ad: Expected I, but got Obj
		//IL_00bd: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
		object obj = default;
		object obj2;
		if (obj != null)
		{
			obj2 = "editor";
		}
		else
		{
			bool isDebugBuild = Debug.isDebugBuild;
			bool flag = !isDebugBuild;
			obj2 = "release build";
			if (!flag)
			{
				obj2 = "development build";
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
		object obj3 = default;
		string text;
		if (obj3 != null)
		{
			nint num = (nint)typeof(string);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v177 @ rax_v24 (Il2CppClass<System.String>)+98]");
			object obj4 = 0;
			text = (string)obj4;
		}
		else
		{
			string buildGUID = Application.buildGUID;
			string text2 = ", build " + buildGUID;
			text = text2;
		}
		string[] array = new string[7];
		string version = Application.version;
		if (array.Length > 0)
		{
			array[0] = version;
			if (array.Length > 1)
			{
				array[1] = " demo";
				if (array.Length > 2)
				{
					array[2] = ", ";
					if (array.Length > 3)
					{
						array[3] = (string)obj2;
						if (array.Length > 4)
						{
							array[4] = ", Unity ";
							string unityVersion = Application.unityVersion;
							if (array.Length > 5)
							{
								array[5] = unityVersion;
								if (array.Length > 6)
								{
									array[6] = text;
									return string.Concat(array);
								}
							}
						}
					}
				}
			}
		}
		return (string)(object)new IndexOutOfRangeException();
	}

	private unsafe static string DescribeScreen()
	{
		//IL_001d: Expected Obj, but got I4
		//IL_0022: Expected I, but got Obj
		//IL_0068: Expected I4, but got Obj
		//IL_006c: Expected I, but got Obj
		//IL_0088: Expected Obj, but got Ref
		//IL_0096: Expected I, but got Obj
		//IL_00c9: Expected I, but got Obj
		//IL_00d9: Expected Obj, but got I
		//IL_013c: Expected Obj, but got I
		//IL_0145: Expected I4, but got Obj
		//IL_0173: Expected I, but got Obj
		//IL_0183: Expected Obj, but got I
		//IL_020d: Expected F8, but got Obj
		//IL_023b: Expected I, but got Obj
		//IL_024b: Expected Obj, but got I
		//IL_026d: Expected Obj, but got I4
		//IL_0276: Expected Obj, but got I4
		//IL_02d7: Expected I4, but got Obj
		//IL_0300: Expected I, but got Obj
		//IL_0310: Expected Obj, but got I
		//IL_0332: Expected Obj, but got I4
		//IL_033b: Expected Obj, but got I4
		//IL_039c: Expected I4, but got Obj
		//IL_03c5: Expected I, but got Obj
		//IL_03d5: Expected Obj, but got I
		//IL_03f7: Expected Obj, but got I4
		//IL_0400: Expected Obj, but got I4
		//IL_0461: Expected I4, but got Obj
		//IL_048a: Expected I, but got Obj
		//IL_049a: Expected Obj, but got I
		//IL_04bc: Expected Obj, but got I4
		//IL_04c5: Expected Obj, but got I4
		//IL_053d: Expected I, but got Obj
		//IL_054d: Expected Obj, but got I
		//IL_056f: Expected Obj, but got I4
		//IL_0578: Expected Obj, but got I4
		//IL_05eb: Expected I4, but got Obj
		//IL_0614: Expected I, but got Obj
		//IL_0624: Expected Obj, but got I
		//IL_0646: Expected Obj, but got I4
		//IL_064f: Expected Obj, but got I4
		//IL_06b0: Expected I4, but got Obj
		//IL_06de: Expected I, but got Obj
		//IL_06ee: Expected Obj, but got I
		//IL_0710: Expected Obj, but got I4
		//IL_0719: Expected Obj, but got I4
		Resolution currentResolution = Screen.currentResolution;
		string[] names = QualitySettings.names;
		int qualityLevel = QualitySettings.GetQualityLevel();
		bool flag = names == null;
		object obj = 0;
		nint num = unchecked((nint)null);
		if (!flag)
		{
			if (qualityLevel < names.Length)
			{
				object[] array = new object[9];
				object obj2 = default;
				nint num2 = (nint)(object)(int)obj2;
				bool flag2 = array == null;
				obj = (object)(&obj2);
				num = (nint)typeof(int);
				if (flag2)
				{
					goto IL_077f;
				}
				if (num2 != 0)
				{
					nint num3 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v397 @ rdx_v66 (Il2CppClass<System.Object[]>)+40]");
					obj = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					object obj3 = default;
					bool flag3 = obj3 == null;
					num = num2;
					if (flag3)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						object obj4 = default;
						throw obj4;
					}
				}
				if (array.Length > 0)
				{
					array[0] = num2;
					object obj6 = default;
					object obj5 = (int)obj6;
					if (obj5 != null)
					{
						nint num4 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v499 @ rdx_v64 (Il2CppClass<System.Object[]>)+40]");
						object obj7 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						object obj8 = default;
						bool flag4 = obj8 == null;
						object obj9 = obj5;
						if (flag4)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							object obj10 = default;
							throw obj10;
						}
					}
					if (array.Length > 1)
					{
						array[1] = obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm1,rcx\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rax\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"divsd xmm1,xmm0\"");
						object obj12 = default;
						object obj11 = (double)obj12;
						if (obj11 != null)
						{
							nint num5 = (nint)array;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v574 @ rdx_v62 (Il2CppClass<System.Object[]>)+40]");
							object obj13 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							object obj14 = default;
							bool flag5 = obj14 == null;
							object obj15 = 0;
							object obj16 = 0;
							object obj17 = obj11;
							if (flag5)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								object obj18 = default;
								throw obj18;
							}
						}
						if (array.Length > 2)
						{
							array[2] = obj11;
							FullScreenMode fullScreenMode = Screen.fullScreenMode;
							object obj20 = default;
							object obj19 = (FullScreenMode)obj20;
							if (obj19 != null)
							{
								nint num6 = (nint)array;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v684 @ rdx_v60 (Il2CppClass<System.Object[]>)+40]");
								object obj21 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
								object obj22 = default;
								bool flag6 = obj22 == null;
								object obj15 = 0;
								object obj16 = 0;
								object obj23 = obj19;
								if (flag6)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
									object obj24 = default;
									throw obj24;
								}
							}
							if (array.Length > 3)
							{
								array[3] = obj19;
								int width = Screen.width;
								object obj26 = default;
								object obj25 = (int)obj26;
								if (obj25 != null)
								{
									nint num7 = (nint)array;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v759 @ rdx_v58 (Il2CppClass<System.Object[]>)+40]");
									object obj27 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
									object obj28 = default;
									bool flag7 = obj28 == null;
									object obj15 = 0;
									object obj16 = 0;
									object obj29 = obj25;
									if (flag7)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
										object obj30 = default;
										throw obj30;
									}
								}
								if (array.Length > 4)
								{
									array[4] = obj25;
									int height = Screen.height;
									object obj32 = default;
									object obj31 = (int)obj32;
									if (obj31 != null)
									{
										nint num8 = (nint)array;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v850 @ rdx_v56 (Il2CppClass<System.Object[]>)+40]");
										object obj33 = 0;
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
										object obj34 = default;
										bool flag8 = obj34 == null;
										object obj15 = 0;
										object obj16 = 0;
										object obj35 = obj31;
										if (flag8)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
											string text = default;
											throw text;
										}
									}
									if (array.Length > 5)
									{
										array[5] = obj31;
										if (names[qualityLevel] != null)
										{
											nint num9 = (nint)array;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v875 @ rdx_v54 (Il2CppClass<System.Object[]>)+40]");
											object obj36 = 0;
											Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
											object obj37 = default;
											bool flag9 = obj37 == null;
											object obj15 = 0;
											object obj16 = 0;
											string text2 = names[qualityLevel];
											if (flag9)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
												object obj38 = default;
												throw obj38;
											}
										}
										if (array.Length > 6)
										{
											array[6] = names[qualityLevel];
											int vSyncCount = QualitySettings.vSyncCount;
											object obj40 = default;
											object obj39 = (int)obj40;
											if (obj39 != null)
											{
												nint num10 = (nint)array;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v906 @ rdx_v52 (Il2CppClass<System.Object[]>)+40]");
												object obj41 = 0;
												Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
												object obj42 = default;
												bool flag10 = obj42 == null;
												object obj15 = 0;
												object obj16 = 0;
												object obj43 = obj39;
												if (flag10)
												{
													Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
													object obj44 = default;
													throw obj44;
												}
											}
											if (array.Length > 7)
											{
												array[7] = obj39;
												int targetFrameRate = Application.targetFrameRate;
												object obj46 = default;
												object obj45 = (int)obj46;
												if (obj45 != null)
												{
													nint num11 = (nint)array;
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v950 @ rdx_v50 (Il2CppClass<System.Object[]>)+40]");
													object obj47 = 0;
													Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
													object obj48 = default;
													bool flag11 = obj48 == null;
													object obj15 = 0;
													object obj16 = 0;
													object obj49 = obj45;
													if (flag11)
													{
														Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
														object obj50 = default;
														throw obj50;
													}
												}
												if (array.Length > 8)
												{
													array[8] = obj45;
													return string.Format("{0} x {1} @ {2:0.#} Hz, {3}, window {4} x {5}, quality {6}, vSync {7}, FPS cap {8}", array);
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return (string)(object)new IndexOutOfRangeException();
		}
		goto IL_077f;
		IL_077f:
		throw new NullReferenceException();
	}

	private string DescribeScreenshot()
	{
		//IL_006a: Expected VT, but got Obj
		//IL_0049: Expected VT, but got Obj
		bool flag = screenshot;
		object arg;
		object obj = default;
		string format;
		if (!flag)
		{
			if (isScreenshotSkippedForHdr == flag)
			{
				return "none";
			}
			arg = (DateTime)obj;
			format = "skipped at {0:HH:mm:ss}, as the last pause or debug menu opened: HDR output was on, and Unity can't capture an HDR screen";
		}
		else
		{
			arg = (DateTime)obj;
			format = "taken {0:HH:mm:ss}, as the last pause or debug menu opened";
		}
		return string.Format(format, arg);
	}

	private unsafe string DescribeProgress()
	{
		//IL_005f: Expected I, but got Obj
		//IL_0068: Expected Obj, but got I4
		//IL_007e: Expected I, but got Obj
		//IL_0111: Expected Obj, but got I
		//IL_00b6: Expected Obj, but got I
		//IL_00bb: Expected I, but got Obj
		//IL_085b: Expected Obj, but got I
		//IL_088e: Expected Obj, but got Ref
		//IL_0893: Expected I, but got Obj
		//IL_0898: Expected I, but got Obj
		//IL_014f: Expected Obj, but got Ref
		//IL_0154: Expected I, but got Obj
		//IL_018e: Expected Obj, but got I
		//IL_01a4: Expected Obj, but got I
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected Obj, but got Unknown
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected Obj, but got Unknown
		//IL_08ad: Expected Obj, but got I
		//IL_01f2: Expected Obj, but got I
		//IL_0296: Expected I, but got Obj
		//IL_029b: Expected I, but got Obj
		//IL_08e2: Expected Obj, but got I
		//IL_02b0: Expected Obj, but got I
		//IL_035e: Expected Obj, but got I
		//IL_049b: Expected I4, but got Obj
		//IL_0430: Expected I, but got Obj
		//IL_046a: Expected Obj, but got I4
		//IL_04c9: Expected I, but got Obj
		//IL_04d9: Expected Obj, but got I
		//IL_0503: Expected Obj, but got I4
		//IL_05a7: Expected I, but got Obj
		//IL_05b7: Expected Obj, but got I
		//IL_05e1: Expected Obj, but got I4
		//IL_0637: Expected I4, but got Obj
		//IL_06cb: Expected I4, but got Obj
		//IL_0660: Expected I, but got Obj
		//IL_0670: Expected Obj, but got I
		//IL_069a: Expected Obj, but got I4
		//IL_06f9: Expected I, but got Obj
		//IL_0709: Expected Obj, but got I
		//IL_0733: Expected Obj, but got I4
		//IL_0780: Expected I, but got Obj
		//IL_0790: Expected Obj, but got I
		//IL_07ba: Expected Obj, but got I4
		bool flag = playerProgressService == null;
		IFormatProvider formatProvider = (IFormatProvider)playerProgressService;
		IntPtr intPtr = default;
		nint num = intPtr;
		BugReportService bugReportService = this;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj == null)
			{
				return "not loaded";
			}
			ICurrencyService currencyService = this.currencyService;
			bool flag2 = this.currencyService == null;
			formatProvider = (IFormatProvider)playerProgressService;
			num = (nint)typeof(IPlayerProgressService);
			bugReportService = (BugReportService)2;
			if (!flag2)
			{
				nint num2 = (nint)currencyService;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ r10_v11 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_00f2;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ r10_v11 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+90]");
				object obj2 = 0;
				nint num3 = unchecked((nint)null);
				while (true)
				{
					object obj3 = num3 + num3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ r8_v23+v356 @ rax_v82*8]");
					if (0 == (nint)typeof(ICurrencyService))
					{
						break;
					}
					num3++;
					nint num4 = num3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ r10_v11 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
					if (num4 < 0)
					{
						continue;
					}
					goto IL_00f2;
				}
				object obj4 = num3 + num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ r8_v23+8+v470 @ rcx_v65*8]");
				object obj5 = (nint)0 + (nint)3;
				object obj6 = obj5 + 19;
				object obj7 = obj6 << 4;
				object obj8 = obj7 + num2;
				goto IL_0101;
			}
		}
		goto IL_080c;
		IL_0101:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v467 @ rax_v29+8]");
		object obj9 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v467 @ rax_v29] (should have been resolved before IL gen)");
		object obj10 = default;
		BugReportService bugReportService2 = default;
		if (obj10 != null)
		{
			bool flag3 = bugReportService2 == null;
			formatProvider = (IFormatProvider)(&bugReportService2);
			num = unchecked((nint)null);
			bugReportService = bugReportService2;
			if (flag3)
			{
				goto IL_080c;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805D99E0");
			bugReportService = bugReportService2;
		}
		else
		{
			bugReportService = (BugReportService)this.currencyService;
		}
		formatProvider = (IFormatProvider)(&bugReportService2);
		num = unchecked((nint)null);
		nint num5 = unchecked((nint)null);
		object obj12 = default;
		object obj14 = default;
		ulong num7 = default;
		object obj17 = default;
		object obj18 = default;
		object obj20 = default;
		object obj22 = default;
		string text2 = default;
		long num10 = default;
		object obj25 = default;
		object obj26 = default;
		object obj28 = default;
		object obj30 = default;
		object obj32 = default;
		object obj34 = default;
		object obj36 = default;
		object obj38 = default;
		object obj40 = default;
		object obj42 = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v26+30]");
			object obj11 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v26+30]");
			if ((nint)0 == 0)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v33+10]");
			bugReportService = (BugReportService)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v33+10]");
			if ((nint)0 == 0)
			{
				break;
			}
			if (num < (nint)bugReportService.entries)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				bool flag4 = obj12 == null;
				formatProvider = null;
				num = num5;
				if (flag4)
				{
					break;
				}
				num5++;
				formatProvider = null;
				num = num5;
				continue;
			}
			num = unchecked((nint)null);
			nint num6 = unchecked((nint)null);
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v26+38]");
				object obj13 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v26+38]");
				if ((nint)0 == 0)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rax_v35+10]");
				bugReportService = (BugReportService)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rax_v35+10]");
				if ((nint)0 == 0)
				{
					break;
				}
				if (num < (nint)bugReportService.entries)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					bool flag5 = obj14 == null;
					formatProvider = null;
					num = num6;
					if (flag5)
					{
						break;
					}
					num6++;
					formatProvider = null;
					num = num6;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v26+48]");
				object obj15 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v26+48]");
				if ((nint)0 == 0)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rax_v36+18]");
				bool flag6 = (nint)0 == 0;
				object obj16 = "closed";
				if (!flag6)
				{
					obj16 = "open";
				}
				object[] array = new object[6];
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839292A5]");
				if ((nint)0 == 0)
				{
					_ = 1;
				}
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text = num7.ToString("N0", invariantCulture);
				if (array != null)
				{
					if (text != null)
					{
						nint num8 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v977 @ rdx_v55 (Il2CppClass<System.Object[]>)+40]");
						num = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						bool flag7 = obj17 == null;
						formatProvider = invariantCulture;
						obj9 = 0;
						bugReportService = (BugReportService)(object)text;
						if (flag7)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							throw obj18;
						}
					}
					array[0] = text;
					object obj19 = (int)obj20;
					if (obj19 != null)
					{
						nint num9 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1005 @ rdx_v53 (Il2CppClass<System.Object[]>)+40]");
						object obj21 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						bool flag8 = obj22 == null;
						formatProvider = invariantCulture;
						obj9 = 0;
						object obj23 = obj19;
						if (flag8)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							throw text2;
						}
					}
					array[1] = obj19;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839292A4]");
					if ((nint)0 == 0)
					{
						_ = 1;
					}
					CultureInfo invariantCulture2 = CultureInfo.InvariantCulture;
					string text3 = num10.ToString("N0", invariantCulture2);
					if (text3 != null)
					{
						nint num11 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1064 @ rdx_v51 (Il2CppClass<System.Object[]>)+40]");
						object obj24 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						bool flag9 = obj25 == null;
						formatProvider = invariantCulture2;
						obj9 = 0;
						string text4 = text3;
						if (flag9)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							throw obj26;
						}
					}
					array[2] = text3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v26+50]");
					if ((nint)0 != 0)
					{
						object obj27 = (int)obj28;
						if (obj27 != null)
						{
							nint num12 = (nint)array;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1091 @ rdx_v49 (Il2CppClass<System.Object[]>)+40]");
							object obj29 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							bool flag10 = obj30 == null;
							formatProvider = invariantCulture2;
							obj9 = 0;
							object obj31 = obj27;
							if (flag10)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								throw obj32;
							}
						}
						array[3] = obj27;
						object obj33 = (int)obj34;
						if (obj33 != null)
						{
							nint num13 = (nint)array;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1120 @ rdx_v47 (Il2CppClass<System.Object[]>)+40]");
							object obj35 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							bool flag11 = obj36 == null;
							formatProvider = invariantCulture2;
							obj9 = 0;
							object obj37 = obj33;
							if (flag11)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								throw obj38;
							}
						}
						array[4] = obj33;
						if (obj16 != null)
						{
							nint num14 = (nint)array;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1145 @ rdx_v45 (Il2CppClass<System.Object[]>)+40]");
							object obj39 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							bool flag12 = obj40 == null;
							formatProvider = invariantCulture2;
							obj9 = 0;
							object obj41 = obj16;
							if (flag12)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								throw obj42;
							}
						}
						array[5] = obj16;
						return string.Format("{0} Bills, {1} upgrade nodes, {2} tickets paid, {3} notes found ({4} read), vault {5}", array);
					}
				}
				return (string)(object)new NullReferenceException();
			}
			break;
		}
		goto IL_080c;
		IL_00f2:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0101;
		IL_080c:
		throw new NullReferenceException();
	}

	private string DescribeAnalyticsId()
	{
		if (analyticsService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			string value = default;
			if (string.IsNullOrEmpty(value))
			{
				return "none";
			}
			if (analyticsService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				string result = default;
				return result;
			}
		}
		return (string)(object)new NullReferenceException();
	}

	private unsafe string DescribeCheats()
	{
		//IL_00a3: Expected Obj, but got I4
		//IL_025f: Expected Obj, but got Ref
		//IL_00c9: Expected Obj, but got Ref
		//IL_01b6: Expected I, but got Obj
		//IL_019a: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929297]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		if (cheatsUsed != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1816B5470");
			object obj = default;
			if (obj == null)
			{
				return "none";
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (cheatsUsed != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1815598D0");
				object obj3 = default;
				object obj2 = obj3;
				object obj4 = 0;
				object obj5 = default;
				object obj6 = default;
				string value = default;
				int value2 = default;
				object obj7 = default;
				StringBuilder stringBuilder2;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181741530");
					if (obj5 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BCED50");
					bool flag = stringBuilder == null;
					stringBuilder2 = (StringBuilder)(&obj6);
					if (!flag)
					{
						int length = stringBuilder.Length;
						if (length > 0)
						{
							StringBuilder stringBuilder3 = stringBuilder.Append("; ");
						}
						StringBuilder stringBuilder4 = stringBuilder.Append(value);
						if (stringBuilder4 != null)
						{
							StringBuilder stringBuilder5 = stringBuilder4.Append(" x");
							if (stringBuilder5 != null)
							{
								StringBuilder stringBuilder6 = stringBuilder5.Append(value2);
								obj2 = obj7;
								obj4 = 0;
								continue;
							}
							throw new NullReferenceException();
						}
						throw new NullReferenceException();
					}
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				bool flag2 = stringBuilder == null;
				object obj8 = default;
				stringBuilder2 = (StringBuilder)(&obj8);
				if (!flag2)
				{
					nint num = (nint)stringBuilder;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v412 @ rdx_v11 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)");
					string result = default;
					return result;
				}
			}
		}
		throw new NullReferenceException();
	}

	private void AppendProblems(StringBuilder summary)
	{
		//IL_006c: Expected Obj, but got I4
		//IL_0075: Expected Obj, but got I4
		//IL_00e0: Expected Obj, but got I4
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected Obj, but got Unknown
		//IL_0127: Expected Obj, but got I4
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected Obj, but got Unknown
		//IL_0237: Expected Obj, but got I4
		//IL_016b: Expected Obj, but got I4
		LogRecorder.CopyEntries(entries);
		StringBuilder stringBuilder = summary.AppendLine();
		StringBuilder stringBuilder2 = summary.AppendLine("Latest errors and warnings, newest first");
		List<LogEntry> list = entries;
		bool flag = (nint)entries < 0;
		object obj = list._size - 1;
		object obj2 = 0;
		if (!flag)
		{
			object obj3;
			LogEntry logEntry = default;
			object obj7;
			do
			{
				BugReportsConfig bugReportsConfig = config;
				bool flag2 = (nint)obj2 >= bugReportsConfig.SummaryProblemCount__BackingField;
				obj3 = obj2;
				if (flag2)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				object obj4 = logEntry.Type__BackingField - 1;
				bool flag3 = (nint)obj4 < 0;
				bool flag5;
				if (logEntry.Type__BackingField > LogType.Assert)
				{
					object obj5 = logEntry.Type__BackingField - 4;
					flag3 = (nint)obj5 < 0;
					if (logEntry.Type__BackingField != LogType.Exception)
					{
						object obj6 = logEntry.Type__BackingField - 2;
						flag3 = (nint)obj6 < 0;
						bool flag4 = logEntry.Type__BackingField != LogType.Warning;
						flag5 = flag3;
						if (flag4)
						{
							goto IL_021e;
						}
					}
				}
				StringBuilder stringBuilder3 = summary.AppendLine();
				AppendEntry(summary, logEntry);
				obj2++;
				flag5 = flag3;
				goto IL_021e;
				IL_021e:
				obj--;
				obj7 = !flag5;
				obj3 = obj2;
			}
			while (obj7 != null);
			if (obj3 != null)
			{
				return;
			}
		}
		StringBuilder stringBuilder4 = summary.AppendLine("(none)");
	}

	private string WriteRecordedLog()
	{
		//IL_0051: Expected Obj, but got I4
		//IL_005a: Expected Obj, but got I4
		//IL_011e: Expected I, but got Obj
		//IL_012e: Expected Obj, but got I
		//IL_013e: Expected Obj, but got I
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		//IL_00e2: Expected Obj, but got I4
		LogRecorder.CopyEntries(entries);
		StringBuilder stringBuilder = new StringBuilder();
		List<LogEntry> list = entries;
		if (entries != null)
		{
			object obj = 0;
			object obj2 = 0;
			List<LogEntry> list2 = entries;
			LogEntry entry = default;
			while (true)
			{
				if ((nint)obj2 < list._size)
				{
					if (list2 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					AppendEntry(stringBuilder, entry);
					list2 = entries;
					obj++;
					if (entries == null)
					{
						break;
					}
					object obj3 = 0;
					obj2 = obj;
					list = entries;
					continue;
				}
				if (stringBuilder != null)
				{
					nint num = (nint)stringBuilder;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ rdx_v6 (Il2CppClass<System.Text.StringBuilder>)+160]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ rdx_v6 (Il2CppClass<System.Text.StringBuilder>)+168]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v155 @ rax_v10 (should have been resolved before IL gen)");
				}
				break;
			}
		}
		return (string)(object)new NullReferenceException();
	}

	private static void AppendEntry(StringBuilder text, LogEntry entry)
	{
		//IL_007c: Expected I4, but got Obj
		StringBuilder stringBuilder = text.Append('[');
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		DateTime dateTime = default;
		string value = dateTime.ToString("HH:mm:ss.fff", invariantCulture);
		StringBuilder stringBuilder2 = stringBuilder.Append(value);
		StringBuilder stringBuilder3 = stringBuilder2.Append("] ");
		object obj = default;
		object value2 = (LogType)obj;
		StringBuilder stringBuilder4 = stringBuilder3.Append(value2);
		if (entry.RepeatCount__BackingField > 1)
		{
			StringBuilder stringBuilder5 = text.Append(" x");
			StringBuilder stringBuilder6 = stringBuilder5.Append(entry.RepeatCount__BackingField);
		}
		StringBuilder stringBuilder7 = text.AppendLine();
		string value3 = entry.Message__BackingField.TrimEnd();
		StringBuilder stringBuilder8 = text.AppendLine(value3);
		string text2 = entry.StackTrace__BackingField;
		if (text2._stringLength > 0)
		{
			string value4 = text2.TrimEnd();
			StringBuilder stringBuilder9 = text.AppendLine(value4);
		}
	}

	private string WriteDiscordMessage(string note)
	{
		//IL_02c7: Expected I, but got Obj
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected Obj, but got Unknown
		//IL_0220: Expected Obj, but got I4
		//IL_0232: Expected Obj, but got I4
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Expected Obj, but got Unknown
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder.Append("**Bug report**, ");
		string value = DescribeBuild();
		StringBuilder stringBuilder3 = stringBuilder2.Append(value);
		StringBuilder stringBuilder4 = stringBuilder3.AppendLine();
		string operatingSystem = SystemInfo.operatingSystem;
		StringBuilder stringBuilder5 = stringBuilder.Append(operatingSystem);
		StringBuilder stringBuilder6 = stringBuilder5.Append(", ");
		string graphicsDeviceName = SystemInfo.graphicsDeviceName;
		StringBuilder stringBuilder7 = stringBuilder6.Append(graphicsDeviceName);
		StringBuilder stringBuilder8 = stringBuilder7.Append(", scene ");
		Scene activeScene = SceneManager.GetActiveScene();
		Scene scene = default;
		string name = scene.name;
		StringBuilder stringBuilder9 = stringBuilder8.Append(name);
		StringBuilder stringBuilder10 = stringBuilder.Append(", errors ");
		int errorCount = LogRecorder.ErrorCount;
		StringBuilder stringBuilder11 = stringBuilder10.Append(errorCount);
		StringBuilder stringBuilder12 = stringBuilder11.Append(", warnings ");
		int warningCount = LogRecorder.WarningCount;
		StringBuilder stringBuilder13 = stringBuilder12.Append(warningCount);
		StringBuilder stringBuilder14 = stringBuilder13.AppendLine();
		StringBuilder stringBuilder15 = stringBuilder.Append("Analytics ID ");
		string value2 = DescribeAnalyticsId();
		StringBuilder stringBuilder16 = stringBuilder15.Append(value2);
		StringBuilder stringBuilder17 = stringBuilder16.AppendLine();
		bool flag = string.IsNullOrWhiteSpace(note);
		StringSplitOptions stringSplitOptions = StringSplitOptions.None;
		if (!flag)
		{
			string text = note.Trim();
			string[] array = text.Split('\n');
			object obj = array + 32;
			object obj2 = 0;
			stringSplitOptions = StringSplitOptions.None;
			object obj3 = 0;
			while ((nint)obj3 < array.Length)
			{
				StringBuilder stringBuilder18 = stringBuilder.Append("> ");
				if ((nint)obj2 < array.Length)
				{
					string value3 = ((string)obj).TrimEnd();
					StringBuilder stringBuilder19 = stringBuilder18.AppendLine(value3);
					obj2++;
					obj += 8;
					stringSplitOptions = StringSplitOptions.None;
					obj3 = obj2;
					continue;
				}
				return (string)(object)new IndexOutOfRangeException();
			}
		}
		nint num = (nint)stringBuilder;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v509 @ rdx_v25 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)");
		string result = default;
		return result;
	}

	private List<ReportFile> CollectFiles()
	{
		//IL_002a: Expected Obj, but got I4
		//IL_005c: Expected Obj, but got I4
		//IL_0337: Expected Obj, but got I4
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Expected Obj, but got Unknown
		//IL_036f: Expected Obj, but got I4
		//IL_0378: Expected Obj, but got I4
		//IL_00bb: Expected I, but got Obj
		//IL_00cb: Expected Obj, but got I
		//IL_0107: Expected Obj, but got I
		//IL_0189: Expected Obj, but got I
		//IL_01f0: Expected Obj, but got I
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Expected Obj, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected VT, but got Unknown
		//IL_03cc: Expected Obj, but got I4
		//IL_0270: Expected Obj, but got I
		//IL_0415: Expected Obj, but got I
		//IL_04bb: Expected Obj, but got I
		//IL_0522: Expected Obj, but got I
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Expected Obj, but got Unknown
		//IL_055a: Expected Obj, but got I4
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Expected VT, but got Unknown
		//IL_02e6: Expected Obj, but got I4
		//IL_0575: Expected Obj, but got I
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Expected VT, but got Unknown
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Expected Obj, but got Unknown
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Expected Obj, but got Unknown
		//IL_0606: Expected Obj, but got I
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Expected Obj, but got Unknown
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Expected Obj, but got Unknown
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Expected Obj, but got Unknown
		List<ReportFile> list = new List<ReportFile>();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
		object obj = default;
		bool flag = obj != null;
		object obj2 = 0;
		object obj5 = default;
		if (!flag)
		{
			string consoleLogPath = Application.consoleLogPath;
			bool flag2 = string.IsNullOrEmpty(consoleLogPath);
			obj2 = 0;
			if (!flag2)
			{
				string consoleLogPath2 = Application.consoleLogPath;
				string directoryName = Path.GetDirectoryName(consoleLogPath2);
				bool flag3 = directoryName != null;
				string path = directoryName;
				if (!flag3)
				{
					nint num = (nint)typeof(string);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v359 @ rax_v78 (Il2CppClass<System.String>)+98]");
					object obj3 = 0;
					path = (string)obj3;
				}
				string consoleLogPath3 = Application.consoleLogPath;
				_ = 0;
				_ = 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+1C]");
				_ = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+10]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v317 @ rcx_v45+18]");
				if (num2 >= 0)
				{
					ReportFile item = (ReportFile)(obj5 - 40);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-58]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-48]");
					_ = 0;
					list.AddWithResize(item);
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
					object obj6 = (nint)0 + (nint)1;
					_ = 1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-58]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-50]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-47]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-43]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-41]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
					object obj7 = (nint)0 * (nint)2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
					object obj8 = 0 + obj7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-28]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-18]");
					_ = 0;
				}
				string text = Path.Combine(path, "Player-prev.log");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+1C]");
				_ = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+10]");
				object obj9 = 0;
				_ = 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ r8_v18+18]");
				if (num3 >= 0)
				{
					ReportFile item2 = (ReportFile)(obj5 - 40);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-40]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-30]");
					_ = 0;
					list.AddWithResize(item2);
					obj2 = 1;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
					object obj10 = (nint)0 + (nint)1;
					_ = 1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-40]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-38]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-2F]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-2B]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-29]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
					object obj11 = (nint)0 * (nint)2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
					object obj12 = 0 + obj11;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-28]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-18]");
					_ = 0;
					obj2 = 1;
				}
			}
		}
		ES3Settings eS3Settings = new ES3Settings();
		string fullPath = eS3Settings.FullPath;
		if (obj2 == null)
		{
			obj2 = 1;
		}
		string directoryName2 = Path.GetDirectoryName(fullPath);
		if (Directory.Exists(directoryName2))
		{
			string[] files = Directory.GetFiles(directoryName2, "*.es3", SearchOption.TopDirectoryOnly);
			object obj13 = files + 32;
			object obj14 = 0;
			object obj15 = 0;
			while ((nint)obj15 < files.Length)
			{
				if ((nint)obj14 < files.Length)
				{
					if (obj2 == null)
					{
						obj2 = 1;
					}
					string fileName = Path.GetFileName((string)obj13);
					string text2 = "Save/" + fileName;
					if ((nint)obj14 < files.Length)
					{
						_ = 0;
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+1C]");
						_ = (nint)0 + (nint)1;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+10]");
						object obj16 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
						nint num4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v526 @ rdx_v21+18]");
						if (num4 >= 0)
						{
							ReportFile item3 = (ReportFile)(obj5 - 40);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-40]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-30]");
							_ = 0;
							list.AddWithResize(item3);
							obj14++;
							obj13 += 8;
							obj15 = obj14;
							continue;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
						object obj17 = (nint)0 + (nint)1;
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-40]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-38]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-2F]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-2B]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-29]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
						nint num5 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v526 @ rdx_v21+18]");
						if (num5 < 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
							object obj18 = (nint)0 * (nint)2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
							object obj19 = 0 + obj18;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-28]");
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rsp-18]");
							_ = 0;
							obj14++;
							obj13 += 8;
							obj15 = obj14;
							continue;
						}
					}
				}
				return (List<ReportFile>)(object)new IndexOutOfRangeException();
			}
		}
		if (DidLastSessionEndUnexpectedly__BackingField)
		{
			CollectCrashFiles(list);
		}
		return list;
	}

	private static void CollectCrashFiles(List<ReportFile> files)
	{
		//IL_006a: Expected Obj, but got I4
		//IL_00bc: Expected Obj, but got I4
		//IL_00d8: Expected I, but got Obj
		//IL_074b: Expected Obj, but got I
		//IL_075b: Expected Obj, but got I
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_0170: Expected Obj, but got I4
		//IL_017f: Expected Obj, but got I4
		//IL_0104: Expected I, but got Obj
		//IL_0114: Expected Obj, but got I
		//IL_04ea: Expected I, but got Obj
		//IL_07a8: Expected Obj, but got I4
		//IL_07c6: Expected Obj, but got I
		//IL_07d6: Expected Obj, but got I
		//IL_0506: Expected I, but got Obj
		//IL_058a: Expected I, but got Obj
		//IL_0532: Expected I, but got Obj
		//IL_0542: Expected Obj, but got I
		//IL_0210: Expected Obj, but got I
		//IL_05ca: Expected I, but got Obj
		//IL_0305: Expected Obj, but got I
		//IL_0618: Expected Obj, but got I
		//IL_0366: Expected Obj, but got I
		//IL_037c: Expected Obj, but got I
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Expected Obj, but got Unknown
		//IL_03a1: Expected Obj, but got I
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Expected Obj, but got Unknown
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Expected Obj, but got Unknown
		//IL_0261: Expected Obj, but got I
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Expected VT, but got Unknown
		//IL_027f: Expected Obj, but got I
		//IL_028f: Expected Obj, but got I
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Expected Obj, but got Unknown
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Expected Obj, but got Unknown
		//IL_069b: Expected Obj, but got I
		//IL_0702: Expected Obj, but got I
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Expected Obj, but got Unknown
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Expected VT, but got Unknown
		string tempPath = Path.GetTempPath();
		string companyName = Application.companyName;
		string productName = Application.productName;
		string path = Path.Combine(tempPath, companyName, productName, "Crashes");
		bool flag = Directory.Exists(path);
		bool flag2 = !flag;
		object obj = 0;
		object obj11 = default;
		if (!flag2)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			DirectoryInfo[] directories = directoryInfo.GetDirectories("Crash_*");
			bool flag3 = directories.Length == 0;
			obj = 0;
			if (!flag3)
			{
				nint num = (nint)typeof(_003C_003Ec);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v527 @ rcx_v51 (Il2CppClass<GameScripts.BugReports.BugReportService+<>c>)+98]");
				object CS_0024_003C_003E8__locals0 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v529 @ rax_v60+8]");
				Comparison<DirectoryInfo> comparison = (Comparison<DirectoryInfo>)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v529 @ rax_v60+8]");
				bool flag4 = (nint)0 != 0;
				string text = "Crashes";
				if (!flag4)
				{
					Comparison<DirectoryInfo> comparison2 = (DirectoryInfo a, DirectoryInfo b) =>
					{
						//IL_0065: Expected I4, but got Obj
						if (b != null)
						{
							DateTime lastWriteTimeUtc = b.LastWriteTimeUtc;
							if (a != null)
							{
								DateTime lastWriteTimeUtc2 = a.LastWriteTimeUtc;
								DateTime dateTime = default;
								return dateTime.CompareTo(lastWriteTimeUtc2);
							}
						}
						NullReferenceException ex = new NullReferenceException();
						return (int)ex;
					};
					nint num2 = (nint)typeof(_003C_003Ec);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v682 @ rax_v81 (Il2CppClass<GameScripts.BugReports.BugReportService+<>c>)+98]");
					object obj2 = 0;
					comparison = comparison2;
					text = null;
				}
				Array.Sort((System.__Canon[])(object)directories, (Comparison<System.__Canon>)comparison);
				FileInfo[] files2 = directories[0].GetFiles();
				object obj3 = files2 + 32;
				object obj4 = 0;
				nint num3 = 0;
				object obj5 = 0;
				string text3 = default;
				while (true)
				{
					bool flag5 = (nint)obj5 >= files2.Length;
					obj = 1;
					if (flag5)
					{
						break;
					}
					object obj6 = obj3;
					object obj7 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v899 @ rdx_v37+1C0] (should have been resolved before IL gen)");
					string text2 = "Crash/" + text3;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v912 @ rdx_v40+1B0] (should have been resolved before IL gen)");
					_ = 0;
					_ = 0;
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [files @ rcx (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+1C]");
					_ = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [files @ rcx (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+10]");
					object obj9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [files @ rcx (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
					num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [files @ rcx (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
					nint num5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v552 @ rdx_v44+18]");
					if (num5 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v565 @ rcx_v62 (Il2CppMethodInfo)+38]");
						object obj10 = 0;
						ReportFile item = (ReportFile)(obj11 - 32);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-40]");
						object obj12 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-30]");
						object obj13 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v934 @ r8_v30+58]");
						num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-40]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-30]");
						_ = 0;
						files.AddWithResize(item);
						obj4++;
						obj3 += 8;
						obj5 = obj4;
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [files @ rcx (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
						object obj14 = (nint)0 + (nint)1;
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-40]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-38]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-2F]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-2B]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-29]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-20]");
						object obj12 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [files @ rcx (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
						object obj15 = (nint)0 * (nint)2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [files @ rcx (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
						object obj16 = 0 + obj15;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-10]");
						object obj13 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-20]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-10]");
						_ = 0;
						obj4++;
						obj3 += 8;
						obj5 = obj4;
					}
				}
			}
		}
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
		string path2 = Path.Combine(folderPath, "Library", "Logs", "DiagnosticReports");
		RuntimePlatform platform = Application.platform;
		if (platform != RuntimePlatform.OSXPlayer || !Directory.Exists(path2))
		{
			return;
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(path2);
		string productName2 = Application.productName;
		string searchPattern = productName2 + "*";
		FileInfo[] files3 = directoryInfo2.GetFiles(searchPattern);
		if (files3.Length == 0)
		{
			return;
		}
		bool flag6 = obj != null;
		nint num6 = (nint)typeof(_003C_003Ec);
		if (!flag6)
		{
			num6 = (nint)typeof(_003C_003Ec);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v860 @ rcx_v27 (Il2CppClass<GameScripts.BugReports.BugReportService+<>c>)+98]");
		object CS_0024_003C_003E8__locals1 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v873 @ rax_v33+10]");
		Comparison<FileInfo> comparison3 = (Comparison<FileInfo>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v873 @ rax_v33+10]");
		bool flag7 = (nint)0 != 0;
		string text4 = "DiagnosticReports";
		if (!flag7)
		{
			Comparison<FileInfo> comparison4 = (FileInfo a, FileInfo b) =>
			{
				//IL_0065: Expected I4, but got Obj
				if (b != null)
				{
					DateTime lastWriteTimeUtc = b.LastWriteTimeUtc;
					if (a != null)
					{
						DateTime lastWriteTimeUtc2 = a.LastWriteTimeUtc;
						DateTime dateTime = default;
						return dateTime.CompareTo(lastWriteTimeUtc2);
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (int)ex;
			};
			nint num7 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v918 @ rax_v52 (Il2CppClass<GameScripts.BugReports.BugReportService+<>c>)+98]");
			object obj17 = 0;
			text4 = null;
			comparison3 = comparison4;
		}
		Array.Sort((System.__Canon[])(object)files3, (Comparison<System.__Canon>)comparison3);
		FileInfo fileInfo = files3[0];
		nint num8 = (nint)fileInfo;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v922 @ rdx_v19 (Il2CppClass<System.IO.FileInfo>)+1C0] (should have been resolved before IL gen)");
		string text6 = default;
		string text5 = "Crash/" + text6;
		FileInfo fileInfo2 = files3[0];
		nint num9 = (nint)fileInfo2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v929 @ rdx_v22 (Il2CppClass<System.IO.FileInfo>)+1B0] (should have been resolved before IL gen)");
		_ = 0;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [files @ rcx (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+1C]");
		_ = (nint)0 + (nint)1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [files @ rcx (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+10]");
		object obj18 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [files @ rcx (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
		nint num10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v699 @ rdx_v26+18]");
		if (num10 >= 0)
		{
			ReportFile item2 = (ReportFile)(obj11 - 32);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-30]");
			_ = 0;
			files.AddWithResize(item2);
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [files @ rcx (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
		object obj19 = (nint)0 + (nint)1;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-38]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-2F]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-2B]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-29]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [files @ rcx (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
		object obj20 = (nint)0 * (nint)2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [files @ rcx (System.Collections.Generic.List`1<GameScripts.BugReports.BugReportService+ReportFile>)+18]");
		object obj21 = 0 + obj20;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v11 @ rsp-10]");
		_ = 0;
	}

	private byte[] GetScreenshotJpg()
	{
		if (screenshotJpg == null && (bool)screenshot)
		{
			BugReportsConfig bugReportsConfig = config;
			if ((object)config == null)
			{
				return (byte[])(object)new NullReferenceException();
			}
			byte[] array = ImageConversion.EncodeToJPG(screenshot, bugReportsConfig.ScreenshotQuality__BackingField);
			screenshotJpg = array;
		}
		return screenshotJpg;
	}

	private string GetFreeReportPath()
	{
		//IL_0017: Expected VT, but got Obj
		//IL_00d0: Expected I4, but got Obj
		//IL_011c: Expected Obj, but got I4
		DateTime now = DateTime.Now;
		object obj = default;
		object arg = (DateTime)obj;
		string text = string.Format("{0}{1:yyyy-MM-dd HH-mm-ss}", "Report ", arg);
		string reportsFolder = ReportsFolder;
		string path = text + ".zip";
		string text2 = Path.Combine(reportsFolder, path);
		bool flag = File.Exists(text2);
		bool flag2 = !flag;
		string result = text2;
		if (!flag2)
		{
			object obj2 = default;
			bool flag3;
			do
			{
				string persistentDataPath = Application.persistentDataPath;
				string path2 = Path.Combine(persistentDataPath, "BugReports");
				object arg2 = (int)obj2;
				string path3 = $"{text} ({arg2}).zip";
				string text3 = Path.Combine(path2, path3);
				flag3 = File.Exists(text3);
				obj2 = 2;
				result = text3;
			}
			while (flag3);
		}
		return result;
	}

	private void DeleteOldReports()
	{
		//IL_005f: Expected I, but got Obj
		//IL_0177: Expected Obj, but got I
		//IL_0187: Expected Obj, but got I
		//IL_00e9: Expected Obj, but got I4
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		//IL_008b: Expected I, but got Obj
		//IL_009b: Expected Obj, but got I
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected Obj, but got Unknown
		string reportsFolder = ReportsFolder;
		DirectoryInfo directoryInfo = new DirectoryInfo(reportsFolder);
		FileInfo[] files = directoryInfo.GetFiles("Report *.zip");
		BugReportsConfig bugReportsConfig = config;
		if (files.Length <= bugReportsConfig.ReportsKept__BackingField)
		{
			return;
		}
		nint num = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ rcx_v11 (Il2CppClass<GameScripts.BugReports.BugReportService+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ rax_v10+18]");
		Comparison<FileInfo> comparison = (Comparison<FileInfo>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ rax_v10+18]");
		if ((nint)0 == 0)
		{
			Comparison<FileInfo> comparison2 = (FileInfo a, FileInfo b) =>
			{
				//IL_0065: Expected I4, but got Obj
				if (b != null)
				{
					DateTime creationTimeUtc = b.CreationTimeUtc;
					if (a != null)
					{
						DateTime creationTimeUtc2 = a.CreationTimeUtc;
						DateTime dateTime = default;
						return dateTime.CompareTo(creationTimeUtc2);
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (int)ex;
			};
			nint num2 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ rax_v19 (Il2CppClass<GameScripts.BugReports.BugReportService+<>c>)+98]");
			object obj = 0;
			comparison = comparison2;
		}
		Array.Sort((System.__Canon[])(object)files, (Comparison<System.__Canon>)comparison);
		BugReportsConfig bugReportsConfig2 = config;
		int num3 = bugReportsConfig2.ReportsKept__BackingField;
		object obj2 = bugReportsConfig2.ReportsKept__BackingField + 4;
		object obj3 = obj2 * 8;
		object obj4 = (object)files + obj3;
		while (num3 < files.Length)
		{
			object obj5 = obj4;
			object obj6 = obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v280 @ rdx_v9+1E0] (should have been resolved before IL gen)");
			num3++;
			obj4 += 8;
		}
	}

	private unsafe static void WriteZip(string path, string summary, string recordedLog, byte[] screenshot, List<ReportFile> files, long logTailBytes)
	{
		//IL_0065: Expected Obj, but got Ref
		//IL_0040: Expected I, but got Obj
		//IL_0050: Expected Obj, but got I
		//IL_0085: Expected Obj, but got Ref
		//IL_00b8: Expected I, but got Obj
		//IL_00ec: Expected Obj, but got I4
		//IL_0172: Expected Obj, but got I4
		//IL_0110: Expected I, but got Obj
		//IL_0135: Expected Obj, but got I4
		//IL_019d: Expected Obj, but got I4
		//IL_01bd: Expected VT, but got Ref
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Expected Obj, but got Unknown
		//IL_01d9: Expected Obj, but got I4
		string text = Path.GetDirectoryName(path);
		if (text == null)
		{
			nint num = (nint)typeof(string);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ rax_v36 (Il2CppClass<System.String>)+98]");
			object obj = 0;
			text = (string)obj;
		}
		DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
		FileStream fileStream = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
		Stream stream = default;
		object obj2 = (object)(&stream);
		ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Create);
		ZipArchive zip = default;
		object obj3 = (object)(&zip);
		Encoding uTF = Encoding.UTF8;
		bool flag = uTF == null;
		ZipArchive zipArchive2 = null;
		if (!flag)
		{
			nint num2 = (nint)uTF;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v136 @ r8_v4 (Il2CppClass<System.Text.Encoding>)+250] (should have been resolved before IL gen)");
			byte[] bytes = default;
			AddBytes(zip, "Summary.txt", bytes);
			bool flag2 = recordedLog == null;
			object obj4 = 0;
			if (!flag2)
			{
				Encoding uTF2 = Encoding.UTF8;
				nint num3 = (nint)uTF2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v263 @ r8_v18 (Il2CppClass<System.Text.Encoding>)+250] (should have been resolved before IL gen)");
				byte[] bytes2 = default;
				AddBytes(zip, "Log.txt", bytes2);
				obj4 = 0;
			}
			if (screenshot != null)
			{
				AddBytes(zip, "Screenshot.jpg", screenshot);
				obj4 = 0;
			}
			object obj5 = default;
			if (obj5 != null)
			{
				object obj6 = 0;
				object obj8 = default;
				long logTailBytes2 = default;
				while (true)
				{
					object obj7 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ stack_28+18]");
					if ((nint)obj7 >= 0)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF23B0");
					AddFile(zip, (ReportFile)(&obj8), logTailBytes2);
					obj6++;
					obj4 = 0;
				}
				if (obj3 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				}
				if (obj2 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				}
				return;
			}
			throw new NullReferenceException();
		}
		throw new NullReferenceException();
	}

	private static void AddText(ZipArchive zip, string entryName, string text)
	{
		//IL_0016: Expected I, but got Obj
		Encoding uTF = Encoding.UTF8;
		nint num = (nint)uTF;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v24 @ r8_v1 (Il2CppClass<System.Text.Encoding>)+250] (should have been resolved before IL gen)");
		byte[] bytes = default;
		AddBytes(zip, entryName, bytes);
	}

	private static void AddBytes(ZipArchive zip, string entryName, byte[] bytes)
	{
		//IL_004d: Expected I, but got Obj
		ZipArchiveEntry zipArchiveEntry = zip.CreateEntry(entryName);
		Stream stream = zipArchiveEntry.Open();
		if (bytes != null)
		{
			ZipArchiveEntry zipArchiveEntry2 = default;
			nint num = (nint)zipArchiveEntry2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v171 @ rax_v12 (Il2CppClass<System.IO.Compression.ZipArchiveEntry>)+370] (should have been resolved before IL gen)");
			if (zipArchiveEntry2 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
		}
		throw new NullReferenceException();
	}

	private static void AddFile(ZipArchive zip, ReportFile file, long logTailBytes)
	{
		//IL_00d8: Expected I, but got Obj
		//IL_0138: Expected I, but got Obj
		//IL_014c: Expected I8, but got Obj
		//IL_0195: Expected I, but got Obj
		//IL_01e1: Expected I, but got Obj
		//IL_0210: Expected I, but got Obj
		if (!File.Exists(file.SourcePath__BackingField))
		{
			return;
		}
		FileShare share = default;
		FileStream fileStream = new FileStream(file.SourcePath__BackingField, FileMode.Open, FileAccess.Read, share);
		if (zip != null)
		{
			ZipArchiveEntry zipArchiveEntry = zip.CreateEntry(file.EntryName__BackingField);
			if (zipArchiveEntry != null)
			{
				Stream stream = zipArchiveEntry.Open();
				bool flag = !file.IsLog__BackingField;
				FileAccess fileAccess = FileAccess.Read;
				Stream stream2 = default;
				Stream stream3 = default;
				if (!flag)
				{
					if (stream2 == null)
					{
						throw new NullReferenceException();
					}
					nint num = (nint)stream2;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v366 @ rdx_v20 (Il2CppClass<System.IO.FileStream>)+1E0] (should have been resolved before IL gen)");
					object obj = default;
					bool flag2 = (long)obj <= logTailBytes;
					fileAccess = FileAccess.Read;
					if (!flag2)
					{
						Encoding uTF = Encoding.UTF8;
						if (stream2 == null)
						{
							throw new NullReferenceException();
						}
						nint num2 = (nint)stream2;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v491 @ rdx_v22 (Il2CppClass<System.IO.Stream>)+1E0] (should have been resolved before IL gen)");
						object obj2 = default;
						object arg = (long)obj2;
						string text = $"[The first {arg} bytes of this log are left out.]\n";
						bool flag3 = uTF == null;
						FileStream fileStream2 = (FileStream)(object)"[The first {0} bytes of this log are left out.]\n";
						if (flag3)
						{
							throw new NullReferenceException();
						}
						nint num3 = (nint)uTF;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v572 @ r8_v17 (Il2CppClass<System.Text.Encoding>)+250] (should have been resolved before IL gen)");
						object obj3 = default;
						if (obj3 == null)
						{
							throw new NullReferenceException();
						}
						if (stream3 == null)
						{
							throw new NullReferenceException();
						}
						nint num4 = (nint)stream3;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v574 @ rax_v46 (Il2CppClass<System.IO.Stream>)+370] (should have been resolved before IL gen)");
						if (stream2 == null)
						{
							throw new NullReferenceException();
						}
						nint num5 = (nint)stream2;
						long num6 = -logTailBytes;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v576 @ r9_v14 (Il2CppClass<System.IO.Stream>)+328]");
						fileAccess = (FileAccess)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v576 @ r9_v14 (Il2CppClass<System.IO.Stream>)+320] (should have been resolved before IL gen)");
					}
				}
				stream2.CopyTo(stream3);
				if (stream3 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				}
				if (stream2 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				}
				return;
			}
			throw new NullReferenceException();
		}
		throw new NullReferenceException();
	}

	private static void AppendLine(StringBuilder text, string label, string value)
	{
		string value2 = label.PadRight(11);
		StringBuilder stringBuilder = text.Append(value2);
		StringBuilder stringBuilder2 = stringBuilder.AppendLine(value);
	}

	private static string FormatNumber(long number)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839292A4]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		long num = default;
		return num.ToString("N0", invariantCulture);
	}

	private static string FormatNumber(ulong number)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839292A5]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		ulong num = default;
		return num.ToString("N0", invariantCulture);
	}

	public BugReportService()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		cheatsUsed = dictionary;
		List<LogEntry> list = new List<LogEntry>();
		entries = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
