using DG.Tweening;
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
		private float fadeDuration = 0.15f; // [recovered]

		private const int PageCount = 3;

		private IInputService inputService;

		private UpgradeBoard board;

		private Page shownPage;

		[Inject]
		private void Construct(IInputService inputService)
		{
			// [recovered]
			this.inputService = inputService;
		}

		private void Awake()
		{
			// [recovered]
			board = GetComponent<UpgradeBoard>();
		}

		private void OnEnable()
		{
			// [recovered]
			upgradesTab.OnClicked += SelectTab;
			notesTab.OnClicked += SelectTab;
			statsTab.OnClicked += SelectTab;
			board.OnOpened += ShowRememberedPage;
		}

		private void OnDisable()
		{
			// [recovered]
			upgradesTab.OnClicked -= SelectTab;
			notesTab.OnClicked -= SelectTab;
			statsTab.OnClicked -= SelectTab;
			board.OnOpened -= ShowRememberedPage;
		}

		private void Update()
		{
			// [recovered]
			FollowShoulderButtons();
		}

		private void FollowShoulderButtons()
		{
			// [recovered] shoulder buttons cycle the tabs; while the guide is shown they are refused
			if (!board.IsOpen)
			{
				return;
			}
			int step;
			if (inputService.WasNextTabPressedThisFrame)
			{
				step = 1;
			}
			else if (inputService.WasPreviousTabPressedThisFrame)
			{
				step = -1;
			}
			else
			{
				return;
			}
			if (board.Guide.IsShown)
			{
				board.Guide.Refuse();
				return;
			}
			GetTab((Page)(((int)shownPage + step + PageCount) % PageCount)).Press();
		}

		private void SelectTab(SettingsTab tab)
		{
			// [recovered]
			if (tab == notesTab)
			{
				ShowNotesPage();
			}
			else if (tab == statsTab)
			{
				ShowStatsPage();
			}
			else
			{
				ShowUpgradesPage();
			}
		}

		private void ShowRememberedPage()
		{
			// [recovered]
			switch (shownPage)
			{
				case Page.Notes:
					ShowNotesPage();
					break;
				case Page.Stats:
					ShowStatsPage();
					break;
				default:
					ShowUpgradesPage();
					break;
			}
		}

		public void ShowUpgradesPage()
		{
			// [recovered]
			shownPage = Page.Upgrades;
			MarkSelectedTab(upgradesTab);
			FadeUpgradesPage(1f);
			notesPage.Hide();
			statsPage.Hide();
		}

		private void ShowNotesPage()
		{
			// [recovered]
			shownPage = Page.Notes;
			MarkSelectedTab(notesTab);
			FadeUpgradesPage(0f);
			statsPage.Hide();
			notesPage.Show();
		}

		private void ShowStatsPage()
		{
			// [recovered]
			shownPage = Page.Stats;
			MarkSelectedTab(statsTab);
			FadeUpgradesPage(0f);
			notesPage.Hide();
			statsPage.Show(board.CountOwnedNodes(), board.NodeCount);
		}

		private SettingsTab GetTab(Page page)
		{
			// [recovered]
			switch (page)
			{
				case Page.Notes:
					return notesTab;
				case Page.Stats:
					return statsTab;
				default:
					return upgradesTab;
			}
		}

		private void MarkSelectedTab(SettingsTab selected)
		{
			// [recovered]
			MarkTab(upgradesTab, selected);
			MarkTab(notesTab, selected);
			MarkTab(statsTab, selected);
		}

		private static void MarkTab(SettingsTab tab, SettingsTab selected)
		{
			// [recovered]
			if (tab == selected)
			{
				tab.ShowSelected();
			}
			else
			{
				tab.HideSelected();
			}
		}

		private void FadeUpgradesPage(float alpha)
		{
			// [recovered]
			bool isInteractive = alpha > 0f;
			foreach (CanvasGroup page in upgradesPage)
			{
				page.interactable = isInteractive;
				page.blocksRaycasts = isInteractive;
				page.DOKill();
				page.DOFade(alpha, fadeDuration).SetUpdate(true).SetLink(page.gameObject);
			}
		}
	}
}
