using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.Stats;
using GameScripts.StoryNotes;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows.Settings;
using UnityEngine;

namespace GameScripts.UI.Windows.Upgrades;

public class UpgradeBoardPages : MonoBehaviour, IInjectable
{
	private enum Page
	{
		Upgrades,
		Notes,
		Stats
	}

	private SettingsTab upgradesTab;

	private SettingsTab notesTab;

	private SettingsTab statsTab;

	private CanvasGroup[] upgradesPage;

	private NotesPageView notesPage;

	private StatsPageView statsPage;

	private float fadeDuration = 0.15f;

	private const int PageCount = 3;

	private IInputService inputService;

	private UpgradeBoard board;

	private Page shownPage;

	private void Construct(IInputService inputService)
	{
		this.inputService = inputService;
	}

	private void Awake()
	{
		UpgradeBoard component = GetComponent<UpgradeBoard>();
		board = component;
	}

	private void OnEnable()
	{
		Action<SettingsTab> value = SelectTab;
		upgradesTab.OnClicked += value;
		Action<SettingsTab> value2 = SelectTab;
		notesTab.OnClicked += value2;
		Action<SettingsTab> value3 = SelectTab;
		statsTab.OnClicked += value3;
		Action value4 = ShowRememberedPage;
		board.OnOpened += value4;
	}

	private void OnDisable()
	{
		Action<SettingsTab> value = SelectTab;
		upgradesTab.OnClicked -= value;
		Action<SettingsTab> value2 = SelectTab;
		notesTab.OnClicked -= value2;
		Action<SettingsTab> value3 = SelectTab;
		statsTab.OnClicked -= value3;
		Action value4 = ShowRememberedPage;
		board.OnOpened -= value4;
	}

