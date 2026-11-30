using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.TicketTiers;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.Tickets;

public class TicketTierStamp : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CShowLettering_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TicketTiersConfig.TicketTierConfig tier;

		public TicketTierStamp _003C_003E4__this;

		public CancellationToken cancellationToken;

		private AssetReferenceGameObject _003Creference_003E5__2;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0031: Expected VT, but got I4
			//IL_0046: Expected I4, but got I8
			//IL_0059: Expected VT, but got I4
			//IL_0069: Expected VT, but got Ref
			//IL_0072: Expected Ref, but got VT
			//IL_026d: Expected Obj, but got I
			//IL_02b4: Expected Obj, but got I
			//IL_02bd: Invalid comparison between VT and I4
			//IL_0204: Expected I, but got Obj
			//IL_02f9: Expected Obj, but got I
			//IL_00e3: Expected I, but got Obj
			//IL_0340: Expected Obj, but got I
			//IL_0356: Expected Obj, but got I
			//IL_0370: Expected Obj, but got I4
			//IL_04e0: Expected I4, but got I8
			//IL_0502: Invalid comparison between VT and I4
			//IL_0426: Invalid comparison between VT and I4
			TicketTierStamp ticketTierStamp = _003C_003E4__this;
			UniTask<GameObject>.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Tickets.TicketTierStamp+<ShowLettering>d__26)+48]");
				nint num = 0;
				_003C_003Eu__1 = (UniTask<GameObject>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				UniTask<GameObject>.Awaiter awaiter2 = (UniTask<GameObject>.Awaiter)0;
			}
			else
			{
				TicketTiersConfig.TicketTierConfig ticketTierConfig = tier;
				_003Creference_003E5__2 = ticketTierConfig.StampLetteringPrefab__BackingField;
				if ((bool)ticketTierStamp.lettering)
				{
					AssetReferenceGameObject assetReferenceGameObject = _003Creference_003E5__2;
					nint num2 = (nint)assetReferenceGameObject;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v540 @ rdx_v37 (Il2CppClass<UnityEngine.AddressableAssets.AssetReferenceGameObject>)+1A0] (should have been resolved before IL gen)");
					string text = default;
					if (!(ticketTierStamp.letteringAssetGuid != text))
					{
						goto IL_0117;
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180016BC0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v783 @ rcx_v33 (Il2CppMethodInfo)+38]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v783 @ rcx_v33 (Il2CppMethodInfo)+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v141 @ rax_v49+18]");
				object obj2 = 0;
				UniTask<GameObject>.Awaiter awaiter3 = default;
				bool flag = awaiter3 == (UniTask<GameObject>.Awaiter)(object)0;
				IntPtr intPtr = default;
				nint num = intPtr;
				awaiter = awaiter3;
				UniTask<GameObject>.Awaiter awaiter4 = default;
				UniTask<GameObject>.Awaiter awaiter2 = awaiter4;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rcx_v34+38]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rcx_v34+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v859 @ rax_v51+28]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v877 @ rax_v53+12D]");
					object obj5 = (nint)0 & (nint)1;
					bool flag2 = obj5 == null;
					object obj6 = !flag2;
					if (obj6 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					int num4 = default;
					bool flag3 = num4 != 0;
					num = intPtr;
					awaiter = awaiter3;
					awaiter2 = awaiter4;
					if (!flag3)
					{
						_003C_003E1__state = num4;
						_003C_003Eu__1 = awaiter3;
						nint num5 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v545 @ rdi_v15 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CShowLettering_003Ed__26>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CShowLettering_003Ed__26, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						nint num6 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800152B0");
						return;
					}
				}
			}
			GameObject result = awaiter.GetResult();
			CancellationToken cancellationToken = (CancellationToken)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			((CancellationToken*)cancellationToken)->ThrowIfCancellationRequested();
			ticketTierStamp.RemoveLettering();
			TicketTierLettering component = result.GetComponent<TicketTierLettering>();
			Transform transform = ticketTierStamp.transform;
			TicketTierLettering lettering = AssetsProvider.Instantiate(component, transform);
			ticketTierStamp.lettering = lettering;
			AssetReferenceGameObject assetReferenceGameObject2 = _003Creference_003E5__2;
			nint num7 = (nint)assetReferenceGameObject2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v839 @ rdx_v9 (Il2CppClass<UnityEngine.AddressableAssets.AssetReferenceGameObject>)+1A0] (should have been resolved before IL gen)");
			string letteringAssetGuid = default;
			ticketTierStamp.letteringAssetGuid = letteringAssetGuid;
			ticketTierStamp.lettering.SetOpacity(0f);
			goto IL_0117;
			IL_0117:
			TicketTiersConfig.TicketTierConfig ticketTierConfig2 = tier;
			string localizedString = ticketTierConfig2.DisplayName__BackingField.GetLocalizedString();
			Locale selectedLocale = LocalizationSettings.SelectedLocale;
			ticketTierStamp.lettering.Fill(localizedString, selectedLocale);
			Action onLetteringChanged = ticketTierStamp.m_OnLetteringChanged;
			if (ticketTierStamp.m_OnLetteringChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v878.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			ticketTierStamp.AnimateStamp();
			_003Creference_003E5__2 = null;
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_000b: Expected Obj, but got Ref
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private TMP_Text label;

	private float stampDuration = 0.3f;

	private float stampStartScale = 1.8f;

	private Ease stampEase = Ease.OutBack;

	private Vector3 restScale;

	private bool isRestScaleKnown;

	private Sequence stamp;

	private TicketTiersConfig.TicketTierConfig shownTier;

	private IAssetsProvider assetsProvider;

	private CancellationTokenSource letteringLoad;

	private TicketTierLettering lettering;

	private string letteringAssetGuid;

	private Renderer originalLabelRenderer;

	private Action m_OnLetteringChanged;

	private bool IsVisible__BackingField;

	public bool IsVisible
	{
		get
		{
			return IsVisible__BackingField;
		}
		private set
		{
			IsVisible__BackingField = value;
		}
	}

	private Renderer OriginalLabelRenderer
	{
		get
		{
			if ((bool)originalLabelRenderer)
			{
				return originalLabelRenderer;
			}
			if ((object)label != null)
			{
				return originalLabelRenderer = label.GetComponent<Renderer>();
			}
			return (Renderer)(object)new NullReferenceException();
		}
	}

	public event Action OnLetteringChanged
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnLetteringChanged;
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
				bool flag3 = (object)obj == this.m_OnLetteringChanged;
				Delegate obj4;
				if ((object)obj == this.m_OnLetteringChanged)
				{
					this.m_OnLetteringChanged = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnLetteringChanged;
				}
				object obj5 = this + 128;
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
			Delegate obj = this.m_OnLetteringChanged;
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
				bool flag3 = (object)obj == this.m_OnLetteringChanged;
				Delegate obj4;
				if ((object)obj == this.m_OnLetteringChanged)
				{
					this.m_OnLetteringChanged = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnLetteringChanged;
				}
				object obj5 = this + 128;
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

	private void Construct(IAssetsProvider assetsProvider)
	{
		this.assetsProvider = assetsProvider;
	}

	private void Awake()
	{
		//IL_004d: Expected VT, but got F4
		if (!isRestScaleKnown)
		{
			Transform transform = base.transform;
			Vector3 localScale = transform.localScale;
			restScale = (Vector3)localScale.x;
			_ = localScale.z;
			isRestScaleKnown = true;
		}
		if (!IsVisible__BackingField)
		{
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
		}
	}

	private void OnDestroy()
	{
		if (stamp != null)
		{
			TweenExtensions.Kill(stamp);
		}
		if (letteringLoad != null)
		{
			letteringLoad.Cancel();
		}
		if (letteringLoad != null)
		{
			letteringLoad.Dispose();
		}
		letteringLoad = null;
		if (shownTier != null)
		{
			Action<Locale> value = ShowNameInLanguage;
			LocalizationSettings.SelectedLocaleChanged -= value;
		}
	}

	public unsafe void Show(TicketTiersConfig.TicketTierConfig tier)
	{
		//IL_0118: Expected I, but got Obj
		//IL_00d7: Expected VT, but got F4
		//IL_0196: Expected I, but got Obj
		//IL_02c6: Expected I, but got Obj
		//IL_02e7: Expected I, but got Obj
		//IL_026f: Expected VT, but got Ref
		if (stamp != null)
		{
			TweenExtensions.Kill(stamp);
		}
		if (letteringLoad != null)
		{
			letteringLoad.Cancel();
		}
		if (letteringLoad != null)
		{
			letteringLoad.Dispose();
		}
		letteringLoad = null;
		IsVisible__BackingField = true;
		if (!isRestScaleKnown)
		{
			Transform transform = base.transform;
			Vector3 localScale = transform.localScale;
			restScale = (Vector3)localScale.x;
			_ = localScale.z;
			isRestScaleKnown = true;
		}
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		bool flag = shownTier != null;
		nint num = unchecked((nint)null);
		if (!flag)
		{
			Action<Locale> value = ShowNameInLanguage;
			LocalizationSettings.SelectedLocaleChanged += value;
			num = 0;
		}
		shownTier = tier;
		if (tier.StampLetteringPrefab__BackingField != null)
		{
			AssetReferenceGameObject assetReferenceGameObject = tier.StampLetteringPrefab__BackingField;
			nint num2 = (nint)assetReferenceGameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v398 @ rdx_v19 (Il2CppClass<UnityEngine.AddressableAssets.AssetReferenceGameObject>)+240] (should have been resolved before IL gen)");
			object obj = default;
			if (obj != null)
			{
				Renderer renderer = OriginalLabelRenderer;
				renderer.enabled = false;
				if ((bool)lettering)
				{
					lettering.SetOpacity(0f);
				}
				CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
				letteringLoad = cancellationTokenSource;
				CancellationToken token = letteringLoad.Token;
				_003CShowLettering_003Ed__26 obj2 = default;
				obj2.MoveNext();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
				object obj3 = default;
				UniTaskExtensions.Forget((UniTask)(&obj3));
				return;
			}
		}
		RemoveLettering();
		Renderer renderer2 = OriginalLabelRenderer;
		renderer2.enabled = true;
		TMP_Text tMP_Text = label;
		string localizedString = tier.DisplayName__BackingField.GetLocalizedString();
		nint num3 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v472 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num4 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v476 @ r8_v8 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		AnimateStamp();
	}

	private unsafe UniTask ShowLettering(TicketTiersConfig.TicketTierConfig tier, CancellationToken cancellationToken)
	{
		//IL_004c: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CShowLettering_003Ed__26 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private unsafe void AnimateStamp()
	{
		//IL_0069: Expected VT, but got Ref
		//IL_00cd: Expected VT, but got Ref
		if (!lettering)
		{
			label.alpha = 0f;
		}
		else
		{
			lettering.SetOpacity(0f);
		}
		Transform transform = base.transform;
		Vector3 vector = default;
		transform.localScale = (Vector3)(&vector);
		if (stamp != null)
		{
			TweenExtensions.Kill(stamp);
		}
		Sequence s = DOTween.Sequence();
		Transform target = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(target, (Vector3)(&vector), stampDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence s2 = TweenSettingsExtensions.Join(s, t);
		TweenCallback<float> onVirtualUpdate = SetOpacity;
		float duration = stampDuration * 0.5f;
		Tweener t2 = DOVirtual.Float(0f, 1f, duration, onVirtualUpdate);
		Sequence sequence = TweenSettingsExtensions.Join(s2, t2);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		stamp = sequence2;
	}

	private void ShowNameInLanguage(Locale language)
	{
		//IL_005a: Expected I, but got Obj
		while (true)
		{
			bool flag = lettering;
			TicketTiersConfig.TicketTierConfig ticketTierConfig = shownTier;
			if (!flag)
			{
				TMP_Text tMP_Text = label;
				string localizedString = ticketTierConfig.DisplayName__BackingField.GetLocalizedString();
				nint num = (nint)tMP_Text;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v199 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
				break;
			}
			string localizedString2 = ticketTierConfig.DisplayName__BackingField.GetLocalizedString();
			lettering.Fill(localizedString2, language);
			Action onLetteringChanged = this.m_OnLetteringChanged;
			if (this.m_OnLetteringChanged != null)
			{
				IntPtr invoke_impl = ((Delegate)onLetteringChanged).invoke_impl;
				IntPtr method = ((Delegate)onLetteringChanged).method;
				IntPtr method_code = ((Delegate)onLetteringChanged).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v159 @ rax_v10 (System.IntPtr) (should have been resolved before IL gen)");
				continue;
			}
			break;
		}
	}

	private void SetOpacity(float opacity)
	{
		if (!lettering)
		{
			label.alpha = opacity;
		}
		else
		{
			lettering.SetOpacity(opacity);
		}
	}

	private void RemoveLettering()
	{
		if ((bool)lettering)
		{
			lettering.SetOpacity(0f);
			Transform transform = lettering.transform;
			transform.SetParent(null, worldPositionStays: false);
			GameObject obj = lettering.gameObject;
			UnityEngine.Object.Destroy(obj);
			lettering = null;
			letteringAssetGuid = null;
			Action onLetteringChanged = this.m_OnLetteringChanged;
			if (this.m_OnLetteringChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v84.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	private void CancelLetteringLoad()
	{
		if (letteringLoad != null)
		{
			letteringLoad.Cancel();
		}
		if (letteringLoad != null)
		{
			letteringLoad.Dispose();
		}
		letteringLoad = null;
	}

	private void RememberRestScale()
	{
		//IL_004d: Expected VT, but got F4
		if (!isRestScaleKnown)
		{
			Transform transform = base.transform;
			Vector3 localScale = transform.localScale;
			restScale = (Vector3)localScale.x;
			_ = localScale.z;
			isRestScaleKnown = true;
		}
	}
}
