using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.TimeService;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Popups;

public class UIPopup : MonoBehaviour, IInjectable
{
	private CanvasGroup canvasGroup;

	private RectTransform content;

	protected CubequadButton closeButton;

	protected float animationDuration = 0.2f;

	private float scaleAnimationMultiplier = 1.1f;

	private string tweenId;

	private ITimeService timeService;

	private Vector2 contentInitialPosition;

	private bool isTimePaused;

	private bool IsOpen__BackingField;

	private bool PauseTimeOnOpen__BackingField;

	private Action m_OnOpened;

	private Action m_OnClosed;

	public bool IsOpen
	{
		get
		{
			return IsOpen__BackingField;
		}
		private set
		{
			IsOpen__BackingField = value;
		}
	}

	public Transform CloseButtonTransform
	{
		get
		{
			if ((object)closeButton != null)
			{
				Transform transform = closeButton.transform;
				if ((object)transform != null)
				{
					return transform.GetChild(0);
				}
				return (Transform)(object)new NullReferenceException();
			}
			return null;
		}
	}

	public bool PauseTimeOnOpen
	{
		get
		{
			return PauseTimeOnOpen__BackingField;
		}
		set
		{
			PauseTimeOnOpen__BackingField = value;
		}
	}

	public event Action OnOpened
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnOpened;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnOpened;
				Delegate obj4;
				if ((object)obj == this.m_OnOpened)
				{
					this.m_OnOpened = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnOpened;
				}
				object obj5 = this + 96;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnOpened;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnOpened;
				Delegate obj4;
				if ((object)obj == this.m_OnOpened)
				{
					this.m_OnOpened = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnOpened;
				}
				object obj5 = this + 96;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public event Action OnClosed
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnClosed;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnClosed;
				Delegate obj4;
				if ((object)obj == this.m_OnClosed)
				{
					this.m_OnClosed = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnClosed;
				}
				object obj5 = this + 104;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnClosed;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnClosed;
				Delegate obj4;
				if ((object)obj == this.m_OnClosed)
				{
					this.m_OnClosed = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnClosed;
				}
				object obj5 = this + 104;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Construct(ITimeService timeService)
	{
		this.timeService = timeService;
	}

	protected virtual void Awake()
	{
		//IL_0185: Expected I, but got Obj
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
		Vector2 anchoredPosition = content.anchoredPosition;
		contentInitialPosition = anchoredPosition;
		if (!IsOpen__BackingField)
		{
			IsOpen__BackingField = false;
			canvasGroup.blocksRaycasts = false;
			canvasGroup.interactable = false;
			int num = DOTween.Kill(tweenId);
			canvasGroup.alpha = 0f;
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
			Action onClosed = this.m_OnClosed;
			if (this.m_OnClosed != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v301.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			nint num2 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v310 @ rdx_v17 (Il2CppClass<GameScripts.UI.Popups.UIPopup>)+1A0] (should have been resolved before IL gen)");
		}
		if ((bool)closeButton)
		{
			Action value = Hide;
			closeButton.OnClickUp += value;
		}
	}

	private void HideUnlessOpen()
	{
		//IL_00e5: Expected I, but got Obj
		if (!IsOpen__BackingField)
		{
			IsOpen__BackingField = false;
			canvasGroup.blocksRaycasts = false;
			canvasGroup.interactable = false;
			int num = DOTween.Kill(tweenId);
			canvasGroup.alpha = 0f;
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
			Action onClosed = this.m_OnClosed;
			if (this.m_OnClosed != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v177.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			nint num2 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v186 @ rdx_v9 (Il2CppClass<GameScripts.UI.Popups.UIPopup>)+1A0] (should have been resolved before IL gen)");
		}
	}

	protected virtual void OnDestroy()
	{
		if ((bool)closeButton)
		{
			Action value = Hide;
			closeButton.OnClickUp -= value;
		}
	}

