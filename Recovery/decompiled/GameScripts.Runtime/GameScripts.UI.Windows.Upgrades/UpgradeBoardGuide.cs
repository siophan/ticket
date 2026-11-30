using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.VibrationsService;
using GameScripts.UI.Common;
using GameScripts.Upgrades;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Upgrades;

public class UpgradeBoardGuide : MonoBehaviour, IInjectable
{
	private SpotlightView spotlight;

	private InteractionPromptView prompt;

	private LocalizedString holdToBuyFormat;

	private IAudioService audioService;

	private IVibrationsService vibrationsService;

	private IInputService inputService;

	private UpgradesConfig upgradesConfig;

	private UpgradeBoard board;

	private UpgradeBoardPages pages;

	private UpgradeNodeView node;

	private bool IsShown__BackingField;

	public bool IsShown
	{
		get
		{
			return IsShown__BackingField;
		}
		private set
		{
			IsShown__BackingField = value;
		}
	}

	private UpgradeBoard Board
	{
		get
		{
			if ((bool)board)
			{
				return board;
			}
			return board = GetComponent<UpgradeBoard>();
		}
	}

	private UpgradeBoardPages Pages
	{
		get
		{
			if ((bool)pages)
			{
				return pages;
			}
			return pages = GetComponent<UpgradeBoardPages>();
		}
	}

	private void Construct(IAudioService audioService, IVibrationsService vibrationsService, IInputService inputService, IConfigsProvider configsProvider)
	{
		this.audioService = audioService;
		this.vibrationsService = vibrationsService;
		this.inputService = inputService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		UpgradesConfig upgradesConfig = default;
		this.upgradesConfig = upgradesConfig;
	}

	private void OnDestroy()
	{
		Action value = Refuse;
		spotlight.OnPressedOutsideLight -= value;
	}

