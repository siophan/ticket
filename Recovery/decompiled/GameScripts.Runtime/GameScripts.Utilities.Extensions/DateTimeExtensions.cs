using System;
using System.Globalization;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;

namespace GameScripts.Utilities.Extensions;

public static class DateTimeExtensions
{
	[StructLayout((LayoutKind)3)]
	private struct _003CGetDateTimeFromGoogleAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<DateTime> _003C_003Et__builder;

		private TaskAwaiter<WebResponse> _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0010: Expected VT, but got I4
			//IL_001f: Expected I4, but got I8
			//IL_004e: Expected I, but got Obj
			//IL_00e4: Expected Obj, but got I4
			//IL_01d5: Expected VT, but got Ref
			//IL_01e3: Expected Ref, but got VT
			//IL_0117: Expected I, but got Obj
			//IL_0250: Expected I4, but got I8
			//IL_019d: Expected VT, but got Ref
			//IL_01aa: Expected Ref, but got VT
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (TaskAwaiter<WebResponse>)0;
				_003C_003E1__state = -1;
				TaskAwaiter<WebResponse> taskAwaiter = _003C_003Eu__1;
			}
			else
			{
				WebRequest webRequest = WebRequest.Create("http://www.google.com");
				nint num = (nint)webRequest;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v196 @ rdx_v18 (Il2CppClass<System.Net.WebRequest>)+2A0] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDD0");
				object obj = default;
				if (obj == null)
				{
					_003C_003E1__state = 0;
					TaskAwaiter<WebResponse> taskAwaiter = default;
					_003C_003Eu__1 = taskAwaiter;
					AsyncTaskMethodBuilder<DateTime> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<DateTime>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<DateTime>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105C7C0");
			object obj2 = default;
			if (obj2 != null)
			{
				object obj3 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v149 @ rdx_v7+210] (should have been resolved before IL gen)");
				object obj4 = default;
				bool flag = obj4 == null;
				object obj5 = 0;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181F121E0");
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					nint num2 = (nint)invariantCulture;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v372 @ rdx_v11 (Il2CppClass<System.Globalization.CultureInfo>)+240] (should have been resolved before IL gen)");
					string s = default;
					IFormatProvider provider = default;
					DateTime result = DateTime.ParseExact(s, "ddd, dd MMM yyyy HH:mm:ss 'GMT'", provider, DateTimeStyles.AssumeUniversal);
					object obj6 = default;
					if ((nint)obj6 < 0 && obj2 != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
					}
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<DateTime> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<DateTime>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<DateTime>*)asyncTaskMethodBuilder2)->SetResult(result);
					return;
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
			//IL_0010: Expected Obj, but got Ref
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180FDC510");
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CTryToGetDateTimeFromGoogleAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<Tuple<bool, DateTime>> _003C_003Et__builder;

		private TaskAwaiter<WebResponse> _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0010: Expected VT, but got I4
			//IL_001f: Expected I4, but got I8
			//IL_004e: Expected I, but got Obj
			//IL_00e4: Expected Obj, but got I4
			//IL_01ed: Expected VT, but got Ref
			//IL_01fb: Expected Ref, but got VT
			//IL_0117: Expected I, but got Obj
			//IL_0268: Expected I4, but got I8
			//IL_01b5: Expected VT, but got Ref
			//IL_01c2: Expected Ref, but got VT
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (TaskAwaiter<WebResponse>)0;
				_003C_003E1__state = -1;
				TaskAwaiter<WebResponse> taskAwaiter = _003C_003Eu__1;
			}
			else
			{
				WebRequest webRequest = WebRequest.Create("http://www.google.com");
				nint num = (nint)webRequest;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v195 @ rdx_v19 (Il2CppClass<System.Net.WebRequest>)+2A0] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105CDD0");
				object obj = default;
				if (obj == null)
				{
					_003C_003E1__state = 0;
					TaskAwaiter<WebResponse> taskAwaiter = default;
					_003C_003Eu__1 = taskAwaiter;
					AsyncTaskMethodBuilder<Tuple<bool, DateTime>> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<Tuple<bool, DateTime>>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<Tuple<bool, DateTime>>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18105C7C0");
			object obj2 = default;
			if (obj2 != null)
			{
				object obj3 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v148 @ rdx_v7+210] (should have been resolved before IL gen)");
				object obj4 = default;
				bool flag = obj4 == null;
				object obj5 = 0;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181F121E0");
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					nint num2 = (nint)invariantCulture;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v371 @ rdx_v11 (Il2CppClass<System.Globalization.CultureInfo>)+240] (should have been resolved before IL gen)");
					string s = default;
					IFormatProvider provider = default;
					DateTime item = DateTime.ParseExact(s, "ddd, dd MMM yyyy HH:mm:ss 'GMT'", provider, DateTimeStyles.AssumeUniversal);
					Tuple<bool, DateTime> result = new Tuple<bool, DateTime>(item1: true, item);
					object obj6 = default;
					if ((nint)obj6 < 0 && obj2 != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
					}
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetResult((System.__Canon)(object)result);
					return;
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
			//IL_0010: Expected Obj, but got Ref
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180FDC510");
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public static string SecondsToTimeString(int timeInSeconds)
	{
		//IL_00d4: Expected Obj, but got I
		//IL_0076: Expected I4, but got Obj
		//IL_0083: Expected I4, but got Obj
		//IL_0095: Expected I4, but got Obj
		//IL_003c: Expected I4, but got Obj
		//IL_0049: Expected I4, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183928F62]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul esi\"");
		nint num = default;
		object obj = timeInSeconds + num;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul esi\"");
		object obj2 = obj >> 11;
		object obj3 = obj2 >> 31;
		object obj4 = obj2 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul ecx\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul esi\"");
		object obj5 = default;
		object obj6 = default;
		if (obj4 == null)
		{
			object arg = (int)obj5;
			object arg2 = (int)obj6;
			return $"{arg:00}:{arg2:00}";
		}
		object arg3 = (int)obj5;
		object arg4 = (int)obj6;
		object obj7 = default;
		object arg5 = (int)obj7;
		return $"{arg3:00}:{arg4:00}:{arg5:00}";
	}

	public static string SecondsToTimeString(float timeInSeconds)
	{
		//IL_0049: Invalid comparison between F8 and I4
		//IL_00a3: Expected I4, but got Obj
		//IL_00b0: Expected I4, but got Obj
		//IL_00c2: Expected I4, but got Obj
		//IL_0069: Expected I4, but got Obj
		//IL_0076: Expected I4, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183928F63]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		float num = timeInSeconds / 3600f;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
		double num2 = Math.Floor(num);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BF1B0");
		float num3 = timeInSeconds / 60f;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
		double num4 = Math.Floor(num3);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BF1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
		double num5 = Math.Floor(timeInSeconds);
		object obj = default;
		object obj2 = default;
		if (num2 == 0.0)
		{
			object arg = (int)obj;
			object arg2 = (int)obj2;
			return $"{arg:00}:{arg2:00}";
		}
		object arg3 = (int)obj;
		object arg4 = (int)obj2;
		object obj3 = default;
		object arg5 = (int)obj3;
		return $"{arg3:00}:{arg4:00}:{arg5:00}";
	}

	public static DateTime GetDateTimeFromGoogle()
	{
		//IL_0020: Expected I, but got Obj
		//IL_004f: Expected I, but got Obj
		//IL_00b8: Expected I, but got Obj
		WebRequest webRequest = WebRequest.Create("http://www.google.com");
		nint num = (nint)webRequest;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v65 @ rdx_v5 (Il2CppClass<System.Net.WebRequest>)+270] (should have been resolved before IL gen)");
		string text = default;
		if (text != null)
		{
			nint num2 = (nint)text;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v90 @ rdx_v7 (Il2CppClass<System.String>)+210] (should have been resolved before IL gen)");
			object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181F121E0");
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				bool flag = invariantCulture == null;
				string text2 = null;
				if (!flag)
				{
					nint num3 = (nint)invariantCulture;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v248 @ rdx_v10 (Il2CppClass<System.Globalization.CultureInfo>)+240] (should have been resolved before IL gen)");
					string s = default;
					IFormatProvider provider = default;
					DateTime result = DateTime.ParseExact(s, "ddd, dd MMM yyyy HH:mm:ss 'GMT'", provider, DateTimeStyles.AssumeUniversal);
					if (text != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
					}
					return result;
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
		}
		throw new NullReferenceException();
	}

	public unsafe static bool TryToGetDateTimeFromGoogle(out DateTime datetime)
	{
		//IL_0020: Expected I, but got Obj
		//IL_004f: Expected I, but got Obj
		//IL_00b8: Expected I, but got Obj
		//IL_00ea: Expected Ref, but got VT
		ref DateTime reference = ref *(DateTime*)null;
		WebRequest webRequest = WebRequest.Create("http://www.google.com");
		nint num = (nint)webRequest;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v68 @ rdx_v5 (Il2CppClass<System.Net.WebRequest>)+270] (should have been resolved before IL gen)");
		string text = default;
		if (text != null)
		{
			nint num2 = (nint)text;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v93 @ rdx_v7 (Il2CppClass<System.String>)+210] (should have been resolved before IL gen)");
			object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181F121E0");
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				bool flag = invariantCulture == null;
				string text2 = null;
				if (!flag)
				{
					nint num3 = (nint)invariantCulture;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v251 @ rdx_v10 (Il2CppClass<System.Globalization.CultureInfo>)+240] (should have been resolved before IL gen)");
					string s = default;
					IFormatProvider provider = default;
					DateTime dateTime = DateTime.ParseExact(s, "ddd, dd MMM yyyy HH:mm:ss 'GMT'", provider, DateTimeStyles.AssumeUniversal);
					reference = ref *(DateTime*)dateTime;
					if (text != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
					}
					return true;
				}
				throw new NullReferenceException();
			}
			throw new NullReferenceException();
		}
		throw new NullReferenceException();
	}

	public static Task<DateTime> GetDateTimeFromGoogleAsync()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
		AsyncTaskMethodBuilder<DateTime> asyncTaskMethodBuilder = default;
		_003CGetDateTimeFromGoogleAsync_003Ed__4 stateMachine = default;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return asyncTaskMethodBuilder.Task;
	}

	public unsafe static Task<Tuple<bool, DateTime>> TryToGetDateTimeFromGoogleAsync()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = default;
		_003CTryToGetDateTimeFromGoogleAsync_003Ed__5 stateMachine = default;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return ((AsyncTaskMethodBuilder<Tuple<bool, DateTime>>*)(&asyncTaskMethodBuilder))->Task;
	}

	public static DateTime DateTimeFromInvariantString(string dateTime)
	{
		//IL_0064: Expected I, but got Obj
		//IL_0074: Expected Obj, but got I
		//IL_0056: Expected VT, but got I4
		nint num = (nint)typeof(string);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rax_v2 (Il2CppClass<System.String>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
		object obj2 = default;
		if (obj2 != null || dateTime == null)
		{
			return (DateTime)0;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		return DateTime.ParseExact(dateTime, "O", invariantCulture);
	}

	public static string InvariantStringFromDateTime(DateTime dateTime)
	{
		DateTime dateTime2 = default;
		return dateTime2.ToString("O");
	}

	public static float FromMinutesToSeconds(float minutes)
	{
		return minutes * 60f;
	}
}
