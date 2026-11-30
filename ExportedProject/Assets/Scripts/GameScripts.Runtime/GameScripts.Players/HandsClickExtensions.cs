namespace GameScripts.Players
{
	public static class HandsClickExtensions
	{
		// [recovered]
		public static bool IsRefusal(this HandsClick click)
		{
			return (uint)(click - HandsClick.RefusedHandsFull) <= 2u || (uint)(click - HandsClick.RefusedNotAPrize) <= 1u;
		}

		// [recovered]
		public static bool IsAction(this HandsClick click)
		{
			return click != HandsClick.None && !click.IsRefusal();
		}
	}
}