	public void Show()
	{
		//IL_020e: Expected I, but got Obj
		IsOpen__BackingField = true;
		Transform transform = base.transform;
		transform.SetAsLastSibling();
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		canvasGroup.blocksRaycasts = true;
		canvasGroup.interactable = true;
		int num = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		float duration = animationDuration * 0.5f;
		TweenerCore<float, float, FloatOptions> t = DOTweenModuleUI.DOFade(canvasGroup, 1f, duration);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		Transform target = base.transform;
		float duration2 = animationDuration * 0.5f;
		TweenerCore<Vector3, Vector3, VectorOptions> t2 = ShortcutExtensions.DOScale(target, scaleAnimationMultiplier, duration2);
		Sequence s3 = TweenSettingsExtensions.Join(s, t2);
		Transform target2 = base.transform;
		float duration3 = animationDuration * 0.5f;
		TweenerCore<Vector3, Vector3, VectorOptions> t3 = ShortcutExtensions.DOScale(target2, 1f, duration3);
		Sequence sequence2 = TweenSettingsExtensions.Append(s3, t3);
		Action onOpened = this.m_OnOpened;
		if (this.m_OnOpened != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v239.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v257 @ rdx_v17 (Il2CppClass<GameScripts.UI.Popups.UIPopup>)+190] (should have been resolved before IL gen)");
		if (PauseTimeOnOpen__BackingField)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				isTimePaused = true;
				return;
			}
		}
		isTimePaused = false;
	}

	protected virtual void OnShow()
	{
	}

	public void Hide()
	{
		//IL_00f7: Expected I, but got Obj
		IsOpen__BackingField = false;
		int num = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		TweenerCore<float, float, FloatOptions> t = DOTweenModuleUI.DOFade(canvasGroup, 0f, animationDuration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = () =>
		{
			canvasGroup.blocksRaycasts = false;
			canvasGroup.interactable = false;
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		Action onClosed = this.m_OnClosed;
		if (this.m_OnClosed != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v86.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v104 @ rdx_v8 (Il2CppClass<GameScripts.UI.Popups.UIPopup>)+1A0] (should have been resolved before IL gen)");
		if (isTimePaused)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			isTimePaused = false;
		}
	}

	protected virtual void OnHide()
	{
	}

	public void HideCloseButton()
	{
		//IL_0044: Expected I, but got Obj
		if ((bool)closeButton)
		{
			CubequadButton cubequadButton = closeButton;
			nint num = (nint)cubequadButton;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v98 @ rdx_v4 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480] (should have been resolved before IL gen)");
			CubequadButton cubequadButton2 = closeButton;
			GameObject gameObject = cubequadButton2.baseRect.gameObject;
			gameObject.SetActive(value: false);
		}
	}

	public void ShowCloseButton()
	{
		//IL_009a: Expected I, but got Obj
		if ((bool)closeButton)
		{
			GameObject gameObject = closeButton.gameObject;
			gameObject.SetActive(value: true);
			CubequadButton cubequadButton = closeButton;
			GameObject gameObject2 = cubequadButton.baseRect.gameObject;
			gameObject2.SetActive(value: true);
			CubequadButton cubequadButton2 = closeButton;
			nint num = (nint)cubequadButton2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v182 @ rdx_v8 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+470] (should have been resolved before IL gen)");
		}
	}

	public void HideNow()
	{
		//IL_00c2: Expected I, but got Obj
		//IL_00d2: Expected Obj, but got I
		//IL_00e2: Expected Obj, but got I
		IsOpen__BackingField = false;
		canvasGroup.blocksRaycasts = false;
		canvasGroup.interactable = false;
		int num = DOTween.Kill(tweenId);
		canvasGroup.alpha = 0f;
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
		Action onClosed = this.m_OnClosed;
		if (this.m_OnClosed != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v146.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v155 @ rdx_v8 (Il2CppClass<GameScripts.UI.Popups.UIPopup>)+1A0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v155 @ rdx_v8 (Il2CppClass<GameScripts.UI.Popups.UIPopup>)+1A8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v114 @ rax_v12 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private void TryPauseTime()
	{
		if (PauseTimeOnOpen__BackingField)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				isTimePaused = true;
				return;
			}
		}
		isTimePaused = false;
	}

	private void TryResumeTime()
	{
		if (isTimePaused)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			isTimePaused = false;
		}
	}

	public void ResetContentPosition()
	{
		Vector2 anchoredPosition = default;
		content.anchoredPosition = anchoredPosition;
	}

	public void SetContentPosition(Vector2 anchoredPosition)
	{
		content.anchoredPosition = anchoredPosition;
	}

	private void _003CHide_003Eb__31_0()
	{
		canvasGroup.blocksRaycasts = false;
		canvasGroup.interactable = false;
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}
}
