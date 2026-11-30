using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using GameScripts.TicketScanners.Common;
using TMPro;
using UnityEngine;

namespace GameScripts.TicketScanners.Display;

public class TicketScannerMultiplierReel : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct _003CSpinAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public float waitDuration;

		public TicketScannerMultiplierReel _003C_003E4__this;

		public CancellationToken cancellationToken;

		public int resultIndex;

		public IReadOnlyList<TicketScannerConfig.ScanMultiplier> faces;

		public float duration;

		private int _003CfaceIndex_003E5__2;

		private float _003CfirstStepSeconds_003E5__3;

		private UniTask.Awaiter _003C_003Eu__1;

		private int _003Cstep_003E5__4;

		private unsafe void MoveNext()
		{
			//IL_00ed: Invalid comparison between F4 and I4
			//IL_00ff: Expected Obj, but got I4
			//IL_0108: Expected Obj, but got I4
			//IL_0112: Expected VT, but got F4
			//IL_002b: Expected VT, but got I4
			//IL_003a: Expected I4, but got I8
			//IL_0043: Expected Obj, but got I4
			//IL_004c: Expected Obj, but got I4
			//IL_0055: Expected VT, but got I4
			//IL_009b: Expected VT, but got I4
			//IL_00aa: Expected I4, but got I8
			//IL_00b8: Expected Obj, but got I4
			//IL_00c1: Expected Obj, but got I4
			//IL_00d3: Expected VT, but got I4
			//IL_0152: Expected I, but got Obj
			//IL_069f: Expected Obj, but got I4
			//IL_06ac: Expected I4, but got Obj
			//IL_0370: Expected Obj, but got I4
			//IL_0378: Unknown result type (might be due to invalid IL or missing references)
			//IL_037d: Expected I4, but got Unknown
			//IL_0385: Unknown result type (might be due to invalid IL or missing references)
			//IL_038a: Expected Obj, but got Unknown
			//IL_0397: Expected I4, but got Obj
			//IL_0c21: Expected I4, but got Obj
			//IL_03e4: Expected F4, but got I4
			//IL_0279: Expected I, but got Obj
			//IL_0410: Expected Obj, but got I4
			//IL_095e: Expected I, but got Obj
			//IL_096e: Expected Obj, but got I
			//IL_09a9: Expected F4, but got VT
			//IL_09a9: Expected VT, but got Ref
			//IL_075a: Expected I, but got Obj
			//IL_02eb: Expected Obj, but got I4
			//IL_02f4: Expected Obj, but got I4
			//IL_0b17: Invalid comparison between I4 and F4
			//IL_0a77: Invalid comparison between I4 and F4
			//IL_046e: Expected VT, but got Ref
			//IL_047c: Expected Ref, but got VT
			//IL_0a05: Expected Obj, but got I4
			//IL_0c35: Expected I4, but got I8
			//IL_0c40: Expected Obj, but got Ref
			//IL_0580: Expected F4, but got I4
			//IL_0ac6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0acb: Expected Obj, but got Unknown
			//IL_0ae9: Expected VT, but got F4
			//IL_0af1: Expected VT, but got F4
			//IL_049d: Expected F4, but got I4
			//IL_0a23: Expected Obj, but got I
			//IL_0881: Expected I, but got Obj
			//IL_05bf: Expected Obj, but got I4
			//IL_05d2: Expected Obj, but got I4
			//IL_0bc3: Expected I4, but got VT
			//IL_0bcb: Expected Obj, but got I4
			//IL_0bdc: Expected I4, but got VT
			//IL_0be4: Expected VT, but got F4
			//IL_0bf1: Expected VT, but got Obj
			//IL_060a: Expected Obj, but got I4
			//IL_061b: Expected I4, but got VT
			//IL_0623: Expected VT, but got F4
			//IL_0630: Expected VT, but got Obj
			//IL_065e: Expected VT, but got Ref
			//IL_066c: Expected Ref, but got VT
			TicketScannerMultiplierReel ticketScannerMultiplierReel = _003C_003E4__this;
			object obj;
			object obj2;
			UniTask.Awaiter awaiter3 = default;
			UniTask.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				obj = 0;
				obj2 = 0;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				awaiter3 = _003C_003Eu__1;
				goto IL_0313;
			}
			string text;
			float num;
			if (_003C_003E1__state == 1)
			{
				awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				text = null;
				obj = 0;
				obj2 = 0;
				num = 1f;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				awaiter3 = _003C_003Eu__1;
				goto IL_0676;
			}
			bool flag = !(waitDuration > 0f);
			obj = 0;
			obj2 = 0;
			awaiter = (UniTask.Awaiter)waitDuration;
			TMP_Text faceText2;
			if (!flag)
			{
				ticketScannerMultiplierReel.shownFace = null;
				ticketScannerMultiplierReel.isShownFaceLanded = false;
				TMP_Text faceText = ticketScannerMultiplierReel.faceText;
				nint num2 = (nint)faceText;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v829 @ r8_v45 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
				faceText2 = ticketScannerMultiplierReel.faceText;
				if (ticketScannerMultiplierReel.shownFace != null)
				{
					TicketScannerConfig.ScanMultiplier shownFace = ticketScannerMultiplierReel.shownFace;
					if (shownFace.IsJackpot__BackingField)
					{
						Color jackpotColor = ticketScannerMultiplierReel.jackpotColor;
						goto IL_0271;
					}
				}
				if (!ticketScannerMultiplierReel.isShownFaceLanded)
				{
					if (~(ticketScannerMultiplierReel.IsGolden__BackingField ? 1u : 0u) == 0)
					{
						Color jackpotColor = ticketScannerMultiplierReel.goldenSpinningColor;
					}
					else
					{
						Color jackpotColor = ticketScannerMultiplierReel.spinningColor;
					}
				}
				else if (~(ticketScannerMultiplierReel.IsGolden__BackingField ? 1u : 0u) == 0)
				{
					Color jackpotColor = ticketScannerMultiplierReel.goldenLandedColor;
				}
				else
				{
					Color jackpotColor = ticketScannerMultiplierReel.landedColor;
				}
				goto IL_0271;
			}
			goto IL_0322;
			IL_0ca1:
			CancellationToken cancellationToken = default;
			bool cancelImmediately = default;
			int num11;
			PlayerLoopTiming playerLoopTiming;
			bool flag3;
			if (_003Cstep_003E5__4 <= ticketScannerMultiplierReel.stepCount)
			{
				float num5;
				if (ticketScannerMultiplierReel.stepCount > 1)
				{
					float num3 = (float)_003Cstep_003E5__4 - num;
					float num4 = (float)ticketScannerMultiplierReel.stepCount - num;
					num5 = num3 / num4;
				}
				else
				{
					num5 = num;
				}
				float num6 = num5 * num5;
				if (0f > num6)
				{
					num6 = 0f;
				}
				else if (num6 > num)
				{
					num6 = num;
				}
				float num7 = ticketScannerMultiplierReel.slowdown - num;
				float num8 = num7 * num6;
				float num9 = num8 + num;
				float num10 = num9 * _003CfirstStepSeconds_003E5__3;
				if (obj2 == null)
				{
					obj2 = 1;
				}
				TimeSpan delayTimeSpan = TimeSpan.FromSeconds(num10);
				if (obj == null)
				{
					obj = 1;
				}
				UniTask uniTask = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
				bool flag2 = (byte)(int)(~awaiter3) != 0;
				text = (string)num11;
				playerLoopTiming = PlayerLoopTiming.Update;
				flag3 = (byte)(int)awaiter3 != 0;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)num6;
				awaiter = (UniTask.Awaiter)uniTask.source;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm7,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj3 = default;
					bool flag4 = obj3 != null;
					text = (string)num11;
					playerLoopTiming = PlayerLoopTiming.Update;
					flag3 = (byte)(int)awaiter3 != 0;
					awaiter2 = (UniTask.Awaiter)num6;
					awaiter = (UniTask.Awaiter)uniTask.source;
					if (!flag4)
					{
						_003C_003E1__state = 1;
						_003C_003Eu__1 = awaiter3;
						AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
				}
				goto IL_0676;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			TicketScannerConfig.ScanMultiplier face = default;
			ticketScannerMultiplierReel.ShowFace(face, isLanded: true);
			if (ticketScannerMultiplierReel.punch != null)
			{
				TweenExtensions.Kill(ticketScannerMultiplierReel.punch, complete: true);
			}
			Transform transform = ticketScannerMultiplierReel.faceText.transform;
			nint num12 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1743 @ rcx_v7 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1744 @ rdx_v6+14]");
			float num13 = 0f * ticketScannerMultiplierReel.landedPunch;
			Tweener tweener = ShortcutExtensions.DOPunchScale(transform, (Vector3)(&awaiter3), ticketScannerMultiplierReel.landedPunchDuration, 1, (float)cancellationToken);
			GameObject gameObject = ticketScannerMultiplierReel.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
			Tween punch = default;
			ticketScannerMultiplierReel.punch = punch;
			Action<int> onLanded = ticketScannerMultiplierReel.m_OnLanded;
			bool flag5 = ticketScannerMultiplierReel.m_OnLanded == null;
			object obj5 = 0;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v803 @ rcx_v12 (System.Action`1<System.Int32>)+28]");
				obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v803 @ rcx_v12 (System.Action`1<System.Int32>)+18] (should have been resolved before IL gen)");
			}
			_003C_003E1__state = -2;
			object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
			return;
			IL_0322:
			num11 = ticketScannerMultiplierReel.stepCount;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj7 = resultIndex - ticketScannerMultiplierReel.stepCount;
			int num15 = default;
			int num14 = obj7 % num15;
			object obj9 = default;
			object obj8 = obj9 + num14;
			object obj10 = default;
			int num16 = obj8 % obj10;
			_003CfaceIndex_003E5__2 = num16;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			TicketScannerConfig.ScanMultiplier face2 = default;
			ticketScannerMultiplierReel.ShowFace(face2, isLanded: false);
			bool flag6 = ticketScannerMultiplierReel.stepCount < 1;
			float num17 = 0f;
			if (!flag6)
			{
				float num18 = ticketScannerMultiplierReel.slowdown - 1f;
				object obj11 = 1;
				bool flag7;
				do
				{
					float num21;
					if (ticketScannerMultiplierReel.stepCount > 1)
					{
						float num19 = (float)obj11 - 1f;
						float num20 = (float)ticketScannerMultiplierReel.stepCount - 1f;
						num21 = num19 / num20;
					}
					else
					{
						num21 = 1f;
					}
					float num22 = num21 * num21;
					if (0f > num22)
					{
						num22 = 0f;
					}
					else if (num22 > 1f)
					{
						num22 = 1f;
					}
					float num23 = num18 * num22;
					float num24 = num23 + 1f;
					num17 = 0f + num24;
					obj11++;
					flag7 = (nint)obj11 <= ticketScannerMultiplierReel.stepCount;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)num22;
					awaiter = (UniTask.Awaiter)num24;
				}
				while (flag7);
			}
			float num25 = duration / num17;
			_003CfirstStepSeconds_003E5__3 = num25;
			_003Cstep_003E5__4 = 1;
			int num26 = num15;
			num = 1f;
			goto IL_0ca1;
			IL_0676:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj12 = _003CfaceIndex_003E5__2 + 1;
			object obj13 = default;
			int num27 = obj12 % obj13;
			_003CfaceIndex_003E5__2 = num27;
			TicketScannerConfig.ScanMultiplier scanMultiplier = default;
			TMP_Text faceText4;
			if (_003Cstep_003E5__4 < ticketScannerMultiplierReel.stepCount)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				ticketScannerMultiplierReel.shownFace = scanMultiplier;
				ticketScannerMultiplierReel.isShownFaceLanded = false;
				TMP_Text faceText3 = ticketScannerMultiplierReel.faceText;
				text = ticketScannerMultiplierReel.faceFormat;
				object arg = num26;
				string text2 = string.Format(ticketScannerMultiplierReel.faceFormat, arg);
				nint num28 = (nint)faceText3;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1643 @ r8_v32 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
				faceText4 = ticketScannerMultiplierReel.faceText;
				if (ticketScannerMultiplierReel.shownFace != null)
				{
					TicketScannerConfig.ScanMultiplier shownFace2 = ticketScannerMultiplierReel.shownFace;
					if (shownFace2.IsJackpot__BackingField)
					{
						awaiter = (UniTask.Awaiter)ticketScannerMultiplierReel.jackpotColor;
						goto IL_0879;
					}
				}
				if (!ticketScannerMultiplierReel.isShownFaceLanded)
				{
					if (~(ticketScannerMultiplierReel.IsGolden__BackingField ? 1u : 0u) == 0)
					{
						awaiter = (UniTask.Awaiter)ticketScannerMultiplierReel.goldenSpinningColor;
					}
					else
					{
						awaiter = (UniTask.Awaiter)ticketScannerMultiplierReel.spinningColor;
					}
				}
				else if (~(ticketScannerMultiplierReel.IsGolden__BackingField ? 1u : 0u) == 0)
				{
					awaiter = (UniTask.Awaiter)ticketScannerMultiplierReel.goldenLandedColor;
				}
				else
				{
					awaiter = (UniTask.Awaiter)ticketScannerMultiplierReel.landedColor;
				}
				goto IL_0879;
			}
			goto IL_0bff;
			IL_0879:
			nint num29 = (nint)faceText4;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1894 @ r8_v34 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
			Action onStepped = ticketScannerMultiplierReel.m_OnStepped;
			bool flag8 = ticketScannerMultiplierReel.m_OnStepped == null;
			num26 = scanMultiplier.Multiplier__BackingField;
			if (!flag8)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1185.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
				num26 = scanMultiplier.Multiplier__BackingField;
			}
			goto IL_0bff;
			IL_0271:
			nint num30 = (nint)faceText2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1437 @ r8_v47 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
			TimeSpan delayTimeSpan2 = TimeSpan.FromSeconds(waitDuration);
			UniTask uniTask2 = UniTask.Delay(delayTimeSpan2, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj14 = default;
			bool flag9 = obj14 == null;
			playerLoopTiming = PlayerLoopTiming.Update;
			obj = 1;
			obj2 = 1;
			flag3 = false;
			awaiter = awaiter3;
			if (!flag9)
			{
				goto IL_0313;
			}
			_003C_003E1__state = 0;
			_003C_003Eu__1 = awaiter3;
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder2 = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
			return;
			IL_0313:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			goto IL_0322;
			IL_0bff:
			int num31 = _003Cstep_003E5__4 + 1;
			_003Cstep_003E5__4 = num31;
			num11 = (int)text;
			goto IL_0ca1;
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

	private TMP_Text faceText;

	private string faceFormat;

	private string waitingFace;

	private Color spinningColor;

	private Color landedColor;

	private Color goldenSpinningColor;

	private Color goldenLandedColor;

	private Color jackpotColor;

	private int stepCount;

	private float slowdown;

	private float landedPunch;

	private float landedPunchDuration;

	private CancellationTokenSource spin;

	private Tween punch;

	private TicketScannerConfig.ScanMultiplier shownFace;

	private bool isShownFaceLanded;

	private Action m_OnStepped;

	private Action<int> m_OnLanded;

	private bool IsGolden__BackingField;

	private int SmallestMultiplier__BackingField;

	public bool IsGolden
	{
		get
		{
			return IsGolden__BackingField;
		}
		private set
		{
			IsGolden__BackingField = value;
		}
	}

	public int SmallestMultiplier
	{
		get
		{
			return SmallestMultiplier__BackingField;
		}
		private set
		{
			SmallestMultiplier__BackingField = value;
		}
	}

	public event Action OnStepped
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnStepped;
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
				bool flag3 = (object)obj == this.m_OnStepped;
				Delegate obj4;
				if ((object)obj == this.m_OnStepped)
				{
					this.m_OnStepped = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnStepped;
				}
				object obj5 = this + 184;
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
			Delegate obj = this.m_OnStepped;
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
				bool flag3 = (object)obj == this.m_OnStepped;
				Delegate obj4;
				if ((object)obj == this.m_OnStepped)
				{
					this.m_OnStepped = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnStepped;
				}
				object obj5 = this + 184;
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

	public event Action<int> OnLanded
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnLanded;
			Action<int> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<int> onLanded;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onLanded = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<int>);
					onLanded = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnLanded;
				Delegate obj3;
				if ((object)obj == this.m_OnLanded)
				{
					this.m_OnLanded = onLanded;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnLanded;
				}
				object obj4 = this + 192;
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
			Delegate obj = this.m_OnLanded;
			Action<int> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<int> onLanded;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onLanded = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<int>);
					onLanded = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnLanded;
				Delegate obj3;
				if ((object)obj == this.m_OnLanded)
				{
					this.m_OnLanded = onLanded;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnLanded;
				}
				object obj4 = this + 192;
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

	private void OnDestroy()
	{
		if (spin != null)
		{
			spin.Cancel();
			spin.Dispose();
			spin = null;
		}
		if (punch != null)
		{
			TweenExtensions.Kill(punch);
		}
	}

	public void Spin(IReadOnlyList<TicketScannerConfig.ScanMultiplier> faces, int resultIndex, float waitDuration, float spinDuration)
	{
		if (spin != null)
		{
			spin.Cancel();
			spin.Dispose();
			spin = null;
		}
		int num = FindSmallestMultiplier(faces);
		SmallestMultiplier__BackingField = num;
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		spin = cancellationTokenSource;
		CancellationToken token = spin.Token;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CSpinAsync_003Ed__33 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	public void TurnGold()
	{
		//IL_0107: Expected I, but got Obj
		bool flag = shownFace == null;
		TMP_Text tMP_Text = faceText;
		IsGolden__BackingField = true;
		if (!flag)
		{
			TicketScannerConfig.ScanMultiplier scanMultiplier = shownFace;
			if (scanMultiplier.IsJackpot__BackingField)
			{
				Color color = jackpotColor;
				goto IL_00ff;
			}
		}
		if (!isShownFaceLanded)
		{
			if (~(IsGolden__BackingField ? 1u : 0u) == 0)
			{
				Color color = goldenSpinningColor;
			}
			else
			{
				Color color = spinningColor;
			}
		}
		else if (~(IsGolden__BackingField ? 1u : 0u) == 0)
		{
			Color color = goldenLandedColor;
		}
		else
		{
			Color color = landedColor;
		}
		goto IL_00ff;
		IL_00ff:
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v96 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
	}

	private UniTaskVoid SpinAsync(IReadOnlyList<TicketScannerConfig.ScanMultiplier> faces, int resultIndex, float waitDuration, float duration, CancellationToken cancellationToken)
	{
		//IL_004b: Expected VT, but got I4
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CSpinAsync_003Ed__33 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private float StepWeight(int step)
	{
		//IL_00b4: Invalid comparison between I4 and F4
		//IL_00c3: Expected F4, but got I4
		float num3;
		if (stepCount > 1)
		{
			float num = (float)step - 1f;
			float num2 = (float)stepCount - 1f;
			num3 = num / num2;
		}
		else
		{
			num3 = 1f;
		}
		float num4 = num3 * num3;
		bool flag = 0f > num4;
		float num5 = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > num4);
			num5 = 1f;
			if (!flag2)
			{
				num5 = num4;
			}
		}
		float num6 = slowdown - 1f;
		float num7 = num6 * num5;
		return num7 + 1f;
	}

	private float TotalStepWeight()
	{
		//IL_0103: Expected F4, but got I4
		//IL_00ea: Expected F4, but got I4
		//IL_006e: Expected F4, but got I4
		//IL_0077: Expected Obj, but got I4
		//IL_01c9: Invalid comparison between I4 and F4
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected Obj, but got Unknown
		//IL_0085: Expected F4, but got I4
		if (stepCount >= 1)
		{
			if (stepCount > 1)
			{
				float num = slowdown - 1f;
				float num2 = (float)stepCount - 1f;
				float num3 = 0f;
				object obj = 1;
				do
				{
					float num4 = (float)obj - 1f;
					float num5 = num4 / num2;
					float num6 = num5 * num5;
					if (0f > num6)
					{
						num6 = 0f;
					}
					else if (num6 > 1f)
					{
						num6 = 1f;
					}
					obj++;
					float num7 = num * num6;
					float num8 = num7 + 1f;
					num3 += num8;
				}
				while ((nint)obj <= stepCount);
				return num3;
			}
			float num9 = slowdown - 1f;
			float num10 = num9 + 1f;
			float num11 = 0f;
			float num12 = default;
			num11 = num12;
			do
			{
				num11 += num10;
			}
			while (stepCount != 1);
			return num11;
		}
		return 0f;
	}

	private unsafe void Land(TicketScannerConfig.ScanMultiplier face)
	{
		//IL_0060: Expected I, but got Obj
		//IL_0070: Expected Obj, but got I
		//IL_008c: Expected VT, but got Ref
		ShowFace(face, isLanded: true);
		if (punch != null)
		{
			TweenExtensions.Kill(punch, complete: true);
		}
		Transform target = faceText.transform;
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ rcx_v4 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj = 0;
		object obj2 = default;
		float elasticity = default;
		Tweener tweener = ShortcutExtensions.DOPunchScale(target, (Vector3)(&obj2), landedPunchDuration, 1, elasticity);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		punch = tween;
		Action<int> onLanded = this.m_OnLanded;
		if (this.m_OnLanded != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v109 @ rcx_v9 (System.Action`1<System.Int32>)+18] (should have been resolved before IL gen)");
		}
	}

	private void ShowFace(TicketScannerConfig.ScanMultiplier face, bool isLanded)
	{
		//IL_002c: Expected I4, but got Obj
		//IL_0050: Expected I, but got Obj
		//IL_0156: Expected I, but got Obj
		shownFace = face;
		isShownFaceLanded = isLanded;
		TMP_Text tMP_Text = faceText;
		object obj = default;
		object arg = (int)obj;
		string text = string.Format(faceFormat, arg);
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v122 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		bool flag = shownFace == null;
		TMP_Text tMP_Text2 = faceText;
		if (!flag)
		{
			TicketScannerConfig.ScanMultiplier scanMultiplier = shownFace;
			if (scanMultiplier.IsJackpot__BackingField)
			{
				Color color = jackpotColor;
				goto IL_014e;
			}
		}
		if (!isShownFaceLanded)
		{
			if (~(IsGolden__BackingField ? 1u : 0u) == 0)
			{
				Color color = goldenSpinningColor;
			}
			else
			{
				Color color = spinningColor;
			}
		}
		else if (~(IsGolden__BackingField ? 1u : 0u) == 0)
		{
			Color color = goldenLandedColor;
		}
		else
		{
			Color color = landedColor;
		}
		goto IL_014e;
		IL_014e:
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v204 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
	}

	private void ShowWaitingFace()
	{
		//IL_0029: Expected I, but got Obj
		//IL_012f: Expected I, but got Obj
		shownFace = null;
		TMP_Text tMP_Text = faceText;
		isShownFaceLanded = false;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v17 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		bool flag = shownFace == null;
		TMP_Text tMP_Text2 = faceText;
		if (!flag)
		{
			TicketScannerConfig.ScanMultiplier scanMultiplier = shownFace;
			if (scanMultiplier.IsJackpot__BackingField)
			{
				Color color = jackpotColor;
				goto IL_0127;
			}
		}
		if (!isShownFaceLanded)
		{
			if (~(IsGolden__BackingField ? 1u : 0u) == 0)
			{
				Color color = goldenSpinningColor;
			}
			else
			{
				Color color = spinningColor;
			}
		}
		else if (~(IsGolden__BackingField ? 1u : 0u) == 0)
		{
			Color color = goldenLandedColor;
		}
		else
		{
			Color color = landedColor;
		}
		goto IL_0127;
		IL_0127:
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v164 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
	}

	private unsafe Color GetShownFaceColor()
	{
		//IL_00fe: Expected F4, but got VT
		//IL_00f9: Expected native int or pointer, but got VT
		//IL_00ea: Expected F4, but got VT
		//IL_00e5: Expected native int or pointer, but got VT
		//IL_00bd: Expected F4, but got VT
		//IL_00b8: Expected native int or pointer, but got VT
		//IL_005a: Expected F4, but got VT
		//IL_0055: Expected native int or pointer, but got VT
		//IL_00a9: Expected F4, but got VT
		//IL_00a4: Expected native int or pointer, but got VT
		Color color = default;
		if (shownFace != null)
		{
			TicketScannerConfig.ScanMultiplier scanMultiplier = shownFace;
			if (scanMultiplier.IsJackpot__BackingField)
			{
				((Color*)(nint)color)->r = (float)jackpotColor;
				return color;
			}
		}
		if (!isShownFaceLanded)
		{
			if (~(IsGolden__BackingField ? 1u : 0u) == 0)
			{
				((Color*)(nint)color)->r = (float)goldenSpinningColor;
				return color;
			}
			((Color*)(nint)color)->r = (float)spinningColor;
			return color;
		}
		if (~(IsGolden__BackingField ? 1u : 0u) == 0)
		{
			((Color*)(nint)color)->r = (float)goldenLandedColor;
			return color;
		}
		((Color*)(nint)color)->r = (float)landedColor;
		return color;
	}

	private static int FindSmallestMultiplier(IReadOnlyList<TicketScannerConfig.ScanMultiplier> faces)
	{
		//IL_01f6: Expected Obj, but got I4
		//IL_01ff: Expected Obj, but got I4
		//IL_01de: Expected I4, but got Obj
		//IL_02f7: Expected I, but got Obj
		//IL_0070: Expected Obj, but got I4
		//IL_0015: Expected Obj, but got I
		//IL_001e: Expected Obj, but got I4
		//IL_007d: Expected I, but got Obj
		//IL_0168: Expected Obj, but got I
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_00b5: Expected Obj, but got I
		//IL_00be: Expected Obj, but got I4
		//IL_01ab: Expected Obj, but got I
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected Obj, but got Unknown
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		bool flag = faces == null;
		object obj = 0;
		object obj2 = 0;
		int num = 2147483647;
		if (!flag)
		{
			object obj11 = default;
			object obj20 = default;
			object obj21 = default;
			object obj22 = default;
			while (true)
			{
				nint num2 = (nint)faces;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0055;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+90]");
				object obj3 = 0;
				object obj4 = 0;
				while (true)
				{
					object obj5 = obj4 + obj4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ r8_v2+v142 @ rax_v19*8]");
					if (0 == (nint)typeof(IReadOnlyCollection<TicketScannerConfig.ScanMultiplier>))
					{
						break;
					}
					obj4++;
					object obj6 = obj4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+126]");
					if ((nint)obj6 < 0)
					{
						continue;
					}
					goto IL_0055;
				}
				object obj7 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ r8_v2+8+v240 @ rcx_v19*8]");
				object obj8 = (nint)0 + (nint)19;
				object obj9 = obj8 << 4;
				object obj10 = obj9 + num2;
				goto IL_029f;
				IL_029f:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v245 @ rdx_v3] (should have been resolved before IL gen)");
				object obj19;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
				{
					nint num3 = (nint)faces;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_00f5;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+90]");
					object obj12 = 0;
					object obj13 = 0;
					while (true)
					{
						object obj14 = obj13 + obj13;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ r8_v8+v279 @ rcx_v12*8]");
						if (0 == (nint)typeof(IReadOnlyList<TicketScannerConfig.ScanMultiplier>))
						{
							break;
						}
						obj13++;
						object obj15 = obj13;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+126]");
						if ((nint)obj15 < 0)
						{
							continue;
						}
						goto IL_00f5;
					}
					object obj16 = obj13 + obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ r8_v8+8+v333 @ rcx_v14*8]");
					object obj17 = (nint)0 + (nint)19;
					object obj18 = obj17 << 4;
					obj19 = obj18 + num3;
					goto IL_02c8;
				}
				return num;
				IL_02c8:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v339 @ r8_v3] (should have been resolved before IL gen)");
				if (obj20 == null)
				{
					break;
				}
				int num4 = num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rax_v10+10]");
				if ((nint)num4 >= (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rax_v10+10]");
					num = 0;
				}
				obj2++;
				obj = obj2;
				continue;
				IL_00f5:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				obj19 = obj21;
				goto IL_02c8;
				IL_0055:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				obj10 = obj22;
				obj3 = 0;
				goto IL_029f;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	private void CancelSpin()
	{
		if (spin != null)
		{
			spin.Cancel();
			spin.Dispose();
			spin = null;
		}
	}

	public TicketScannerMultiplierReel()
	{
		//IL_0050: Expected VT, but got I
		//IL_006d: Expected VT, but got I
		//IL_008a: Expected VT, but got I
		//IL_00a7: Expected VT, but got I
		//IL_00c4: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929603]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		faceFormat = "×{0}";
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F539D0]");
		spinningColor = (Color)0;
		stepCount = 14;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F539C0]");
		goldenSpinningColor = (Color)0;
		slowdown = 6f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		landedColor = (Color)0;
		landedPunch = 0.4f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F539A0]");
		jackpotColor = (Color)0;
		landedPunchDuration = 0.4f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F539F0]");
		goldenLandedColor = (Color)0;
		SmallestMultiplier__BackingField = 1;
		base._002Ector();
	}
}
