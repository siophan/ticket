using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.UI.Buttons;

public class FeedbackButtonClickHandler : MonoBehaviour, IInjectable
{
	private BaseButton button;

	private string feedbackUrl;

	private void Construct(IConfigsProvider configsProvider)
	{
		//IL_0026: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v4+28]");
		feedbackUrl = (string)0;
		enabled = true;
		GameObject gameObject = base.gameObject;
		bool flag = string.IsNullOrWhiteSpace(feedbackUrl);
		bool active = (byte)((flag ? 1u : 0u) ^ 1u) != 0;
		gameObject.SetActive(active);
	}

	private void OnEnable()
	{
		Action value = OpenFeedbackPage;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = OpenFeedbackPage;
		button.OnClickUp -= value;
	}

	private void OpenFeedbackPage()
	{
		Application.OpenURL(feedbackUrl);
	}
}
