using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.TutorialService;
using GameScripts.Services.UIService;
using GameScripts.TicketRooms;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameScripts.Tutorials
{
	[Serializable]
	public abstract class SpotlightTutorial : Tutorial
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRoutine_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SpotlightTutorial _003C_003E4__this;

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
		private struct _003CTeachOnceDue_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SpotlightTutorial _003C_003E4__this;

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
		private InputActionReference action;

		[SerializeField]
		[Unit(Units.Second)]
		private float settleDelay;

		private ILevelsService levelsService;

		private IUIService uiService;

		private IInputService inputService;

		private bool isSpotlightShown;

		private TicketRoom Room => null;

		protected virtual LayerMask SightBlockers => default;

		protected SpotlightTutorial()
		{
		}

		protected SpotlightTutorial(SpotlightTutorial authored, TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
		{
		}

		[Inject]
		private void Construct(ILevelsService levelsService, IUIService uiService, IInputService inputService)
		{
		}

		protected abstract bool IsDone(TicketRoom room);

		protected abstract bool IsDue(TicketRoom room);

		protected abstract Collider FindTarget(TicketRoom room);

		protected abstract bool IsStillTarget(TicketRoom room, Collider target);

		public override void Stop()
		{
		}

		[AsyncStateMachine(typeof(_003CRoutine_003Ed__18))]
		protected override UniTask Routine()
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CTeachOnceDue_003Ed__19))]
		private UniTask TeachOnceDue()
		{
			return default;
		}

		private bool IsRoomReady()
		{
			return false;
		}

		private bool IsDoneInRoom()
		{
			return false;
		}

		private bool IsMoment()
		{
			return false;
		}

		private void ShowSpotlight(Collider target)
		{
		}

		private void HideSpotlight()
		{
		}

		private void HideSpotlightNow()
		{
		}
	}
}
