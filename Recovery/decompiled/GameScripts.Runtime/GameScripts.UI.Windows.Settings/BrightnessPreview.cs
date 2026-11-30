using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.GraphicsSettingsService;
using GameScripts.Services.SettingsService;
using GameScripts.UI.Common;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Settings;

public class BrightnessPreview : UIPanel, IInjectable
{
	private static readonly int ExponentId;

	private RectTransform card;

	private Image still;

	private RectTransform row;

	private RectTransform viewport;

	private float gap = 8f;

	private float hideDelay = 0.6f;

	private readonly Vector3[] corners = new Vector3[4];

	private ISettingsService settingsService;

	private IGraphicsSettingsService graphicsSettingsService;

	private Material stillMaterial;

	private Tween hiding;

	private void Construct(ISettingsService settingsService, IGraphicsSettingsService graphicsSettingsService)
	{
		this.settingsService = settingsService;
		this.graphicsSettingsService = graphicsSettingsService;
	}

	private void Start()
	{
		//IL_000d: Expected I, but got Obj
		//IL_004b: Expected I, but got Obj
		Image image = still;
		nint num = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v46 @ rdx_v2 (Il2CppClass<UnityEngine.UI.Image>)+330] (should have been resolved before IL gen)");
		Material source = default;
		Material material = new Material(source);
		stillMaterial = material;
		Image image2 = still;
		nint num2 = (nint)image2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v134 @ r8_v3 (Il2CppClass<UnityEngine.UI.Image>)+340] (should have been resolved before IL gen)");
		Action<SettingId> action = ShowWhileBrightnessChanges;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void OnDestroy()
	{
		if (settingsService != null)
		{
			Action<SettingId> action = ShowWhileBrightnessChanges;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
		if (hiding != null)
		{
			TweenExtensions.Kill(hiding);
		}
		UnityEngine.Object.Destroy(stillMaterial);
	}

	private void LateUpdate()
	{
		if (base.IsVisible__BackingField)
		{
			HangBesideRow();
		}
	}

	public void Show()
	{
		//IL_016d: Expected I, but got Obj
		//IL_01b9: Expected Obj, but got I
		//IL_001c: Expected I, but got Obj
		//IL_00b4: Expected I, but got Obj
		//IL_0064: Expected Obj, but got I
		//IL_006d: Expected Obj, but got I4
		//IL_00db: Expected I4, but got Obj
		//IL_00f2: Expected I, but got Obj
		//IL_0131: Expected Obj, but got I
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		nint num = (nint)typeof(BrightnessPreview);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rax_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.BrightnessPreview>)+98]");
		object obj = 0;
		IGraphicsSettingsService graphicsSettingsService = this.graphicsSettingsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
		nint num2 = (nint)graphicsSettingsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v2 (Il2CppClass<GameScripts.Services.GraphicsSettingsService.IGraphicsSettingsService>)+126]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v2 (Il2CppClass<GameScripts.Services.GraphicsSettingsService.IGraphicsSettingsService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_009c;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v2 (Il2CppClass<GameScripts.Services.GraphicsSettingsService.IGraphicsSettingsService>)+90]");
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v187 @ r8_v7+v190 @ rax_v19*8]");
			if (0 == (nint)typeof(IGraphicsSettingsService))
			{
				break;
			}
			obj3++;
			if ((nint)obj3 < num3)
			{
				continue;
			}
			goto IL_009c;
		}
		object obj5 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v187 @ r8_v7+8+v247 @ rcx_v16*8]");
		object obj6 = (nint)0 + (nint)4;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_00b9;
		IL_009c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		num3 = (nint)typeof(IGraphicsSettingsService);
		goto IL_00b9;
		IL_00b9:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v244 @ rax_v8] (should have been resolved before IL gen)");
		float value = default;
		stillMaterial.SetFloatImpl((int)obj, value);
		Image image = still;
		nint num4 = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v266 @ rdx_v6 (Il2CppClass<UnityEngine.UI.Image>)+300] (should have been resolved before IL gen)");
		HangBesideRow();
		ShowRoot();
	}

	public void Hide()
	{
		HideRoot();
	}

	private void ShowWhileBrightnessChanges(SettingId id)
	{
		if (id == SettingId.Brightness)
		{
			Show();
			if (hiding != null)
			{
				TweenExtensions.Kill(hiding);
			}
			TweenCallback callback = Hide;
			Tween tween = DOVirtual.DelayedCall(hideDelay, callback);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			GameObject gameObject = base.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
			Tween tween2 = default;
			hiding = tween2;
		}
	}

	private void PaintStill()
	{
		//IL_015b: Expected I, but got Obj
		//IL_01a7: Expected Obj, but got I
		//IL_001c: Expected I, but got Obj
		//IL_00b4: Expected I, but got Obj
		//IL_0064: Expected Obj, but got I
		//IL_006d: Expected Obj, but got I4
		//IL_00db: Expected I4, but got Obj
		//IL_00f2: Expected I, but got Obj
		//IL_011f: Expected Obj, but got I
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		nint num = (nint)typeof(BrightnessPreview);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rax_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.BrightnessPreview>)+98]");
		object obj = 0;
		IGraphicsSettingsService graphicsSettingsService = this.graphicsSettingsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
		nint num2 = (nint)graphicsSettingsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v2 (Il2CppClass<GameScripts.Services.GraphicsSettingsService.IGraphicsSettingsService>)+126]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v2 (Il2CppClass<GameScripts.Services.GraphicsSettingsService.IGraphicsSettingsService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_009c;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v2 (Il2CppClass<GameScripts.Services.GraphicsSettingsService.IGraphicsSettingsService>)+90]");
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ r8_v7+v189 @ rax_v16*8]");
			if (0 == (nint)typeof(IGraphicsSettingsService))
			{
				break;
			}
			obj3++;
			if ((nint)obj3 < num3)
			{
				continue;
			}
			goto IL_009c;
		}
		goto IL_00fc;
		IL_009c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		num3 = (nint)typeof(IGraphicsSettingsService);
		goto IL_00b9;
		IL_00b9:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v243 @ rax_v8] (should have been resolved before IL gen)");
		float value = default;
		stillMaterial.SetFloatImpl((int)obj, value);
		Image image = still;
		nint num4 = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v265 @ rdx_v6 (Il2CppClass<UnityEngine.UI.Image>)+300] (should have been resolved before IL gen)");
		goto IL_00fc;
		IL_00fc:
		object obj5 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ r8_v7+8+v246 @ rcx_v14*8]");
		object obj6 = (nint)0 + (nint)4;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_00b9;
	}

	private unsafe void HangBesideRow()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0782: Expected I, but got Obj
		//IL_00a0: Expected VT, but got I4
		//IL_00ae: Expected I, but got Obj
		//IL_00d9: Expected VT, but got I4
		//IL_00e7: Expected I, but got Obj
		//IL_07a8: Expected VT, but got I4
		//IL_07b6: Expected I, but got Obj
		//IL_0112: Expected VT, but got I4
		//IL_0120: Expected I, but got Obj
		//IL_014b: Expected Obj, but got I
		//IL_01a1: Expected Obj, but got I
		//IL_01e1: Expected VT, but got I4
		//IL_01ef: Expected I, but got Obj
		//IL_020b: Expected VT, but got Ref
		//IL_026b: Expected Obj, but got I4
		//IL_027b: Expected I, but got Obj
		//IL_02a6: Expected Obj, but got I4
		//IL_02b6: Expected I, but got Obj
		//IL_02e1: Expected Obj, but got I4
		//IL_02f1: Expected I, but got Obj
		//IL_030d: Expected VT, but got Ref
		//IL_0344: Expected Obj, but got I
		//IL_03c9: Expected Obj, but got I4
		//IL_03d9: Expected I, but got Obj
		//IL_041c: Expected Obj, but got I4
		//IL_042d: Expected VT, but got I4
		//IL_0437: Expected I, but got Obj
		//IL_0462: Expected Obj, but got I4
		//IL_0473: Expected VT, but got I4
		//IL_047d: Expected I, but got Obj
		//IL_0499: Expected VT, but got Ref
		//IL_0509: Expected Obj, but got I4
		//IL_0519: Expected I, but got Obj
		//IL_0544: Expected Obj, but got I4
		//IL_0554: Expected I, but got Obj
		//IL_0570: Expected VT, but got Ref
		//IL_05d6: Expected Obj, but got I4
		//IL_05e8: Expected I, but got Obj
		//IL_0627: Expected Obj, but got I
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Expected Obj, but got Unknown
		//IL_063e: Invalid comparison between Obj and F4
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Expected Obj, but got Unknown
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Expected Obj, but got Unknown
		//IL_07e0: Expected F4, but got I
		//IL_0817: Invalid comparison between F4 and I
		//IL_06e1: Invalid comparison between F4 and I
		//IL_0845: Expected Obj, but got I4
		//IL_0856: Expected VT, but got I4
		//IL_0860: Expected I, but got Obj
		//IL_06fc: Expected F4, but got I4
		//IL_071e: Expected VT, but got F4
		//IL_0888: Expected Obj, but got I4
		//IL_0899: Expected VT, but got I4
		//IL_08a1: Expected I, but got F4
		//IL_0755: Expected VT, but got F4
		object obj2 = default;
		object obj = (object)(&obj2);
		Transform transform = base.transform;
		bool flag = (object)row == null;
		nint num = unchecked((nint)null);
		float num5 = default;
		bool flag18;
		float num8;
		object obj5;
		float num3;
		Vector3 vector;
		if (!flag)
		{
			row.GetWorldCorners(corners);
			bool flag2 = (object)transform == null;
			Transform transform2 = null;
			if (!flag2)
			{
				bool flag3 = (object)transform.GetType() != typeof(RectTransform);
				transform2 = null;
				if (!flag3)
				{
					transform2 = transform;
				}
				bool flag4 = (object)transform2 == null;
				vector = (Vector3)0;
				num = (nint)typeof(RectTransform);
				if (flag4)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
					return;
				}
			}
			Vector3[] array = corners;
			bool flag5 = corners == null;
			vector = (Vector3)0;
			num = (nint)typeof(RectTransform);
			if (!flag5)
			{
				bool flag6 = array.Length <= 1;
				vector = (Vector3)0;
				num = (nint)typeof(RectTransform);
				if (!flag6)
				{
					bool flag7 = array.Length <= 2;
					vector = (Vector3)0;
					num = (nint)typeof(RectTransform);
					if (!flag7)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rax_v10 (UnityEngine.Vector3[])+38]");
						nint num2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rax_v10 (UnityEngine.Vector3[])+2C]");
						object obj3 = num2 + 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rax_v10 (UnityEngine.Vector3[])+38]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rax_v10 (UnityEngine.Vector3[])+2C]");
						_ = 0;
						num3 = (float)obj3 * 0.5f;
						float num4 = num5 + num5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rax_v10 (UnityEngine.Vector3[])+40]");
						nint num6 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rax_v10 (UnityEngine.Vector3[])+34]");
						object obj4 = num6 + 0;
						float num7 = num4 * 0.5f;
						num8 = (float)obj4 * 0.5f;
						bool flag8 = (object)transform2 == null;
						float num9 = num5;
						vector = (Vector3)0;
						num = (nint)typeof(RectTransform);
						if (!flag8)
						{
							vector = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 9));
							Vector3 vector2 = transform2.InverseTransformPoint(vector);
							num9 = vector2.x;
							_ = vector2.z;
							Vector3[] array2 = corners;
							_ = vector2.x;
							bool flag9 = corners == null;
							obj5 = 0;
							num3 = num5;
							num = (nint)transform2;
							if (!flag9)
							{
								bool flag10 = array2.Length <= 0;
								obj5 = 0;
								num3 = num5;
								num = (nint)transform2;
								if (!flag10)
								{
									bool flag11 = array2.Length <= 3;
									obj5 = 0;
									num3 = num5;
									num = (nint)transform2;
									if (!flag11)
									{
										vector = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 9));
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rax_v13 (UnityEngine.Vector3[])+44]");
										_ = 0;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rax_v13 (UnityEngine.Vector3[])+20]");
										_ = 0;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rax_v13 (UnityEngine.Vector3[])+4C]");
										nint num10 = 0;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rax_v13 (UnityEngine.Vector3[])+28]");
										object obj6 = num10 + 0;
										float num11 = num5 + num5;
										num8 = (float)obj6 * 0.5f;
										num7 = num11 * 0.5f;
										Vector3 vector3 = transform2.InverseTransformPoint(vector);
										num9 = vector3.x;
										_ = vector3.x;
										_ = vector3.z;
										bool flag12 = (object)viewport == null;
										obj5 = 0;
										num3 = num5;
										num = (nint)transform2;
										if (!flag12)
										{
											viewport.GetWorldCorners(corners);
											Vector3[] array3 = corners;
											bool flag13 = corners == null;
											obj5 = 0;
											num3 = num5;
											vector = (Vector3)0;
											num = (nint)corners;
											if (!flag13)
											{
												bool flag14 = array3.Length <= 0;
												obj5 = 0;
												num3 = num5;
												vector = (Vector3)0;
												num = (nint)corners;
												if (flag14)
												{
													goto IL_07c4;
												}
												vector = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 25));
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v17 (UnityEngine.Vector3[])+20]");
												_ = 0;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v17 (UnityEngine.Vector3[])+28]");
												_ = 0;
												Vector3 vector4 = transform2.InverseTransformPoint(vector);
												num9 = vector4.x;
												_ = vector4.z;
												Vector3[] array4 = corners;
												_ = vector4.x;
												bool flag15 = corners == null;
												obj5 = 0;
												num3 = num5;
												num = (nint)transform2;
												if (!flag15)
												{
													bool flag16 = array4.Length <= 2;
													obj5 = 0;
													num3 = num5;
													num = (nint)transform2;
													if (flag16)
													{
														goto IL_07c4;
													}
													vector = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 25));
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ rax_v21 (UnityEngine.Vector3[])+38]");
													_ = 0;
													Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ rax_v21 (UnityEngine.Vector3[])+40]");
													_ = 0;
													Vector3 vector5 = transform2.InverseTransformPoint(vector);
													num9 = vector5.x;
													_ = vector5.x;
													_ = vector5.z;
													bool flag17 = (object)card == null;
													obj5 = 0;
													num3 = num5;
													num = (nint)card;
													if (!flag17)
													{
														Rect rect = card.rect;
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-15]");
														nint num12 = 0;
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-25]");
														object obj7 = num12 - 0;
														object obj8 = obj7 - gap;
														if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5))
														{
															flag18 = true;
														}
														else
														{
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-5]");
															object obj9 = 0 - gap;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-35]");
															object obj10 = obj9 - 0;
															bool flag19 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10);
															flag18 = !flag19;
														}
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-29]");
														num9 = 0f;
														float num13 = num5 * 0.5f;
														float num14 = num13;
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-39]");
														float num15 = num14 + 0f;
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-29]");
														if (!(num15 > 0f))
														{
															float num16 = num5 * 0.5f;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-19]");
															float num17 = 0f - num16;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-29]");
															if (num17 > 0f)
															{
																goto IL_06f3;
															}
														}
														if (!flag18)
														{
															num8 = 1f;
															goto IL_082b;
														}
														goto IL_06f3;
													}
												}
											}
										}
										goto IL_0756;
									}
								}
								goto IL_07c4;
							}
						}
						goto IL_0756;
					}
				}
				goto IL_07c4;
			}
		}
		goto IL_0756;
		IL_07c4:
		throw new IndexOutOfRangeException();
		IL_06f3:
		num8 = 0f;
		goto IL_082b;
		IL_0756:
		throw new NullReferenceException();
		IL_082b:
		bool flag20 = (object)card == null;
		obj5 = 0;
		num3 = num5;
		vector = (Vector3)0;
		num = (nint)card;
		if (!flag20)
		{
			card.pivot = (Vector2)num5;
			float num9 = gap;
			if (flag18)
			{
			}
			bool flag21 = (object)card == null;
			obj5 = 0;
			num3 = num5;
			vector = (Vector3)0;
			num = (nint)num5;
			if (!flag21)
			{
				card.anchoredPosition = (Vector2)num5;
				return;
			}
		}
		goto IL_0756;
	}

	static BrightnessPreview()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		//IL_0039: Expected Obj, but got I4
		int num = Shader.PropertyToID("_Exponent");
		nint num2 = (nint)typeof(BrightnessPreview);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v3 (Il2CppClass<GameScripts.UI.Windows.Settings.BrightnessPreview>)+98]");
		object obj = 0;
		obj = num;
	}
}
