using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine.Networking;

namespace GameScripts.BugReports
{
	public static class BugReportEndpoint
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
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

		private const int MaxFailureTextLength = 200;

		[AsyncStateMachine(typeof(_003CPost_003Ed__1))]
		public static UniTask Post(string url, string game, string key, string message, string fileName, byte[] file, CancellationToken cancellationToken)
		{
			return default;
		}

		private static string DescribeFailure(UnityWebRequestException exception)
		{
			return null;
		}

		private static string Shorten(string text, int length)
		{
			return null;
		}
	}
}
