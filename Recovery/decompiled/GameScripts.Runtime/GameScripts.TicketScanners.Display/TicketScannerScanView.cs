using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.UI.Common;
using GameScripts.UI.ProgressBars;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.TicketScanners.Display;

public class TicketScannerScanView : UIPanel, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CShowLettering_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TicketTiersConfig.TicketTierConfig tier;

		public TicketScannerScanView _003C_003E4__this;

		public CancellationToken cancellationToken;

		private AssetReferenceGameObject _003Creference_003E5__2;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0020: Expected VT, but got I4
			//IL_0035: Expected I4, but got I8
			//IL_0048: Expected VT, but got I4
			//IL_0058: Expected VT, but got Ref
			//IL_0061: Expected Ref, but got VT
			//IL_0221: Expected Obj, but got I
			//IL_045f: Expected Obj, but got I
			//IL_0468: Invalid comparison between VT and I4
			//IL_01b8: Expected I, but got Obj
			//IL_00c5: Expected I, but got Obj
			//IL_0278: Expected Obj, but got I
			//IL_02bf: Expected Obj, but got I
			//IL_02d5: Expected Obj, but got I
			//IL_02ef: Expected Obj, but got I4
			//IL_044a: Expected I4, but got I8
			//IL_03a5: Invalid comparison between VT and I4
			//IL_04b1: Invalid comparison between VT and I4
			TicketScannerScanView ticketScannerScanView = _003C_003E4__this;
			UniTask<GameObject>.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.TicketScanners.Display.TicketScannerScanView+<ShowLettering>d__18)+48]");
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
				if ((bool)ticketScannerScanView.lettering)
				{
					AssetReferenceGameObject assetReferenceGameObject = _003Creference_003E5__2;
					nint num2 = (nint)assetReferenceGameObject;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v514 @ rdx_v35 (Il2CppClass<UnityEngine.AddressableAssets.AssetReferenceGameObject>)+1A0] (should have been resolved before IL gen)");
					string text = default;
					if (!(ticketScannerScanView.letteringAssetGuid != text))
					{
						goto IL_00e1;
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180016BC0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180ABC880");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v750 @ rcx_v30 (Il2CppMethodInfo)+38]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v750 @ rcx_v30 (Il2CppMethodInfo)+38]");
				bool flag = (nint)0 != 0;
				UniTask<GameObject>.Awaiter awaiter4 = default;
				UniTask<GameObject>.Awaiter awaiter3 = awaiter4;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					awaiter3 = awaiter4;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rax_v44+18]");
				object obj2 = 0;
				bool flag2 = awaiter3 == (UniTask<GameObject>.Awaiter)(object)0;
				IntPtr intPtr = default;
				nint num = intPtr;
				awaiter = awaiter4;
				UniTask<GameObject>.Awaiter awaiter2 = awaiter3;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rcx_v31+38]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rcx_v31+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v786 @ rax_v46+28]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v799 @ rax_v48+12D]");
					object obj5 = (nint)0 & (nint)1;
					bool flag3 = obj5 == null;
					object obj6 = !flag3;
					if (obj6 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					int num4 = default;
					bool flag4 = num4 != 0;
					num = intPtr;
					awaiter = awaiter4;
					awaiter2 = awaiter3;
					if (!flag4)
					{
						_003C_003E1__state = num4;
						_003C_003Eu__1 = awaiter4;
						nint num5 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v519 @ rdi_v14 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CShowLettering_003Ed__18>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CShowLettering_003Ed__18, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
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
			ticketScannerScanView.RemoveLettering();
			TicketTierLettering component = result.GetComponent<TicketTierLettering>();
			TicketTierLettering lettering = AssetsProvider.Instantiate(component, ticketScannerScanView.tierLetteringRoot);
			ticketScannerScanView.lettering = lettering;
			AssetReferenceGameObject assetReferenceGameObject2 = _003Creference_003E5__2;
			nint num7 = (nint)assetReferenceGameObject2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v762 @ rdx_v8 (Il2CppClass<UnityEngine.AddressableAssets.AssetReferenceGameObject>)+1A0] (should have been resolved before IL gen)");
			string letteringAssetGuid = default;
			ticketScannerScanView.letteringAssetGuid = letteringAssetGuid;
			goto IL_00e1;
			IL_00e1:
			Locale selectedLocale = LocalizationSettings.SelectedLocale;
			ticketScannerScanView.lettering.Fill(ticketScannerScanView.localizedTierName, selectedLocale);
			ticketScannerScanView.UpdateLetteringOpacity();
			GameObject gameObject = ticketScannerScanView.lettering.gameObject;
			gameObject.SetActive(value: true);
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

	private TMP_Text tierText;

	private Transform tierLetteringRoot;

	private TicketScannerMultiplierReel reel;

	private ProgressBar progressBar;

	private Tween fill;

	private IAssetsProvider assetsProvider;

	private TicketTiersConfig.TicketTierConfig shownTier;

	private CancellationTokenSource letteringLoad;

	private TicketTierLettering lettering;

	private string letteringAssetGuid;

	private string localizedTierName;

	private void Construct(IAssetsProvider assetsProvider)
	{
		this.assetsProvider = assetsProvider;
	}

	private void LateUpdate()
	{
		UpdateLetteringOpacity();
	}

	private void OnDestroy()
	{
		if (fill != null)
		{
			TweenExtensions.Kill(fill);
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
			TicketTiersConfig.TicketTierConfig ticketTierConfig = shownTier;
			LocalizedString.ChangeHandler value = ShowTierName;
			ticketTierConfig.DisplayName__BackingField.StringChanged -= value;
		}
	}

	public void StartScan(float duration, TicketTiersConfig.TicketTierConfig tier, IReadOnlyList<TicketScannerConfig.ScanMultiplier> multipliers, int multiplierIndex, float multiplierLockDuration, float reelSpinDuration)
	{
		//IL_004a: Invalid comparison between I4 and F4
		//IL_005c: Expected F4, but got I4
		//IL_01ba: Invalid comparison between Obj and F4
		ShowTier(tier);
		TicketScannerMultiplierReel ticketScannerMultiplierReel = reel;
		object obj = default;
		float num = duration - (float)obj;
		bool flag = !(0f < num);
		float num2 = 0f;
		if (!flag)
		{
			num2 = num;
		}
		object obj2 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2))
		{
		}
		if (ticketScannerMultiplierReel.spin != null)
		{
			ticketScannerMultiplierReel.spin.Cancel();
			ticketScannerMultiplierReel.spin.Dispose();
			ticketScannerMultiplierReel.spin = null;
		}
		int num3 = TicketScannerMultiplierReel.FindSmallestMultiplier(multipliers);
		ticketScannerMultiplierReel.SmallestMultiplier__BackingField = num3;
		CancellationTokenSource spin = new CancellationTokenSource();
		ticketScannerMultiplierReel.spin = spin;
		CancellationToken token = ticketScannerMultiplierReel.spin.Token;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		TicketScannerMultiplierReel._003CSpinAsync_003Ed__33 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		if (fill != null)
		{
			TweenExtensions.Kill(fill);
		}
		progressBar.UpdateFillNow(0f);
		TweenCallback<float> onVirtualUpdate = progressBar.UpdateFillNow;
		Tweener tweener = DOVirtual.Float(0f, 1f, duration, onVirtualUpdate);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		fill = tween;
	}

	public void Show()
	{
		ShowRoot();
	}

	public void Hide()
	{
		HideRoot();
	}

	private unsafe void ShowTier(TicketTiersConfig.TicketTierConfig tier)
	{
		//IL_010d: Expected I, but got Obj
		//IL_011d: Expected Obj, but got I
		//IL_0149: Expected I, but got Obj
		//IL_0151: Expected I, but got Obj
		//IL_0161: Expected Obj, but got I
		//IL_01b4: Expected I, but got Obj
		//IL_0298: Expected VT, but got Ref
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
			TicketTiersConfig.TicketTierConfig ticketTierConfig = shownTier;
			LocalizedString.ChangeHandler value = ShowTierName;
			ticketTierConfig.DisplayName__BackingField.StringChanged -= value;
		}
		if ((bool)lettering)
		{
			GameObject gameObject = lettering.gameObject;
			gameObject.SetActive(value: false);
		}
		shownTier = tier;
		nint num = (nint)typeof(string);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v305 @ rax_v12 (Il2CppClass<System.String>)+98]");
		object obj = 0;
		localizedTierName = (string)obj;
		TMP_Text tMP_Text = tierText;
		nint num2 = (nint)typeof(string);
		nint num3 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v378 @ rax_v14 (Il2CppClass<System.String>)+98]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v379 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		CancellationTokenSource cancellationTokenSource;
		if (tier.StampLetteringPrefab__BackingField == null)
		{
			cancellationTokenSource = null;
		}
		else
		{
			AssetReferenceGameObject assetReferenceGameObject = tier.StampLetteringPrefab__BackingField;
			nint num4 = (nint)assetReferenceGameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v394 @ rdx_v29 (Il2CppClass<UnityEngine.AddressableAssets.AssetReferenceGameObject>)+240] (should have been resolved before IL gen)");
			CancellationTokenSource cancellationTokenSource2 = default;
			cancellationTokenSource = cancellationTokenSource2;
		}
		GameObject gameObject2 = tierText.gameObject;
		bool active = cancellationTokenSource == null;
		gameObject2.SetActive(active);
		LocalizedString.ChangeHandler value2 = ShowTierName;
		tier.DisplayName__BackingField.StringChanged += value2;
		if (cancellationTokenSource != null)
		{
			CancellationTokenSource cancellationTokenSource3 = new CancellationTokenSource();
			letteringLoad = cancellationTokenSource3;
			CancellationToken token = letteringLoad.Token;
			_003CShowLettering_003Ed__18 obj3 = default;
			obj3.MoveNext();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
			object obj4 = default;
			UniTaskExtensions.Forget((UniTask)(&obj4));
		}
		else
		{
			RemoveLettering();
		}
	}

	private unsafe UniTask ShowLettering(TicketTiersConfig.TicketTierConfig tier, CancellationToken cancellationToken)
	{
		//IL_004c: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CShowLettering_003Ed__18 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private void ShowTierName(string text)
	{
		//IL_000d: Expected I, but got Obj
		//IL_00a2: Expected Obj, but got I4
		//IL_008a: Expected I, but got Obj
		localizedTierName = text;
		TMP_Text tMP_Text = tierText;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v45 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		if ((bool)lettering)
		{
			TicketTiersConfig.TicketTierConfig ticketTierConfig = shownTier;
			AssetReferenceGameObject assetReferenceGameObject = ticketTierConfig.StampLetteringPrefab__BackingField;
			if (ticketTierConfig.StampLetteringPrefab__BackingField != null)
			{
				nint num2 = (nint)assetReferenceGameObject;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v189 @ rdx_v10 (Il2CppClass<UnityEngine.AddressableAssets.AssetReferenceGameObject>)+1A0] (should have been resolved before IL gen)");
			}
			else
			{
				object obj = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181B0E740");
			object obj2 = default;
			if (obj2 != null)
			{
				Locale selectedLocale = LocalizationSettings.SelectedLocale;
				lettering.Fill(text, selectedLocale);
				UpdateLetteringOpacity();
			}
		}
	}

	private void UpdateLetteringOpacity()
	{
		//IL_005e: Expected F4, but got I4
		if ((bool)lettering)
		{
			float opacity;
			if (string.IsNullOrEmpty(localizedTierName))
			{
				opacity = 0f;
			}
			else
			{
				opacity = ((!base.canvasGroup) ? 1f : base.canvasGroup.alpha);
			}
			lettering.SetOpacity(opacity);
		}
	}

	private void RemoveLettering()
	{
		if ((bool)lettering)
		{
			GameObject gameObject = lettering.gameObject;
			gameObject.SetActive(value: false);
			GameObject obj = lettering.gameObject;
			UnityEngine.Object.Destroy(obj);
			lettering = null;
			letteringAssetGuid = null;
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

	private void StartFilling(float duration)
	{
		if (fill != null)
		{
			TweenExtensions.Kill(fill);
		}
		progressBar.UpdateFillNow(0f);
		TweenCallback<float> onVirtualUpdate = progressBar.UpdateFillNow;
		Tweener tweener = DOVirtual.Float(0f, 1f, duration, onVirtualUpdate);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		fill = tween;
	}
}
