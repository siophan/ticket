using System;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace GameScripts.Utilities.Extensions
{
	public static class DateTimeExtensions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetDateTimeFromGoogleAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<DateTime> _003C_003Et__builder;

			private TaskAwaiter<WebResponse> _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryToGetDateTimeFromGoogleAsync_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<Tuple<bool, DateTime>> _003C_003Et__builder;

			private TaskAwaiter<WebResponse> _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static string SecondsToTimeString(this int timeInSeconds)
		{
			return null;
		}

		public static string SecondsToTimeString(this float timeInSeconds)
		{
			return null;
		}

		public static DateTime GetDateTimeFromGoogle()
		{
			return default;
		}

		public static bool TryToGetDateTimeFromGoogle(out DateTime datetime)
		{
			datetime = default;
			return false;
		}

		[AsyncStateMachine(typeof(_003CGetDateTimeFromGoogleAsync_003Ed__4))]
		public static Task<DateTime> GetDateTimeFromGoogleAsync()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CTryToGetDateTimeFromGoogleAsync_003Ed__5))]
		public static Task<Tuple<bool, DateTime>> TryToGetDateTimeFromGoogleAsync()
		{
			return null;
		}

		public static DateTime DateTimeFromInvariantString(string dateTime)
		{
			return default;
		}

		public static string InvariantStringFromDateTime(DateTime dateTime)
		{
			return null;
		}

		public static float FromMinutesToSeconds(float minutes)
		{
			return 0f;
		}
	}
}
