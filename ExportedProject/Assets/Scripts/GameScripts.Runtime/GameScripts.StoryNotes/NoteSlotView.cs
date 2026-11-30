using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using GameScripts.Services.AssetsProvider;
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
		private float transitionDuration = 0.12f; // [recovered] initializer from .ctor

		private StoryNotePaper paper;

		[CompilerGenerated]
		private Action<NoteSlotView> m_OnPicked;

		public int Index { get; private set; }

		// [recovered]
		public event Action<NoteSlotView> OnPicked
		{
			[CompilerGenerated]
			add
			{
				m_OnPicked = (Action<NoteSlotView>)Delegate.Combine(m_OnPicked, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnPicked = (Action<NoteSlotView>)Delegate.Remove(m_OnPicked, value);
			}
		}

		// [recovered]
		private void OnEnable()
		{
			button.OnClickUp += RaisePicked;
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= RaisePicked;
		}

		// [recovered]
		public void Initialize(int index)
		{
			Index = index;
			number.text = (index + 1).ToString();
		}

		// [recovered]
		public void ShowNote(StoryNoteConfig note)
		{
			if (!paper)
			{
				paper = AssetsProvider.Instantiate(note.Paper, paperHolder);
				paper.Show(note);
				FitPaper();
			}
			button.Activate();
		}

		// [recovered]
		public void ShowBlank()
		{
			if ((bool)paper)
			{
				UnityEngine.Object.Destroy(paper.gameObject);
			}
			button.Deactivate();
		}

		// [recovered]
		public void ShowPicked()
		{
			FadePickedLook(1f);
		}

		// [recovered]
		public void HidePicked()
		{
			FadePickedLook(0f);
		}

		// [recovered]
		private void FitPaper()
		{
			RectTransform paperRect = (RectTransform)paper.transform;
			Rect paperArea = paperRect.rect;
			Rect holderArea = paperHolder.rect;
			float scale = Mathf.Min(holderArea.width / paperArea.width, holderArea.height / paperArea.height);
			paperRect.localScale = Vector3.one * scale;
		}

		// [recovered]
		private void FadePickedLook(float alpha)
		{
			pickedLook.DOKill();
			pickedLook.DOFade(alpha, transitionDuration).SetUpdate(true).SetLink(gameObject);
		}

		// [recovered]
		private void RaisePicked()
		{
			m_OnPicked?.Invoke(this);
		}
	}
}
