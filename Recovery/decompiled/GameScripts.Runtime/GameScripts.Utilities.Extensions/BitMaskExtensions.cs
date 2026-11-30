namespace GameScripts.Utilities.Extensions;

public static class BitMaskExtensions
{
	public static bool IsMoreThatOneBitSet(int mask)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		object obj = mask - 1;
		int num = mask & obj;
		bool flag = num == 0;
		return !flag;
	}
}
