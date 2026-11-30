using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Cameras;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.UI.Popups;
using GameScripts.Upgrades;
using TMPro;
using UnityEngine.Localization;

namespace GameScripts.Endings;

public class DemoEndPopup : UIPopup
{
	private TMP_Text countLine;

	private LocalizedString countLineFormat;

	private TMP_Text upgradesLine;

	private LocalizedString upgradesLineFormat;

	private CameraDepthOfField depthOfField;

	private int fullGameUpgradeCount;

	private void Construct(ICameraService cameraService, IConfigsProvider configsProvider)
	{
		//IL_003e: Expected I, but got Obj
		//IL_00d6: Expected Obj, but got I
		//IL_0076: Expected Obj, but got I
		//IL_007f: Expected Obj, but got I4
		//IL_012b: Expected Obj, but got I
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected Obj, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		CameraAgent cameraAgent = default;
		CameraDepthOfField cameraDepthOfField = cameraAgent.DepthOfField;
		depthOfField = cameraDepthOfField;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00b6;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v148 @ r8_v7+v151 @ rax_v15*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00b6;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v148 @ r8_v7+8+v206 @ rdx_v12*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rbx_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_00c5;
		IL_00b6:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00c5;
		IL_00c5:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ rax_v7+8]");
		UpgradesConfig config = ((IConfigsProvider)0).GetConfig<UpgradesConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v212 @ rax_v8 (GameScripts.Upgrades.UpgradesConfig)+8] (should have been resolved before IL gen)");
		UpgradesConfig config2 = default;
		int num4 = CountFullGameUpgrades(config2);
		fullGameUpgradeCount = num4;
	}

	public unsafe void Show(int clearedCount, int leftCount)
	{
		//IL_0342: Expected I4, but got Obj
		//IL_0346: Expected I, but got Obj
		//IL_035d: Expected Obj, but got Ref
		//IL_036b: Expected I, but got Obj
		//IL_007b: Expected Obj, but got I
		//IL_0084: Expected I4, but got Obj
		//IL_002a: Expected I, but got Obj
		//IL_003a: Expected Obj, but got I
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected I, but got Unknown
		//IL_00b2: Expected I, but got Obj
		//IL_00c2: Expected Obj, but got I
		//IL_0177: Expected I, but got Obj
		//IL_018d: Expected I, but got Obj
		//IL_01c8: Expected I4, but got Obj
		//IL_01e8: Expected Obj, but got Ref
		//IL_01f6: Expected I, but got Obj
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Expected I, but got Unknown
		//IL_0229: Expected I, but got Obj
		//IL_0239: Expected Obj, but got I
		//IL_02ee: Expected I, but got Obj
		//IL_0304: Expected I, but got Obj
		TMP_Text tMP_Text = countLine;
		object[] array = new object[2];
		object obj = default;
		nint num = (nint)(object)(int)obj;
		bool flag = array == null;
		object[] array2 = (object[])(&obj);
		nint num2 = (nint)typeof(int);
		if (!flag)
		{
			if (num != 0)
			{
				nint num3 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ rdx_v29 (Il2CppClass<System.Object[]>)+40]");
				array2 = (object[])0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj2 = default;
				bool flag2 = obj2 == null;
				num2 = num;
				if (flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object[] array3 = default;
					throw array3;
				}
			}
			array[0] = num;
			object obj3 = default;
			object[] array4 = (object[])(object)(int)obj3;
			if (array4 != null)
			{
				nint num4 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v361 @ rdx_v27 (Il2CppClass<System.Object[]>)+40]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj5 = default;
				bool flag3 = obj5 == null;
				object[] array5 = array4;
				if (flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object[] array6 = default;
					throw array6;
				}
			}
			num2 = (nint)(array + 40);
			array[1] = array4;
			bool flag4 = countLineFormat == null;
			array2 = array4;
			if (!flag4)
			{
				string localizedString = countLineFormat.GetLocalizedString(array);
				bool flag5 = (object)countLine == null;
				int num5 = 0;
				array2 = array;
				num2 = (nint)countLineFormat;
				if (!flag5)
				{
					nint num6 = (nint)tMP_Text;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v430 @ r8_v7 (Il2CppClass<TMPro.TMP_Text>)+538]");
					num5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v430 @ r8_v7 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
					TMP_Text tMP_Text2 = upgradesLine;
					object[] array7 = new object[1];
					object obj6 = default;
					object[] array8 = (object[])(object)(int)obj6;
					bool flag6 = array7 == null;
					array2 = (object[])(&obj6);
					num2 = (nint)typeof(int);
					if (!flag6)
					{
						if (array8 != null)
						{
							nint num7 = (nint)array7;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v448 @ rdx_v25 (Il2CppClass<System.Object[]>)+40]");
							object obj7 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							object obj8 = default;
							bool flag7 = obj8 == null;
							object[] array9 = array8;
							if (flag7)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								object obj9 = default;
								throw obj9;
							}
						}
						num2 = (nint)(array7 + 32);
						array7[0] = array8;
						bool flag8 = upgradesLineFormat == null;
						array2 = array8;
						if (!flag8)
						{
							string localizedString2 = upgradesLineFormat.GetLocalizedString(array7);
							bool flag9 = (object)upgradesLine == null;
							num5 = 0;
							array2 = array7;
							num2 = (nint)upgradesLineFormat;
							if (!flag9)
							{
								nint num8 = (nint)tMP_Text2;
								Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v461 @ r8_v10 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
								Show();
								return;
							}
						}
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	protected override void OnShow()
	{
		depthOfField.Show(this);
	}

	protected override void OnHide()
	{
		depthOfField.Hide(this);
	}

	private unsafe static int CountFullGameUpgrades(UpgradesConfig config)
	{
		//IL_003b: Expected Obj, but got I
		//IL_0079: Expected Obj, but got I4
		//IL_009a: Expected Obj, but got Ref
		//IL_00b8: Expected Obj, but got I
		//IL_0143: Expected Obj, but got I
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Expected Obj, but got Unknown
		//IL_01e9: Expected Obj, but got I
		UpgradesConfig upgradesConfig = default;
		if ((object)upgradesConfig != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v28 @ rcx_v1 (GameScripts.Upgrades.UpgradesConfig)+18]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v28 @ rcx_v1 (GameScripts.Upgrades.UpgradesConfig)+18]");
				Dictionary<UpgradeId, UpgradeConfig>.ValueCollection values = ((Dictionary<UpgradeId, UpgradeConfig>)0).Values;
				if (values != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
					int num = 0;
					object obj = 0;
					object obj2 = default;
					object obj3 = default;
					object obj4 = default;
					while (true)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
						if (obj2 != null)
						{
							bool flag = obj3 == null;
							Dictionary<UpgradeId, UpgradeConfig> dictionary = null;
							Dictionary<UpgradeId, UpgradeConfig> dictionary2 = (Dictionary<UpgradeId, UpgradeConfig>)(&obj4);
							if (flag)
							{
								break;
							}
							while (true)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_-30+18]");
								dictionary2 = (Dictionary<UpgradeId, UpgradeConfig>)0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_-30+18]");
								if ((nint)0 != 0)
								{
									Dictionary<UpgradeId, UpgradeConfig> dictionary3 = dictionary;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v394 @ rcx_v4 (System.Collections.Generic.Dictionary`2<GameScripts.Upgrades.UpgradeId, GameScripts.Upgrades.UpgradeConfig>)+18]");
									bool flag2 = (nint)dictionary3 >= 0;
									obj = obj3;
									if (flag2)
									{
										break;
									}
									Dictionary<UpgradeId, UpgradeConfig> dictionary4 = dictionary;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v394 @ rcx_v4 (System.Collections.Generic.Dictionary`2<GameScripts.Upgrades.UpgradeId, GameScripts.Upgrades.UpgradeConfig>)+18]");
									if ((nint)dictionary4 < 0)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v394 @ rcx_v4 (System.Collections.Generic.Dictionary`2<GameScripts.Upgrades.UpgradeId, GameScripts.Upgrades.UpgradeConfig>)+20+v110 @ rax_v28 (System.Collections.Generic.Dictionary`2<GameScripts.Upgrades.UpgradeId, GameScripts…");
										object obj5 = 0;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v394 @ rcx_v4 (System.Collections.Generic.Dictionary`2<GameScripts.Upgrades.UpgradeId, GameScripts.Upgrades.UpgradeConfig>)+20+v110 @ rax_v28 (System.Collections.Generic.Dictionary`2<GameScripts.Upgrades.UpgradeId, GameScripts…");
										if ((nint)0 != 0)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r9_v9+58]");
											if ((nint)0 != 0)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ stack_-30+18]");
												if ((nint)0 == 0)
												{
													throw new NullReferenceException();
												}
												Dictionary<UpgradeId, UpgradeConfig> dictionary5 = dictionary;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v394 @ rcx_v4 (System.Collections.Generic.Dictionary`2<GameScripts.Upgrades.UpgradeId, GameScripts.Upgrades.UpgradeConfig>)+18]");
												if ((nint)dictionary5 >= 0)
												{
													throw new IndexOutOfRangeException();
												}
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v394 @ rcx_v4 (System.Collections.Generic.Dictionary`2<GameScripts.Upgrades.UpgradeId, GameScripts.Upgrades.UpgradeConfig>)+20+v110 @ rax_v28 (System.Collections.Generic.Dictionary`2<GameScripts.Upgrades.UpgradeId, GameScripts…");
												obj5 = 0;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v394 @ rcx_v4 (System.Collections.Generic.Dictionary`2<GameScripts.Upgrades.UpgradeId, GameScripts.Upgrades.UpgradeConfig>)+20+v110 @ rax_v28 (System.Collections.Generic.Dictionary`2<GameScripts.Upgrades.UpgradeId, GameScripts…");
												if ((nint)0 == 0)
												{
													throw new NullReferenceException();
												}
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r9_v9+59]");
												if ((nint)0 == 0)
												{
													num++;
												}
											}
											dictionary = (Dictionary<UpgradeId, UpgradeConfig>)(dictionary + 1);
											continue;
										}
										throw new NullReferenceException();
									}
									throw new IndexOutOfRangeException();
								}
								throw new NullReferenceException();
							}
							continue;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
						return num;
					}
					throw new NullReferenceException();
				}
			}
		}
		throw new NullReferenceException();
	}

	public DemoEndPopup()
	{
		LocalizedString localizedString = new LocalizedString();
		countLineFormat = localizedString;
		upgradesLineFormat = new LocalizedString();
		base._002Ector();
	}
}
