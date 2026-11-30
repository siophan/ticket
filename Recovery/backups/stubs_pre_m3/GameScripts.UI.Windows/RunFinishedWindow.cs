using System;
using System.Runtime.CompilerServices;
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

		[CompilerGenerated]
		private Action m_OnContinueClicked;

		public event Action OnContinueClicked
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService)
		{
		}

		protected override void OnOpen()
		{
		}

		public void Continue()
		{
		}
	}
}
