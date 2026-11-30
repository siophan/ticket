using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.UI.Windows.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameScripts.UI.Windows.DebugMenu.Common
{
	public class DebugMenuPopup : OverlayPopup
	{
		[SerializeField]
		private TMP_Text buildInfo;

		[SerializeField]
		private SettingsTab reportTab;

		[SerializeField]
		private string buildInfoFormat = "v{0}   {1}   {2}   {3}";

		[SerializeField]
		private string editorName = "editor";

		[SerializeField]
		private string developmentBuildName = "development build";

		[SerializeField]
		private string releaseBuildName = "release build";

		private GameStateMachine gameStateMachine;

		// [recovered] 1803F2540 = Application.isEditor
		private string BuildKind
		{
			get
			{
				if (Application.isEditor)
				{
					return editorName;
				}
				if (Debug.isDebugBuild)
				{
					return developmentBuildName;
				}
				return releaseBuildName;
			}
		}

		// [recovered]
		[Inject]
		private void Construct(GameStateMachine gameStateMachine)
		{
			this.gameStateMachine = gameStateMachine;
		}

		// [recovered] base.OnShow inlined; 4th arg = CurrentState?.GetType().Name (virtual Type.Name), reportTab.Press() inlined
		protected override void OnShow()
		{
			base.OnShow();
			string stateName = gameStateMachine.CurrentState?.GetType().Name ?? string.Empty;
			buildInfo.text = string.Format(buildInfoFormat, Application.version, BuildKind, SceneManager.GetActiveScene().name, stateName);
			if (LogRecorder.HasUnseenErrors)
			{
				reportTab.Press();
			}
		}
	}
}
