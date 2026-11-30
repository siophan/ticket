using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.TimeService;
using GameScripts.Services.TutorialService;
using GameScripts.Services.UIService;
using GameScripts.TicketRooms;
using GameScripts.UI.Windows.Upgrades;
using GameScripts.Upgrades;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameScripts.Tutorials
{
	[Serializable]
	public class UpgradeBoardTutorial : Tutorial
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CFreezeUntilBoardOpens_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public UpgradeBoardTutorial _003C_003E4__this;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGuideOnBoard_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public UpgradeBoardTutorial _003C_003E4__this;

			private UpgradeBoard _003Cboard_003E5__2;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRoutine_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public UpgradeBoardTutorial _003C_003E4__this;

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

		[SerializeField]
		private UpgradeRank rank;

		[SerializeField]
		private InputActionReference boardAction;

		[SerializeField]
		[Unit(Units.Second)]
		private float settleDelay;

		private IUpgradesService upgradesService;

		private IUIService uiService;

		private IInputService inputService;

		private ILevelsService levelsService;

		private ITimeService timeService;

		private bool hasFrozen;

		private bool isFrozen;

		private bool isGuiding;

		private TicketRoom Room => null;

		private UpgradeBoard Board => null;

		public UpgradeBoardTutorial()
		{
		}

		private UpgradeBoardTutorial(UpgradeBoardTutorial authored, TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
		{
		}

		public override Tutorial CreateInstance(TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
		{
			return null;
		}

		[Inject]
		private void Construct(IUpgradesService upgradesService, IUIService uiService, IInputService inputService, ILevelsService levelsService, ITimeService timeService)
		{
		}

		public override void Stop()
		{
		}

		[AsyncStateMachine(typeof(_003CRoutine_003Ed__20))]
		protected override UniTask Routine()
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CFreezeUntilBoardOpens_003Ed__21))]
		private UniTask FreezeUntilBoardOpens()
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CGuideOnBoard_003Ed__22))]
		private UniTask GuideOnBoard()
		{
			return default;
		}

		private bool IsOwned()
		{
			return false;
		}

		private bool IsGuideDue()
		{
			return false;
		}

		private bool IsFreezeDue()
		{
			return false;
		}

		private bool IsInPlay()
		{
			return false;
		}

		private bool IsInPlayWithoutMenu()
		{
			return false;
		}

		private bool IsBoardOpen()
		{
			return false;
		}

		private void Freeze()
		{
		}

		private void Unfreeze()
		{
		}

		private void UnfreezeNow()
		{
		}

		private void HandBackControls()
		{
		}

		private void StopGuidingNow()
		{
		}
	}
}
