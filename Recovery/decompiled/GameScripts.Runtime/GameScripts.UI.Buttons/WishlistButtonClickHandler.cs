using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SteamService;
using UnityEngine;

namespace GameScripts.UI.Buttons;

public class WishlistButtonClickHandler : MonoBehaviour, IInjectable
{
	private BaseButton button;

	private WishlistSource source;

	private ISteamService steamService;

	private IAnalyticsService analyticsService;

	private string storeUrl;

	private void Construct(IConfigsProvider configsProvider, ISteamService steamService, IAnalyticsService analyticsService)
	{
		//IL_0026: Expected Obj, but got I
		this.steamService = steamService;
		this.analyticsService = analyticsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rax_v6+20]");
		storeUrl = (string)0;
		enabled = true;
		GameObject gameObject = base.gameObject;
		bool flag = string.IsNullOrWhiteSpace(storeUrl);
		bool active = (byte)((flag ? 1u : 0u) ^ 1u) != 0;
		gameObject.SetActive(active);
	}

	private void OnEnable()
	{
		Action value = OpenStorePage;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = OpenStorePage;
		button.OnClickUp -= value;
	}

	private void OpenStorePage()
	{
		//IL_0065: Expected I, but got Obj
		//IL_0104: Expected Obj, but got I
		//IL_009d: Expected Obj, but got I
		//IL_00a6: Expected Obj, but got I4
		//IL_0131: Expected Obj, but got I
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			Application.OpenURL(storeUrl);
		}
		IAnalyticsService analyticsService = this.analyticsService;
		WishlistSource wishlistSource = source;
		nint num = (nint)analyticsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ r10_v1 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00dd;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ r10_v1 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+90]");
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ r8_v6+v176 @ rax_v11*8]");
			if (0 == (nint)typeof(IAnalyticsManager))
			{
				break;
			}
			obj3++;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ r10_v1 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+126]");
			if ((nint)obj5 < 0)
			{
				continue;
			}
			goto IL_00dd;
		}
		goto IL_010e;
		IL_010e:
		object obj6 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ r8_v6+8+v233 @ rcx_v12*8]");
		object obj7 = (nint)0 + (nint)18;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num;
		goto IL_00ec;
		IL_00ec:
		object obj11 = obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v130 @ rax_v6+8]");
		object obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v121 @ r9_v2 (should have been resolved before IL gen)");
		goto IL_010e;
		IL_00dd:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00ec;
	}
}
