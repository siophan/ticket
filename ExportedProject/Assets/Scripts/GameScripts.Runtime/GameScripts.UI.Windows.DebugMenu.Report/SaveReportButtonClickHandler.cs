using System;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Report
{
	public class SaveReportButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private CubequadButton button;

		[SerializeField]
		private TMP_InputField note;

		[SerializeField]
		private ReportStatusView status;

		private IBugReportService bugReportService;

		// [recovered]
		[Inject]
		private void Construct(IBugReportService bugReportService)
		{
			this.bugReportService = bugReportService;
		}

		// [recovered]
		private void OnEnable()
		{
			button.OnClickUp += SaveReport;
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= SaveReport;
		}

		// [recovered]
		private void SaveReport()
		{
			SaveReportAsync(this.GetCancellationTokenOnDestroy()).Forget();
		}

		// [recovered] vtable +0x480/+0x470 = Deactivate/Activate; slot 6 = SaveReport; ShowSaving/ShowSaved inlined.
		// [recovered:inferred] catch type assumed System.Exception (handler funclet: ShowSaveFailed(ex.Message) + Debug.LogException)
		private async UniTaskVoid SaveReportAsync(CancellationToken cancellationToken)
		{
			button.Deactivate();
			status.ShowSaving();
			try
			{
				string path = await bugReportService.SaveReport(note.text, cancellationToken);
				status.ShowSaved(Path.GetFileName(path));
			}
			catch (Exception ex)
			{
				status.ShowSaveFailed(ex.Message);
				Debug.LogException(ex);
			}
			finally
			{
				button.Activate();
			}
		}
	}
}
