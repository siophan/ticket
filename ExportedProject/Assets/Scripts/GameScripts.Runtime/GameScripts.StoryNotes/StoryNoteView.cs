using DG.Tweening;
using GameScripts.Services.AssetsProvider;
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
		private float riseDistance = 160f; // [recovered] initializer from .ctor

		[SerializeField]
		private float riseTilt = 3f; // [recovered] initializer from .ctor

		[SerializeField]
		[Unit(Units.Second)]
		private float riseDuration = 0.45f; // [recovered] initializer from .ctor

		[SerializeField]
		[Unit(Units.Second)]
		private float sinkDuration = 0.3f; // [recovered] initializer from .ctor

		[SerializeField]
		private float screenMargin = 16f; // [recovered] initializer from .ctor

		private StoryNotePaper paper;

		private Sequence motion;

		// [recovered]
		public void Show(StoryNoteConfig note)
		{
			ReplacePaper(note);
			ShowRoot();
			Rise();
		}

		// [recovered]
		public void Hide()
		{
			HideRoot();
			Sink();
		}

		// [recovered]
		public void HideNow()
		{
			if (motion != null)
			{
				motion.Kill();
			}
			HideRootNow();
		}

		// [recovered]
		private void ReplacePaper(StoryNoteConfig note)
		{
			if ((bool)paper)
			{
				Object.Destroy(paper.gameObject);
			}
			paper = AssetsProvider.Instantiate(note.Paper, paperHolder);
			paper.Show(note);
			FitPaper();
		}

		// [recovered] scale = min(1, free width / paper width, free height / paper height)
		private void FitPaper()
		{
			RectTransform paperRect = (RectTransform)paper.transform;
			Rect paperArea = paperRect.rect;
			Rect area = ((RectTransform)transform).rect;
			Vector2 holderPosition = paperHolder.anchoredPosition;
			float freeWidth = area.width - (screenMargin + screenMargin);
			float freeHeight = area.height - (Mathf.Abs(holderPosition.y) + screenMargin) * 2f;
			float scale = Mathf.Min(1f, freeWidth / paperArea.width, freeHeight / paperArea.height);
			paperRect.localScale = Vector3.one * scale;
		}

		// [recovered]
		private void Rise()
		{
			RectTransform paperRect = (RectTransform)paper.transform;
			if (motion != null)
			{
				motion.Kill();
			}
			paperRect.anchoredPosition = Vector2.down * riseDistance;
			paperRect.localRotation = Quaternion.Euler(0f, 0f, riseTilt);
			motion = DOTween.Sequence()
				.SetUpdate(true)
				.SetLink(gameObject)
				.Join(paperRect.DOAnchorPos(Vector2.zero, riseDuration).SetEase(Ease.OutCubic))
				.Join(paperRect.DOLocalRotate(Vector3.zero, riseDuration).SetEase(Ease.OutCubic));
		}

		// [recovered]
		private void Sink()
		{
			if (!paper)
			{
				return;
			}
			RectTransform paperRect = (RectTransform)paper.transform;
			if (motion != null)
			{
				motion.Kill();
			}
			motion = DOTween.Sequence()
				.SetUpdate(true)
				.SetLink(gameObject)
				.Join(paperRect.DOAnchorPos(Vector2.down * riseDistance, sinkDuration).SetEase(Ease.InCubic))
				.Join(paperRect.DOLocalRotate(new Vector3(0f, 0f, 0f - riseTilt), sinkDuration).SetEase(Ease.InCubic));
		}
	}
}
