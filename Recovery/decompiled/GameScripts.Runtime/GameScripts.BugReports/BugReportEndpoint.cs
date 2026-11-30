using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine.Networking;

namespace GameScripts.BugReports;

public static class BugReportEndpoint
{
	[StructLayout((LayoutKind)3)]
	private struct _003CPost_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string game;

		public string key;

		public string message;

		public byte[] file;

		public string fileName;

		public string url;

		public CancellationToken cancellationToken;

		private UnityWebRequest _003Crequest_003E5__2;

		private UniTask<UnityWebRequest>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0503: Expected Obj, but got I
			//IL_052c: Expected VT, but got I
			//IL_0535: Expected VT, but got I4
			//IL_05b4: Expected Obj, but got I
			//IL_05c5: Expected VT, but got Obj
			//IL_05c5: Expected Obj, but got Ref
			//IL_05f1: Expected Obj, but got I
			//IL_08d4: Expected I, but got Obj
			//IL_09c1: Expected Obj, but got I
			//IL_09ca: Invalid comparison between VT and I4
			//IL_00ab: Expected Obj, but got I
			//IL_0648: Expected Obj, but got I
			//IL_068f: Expected Obj, but got I
			//IL_06a5: Expected Obj, but got I
			//IL_06bf: Expected Obj, but got I4
			//IL_018b: Expected Obj, but got I
			//IL_077b: Expected I, but got Obj
			//IL_07c6: Expected Obj, but got I
			//IL_02aa: Expected Obj, but got I
			//IL_03e0: Expected Obj, but got I
			//IL_0885: Expected Obj, but got I
			//IL_04ce: Expected I, but got Obj
			if (_003C_003E1__state != 0)
			{
				List<IMultipartFormSection> list = new List<IMultipartFormSection>();
				MultipartFormDataSection item = new MultipartFormDataSection("game", game);
				bool flag = list == null;
				string text = game;
				string text2 = null;
				string text3 = "game";
				nint num;
				if (flag)
				{
					num = (nint)text3;
					throw new NullReferenceException();
				}
				int version = list._version + 1;
				list._version = version;
				text3 = (string)(object)list._items;
				bool flag2 = list._items == null;
				text = (string)0;
				text2 = null;
				if (flag2)
				{
					throw new NullReferenceException();
				}
				int size = list._size;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v898 @ rdx_v32 (System.String)+18]");
				if ((nint)size >= (nint)0)
				{
					((List<System.__Canon>)(object)list).AddWithResize((System.__Canon)(object)item);
				}
				else
				{
					int size2 = list._size + 1;
					list._size = size2;
				}
				MultipartFormDataSection item2 = new MultipartFormDataSection("key", key);
				int version2 = list._version + 1;
				list._version = version2;
				string items = (string)(object)list._items;
				bool flag3 = list._items == null;
				text = (string)0;
				text2 = null;
				if (flag3)
				{
					text3 = items;
					throw new NullReferenceException();
				}
				int size3 = list._size;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v481 @ rdx_v30 (System.String)+18]");
				if ((nint)size3 >= (nint)0)
				{
					((List<System.__Canon>)(object)list).AddWithResize((System.__Canon)(object)item2);
				}
				else
				{
					int size4 = list._size + 1;
					list._size = size4;
					int size5 = list._size;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v481 @ rdx_v30 (System.String)+18]");
					bool flag4 = (nint)size5 >= (nint)0;
					nint num2 = 0;
					text2 = null;
					if (flag4)
					{
						throw new IndexOutOfRangeException();
					}
				}
				MultipartFormDataSection item3 = new MultipartFormDataSection("message", message);
				int version3 = list._version + 1;
				list._version = version3;
				items = (string)(object)list._items;
				int size6 = list._size;
				bool flag5 = list._items == null;
				text = (string)0;
				text2 = null;
				if (flag5)
				{
					throw new NullReferenceException();
				}
				int size7 = list._size;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v481 @ rdx_v30 (System.String)+18]");
				if ((nint)size7 >= (nint)0)
				{
					((List<System.__Canon>)(object)list).AddWithResize((System.__Canon)(object)item3);
				}
				else
				{
					int size8 = list._size + 1;
					list._size = size8;
					int size9 = list._size;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v481 @ rdx_v30 (System.String)+18]");
					bool flag6 = (nint)size9 >= (nint)0;
					nint num2 = 0;
					text2 = null;
					text3 = (string)(object)list._items;
					if (flag6)
					{
						throw new IndexOutOfRangeException();
					}
				}
				string contentType = default;
				MultipartFormFileSection item4 = new MultipartFormFileSection("report", file, fileName, contentType);
				int version4 = list._version + 1;
				list._version = version4;
				text3 = (string)(object)list._items;
				int size10 = list._size;
				bool flag7 = list._items == null;
				text = (string)0;
				text2 = fileName;
				if (flag7)
				{
					items = text3;
					throw new NullReferenceException();
				}
				int size11 = list._size;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v898 @ rdx_v32 (System.String)+18]");
				if ((nint)size11 >= (nint)0)
				{
					((List<System.__Canon>)(object)list).AddWithResize((System.__Canon)(object)item4);
				}
				else
				{
					int size12 = list._size + 1;
					list._size = size12;
					int size13 = list._size;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v898 @ rdx_v32 (System.String)+18]");
					bool flag8 = (nint)size13 >= (nint)0;
					nint num2 = 0;
					text2 = fileName;
					if (flag8)
					{
						text = (string)num2;
						throw new IndexOutOfRangeException();
					}
				}
				UnityWebRequest unityWebRequest = (_003Crequest_003E5__2 = UnityWebRequest.Post(url, list));
				text = null;
				text2 = fileName;
				num = (nint)unityWebRequest;
			}
			object obj = default;
			UniTask<UnityWebRequest>.Awaiter awaiter = default;
			if (obj == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ stack_8_v4 (<Post>d__1&)+68]");
				IUniTaskSource<UnityWebRequest> uniTaskSource = (IUniTaskSource<UnityWebRequest>)0;
				_ = 0;
				_ = 0;
				ref _003CPost_003Ed__1 reference = ref *(_003CPost_003Ed__1*)4294967295L;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ stack_8_v4 (<Post>d__1&)+58]");
				awaiter = (UniTask<UnityWebRequest>.Awaiter)0;
				UniTask<UnityWebRequest>.Awaiter awaiter2 = (UniTask<UnityWebRequest>.Awaiter)0;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ stack_8_v4 (<Post>d__1&)+50]");
				if ((nint)0 == 0)
				{
					throw new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ stack_8_v4 (<Post>d__1&)+50]");
				UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = ((UnityWebRequest)0).SendWebRequest();
				IUniTaskSource<UnityWebRequest> uniTaskSource = UnityAsyncExtensions.WithCancellation((UnityWebRequestAsyncOperation)(&awaiter), (CancellationToken)unityWebRequestAsyncOperation).source;
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v445 @ rcx_v25 (Il2CppMethodInfo)+38]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v445 @ rcx_v25 (Il2CppMethodInfo)+38]");
				bool flag9 = (nint)0 != 0;
				UniTask<UnityWebRequest>.Awaiter awaiter3 = default;
				UniTask<UnityWebRequest>.Awaiter awaiter2 = awaiter3;
				if (!flag9)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					awaiter2 = awaiter3;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ rax_v36+18]");
				object obj3 = 0;
				bool flag10 = awaiter2 == (UniTask<UnityWebRequest>.Awaiter)(object)0;
				awaiter = awaiter3;
				string text2 = null;
				if (!flag10)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ rcx_v26+38]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ rcx_v26+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v678 @ rax_v38+28]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v752 @ rax_v40+12D]");
					object obj6 = (nint)0 & (nint)1;
					bool flag11 = obj6 == null;
					object obj7 = !flag11;
					if (obj7 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj8 = default;
					bool flag12 = obj8 != null;
					awaiter = awaiter3;
					text2 = (string)(object)uniTaskSource;
					if (!flag12)
					{
						ref _003CPost_003Ed__1 reference = ref *(_003CPost_003Ed__1*)null;
						nint num4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v505 @ rbx_v8 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ stack_8_v4 (<Post>d__1&)+8]");
						bool flag13 = (nint)0 != 0;
						nint num = unchecked((nint)null);
						if (!flag13)
						{
							ref Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise reference2 = ref System.Runtime.CompilerServices.Unsafe.As<_003CPost_003Ed__1, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference, 8));
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CPost_003Ed__1>.SetStateMachine(ref reference, ref reference2);
							num = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ stack_8_v4 (<Post>d__1&)+8]");
						string text = (string)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ stack_8_v4 (<Post>d__1&)+8]");
						bool flag14 = (nint)0 == 0;
						text2 = (string)(object)uniTaskSource;
						if (!flag14)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							nint num5 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
							if (0 < 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ stack_8_v4 (<Post>d__1&)+50]");
								if ((nint)0 != 0)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
								}
							}
							return;
						}
						throw new NullReferenceException();
					}
				}
			}
			UnityWebRequest result = awaiter.GetResult();
			if (4294967295L < 0L)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ stack_8_v4 (<Post>d__1&)+50]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				}
			}
			ref _003CPost_003Ed__1 reference3 = ref *(_003CPost_003Ed__1*)4294967294L;
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ stack_8_v4 (<Post>d__1&)+8]");
			if ((nint)0 != 0)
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

	private const int MaxFailureTextLength = 200;

	public unsafe static UniTask Post(string url, string game, string key, string message, string fileName, byte[] file, CancellationToken cancellationToken)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_00a7: Expected VT, but got Ref
		//IL_00b0: Expected Ref, but got VT
		//IL_00be: Expected Obj, but got Ref
		//IL_00cc: Expected Obj, but got Ref
		//IL_00e3: Expected native int or pointer, but got VT
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+5F]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+67]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+6F]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+77]");
		_ = 0;
		_ = 4294967295L;
		_003CPost_003Ed__1 obj3 = (_003CPost_003Ed__1)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 65));
		((_003CPost_003Ed__1*)obj3)->MoveNext();
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 57));
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 81));
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private static string DescribeFailure(UnityWebRequestException exception)
	{
		//IL_00b2: Expected I8, but got Obj
		//IL_0089: Expected I8, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929287]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		if (exception.ResponseCode__BackingField != 0)
		{
			object obj = default;
			if (string.IsNullOrEmpty(exception.Text__BackingField))
			{
				object arg = (long)obj;
				return $"HTTP {arg}";
			}
			object arg2 = (long)obj;
			string text = exception.Text__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929288]");
			if ((nint)0 == 0)
			{
				_ = 1;
			}
			if (text != null)
			{
				if (text._stringLength > 200)
				{
					string text2 = text.Substring(0, 199);
					string text3 = text2 + "…";
					text = text3;
				}
				return $"HTTP {arg2} {text}";
			}
			return (string)(object)new NullReferenceException();
		}
		return exception.Error__BackingField;
	}

	private static string Shorten(string text, int length)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929288]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		if (text != null)
		{
			if (text._stringLength <= length)
			{
				return text;
			}
			int length2 = length - 1;
			string text2 = text.Substring(0, length2);
			return text2 + "…";
		}
		return (string)(object)new NullReferenceException();
	}
}
