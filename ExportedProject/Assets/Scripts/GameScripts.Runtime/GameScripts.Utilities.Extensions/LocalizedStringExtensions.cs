using UnityEngine.Localization;

namespace GameScripts.Utilities.Extensions
{
	public static class LocalizedStringExtensions
	{
		// [recovered]
		public static string GetLocalizedStringOrEmpty(this LocalizedString text, params object[] arguments)
		{
			if (text.IsEmpty)
			{
				return string.Empty;
			}
			return text.GetLocalizedString(arguments);
		}
	}
}
