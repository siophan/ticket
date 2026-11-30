using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Services.LoadingCurtainService
{
	public class LoadingCurtainService : MonoBehaviour, ILoadingCurtainService, IService, IInjectable
	{
		[SerializeField]
		private LoadingCurtain loadingCurtain;

		public void Show()
		{
		}

		public void Hide()
		{
		}
	}
}
