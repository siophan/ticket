using System;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;
using GameScripts.StoryNotes;
using GameScripts.UI.Windows;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(PlayerHands))]
	public class PlayerStoryNotes : MonoBehaviour, IInjectable
	{
		private IPlayerProgressService playerProgressService;

		private IInputService inputService;

		private IUIService uiService;

		private IAudioService audioService;

		private ICameraService cameraService;

		private GameStateMachine gameStateMachine;

		private StoryNotesConfig config;

		private PlayerHands hands;

		private int shownExtraNote = -1; // [recovered] initializer from .ctor

		private Action m_OnNoteRead;

		// [recovered]
		private StoryNotesData Notes => playerProgressService.PlayerProgress.StoryNotes;

		// [recovered] (the bool read from IInputService is inferred as IsPlayerInputEnabled)
		private bool CanBringUpNote
		{
			get
			{
				if (!Notes.HasUnreadNote && Notes.UnreadExtraNote < 0)
				{
					return false;
				}
				if (hands.HeldTicket != null || hands.IsHoldingNote)
				{
					return false;
				}
				if (!inputService.IsPlayerInputEnabled)
				{
					return false;
				}
				return gameStateMachine.CurrentState is LevelLoopState;
			}
		}

		// [recovered]
		public event Action OnNoteRead
		{
			add { m_OnNoteRead += value; }
			remove { m_OnNoteRead -= value; }
		}

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IInputService inputService, IUIService uiService, IAudioService audioService, ICameraService cameraService, GameStateMachine gameStateMachine, IConfigsProvider configsProvider)
		{
			this.playerProgressService = playerProgressService;
			this.inputService = inputService;
			this.uiService = uiService;
			this.audioService = audioService;
			this.cameraService = cameraService;
			this.gameStateMachine = gameStateMachine;
			config = configsProvider.GetConfig<StoryNotesConfig>();
		}

		// [recovered]
		private void Awake()
		{
			hands = GetComponent<PlayerHands>();
		}

		// [recovered]
		private void OnEnable()
		{
			hands.OnNotePutAway += ReadShownNote;
		}

		// [recovered]
		private void OnDisable()
		{
			hands.OnNotePutAway -= ReadShownNote;
			HUD hud = uiService?.HUD;
			if (hud != null && hud.StoryNote != null)
			{
				hud.StoryNote.HideNow();
			}
		}

		// [recovered]
		private void Update()
		{
			if (CanBringUpNote)
			{
				BringUpNextUnreadNote();
			}
		}

		// [recovered:inferred] sound id (StoryNoteRaised) and the trailing CoverView(this) call are inferred from slots/unused injected service
		private void BringUpNextUnreadNote()
		{
			hands.HoldNoteUp();
			shownExtraNote = Notes.HasUnreadNote ? -1 : Notes.UnreadExtraNote;
			StoryNoteConfig note = shownExtraNote >= 0 ? config.ExtraNotes[shownExtraNote] : config.Notes[Notes.ReadCount];
			uiService.HUD.StoryNote.Show(note);
			audioService.PlayAtListener(SoundId.StoryNoteRaised);
			cameraService.CoverView(this);
		}

		// [recovered:inferred] sound id (StoryNotePutAway), UncoverView(this) and the save call after reading are inferred
		private void ReadShownNote()
		{
			uiService.HUD.StoryNote.Hide();
			audioService.PlayAtListener(SoundId.StoryNotePutAway);
			cameraService.UncoverView(this);
			if (shownExtraNote < 0)
			{
				Notes.ReadNext();
				playerProgressService.Save();
				m_OnNoteRead?.Invoke();
			}
			else
			{
				ReadShownExtraNote();
			}
		}

		// [recovered:inferred] save call inferred (same unresolved call as in ReadShownNote)
		private void ReadShownExtraNote()
		{
			Notes.ReadExtraNote(shownExtraNote);
			shownExtraNote = -1;
			playerProgressService.Save();
		}
	}
}
