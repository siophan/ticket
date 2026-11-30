using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;

namespace GameScripts.BugReports
{
	public interface IBugReportService : IService, IInjectable
	{
		bool CanSend { get; }

		bool DidLastSessionEndUnexpectedly { get; }

		string ReportsFolder { get; }

		UniTask KeepThisFrame(CancellationToken cancellationToken);

		void NoteCheat(string cheat);

		string WriteSummary(string note);

		UniTask<string> SaveReport(string note, CancellationToken cancellationToken);

		UniTask SendReport(string reportPath, string note, CancellationToken cancellationToken);

		void OpenReportsFolder();
	}
}
