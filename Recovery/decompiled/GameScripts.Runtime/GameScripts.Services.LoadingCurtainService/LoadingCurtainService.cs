using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Services.LoadingCurtainService;

public class LoadingCurtainService : MonoBehaviour, ILoadingCurtainService, IService, IInjectable
{
	private LoadingCurtain loadingCurtain;

	public void Show()
	{
		LoadingCurtain loadingCurtain = this.loadingCurtain;
		int num = DOTween.Kill(this.loadingCurtain);
		loadingCurtain.canvasGroup.alpha = 1f;
		loadingCurtain.canvasGroup.blocksRaycasts = true;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		loadingCurtain.ticketStage.Show();
		loadingCurtain.loader.Play();
	}

	public void Hide()
	{
		LoadingCurtain loadingCurtain = this.loadingCurtain;
		int num = DOTween.Kill(this.loadingCurtain);
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(loadingCurtain.canvasGroup, 0f, 0.2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		GameObject gameObject = this.loadingCurtain.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		TweenCallback tweenCallback = this.loadingCurtain.FinishHiding;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		loadingCurtain.loader.Stop();
	}
}
