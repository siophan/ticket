using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.PaperDrapeService;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.PaperDrape;

public class TicketDrape : MonoBehaviour, IInjectable
{
	private MeshRenderer cardRenderer;

	private readonly float[] shape;

	private readonly float[] bentShape;

	private IPaperDrapeService paperDrapeService;

	private Ticket ticket;

	private Tween straightening;

	private int slot;

	public bool IsBent
	{
		get
		{
			int num = slot >> 31;
			return (byte)(num ^ 1) != 0;
		}
	}

	private Ticket Ticket
	{
		get
		{
			if ((bool)ticket)
			{
				return ticket;
			}
			return ticket = GetComponent<Ticket>();
		}
	}

	private void Construct(IPaperDrapeService paperDrapeService)
	{
		this.paperDrapeService = paperDrapeService;
	}

	private void OnDestroy()
	{
		if (straightening != null)
		{
			TweenExtensions.Kill(straightening);
		}
		if (slot >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015BC0");
		}
	}

	public void BendLike(int sourceSlot)
	{
		//IL_0142: Expected Obj, but got I4
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		if (straightening != null)
		{
			TweenExtensions.Kill(straightening);
		}
		if (slot < 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			int num = default;
			slot = num;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015C50");
		object obj = 32;
		do
		{
			float[] array = shape;
			float[] array2 = bentShape;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ rcx_v8+v126 @ rax_v10 (System.Single[])]");
			_ = 0;
			obj += 4;
		}
		while ((nint)obj < 872);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015C50");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		uint num2 = default;
		cardRenderer.Internal_SetShaderUserValueUInt(num2);
		Ticket ticket = Ticket;
		ticket.ScratchSurface__BackingField.ApplyDrapeSlot(num2);
		Ticket ticket2 = Ticket;
		ticket2.Print__BackingField.HidePrint(this);
	}

	public void Straighten(float duration, Ease ease)
	{
		if (slot >= 0)
		{
			if (straightening != null)
			{
				TweenExtensions.Kill(straightening);
			}
			TweenCallback<float> onVirtualUpdate = ApplyBend;
			Tweener tweener = DOVirtual.Float(1f, 0f, duration, onVirtualUpdate);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			GameObject gameObject = base.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
			TweenCallback tweenCallback = StopBending;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
			Tween tween = default;
			straightening = tween;
		}
	}

	private void ApplyBend(float share)
	{
		//IL_0070: Expected Obj, but got I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		object obj = 32;
		do
		{
			float[] array = shape;
			float[] array2 = bentShape;
			float num = share;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rdx_v2+v41 @ rcx_v3 (System.Single[])]");
			float num2 = num * 0f;
			obj += 4;
		}
		while ((nint)obj < 872);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015C50");
	}

	private void StopBending()
	{
		//IL_0055: Expected I4, but got I8
		straightening = null;
		cardRenderer.Internal_SetShaderUserValueUInt(0u);
		Ticket ticket = Ticket;
		ticket.ScratchSurface__BackingField.ApplyDrapeSlot(0u);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015BC0");
		slot = -1;
		Ticket ticket2 = Ticket;
		ticket2.Print__BackingField.ShowPrint(this);
	}

	private void ShowDrape(uint userValue)
	{
		cardRenderer.Internal_SetShaderUserValueUInt(userValue);
		Ticket ticket = Ticket;
		ticket.ScratchSurface__BackingField.ApplyDrapeSlot(userValue);
	}

	public TicketDrape()
	{
		//IL_001e: Expected I4, but got I8
		float[] array = new float[210];
		shape = array;
		float[] array2 = new float[210];
		bentShape = array2;
		slot = -1;
		base._002Ector();
	}
}
