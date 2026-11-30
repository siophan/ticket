using DG.Tweening;
using GameScripts.UI.Common;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.StoryNotes
{
	public class StoryNoteView : UIPanel
	{
		[SerializeField]
		private RectTransform paperHolder;

		[SerializeField]
		private float riseDistance;

		[SerializeField]
		private float riseTilt;

		[SerializeField]
		[Unit(Units.Second)]
		private float riseDuration;

		[SerializeField]
		[Unit(Units.Second)]
		private float sinkDuration;

		[SerializeField]
		private float screenMargin;

		private StoryNotePaper paper;

		private Sequence motion;

		public void Show(StoryNoteConfig note)
		{
		}

		public void Hide()
		{
		}

		public void HideNow()
		{
		}

		private void ReplacePaper(StoryNoteConfig note)
		{
		}

		private void FitPaper()
		{
		}

		private void Rise()
		{
		}

		private void Sink()
		{
		}
	}
}
