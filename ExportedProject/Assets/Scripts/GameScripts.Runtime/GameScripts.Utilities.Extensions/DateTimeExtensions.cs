using System;
using System.Globalization;
using System.Net;
using System.Threading.Tasks;

namespace GameScripts.Utilities.Extensions
{
	public static class DateTimeExtensions
	{
		private const string GoogleUrl = "http://www.google.com";

		private const string GoogleDateFormat = "ddd, dd MMM yyyy HH:mm:ss 'GMT'";

		// [recovered]
		public static string SecondsToTimeString(this int timeInSeconds)
		{
			int hours = timeInSeconds / 3600;
			int minutes = (timeInSeconds - hours * 3600) / 60;
			int seconds = timeInSeconds % 60;
			if (hours == 0)
			{
				return string.Format("{0:00}:{1:00}", minutes, seconds);
			}
			return string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
		}

		// [recovered]
		public static string SecondsToTimeString(this float timeInSeconds)
		{
			int hours = (int)Math.Floor(timeInSeconds / 3600f);
			int minutes = (int)Math.Floor(timeInSeconds % 3600f / 60f);
			int seconds = (int)Math.Floor(timeInSeconds % 60f);
			if (hours == 0)
			{
				return string.Format("{0:00}:{1:00}", minutes, seconds);
			}
			return string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
		}

		// [recovered]
		public static DateTime GetDateTimeFromGoogle()
		{
			using (WebResponse response = WebRequest.Create(GoogleUrl).GetResponse())
			{
				return DateTime.ParseExact(response.Headers["date"], GoogleDateFormat, CultureInfo.InvariantCulture.DateTimeFormat, DateTimeStyles.AssumeUniversal);
			}
		}

		// [recovered]
		public static bool TryToGetDateTimeFromGoogle(out DateTime datetime)
		{
			using (WebResponse response = WebRequest.Create(GoogleUrl).GetResponse())
			{
				datetime = DateTime.ParseExact(response.Headers["date"], GoogleDateFormat, CultureInfo.InvariantCulture.DateTimeFormat, DateTimeStyles.AssumeUniversal);
				return true;
			}
		}

		// [recovered]
		public static async Task<DateTime> GetDateTimeFromGoogleAsync()
		{
			using (WebResponse response = await WebRequest.Create(GoogleUrl).GetResponseAsync())
			{
				return DateTime.ParseExact(response.Headers["date"], GoogleDateFormat, CultureInfo.InvariantCulture.DateTimeFormat, DateTimeStyles.AssumeUniversal);
			}
		}

		// [recovered]
		public static async Task<Tuple<bool, DateTime>> TryToGetDateTimeFromGoogleAsync()
		{
			using (WebResponse response = await WebRequest.Create(GoogleUrl).GetResponseAsync())
			{
				DateTime dateTime = DateTime.ParseExact(response.Headers["date"], GoogleDateFormat, CultureInfo.InvariantCulture.DateTimeFormat, DateTimeStyles.AssumeUniversal);
				return new Tuple<bool, DateTime>(true, dateTime);
			}
		}

		// [recovered]
		public static DateTime DateTimeFromInvariantString(string dateTime)
		{
			if (dateTime == string.Empty || dateTime == null)
			{
				return default(DateTime);
			}
			return DateTime.ParseExact(dateTime, "O", CultureInfo.InvariantCulture);
		}

		// [recovered]
		public static string InvariantStringFromDateTime(DateTime dateTime)
		{
			return dateTime.ToString("O");
		}

		// [recovered]
		public static float FromMinutesToSeconds(float minutes)
		{
			return minutes * 60f;
		}
	}
}
