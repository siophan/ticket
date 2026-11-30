using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SteamService;
using GameScripts.Upgrades;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameScripts.UI.Windows.Upgrades;

public class UpgradeNodeWishlistPress : MonoBehaviour, IInjectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler
{
	private ISteamService steamService;

	private IAnalyticsService analyticsService;

	private IAudioService audioService;

	private string storeUrl;

	private UpgradeNodeView node;

	private UpgradeNodeView Node
	{
		get
		{
			if ((bool)node)
			{
				return node;
			}
			return node = GetComponent<UpgradeNodeView>();
		}
	}

	private void Construct(ISteamService steamService, IAnalyticsService analyticsService, IAudioService audioService, IConfigsProvider configsProvider)
	{
		//IL_0026: Expected Obj, but got I
		this.steamService = steamService;
		this.analyticsService = analyticsService;
		this.audioService = audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rax_v7+20]");
		storeUrl = (string)0;
		enabled = true;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button__BackingField == PointerEventData.InputButton.Left)
		{
			TryOpenStorePage();
		}
	}

	public void OnSubmit(BaseEventData eventData)
	{
		TryOpenStorePage();
	}

	private void TryOpenStorePage()
	{
		UpgradeNodeView upgradeNodeView = ((!node) ? (node = GetComponent<UpgradeNodeView>()) : node);
		if (upgradeNodeView.State__BackingField == UpgradeRankState.FullGame && !string.IsNullOrWhiteSpace(storeUrl))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj == null)
			{
				Application.OpenURL(storeUrl);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015690");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		}
	}
}
