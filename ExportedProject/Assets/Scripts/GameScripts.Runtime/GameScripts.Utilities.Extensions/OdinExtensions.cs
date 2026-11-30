namespace GameScripts.Utilities.Extensions
{
	public static class OdinExtensions
	{
		public const string GetListElementLabelNameWithIndexRow = "@\"Row \" + ($property.Index + 1)";

		public const string GetListElementLabelNameWithIndexRoundData = "@\"Round Data \" + ($property.Index + 1)";

		public const string GetListElementLabelNameWithIndexInverted = "@\"Row \" + ($property.Parent.Parent.Children.Count - $property.Parent.Index)";
	}
}
