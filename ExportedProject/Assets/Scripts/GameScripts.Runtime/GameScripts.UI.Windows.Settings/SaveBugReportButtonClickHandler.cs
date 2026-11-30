using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	public class SaveBugReportButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private CubequadButton button;

		[SerializeField]
		private TMP_InputField note;

		[SerializeField]
		private BugReportStatusView status;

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

		// [recovered] IBugReportService slot 6 = SaveReport; ShowX calls were inlined; finally = Activate.
		// [recovered:inferred] catch type assumed System.Exception (handler: ShowSaveFailed + Debug.LogException)
		private async UniTaskVoid SaveReportAsync(CancellationToken cancellationToken)
		{
			button.Deactivate();
			status.ShowSaving();
			try
			{
				await bugReportService.SaveReport(note.text, cancellationToken);
				status.ShowSaved();
			}
			catch (Exception exception)
			{
				status.ShowSaveFailed();
				Debug.LogException(exception);
			}
			finally
			{
				button.Activate();
			}
		}
	}
}
