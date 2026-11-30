using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.MainMenu
{
	public class PlayButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private CubequadButton button;

		private GameStateMachine gameStateMachine;

		private IAnalyticsService analyticsService;

		public CubequadButton Button => null;

		[Inject]
		private void Construct(GameStateMachine gameStateMachine, IAnalyticsService analyticsService)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void StartLevel()
		{
		}
	}
}