	private void Update()
	{
		if (IsShown__BackingField)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null)
			{
				KeepFocusOnNode();
			}
		}
	}

	public unsafe void Show(UpgradeRank rank)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_00a9: Expected I, but got Obj
		//IL_00e3: Expected Obj, but got I4
		//IL_025e: Expected I, but got Obj
		//IL_00fd: Expected Obj, but got I
		//IL_0121: Expected I, but got Obj
		//IL_0299: Expected I, but got Obj
		//IL_013f: Invalid comparison between I and VT
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected Obj, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected Obj, but got Unknown
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Expected Obj, but got Unknown
		//IL_02c7: Expected I, but got Obj
		//IL_0166: Expected Obj, but got I
		//IL_018a: Expected I, but got Obj
		//IL_02f6: Expected I, but got Obj
		//IL_01ae: Expected Obj, but got I
		//IL_0214: Expected I, but got Obj
		//IL_0335: Expected I, but got Obj
		//IL_0232: Expected Obj, but got I
		//IL_0362: Expected VT, but got I
		//IL_0372: Expected Obj, but got I
		//IL_037f: Expected VT, but got Ref
		//IL_0384: Expected I, but got Obj
		//IL_04e6: Expected I, but got Obj
		//IL_04ef: Expected Obj, but got I4
		//IL_052e: Expected I, but got Obj
		//IL_0536: Expected Obj, but got VT
		//IL_056e: Expected Obj, but got I
		//IL_0598: Expected I, but got Obj
		//IL_0664: Expected I, but got Obj
		//IL_05e0: Expected I, but got Obj
		//IL_05f0: Expected Obj, but got I
		//IL_060e: Expected I, but got Obj
		//IL_06b3: Expected I, but got Obj
		//IL_0729: Expected I, but got Obj
		//IL_07ac: Expected I, but got Obj
		//IL_089d: Expected I, but got Obj
		//IL_07d1: Expected VT, but got Ref
		UpgradeBoard upgradeBoard;
		if ((bool)board)
		{
			upgradeBoard = board;
			UpgradeBoard upgradeBoard2 = null;
			UnityEngine.Object obj = board;
		}
		else
		{
			UpgradeBoard component = GetComponent<UpgradeBoard>();
			UnityEngine.Object obj = (UnityEngine.Object)(this + 88);
			board = component;
			upgradeBoard = component;
			UpgradeBoard upgradeBoard2 = component;
		}
		if ((object)upgradeBoard != null)
		{
			nint num = (nint)upgradeBoard.nodes;
			bool flag = upgradeBoard.nodes == null;
			UnityEngine.Object obj2 = null;
			UnityEngine.Object obj = null;
			if (!flag)
			{
				obj2 = null;
				UpgradeBoard upgradeBoard2 = (UpgradeBoard)32;
				obj = null;
				object obj8 = default;
				UnityEngine.Object obj10 = default;
				object obj12 = default;
				object obj13 = default;
				object obj14 = default;
				while (true)
				{
					UnityEngine.Object obj3 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rax_v13 (Il2CppMethodInfo)+18]");
					bool flag2 = (nint)obj3 >= 0;
					UnityEngine.Object obj4 = null;
					nint num2;
					if (!flag2)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v506 @ rdx_v3 (GameScripts.UI.Windows.Upgrades.UpgradeBoard)+v114 @ rax_v13 (Il2CppMethodInfo)]");
						object obj5 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v506 @ rdx_v3 (GameScripts.UI.Windows.Upgrades.UpgradeBoard)+v114 @ rax_v13 (Il2CppMethodInfo)]");
						bool flag3 = (nint)0 == 0;
						num2 = (nint)upgradeBoard.nodes;
						if (flag3)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v213 @ rax_v64+20]");
						if ((object)0 != (object)rank)
						{
							goto IL_01ca;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rax_v13 (Il2CppMethodInfo)+v506 @ rdx_v3 (GameScripts.UI.Windows.Upgrades.UpgradeBoard)]");
						object obj6 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rax_v13 (Il2CppMethodInfo)+v506 @ rdx_v3 (GameScripts.UI.Windows.Upgrades.UpgradeBoard)]");
						bool flag4 = (nint)0 == 0;
						num2 = (nint)upgradeBoard.nodes;
						if (flag4)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rax_v66+20]");
						object obj7 = (nint)0 >> 32;
						if (obj7 != obj8)
						{
							goto IL_01ca;
						}
						bool flag5 = upgradeBoard.nodes == null;
						num2 = (nint)upgradeBoard.nodes;
						if (flag5)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rax_v13 (Il2CppMethodInfo)+20+v510 @ rcx_v6 (UnityEngine.Object)*8]");
						obj4 = (UnityEngine.Object)0;
					}
					bool flag6 = node;
					bool flag7 = !flag6;
					num2 = (nint)upgradeBoard.nodes;
					if (!flag7)
					{
						obj = node;
						bool flag8 = node != obj4;
						bool flag9 = !flag8;
						num2 = unchecked((nint)null);
						if (!flag9)
						{
							UpgradeNodeView upgradeNodeView = node;
							bool flag10 = (object)node == null;
							num2 = unchecked((nint)null);
							upgradeBoard2 = (UpgradeBoard)obj4;
							if (flag10)
							{
								break;
							}
							bool flag11 = !upgradeNodeView.isFocusHeld;
							num2 = unchecked((nint)null);
							if (!flag11)
							{
								upgradeNodeView.isFocusHeld = false;
								Selectable selectable = node.Selectable;
								bool flag12 = (object)selectable == null;
								num2 = unchecked((nint)null);
								upgradeBoard2 = null;
								obj = node;
								if (flag12)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rsi_v17 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView)+118]");
								Navigation navigation = (Navigation)0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rsi_v17 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView)+128]");
								UnityEngine.Object obj9 = (UnityEngine.Object)0;
								selectable.navigation = (Navigation)(&obj10);
								num2 = unchecked((nint)null);
							}
						}
					}
					node = (UpgradeNodeView)obj4;
					IsShown__BackingField = true;
					UpgradeBoardPages upgradeBoardPages;
					if ((bool)pages)
					{
						upgradeBoardPages = pages;
						upgradeBoard2 = null;
						obj = pages;
					}
					else
					{
						UpgradeBoardPages component2 = GetComponent<UpgradeBoardPages>();
						obj = (UnityEngine.Object)(this + 96);
						pages = component2;
						upgradeBoardPages = component2;
						upgradeBoard2 = (UpgradeBoard)(object)component2;
					}
					if ((object)upgradeBoardPages == null)
					{
						break;
					}
					upgradeBoardPages.ShowUpgradesPage();
					bool flag13 = (object)node == null;
					upgradeBoard2 = null;
					obj = node;
					if (flag13)
					{
						break;
					}
					RectTransform rectTransform = node.RectTransform;
					bool flag14 = (object)spotlight == null;
					upgradeBoard2 = null;
					obj = node;
					if (flag14)
					{
						break;
					}
					spotlight.Show(rectTransform);
					object[] array = new object[1];
					bool flag15 = (object)upgradesConfig == null;
					num2 = unchecked((nint)null);
					upgradeBoard2 = (UpgradeBoard)1;
					obj = upgradesConfig;
					if (flag15)
					{
						break;
					}
					UpgradeRankConfig rank2 = upgradesConfig.GetRank(rank);
					bool flag16 = rank2 == null;
					num2 = unchecked((nint)null);
					upgradeBoard2 = (UpgradeBoard)rank;
					obj = upgradesConfig;
					if (flag16)
					{
						break;
					}
					nint num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v862 @ rdx_v19 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
					object obj11 = 0;
					string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(((UpgradeCardConfig)rank2).Title__BackingField, (object[])obj11);
					bool flag17 = array == null;
					num2 = unchecked((nint)null);
					upgradeBoard2 = (UpgradeBoard)obj11;
					obj = (UnityEngine.Object)(object)((UpgradeCardConfig)rank2).Title__BackingField;
					if (flag17)
					{
						break;
					}
					if (localizedStringOrEmpty != null)
					{
						nint num4 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v874 @ rdx_v38 (Il2CppClass<System.Object[]>)+40]");
						upgradeBoard2 = (UpgradeBoard)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						bool flag18 = obj12 == null;
						num2 = unchecked((nint)null);
						obj = (UnityEngine.Object)(object)localizedStringOrEmpty;
						if (flag18)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							throw obj13;
						}
					}
					array[0] = localizedStringOrEmpty;
					string localizedStringOrEmpty2 = LocalizedStringExtensions.GetLocalizedStringOrEmpty(holdToBuyFormat, array);
					bool flag19 = (object)prompt == null;
					num2 = unchecked((nint)null);
					upgradeBoard2 = (UpgradeBoard)(object)array;
					obj = (UnityEngine.Object)(object)holdToBuyFormat;
					if (flag19)
					{
						break;
					}
					prompt.Show(localizedStringOrEmpty2);
					UpgradeNodeView upgradeNodeView2 = node;
					bool flag20 = (object)node == null;
					num2 = unchecked((nint)null);
					upgradeBoard2 = (UpgradeBoard)(object)localizedStringOrEmpty2;
					obj = prompt;
					if (flag20)
					{
						break;
					}
					if (!upgradeNodeView2.isFocusHeld)
					{
						upgradeNodeView2.isFocusHeld = true;
						Selectable selectable2 = node.Selectable;
						bool flag21 = (object)selectable2 == null;
						num2 = unchecked((nint)null);
						upgradeBoard2 = null;
						obj = node;
						if (flag21)
						{
							break;
						}
						Navigation navigation = selectable2.m_Navigation;
						upgradeNodeView2.releasedNavigation = selectable2.m_Navigation;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ rax_v48 (UnityEngine.UI.Selectable)+38]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ rax_v48 (UnityEngine.UI.Selectable)+48]");
						_ = 0;
						Selectable selectable3 = node.Selectable;
						bool flag22 = (object)selectable3 == null;
						UnityEngine.Object obj9 = null;
						num2 = unchecked((nint)null);
						upgradeBoard2 = null;
						obj = null;
						if (flag22)
						{
							break;
						}
						selectable3.navigation = (Navigation)(&obj10);
						obj9 = null;
					}
					Action action = Refuse;
					bool flag23 = (object)spotlight == null;
					num2 = 0;
					obj2 = null;
					upgradeBoard2 = (UpgradeBoard)(object)this;
					obj = (UnityEngine.Object)(object)action;
					if (flag23)
					{
						break;
					}
					spotlight.OnPressedOutsideLight -= action;
					Action action2 = Refuse;
					bool flag24 = (object)spotlight == null;
					num2 = 0;
					obj2 = null;
					upgradeBoard2 = (UpgradeBoard)(object)this;
					obj = (UnityEngine.Object)(object)action2;
					if (flag24)
					{
						break;
					}
					spotlight.OnPressedOutsideLight += action2;
					num2 = (nint)inputService;
					bool flag25 = inputService == null;
					obj2 = null;
					upgradeBoard2 = (UpgradeBoard)(object)action2;
					obj = spotlight;
					if (flag25)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					if (obj14 != null)
					{
						KeepFocusOnNode();
					}
					return;
					IL_01ca:
					obj = (UnityEngine.Object)(obj + 1);
					upgradeBoard2 = (UpgradeBoard)(upgradeBoard2 + 8);
					obj2 = obj;
				}
			}
		}
		throw new NullReferenceException();
	}

	public void Hide()
	{
		if (IsShown__BackingField)
		{
			LetGo();
			spotlight.Hide();
			prompt.Hide();
		}
	}

	public void HideNow()
	{
		if (IsShown__BackingField)
		{
			LetGo();
			spotlight.HideNow();
			prompt.HideNow();
		}
	}

	public void Refuse()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00d1: Expected Obj, but got I
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		IAudioService audioService = this.audioService;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r8_v7+v100 @ rax_v12*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r8_v7+8+v158 @ rcx_v11*8]");
		object obj6 = (nint)0 + (nint)8;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0094;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v155 @ rax_v4] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	private unsafe void LetGo()
	{
		//IL_0072: Expected VT, but got Ref
		IsShown__BackingField = false;
		Action value = Refuse;
		spotlight.OnPressedOutsideLight -= value;
		UpgradeNodeView upgradeNodeView = node;
		if (upgradeNodeView.isFocusHeld)
		{
			upgradeNodeView.isFocusHeld = false;
			Selectable selectable = upgradeNodeView.Selectable;
			object obj = default;
			selectable.navigation = (Navigation)(&obj);
		}
		node = null;
	}

	private void KeepFocusOnNode()
	{
		EventSystem current = EventSystem.current;
		if ((bool)current)
		{
			EventSystem current2 = EventSystem.current;
			GameObject gameObject = node.gameObject;
			if (current2.m_CurrentSelected != gameObject)
			{
				EventSystem current3 = EventSystem.current;
				GameObject selectedGameObject = node.gameObject;
				current3.SetSelectedGameObject(selectedGameObject);
			}
		}
	}

	public UpgradeBoardGuide()
	{
		LocalizedString localizedString = new LocalizedString();
		holdToBuyFormat = localizedString;
		base._002Ector();
	}
}