	private void Update()
	{
		//IL_0057: Expected Obj, but got I4
		//IL_008c: Expected Obj, but got I4
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_00f2: Expected Obj, but got I4
		UpgradeBoard upgradeBoard = board;
		if (!((UIPopup)upgradeBoard).IsOpen__BackingField)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		object obj2;
		if (obj != null)
		{
			obj2 = 4;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj3 = default;
			if (obj3 == null)
			{
				return;
			}
			obj2 = 2;
		}
		UpgradeBoardGuide guide = board.Guide;
		if (!guide.IsShown__BackingField)
		{
			object obj4 = shownPage + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul ecx\"");
			object obj5 = 0 * 2;
			object obj6 = obj4 - obj5;
			SettingsTab settingsTab;
			if ((nint)obj6 == 1)
			{
				settingsTab = notesTab;
			}
			else
			{
				settingsTab = (((nint)obj6 != 2) ? upgradesTab : statsTab);
			}
			settingsTab.Press();
		}
		else
		{
			UpgradeBoardGuide guide2 = board.Guide;
			guide2.Refuse();
		}
	}

	private void FollowShoulderButtons()
	{
		//IL_0057: Expected Obj, but got I4
		//IL_008c: Expected Obj, but got I4
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_00f2: Expected Obj, but got I4
		UpgradeBoard upgradeBoard = board;
		if (!((UIPopup)upgradeBoard).IsOpen__BackingField)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		object obj2;
		if (obj != null)
		{
			obj2 = 4;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj3 = default;
			if (obj3 == null)
			{
				return;
			}
			obj2 = 2;
		}
		UpgradeBoardGuide guide = board.Guide;
		if (!guide.IsShown__BackingField)
		{
			object obj4 = shownPage + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"imul ecx\"");
			object obj5 = 0 * 2;
			object obj6 = obj4 - obj5;
			SettingsTab settingsTab;
			if ((nint)obj6 == 1)
			{
				settingsTab = notesTab;
			}
			else
			{
				settingsTab = (((nint)obj6 != 2) ? upgradesTab : statsTab);
			}
			settingsTab.Press();
		}
		else
		{
			UpgradeBoardGuide guide2 = board.Guide;
			guide2.Refuse();
		}
	}

	private void SelectTab(SettingsTab tab)
	{
		if (tab != notesTab)
		{
			if (!(tab == statsTab))
			{
				ShowUpgradesPage();
			}
			else
			{
				ShowStatsPage();
			}
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 92 Invalid \"Jump target not found in method: 0x1805B2DB0\"");
		}
	}

	private void ShowRememberedPage()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 12 Invalid \"Jump target not found in method: 0x1805B2DB0\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 23 Invalid \"Jump target not found in method: 0x1805B2E60\"");
		ShowUpgradesPage();
	}

	public void ShowUpgradesPage()
	{
		shownPage = Page.Upgrades;
		MarkTab(upgradesTab, upgradesTab);
		MarkTab(notesTab, upgradesTab);
		MarkTab(statsTab, upgradesTab);
		FadeUpgradesPage(1f);
		notesPage.Hide();
		statsPage.Hide();
	}

	private void ShowNotesPage()
	{
		shownPage = Page.Notes;
		MarkTab(upgradesTab, notesTab);
		MarkTab(notesTab, notesTab);
		MarkTab(statsTab, notesTab);
		FadeUpgradesPage(0f);
		statsPage.Hide();
		notesPage.Show();
	}

	private void ShowStatsPage()
	{
		shownPage = Page.Stats;
		MarkTab(upgradesTab, statsTab);
		MarkTab(notesTab, statsTab);
		MarkTab(statsTab, statsTab);
		FadeUpgradesPage(0f);
		notesPage.Hide();
		int boughtUpgradeCount = board.CountOwnedNodes();
		UpgradeBoard upgradeBoard = board;
		UpgradeNodeView[] nodes = upgradeBoard.nodes;
		statsPage.Show(boughtUpgradeCount, nodes.Length);
	}

	private SettingsTab GetTab(Page page)
	{
		return page switch
		{
			Page.Notes => notesTab, 
			Page.Stats => statsTab, 
			_ => upgradesTab, 
		};
	}

	private void MarkSelectedTab(SettingsTab selected)
	{
		MarkTab(upgradesTab, selected);
		MarkTab(notesTab, selected);
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 20 Invalid \"Jump target not found in method: 0x1805B29A0\"");
	}

	private static void MarkTab(SettingsTab tab, SettingsTab selected)
	{
		if (!(tab == selected))
		{
			tab.HideSelected();
		}
		else
		{
			tab.ShowSelected();
		}
	}

	private void FadeUpgradesPage(float alpha)
	{
		//IL_0013: Invalid comparison between F4 and I4
		//IL_0022: Invalid comparison between F4 and I4
		//IL_0059: Expected Obj, but got I4
		//IL_006c: Expected Obj, but got I4
		//IL_0075: Expected Obj, but got I4
		//IL_008f: Expected Obj, but got I
		//IL_00a4: Expected Obj, but got I
		//IL_00bf: Expected Obj, but got I
		//IL_00de: Expected Obj, but got I
		//IL_0102: Expected Obj, but got I
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		CanvasGroup[] array = upgradesPage;
		bool flag = alpha < 0f;
		bool flag2 = alpha == 0f;
		bool flag3 = !flag;
		bool flag4 = !flag2;
		bool flag5 = flag4 & flag3;
		object obj = 32;
		CanvasGroup[] array2 = upgradesPage;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r14_v4+v72 @ rax_v6 (UnityEngine.CanvasGroup[])]");
			((CanvasGroup)0).interactable = flag5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r14_v4+v72 @ rax_v6 (UnityEngine.CanvasGroup[])]");
			((CanvasGroup)0).blocksRaycasts = flag5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r14_v4+v72 @ rax_v6 (UnityEngine.CanvasGroup[])]");
			int num = ShortcutExtensions.DOKill((Component)0);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r14_v4+v72 @ rax_v6 (UnityEngine.CanvasGroup[])]");
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade((CanvasGroup)0, alpha, fadeDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r14_v4+v72 @ rax_v6 (UnityEngine.CanvasGroup[])]");
			GameObject gameObject = ((Component)0).gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
			array2 = upgradesPage;
			obj3++;
			obj += 8;
			obj2 = obj3;
			array = upgradesPage;
		}
	}
}
