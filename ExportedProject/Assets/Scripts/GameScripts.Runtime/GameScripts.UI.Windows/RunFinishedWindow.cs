using System;
using GameScripts.Core.Common;
using GameScripts.Services.PlayerProgressService;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows
{
	public abstract class RunFinishedWindow : UIWindow
	{
		[SerializeField]
		private TMP_Text levelText;

		private IPlayerProgressService playerProgressService;

		public event Action OnContinueClicked; // [recovered]

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService) // [recovered]
		{
			this.playerProgressService = playerProgressService;
		}

		protected override void OnOpen() // [recovered]
		{
			if ((bool)levelText)
			{
				levelText.text = string.Format("LEVEL {0}", playerProgressService.PlayerProgress.CurrentLevelNumber);
			}
		}

		public void Continue() // [recovered]
		{
			OnContinueClicked?.Invoke();
		}
	}
}
