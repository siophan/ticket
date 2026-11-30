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

		private StoryNotesData Notes => null;

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void HandOutNoteIfDue()
		{
		}

		private bool TryFindNextNote(out StoryNoteConfig note)
		{
			note = null;
			return false;
		}

		private bool IsDue(StoryNoteConfig note)
		{
			return false;
		}

		public void HandOutNextNoteOnNextTake()
		{
		}
	}
}
