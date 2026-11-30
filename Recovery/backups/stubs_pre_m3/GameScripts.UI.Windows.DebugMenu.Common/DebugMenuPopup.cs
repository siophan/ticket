using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.UI.Windows.Settings;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Common
{
	public class DebugMenuPopup : OverlayPopup
	{
		[SerializeField]
		private TMP_Text buildInfo;

		[SerializeField]
		private SettingsTab reportTab;

		[SerializeField]
		private string buildInfoFormat;

		[SerializeField]
		private string editorName;

		[SerializeField]
		private string developmentBuildName;

		[SerializeField]
		private string releaseBuildName;

		private GameStateMachine gameStateMachine;

		private string BuildKind => null;

		[Inject]
		private void Construct(GameStateMachine gameStateMachine)
		{
		}

		protected override void OnShow()
		{
		}
	}
}
