using System;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Levels;
using GameScripts.Players;
using GameScripts.UI.Windows;
using GameScripts.Utilities.Extensions;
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
		[SerializeField]
		private InputActionReference action;

		[SerializeField]
		[Unit(Units.Second)]
		private float settleDelay = 1f; // [recovered] initializer from .ctor

		private ILevelsService levelsService;

		private IUIService uiService;

		private IInputService inputService;

		private bool isSpotlightShown;

		// [recovered]
		private TicketRoom Room
		{
			get
			{
				Level level = levelsService.CurrentLevel;
				if (level == null)
				{
					return null;
				}
				return levelsService.CurrentLevel.Room;
			}
		}

		// [recovered]
		protected virtual LayerMask SightBlockers => configsProvider.GetConfig<PlayerConfig>().ReachMask;

		// [recovered]
		protected SpotlightTutorial()
		{
		}

		// [recovered]
		protected SpotlightTutorial(SpotlightTutorial authored, TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
			: base(config, tutorialService)
		{
			action = authored.action;
			settleDelay = authored.settleDelay;
		}

		// [recovered]
		[Inject]
		private void Construct(ILevelsService levelsService, IUIService uiService, IInputService inputService)
		{
			this.levelsService = levelsService;
			this.uiService = uiService;
			this.inputService = inputService;
		}

		protected abstract bool IsDone(TicketRoom room);

		protected abstract bool IsDue(TicketRoom room);

		protected abstract Collider FindTarget(TicketRoom room);

		protected abstract bool IsStillTarget(TicketRoom room, Collider target);

		// [recovered]
		public override void Stop()
		{
			base.Stop();
			HideSpotlightNow();
		}

		// [recovered]
		protected override async UniTask Routine()
		{
			await base.Routine();
			await UniTask.WaitUntil(IsRoomReady, PlayerLoopTiming.Update, CancellationToken);
			while (!IsDoneInRoom())
			{
				await TeachOnceDue();
			}
			Complete();
		}

		// [recovered]
		private async UniTask TeachOnceDue()
		{
			await UniTask.WaitUntil(() => IsDoneInRoom() || IsMoment(), PlayerLoopTiming.Update, CancellationToken);
			if (IsDoneInRoom())
			{
				return;
			}
			await UniTask.Delay(TimeSpan.FromSeconds(settleDelay), ignoreTimeScale: false, PlayerLoopTiming.Update, CancellationToken);
			while (!IsDoneInRoom() && IsMoment())
			{
				Collider target = FindTarget(Room);
				if (target != null)
				{
					ShowSpotlight(target);
					await UniTask.WaitUntil(() => IsDoneInRoom() || !IsMoment() || !IsStillTarget(Room, target), PlayerLoopTiming.Update, CancellationToken);
				}
				else
				{
					HideSpotlight();
					await UniTask.NextFrame(CancellationToken);
				}
			}
			HideSpotlight();
		}

		// [recovered]
		private bool IsRoomReady()
		{
			return Room != null && Room.IsRestored;
		}

		// [recovered]
		private bool IsDoneInRoom()
		{
			return Room != null && IsDone(Room);
		}

		// [recovered]
		private bool IsMoment()
		{
			TicketRoom room = Room;
			if (room == null)
			{
				return false;
			}
			if (!(gameStateMachine.CurrentState is LevelLoopState))
			{
				return false;
			}
			if (uiService.HUD == null || !inputService.IsPlayerInputEnabled || !AreHintsShown)
			{
				return false;
			}
			if (room.PlayerHands.IsHoldingTicket || room.PlayerHands.IsHoldingNote)
			{
				return false;
			}
			return IsDue(room);
		}

		// [recovered]
		private void ShowSpotlight(Collider target)
		{
			HUD hud = uiService.HUD;
			hud.Spotlight.Show(target, SightBlockers);
			if (!isSpotlightShown)
			{
				hud.TutorialPrompt.Show(config.Message.GetLocalizedStringOrEmpty(), action);
			}
			isSpotlightShown = true;
		}

		// [recovered]
		private void HideSpotlight()
		{
			if (!isSpotlightShown)
			{
				return;
			}
			isSpotlightShown = false;
			HUD hud = uiService.HUD;
			if (hud != null)
			{
				hud.Spotlight.Hide();
				hud.TutorialPrompt.Hide();
			}
		}

		// [recovered]
		private void HideSpotlightNow()
		{
			if (!isSpotlightShown)
			{
				return;
			}
			isSpotlightShown = false;
			HUD hud = uiService.HUD;
			if (hud != null)
			{
				hud.Spotlight.HideNow();
				hud.TutorialPrompt.HideNow();
			}
		}
	}
}
