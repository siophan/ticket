using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Upgrades;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Upgrades;

public class UpgradeRootNodeView : MonoBehaviour, IInjectable, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
	private Image icon;

	private TMP_Text label;

	private CanvasGroup hoverGlow;

	private float hoverDuration = 0.12f;

	private IInputService inputService;

	private RectTransform rectTransform;

	private Tween hover;

	private UpgradeCardConfig root;

	private bool isHovered;

	private bool isPointerOver;

	private bool isSelected;

	private Action<UpgradeRootNodeView> m_OnHoverStarted;

	private Action<UpgradeRootNodeView> m_OnHoverEnded;

	public RectTransform RectTransform
	{
		get
		{
			if ((bool)rectTransform)
			{
				return rectTransform;
			}
			Transform transform = base.transform;
			bool flag = (object)transform == null;
			RectTransform result = null;
			if (!flag)
			{
				bool flag2 = (object)transform.GetType() != typeof(RectTransform);
				Transform transform2 = null;
				if (!flag2)
				{
					transform2 = transform;
				}
				bool flag3 = (object)transform2 == null;
				result = (RectTransform)transform2;
				if (flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
					RectTransform result2 = default;
					return result2;
				}
			}
			rectTransform = result;
			return result;
		}
	}

	public event Action<UpgradeRootNodeView> OnHoverStarted
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnHoverStarted;
			Action<UpgradeRootNodeView> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<UpgradeRootNodeView> onHoverStarted;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onHoverStarted = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<UpgradeRootNodeView>);
					onHoverStarted = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnHoverStarted;
				Delegate obj3;
				if ((object)obj == this.m_OnHoverStarted)
				{
					this.m_OnHoverStarted = onHoverStarted;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnHoverStarted;
				}
				object obj4 = this + 104;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnHoverStarted;
			Action<UpgradeRootNodeView> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<UpgradeRootNodeView> onHoverStarted;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onHoverStarted = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<UpgradeRootNodeView>);
					onHoverStarted = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnHoverStarted;
				Delegate obj3;
				if ((object)obj == this.m_OnHoverStarted)
				{
					this.m_OnHoverStarted = onHoverStarted;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnHoverStarted;
				}
				object obj4 = this + 104;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public event Action<UpgradeRootNodeView> OnHoverEnded
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnHoverEnded;
			Action<UpgradeRootNodeView> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<UpgradeRootNodeView> onHoverEnded;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onHoverEnded = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<UpgradeRootNodeView>);
					onHoverEnded = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnHoverEnded;
				Delegate obj3;
				if ((object)obj == this.m_OnHoverEnded)
				{
					this.m_OnHoverEnded = onHoverEnded;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnHoverEnded;
				}
				object obj4 = this + 112;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnHoverEnded;
			Action<UpgradeRootNodeView> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<UpgradeRootNodeView> onHoverEnded;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onHoverEnded = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<UpgradeRootNodeView>);
					onHoverEnded = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnHoverEnded;
				Delegate obj3;
				if ((object)obj == this.m_OnHoverEnded)
				{
					this.m_OnHoverEnded = onHoverEnded;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnHoverEnded;
				}
				object obj4 = this + 112;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Construct(IConfigsProvider configsProvider, IInputService inputService)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00d0: Expected Obj, but got I
		//IL_0125: Expected Obj, but got I
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.inputService = inputService;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ r8_v7+v107 @ rax_v17*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ r8_v7+8+v162 @ rdx_v13*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rbx_v3 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v163 @ rax_v5+8]");
		UpgradesConfig config = ((IConfigsProvider)0).GetConfig<UpgradesConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v178 @ rax_v6 (GameScripts.Upgrades.UpgradesConfig)+8] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v7+20]");
		root = (UpgradeCardConfig)0;
		ShowPictureAndName();
		Action<Locale> value = ShowNameInLanguage;
		LocalizationSettings.SelectedLocaleChanged += value;
	}

	private void OnDestroy()
	{
		Action<Locale> value = ShowNameInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
	}

	private void ShowPictureAndName()
	{
		//IL_008d: Expected Obj, but got I
		//IL_00b0: Expected I, but got Obj
		//IL_00c0: Expected Obj, but got I
		//IL_00d0: Expected Obj, but got I
		while (true)
		{
			UpgradeCardConfig upgradeCardConfig = root;
			icon.sprite = upgradeCardConfig.Icon__BackingField;
			UpgradeCardConfig upgradeCardConfig2 = root;
			bool flag = upgradeCardConfig2.Icon__BackingField != null;
			icon.enabled = flag;
			UpgradeCardConfig upgradeCardConfig3 = root;
			TMP_Text tMP_Text = label;
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v205 @ rdx_v6 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
			object arguments = 0;
			string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(upgradeCardConfig3.Label__BackingField, (object[])arguments);
			nint num2 = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+530]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+538]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v137 @ r9_v1 (should have been resolved before IL gen)");
		}
	}

	private void ShowNameInLanguage(Locale language)
	{
		ShowPictureAndName();
	}

	private void OnEnable()
	{
		Action<ControlScheme> action = FollowHoverForScheme;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void OnDisable()
	{
		Action<ControlScheme> action = FollowHoverForScheme;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		if (hover != null)
		{
			TweenExtensions.Kill(hover);
		}
		isHovered = false;
		isSelected = false;
		hoverGlow.alpha = 0f;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		isPointerOver = true;
		FollowHover();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		isPointerOver = false;
		FollowHover();
	}

	public void OnSelect(BaseEventData eventData)
	{
		isSelected = true;
		FollowHover();
	}

	public void OnDeselect(BaseEventData eventData)
	{
		isSelected = false;
		FollowHover();
	}

	private void FollowHoverForScheme(ControlScheme scheme)
	{
		FollowHover();
	}

	private void FollowHover()
	{
		//IL_01ae: Expected Obj, but got I4
		//IL_00d7: Expected F4, but got I4
		//IL_00e0: Expected Obj, but got I4
		//IL_00f5: Expected Obj, but got I
		//IL_0105: Expected Obj, but got I
		//IL_0115: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v3+61+this @ rcx (GameScripts.UI.Windows.Upgrades.UpgradeRootNodeView)]");
		if ((nint)0 == (isHovered ? 1 : 0))
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v3+61+this @ rcx (GameScripts.UI.Windows.Upgrades.UpgradeRootNodeView)]");
		Action<UpgradeRootNodeView> action;
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v3+61+this @ rcx (GameScripts.UI.Windows.Upgrades.UpgradeRootNodeView)]");
			isHovered = false;
			if (hover != null)
			{
				TweenExtensions.Kill(hover);
			}
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(hoverGlow, 0f, hoverDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			Tween tween = default;
			hover = tween;
			action = this.m_OnHoverEnded;
			float num = 0f;
			object obj = 0;
		}
		else
		{
			isHovered = true;
			if (hover != null)
			{
				TweenExtensions.Kill(hover);
			}
			TweenerCore<float, float, FloatOptions> tweenerCore2 = DOTweenModuleUI.DOFade(hoverGlow, 1f, hoverDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			Tween tween2 = default;
			hover = tween2;
			action = this.m_OnHoverStarted;
			float num = 1f;
			object obj = 0;
		}
		if (action != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rcx_v5 (System.Action`1<GameScripts.UI.Windows.Upgrades.UpgradeRootNodeView>)+18]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rcx_v5 (System.Action`1<GameScripts.UI.Windows.Upgrades.UpgradeRootNodeView>)+28]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rcx_v5 (System.Action`1<GameScripts.UI.Windows.Upgrades.UpgradeRootNodeView>)+40]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v110 @ rax_v7 (should have been resolved before IL gen)");
		}
	}

	private void StartHover()
	{
		isHovered = true;
		if (hover != null)
		{
			TweenExtensions.Kill(hover);
		}
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(hoverGlow, 1f, hoverDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Tween tween = default;
		hover = tween;
		Action<UpgradeRootNodeView> onHoverStarted = this.m_OnHoverStarted;
		if (this.m_OnHoverStarted != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v35 @ rcx_v5 (System.Action`1<GameScripts.UI.Windows.Upgrades.UpgradeRootNodeView>)+18] (should have been resolved before IL gen)");
		}
	}

	private void EndHover()
	{
		isHovered = false;
		if (hover != null)
		{
			TweenExtensions.Kill(hover);
		}
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(hoverGlow, 0f, hoverDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Tween tween = default;
		hover = tween;
		Action<UpgradeRootNodeView> onHoverEnded = this.m_OnHoverEnded;
		if (this.m_OnHoverEnded != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v35 @ rcx_v5 (System.Action`1<GameScripts.UI.Windows.Upgrades.UpgradeRootNodeView>)+18] (should have been resolved before IL gen)");
		}
	}

	private void FadeHoverGlow(float alpha)
	{
		if (hover != null)
		{
			TweenExtensions.Kill(hover);
		}
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(hoverGlow, alpha, hoverDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Tween tween = default;
		hover = tween;
	}
}
