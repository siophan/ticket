using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Networking;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	public class CubequadAnalyticsSender
	{
		public enum Outcome
		{
			Taken,
			Refused,
			TooLarge,
			TryLater
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSend_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<Outcome> _003C_003Et__builder;

			public CubequadAnalyticsSender _003C_003E4__this;

			public CubequadSessionEvents batch;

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

		private static readonly JsonSerializerSettings JsonSettings;

		private readonly CubequadAnalyticsConfig config;

		public CubequadAnalyticsSender(CubequadAnalyticsConfig config)
		{
		}

		[AsyncStateMachine(typeof(_003CSend_003Ed__4))]
		public UniTask<Outcome> Send(CubequadSessionEvents batch, CancellationToken cancellationToken)
		{
			return default;
		}

		private string WriteBody(CubequadSessionEvents batch)
		{
			return null;
		}

		private static bool IsServersOwnAnswer(UnityWebRequest request, string marker)
		{
			return false;
		}
	}
}
