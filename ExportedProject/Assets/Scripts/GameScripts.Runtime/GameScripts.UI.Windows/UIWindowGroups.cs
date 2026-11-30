using DG.Tweening;
using UnityEngine;

namespace GameScripts.UI.Windows
{
	public class UIWindowGroups : UIWindow
	{
		[Header("Groups")]
		[SerializeField]
		protected CanvasGroup[] groups;

		private Sequence sequence;

		protected void ShowGroup(int index, float time) // [recovered]
		{
			if (sequence != null)
			{
				sequence.Kill();
			}
			sequence = DOTween.Sequence();
			for (int i = 0; i < groups.Length; i++)
			{
				CanvasGroup group = groups[i];
				Tween tween;
				if (index != i)
				{
					if (!group.gameObject.activeSelf)
					{
						continue;
					}
					group.blocksRaycasts = false;
					group.interactable = false;
					tween = group.DOFade(0f, time).OnComplete(() => group.gameObject.SetActive(false));
				}
				else
				{
					group.gameObject.SetActive(true);
					group.alpha = 0f;
					group.blocksRaycasts = true;
					group.interactable = true;
					tween = group.DOFade(1f, time);
				}
				sequence.Join(tween);
			}
		}

		protected void ShowGroup(int index) // [recovered]
		{
			if (sequence != null)
			{
				sequence.Kill();
			}
			for (int i = 0; i < groups.Length; i++)
			{
				bool selected = index == i;
				if (!selected)
				{
					groups[i].gameObject.SetActive(false);
					groups[i].alpha = 0f;
				}
				else
				{
					groups[i].alpha = 1f;
					groups[i].gameObject.SetActive(true);
				}
				groups[i].blocksRaycasts = selected;
				groups[i].interactable = selected;
			}
		}
	}
}
