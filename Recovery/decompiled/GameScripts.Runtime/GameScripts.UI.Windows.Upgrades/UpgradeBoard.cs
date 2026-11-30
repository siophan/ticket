using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Cameras;
using GameScripts.Core.States;
using GameScripts.Currency.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.InputService;
using GameScripts.UI.Common;
using GameScripts.UI.Popups;
using GameScripts.Upgrades;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Upgrades;

public class UpgradeBoard : UIPopup
{
	private UpgradeCardView card;

	private UpgradeBoardProgressView progress;

	private UpgradeRootNodeView rootNode;

	private UpgradeNodeView[] nodes;

	private UpgradeConnectorView[] connectors;

	private float cardGap = 10f;

	private IInputService inputService;

	private IUpgradesService upgradesService;

	private GameStateMachine gameStateMachine;

	private ICameraService cameraService;

	private CameraDepthOfField depthOfField;

	private UpgradeNodeView hoveredNode;

	private bool isRootCardShown;

	private UpgradeBoardGuide guide;

	public UpgradeBoardGuide Guide
	{
		get
		{
			if ((bool)guide)
			{
				return guide;
			}
			return guide = GetComponent<UpgradeBoardGuide>();
		}
	}

	public int NodeCount
	{
		get
		{
			//IL_003e: Expected I4, but got Obj
			UpgradeNodeView[] array = nodes;
			if (nodes != null)
			{
				return array.Length;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	private void Construct(IInputService inputService, IUpgradesService upgradesService, GameStateMachine gameStateMachine, ICameraService cameraService)
	{
		//IL_001c: Expected I, but got Obj
		//IL_0054: Expected Obj, but got I
		//IL_005d: Expected Obj, but got I4
		//IL_00f2: Expected Obj, but got I
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		this.inputService = inputService;
		this.upgradesService = upgradesService;
		this.gameStateMachine = gameStateMachine;
		ICameraService cameraService2 = default;
		this.cameraService = cameraService2;
		nint num = (nint)cameraService2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0094;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ r8_v6+v109 @ rax_v16*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0094;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ r8_v6+8+v167 @ rcx_v16*8]");
		object obj6 = (nint)0 + (nint)19;
		object obj7 = obj6 << 4;
		object obj8 = obj7 + num;
		goto IL_00a3;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00a3;
		IL_00a3:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v164 @ rax_v8] (should have been resolved before IL gen)");
		CameraAgent cameraAgent = default;
		CameraDepthOfField cameraDepthOfField = cameraAgent.DepthOfField;
		depthOfField = cameraDepthOfField;
	}

	public void Close()
	{
		UpgradeBoardGuide upgradeBoardGuide = Guide;
		if (!upgradeBoardGuide.IsShown__BackingField)
		{
			Hide();
			return;
		}
		UpgradeBoardGuide upgradeBoardGuide2 = Guide;
		upgradeBoardGuide2.Refuse();
	}

	public UpgradeNodeView FindNode(UpgradeRank rank)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_0060: Expected Obj, but got I
		//IL_0075: Invalid comparison between I and VT
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		//IL_00c3: Expected Obj, but got I
		UpgradeNodeView[] array = nodes;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 32;
		object obj6 = default;
		while (true)
		{
			if ((nint)obj < array.Length)
			{
				if ((nint)obj2 >= array.Length)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r9_v5+v4 @ r9_v1 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rax_v8+20]");
				if ((object)0 == (object)rank)
				{
					if ((nint)obj2 >= array.Length)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rax_v8+20]");
					object obj5 = (nint)0 >> 32;
					if (obj5 == obj6)
					{
						if ((nint)obj2 >= array.Length)
						{
							break;
						}
						return array[obj2];
					}
				}
				obj2++;
				obj3 += 8;
				obj = obj2;
				continue;
			}
			return null;
		}
		return (UpgradeNodeView)(object)new IndexOutOfRangeException();
	}

	protected override void OnShow()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		depthOfField.Show(this);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Subscribe();
		Refresh();
	}

	protected override void OnHide()
	{
		//IL_0076: Expected I, but got Obj
		//IL_0084: Expected I, but got Obj
		//IL_0094: Expected Obj, but got I
		//IL_00d0: Expected Obj, but got I
		Unsubscribe();
		hoveredNode = null;
		isRootCardShown = false;
		((UIPanel)card).HideRootNow();
		depthOfField.Hide(this);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		GameStateMachine gameStateMachine = this.gameStateMachine;
		IState state = gameStateMachine.CurrentState__BackingField;
		if (gameStateMachine.CurrentState__BackingField == null)
		{
			return;
		}
		nint num = (nint)state;
		nint num2 = (nint)typeof(LevelLoopState);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rdx_v8 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v169 @ r8_v5 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rdx_v8 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v169 @ r8_v5 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rax_v13+FFFFFFF8+v170 @ rax_v12*8]");
			if (0 == (nint)typeof(LevelLoopState))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Unsubscribe();
	}

	private void Subscribe()
	{
		//IL_013d: Expected Obj, but got I4
		//IL_0146: Expected Obj, but got I4
		//IL_0150: Expected Obj, but got I4
		//IL_0196: Expected Obj, but got I
		//IL_0204: Expected VT, but got Obj
		//IL_0221: Expected I, but got Obj
		//IL_0237: Expected I, but got Obj
		//IL_0547: Expected VT, but got I
		//IL_01e7: Expected I, but got Obj
		//IL_0563: Expected Obj, but got I
		//IL_02d8: Expected VT, but got I
		//IL_0301: Expected I, but got Obj
		//IL_02be: Expected VT, but got I
		//IL_0328: Expected Obj, but got I
		//IL_0363: Expected I, but got Obj
		//IL_03a4: Expected VT, but got Obj
		//IL_03c1: Expected I, but got Obj
		//IL_03d7: Expected I, but got Obj
		//IL_05c1: Expected VT, but got I
		//IL_0387: Expected I, but got Obj
		//IL_05dd: Expected Obj, but got I
		//IL_0478: Expected VT, but got I
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Expected Obj, but got Unknown
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Expected Obj, but got Unknown
		//IL_04bd: Expected I, but got Obj
		//IL_045e: Expected VT, but got I
		//IL_04e2: Expected I, but got Obj
		Unsubscribe();
		Action<GameScripts.Currency.Common.Currency> value = RefreshAffordability;
		GameScripts.Currency.Common.Currency.OnCurrencyChanged += value;
		IUpgradesService upgradesService = this.upgradesService;
		Action<UpgradeRank> action = RefreshAfterPurchase;
		if (this.upgradesService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			Action<UpgradeRootNodeView> value2 = ShowRootCard;
			bool flag = (object)rootNode == null;
			upgradesService = (IUpgradesService)rootNode;
			if (!flag)
			{
				rootNode.OnHoverStarted += value2;
				UpgradeRootNodeView upgradeRootNodeView = rootNode;
				Action<UpgradeRootNodeView> value3 = HideRootCard;
				bool flag2 = (object)rootNode == null;
				upgradesService = (IUpgradesService)rootNode;
				if (!flag2)
				{
					rootNode.OnHoverEnded += value3;
					UpgradeNodeView[] array = nodes;
					bool flag3 = nodes == null;
					upgradesService = (IUpgradesService)rootNode;
					if (!flag3)
					{
						object obj = 32;
						object obj2 = 0;
						object obj3 = 0;
						Action<UpgradeNodeView> action3 = default;
						Action<UpgradeNodeView> action5 = default;
						while (true)
						{
							if ((nint)obj3 >= array.Length)
							{
								return;
							}
							UpgradeNodeView[] array2 = nodes;
							bool flag4 = nodes == null;
							upgradesService = (IUpgradesService)upgradeRootNodeView;
							if (flag4)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ rax_v25 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])+v104 @ r13_v6]");
							UpgradeNodeView upgradeNodeView = (UpgradeNodeView)0;
							Action<UpgradeNodeView> action2 = ShowNodeCard;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ rax_v25 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])+v104 @ r13_v6]");
							bool flag5 = (nint)0 == 0;
							upgradesService = (IUpgradesService)upgradeRootNodeView;
							if (flag5)
							{
								break;
							}
							Delegate obj4 = upgradeNodeView.OnHoverStarted;
							Delegate obj5;
							nint num;
							UpgradeBoard upgradeBoard;
							nint num2;
							while (true)
							{
								obj5 = Delegate.Combine(obj4, action2);
								Action<UpgradeNodeView> onHoverStarted;
								if ((object)obj5 == null)
								{
									num = (nint)action2;
									onHoverStarted = null;
								}
								else
								{
									((UpgradeBoard)(object)obj5).RefreshAfterPurchase((UpgradeRank)typeof(Action<UpgradeNodeView>));
									bool flag6 = action3 == null;
									num = (nint)typeof(Action<UpgradeNodeView>);
									onHoverStarted = action3;
									num2 = (nint)typeof(Action<UpgradeNodeView>);
									upgradesService = (IUpgradesService)obj5;
									if (flag6)
									{
										break;
									}
								}
								bool flag7 = (object)obj4 == upgradeNodeView.OnHoverStarted;
								Delegate obj6;
								if ((object)obj4 == upgradeNodeView.OnHoverStarted)
								{
									upgradeNodeView.OnHoverStarted = onHoverStarted;
									obj6 = obj4;
								}
								else
								{
									obj6 = upgradeNodeView.OnHoverStarted;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ rax_v25 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])+v104 @ r13_v6]");
								upgradeBoard = (UpgradeBoard)((nint)0 + (nint)352);
								if (!flag7)
								{
									upgradeBoard.RefreshAfterPurchase((UpgradeRank)num);
									obj4 = obj6;
									continue;
								}
								goto IL_02cb;
							}
							goto IL_053a;
							IL_046b:
							UpgradeBoard upgradeBoard2;
							nint num3;
							upgradeBoard2.RefreshAfterPurchase((UpgradeRank)num3);
							array = nodes;
							obj2++;
							obj += 8;
							bool flag8 = nodes == null;
							num2 = (nint)typeof(Action<UpgradeNodeView>);
							Delegate obj7;
							upgradesService = (IUpgradesService)obj7;
							if (flag8)
							{
								break;
							}
							num2 = (nint)typeof(Action<UpgradeNodeView>);
							upgradeRootNodeView = (UpgradeRootNodeView)(object)obj7;
							obj3 = obj2;
							continue;
							IL_02cb:
							upgradeBoard.RefreshAfterPurchase((UpgradeRank)num);
							UpgradeNodeView[] array3 = nodes;
							bool flag9 = nodes == null;
							num2 = (nint)typeof(Action<UpgradeNodeView>);
							upgradesService = (IUpgradesService)obj5;
							if (flag9)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ rax_v35 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])+v104 @ r13_v6]");
							UpgradeNodeView upgradeNodeView2 = (UpgradeNodeView)0;
							Action<UpgradeNodeView> action4 = HideNodeCard;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ rax_v35 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])+v104 @ r13_v6]");
							bool flag10 = (nint)0 == 0;
							num2 = (nint)typeof(Action<UpgradeNodeView>);
							upgradesService = (IUpgradesService)obj5;
							if (flag10)
							{
								break;
							}
							Delegate obj8 = upgradeNodeView2.OnHoverEnded;
							while (true)
							{
								obj7 = Delegate.Combine(obj8, action4);
								Action<UpgradeNodeView> onHoverEnded;
								if ((object)obj7 == null)
								{
									num3 = (nint)action4;
									onHoverEnded = null;
								}
								else
								{
									((UpgradeBoard)(object)obj7).RefreshAfterPurchase((UpgradeRank)typeof(Action<UpgradeNodeView>));
									bool flag11 = action5 == null;
									num3 = (nint)typeof(Action<UpgradeNodeView>);
									onHoverEnded = action5;
									num2 = (nint)typeof(Action<UpgradeNodeView>);
									upgradesService = (IUpgradesService)obj7;
									if (flag11)
									{
										break;
									}
								}
								bool flag12 = (object)obj8 == upgradeNodeView2.OnHoverEnded;
								Delegate obj9;
								if ((object)obj8 == upgradeNodeView2.OnHoverEnded)
								{
									upgradeNodeView2.OnHoverEnded = onHoverEnded;
									obj9 = obj8;
								}
								else
								{
									obj9 = upgradeNodeView2.OnHoverEnded;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ rax_v35 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])+v104 @ r13_v6]");
								upgradeBoard2 = (UpgradeBoard)((nint)0 + (nint)360);
								if (!flag12)
								{
									upgradeBoard2.RefreshAfterPurchase((UpgradeRank)num3);
									obj8 = obj9;
									continue;
								}
								goto IL_046b;
							}
							((UpgradeBoard)upgradesService).RefreshAfterPurchase((UpgradeRank)num2);
							goto IL_053a;
							IL_053a:
							((UpgradeBoard)upgradesService).RefreshAfterPurchase((UpgradeRank)num2);
							throw new IndexOutOfRangeException();
						}
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	private void Unsubscribe()
	{
		//IL_011a: Expected Obj, but got I4
		//IL_0123: Expected Obj, but got I4
		//IL_012d: Expected Obj, but got I4
		//IL_016b: Expected Obj, but got I
		//IL_01ee: Expected I, but got Obj
		//IL_0204: Expected I, but got Obj
		//IL_0517: Expected Obj, but got I
		//IL_01b4: Expected I, but got Obj
		//IL_0533: Expected Obj, but got I
		//IL_02a5: Expected Obj, but got I
		//IL_02ce: Expected I, but got Obj
		//IL_028b: Expected Obj, but got I
		//IL_02f5: Expected Obj, but got I
		//IL_0330: Expected I, but got Obj
		//IL_038e: Expected I, but got Obj
		//IL_03a4: Expected I, but got Obj
		//IL_0591: Expected Obj, but got I
		//IL_0354: Expected I, but got Obj
		//IL_05ad: Expected Obj, but got I
		//IL_0445: Expected Obj, but got I
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Expected Obj, but got Unknown
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Expected Obj, but got Unknown
		//IL_048a: Expected I, but got Obj
		//IL_042b: Expected Obj, but got I
		//IL_04af: Expected I, but got Obj
		Action<GameScripts.Currency.Common.Currency> value = RefreshAffordability;
		GameScripts.Currency.Common.Currency.OnCurrencyChanged -= value;
		if (upgradesService != null)
		{
			Action<UpgradeRank> action = RefreshAfterPurchase;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
		UpgradeRootNodeView upgradeRootNodeView = rootNode;
		Action<UpgradeRootNodeView> value2 = ShowRootCard;
		if ((object)rootNode != null)
		{
			rootNode.OnHoverStarted -= value2;
			upgradeRootNodeView = rootNode;
			Action<UpgradeRootNodeView> value3 = HideRootCard;
			if ((object)rootNode != null)
			{
				rootNode.OnHoverEnded -= value3;
				UpgradeNodeView[] array = nodes;
				if (nodes != null)
				{
					object obj = 32;
					object obj2 = 0;
					object obj3 = 0;
					Action<UpgradeNodeView> action3 = default;
					Action<UpgradeNodeView> action5 = default;
					while (true)
					{
						if ((nint)obj3 >= array.Length)
						{
							return;
						}
						UpgradeNodeView[] array2 = nodes;
						if (nodes == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ rax_v22 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])+v131 @ r13_v6]");
						UpgradeNodeView upgradeNodeView = (UpgradeNodeView)0;
						Action<UpgradeNodeView> action2 = ShowNodeCard;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ rax_v22 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])+v131 @ r13_v6]");
						if ((nint)0 == 0)
						{
							break;
						}
						Delegate obj4 = upgradeNodeView.OnHoverStarted;
						Delegate obj5;
						nint num;
						UpgradeBoard upgradeBoard;
						nint num2;
						while (true)
						{
							obj5 = Delegate.Remove(obj4, action2);
							Action<UpgradeNodeView> onHoverStarted;
							if ((object)obj5 == null)
							{
								num = (nint)action2;
								onHoverStarted = null;
							}
							else
							{
								((UpgradeBoard)(object)obj5).ShowRootCard((UpgradeRootNodeView)(object)typeof(Action<UpgradeNodeView>));
								bool flag = action3 == null;
								num = (nint)typeof(Action<UpgradeNodeView>);
								onHoverStarted = action3;
								num2 = (nint)typeof(Action<UpgradeNodeView>);
								upgradeRootNodeView = (UpgradeRootNodeView)(object)obj5;
								if (flag)
								{
									break;
								}
							}
							bool flag2 = (object)obj4 == upgradeNodeView.OnHoverStarted;
							Delegate obj6;
							if ((object)obj4 == upgradeNodeView.OnHoverStarted)
							{
								upgradeNodeView.OnHoverStarted = onHoverStarted;
								obj6 = obj4;
							}
							else
							{
								obj6 = upgradeNodeView.OnHoverStarted;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ rax_v22 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])+v131 @ r13_v6]");
							upgradeBoard = (UpgradeBoard)((nint)0 + (nint)352);
							if (!flag2)
							{
								upgradeBoard.ShowRootCard((UpgradeRootNodeView)num);
								obj4 = obj6;
								continue;
							}
							goto IL_0298;
						}
						goto IL_050a;
						IL_0438:
						UpgradeBoard upgradeBoard2;
						nint num3;
						upgradeBoard2.ShowRootCard((UpgradeRootNodeView)num3);
						array = nodes;
						obj2++;
						obj += 8;
						bool flag3 = nodes == null;
						num2 = (nint)typeof(Action<UpgradeNodeView>);
						Delegate obj7;
						upgradeRootNodeView = (UpgradeRootNodeView)(object)obj7;
						if (flag3)
						{
							break;
						}
						num2 = (nint)typeof(Action<UpgradeNodeView>);
						upgradeRootNodeView = (UpgradeRootNodeView)(object)obj7;
						obj3 = obj2;
						continue;
						IL_0298:
						upgradeBoard.ShowRootCard((UpgradeRootNodeView)num);
						UpgradeNodeView[] array3 = nodes;
						bool flag4 = nodes == null;
						num2 = (nint)typeof(Action<UpgradeNodeView>);
						upgradeRootNodeView = (UpgradeRootNodeView)(object)obj5;
						if (flag4)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ rax_v32 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])+v131 @ r13_v6]");
						UpgradeNodeView upgradeNodeView2 = (UpgradeNodeView)0;
						Action<UpgradeNodeView> action4 = HideNodeCard;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ rax_v32 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])+v131 @ r13_v6]");
						bool flag5 = (nint)0 == 0;
						num2 = (nint)typeof(Action<UpgradeNodeView>);
						upgradeRootNodeView = (UpgradeRootNodeView)(object)obj5;
						if (flag5)
						{
							break;
						}
						Delegate obj8 = upgradeNodeView2.OnHoverEnded;
						while (true)
						{
							obj7 = Delegate.Remove(obj8, action4);
							Action<UpgradeNodeView> onHoverEnded;
							if ((object)obj7 == null)
							{
								num3 = (nint)action4;
								onHoverEnded = null;
							}
							else
							{
								((UpgradeBoard)(object)obj7).ShowRootCard((UpgradeRootNodeView)(object)typeof(Action<UpgradeNodeView>));
								bool flag6 = action5 == null;
								num3 = (nint)typeof(Action<UpgradeNodeView>);
								onHoverEnded = action5;
								num2 = (nint)typeof(Action<UpgradeNodeView>);
								upgradeRootNodeView = (UpgradeRootNodeView)(object)obj7;
								if (flag6)
								{
									break;
								}
							}
							bool flag7 = (object)obj8 == upgradeNodeView2.OnHoverEnded;
							Delegate obj9;
							if ((object)obj8 == upgradeNodeView2.OnHoverEnded)
							{
								upgradeNodeView2.OnHoverEnded = onHoverEnded;
								obj9 = obj8;
							}
							else
							{
								obj9 = upgradeNodeView2.OnHoverEnded;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ rax_v32 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])+v131 @ r13_v6]");
							upgradeBoard2 = (UpgradeBoard)((nint)0 + (nint)360);
							if (!flag7)
							{
								upgradeBoard2.ShowRootCard((UpgradeRootNodeView)num3);
								obj8 = obj9;
								continue;
							}
							goto IL_0438;
						}
						((UpgradeBoard)(object)upgradeRootNodeView).ShowRootCard((UpgradeRootNodeView)num2);
						goto IL_050a;
						IL_050a:
						((UpgradeBoard)(object)upgradeRootNodeView).ShowRootCard((UpgradeRootNodeView)num2);
						throw new IndexOutOfRangeException();
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	private unsafe void Refresh()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_009a: Expected Obj, but got I4
		//IL_00a3: Expected Obj, but got I4
		//IL_00ac: Expected Obj, but got I4
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		//IL_0262: Expected Obj, but got I4
		//IL_026b: Expected Obj, but got I4
		//IL_0274: Expected Obj, but got I4
		//IL_027d: Expected Obj, but got I4
		//IL_00d0: Expected Obj, but got I
		//IL_0309: Expected I4, but got Obj
		//IL_0316: Expected I4, but got Obj
		//IL_0292: Expected Obj, but got I
		//IL_0346: Expected I, but got Obj
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected Obj, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Expected Obj, but got Unknown
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Expected Obj, but got Unknown
		//IL_0126: Expected Obj, but got I
		//IL_0391: Expected F4, but got I4
		//IL_0111: Expected Obj, but got I
		//IL_0156: Expected Obj, but got I
		//IL_01b6: Expected F4, but got I
		//IL_01b6: Expected VT, but got Ref
		//IL_0141: Expected Obj, but got I
		//IL_0186: Expected I, but got Obj
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Expected Obj, but got Unknown
		UpgradeNodeView[] array = nodes;
		object obj = 32;
		UpgradeNodeView[] array2 = nodes;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ r14_v4+v104 @ rax_v6 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])]");
			((UpgradeNodeView)0).Refresh();
			obj3++;
			obj += 8;
			array = nodes;
			obj2 = obj3;
		}
		UpgradeConnectorView[] array3 = connectors;
		object obj4 = 0;
		object obj5 = 32;
		object obj6 = 0;
		object obj8 = default;
		object obj10 = default;
		bool flag;
		object obj17 = default;
		object obj18 = default;
		do
		{
			if ((nint)obj6 < array3.Length)
			{
				UpgradeConnectorView[] array4 = connectors;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ r14_v6+v293 @ rbx_v8 (GameScripts.UI.Windows.Upgrades.UpgradeConnectorView[])]");
				object obj7 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
				object obj9;
				if ((nint)obj8 <= 1)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ rbx_v9+30]");
					obj9 = 0;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ rbx_v9+40]");
					obj9 = 0;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ rbx_v9+60]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ rbx_v9+60]");
					TweenExtensions.Kill((Tween)0);
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ rbx_v9+28]");
				Graphic graphic = (Graphic)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ rbx_v9+68]");
				if ((nint)0 == 0)
				{
					nint num = (nint)graphic;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v581 @ r8_v13 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
					obj10 = obj9;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ rbx_v9+50]");
					TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTweenModuleUI.DOColor(graphic, (Color)(&obj10), 0f);
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
					obj10 = obj9;
				}
				obj4++;
				_ = 1;
				array3 = connectors;
				obj5 += 8;
				flag = connectors != null;
				obj6 = obj4;
				continue;
			}
			UpgradeNodeView[] array5 = nodes;
			UpgradeBoardProgressView upgradeBoardProgressView = progress;
			UpgradeNodeView[] array6 = nodes;
			object obj11 = 0;
			object obj12 = 32;
			object obj13 = 0;
			object obj14 = 0;
			while ((nint)obj11 < array5.Length)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r15_v4+v63 @ r8_v4 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])]");
				object obj15 = 0;
				obj13++;
				object obj16 = obj14 + 1;
				obj12 += 8;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v273 @ rdx_v11+150]");
				if ((nint)0 != 0)
				{
					obj16 = obj14;
				}
				obj11 = obj13;
				obj14 = obj16;
			}
			TMP_Text count = upgradeBoardProgressView.count;
			object arg = (int)obj17;
			object arg2 = (int)obj18;
			string text = string.Format(upgradeBoardProgressView.countFormat, arg, arg2);
			nint num2 = (nint)count;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v543 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
			float normalizedValue = ((array6.Length <= 0) ? 0f : ((float)obj14 / (float)array6.Length));
			if (!upgradeBoardProgressView.isShown)
			{
				upgradeBoardProgressView.bar.UpdateFillNow(normalizedValue);
			}
			else
			{
				upgradeBoardProgressView.bar.UpdateFillAnimated(normalizedValue);
			}
			upgradeBoardProgressView.isShown = true;
			return;
		}
		while (flag);
		throw new NullReferenceException();
	}

	private void RefreshAffordability(GameScripts.Currency.Common.Currency currency)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_004e: Expected Obj, but got I
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		UpgradeNodeView[] array = nodes;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		bool flag = default;
		while ((nint)obj2 < array.Length)
		{
			UpgradeNodeView[] array2 = nodes;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rsi_v4+v46 @ rbx_v6 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])]");
			UpgradeNodeView upgradeNodeView = (UpgradeNodeView)0;
			if (upgradeNodeView.State__BackingField != UpgradeRankState.OnSale)
			{
				flag = false;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
			}
			if (upgradeNodeView.isRefreshed && flag != upgradeNodeView.IsAffordableOnSale__BackingField)
			{
				upgradeNodeView.IsAffordableOnSale__BackingField = flag;
				upgradeNodeView.ShowAffordability();
			}
			array = nodes;
			obj3++;
			obj += 8;
			obj2 = obj3;
		}
		UpgradeCardView upgradeCardView = card;
		if (((UIPanel)upgradeCardView).IsVisible__BackingField && upgradeCardView.isPriceShown)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
			object obj4 = default;
			if ((nint)obj4 != (upgradeCardView.isShownPriceCovered ? 1 : 0))
			{
				upgradeCardView.ShowNode(upgradeCardView.shownRank);
			}
		}
	}

	private void RefreshAfterPurchase(UpgradeRank rank)
	{
		Refresh();
		if ((bool)hoveredNode)
		{
			UpgradeNodeView upgradeNodeView = hoveredNode;
			isRootCardShown = false;
			card.ShowNode(upgradeNodeView.Rank__BackingField);
			RectTransform rectTransform = upgradeNodeView.RectTransform;
			PlaceCardBeside(rectTransform);
		}
	}

	private void ShowNodeCard(UpgradeNodeView node)
	{
		hoveredNode = node;
		isRootCardShown = false;
		card.ShowNode(node.Rank__BackingField);
		RectTransform rectTransform = node.RectTransform;
		PlaceCardBeside(rectTransform);
	}

	private void HideNodeCard(UpgradeNodeView node)
	{
		if (hoveredNode == node)
		{
			hoveredNode = null;
			((UIPanel)card).HideRoot();
		}
	}

	private void ShowRootCard(UpgradeRootNodeView root)
	{
		//IL_0058: Expected Obj, but got I
		hoveredNode = null;
		UpgradeCardView upgradeCardView = card;
		isRootCardShown = true;
		UpgradesConfig config = upgradeCardView.config;
		upgradeCardView.isPriceShown = false;
		UpgradeCardConfig upgradeCardConfig = config.Root__BackingField;
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v197 @ rdx_v3 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
		object arguments = 0;
		string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(upgradeCardConfig.EffectLine__BackingField, (object[])arguments);
		string localizedString = upgradeCardView.notForSaleText.GetLocalizedString();
		upgradeCardView.Show(upgradeCardConfig, localizedStringOrEmpty, localizedString);
		RectTransform rectTransform = root.RectTransform;
		PlaceCardBeside(rectTransform);
	}

	private void HideRootCard(UpgradeRootNodeView root)
	{
		if (isRootCardShown)
		{
			isRootCardShown = false;
			((UIPanel)card).HideRoot();
		}
	}

	private unsafe void PlaceCardBeside(RectTransform node)
	{
		//IL_02b3: Expected I, but got Obj
		//IL_0028: Expected I, but got Obj
		//IL_00be: Expected I, but got Obj
		//IL_02de: Expected I, but got Obj
		//IL_010a: Expected VT, but got Ref
		//IL_0125: Expected I, but got Obj
		//IL_0140: Expected VT, but got Ref
		//IL_01b7: Invalid comparison between F4 and I4
		//IL_01e0: Expected Obj, but got I4
		//IL_021c: Invalid comparison between F4 and Obj
		//IL_023d: Expected Obj, but got VT
		//IL_0254: Invalid comparison between F4 and Obj
		bool flag = (object)card == null;
		nint num = (nint)node;
		RectTransform rectTransform;
		Transform transform;
		Vector2 vector = default;
		NullReferenceException ex;
		if (!flag)
		{
			rectTransform = card.RectTransform;
			bool flag2 = (object)rectTransform == null;
			num = unchecked((nint)null);
			if (!flag2)
			{
				Transform parent = rectTransform.parent;
				bool flag3 = (object)parent == null;
				transform = null;
				if (!flag3)
				{
					bool flag4 = (object)parent.GetType() != typeof(RectTransform);
					transform = null;
					if (!flag4)
					{
						transform = parent;
					}
					bool flag5 = (object)transform == null;
					num = (nint)typeof(RectTransform);
					ex = (NullReferenceException)(object)parent;
					if (flag5)
					{
						goto IL_035f;
					}
				}
				bool flag6 = (object)node == null;
				num = (nint)typeof(RectTransform);
				if (!flag6)
				{
					Rect rect = node.rect;
					float num2 = (float)vector * 0.5f;
					float num3 = num2 + (float)vector;
					Vector2 vector3 = default;
					Vector3 vector2 = node.TransformPoint((Vector3)(&vector3));
					bool flag7 = (object)transform == null;
					num = (nint)node;
					if (!flag7)
					{
						Vector3 vector4 = transform.InverseTransformPoint((Vector3)(&vector3));
						Rect rect2 = node.rect;
						Rect rect3 = ((RectTransform)transform).rect;
						float num4 = (float)vector * 0.5f;
						float num5 = num4 + rect3.m_XMin;
						bool flag8 = num5 < vector4.x;
						float num6 = num5 - vector4.x;
						bool flag9 = num6 == 0f;
						bool flag10 = !flag8;
						bool flag11 = !flag9;
						object obj = flag11 & flag10;
						if (obj != null)
						{
							rectTransform.pivot = vector;
							if (obj == null)
							{
							}
						}
						Rect rect4 = rectTransform.rect;
						float num7 = (float)vector * 0.5f;
						Rect rect5 = ((RectTransform)transform).rect;
						Rect rect6 = ((RectTransform)transform).rect;
						float num8 = num7 + rect5.m_YMin;
						object obj2 = default;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num8) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
						{
							object obj3 = vector + vector;
							float num9 = (float)obj3 - num7;
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num9) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
							{
								goto IL_026b;
							}
						}
						Vector2 anchorMin = rectTransform.anchorMin;
						Vector2 anchorMax = rectTransform.anchorMax;
						Rect rect7 = ((RectTransform)transform).rect;
						goto IL_026b;
					}
				}
			}
		}
		ex = new NullReferenceException();
		goto IL_035f;
		IL_035f:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		return;
		IL_026b:
		Rect rect8 = ((RectTransform)transform).rect;
		rectTransform.anchoredPosition = vector;
	}

	private static Vector2 GetAnchorReferencePoint(RectTransform child, RectTransform parent)
	{
		//IL_0073: Expected VT, but got Obj
		if ((object)child != null)
		{
			Vector2 anchorMin = child.anchorMin;
			Vector2 anchorMax = child.anchorMax;
			if ((object)parent != null)
			{
				Rect rect = parent.rect;
				Rect rect2 = parent.rect;
				Vector2 result = default;
				return result;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	public int CountOwnedNodes()
	{
		//IL_0022: Expected Obj, but got I4
		//IL_00e4: Expected I4, but got Obj
		//IL_0073: Expected Obj, but got I
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		UpgradeNodeView[] array = nodes;
		UpgradeNodeView[] array2 = nodes;
		object obj = 32;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		while (true)
		{
			if (num < array.Length)
			{
				if (num2 >= array2.Length)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v19 @ r10_v3 (GameScripts.UI.Windows.Upgrades.UpgradeNodeView[])+v32 @ r9_v4]");
				UpgradeNodeView upgradeNodeView = (UpgradeNodeView)0;
				num2++;
				int num4 = num3 + 1;
				obj += 8;
				if (upgradeNodeView.State__BackingField != UpgradeRankState.Owned)
				{
					num4 = num3;
				}
				num = num2;
				num3 = num4;
				continue;
			}
			return num3;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (int)ex;
	}
}
