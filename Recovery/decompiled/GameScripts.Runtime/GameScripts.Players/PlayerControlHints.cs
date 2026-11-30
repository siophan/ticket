using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.UI.ControlHints;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerControlHints : MonoBehaviour, IInjectable
{
	private IInputService inputService;

	private IUIService uiService;

	private Player player;

	private PlayerHands hands;

	private PlayerMovement movement;

	private void Construct(IInputService inputService, IUIService uiService)
	{
		this.inputService = inputService;
		this.uiService = uiService;
	}

	private void Awake()
	{
		Player component = GetComponent<Player>();
		player = component;
		PlayerHands component2 = GetComponent<PlayerHands>();
		hands = component2;
		PlayerMovement component3 = GetComponent<PlayerMovement>();
		movement = component3;
	}

	private void LateUpdate()
	{
		ListUsableControls();
	}

	private void OnDisable()
	{
		//IL_004c: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Object obj = default;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v4 (UnityEngine.Object)+98]");
			((ControlHintsView)0).HideAllNow();
		}
	}

	private void ListUsableControls()
	{
		//IL_00b2: Expected Obj, but got I
		//IL_0157: Expected Obj, but got I
		//IL_0240: Expected Obj, but got I
		//IL_0229: Expected Obj, but got I
		//IL_0276: Expected Obj, but got I
		//IL_0097: Expected Obj, but got I
		//IL_020e: Expected Obj, but got I
		//IL_013c: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj != null)
		{
			Player player = this.player;
			PlayerZoom playerZoom = player.Zoom__BackingField;
			if (!playerZoom.IsWidened__BackingField)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+98]");
				((ControlHintsView)0).ShowHint(ControlHintId.Zoom);
				goto IL_00cf;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+98]");
		((ControlHintsView)0).HideHint(ControlHintId.Zoom);
		if (obj != null)
		{
			goto IL_00cf;
		}
		goto IL_0141;
		IL_022a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+98]");
		((ControlHintsView)0).HideHint(ControlHintId.Drop);
		if (obj == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+98]");
			((ControlHintsView)0).HideHint(ControlHintId.UpgradeBoard);
			return;
		}
		goto IL_0213;
		IL_0141:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+98]");
		((ControlHintsView)0).HideHint(ControlHintId.Run);
		if (obj != null)
		{
			goto IL_0174;
		}
		goto IL_022a;
		IL_0174:
		PlayerHands playerHands = hands;
		bool flag = playerHands.heldTicket != null;
		if (flag || (playerHands.IsHoldingNote__BackingField == flag && playerHands.stack.HasPrizeTicket))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+98]");
			((ControlHintsView)0).ShowHint(ControlHintId.Drop);
			goto IL_0213;
		}
		goto IL_022a;
		IL_00cf:
		PlayerMovement playerMovement = movement;
		if (!playerMovement.IsMoveInputEnabled__BackingField || !playerMovement.CanRun)
		{
			goto IL_0141;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+98]");
		((ControlHintsView)0).ShowHint(ControlHintId.Run);
		goto IL_0174;
		IL_0213:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+98]");
		((ControlHintsView)0).ShowHint(ControlHintId.UpgradeBoard);
	}

	private static void ListOnlyIfUsable(ControlHintsView hints, ControlHintId id, bool isUsable)
	{
		if (!isUsable)
		{
			hints.HideHint(id);
		}
		else
		{
			hints.ShowHint(id);
		}
	}
}
