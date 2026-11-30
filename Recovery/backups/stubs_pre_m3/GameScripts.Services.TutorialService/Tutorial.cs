using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SettingsService;

namespace GameScripts.Services.TutorialService
{
	[Serializable]
	public abstract class Tutorial : IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRoutine_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public Tutorial _003C_003E4__this;

			private UniTask.Awaiter _003C_003Eu__1;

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

		protected IPlayerProgressService playerProgressService;

		protected IConfigsProvider configsProvider;

		protected GameStateMachine gameStateMachine;

		private TutorialService tutorialService;

		private ISettingsService settingsService;

		protected TutorialsConfig.TutorialConfig config;

		private CancellationTokenSource cancellationTokenSource;

		protected CancellationToken CancellationToken => default;

		protected bool AreHintsShown => false;

		protected Tutorial()
		{
		}

		protected Tutorial(TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
		{
		}

		public abstract Tutorial CreateInstance(TutorialsConfig.TutorialConfig config, TutorialService tutorialService);

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider, GameStateMachine gameStateMachine, ISettingsService settingsService)
		{
		}

		public virtual void Start()
		{
		}

		[AsyncStateMachine(typeof(_003CRoutine_003Ed__16))]
		protected virtual UniTask Routine()
		{
			return default;
		}

		public virtual void Stop()
		{
		}

		protected virtual void Complete()
		{
		}
	}
}
