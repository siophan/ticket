using System;
using System.Runtime.CompilerServices;
using GameScripts.UI.Buttons;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace GameScripts.StoryNotes
{
	public class NoteSlotView : MonoBehaviour
	{
		[SerializeField]
		private CubequadButton button;

		[SerializeField]
		private TMP_Text number;

		[SerializeField]
		private RectTransform paperHolder;

		[SerializeField]
		private CanvasGroup pickedLook;

		[SerializeField]
		[Unit(Units.Second)]
		private float transitionDuration;

		private StoryNotePaper paper;

		[CompilerGenerated]
		private Action<NoteSlotView> m_OnPicked;

		public int Index { get; private set; }

		public event Action<NoteSlotView> OnPicked
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Initialize(int index)
		{
		}

		public void ShowNote(StoryNoteConfig note)
		{
		}

		public void ShowBlank()
		{
		}

		public void ShowPicked()
		{
		}

		public void HidePicked()
		{
		}

		private void FitPaper()
		{
		}

		private void FadePickedLook(float alpha)
		{
		}

		private void RaisePicked()
		{
		}
	}
}
