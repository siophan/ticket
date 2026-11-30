using Cpp2ILInjected;
using GameScripts.Services.InputService;
using GameScripts.UI.Popups;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Common;

public abstract class OverlayPopup : UIPopup
{
	private IInputService inputService;

	private bool hadPlayerInput;

	private void Construct(IInputService inputService)
	{
		this.inputService = inputService;
	}

	protected override void OnShow()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		bool flag = default;
		hadPlayerInput = flag;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	protected override void OnHide()
	{
		if (hadPlayerInput)
		{
			hadPlayerInput = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	protected OverlayPopup()
	{
		animationDuration = 0.2f;
		base.scaleAnimationMultiplier = 1.1f;
		((MonoBehaviour)this)._002Ector();
	}
}
