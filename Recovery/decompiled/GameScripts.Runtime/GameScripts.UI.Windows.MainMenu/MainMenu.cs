using Cpp2ILInjected;
using GameScripts.TicketRooms;
using UnityEngine;

namespace GameScripts.UI.Windows.MainMenu;

public class MainMenu : UIWindow
{
	private ContinueButtonAvailability continueButton;

	protected override void OnOpen()
	{
		//IL_0070: Expected Obj, but got I
		//IL_00db: Expected Obj, but got I
		//IL_00f1: Expected Obj, but got I4
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected I4, but got Unknown
		ContinueButtonAvailability continueButtonAvailability = continueButton;
		GameObject gameObject = continueButton.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		bool active;
		if (obj == null)
		{
			active = false;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rax_v9+48]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v10+20]");
			if ((nint)0 != 0)
			{
				active = false;
			}
			else if (!continueButtonAvailability.isDemo)
			{
				active = true;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v12+38]");
				int paidTicketCount = ((TicketRoomsData)0).PaidTicketCount;
				object obj3 = paidTicketCount - continueButtonAvailability.demoClearedTicketCount;
				int num = paidTicketCount ^ continueButtonAvailability.demoClearedTicketCount;
				int num2 = paidTicketCount ^ obj3;
				int num3 = num & num2;
				bool flag = num3 < 0;
				bool flag2 = (nint)obj3 < 0;
				active = flag2 != flag;
			}
		}
		gameObject.SetActive(active);
	}
}
