using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.UI.Common;
using UnityEngine;

namespace GameScripts.Services.LoadingCurtainService;

public class LoadingCurtain : MonoBehaviour, IInjectable
{
	private CanvasGroup canvasGroup;

	private Loader loader;

	private LoadingTicketStage ticketStage;

	private IInputService inputService;

	private void Construct(IInputService inputService)
	{
		this.inputService = inputService;
	}

	private void OnDisable()
	{
		loader.Stop();
	}

	public void Show()
	{
		int num = DOTween.Kill(this);
		canvasGroup.blocksRaycasts = true;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		ticketStage.Show();
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(canvasGroup, 1f, 0.2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		loader.Play();
	}

	public void ShowNow()
	{
		int num = DOTween.Kill(this);
		canvasGroup.alpha = 1f;
		canvasGroup.blocksRaycasts = true;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		ticketStage.Show();
		loader.Play();
	}

	public void Hide()
	{
		int num = DOTween.Kill(this);
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(canvasGroup, 0f, 0.2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		TweenCallback tweenCallback = FinishHiding;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		loader.Stop();
	}

	public void HideNow()
	{
		int num = DOTween.Kill(this);
		canvasGroup.alpha = 0f;
		_ = 0;
		GameObject gameObject = ticketStage.gameObject;
		gameObject.SetActive(value: false);
		canvasGroup.blocksRaycasts = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	private void FinishHiding()
	{
		_ = 0;
		GameObject gameObject = ticketStage.gameObject;
		gameObject.SetActive(value: false);
		canvasGroup.blocksRaycasts = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	private void BlockScreensBehind()
	{
		canvasGroup.blocksRaycasts = true;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	private void UnblockScreensBehind()
	{
		canvasGroup.blocksRaycasts = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}
}
