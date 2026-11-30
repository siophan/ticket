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

		protected void ShowGroup(int index, float time)
		{
		}

		protected void ShowGroup(int index)
		{
		}
	}
}
