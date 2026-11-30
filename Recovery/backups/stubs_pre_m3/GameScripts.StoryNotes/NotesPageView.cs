using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.UI.Common;
using UnityEngine;

namespace GameScripts.StoryNotes
{
	public class NotesPageView : UIPanel, IInjectable
	{
		[SerializeField]
		private NoteSlotView slotPrefab;

		[SerializeField]
		private RectTransform slotsRoot;

		[SerializeField]
		private RectTransform reader;

		[SerializeField]
		private float readerMaxScale;

		private readonly List<NoteSlotView> slots;

		private IPlayerProgressService playerProgressService;

		private StoryNotesConfig config;

		private StoryNotePaper shownPaper;

		private int pickedIndex;

		private StoryNotesData Notes => null;

		private int SlotCount => 0;

		private int LastReadSlot => 0;

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
		}

		private void OnDestroy()
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		private void MakeSlots()
		{
		}

		private void FillSlots()
		{
		}

		private StoryNoteConfig GetNote(int slot)
		{
			return null;
		}

		private bool IsRead(int slot)
		{
			return false;
		}

		private void Pick(NoteSlotView slot)
		{
		}

		private void Pick(int index)
		{
		}

		private void ShowPaper(StoryNoteConfig note)
		{
		}
	}
}
