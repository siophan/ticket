using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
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

public class UpgradeNodeView : MonoBehaviour, IInjectable, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
	[Serializable]
	private class NodeLook
	{
		private Color Fill__BackingField;

		private Color Sheen__BackingField;

		private Color Rim__BackingField;

		private Color Inset__BackingField;

		private Color Icon__BackingField;

		private Color Label__BackingField;

		private float WindowAlpha__BackingField;

		private float CheckAlpha__BackingField;

		private float LockAlpha__BackingField;

		private float BadgeAlpha__BackingField = 1f;

		public unsafe Color Fill
		{
			get
			{
				//IL_000f: Expected F4, but got VT
				//IL_000a: Expected native int or pointer, but got VT
				Color color = default;
				((Color*)(nint)color)->r = (float)Fill__BackingField;
				return color;
			}
			private set
			{
				//IL_000f: Expected VT, but got F4
				Fill__BackingField = (Color)value.r;
			}
		}

		public unsafe Color Sheen
		{
			get
			{
				//IL_000f: Expected F4, but got VT
				//IL_000a: Expected native int or pointer, but got VT
				Color color = default;
				((Color*)(nint)color)->r = (float)Sheen__BackingField;
				return color;
			}
			private set
			{
				//IL_000f: Expected VT, but got F4
				Sheen__BackingField = (Color)value.r;
			}
		}

		public unsafe Color Rim
		{
			get
			{
				//IL_000f: Expected F4, but got VT
				//IL_000a: Expected native int or pointer, but got VT
				Color color = default;
				((Color*)(nint)color)->r = (float)Rim__BackingField;
				return color;
			}
			private set
			{
				//IL_000f: Expected VT, but got F4
				Rim__BackingField = (Color)value.r;
			}
		}

		public unsafe Color Inset
		{
			get
			{
				//IL_000f: Expected F4, but got VT
				//IL_000a: Expected native int or pointer, but got VT
				Color color = default;
				((Color*)(nint)color)->r = (float)Inset__BackingField;
				return color;
			}
			private set
			{
				//IL_000f: Expected VT, but got F4
				Inset__BackingField = (Color)value.r;
			}
		}

		public unsafe Color Icon
		{
			get
			{
				//IL_000f: Expected F4, but got VT
				//IL_000a: Expected native int or pointer, but got VT
				Color color = default;
				((Color*)(nint)color)->r = (float)Icon__BackingField;
				return color;
			}
			private set
			{
				//IL_000f: Expected VT, but got F4
				Icon__BackingField = (Color)value.r;
			}
		}

		public unsafe Color Label
		{
			get
			{
				//IL_000f: Expected F4, but got VT
				//IL_000a: Expected native int or pointer, but got VT
				Color color = default;
				((Color*)(nint)color)->r = (float)Label__BackingField;
				return color;
			}
			private set
			{
				//IL_000f: Expected VT, but got F4
				Label__BackingField = (Color)value.r;
			}
		}

		public float WindowAlpha
		{
			get
			{
				return WindowAlpha__BackingField;
			}
			private set
			{
				WindowAlpha__BackingField = value;
			}
		}

		public float CheckAlpha
		{
			get
			{
				return CheckAlpha__BackingField;
			}
			private set
			{
				CheckAlpha__BackingField = value;
			}
		}

		public float LockAlpha
		{
			get
			{
				return LockAlpha__BackingField;
			}
			private set
			{
				LockAlpha__BackingField = value;
			}
		}

		public float BadgeAlpha
		{
			get
			{
				return BadgeAlpha__BackingField;
			}
			private set
			{
				BadgeAlpha__BackingField = value;
			}
		}

		public NodeLook()
		{
			//IL_001d: Expected VT, but got I
			//IL_0028: Expected VT, but got I4
			//IL_003a: Expected VT, but got I
			//IL_004c: Expected VT, but got I
			//IL_005e: Expected VT, but got I
			//IL_0070: Expected VT, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
			Fill__BackingField = (Color)0;
			Sheen__BackingField = (Color)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
			Rim__BackingField = (Color)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
			Inset__BackingField = (Color)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
			Icon__BackingField = (Color)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
			Label__BackingField = (Color)0;
			base._002Ector();
		}
	}

	private UpgradeRank Rank__BackingField;

	private Image icon;

	private TMP_Text label;

	private CanvasGroup window;

	private CanvasGroup check;

	private CanvasGroup lockMark;

	private TMP_Text priceLabel;

	private CanvasGroup priceBadge;

	private Graphic fill;

	private Graphic sheen;

	private Graphic rim;

	private Graphic inset;

	private CanvasGroup hoverGlow;

	private ulong shortPriceFrom;

	private Color priceColor;

	private Color shortPriceColor;

	private float affordableGlow;

	private NodeLook ownedLook;

	private NodeLook onSaleLook;

	private NodeLook outOfReachLook;

	private NodeLook fullGameLook;

	private float lookDuration;

	private float hoverDuration;

	private float purchasePunch;

	private float refusalShake;

	private IUpgradesService upgradesService;

	private IInputService inputService;

	private RectTransform rectTransform;

	private Selectable selectable;

	private Navigation releasedNavigation;

	private Sequence lookChange;

	private Tween hover;

	private Tween motion;

	private bool isRefreshed;

	private bool isHovered;

	private bool isPointerOver;

	private bool isSelected;

	private bool isFocusHeld;

	private UpgradeRankState State__BackingField;

	private bool IsAffordableOnSale__BackingField;

	private UpgradeRankConfig Config__BackingField;

	private Action<UpgradeNodeView> m_OnHoverStarted;

	private Action<UpgradeNodeView> m_OnHoverEnded;

	public UpgradeRank Rank
	{
		get
		{
			return Rank__BackingField;
		}
		private set
		{
			Rank__BackingField = value;
		}
	}

	public UpgradeRankState State
	{
		get
		{
			return State__BackingField;
		}
		private set
		{
			State__BackingField = value;
		}
	}

	public bool IsAffordableOnSale
	{
		get
		{
			return IsAffordableOnSale__BackingField;
		}
		private set
		{
			IsAffordableOnSale__BackingField = value;
		}
	}

	public UpgradeRankConfig Config
	{
		get
		{
			return Config__BackingField;
		}
		private set
		{
			Config__BackingField = value;
		}
	}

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

	private Selectable Selectable
	{
		get
		{
			if ((bool)selectable)
			{
				return selectable;
			}
			return selectable = GetComponent<Selectable>();
		}
	}

	private float RestingGlow
	{
		get
		{
			//IL_002c: Expected F4, but got I4
			if (IsAffordableOnSale__BackingField)
			{
				return affordableGlow;
			}
			return 0f;
		}
	}

	public event Action<UpgradeNodeView> OnHoverStarted
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnHoverStarted;
			Action<UpgradeNodeView> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<UpgradeNodeView> onHoverStarted;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onHoverStarted = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<UpgradeNodeView>);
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
				object obj4 = this + 352;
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
			Action<UpgradeNodeView> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<UpgradeNodeView> onHoverStarted;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onHoverStarted = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<UpgradeNodeView>);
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
				object obj4 = this + 352;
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

	public event Action<UpgradeNodeView> OnHoverEnded
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnHoverEnded;
			Action<UpgradeNodeView> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<UpgradeNodeView> onHoverEnded;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onHoverEnded = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<UpgradeNodeView>);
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
				object obj4 = this + 360;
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
			Action<UpgradeNodeView> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<UpgradeNodeView> onHoverEnded;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onHoverEnded = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<UpgradeNodeView>);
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
				object obj4 = this + 360;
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

	private void Construct(IUpgradesService upgradesService, IInputService inputService, IConfigsProvider configsProvider)
	{
		//IL_0075: Expected I, but got Obj
		this.upgradesService = upgradesService;
		this.inputService = inputService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		UpgradesConfig upgradesConfig = default;
		UpgradeRankConfig rank = upgradesConfig.GetRank(Rank__BackingField);
		Config__BackingField = rank;
		ShowPictureOrName();
		UpgradeRankConfig upgradeRankConfig = Config__BackingField;
		TMP_Text tMP_Text = priceLabel;
		string shortPrice = GetShortPrice(upgradeRankConfig.Price__BackingField);
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v147 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		Action<Locale> value = ShowInLanguage;
		LocalizationSettings.SelectedLocaleChanged += value;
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
		if (motion != null)
		{
			TweenExtensions.Complete(motion);
			motion = null;
		}
	}

	private void OnDestroy()
	{
		Action<Locale> value = ShowInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
		if (lookChange != null)
		{
			TweenExtensions.Kill(lookChange);
		}
		if (motion != null)
		{
			TweenExtensions.Kill(motion);
		}
	}

	public unsafe void HoldFocus()
	{
		//IL_0081: Expected VT, but got Ref
		if (!isFocusHeld)
		{
			isFocusHeld = true;
			Selectable selectable = Selectable;
			releasedNavigation = selectable.m_Navigation;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rax_v2 (UnityEngine.UI.Selectable)+38]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ rax_v2 (UnityEngine.UI.Selectable)+48]");
			_ = 0;
			Selectable selectable2 = Selectable;
			object obj = default;
			selectable2.navigation = (Navigation)(&obj);
		}
	}

	public unsafe void ReleaseFocus()
	{
		//IL_0046: Expected VT, but got Ref
		if (isFocusHeld)
		{
			isFocusHeld = false;
			Selectable selectable = Selectable;
			object obj = default;
			selectable.navigation = (Navigation)(&obj);
		}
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
		//IL_01c8: Expected Obj, but got I4
		//IL_009b: Expected F4, but got I4
		//IL_010f: Expected Obj, but got I
		//IL_011f: Expected Obj, but got I
		//IL_012f: Expected Obj, but got I
		//IL_00fa: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v3+14A+this @ rcx (GameScripts.UI.Windows.Upgrades.UpgradeNodeView)]");
		if ((nint)0 == (isHovered ? 1 : 0))
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v3+14A+this @ rcx (GameScripts.UI.Windows.Upgrades.UpgradeNodeView)]");
		Action<UpgradeNodeView> action;
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v3+14A+this @ rcx (GameScripts.UI.Windows.Upgrades.UpgradeNodeView)]");
			isHovered = false;
			bool flag = IsAffordableOnSale__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v3+14A+this @ rcx (GameScripts.UI.Windows.Upgrades.UpgradeNodeView)]");
			float endValue = (((nint)(flag ? 1 : 0) == 0) ? 0f : affordableGlow);
			if (hover != null)
			{
				TweenExtensions.Kill(hover);
			}
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(hoverGlow, endValue, hoverDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			Tween tween = default;
			hover = tween;
			action = this.m_OnHoverEnded;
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
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rcx_v5 (System.Action`1<GameScripts.UI.Windows.Upgrades.UpgradeNodeView>)+18]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rcx_v5 (System.Action`1<GameScripts.UI.Windows.Upgrades.UpgradeNodeView>)+28]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rcx_v5 (System.Action`1<GameScripts.UI.Windows.Upgrades.UpgradeNodeView>)+40]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v117 @ rax_v7 (should have been resolved before IL gen)");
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
		Action<UpgradeNodeView> onHoverStarted = this.m_OnHoverStarted;
		if (this.m_OnHoverStarted != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v35 @ rcx_v5 (System.Action`1<GameScripts.UI.Windows.Upgrades.UpgradeNodeView>)+18] (should have been resolved before IL gen)");
		}
	}

	private void EndHover()
	{
		//IL_0042: Expected F4, but got I4
		bool flag = !IsAffordableOnSale__BackingField;
		isHovered = false;
		float endValue = (flag ? 0f : affordableGlow);
		if (hover != null)
		{
			TweenExtensions.Kill(hover);
		}
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(hoverGlow, endValue, hoverDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Tween tween = default;
		hover = tween;
		Action<UpgradeNodeView> onHoverEnded = this.m_OnHoverEnded;
		if (this.m_OnHoverEnded != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v50 @ rcx_v5 (System.Action`1<GameScripts.UI.Windows.Upgrades.UpgradeNodeView>)+18] (should have been resolved before IL gen)");
		}
	}

	public unsafe void Refresh()
	{
		//IL_0046: Expected Obj, but got I4
		//IL_019e: Expected Obj, but got I4
		//IL_00d0: Expected Obj, but got I4
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected Obj, but got Unknown
		//IL_029b: Expected VT, but got Ref
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected Obj, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
		bool flag = !isRefreshed;
		bool flag2 = false;
		UpgradeRankState upgradeRankState = default;
		if (!flag)
		{
			object obj = upgradeRankState - State__BackingField;
			bool flag3 = obj == null;
			flag2 = !flag3;
		}
		State__BackingField = upgradeRankState;
		bool flag4 = default;
		if (upgradeRankState != UpgradeRankState.OnSale)
		{
			flag4 = false;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
		}
		IsAffordableOnSale__BackingField = flag4;
		isRefreshed = true;
		NodeLook look;
		if (!flag2)
		{
			bool flag5 = upgradeRankState == UpgradeRankState.Owned;
			if (!flag5)
			{
				object obj2 = upgradeRankState - 1;
				if (!flag5)
				{
					object obj3 = obj2 - 1;
					if (!flag5)
					{
						object obj4 = obj3 - 1;
						if (!flag5 && (nint)obj4 == 1)
						{
							look = fullGameLook;
							goto IL_02e5;
						}
					}
					look = outOfReachLook;
				}
				else
				{
					look = onSaleLook;
				}
			}
			else
			{
				look = ownedLook;
			}
			goto IL_02e5;
		}
		bool flag6 = upgradeRankState == UpgradeRankState.Owned;
		NodeLook look2;
		if (!flag6)
		{
			object obj5 = upgradeRankState - 1;
			if (!flag6)
			{
				object obj6 = obj5 - 1;
				if (!flag6)
				{
					object obj7 = obj6 - 1;
					if (!flag6 && (nint)obj7 == 1)
					{
						look2 = fullGameLook;
						goto IL_02fa;
					}
				}
				look2 = outOfReachLook;
			}
			else
			{
				look2 = onSaleLook;
			}
		}
		else
		{
			look2 = ownedLook;
		}
		goto IL_02fa;
		IL_02fa:
		ChangeLook(look2);
		ShowAffordability();
		if (upgradeRankState == UpgradeRankState.Owned)
		{
			if (motion != null)
			{
				TweenExtensions.Complete(motion);
				motion = null;
			}
			RectTransform target = RectTransform;
			object obj8 = default;
			float elasticity = default;
			Tweener tweener = ShortcutExtensions.DOPunchScale(target, (Vector3)(&obj8), 0.35f, 6, elasticity);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			Tween tween = default;
			motion = tween;
		}
		return;
		IL_02e5:
		ShowLookNow(look);
		ShowAffordability();
	}

	public void RefreshAffordability()
	{
		bool flag = default;
		if (State__BackingField != UpgradeRankState.OnSale)
		{
			flag = false;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
		}
		if (isRefreshed && flag != IsAffordableOnSale__BackingField)
		{
			IsAffordableOnSale__BackingField = flag;
			ShowAffordability();
		}
	}

	private void ShowAffordability()
	{
		//IL_0074: Expected I, but got Obj
		TMP_Text tMP_Text = priceLabel;
		if (State__BackingField == UpgradeRankState.OnSale && !IsAffordableOnSale__BackingField)
		{
			Color color = shortPriceColor;
		}
		else
		{
			Color color = priceColor;
		}
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v62 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		if (!isHovered)
		{
			if (IsAffordableOnSale__BackingField)
			{
				FadeHoverGlow(affordableGlow);
			}
			else
			{
				FadeHoverGlow(0f);
			}
		}
	}

	private void ShowPictureOrName()
	{
		//IL_008d: Expected Obj, but got I
		//IL_00b0: Expected I, but got Obj
		UpgradeRankConfig upgradeRankConfig = Config__BackingField;
		bool flag = ((UpgradeCardConfig)upgradeRankConfig).Icon__BackingField != null;
		UpgradeRankConfig upgradeRankConfig2 = Config__BackingField;
		icon.sprite = ((UpgradeCardConfig)upgradeRankConfig2).Icon__BackingField;
		icon.enabled = flag;
		UpgradeRankConfig upgradeRankConfig3 = Config__BackingField;
		TMP_Text tMP_Text = label;
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ rdx_v6 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
		object arguments = 0;
		string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(((UpgradeCardConfig)upgradeRankConfig3).Label__BackingField, (object[])arguments);
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v235 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		bool flag2 = (byte)((flag ? 1u : 0u) ^ 1u) != 0;
		label.enabled = flag2;
	}

	private void ShowInLanguage(Locale language)
	{
		//IL_003f: Expected I, but got Obj
		//IL_004f: Expected Obj, but got I
		//IL_005f: Expected Obj, but got I
		ShowPictureOrName();
		UpgradeRankConfig upgradeRankConfig = Config__BackingField;
		TMP_Text tMP_Text = priceLabel;
		string shortPrice = GetShortPrice(upgradeRankConfig.Price__BackingField);
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+538]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v58 @ r9_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void PlayRefusal()
	{
		if (motion != null)
		{
			TweenExtensions.Complete(motion);
			motion = null;
		}
		RectTransform target = RectTransform;
		Vector2 punch = default;
		float elasticity = default;
		bool snapping = default;
		Tweener tweener = DOTweenModuleUI.DOPunchAnchorPos(target, punch, 0.3f, 14, elasticity, snapping);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Tween tween = default;
		motion = tween;
	}

	private NodeLook GetLook(UpgradeRankState state)
	{
		//IL_002b: Expected Obj, but got I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		bool flag = state == UpgradeRankState.Owned;
		if (!flag)
		{
			object obj = state - 1;
			if (!flag)
			{
				object obj2 = obj - 1;
				if (!flag)
				{
					object obj3 = obj2 - 1;
					if (!flag && (nint)obj3 == 1)
					{
						return fullGameLook;
					}
				}
				return outOfReachLook;
			}
			return onSaleLook;
		}
		return ownedLook;
	}

	private void ShowLookNow(NodeLook look)
	{
		//IL_004b: Expected I, but got Obj
		//IL_006c: Expected I, but got Obj
		//IL_008d: Expected I, but got Obj
		//IL_00ae: Expected I, but got Obj
		//IL_00cf: Expected I, but got Obj
		//IL_00f0: Expected I, but got Obj
		if (lookChange != null)
		{
			TweenExtensions.Kill(lookChange);
		}
		Graphic graphic = fill;
		nint num = (nint)graphic;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v236 @ r8_v3 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
		Graphic graphic2 = sheen;
		nint num2 = (nint)graphic2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v238 @ r8_v5 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
		Graphic graphic3 = rim;
		nint num3 = (nint)graphic3;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v264 @ r8_v7 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
		Graphic graphic4 = inset;
		nint num4 = (nint)graphic4;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v266 @ r8_v9 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
		Image image = icon;
		nint num5 = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v268 @ r8_v11 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
		TMP_Text tMP_Text = label;
		nint num6 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v270 @ r8_v13 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		window.alpha = look.WindowAlpha__BackingField;
		check.alpha = look.CheckAlpha__BackingField;
		GameObject gameObject = lockMark.gameObject;
		gameObject.SetActive(value: true);
		lockMark.alpha = look.LockAlpha__BackingField;
		priceBadge.alpha = look.BadgeAlpha__BackingField;
	}

	private unsafe void ChangeLook(NodeLook look)
	{
		//IL_0066: Expected VT, but got Ref
		//IL_0096: Expected VT, but got Ref
		//IL_00c6: Expected VT, but got Ref
		//IL_00f6: Expected VT, but got Ref
		//IL_0126: Expected VT, but got Ref
		//IL_0155: Expected VT, but got Ref
		if (lookChange != null)
		{
			TweenExtensions.Kill(lookChange);
		}
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Color color = default;
		TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleUI.DOColor(fill, (Color)(&color), lookDuration);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Join(s2, t);
		TweenerCore<Color, Color, ColorOptions> t2 = DOTweenModuleUI.DOColor(sheen, (Color)(&color), lookDuration);
		Sequence s3 = TweenSettingsExtensions.Join(s, t2);
		TweenerCore<Color, Color, ColorOptions> t3 = DOTweenModuleUI.DOColor(rim, (Color)(&color), lookDuration);
		Sequence s4 = TweenSettingsExtensions.Join(s3, t3);
		TweenerCore<Color, Color, ColorOptions> t4 = DOTweenModuleUI.DOColor(inset, (Color)(&color), lookDuration);
		Sequence s5 = TweenSettingsExtensions.Join(s4, t4);
		TweenerCore<Color, Color, ColorOptions> t5 = DOTweenModuleUI.DOColor(icon, (Color)(&color), lookDuration);
		Sequence s6 = TweenSettingsExtensions.Join(s5, t5);
		TweenerCore<Color, Color, ColorOptions> t6 = ShortcutExtensionsTMPText.DOColor(label, (Color)(&color), lookDuration);
		Sequence s7 = TweenSettingsExtensions.Join(s6, t6);
		TweenerCore<float, float, FloatOptions> t7 = DOTweenModuleUI.DOFade(window, look.WindowAlpha__BackingField, lookDuration);
		Sequence s8 = TweenSettingsExtensions.Join(s7, t7);
		TweenerCore<float, float, FloatOptions> t8 = DOTweenModuleUI.DOFade(check, look.CheckAlpha__BackingField, lookDuration);
		Sequence s9 = TweenSettingsExtensions.Join(s8, t8);
		TweenerCore<float, float, FloatOptions> t9 = DOTweenModuleUI.DOFade(lockMark, look.LockAlpha__BackingField, lookDuration);
		Sequence s10 = TweenSettingsExtensions.Join(s9, t9);
		TweenerCore<float, float, FloatOptions> t10 = DOTweenModuleUI.DOFade(priceBadge, look.BadgeAlpha__BackingField, lookDuration);
		Sequence sequence2 = TweenSettingsExtensions.Join(s10, t10);
		lookChange = sequence2;
	}

	private unsafe void PunchOnPurchase()
	{
		//IL_005b: Expected VT, but got Ref
		if (motion != null)
		{
			TweenExtensions.Complete(motion);
			motion = null;
		}
		RectTransform target = RectTransform;
		object obj = default;
		float elasticity = default;
		Tweener tweener = ShortcutExtensions.DOPunchScale(target, (Vector3)(&obj), 0.35f, 6, elasticity);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Tween tween = default;
		motion = tween;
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

	private void CompleteMotion()
	{
		if (motion != null)
		{
			TweenExtensions.Complete(motion);
			motion = null;
		}
	}

	private string GetShortPrice(Price price)
	{
		//IL_0089: Expected I, but got Obj
		//IL_0099: Expected Obj, but got I
		if ((object)price != null)
		{
			if (!price.TryGet(CurrencyId.Bills, out var thisCurrency))
			{
				nint num = (nint)typeof(string);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v5 (Il2CppClass<System.String>)+98]");
				return (string)0;
			}
			if (thisCurrency != null)
			{
				ulong amount = thisCurrency.Amount;
				return TextExtensions.GetNumberWithAbbreviation(amount, shortPriceFrom);
			}
		}
		return (string)(object)new NullReferenceException();
	}

	public UpgradeNodeView()
	{
		//IL_022e: Expected VT, but got I
		//IL_0239: Expected I8, but got I4
		//IL_024b: Expected VT, but got I
		//IL_0274: Expected VT, but got I
		//IL_0290: Expected VT, but got I4
		//IL_02a5: Expected VT, but got I
		//IL_02ba: Expected VT, but got I
		//IL_02cf: Expected VT, but got I
		//IL_02e4: Expected VT, but got I
		//IL_0023: Expected VT, but got I
		//IL_003f: Expected VT, but got I4
		//IL_0054: Expected VT, but got I
		//IL_0069: Expected VT, but got I
		//IL_007e: Expected VT, but got I
		//IL_0093: Expected VT, but got I
		//IL_00c6: Expected VT, but got I
		//IL_00e2: Expected VT, but got I4
		//IL_00f7: Expected VT, but got I
		//IL_010c: Expected VT, but got I
		//IL_0121: Expected VT, but got I
		//IL_0136: Expected VT, but got I
		//IL_0164: Expected VT, but got I
		//IL_0180: Expected VT, but got I4
		//IL_0195: Expected VT, but got I
		//IL_01aa: Expected VT, but got I
		//IL_01bf: Expected VT, but got I
		//IL_01d4: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		priceColor = (Color)0;
		shortPriceFrom = 1000uL;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C30]");
		shortPriceColor = (Color)0;
		affordableGlow = 0.75f;
		NodeLook nodeLook = new NodeLook();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook.Fill__BackingField = (Color)0;
		nodeLook.BadgeAlpha__BackingField = 1f;
		nodeLook.Sheen__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook.Rim__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook.Inset__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook.Icon__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook.Label__BackingField = (Color)0;
		ownedLook = nodeLook;
		NodeLook nodeLook2 = new NodeLook();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook2.Fill__BackingField = (Color)0;
		nodeLook2.BadgeAlpha__BackingField = 1f;
		nodeLook2.Sheen__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook2.Rim__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook2.Inset__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook2.Icon__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook2.Label__BackingField = (Color)0;
		onSaleLook = nodeLook2;
		NodeLook nodeLook3 = new NodeLook();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook3.Fill__BackingField = (Color)0;
		nodeLook3.BadgeAlpha__BackingField = 1f;
		nodeLook3.Sheen__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook3.Rim__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook3.Inset__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook3.Icon__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook3.Label__BackingField = (Color)0;
		outOfReachLook = nodeLook3;
		NodeLook nodeLook4 = new NodeLook();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook4.Fill__BackingField = (Color)0;
		nodeLook4.BadgeAlpha__BackingField = 1f;
		nodeLook4.Sheen__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook4.Rim__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook4.Inset__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook4.Icon__BackingField = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		nodeLook4.Label__BackingField = (Color)0;
		fullGameLook = nodeLook4;
		lookDuration = 0.25f;
		hoverDuration = 0.12f;
		purchasePunch = 0.18f;
		refusalShake = 5f;
		base._002Ector();
	}
}
