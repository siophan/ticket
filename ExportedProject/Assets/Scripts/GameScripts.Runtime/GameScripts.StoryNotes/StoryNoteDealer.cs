using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.TicketRooms;
using UnityEngine;

namespace GameScripts.StoryNotes
{
	[RequireComponent(typeof(TicketRoom))]
	public class StoryNoteDealer : MonoBehaviour, IInjectable
	{
		private IPlayerProgressService playerProgressService;

		private StoryNotesConfig config;

		private bool isDemo;

		private TicketRoom room;

		private bool isNextTakeForced;

		// [recovered]
		private StoryNotesData Notes => playerProgressService.PlayerProgress.StoryNotes;

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
			this.playerProgressService = playerProgressService;
			config = configsProvider.GetConfig<StoryNotesConfig>();
			isDemo = configsProvider.GetConfig<GameConfig>().IsDemo;
		}

		// [recovered]
		private void Awake()
		{
			room = GetComponent<TicketRoom>();
		}

		// [recovered]
		private void Start()
		{
			room.PlayerHands.OnTookFromPile += HandOutNoteIfDue;
		}

		// [recovered]
		private void OnDestroy()
		{
			room.PlayerHands.OnTookFromPile -= HandOutNoteIfDue;
		}

		// [recovered]
		private void HandOutNoteIfDue()
		{
			if (!TryFindNextNote(out StoryNoteConfig note) || !IsDue(note))
			{
				return;
			}
			isNextTakeForced = false;
			Notes.HandOutNext();
			playerProgressService.Save();
		}

		// [recovered]
		private bool TryFindNextNote(out StoryNoteConfig note)
		{
			int index = Notes.HandedOutCount;
			note = index < config.Notes.Count ? config.Notes[index] : null;
			if (note != null && note.ComesFromPiles)
			{
				return !isDemo || note.IsInDemo;
			}
			return false;
		}

		// [recovered]
		private bool IsDue(StoryNoteConfig note)
		{
			if (isNextTakeForced)
			{
				return true;
			}
			return room.PaidTicketCount >= note.HandOutScan;
		}

		// [recovered]
		public void HandOutNextNoteOnNextTake()
		{
			isNextTakeForced = true;
		}
	}
}
