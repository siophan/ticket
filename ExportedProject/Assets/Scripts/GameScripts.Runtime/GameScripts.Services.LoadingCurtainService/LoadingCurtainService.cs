using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Services.LoadingCurtainService
{
	public class LoadingCurtainService : MonoBehaviour, ILoadingCurtainService, IService, IInjectable
	{
		[SerializeField]
		private LoadingCurtain loadingCurtain;

		// [recovered] shows instantly (no fade in)
		public void Show()
		{
			loadingCurtain.ShowNow();
		}

		// [recovered] fades out
		public void Hide()
		{
			loadingCurtain.Hide();
		}
	}
}
