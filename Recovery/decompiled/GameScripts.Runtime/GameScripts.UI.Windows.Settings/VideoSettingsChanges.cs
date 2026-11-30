using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.GraphicsSettingsService;
using GameScripts.Services.SettingsService;
using GameScripts.Services.UIService;
using GameScripts.UI.Buttons;
using GameScripts.UI.Common;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings;

public class VideoSettingsChanges : MonoBehaviour, IInjectable
{
	private CubequadButton applyButton;

	private readonly Dictionary<SettingId, float> appliedValues;

	private ISettingsService settingsService;

	private IGraphicsSettingsService graphicsSettingsService;

	private IUIService uiService;

	private SettingsPage page;

	private SettingsPopup popup;

	private SettingsPage Page
	{
		get
		{
			if ((bool)page)
			{
				return page;
			}
			return page = GetComponent<SettingsPage>();
		}
	}

	private void Construct(ISettingsService settingsService, IGraphicsSettingsService graphicsSettingsService, IUIService uiService)
	{
		this.settingsService = settingsService;
		this.graphicsSettingsService = graphicsSettingsService;
		this.uiService = uiService;
	}

	private void Start()
	{
		//IL_0022: Expected Obj, but got I4
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Expected Obj, but got Unknown
		//IL_02ea: Expected Obj, but got I4
		//IL_02ef: Expected I, but got Obj
		//IL_013d: Expected Obj, but got I4
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Expected Obj, but got Unknown
		//IL_0384: Expected Obj, but got I4
		//IL_0389: Expected I, but got Obj
		//IL_0242: Expected Obj, but got I4
		//IL_0247: Expected I, but got Obj
		SettingsPage settingsPage = Page;
		Action b = BeginChanges;
		bool flag = (object)settingsPage == null;
		object obj = this;
		object obj2 = 0;
		nint num = 0;
		if (flag)
		{
			goto IL_0283;
		}
		Delegate obj3 = settingsPage.OnShown;
		while (true)
		{
			Delegate obj4 = Delegate.Combine(obj3, b);
			bool flag2 = (object)obj4 == null;
			Delegate obj5 = null;
			if (!flag2)
			{
				bool flag3 = (object)obj4.GetType() != typeof(Action);
				obj5 = null;
				if (!flag3)
				{
					obj5 = obj4;
				}
				bool flag4 = (object)obj5 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag4)
				{
					break;
				}
			}
			bool flag5 = (object)obj3 == settingsPage.OnShown;
			Delegate obj6;
			if ((object)obj3 == settingsPage.OnShown)
			{
				settingsPage.OnShown = (Action)obj5;
				obj6 = obj3;
			}
			else
			{
				obj6 = settingsPage.OnShown;
			}
			object obj7 = settingsPage + 80;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj3 = obj6;
				continue;
			}
			goto IL_00f1;
		}
		goto IL_03ee;
		IL_00f1:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		SettingsPage settingsPage2 = Page;
		Action b2 = EndChanges;
		bool flag6 = (object)settingsPage2 == null;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag6)
		{
			goto IL_0283;
		}
		Delegate obj8 = settingsPage2.OnHidden;
		NullReferenceException ex;
		while (true)
		{
			Delegate obj9 = Delegate.Combine(obj8, b2);
			bool flag7 = (object)obj9 == null;
			Delegate obj10 = null;
			if (!flag7)
			{
				bool flag8 = (object)obj9.GetType() != typeof(Action);
				obj10 = null;
				if (!flag8)
				{
					obj10 = obj9;
				}
				bool flag9 = (object)obj10 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				ex = (NullReferenceException)(object)obj9;
				if (flag9)
				{
					break;
				}
			}
			bool flag10 = (object)obj8 == settingsPage2.OnHidden;
			Delegate obj11;
			if ((object)obj8 == settingsPage2.OnHidden)
			{
				settingsPage2.OnHidden = (Action)obj10;
				obj11 = obj8;
			}
			else
			{
				obj11 = settingsPage2.OnHidden;
			}
			object obj12 = settingsPage2 + 88;
			if (!flag10)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj8 = obj11;
				continue;
			}
			goto IL_020c;
		}
		goto IL_03f9;
		IL_020c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		SettingsPage settingsPage3 = Page;
		bool flag11 = (object)settingsPage3 == null;
		obj = null;
		obj2 = 0;
		num = unchecked((nint)null);
		if (!flag11)
		{
			if (((UIPanel)settingsPage3).IsVisible__BackingField)
			{
				BeginChanges();
			}
			return;
		}
		goto IL_0283;
		IL_0283:
		ex = new NullReferenceException();
		goto IL_03f9;
		IL_03ee:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		return;
		IL_03f9:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_03ee;
	}

	private void OnDestroy()
	{
		//IL_0022: Expected Obj, but got I4
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected Obj, but got Unknown
		//IL_0289: Expected Obj, but got I4
		//IL_028e: Expected I, but got Obj
		//IL_013d: Expected Obj, but got I4
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Expected Obj, but got Unknown
		//IL_0323: Expected Obj, but got I4
		//IL_0328: Expected I, but got Obj
		SettingsPage settingsPage = Page;
		Action value = BeginChanges;
		bool flag = (object)settingsPage == null;
		object obj = this;
		object obj2 = 0;
		nint num = 0;
		if (flag)
		{
			goto IL_0222;
		}
		Delegate obj3 = settingsPage.OnShown;
		while (true)
		{
			Delegate obj4 = Delegate.Remove(obj3, value);
			bool flag2 = (object)obj4 == null;
			Delegate obj5 = null;
			if (!flag2)
			{
				bool flag3 = (object)obj4.GetType() != typeof(Action);
				obj5 = null;
				if (!flag3)
				{
					obj5 = obj4;
				}
				bool flag4 = (object)obj5 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag4)
				{
					break;
				}
			}
			bool flag5 = (object)obj3 == settingsPage.OnShown;
			Delegate obj6;
			if ((object)obj3 == settingsPage.OnShown)
			{
				settingsPage.OnShown = (Action)obj5;
				obj6 = obj3;
			}
			else
			{
				obj6 = settingsPage.OnShown;
			}
			object obj7 = settingsPage + 80;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj3 = obj6;
				continue;
			}
			goto IL_00f1;
		}
		goto IL_038d;
		IL_00f1:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		SettingsPage settingsPage2 = Page;
		Action value2 = EndChanges;
		bool flag6 = (object)settingsPage2 == null;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag6)
		{
			goto IL_0222;
		}
		Delegate obj8 = settingsPage2.OnHidden;
		NullReferenceException ex;
		while (true)
		{
			Delegate obj9 = Delegate.Remove(obj8, value2);
			bool flag7 = (object)obj9 == null;
			Delegate obj10 = null;
			if (!flag7)
			{
				bool flag8 = (object)obj9.GetType() != typeof(Action);
				obj10 = null;
				if (!flag8)
				{
					obj10 = obj9;
				}
				bool flag9 = (object)obj10 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				ex = (NullReferenceException)(object)obj9;
				if (flag9)
				{
					break;
				}
			}
			bool flag10 = (object)obj8 == settingsPage2.OnHidden;
			Delegate obj11;
			if ((object)obj8 == settingsPage2.OnHidden)
			{
				settingsPage2.OnHidden = (Action)obj10;
				obj11 = obj8;
			}
			else
			{
				obj11 = settingsPage2.OnHidden;
			}
			object obj12 = settingsPage2 + 88;
			if (!flag10)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj8 = obj11;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
			StopFollowingChanges();
			return;
		}
		goto IL_0398;
		IL_0222:
		ex = new NullReferenceException();
		goto IL_0398;
		IL_0398:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_038d;
		IL_038d:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
	}

	public void ApplyChanges()
	{
		//IL_0056: Expected I, but got Obj
		//IL_0044: Expected I, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		RememberAppliedValues();
		bool flag = HasUnappliedChanges();
		CubequadButton cubequadButton = applyButton;
		if (!flag)
		{
			nint num = (nint)cubequadButton;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v114 @ rdx_v7 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480] (should have been resolved before IL gen)");
		}
		nint num2 = (nint)cubequadButton;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v115 @ rdx_v5 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+470] (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public unsafe void DiscardChanges()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0040: Expected VT, but got Ref
		//IL_0056: Expected I, but got Obj
		//IL_01c1: Expected I, but got Obj
		//IL_01d1: Expected Obj, but got I
		//IL_01e1: Expected Obj, but got I
		//IL_00e9: Expected Obj, but got I4
		//IL_0175: Expected I, but got Obj
		//IL_0185: Expected Obj, but got I
		//IL_0195: Expected Obj, but got I
		//IL_008e: Expected Obj, but got I
		//IL_0097: Expected Obj, but got I4
		//IL_0111: Expected Obj, but got I
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		bool flag = appliedValues == null;
		VideoSettingsChanges videoSettingsChanges = this;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1815BAA10");
			object obj = 0;
			Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>.Enumerator enumerator = default;
			object obj10 = default;
			for (; enumerator.MoveNext(); Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v370 @ r9_v5] (should have been resolved before IL gen)"))
			{
				ISettingsService settingsService = this.settingsService;
				bool flag2 = this.settingsService == null;
				Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>.Enumerator enumerator2 = (Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>.Enumerator)(&enumerator);
				object obj9;
				if (!flag2)
				{
					nint num = (nint)settingsService;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r10_v4 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
					if ((nint)0 < (nint)0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r10_v4 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+90]");
						obj = 0;
						object obj2 = 0;
						while (true)
						{
							object obj3 = obj2 + obj2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ r8_v4+v245 @ rax_v24*8]");
							if (0 == (nint)typeof(ISettingsService))
							{
								break;
							}
							obj2++;
							object obj4 = obj2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r10_v4 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
							if ((nint)obj4 < 0)
							{
								continue;
							}
							goto IL_00ce;
						}
						object obj5 = obj2 + obj2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ r8_v4+8+v362 @ rcx_v17*8]");
						object obj6 = (nint)0 + (nint)13;
						object obj7 = obj6 + 19;
						object obj8 = obj7 << 4;
						obj9 = obj8 + num;
						continue;
					}
					goto IL_00ce;
				}
				throw new NullReferenceException();
				IL_00ce:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				obj9 = obj10;
				obj = 13;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			bool flag3 = HasUnappliedChanges();
			videoSettingsChanges = (VideoSettingsChanges)(object)applyButton;
			if (!flag3)
			{
				if ((object)applyButton == null)
				{
					goto IL_01e6;
				}
				nint num2 = (nint)videoSettingsChanges;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v375 @ rdx_v11 (Il2CppClass<GameScripts.UI.Windows.Settings.VideoSettingsChanges>)+480]");
				object obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v375 @ rdx_v11 (Il2CppClass<GameScripts.UI.Windows.Settings.VideoSettingsChanges>)+488]");
				object obj12 = 0;
			}
			else
			{
				if ((object)applyButton == null)
				{
					goto IL_01e6;
				}
				nint num3 = (nint)videoSettingsChanges;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v378 @ rdx_v9 (Il2CppClass<GameScripts.UI.Windows.Settings.VideoSettingsChanges>)+470]");
				object obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v378 @ rdx_v9 (Il2CppClass<GameScripts.UI.Windows.Settings.VideoSettingsChanges>)+478]");
				object obj12 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v381 @ rax_v13 (should have been resolved before IL gen)");
			return;
		}
		goto IL_01e6;
		IL_01e6:
		throw new NullReferenceException();
	}

	private void BeginChanges()
	{
		//IL_0051: Expected I, but got Obj
		//IL_00e3: Expected Obj, but got I
		//IL_0089: Expected Obj, but got I
		//IL_0092: Expected Obj, but got I4
		//IL_01dd: Expected Obj, but got I
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected Obj, but got Unknown
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected Obj, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_0213: Expected I, but got Obj
		//IL_0223: Expected Obj, but got I
		//IL_0233: Expected Obj, but got I
		//IL_0189: Expected I, but got Obj
		//IL_0199: Expected Obj, but got I
		//IL_01a9: Expected Obj, but got I
		object obj2 = default;
		SettingsPopup settingsPopup = default;
		while (true)
		{
			RememberAppliedValues();
			Action<SettingId> action = FollowChange;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			Action<SettingId> action2 = FollowChange;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			IUIService iUIService = uiService;
			nint num = 0;
			nint num2 = (nint)iUIService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00c9;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
			object obj = 0;
			obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v291 @ r8_v6+v236 @ rax_v28*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_00c9;
			}
			goto IL_01b3;
			IL_00e8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v307 @ rax_v12+8] (should have been resolved before IL gen)");
			popup = settingsPopup;
			Action value = DiscardChanges;
			popup.OnClosed -= value;
			Action value2 = DiscardChanges;
			popup.OnClosed += value2;
			bool flag = HasUnappliedChanges();
			CubequadButton cubequadButton = applyButton;
			if (!flag)
			{
				nint num3 = (nint)cubequadButton;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v342 @ rdx_v19 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v342 @ rdx_v19 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+488]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v201 @ rax_v23 (should have been resolved before IL gen)");
				goto IL_01b3;
			}
			nint num4 = (nint)cubequadButton;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v343 @ rdx_v17 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+470]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v343 @ rdx_v17 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+478]");
			object obj8 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v202 @ rax_v22 (should have been resolved before IL gen)");
			continue;
			IL_01b3:
			object obj9 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v291 @ r8_v6+8+v290 @ rdx_v23*8]");
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ rsi_v4 (Il2CppMethodInfo)+50]");
			object obj10 = num5 + 0;
			object obj11 = obj10 + 19;
			object obj12 = obj11 << 4;
			object obj13 = obj12 + num2;
			goto IL_00e8;
			IL_00c9:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ rsi_v4 (Il2CppMethodInfo)+50]");
			obj = 0;
			goto IL_00e8;
		}
	}

	private void EndChanges()
	{
		DiscardChanges();
		StopFollowingChanges();
	}

	private void StopFollowingChanges()
	{
		if (settingsService != null)
		{
			Action<SettingId> action = FollowChange;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
		if ((bool)popup)
		{
			Action value = DiscardChanges;
			popup.OnClosed -= value;
		}
	}

	private void FollowChange(SettingId id)
	{
		//IL_005c: Expected I, but got Obj
		//IL_006c: Expected Obj, but got I
		//IL_007c: Expected Obj, but got I
		//IL_002a: Expected I, but got Obj
		//IL_003a: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		bool flag = HasUnappliedChanges();
		CubequadButton cubequadButton = applyButton;
		if (!flag)
		{
			nint num = (nint)cubequadButton;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rdx_v4 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rdx_v4 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+488]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v39 @ rax_v4 (should have been resolved before IL gen)");
		}
		nint num2 = (nint)cubequadButton;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rdx_v2 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+470]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rdx_v2 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+478]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v60 @ rax_v3 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private unsafe void RememberAppliedValues()
	{
		//IL_0039: Expected VT, but got I
		//IL_0069: Expected Obj, but got Ref
		//IL_0071: Expected Obj, but got Ref
		//IL_00cf: Expected I, but got Obj
		//IL_015a: Expected Obj, but got I4
		//IL_03f3: Expected I, but got Obj
		//IL_0107: Expected Obj, but got I
		//IL_0110: Expected Obj, but got I4
		//IL_016f: Expected I, but got Obj
		//IL_019e: Expected I, but got Obj
		//IL_01ac: Expected I, but got Obj
		//IL_02c5: Expected Obj, but got I
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Expected Obj, but got Unknown
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected Obj, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		//IL_01dc: Expected I, but got Obj
		//IL_01fc: Expected I4, but got Obj
		//IL_0219: Expected I, but got Obj
		//IL_0239: Expected I, but got Obj
		//IL_0258: Expected I, but got Obj
		//IL_028d: Expected I4, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1816A5440");
		SettingRow[] componentsInChildren = GetComponentsInChildren<SettingRow>(includeInactive: true);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183674060]");
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		Array values = Enum.GetValues(typeFromHandle);
		IEnumerator enumerator = values.GetEnumerator();
		Array array = default;
		object obj = (object)(&array);
		object obj3 = default;
		object obj2 = (object)(&obj3);
		Array array2 = values;
		object obj4 = default;
		object obj14 = default;
		object obj15 = default;
		float value = default;
		NullReferenceException ex = default;
		while (array != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj5;
			object obj13;
			if (obj4 != null)
			{
				bool flag = array == null;
				array2 = null;
				if (!flag)
				{
					nint num = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v5 (Il2CppClass<System.Array>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_0147;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v5 (Il2CppClass<System.Array>)+90]");
					obj5 = 0;
					object obj6 = 0;
					while (true)
					{
						object obj7 = obj6 + obj6;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v472 @ r8_v9+v400 @ rax_v39*8]");
						if (0 == (nint)typeof(IEnumerator))
						{
							break;
						}
						obj6++;
						object obj8 = obj6;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v5 (Il2CppClass<System.Array>)+126]");
						if ((nint)obj8 < 0)
						{
							continue;
						}
						goto IL_0147;
					}
					object obj9 = obj6 + obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v472 @ r8_v9+8+v465 @ rcx_v32*8]");
					object obj10 = (nint)0 + (nint)1;
					object obj11 = obj10 + 19;
					object obj12 = obj11 << 4;
					obj13 = obj12 + num;
					goto IL_03db;
				}
				throw new NullReferenceException();
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
			obj2 = obj14;
			if (obj14 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_0147:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			obj5 = 1;
			obj13 = obj15;
			goto IL_03db;
			IL_03db:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v473 @ rdx_v15] (should have been resolved before IL gen)");
			nint num2 = (nint)typeof(SettingId);
			bool flag2 = ex == null;
			array2 = array;
			if (!flag2)
			{
				nint num3 = (nint)ex;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ rdx_v18 (Il2CppClass<System.NullReferenceException>)+40]");
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r8_v10 (Il2CppClass<GameScripts.Services.SettingsService.SettingId>)+40]");
				bool flag3 = num4 != 0;
				nint num5 = (nint)typeof(IEnumerator);
				nint num6 = (nint)typeof(SettingId);
				if (!flag3)
				{
					bool flag4 = ((Exception)ex)._className == null;
					nint num7 = (nint)typeof(IEnumerator);
					if (flag4)
					{
						continue;
					}
					bool flag5 = IsFollowedByAny(componentsInChildren, (SettingId)((Exception)ex)._className);
					bool flag6 = !flag5;
					num7 = (nint)typeof(IEnumerator);
					array2 = componentsInChildren;
					if (flag6)
					{
						continue;
					}
					num6 = (nint)settingsService;
					bool flag7 = settingsService == null;
					num5 = (nint)typeof(IEnumerator);
					if (!flag7)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
						((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>)(object)appliedValues).set_Item((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)((Exception)ex)._className, value);
						num7 = 0;
						array2 = (Array)(object)appliedValues;
						continue;
					}
					ex = new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
			}
			throw new NullReferenceException();
		}
		throw new NullReferenceException();
	}

	private static bool IsFollowedByAny(SettingRow[] rows, SettingId id)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_00d8: Expected I4, but got Obj
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		object obj = rows + 32;
		object obj2 = 0;
		object obj3 = 0;
		object obj6 = default;
		while (true)
		{
			if ((nint)obj2 < rows.Length)
			{
				if ((nint)obj3 >= rows.Length)
				{
					break;
				}
				object obj4 = obj;
				object obj5 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v155 @ r8_v5+1E0] (should have been resolved before IL gen)");
				if (obj6 == null)
				{
					obj3++;
					obj += 8;
					obj2 = obj3;
					continue;
				}
				return true;
			}
			return false;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
	}

	private unsafe bool HasUnappliedChanges()
	{
		//IL_004c: Expected VT, but got Ref
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_0147: Expected I, but got Obj
		//IL_0157: Expected Obj, but got I
		//IL_0167: Expected VT, but got I
		//IL_0187: Invalid comparison between F4 and I
		//IL_0195: Expected VT, but got F4
		//IL_01e0: Invalid comparison between VT and Obj
		//IL_00e9: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1815BAA10");
		Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>.Enumerator enumerator2 = default;
		Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>.Enumerator enumerator = enumerator2;
		Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>.Enumerator enumerator4 = default;
		Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>.Enumerator enumerator3 = enumerator4;
		ISettingsService settingsService = null;
		Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>.Enumerator enumerator5 = default;
		object obj2 = default;
		while (true)
		{
			if (enumerator5.MoveNext())
			{
				settingsService = this.settingsService;
				bool flag = this.settingsService == null;
				Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>.Enumerator enumerator6 = (Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>.Enumerator)(&enumerator5);
				if (flag)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
				object obj = obj2 - enumerator3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj3 = obj & 0;
				Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>.Enumerator enumerator7 = enumerator3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj4 = enumerator7 & 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj5 = obj2 & 0;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
				{
					obj4 = obj5;
				}
				nint num = (nint)typeof(Mathf);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v14 (Il2CppClass<UnityEngine.Mathf>)+98]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v126 @ rcx_v9+4]");
				enumerator = (Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>.Enumerator)0;
				float num2 = (float)obj4 * 1E-06f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v126 @ rcx_v9+4]");
				bool flag2 = num2 > 0f;
				enumerator3 = (Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>.Enumerator)num2;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v126 @ rcx_v9+4]");
					enumerator3 = (Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>.Enumerator)0;
				}
				if (enumerator3 <= obj3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					return true;
				}
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			return false;
		}
		throw new NullReferenceException();
	}

	private void ShowApplyButtonState()
	{
		//IL_005c: Expected I, but got Obj
		//IL_006c: Expected Obj, but got I
		//IL_007c: Expected Obj, but got I
		//IL_002a: Expected I, but got Obj
		//IL_003a: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		bool flag = HasUnappliedChanges();
		CubequadButton cubequadButton = applyButton;
		if (!flag)
		{
			nint num = (nint)cubequadButton;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rdx_v4 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rdx_v4 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+488]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v39 @ rax_v4 (should have been resolved before IL gen)");
		}
		nint num2 = (nint)cubequadButton;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rdx_v2 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+470]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rdx_v2 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+478]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v60 @ rax_v3 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public VideoSettingsChanges()
	{
		Dictionary<SettingId, float> dictionary = new Dictionary<SettingId, float>();
		appliedValues = dictionary;
		base._002Ector();
	}
}
