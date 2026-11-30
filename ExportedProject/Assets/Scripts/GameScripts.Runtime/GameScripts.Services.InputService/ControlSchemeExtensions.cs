namespace GameScripts.Services.InputService
{
	public static class ControlSchemeExtensions
	{
		// [recovered:inferred] chain of string equality checks; literals not visible in Cpp2IL, taken from the
		// control scheme names in InputSystemActions JSON. Last check maps to XR (sbb & 5) else None.
		public static ControlScheme ToControlScheme(this string schemeName)
		{
			if (schemeName == "Keyboard&Mouse")
			{
				return ControlScheme.KeyboardMouse;
			}
			if (schemeName == "Gamepad")
			{
				return ControlScheme.Gamepad;
			}
			if (schemeName == "Touch")
			{
				return ControlScheme.Touch;
			}
			if (schemeName == "Joystick")
			{
				return ControlScheme.Joystick;
			}
			return schemeName == "XR" ? ControlScheme.XR : ControlScheme.None;
		}
	}
}
