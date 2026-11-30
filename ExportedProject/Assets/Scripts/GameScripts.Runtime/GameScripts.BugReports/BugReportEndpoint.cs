using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.Networking;

namespace GameScripts.BugReports
{
	public static class BugReportEndpoint
	{
		private const int MaxFailureTextLength = 200;

		// [recovered] multipart POST of the zipped report; failures are rethrown as InvalidOperationException
		public static async UniTask Post(string url, string game, string key, string message, string fileName, byte[] file, CancellationToken cancellationToken)
		{
			List<IMultipartFormSection> form = new List<IMultipartFormSection>();
			form.Add(new MultipartFormDataSection("game", game));
			form.Add(new MultipartFormDataSection("key", key));
			form.Add(new MultipartFormDataSection("message", message));
			form.Add(new MultipartFormFileSection("report", file, fileName, "application/zip"));
			using (UnityWebRequest request = UnityWebRequest.Post(url, form))
			{
				try
				{
					await request.SendWebRequest().WithCancellation(cancellationToken);
				}
				catch (UnityWebRequestException exception)
				{
					throw new InvalidOperationException(DescribeFailure(exception), exception);
				}
			}
		}

		// [recovered] (Shorten is inlined here in the original build)
		private static string DescribeFailure(UnityWebRequestException exception)
		{
			if (exception.ResponseCode == 0)
			{
				return exception.Error;
			}
			if (string.IsNullOrEmpty(exception.Text))
			{
				return string.Format("HTTP {0}", exception.ResponseCode);
			}
			return string.Format("HTTP {0} {1}", exception.ResponseCode, Shorten(exception.Text, MaxFailureTextLength));
		}

		// [recovered]
		private static string Shorten(string text, int length)
		{
			if (text.Length <= length)
			{
				return text;
			}
			return text.Substring(0, length - 1) + "…";
		}
	}
}
