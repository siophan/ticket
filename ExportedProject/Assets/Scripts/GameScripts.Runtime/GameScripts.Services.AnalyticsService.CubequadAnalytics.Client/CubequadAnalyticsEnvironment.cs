using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	public static class CubequadAnalyticsEnvironment
	{
		// [recovered] (refresh rate = Math.Round(currentResolution.refreshRateRatio numerator/denominator), from ISIL)
		public static Dictionary<string, object> Collect()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("os", SystemInfo.operatingSystem);
			dictionary.Add("cpu", SystemInfo.processorType);
			dictionary.Add("cores", SystemInfo.processorCount);
			dictionary.Add("ramMb", SystemInfo.systemMemorySize);
			dictionary.Add("gpu", SystemInfo.graphicsDeviceName);
			dictionary.Add("gpuVendor", SystemInfo.graphicsDeviceVendor);
			dictionary.Add("gpuMemMb", SystemInfo.graphicsMemorySize);
			dictionary.Add("gfxApi", SystemInfo.graphicsDeviceType.ToString());
			dictionary.Add("screenW", Screen.width);
			dictionary.Add("screenH", Screen.height);
			RefreshRate refreshRateRatio = Screen.currentResolution.refreshRateRatio;
			dictionary.Add("refreshHz", Math.Round((double)refreshRateRatio.numerator / (double)refreshRateRatio.denominator));
			dictionary.Add("windowMode", Screen.fullScreenMode.ToString());
			string[] names = QualitySettings.names;
			dictionary.Add("quality", names[QualitySettings.GetQualityLevel()]);
			dictionary.Add("language", Application.systemLanguage.ToString());
			dictionary.Add("country", RegionCountry());
			dictionary.Add("steamDeck", IsSteamDeck());
			return dictionary;
		}

		// [recovered] (unresolved call @1803F2540 = Application.isEditor)
		public static string BuildKind()
		{
			if (Application.isEditor)
			{
				return "editor";
			}
			return Debug.isDebugBuild ? "development" : "release";
		}

		// [recovered] (unresolved call @1803F2540 = Application.isEditor)
		public static string BuildId()
		{
			string text = Application.isEditor ? string.Empty : (Application.buildGUID ?? string.Empty);
			if (text.Length > 8)
			{
				return text.Substring(0, 8);
			}
			return text;
		}

		// [recovered] (vtable +0x230 on RegionInfo = TwoLetterISORegionName; handler returns string.Empty)
		private static string RegionCountry()
		{
			try
			{
				return RegionInfo.CurrentRegion.TwoLetterISORegionName;
			}
			catch
			{
				return string.Empty;
			}
		}

		// [recovered]
		private static bool IsSteamDeck()
		{
			return Environment.GetEnvironmentVariable("SteamDeck") == "1";
		}
	}
}
