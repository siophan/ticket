using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.AttractAttentionAnimations;
using GameScripts.Currency.Common;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using GameScripts.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.TicketScanners.Display;

public class TicketScannerDisplay : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct _003CEndResultHoldAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public float duration;

		public CancellationToken cancellationToken;

		public TicketScannerDisplay _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_027c: Invalid comparison between VT and I4
			//IL_02a0: Expected VT, but got Obj
			//IL_0254: Expected I4, but got I8
			//IL_025f: Expected Obj, but got Ref
			//IL_0156: Expected VT, but got Obj
			//IL_01b6: Invalid comparison between VT and I4
			TicketScannerDisplay ticketScannerDisplay = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask.Awaiter awaiter2 = _003C_003Eu__1;
			}
			else
			{
				TimeSpan delayTimeSpan = TimeSpan.FromSeconds(duration);
				CancellationToken cancellationToken = default;
				bool cancelImmediately = default;
				UniTask uniTask = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
				UniTask.Awaiter awaiter2 = default;
				bool flag = awaiter2 == (UniTask.Awaiter)(object)0;
				UniTask.Awaiter awaiter3 = awaiter2;
				PlayerLoopTiming playerLoopTiming = PlayerLoopTiming.Update;
				UniTask.Awaiter awaiter = (UniTask.Awaiter)uniTask.source;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					int num = default;
					bool flag2 = num != 0;
					awaiter3 = awaiter2;
					playerLoopTiming = PlayerLoopTiming.Update;
					awaiter = (UniTask.Awaiter)uniTask.source;
					if (!flag2)
					{
						_003C_003E1__state = num;
						_003C_003Eu__1 = awaiter2;
						nint num2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rbx_v7 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CEndResultHoldAsync_003Ed__30>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CEndResultHoldAsync_003Ed__30, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
						return;
					}
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			ticketScannerDisplay.isHoldingJackpot = false;
			if (ticketScannerDisplay.resultHold != null)
			{
				ticketScannerDisplay.resultHold.Cancel();
				ticketScannerDisplay.resultHold.Dispose();
				ticketScannerDisplay.resultHold = null;
			}
			if (!ticketScannerDisplay.isScanning)
			{
				ticketScannerDisplay.ShowPrompt();
			}
			else
			{
				ticketScannerDisplay.ShowScan();
			}
			_003C_003E1__state = -2;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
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

	private TicketScannerMessageView prompt;

	private TicketScannerScanView scan;

	private TicketScannerWinView win;

	private TicketScannerQueueView queue;

	private TicketScannerScreenGlass glass;

	private float resultDisplayDuration = 1.2f;

	private float jackpotDisplayDuration = 3f;

	private CancellationTokenSource resultHold;

	private bool isScanning;

	private bool isHoldingJackpot;

	private TicketTiersConfig.TicketTierConfig scanTier;

	private Action<TicketTiersConfig.TicketTierConfig> m_OnTierShown;

	private Action m_OnPromptShown;

	public Transform PayoutPoint
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	private bool IsHoldingResult
	{
		get
		{
			bool flag = (nint)resultHold < 0;
			bool flag2 = resultHold == null;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
	}

	public event Action<TicketTiersConfig.TicketTierConfig> OnTierShown
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnTierShown;
			Action<TicketTiersConfig.TicketTierConfig> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<TicketTiersConfig.TicketTierConfig> onTierShown;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onTierShown = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<TicketTiersConfig.TicketTierConfig>);
					onTierShown = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnTierShown;
				Delegate obj3;
				if ((object)obj == this.m_OnTierShown)
				{
					this.m_OnTierShown = onTierShown;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnTierShown;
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
			Delegate obj = this.m_OnTierShown;
			Action<TicketTiersConfig.TicketTierConfig> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<TicketTiersConfig.TicketTierConfig> onTierShown;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onTierShown = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<TicketTiersConfig.TicketTierConfig>);
					onTierShown = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnTierShown;
				Delegate obj3;
				if ((object)obj == this.m_OnTierShown)
				{
					this.m_OnTierShown = onTierShown;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnTierShown;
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

	public event Action OnPromptShown
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPromptShown;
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
				bool flag3 = (object)obj == this.m_OnPromptShown;
				Delegate obj4;
				if ((object)obj == this.m_OnPromptShown)
				{
					this.m_OnPromptShown = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPromptShown;
				}
				object obj5 = this + 120;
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
			Delegate obj = this.m_OnPromptShown;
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
				bool flag3 = (object)obj == this.m_OnPromptShown;
				Delegate obj4;
				if ((object)obj == this.m_OnPromptShown)
				{
					this.m_OnPromptShown = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPromptShown;
				}
				object obj5 = this + 120;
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

	private void OnDestroy()
	{
		bool flag = resultHold == null;
		isHoldingJackpot = false;
		if (!flag)
		{
			resultHold.Cancel();
			resultHold.Dispose();
			resultHold = null;
		}
	}

	public void ShowIdle()
	{
		isScanning = false;
		if ((nint)resultHold <= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 16 Invalid \"Jump target not found in method: 0x1806724D0\"");
		}
	}

	public void ShowScanning(float duration, TicketTiersConfig.TicketTierConfig tier, IReadOnlyList<TicketScannerConfig.ScanMultiplier> multipliers, int multiplierIndex, float multiplierLockDuration, float reelSpinDuration)
	{
		isScanning = true;
		scanTier = tier;
		int multiplierIndex2 = default;
		float multiplierLockDuration2 = default;
		float reelSpinDuration2 = default;
		scan.StartScan(duration, tier, multipliers, multiplierIndex2, multiplierLockDuration2, reelSpinDuration2);
		if ((nint)resultHold <= 0)
		{
			((UIPanel)prompt).HideRoot();
			((UIPanel)scan).HideRoot();
			((UIPanel)win).HideRoot();
			((UIPanel)scan).ShowRoot();
			ShowTier(scanTier);
		}
	}

	public void ShowWin(Price payout, TicketTiersConfig.TicketTierConfig tier, TicketScannerConfig.ScanMultiplier face)
	{
		if (isHoldingJackpot && !face.IsJackpot__BackingField)
		{
			return;
		}
		((UIPanel)prompt).HideRoot();
		((UIPanel)scan).HideRoot();
		((UIPanel)win).HideRoot();
		win.Show(payout, tier, face);
		ShowTier(tier);
		if (face.IsJackpot__BackingField)
		{
			isHoldingJackpot = false;
			if (resultHold == null)
			{
				goto IL_00de;
			}
		}
		resultHold.Cancel();
		resultHold.Dispose();
		resultHold = null;
		goto IL_00de;
		IL_00de:
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		resultHold = cancellationTokenSource;
		CancellationToken token = resultHold.Token;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CEndResultHoldAsync_003Ed__30 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		isHoldingJackpot = face.IsJackpot__BackingField;
	}

	public void FillQueue(int taken, int capacity)
	{
		//IL_001d: Invalid comparison between VT and I4
		//IL_011f: Expected I4, but got Obj
		//IL_012c: Expected I4, but got Obj
		//IL_008c: Expected I, but got Obj
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		//IL_00f1: Expected VT, but got Obj
		//IL_004e: Expected I, but got Obj
		//IL_0070: Expected VT, but got I4
		//IL_00fe: Expected I, but got Obj
		TicketScannerQueueView ticketScannerQueueView = queue;
		if ((Color)ticketScannerQueueView.roomColor == (Color)(object)0)
		{
			TMP_Text fillText = ticketScannerQueueView.fillText;
			nint num = (nint)fillText;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v145 @ r8_v12 (Il2CppClass<TMPro.TMP_Text>)+290] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DBE0");
			ticketScannerQueueView.roomColor = (Color?)(object)0;
			_ = 0;
			object obj2 = default;
			object obj = obj2;
		}
		TMP_Text fillText2 = ticketScannerQueueView.fillText;
		object obj3 = default;
		object arg = (int)obj3;
		object obj4 = default;
		object arg2 = (int)obj4;
		string text = string.Format(ticketScannerQueueView.format, arg, arg2);
		nint num2 = (nint)fillText2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v227 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text fillText3 = ticketScannerQueueView.fillText;
		if (taken >= capacity)
		{
			Color fullColor = ticketScannerQueueView.fullColor;
		}
		else
		{
			object obj5 = ticketScannerQueueView + 72;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
			object obj6 = default;
			Color fullColor = (Color)obj6;
		}
		nint num3 = (nint)fillText3;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v289 @ r8_v9 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
	}

	public void PulseQueue()
	{
		//IL_0029: Expected I, but got Obj
		//IL_0039: Expected Obj, but got I
		//IL_0049: Expected Obj, but got I
		TicketScannerQueueView ticketScannerQueueView = queue;
		AttractAnimation pulse = ticketScannerQueueView.pulse;
		nint num = (nint)pulse;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+180]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+188]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v43 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private void HoldResult(float duration)
	{
		isHoldingJackpot = false;
		if (resultHold != null)
		{
			resultHold.Cancel();
			resultHold.Dispose();
			resultHold = null;
		}
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		resultHold = cancellationTokenSource;
		CancellationToken token = resultHold.Token;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CEndResultHoldAsync_003Ed__30 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private UniTaskVoid EndResultHoldAsync(float duration, CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CEndResultHoldAsync_003Ed__30 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private void ReleaseResultHold()
	{
		bool flag = resultHold == null;
		isHoldingJackpot = false;
		if (!flag)
		{
			resultHold.Cancel();
			resultHold.Dispose();
			resultHold = null;
		}
	}

	private unsafe void ShowPrompt()
	{
		//IL_0080: Expected Obj, but got I4
		//IL_0089: Expected Obj, but got I4
		//IL_0092: Expected Obj, but got I4
		//IL_00a8: Expected Obj, but got I4
		//IL_00bd: Expected Obj, but got I
		//IL_00f2: Expected VT, but got Ref
		//IL_00f2: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		//IL_015d: Expected Obj, but got I
		((UIPanel)prompt).HideRoot();
		((UIPanel)scan).HideRoot();
		((UIPanel)win).HideRoot();
		((UIPanel)prompt).ShowRoot();
		TicketScannerScreenGlass ticketScannerScreenGlass = glass;
		glass.CaptureIdleColors();
		glass.StartFade();
		TicketScannerScreenGlass.GlassLayer[] layers = ticketScannerScreenGlass.layers;
		object obj = 32;
		object obj2 = 32;
		object obj3 = 0;
		TicketScannerScreenGlass.GlassLayer[] layers2 = ticketScannerScreenGlass.layers;
		object obj4 = 0;
		object obj6 = default;
		while ((nint)obj4 < layers.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r14_v4+v72 @ rax_v12 (GlassLayer[])]");
			object obj5 = 0;
			Color[] idleColors = ticketScannerScreenGlass.idleColors;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rcx_v14+10]");
			TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleUI.DOColor((Image)0, (Color)(&obj6), ticketScannerScreenGlass.fadeDuration);
			Sequence sequence = TweenSettingsExtensions.Join(ticketScannerScreenGlass.fade, t);
			layers2 = ticketScannerScreenGlass.layers;
			obj3++;
			obj += 8;
			obj2 += 16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r15_v4+v73 @ rax_v16 (UnityEngine.Color[])]");
			obj6 = 0;
			obj4 = obj3;
			layers = ticketScannerScreenGlass.layers;
		}
		Action onPromptShown = this.m_OnPromptShown;
		if (this.m_OnPromptShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v312.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private void ShowScan()
	{
		((UIPanel)prompt).HideRoot();
		((UIPanel)scan).HideRoot();
		((UIPanel)win).HideRoot();
		((UIPanel)scan).ShowRoot();
		ShowTier(scanTier);
	}

	private unsafe void ShowTier(TicketTiersConfig.TicketTierConfig tier)
	{
		//IL_0084: Expected Obj, but got I4
		//IL_008d: Expected Obj, but got I4
		//IL_0096: Expected Obj, but got I4
		//IL_009f: Expected Obj, but got I4
		//IL_00c1: Expected Obj, but got I
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		//IL_00fd: Expected VT, but got I
		//IL_010d: Expected Obj, but got I
		//IL_012b: Expected VT, but got Ref
		//IL_012b: Expected Obj, but got I
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected Obj, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected Obj, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected Obj, but got Unknown
		TicketScannerScreenGlass ticketScannerScreenGlass = glass;
		Color color = tier.Color__BackingField;
		_ = tier.Color__BackingField;
		glass.CaptureIdleColors();
		glass.StartFade();
		TicketScannerScreenGlass.GlassLayer[] layers = ticketScannerScreenGlass.layers;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		TicketScannerScreenGlass.GlassLayer[] layers2 = ticketScannerScreenGlass.layers;
		object obj6 = default;
		object obj8 = default;
		while ((nint)obj4 < layers.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r14_v4+v176 @ rax_v9 (GlassLayer[])]");
			object obj5 = 0;
			Color[] idleColors = ticketScannerScreenGlass.idleColors;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ rcx_v10+18]");
			obj6 = 0 * obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ r12_v4+2C+v101 @ rcx_v11 (UnityEngine.Color[])]");
			color = (Color)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r14_v4+v176 @ rax_v9 (GlassLayer[])]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v337 @ rcx_v12+10]");
			TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleUI.DOColor((Image)0, (Color)(&obj8), ticketScannerScreenGlass.fadeDuration);
			Sequence sequence = TweenSettingsExtensions.Join(ticketScannerScreenGlass.fade, t);
			layers2 = ticketScannerScreenGlass.layers;
			obj3++;
			obj += 8;
			obj2 += 16;
			obj8 = obj6;
			layers = ticketScannerScreenGlass.layers;
			obj4 = obj3;
		}
		Action<TicketTiersConfig.TicketTierConfig> onTierShown = this.m_OnTierShown;
		if (this.m_OnTierShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v322 @ rcx_v7 (System.Action`1<GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig>)+18] (should have been resolved before IL gen)");
		}
	}

	private void HideCenterViews()
	{
		((UIPanel)prompt).HideRoot();
		((UIPanel)scan).HideRoot();
		((UIPanel)win).HideRoot();
	}
}
