using Cpp2ILInjected;

namespace GameScripts.Services.InputService;

public static class ControlSchemeExtensions
{
	public static ControlScheme ToControlScheme(string schemeName)
	{
		//IL_00ce: Unsupported input type for neg.
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected I4, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839297FD]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
		object obj = default;
		if (obj != null)
		{
			return ControlScheme.KeyboardMouse;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
		object obj2 = default;
		if (obj2 != null)
		{
			return ControlScheme.Gamepad;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
		object obj3 = default;
		if (obj3 != null)
		{
			return ControlScheme.Touch;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
		object obj4 = default;
		if (obj4 != null)
		{
			return ControlScheme.Joystick;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
		object obj6 = default;
		object obj5 = 0 - obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sbb eax,eax\"");
		return (ControlScheme)(obj5 & 5);
	}
}
