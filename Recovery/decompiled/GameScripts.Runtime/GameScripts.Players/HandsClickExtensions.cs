namespace GameScripts.Players;

public static class HandsClickExtensions
{
	public static bool IsRefusal(HandsClick click)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_003c: Expected Obj, but got I4
		object obj = click - 5;
		if ((nint)obj > 2)
		{
			object obj2 = click - 14;
			if ((nint)obj2 > 1)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsAction(HandsClick click)
	{
		//IL_002b: Expected Obj, but got I4
		//IL_0059: Expected Obj, but got I4
		if (click != HandsClick.None)
		{
			object obj = click - 5;
			if ((nint)obj > 2)
			{
				object obj2 = click - 14;
				if ((nint)obj2 > 1)
				{
					return true;
				}
			}
		}
		return false;
	}
}
