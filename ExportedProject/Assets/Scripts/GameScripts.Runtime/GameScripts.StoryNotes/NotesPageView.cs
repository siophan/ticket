using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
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
		private float readerMaxScale = 0.667f; // [recovered] initializer from .ctor

		private readonly List<NoteSlotView> slots = new List<NoteSlotView>(); // [recovered]

		private IPlayerProgressService playerProgressService;

		private StoryNotesConfig config;

		private StoryNotePaper shownPaper;

		private int pickedIndex = -1; // [recovered]

		// [recovered]
		private StoryNotesData Notes => playerProgressService.PlayerProgress.StoryNotes;

		// [recovered]
		private int SlotCount => config.Notes.Count + config.ExtraNotes.Count;

		// [recovered] last read story note, else the first read extra note, else -1
		private int LastReadSlot
		{
			get
			{
				if (Notes.ReadCount > 0)
				{
					return Notes.ReadCount - 1;
				}
				for (int i = config.Notes.Count; i < SlotCount; i++)
				{
					if (IsRead(i))
					{
						return i;
					}
				}
				return -1;
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
			this.playerProgressService = playerProgressService;
			config = configsProvider.GetConfig<StoryNotesConfig>();
		}

		// [recovered]
		private void OnDestroy()
		{
			for (int i = 0; i < slots.Count; i++)
			{
				slots[i].OnPicked -= Pick;
			}
		}

		// [recovered]
		public void Show()
		{
			MakeSlots();
			FillSlots();
			if (pickedIndex >= 0 && !IsRead(pickedIndex))
			{
				pickedIndex = -1;
			}
			Pick(pickedIndex >= 0 ? pickedIndex : LastReadSlot);
			ShowRoot();
		}

		// [recovered]
		public void Hide()
		{
			HideRoot();
		}

		// [recovered]
		private void MakeSlots()
		{
			for (int i = slots.Count; i < SlotCount; i++)
			{
				NoteSlotView slot = AssetsProvider.Instantiate(slotPrefab, slotsRoot);
				slot.Initialize(i);
				slot.OnPicked += Pick;
				slots.Add(slot);
			}
		}

		// [recovered]
		private void FillSlots()
		{
			for (int i = 0; i < slots.Count; i++)
			{
				if (IsRead(i))
				{
					slots[i].ShowNote(GetNote(i));
				}
				else
				{
					slots[i].ShowBlank();
				}
			}
		}

		// [recovered]
		private StoryNoteConfig GetNote(int slot)
		{
			if (slot < config.Notes.Count)
			{
				return config.Notes[slot];
			}
			return config.ExtraNotes[slot - config.Notes.Count];
		}

		// [recovered]
		private bool IsRead(int slot)
		{
			if (slot < config.Notes.Count)
			{
				return slot < Notes.ReadCount;
			}
			return Notes.ReadExtraNotes.Contains(slot - config.Notes.Count);
		}

		// [recovered]
		private void Pick(NoteSlotView slot)
		{
			Pick(slot.Index);
		}

		// [recovered]
		private void Pick(int index)
		{
			pickedIndex = index;
			for (int i = 0; i < slots.Count; i++)
			{
				if (i == index)
				{
					slots[i].ShowPicked();
				}
				else
				{
					slots[i].HidePicked();
				}
			}
			ShowPaper(index >= 0 ? GetNote(index) : null);
		}

		// [recovered]
		private void ShowPaper(StoryNoteConfig note)
		{
			if ((bool)shownPaper)
			{
				Object.Destroy(shownPaper.gameObject);
			}
			if (note == null)
			{
				return;
			}
			shownPaper = AssetsProvider.Instantiate(note.Paper, reader);
			shownPaper.Show(note);
			RectTransform paperRect = (RectTransform)shownPaper.transform;
			Rect paperArea = paperRect.rect;
			Rect readerArea = reader.rect;
			float scale = Mathf.Min(readerMaxScale, readerArea.width / paperArea.width, readerArea.height / paperArea.height);
			paperRect.localScale = Vector3.one * scale;
		}
	}
}
