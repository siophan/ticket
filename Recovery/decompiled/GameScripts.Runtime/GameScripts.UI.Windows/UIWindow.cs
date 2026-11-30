using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.TimeService;
using UnityEngine;

namespace GameScripts.UI.Windows;

public abstract class UIWindow : MonoBehaviour, IInjectable
{
	private CanvasGroup canvasGroup;

	private const float AnimationTime = 0.3f;

	private ITimeService timeService;

	private RectTransform rectTransform;

	private Tween animationsTween;

	private bool IsOpen__BackingField;

	private bool PauseTimeOnOpen__BackingField;

	private Action m_OnOpened;

	private Action m_OnClosed;

	private static Action<MonoBehaviour> m_OnOpenGlobal;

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

	protected virtual bool ClosesOtherWindows => true;

	private RectTransform RectTransform
	{
		get
		{
			if ((bool)rectTransform)
			{
				return rectTransform;
			}
			return rectTransform = GetComponent<RectTransform>();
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
				object obj5 = this + 72;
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
				object obj5 = this + 72;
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
				object obj5 = this + 80;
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
				object obj5 = this + 80;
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

	public static event Action<MonoBehaviour> OnOpenGlobal
	{
		add
		{
			//IL_00ea: Expected I, but got Obj
			//IL_00fa: Expected Obj, but got I
			//IL_000e: Expected Obj, but got I4
			//IL_0050: Expected I, but got Obj
			//IL_0060: Expected Obj, but got I
			nint num = (nint)typeof(UIWindow);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v2 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+98]");
			object obj = 0;
			Delegate obj2 = (Delegate)obj;
			object obj5 = default;
			while (true)
			{
				Delegate obj3 = Delegate.Combine(obj2, value);
				object obj4;
				if ((object)obj3 == null)
				{
					obj4 = 0;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = obj5 == null;
					obj4 = obj5;
					if (flag)
					{
						break;
					}
				}
				nint num2 = (nint)typeof(UIWindow);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rcx_v5 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+98]");
				object obj6 = 0;
				bool flag2 = obj2 == obj6;
				Delegate obj7;
				if (obj2 == obj6)
				{
					obj6 = obj4;
					obj7 = obj2;
				}
				else
				{
					obj7 = (Delegate)obj6;
				}
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj2 = obj7;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00ea: Expected I, but got Obj
			//IL_00fa: Expected Obj, but got I
			//IL_000e: Expected Obj, but got I4
			//IL_0050: Expected I, but got Obj
			//IL_0060: Expected Obj, but got I
			nint num = (nint)typeof(UIWindow);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v2 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+98]");
			object obj = 0;
			Delegate obj2 = (Delegate)obj;
			object obj5 = default;
			while (true)
			{
				Delegate obj3 = Delegate.Remove(obj2, value);
				object obj4;
				if ((object)obj3 == null)
				{
					obj4 = 0;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = obj5 == null;
					obj4 = obj5;
					if (flag)
					{
						break;
					}
				}
				nint num2 = (nint)typeof(UIWindow);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rcx_v5 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+98]");
				object obj6 = 0;
				bool flag2 = obj2 == obj6;
				Delegate obj7;
				if (obj2 == obj6)
				{
					obj6 = obj4;
					obj7 = obj2;
				}
				else
				{
					obj7 = (Delegate)obj6;
				}
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj2 = obj7;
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
		//IL_0159: Expected I, but got Obj
		//IL_0169: Expected Obj, but got I
		//IL_0029: Expected Obj, but got I4
		//IL_006b: Expected I, but got Obj
		//IL_007b: Expected Obj, but got I
		//IL_0112: Expected I, but got Obj
		Action<MonoBehaviour> value = OnWindowOpenGlobal;
		OnOpenGlobal -= value;
		Action<MonoBehaviour> b = OnWindowOpenGlobal;
		nint num = (nint)typeof(UIWindow);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rax_v8 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+98]");
		object obj = 0;
		Delegate obj2 = (Delegate)obj;
		object obj5 = default;
		while (true)
		{
			Delegate obj3 = Delegate.Combine(obj2, b);
			object obj4;
			if ((object)obj3 == null)
			{
				obj4 = 0;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				bool flag = obj5 == null;
				obj4 = obj5;
				if (flag)
				{
					break;
				}
			}
			nint num2 = (nint)typeof(UIWindow);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ rcx_v12 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+98]");
			object obj6 = 0;
			bool flag2 = obj2 == obj6;
			Delegate obj7;
			if (obj2 == obj6)
			{
				obj6 = obj4;
				obj7 = obj2;
			}
			else
			{
				obj7 = (Delegate)obj6;
			}
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj2 = obj7;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
			if (!IsOpen__BackingField)
			{
				nint num3 = (nint)this;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v197 @ rdx_v8 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+1C0] (should have been resolved before IL gen)");
			}
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
	}

	private void OnDestroy()
	{
		Action<MonoBehaviour> value = OnWindowOpenGlobal;
		OnOpenGlobal -= value;
	}

	private void OnWindowOpenGlobal(MonoBehaviour otherWindow)
	{
		//IL_0031: Expected I, but got Obj
		//IL_0063: Expected Obj, but got I
		//IL_0073: Expected Obj, but got I
		if (otherWindow != this)
		{
			nint num = (nint)this;
			if (!IsOpen__BackingField)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ rdx_v3 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+1C0]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ rdx_v3 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+1C8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v89 @ rax_v7 (should have been resolved before IL gen)");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v69 @ rdx_v3 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+1D0] (should have been resolved before IL gen)");
		}
	}

	public unsafe virtual void OpenNow()
	{
		//IL_0089: Expected I, but got Obj
		//IL_0099: Expected Obj, but got I
		//IL_00ab: Expected VT, but got Ref
		//IL_0118: Expected I, but got Obj
		IsOpen__BackingField = true;
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		if (animationsTween != null)
		{
			TweenExtensions.Kill(animationsTween);
		}
		canvasGroup.alpha = 1f;
		RectTransform rectTransform = RectTransform;
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v156 @ rcx_v6 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj = 0;
		object obj2 = default;
		rectTransform.localScale = (Vector3)(&obj2);
		canvasGroup.interactable = true;
		canvasGroup.blocksRaycasts = true;
		Action onOpened = this.m_OnOpened;
		if (this.m_OnOpened != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v160.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		TryCloseOtherWindows();
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v171 @ rdx_v11 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+1B0] (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public unsafe virtual void OpenAnimated()
	{
		//IL_0036: Expected I, but got Obj
		//IL_0046: Expected Obj, but got I
		//IL_0055: Expected VT, but got Ref
		//IL_00ce: Expected I, but got Obj
		IsOpen__BackingField = true;
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rax_v5 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj = 0;
		object obj2 = default;
		StartAnimation(1f, (Vector3)(&obj2));
		canvasGroup.interactable = true;
		canvasGroup.blocksRaycasts = true;
		Action onOpened = this.m_OnOpened;
		if (this.m_OnOpened != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v138.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		TryCloseOtherWindows();
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v159 @ rdx_v8 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+1B0] (should have been resolved before IL gen)");
		if (PauseTimeOnOpen__BackingField)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	protected virtual void OnOpen()
	{
	}

	public unsafe virtual void CloseNow()
	{
		//IL_0061: Expected I, but got Obj
		//IL_0071: Expected Obj, but got I
		//IL_0093: Expected VT, but got Ref
		//IL_010d: Expected I, but got Obj
		if (animationsTween != null)
		{
			TweenExtensions.Kill(animationsTween);
		}
		canvasGroup.alpha = 0f;
		RectTransform rectTransform = RectTransform;
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ rcx_v5 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj = 0;
		object obj2 = default;
		float num2 = (float)obj2 * 0.9f;
		object obj3 = default;
		rectTransform.localScale = (Vector3)(&obj3);
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
		canvasGroup.interactable = false;
		Action onClosed = this.m_OnClosed;
		IsOpen__BackingField = false;
		if (this.m_OnClosed != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v189.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		nint num3 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v198 @ rdx_v10 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+1E0] (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public unsafe virtual void CloseAnimated()
	{
		//IL_000f: Expected VT, but got Ref
		//IL_0078: Expected I, but got Obj
		object obj = default;
		StartAnimation(0f, (Vector3)(&obj));
		canvasGroup.interactable = false;
		Action onClosed = this.m_OnClosed;
		IsOpen__BackingField = false;
		if (this.m_OnClosed != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v71.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v90 @ rdx_v4 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+1E0] (should have been resolved before IL gen)");
		if (PauseTimeOnOpen__BackingField)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	protected virtual void OnClose()
	{
	}

	private void CloseUnlessOpen()
	{
		//IL_0027: Expected I, but got Obj
		//IL_0037: Expected Obj, but got I
		//IL_0047: Expected Obj, but got I
		if (!IsOpen__BackingField)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+1C0]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+1C8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v1 (should have been resolved before IL gen)");
		}
	}

	private unsafe void StartAnimation(float endAlpha, Vector3 endScale)
	{
		//IL_0081: Expected VT, but got Ref
		if (animationsTween != null)
		{
			TweenExtensions.Kill(animationsTween);
		}
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		TweenerCore<float, float, FloatOptions> t = DOTweenModuleUI.DOFade(canvasGroup, endAlpha, 0.15f);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		RectTransform target = RectTransform;
		object obj = default;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(target, (Vector3)(&obj), 0.15f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		Sequence sequence2 = TweenSettingsExtensions.Join(s, t2);
		TweenCallback tweenCallback = () =>
		{
			//IL_0018: Invalid comparison between I4 and F4
			float alpha = canvasGroup.alpha;
			if (!(0f < alpha))
			{
				GameObject gameObject = base.gameObject;
				gameObject.SetActive(value: false);
			}
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		Tween tween = default;
		animationsTween = tween;
	}

	private void StopAnimation()
	{
		if (animationsTween != null)
		{
			TweenExtensions.Kill(animationsTween);
		}
	}

	private void TryCloseOtherWindows()
	{
		//IL_0088: Expected I, but got Obj
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		//IL_0058: Expected Obj, but got I
		//IL_0068: Expected Obj, but got I
		//IL_0078: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v27 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+170] (should have been resolved before IL gen)");
		object obj = default;
		if (obj != null)
		{
			nint num2 = (nint)typeof(UIWindow);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+98]");
			object obj2 = 0;
			object obj3 = obj2;
			if (obj2 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rcx_v5+18]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rcx_v5+28]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rcx_v5+40]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v68 @ rax_v6 (should have been resolved before IL gen)");
			}
		}
	}

	private void TryPauseTime()
	{
		if (PauseTimeOnOpen__BackingField)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private void TryResumeTime()
	{
		if (PauseTimeOnOpen__BackingField)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private void _003CStartAnimation_003Eb__37_0()
	{
		//IL_0018: Invalid comparison between I4 and F4
		float alpha = canvasGroup.alpha;
		if (!(0f < alpha))
		{
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
		}
	}
}
