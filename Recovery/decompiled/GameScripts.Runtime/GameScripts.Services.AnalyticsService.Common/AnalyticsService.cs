using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.AnalyticsService.CubequadAnalytics;
using GameScripts.Services.AnalyticsService.CubequadAnalytics.Client;
using GameScripts.Services.SettingsService;
using GameScripts.TicketTiers;
using GameScripts.UI.Buttons;
using GameScripts.Upgrades;

namespace GameScripts.Services.AnalyticsService.Common;

public class AnalyticsService : IAnalyticsService, IAnalyticsManager, IService, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public AnalyticsService _003C_003E4__this;

		public Action onInitialized;

		internal void _003CInitialize_003Eg__AddAnalyticsManager_007C0(IAnalyticsManager analyticsManager)
		{
			ServicesInjector.Inject(analyticsManager, InjectionMethod.ClassHierarchy);
			AnalyticsService analyticsService = _003C_003E4__this;
			List<System.__Canon> analyticsManagers = (List<System.__Canon>)(object)analyticsService.analyticsManagers;
			int version = analyticsManagers._version + 1;
			analyticsManagers._version = version;
			System.__Canon[] items = analyticsManagers._items;
			if (analyticsManagers._size >= items.Length)
			{
				analyticsManagers.AddWithResize((System.__Canon)analyticsManager);
				return;
			}
			int size = analyticsManagers._size + 1;
			analyticsManagers._size = size;
			int num = default;
			items[num] = (System.__Canon)analyticsManager;
		}

		internal void _003CInitialize_003Eg__InitializeAll_007C1()
		{
			//IL_0223: Expected Obj, but got I4
			//IL_022c: Expected Obj, but got I4
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Expected Obj, but got Unknown
			//IL_012c: Expected Obj, but got I
			//IL_0135: Expected Obj, but got I4
			//IL_01d2: Expected Obj, but got I
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Expected Obj, but got Unknown
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Expected Obj, but got Unknown
			AnalyticsService analyticsService = _003C_003E4__this;
			List<IAnalyticsManager> analyticsManagers = analyticsService.analyticsManagers;
			if (analyticsManagers._size == 0)
			{
				analyticsService.IsReady__BackingField = true;
				Action action = onInitialized;
				if (onInitialized != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v188.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
				}
			}
			AnalyticsService analyticsService2 = _003C_003E4__this;
			object obj = 0;
			object obj2 = 0;
			object obj4 = default;
			while (true)
			{
				List<IAnalyticsManager> analyticsManagers2 = analyticsService2.analyticsManagers;
				if ((nint)obj2 >= analyticsManagers2._size)
				{
					break;
				}
				AnalyticsService analyticsService3 = _003C_003E4__this;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Action action2 = () =>
				{
					//IL_0103: Expected Obj, but got I4
					//IL_010c: Expected Obj, but got I4
					//IL_0093: Unknown result type (might be due to invalid IL or missing references)
					//IL_0098: Expected Obj, but got Unknown
					AnalyticsService analyticsService4 = _003C_003E4__this;
					object obj14 = 0;
					object obj15 = 0;
					object obj16 = default;
					while (true)
					{
						List<IAnalyticsManager> analyticsManagers3 = analyticsService4.analyticsManagers;
						AnalyticsService analyticsService5 = _003C_003E4__this;
						if ((nint)obj15 >= analyticsManagers3._size)
						{
							analyticsService5.IsReady__BackingField = true;
							Action action3 = onInitialized;
							if (onInitialized != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v180.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
							}
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						if (obj16 == null)
						{
							break;
						}
						analyticsService4 = _003C_003E4__this;
						obj14++;
						obj15 = obj14;
					}
				};
				object obj3 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v3+126]");
				if ((nint)0 < (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v3+90]");
					object obj5 = 0;
					object obj6 = 0;
					while (true)
					{
						object obj7 = obj6 + obj6;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v282 @ r8_v9+v285 @ rax_v20*8]");
						if (0 == (nint)typeof(IAnalyticsManager))
						{
							break;
						}
						obj6++;
						object obj8 = obj6;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v3+126]");
						if ((nint)obj8 < 0)
						{
							continue;
						}
						goto IL_016c;
					}
					object obj9 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v282 @ r8_v9+8+v343 @ rcx_v18*8]");
					object obj10 = (nint)0 + (nint)1;
					object obj11 = obj10 + 19;
					object obj12 = obj11 << 4;
					object obj13 = obj12 + obj3;
					goto IL_017b;
				}
				goto IL_016c;
				IL_016c:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_017b;
				IL_017b:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v340 @ rax_v13] (should have been resolved before IL gen)");
				analyticsService2 = _003C_003E4__this;
				obj++;
				obj2 = obj;
			}
		}

		internal void _003CInitialize_003Eg__Initialized_007C2()
		{
			//IL_0103: Expected Obj, but got I4
			//IL_010c: Expected Obj, but got I4
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected Obj, but got Unknown
			AnalyticsService analyticsService = _003C_003E4__this;
			object obj = 0;
			object obj2 = 0;
			object obj3 = default;
			while (true)
			{
				List<IAnalyticsManager> analyticsManagers = analyticsService.analyticsManagers;
				AnalyticsService analyticsService2 = _003C_003E4__this;
				if ((nint)obj2 < analyticsManagers._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					if (obj3 != null)
					{
						analyticsService = _003C_003E4__this;
						obj++;
						obj2 = obj;
						continue;
					}
					break;
				}
				analyticsService2.IsReady__BackingField = true;
				Action action = onInitialized;
				if (onInitialized != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v180.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
				}
				break;
			}
		}
	}

	private readonly List<IAnalyticsManager> analyticsManagers;

	private ISettingsService settingsService;

	private CubequadAnalyticsManager cubequadManager;

	private bool IsReady__BackingField;

	public bool IsReady
	{
		get
		{
			return IsReady__BackingField;
		}
		private set
		{
			IsReady__BackingField = value;
		}
	}

	public string PlayerId
	{
		get
		{
			//IL_00ea: Expected I, but got Obj
			//IL_00fa: Expected Obj, but got I
			//IL_00c7: Expected I, but got Obj
			//IL_00d7: Expected Obj, but got I
			string result;
			if (cubequadManager != null)
			{
				CubequadAnalyticsManager cubequadAnalyticsManager = cubequadManager;
				CubequadAnalyticsClient client = cubequadAnalyticsManager.client;
				if (cubequadAnalyticsManager.client != null)
				{
					CubequadPlayerRecord playerRecord = client.playerRecord;
					if (client.playerRecord != null)
					{
						result = playerRecord.PlayerId;
						if (playerRecord.PlayerId != null)
						{
							goto IL_0115;
						}
					}
					nint num = (nint)typeof(string);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rax_v10 (Il2CppClass<System.String>)+98]");
					return (string)0;
				}
				return (string)(object)new NullReferenceException();
			}
			nint num2 = (nint)typeof(string);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v23 @ rax_v2 (Il2CppClass<System.String>)+98]");
			object obj = 0;
			result = (string)obj;
			goto IL_0115;
			IL_0115:
			return result;
		}
	}

	public float RunPlaytimeSeconds
	{
		get
		{
			//IL_007a: Expected F4, but got I4
			if (cubequadManager != null)
			{
				CubequadAnalyticsManager cubequadAnalyticsManager = cubequadManager;
				CubequadAnalyticsClient client = cubequadAnalyticsManager.client;
				CubequadPlayerRecord playerRecord = client.playerRecord;
				if (client.playerRecord != null)
				{
					return playerRecord.RunPlaytimeSeconds;
				}
			}
			return 0f;
		}
	}

	private void Construct(ISettingsService settingsService)
	{
		this.settingsService = settingsService;
	}

	public void Initialize(Action onInitialized = null)
	{
		_003C_003Ec__DisplayClass12_0 obj = new _003C_003Ec__DisplayClass12_0();
		obj._003C_003E4__this = this;
		obj.onInitialized = onInitialized;
		CubequadAnalyticsManager cubequadAnalyticsManager = new CubequadAnalyticsManager();
		cubequadManager = cubequadAnalyticsManager;
		ServicesInjector.Inject(cubequadManager, InjectionMethod.ClassHierarchy);
		AnalyticsService analyticsService = obj._003C_003E4__this;
		List<System.__Canon> list = (List<System.__Canon>)(object)analyticsService.analyticsManagers;
		int version = list._version + 1;
		list._version = version;
		System.__Canon[] items = list._items;
		int size = list._size;
		if (list._size >= items.Length)
		{
			list.AddWithResize((System.__Canon)(object)cubequadManager);
		}
		else
		{
			int size2 = list._size + 1;
			list._size = size2;
			items[size] = (System.__Canon)(object)cubequadManager;
		}
		Action<SettingId> action = ApplySharingSetting;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<SettingId> action2 = ApplySharingSetting;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		ApplySharingSetting(SettingId.ShareGameplayData);
		obj._003CInitialize_003Eg__InitializeAll_007C1();
	}

	private void FollowSharingSetting()
	{
		Action<SettingId> action = ApplySharingSetting;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<SettingId> action2 = ApplySharingSetting;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		ApplySharingSetting(SettingId.ShareGameplayData);
	}

	private void ApplySharingSetting(SettingId id)
	{
		//IL_001c: Expected I, but got Obj
		//IL_0054: Expected Obj, but got I
		//IL_005d: Expected Obj, but got I4
		//IL_049c: Expected Obj, but got I4
		//IL_04a5: Expected Obj, but got I4
		//IL_0208: Expected Obj, but got I
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected Obj, but got Unknown
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected Obj, but got Unknown
		//IL_0444: Expected Obj, but got I4
		//IL_044d: Expected Obj, but got I4
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Expected Obj, but got Unknown
		//IL_02ff: Expected Obj, but got I
		//IL_0308: Expected Obj, but got I4
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected Obj, but got Unknown
		//IL_0145: Expected Obj, but got I
		//IL_014e: Expected Obj, but got I4
		//IL_03a5: Expected Obj, but got I
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Expected Obj, but got Unknown
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Expected Obj, but got Unknown
		//IL_0259: Expected Obj, but got I
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Expected Obj, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected Obj, but got Unknown
		if (id != SettingId.ShareGameplayData)
		{
			return;
		}
		ISettingsService settingsService = this.settingsService;
		nint num = (nint)settingsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ r10_v3 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0094;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ r10_v3 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v296 @ r8_v22+v299 @ rax_v50*8]");
			if (0 == (nint)typeof(ISettingsService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ r10_v3 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0094;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v296 @ r8_v22+8+v357 @ rcx_v42*8]");
		object obj6 = (nint)0 + (nint)7;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00a3;
		IL_00a3:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v354 @ rax_v5] (should have been resolved before IL gen)");
		object obj10 = default;
		if (obj10 == null)
		{
			List<IAnalyticsManager> list = analyticsManagers;
			object obj11 = 0;
			object obj12 = 0;
			object obj14 = default;
			while ((nint)obj12 < list._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				object obj13 = obj14;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ r10_v8+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0185;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ r10_v8+90]");
				object obj15 = 0;
				object obj16 = 0;
				while (true)
				{
					object obj17 = obj16 + obj16;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v488 @ r8_v19+v491 @ rax_v38*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj16++;
					object obj18 = obj16;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ r10_v8+126]");
					if ((nint)obj18 < 0)
					{
						continue;
					}
					goto IL_0185;
				}
				object obj19 = obj16 + obj16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v488 @ r8_v19+8+v581 @ rcx_v35*8]");
				object obj20 = (nint)0 + (nint)3;
				object obj21 = obj20 + 19;
				object obj22 = obj21 << 4;
				object obj23 = obj22 + obj13;
				goto IL_0194;
				IL_0185:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_0194;
				IL_0194:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v578 @ rax_v31] (should have been resolved before IL gen)");
				list = analyticsManagers;
				obj11++;
				bool flag = analyticsManagers != null;
				obj12 = obj11;
				if (!flag)
				{
					throw new NullReferenceException();
				}
			}
			return;
		}
		List<IAnalyticsManager> list2 = analyticsManagers;
		object obj24 = 0;
		object obj27 = default;
		for (object obj25 = 0; (nint)obj25 < list2._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v621 @ rax_v12] (should have been resolved before IL gen)"), list2 = analyticsManagers, obj24++, obj25 = obj24)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj26 = obj27;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ r10_v6+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ r10_v6+90]");
				object obj28 = 0;
				object obj29 = 0;
				while (true)
				{
					object obj30 = obj29 + obj29;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ r8_v12+v523 @ rax_v19*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj29++;
					object obj31 = obj29;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ r10_v6+126]");
					if ((nint)obj31 < 0)
					{
						continue;
					}
					goto IL_033f;
				}
				object obj32 = obj29 + obj29;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ r8_v12+8+v624 @ rcx_v20*8]");
				object obj33 = (nint)0 + (nint)2;
				object obj34 = obj33 + 19;
				object obj35 = obj34 << 4;
				object obj36 = obj35 + obj26;
				continue;
			}
			goto IL_033f;
			IL_033f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
		return;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00a3;
	}

	public void EnableSending()
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v237 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+v184 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+8+v240 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)2;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void DisableSending()
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v237 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+v184 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+8+v240 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)3;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendMainMenuShown(bool hasGameInProgress)
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v243 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r8_v10+v190 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r8_v10+8+v246 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)4;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendNewGameStarted()
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v237 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+v184 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+8+v240 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)5;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendGameContinued()
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v237 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+v184 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+8+v240 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)6;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendLevelEntered()
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v237 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+v184 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+8+v240 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)7;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendLevelExited()
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v237 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+v184 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+8+v240 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)8;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendTicketTaken()
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v237 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+v184 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+8+v240 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)9;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendScratchStarted()
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v237 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+v184 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+8+v240 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)10;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendTicketRevealed(TicketTierId tier)
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v243 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r8_v10+v190 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r8_v10+8+v246 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)11;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendTicketsSent(int count)
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v243 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r8_v10+v190 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r8_v10+8+v246 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)12;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendTicketPaid(TicketTierId tier, int multiplier, ulong bills)
	{
		//IL_013c: Expected Obj, but got I4
		//IL_0145: Expected Obj, but got I4
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		//IL_0054: Expected Obj, but got I
		//IL_005d: Expected Obj, but got I4
		//IL_00fa: Expected Obj, but got I
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v259 @ rax_v6] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ r10_v2+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ r10_v2+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ r8_v7+v206 @ rcx_v10*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ r10_v2+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_0094;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ r8_v7+8+v262 @ rcx_v12*8]");
				object obj10 = (nint)0 + (nint)13;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_0094;
			IL_0094:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendPaidTicketCount(int paidTicketCount)
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v243 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r8_v10+v190 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r8_v10+8+v246 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)14;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendBoardOpened()
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v237 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+v184 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+8+v240 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)15;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendUpgradeBought(UpgradeRank rank)
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v243 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r8_v8+v190 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r8_v8+8+v246 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)16;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendQuitChosen()
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v237 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+v184 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ r8_v8+8+v240 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)17;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendWishlistOpened(WishlistSource source)
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v243 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r8_v10+v190 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r8_v10+8+v246 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)18;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendCheatUsed(string cheat)
	{
		//IL_0160: Expected Obj, but got I4
		//IL_0169: Expected Obj, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0078: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v243 @ rax_v8] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r8_v10+v190 @ rcx_v11*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b8;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r8_v10+8+v246 @ rcx_v13*8]");
				object obj10 = (nint)0 + (nint)19;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b8;
			IL_00b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public void SendEvent(string eventName, Dictionary<string, object> properties)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		//IL_0075: Expected Obj, but got I
		//IL_007e: Expected Obj, but got I4
		//IL_011b: Expected Obj, but got I
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		if (!IsReady__BackingField)
		{
			return;
		}
		List<IAnalyticsManager> list = analyticsManagers;
		object obj = 0;
		object obj4 = default;
		for (object obj2 = 0; (nint)obj2 < list._size; Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v288 @ rax_v7] (should have been resolved before IL gen)"), list = analyticsManagers, obj++, obj2 = obj)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj3 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ r10_v3+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ r10_v3+90]");
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r8_v8+v235 @ rcx_v13*8]");
					if (0 == (nint)typeof(IAnalyticsManager))
					{
						break;
					}
					obj6++;
					object obj8 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ r10_v3+126]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_00b5;
				}
				object obj9 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r8_v8+8+v291 @ rcx_v15*8]");
				object obj10 = (nint)0 + (nint)20;
				object obj11 = obj10 + 19;
				object obj12 = obj11 << 4;
				object obj13 = obj12 + obj3;
				continue;
			}
			goto IL_00b5;
			IL_00b5:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		}
	}

	public AnalyticsService()
	{
		List<IAnalyticsManager> list = new List<IAnalyticsManager>();
		analyticsManagers = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
