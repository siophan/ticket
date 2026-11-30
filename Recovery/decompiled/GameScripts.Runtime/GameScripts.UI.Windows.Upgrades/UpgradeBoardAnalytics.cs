using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using UnityEngine;

namespace GameScripts.UI.Windows.Upgrades;

public class UpgradeBoardAnalytics : MonoBehaviour, IInjectable
{
	private IAnalyticsService analyticsService;

	private UpgradeBoard board;

	private void Construct(IAnalyticsService analyticsService)
	{
		this.analyticsService = analyticsService;
	}

	private unsafe void Awake()
	{
		UpgradeBoard component = GetComponent<UpgradeBoard>();
		board = component;
		Action action = ReportOpened;
		action._002Ector(this, (nint)__ldftn(UpgradeBoardAnalytics.ReportOpened));
		board.OnOpened += action;
	}

	private void OnDestroy()
	{
		Action value = ReportOpened;
		board.OnOpened -= value;
	}

	private void ReportOpened()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}
}
