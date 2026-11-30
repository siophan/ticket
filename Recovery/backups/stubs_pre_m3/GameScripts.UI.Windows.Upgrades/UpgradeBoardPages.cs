using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.Stats;
using GameScripts.StoryNotes;
using GameScripts.UI.Windows.Settings;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.UI.Windows.Upgrades
{
	[RequireComponent(typeof(UpgradeBoard))]
	public class UpgradeBoardPages : MonoBehaviour, IInjectable
	{
		private enum Page
		{
			Upgrades,
			Notes,
			Stats
		}

		[SerializeField]
		private SettingsTab upgradesTab;

		[SerializeField]
		private SettingsTab notesTab;

		[SerializeField]
		private SettingsTab statsTab;

		[SerializeField]
		private CanvasGroup[] upgradesPage;

		[SerializeField]
		private NotesPageView notesPage;

		[SerializeField]
		private StatsPageView statsPage;

		[SerializeField]
		[Unit(Units.Second)]
		private float fadeDuration;

		private const int PageCount = 3;

		private IInputService inputService;

		private UpgradeBoard board;

		private Page shownPage;

		[Inject]
		private void Construct(IInputService inputService)
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void FollowShoulderButtons()
		{
		}

		private void SelectTab(SettingsTab tab)
		{
		}

		private void ShowRememberedPage()
		{
		}

		public void ShowUpgradesPage()
		{
		}

		private void ShowNotesPage()
		{
		}

		private void ShowStatsPage()
		{
		}

		private SettingsTab GetTab(Page page)
		{
			return null;
		}

		private void MarkSelectedTab(SettingsTab selected)
		{
		}

		private static void MarkTab(SettingsTab tab, SettingsTab selected)
		{
		}

		private void FadeUpgradesPage(float alpha)
		{
		}
	}
}
