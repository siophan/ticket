using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.AttractAttentionAnimations;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using GameScripts.TicketScanners.Display;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.UI.Common;
using GameScripts.Upgrades;
using TMPro;
using UnityEngine;

namespace GameScripts.TicketScanners.Common;

public class TicketScanner : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CScanWaitingTicketsAsync_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public TicketScanner _003C_003E4__this;

		public CancellationToken cancellationToken;

		private TicketTierId _003CbestTier_003E5__2;

		private TicketScannerConfig.ScanMultiplier[] _003CscanFaces_003E5__3;

		private int _003CfaceIndex_003E5__4;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_009b: Expected Obj, but got I4
			//IL_00a4: Expected Obj, but got I4
			//IL_00b0: Expected VT, but got Ref
			//IL_003f: Expected VT, but got I4
			//IL_004e: Expected I4, but got I8
			//IL_0057: Expected Obj, but got I4
			//IL_0060: Expected Obj, but got I4
			//IL_0070: Expected F4, but got I4
			//IL_007f: Expected VT, but got Ref
			//IL_05f7: Expected native int or pointer, but got VT
			//IL_0829: Expected I4, but got I8
			//IL_0824: Expected native int or pointer, but got VT
			//IL_0832: Unknown result type (might be due to invalid IL or missing references)
			//IL_0837: Expected Obj, but got Unknown
			//IL_0612: Expected I4, but got Obj
			//IL_010c: Expected I4, but got Obj
			//IL_02b7: Expected Obj, but got I4
			//IL_031e: Expected native int or pointer, but got VT
			//IL_03a1: Expected native int or pointer, but got VT
			//IL_03ce: Expected native int or pointer, but got VT
			//IL_0720: Unknown result type (might be due to invalid IL or missing references)
			//IL_0725: Expected Obj, but got Unknown
			//IL_037b: Expected I4, but got Obj
			//IL_037b: Expected I4, but got Obj
			//IL_07f2: Expected I4, but got F4
			//IL_07f2: Expected VT, but got I4
			//IL_0530: Expected Obj, but got I4
			//IL_062d: Expected native int or pointer, but got VT
			//IL_063a: Expected native int or pointer, but got VT
			//IL_0648: Unknown result type (might be due to invalid IL or missing references)
			//IL_064d: Expected VT, but got Unknown
			//IL_065e: Expected Ref, but got VT
			//IL_065e: Expected Ref, but got VT
			//IL_0543: Expected Obj, but got I4
			TicketScanner ticketScanner = _003C_003E4__this;
			UniTask.Awaiter awaiter = default;
			object obj;
			object obj2;
			TicketScannerConfig.ScanMultiplier[] array;
			UniTask.Awaiter awaiter2 = default;
			_003CScanWaitingTicketsAsync_003Ed__65 obj3;
			float num;
			if (_003C_003E1__state == 0)
			{
				awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				obj = 0;
				obj2 = 0;
				array = null;
				num = 0f;
				awaiter2 = _003C_003Eu__1;
				obj3 = (_003CScanWaitingTicketsAsync_003Ed__65)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				goto IL_0599;
			}
			ticketScanner.isScanning = true;
			obj = 0;
			obj2 = 0;
			array = null;
			obj3 = (_003CScanWaitingTicketsAsync_003Ed__65)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			goto IL_0805;
			IL_0805:
			Queue<Ticket> waitingTickets = ticketScanner.waitingTickets;
			if (waitingTickets._size <= 0)
			{
				ticketScanner.isScanning = false;
				TicketScannerDisplay display = ticketScanner.display;
				display.isScanning = false;
				if ((nint)display.resultHold <= 0)
				{
					display.ShowPrompt();
				}
				((_003CScanWaitingTicketsAsync_003Ed__65*)(nint)obj3)->_003C_003E1__state = -2;
				object obj4 = obj3 + 8;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
				return;
			}
			List<Ticket> scannedTickets = ticketScanner.scannedTickets;
			int version = scannedTickets._version + 1;
			scannedTickets._version = version;
			scannedTickets._size = (int)array;
			if (scannedTickets._size > 0)
			{
				Array.Clear(scannedTickets._items, 0, scannedTickets._size);
			}
			object obj5 = default;
			Queue<Ticket> waitingTickets2;
			do
			{
				List<System.__Canon> scannedTickets2 = (List<System.__Canon>)(object)ticketScanner.scannedTickets;
				System.__Canon _Canon = ((Queue<System.__Canon>)(object)ticketScanner.waitingTickets).Dequeue();
				int version2 = scannedTickets2._version + 1;
				scannedTickets2._version = version2;
				System.__Canon[] items = scannedTickets2._items;
				int size = scannedTickets2._size;
				if (scannedTickets2._size >= items.Length)
				{
					scannedTickets2.AddWithResize(_Canon);
				}
				else
				{
					int size2 = scannedTickets2._size + 1;
					scannedTickets2._size = size2;
					items[size] = _Canon;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				if ((nint)obj5 <= 0)
				{
					break;
				}
				waitingTickets2 = ticketScanner.waitingTickets;
			}
			while (waitingTickets2._size > 0);
			List<Ticket> scannedTickets3 = ticketScanner.scannedTickets;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1682 @ rax_v23+48]");
			TicketTierId ticketTierId = TicketTierId.Common;
			object obj6 = 1;
			while ((nint)obj6 < scannedTickets3._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1898 @ rax_v62+48]");
				if ((nint)0 > (nint)ticketTierId)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1834 @ rax_v64+48]");
					ticketTierId = TicketTierId.Common;
				}
				obj6++;
			}
			_003CScanWaitingTicketsAsync_003Ed__65 obj7 = default;
			((_003CScanWaitingTicketsAsync_003Ed__65*)(nint)obj7)->_003CbestTier_003E5__2 = ticketTierId;
			bool flag = ticketScanner.faces != null;
			TicketScannerConfig.ScanMultiplier[] array2 = ticketScanner.faces;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si r8d,xmm0\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si edx,xmm6\"");
				array2 = (ticketScanner.faces = ticketScanner.config.BuildFaces((int)typeof(IUpgradesService), (int)ticketScanner.upgradesService));
			}
			System.Runtime.CompilerServices.Unsafe.Write(&((_003CScanWaitingTicketsAsync_003Ed__65*)(nint)obj7)->_003CscanFaces_003E5__3, array2);
			int num2 = ticketScanner.config.RollFaceIndex(obj7._003CscanFaces_003E5__3);
			((_003CScanWaitingTicketsAsync_003Ed__65*)(nint)obj7)->_003CfaceIndex_003E5__4 = num2;
			TicketScannerDisplay display2 = ticketScanner.display;
			TicketScannerConfig config = ticketScanner.config;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
			TicketTiersConfig.TicketTierConfig config2 = ticketScanner.tiersConfig.GetConfig(obj7._003CbestTier_003E5__2);
			display2.isScanning = true;
			display2.scanTier = config2;
			int num3 = default;
			float num4 = default;
			float reelSpinDuration = default;
			display2.scan.StartScan(config.ScanDuration__BackingField, config2, obj7._003CscanFaces_003E5__3, num3, num4, reelSpinDuration);
			if ((nint)display2.resultHold <= 0)
			{
				((UIPanel)display2.prompt).HideRoot();
				((UIPanel)display2.scan).HideRoot();
				((UIPanel)display2.win).HideRoot();
				((UIPanel)display2.scan).ShowRoot();
				display2.ShowTier(display2.scanTier);
			}
			Action<TicketTierId> onScanStarted = ticketScanner.m_OnScanStarted;
			if (ticketScanner.m_OnScanStarted != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2071 @ rcx_v30 (System.Action`1<GameScripts.TicketTiers.TicketTierId>)+18] (should have been resolved before IL gen)");
			}
			float scanDuration = ticketScanner.ScanDuration;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm0\"");
			if (obj2 == null)
			{
				obj2 = 1;
			}
			TimeSpan delayTimeSpan = TimeSpan.FromSeconds(0.0);
			if (obj == null)
			{
				obj = 1;
			}
			UniTask uniTask = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, (CancellationToken)num3, (byte)(int)num4 != 0);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj8 = default;
			bool flag2 = obj8 == null;
			array = null;
			PlayerLoopTiming playerLoopTiming = PlayerLoopTiming.Update;
			bool flag3 = false;
			num = config.ScanDuration__BackingField;
			awaiter = awaiter;
			obj3 = obj7;
			if (!flag2)
			{
				goto IL_0599;
			}
			((_003CScanWaitingTicketsAsync_003Ed__65*)(nint)obj7)->_003C_003E1__state = 0;
			System.Runtime.CompilerServices.Unsafe.Write(&((_003CScanWaitingTicketsAsync_003Ed__65*)(nint)obj7)->_003C_003Eu__1, awaiter);
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)(obj7 + 8);
			((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref *(_003CScanWaitingTicketsAsync_003Ed__65*)obj7);
			return;
			IL_0599:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			TicketScannerConfig.ScanMultiplier[] array3 = obj3._003CscanFaces_003E5__3;
			int num5 = obj3._003CfaceIndex_003E5__4;
			ticketScanner.PayOut(ticketScanner.scannedTickets, obj3._003CbestTier_003E5__2, array3[num5]);
			System.Runtime.CompilerServices.Unsafe.Write(&((_003CScanWaitingTicketsAsync_003Ed__65*)(nint)obj3)->_003CscanFaces_003E5__3, array);
			playerLoopTiming = (PlayerLoopTiming)array3[num5];
			flag3 = (byte)obj3._003CbestTier_003E5__2 != 0;
			goto IL_0805;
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

	[StructLayout((LayoutKind)3)]
	private struct _003CTakeInAsync_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public Ticket ticket;

		public TicketScanner _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0214: Expected F4, but got VT
			//IL_021f: Expected VT, but got I4
			//IL_022e: Expected I4, but got I8
			//IL_0237: Expected VT, but got I4
			//IL_024a: Expected Obj, but got I4
			//IL_0015: Expected Obj, but got I4
			//IL_01da: Expected VT, but got I4
			//IL_01e9: Expected I4, but got I8
			//IL_01f2: Expected VT, but got I4
			//IL_0205: Expected Obj, but got I4
			//IL_019e: Expected VT, but got I4
			//IL_01ad: Expected I4, but got I8
			//IL_01b6: Expected VT, but got I4
			//IL_02cd: Expected Obj, but got I4
			//IL_0589: Invalid comparison between VT and I4
			//IL_05a0: Expected Obj, but got I4
			//IL_05ad: Expected VT, but got Obj
			//IL_04a4: Expected I4, but got I8
			//IL_04af: Expected Obj, but got Ref
			//IL_00ed: Expected VT, but got I4
			//IL_00ed: Expected F4, but got VT
			//IL_05c9: Invalid comparison between VT and I4
			//IL_030e: Expected Obj, but got I4
			//IL_031b: Expected VT, but got Obj
			//IL_0349: Expected VT, but got Ref
			//IL_0357: Expected Ref, but got VT
			//IL_0511: Invalid comparison between VT and I4
			//IL_0535: Expected Obj, but got I4
			//IL_0432: Expected VT, but got Ref
			//IL_0440: Expected Ref, but got VT
			//IL_0144: Expected Obj, but got I4
			//IL_0171: Expected VT, but got Ref
			//IL_017f: Expected Ref, but got VT
			TicketScanner ticketScanner = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			object obj2;
			UniTask.Awaiter awaiter3 = default;
			CancellationToken cancellationToken = default;
			bool flag2 = default;
			Transform rig;
			UniTask.Awaiter awaiter;
			UniTask.Awaiter awaiter4;
			if (!flag)
			{
				object obj = _003C_003E1__state - 1;
				if (flag)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					obj2 = 0;
					goto IL_0361;
				}
				if ((nint)obj == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					goto IL_044a;
				}
				TicketFlight flight = ticket.Flight;
				float time = Time.time;
				float num = ticketScanner.pullInDuration + ticketScanner.insertHoldDuration;
				float num2 = num + ticketScanner.lastSlotArrivalTime;
				float num3 = time + ticketScanner.baseFlightDuration;
				if (num3 < num2)
				{
					num3 = num2;
				}
				ticketScanner.lastSlotArrivalTime = num3;
				float time2 = Time.time;
				UniTask uniTask = flight.FlyTo(ticketScanner.slotEntry, ticketScanner.rig, (float)cancellationToken, (CancellationToken)flag2);
				bool flag3 = awaiter3 == (UniTask.Awaiter)(object)0;
				awaiter4 = awaiter3;
				rig = ticketScanner.rig;
				obj2 = 1;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					int num4 = default;
					bool flag4 = num4 != 0;
					awaiter4 = awaiter3;
					rig = ticketScanner.rig;
					obj2 = 1;
					if (!flag4)
					{
						_003C_003E1__state = num4;
						_003C_003Eu__1 = awaiter3;
						AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
				}
			}
			else
			{
				float time2 = (float)_003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				awaiter3 = _003C_003Eu__1;
				obj2 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			Action onTicketInserted = ticketScanner.m_OnTicketInserted;
			if (ticketScanner.m_OnTicketInserted != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v350.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			TimeSpan delayTimeSpan = TimeSpan.FromSeconds(ticketScanner.insertHoldDuration);
			if (obj2 == null)
			{
				obj2 = 1;
			}
			UniTask uniTask2 = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken, flag2);
			bool flag5 = awaiter3 == (UniTask.Awaiter)(object)0;
			awaiter4 = awaiter3;
			rig = (Transform)8;
			awaiter = (UniTask.Awaiter)uniTask2.source;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj3 = default;
				bool flag6 = obj3 != null;
				awaiter4 = awaiter3;
				rig = (Transform)8;
				awaiter = (UniTask.Awaiter)uniTask2.source;
				if (!flag6)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder2 = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			goto IL_0361;
			IL_0361:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			TicketFlight flight2 = ticket.Flight;
			UniTask uniTask3 = flight2.SlideTo(ticketScanner.slotInside, ticketScanner.pullInDuration, cancellationToken);
			if (obj2 == null)
			{
			}
			bool flag7 = awaiter3 == (UniTask.Awaiter)(object)0;
			awaiter4 = awaiter3;
			if (!flag7)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj4 = default;
				bool flag8 = obj4 != null;
				awaiter4 = awaiter3;
				if (!flag8)
				{
					_003C_003E1__state = 2;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder3 = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			goto IL_044a;
			IL_044a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			GameObject gameObject = ticket.gameObject;
			gameObject.SetActive(value: false);
			ticketScanner.WaitForScan(ticket, this.cancellationToken);
			_003C_003E1__state = -2;
			object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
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

	private int MachineNumber__BackingField = 1;

	private Transform rig;

	private Transform slotEntry;

	private Transform slotInside;

	private TicketScannerDisplay display;

	private TicketScannerSlotGlow slotGlow;

	private float baseFlightDuration = 0.5f;

	private float insertHoldDuration = 0.15f;

	private float pullInDuration = 0.3f;

	private readonly List<Ticket> queuedTickets;

	private readonly Queue<Ticket> waitingTickets;

	private readonly List<Ticket> scannedTickets;

	private ICurrencyService currencyService;

	private IUpgradesService upgradesService;

	private TicketScannerConfig config;

	private TicketTiersConfig tiersConfig;

	private float lastSlotArrivalTime;

	private bool isScanning;

	private TicketScannerConfig.ScanMultiplier[] faces;

	private Action m_OnTicketInserted;

	private Action<TicketTierId> m_OnScanStarted;

	private Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> m_OnTicketPaidOut;

	private Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> m_OnScanPaidOut;

	public int Id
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

	public int MachineNumber
	{
		get
		{
			return MachineNumber__BackingField;
		}
		private set
		{
			MachineNumber__BackingField = value;
		}
	}

	public bool IsBought
	{
		get
		{
			//IL_003e: Expected I4, but got Obj
			//IL_001a: Invalid comparison between F4 and I4
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				bool flag = 1f < (float)MachineNumber__BackingField;
				return !flag;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsScanning => isScanning;

	public bool HasRoom
	{
		get
		{
			//IL_00b8: Expected I4, but got Obj
			//IL_0045: Expected Obj, but got I4
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Expected I4, but got Unknown
			List<Ticket> list = queuedTickets;
			if (queuedTickets != null)
			{
				int queueCapacity = QueueCapacity;
				object obj = list._size - queueCapacity;
				int num = list._size ^ queueCapacity;
				int num2 = list._size ^ obj;
				int num3 = num & num2;
				bool flag = num3 < 0;
				bool flag2 = (nint)obj < 0;
				return flag2 != flag;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public IReadOnlyList<Ticket> QueuedTickets => queuedTickets;

	private int QueueCapacity
	{
		get
		{
			//IL_004b: Expected I4, but got Obj
			TicketScannerConfig ticketScannerConfig = config;
			if ((object)config != null && upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
				int result = default;
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	private float ScanDuration
	{
		get
		{
			TicketScannerConfig ticketScannerConfig = config;
			if ((object)config != null && upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				return ticketScannerConfig.ScanDuration__BackingField;
			}
			throw new NullReferenceException();
		}
	}

	private float SlotCycleDuration => pullInDuration + insertHoldDuration;

	private bool IsBulkScanning
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj2 = default;
				object obj = obj2 ^ obj2;
				object obj3 = obj2 & obj;
				bool flag = (nint)obj3 < 0;
				bool flag2 = (nint)obj2 < 0;
				bool flag3 = obj2 == null;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private TicketScannerConfig.ScanMultiplier[] Faces
	{
		get
		{
			//IL_009f: Expected I4, but got Obj
			bool flag = faces != null;
			TicketScannerConfig.ScanMultiplier[] result = faces;
			if (!flag)
			{
				if (upgradesService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si esi,xmm0\"");
					if (upgradesService != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si r8d,xmm0\"");
						if ((object)config != null)
						{
							int jackpotMultiplier = default;
							result = (faces = config.BuildFaces(jackpotMultiplier, (int)upgradesService));
							goto IL_00ba;
						}
					}
				}
				return (TicketScannerConfig.ScanMultiplier[])(object)new NullReferenceException();
			}
			goto IL_00ba;
			IL_00ba:
			return result;
		}
	}

	public event Action OnTicketInserted
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnTicketInserted;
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
				bool flag3 = (object)obj == this.m_OnTicketInserted;
				Delegate obj4;
				if ((object)obj == this.m_OnTicketInserted)
				{
					this.m_OnTicketInserted = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnTicketInserted;
				}
				object obj5 = this + 168;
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
			Delegate obj = this.m_OnTicketInserted;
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
				bool flag3 = (object)obj == this.m_OnTicketInserted;
				Delegate obj4;
				if ((object)obj == this.m_OnTicketInserted)
				{
					this.m_OnTicketInserted = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnTicketInserted;
				}
				object obj5 = this + 168;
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

	public event Action<TicketTierId> OnScanStarted
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnScanStarted;
			Action<TicketTierId> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<TicketTierId> onScanStarted;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onScanStarted = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<TicketTierId>);
					onScanStarted = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnScanStarted;
				Delegate obj3;
				if ((object)obj == this.m_OnScanStarted)
				{
					this.m_OnScanStarted = onScanStarted;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnScanStarted;
				}
				object obj4 = this + 176;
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
			Delegate obj = this.m_OnScanStarted;
			Action<TicketTierId> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<TicketTierId> onScanStarted;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onScanStarted = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<TicketTierId>);
					onScanStarted = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnScanStarted;
				Delegate obj3;
				if ((object)obj == this.m_OnScanStarted)
				{
					this.m_OnScanStarted = onScanStarted;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnScanStarted;
				}
				object obj4 = this + 176;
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

	public event Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> OnTicketPaidOut
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnTicketPaidOut;
			Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> onTicketPaidOut;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onTicketPaidOut = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price>);
					onTicketPaidOut = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnTicketPaidOut;
				Delegate obj3;
				if ((object)obj == this.m_OnTicketPaidOut)
				{
					this.m_OnTicketPaidOut = onTicketPaidOut;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnTicketPaidOut;
				}
				object obj4 = this + 184;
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
			Delegate obj = this.m_OnTicketPaidOut;
			Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> onTicketPaidOut;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onTicketPaidOut = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price>);
					onTicketPaidOut = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnTicketPaidOut;
				Delegate obj3;
				if ((object)obj == this.m_OnTicketPaidOut)
				{
					this.m_OnTicketPaidOut = onTicketPaidOut;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnTicketPaidOut;
				}
				object obj4 = this + 184;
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

	public event Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> OnScanPaidOut
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnScanPaidOut;
			Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> onScanPaidOut;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onScanPaidOut = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price>);
					onScanPaidOut = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnScanPaidOut;
				Delegate obj3;
				if ((object)obj == this.m_OnScanPaidOut)
				{
					this.m_OnScanPaidOut = onScanPaidOut;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnScanPaidOut;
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
			Delegate obj = this.m_OnScanPaidOut;
			Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> onScanPaidOut;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onScanPaidOut = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price>);
					onScanPaidOut = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnScanPaidOut;
				Delegate obj3;
				if ((object)obj == this.m_OnScanPaidOut)
				{
					this.m_OnScanPaidOut = onScanPaidOut;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnScanPaidOut;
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

	private void Construct(ICurrencyService currencyService, IUpgradesService upgradesService, IConfigsProvider configsProvider)
	{
		this.currencyService = currencyService;
		this.upgradesService = upgradesService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		TicketScannerConfig ticketScannerConfig = default;
		config = ticketScannerConfig;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		TicketTiersConfig ticketTiersConfig = default;
		tiersConfig = ticketTiersConfig;
		Action<UpgradeRank> action = OnUpgradePurchased;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void Start()
	{
		TicketScannerDisplay ticketScannerDisplay = display;
		ticketScannerDisplay.isScanning = false;
		if ((nint)ticketScannerDisplay.resultHold <= 0)
		{
			ticketScannerDisplay.ShowPrompt();
		}
		ShowQueueFill();
	}

	private void OnDestroy()
	{
		if (upgradesService != null)
		{
			Action<UpgradeRank> action = OnUpgradePurchased;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	public void Accept(Ticket ticket)
	{
		List<System.__Canon> list = (List<System.__Canon>)(object)queuedTickets;
		int version = list._version + 1;
		list._version = version;
		System.__Canon[] items = list._items;
		if (list._size >= items.Length)
		{
			list.AddWithResize((System.__Canon)(object)ticket);
		}
		else
		{
			int size = list._size + 1;
			list._size = size;
			int num = default;
			items[num] = (System.__Canon)(object)ticket;
		}
		ShowQueueFill();
		CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CTakeInAsync_003Ed__62 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	public unsafe void RestoreQueuedTicket(Ticket ticket)
	{
		//IL_0125: Expected VT, but got Ref
		//IL_0125: Expected VT, but got Ref
		List<System.__Canon> list = (List<System.__Canon>)(object)queuedTickets;
		int version = list._version + 1;
		list._version = version;
		System.__Canon[] items = list._items;
		if (list._size >= items.Length)
		{
			list.AddWithResize((System.__Canon)(object)ticket);
		}
		else
		{
			int size = list._size + 1;
			list._size = size;
			int num = default;
			items[num] = (System.__Canon)(object)ticket;
		}
		ShowQueueFill();
		Transform transform = ticket.transform;
		transform.SetParent(rig, worldPositionStays: false);
		Transform transform2 = ticket.transform;
		Vector3 position = slotInside.position;
		Quaternion rotation = slotInside.rotation;
		object obj = default;
		object obj2 = default;
		transform2.SetPositionAndRotation((Vector3)(&obj), (Quaternion)(&obj2));
		GameObject gameObject = ticket.gameObject;
		gameObject.SetActive(value: false);
		CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
		WaitForScan(ticket, cancellationTokenOnDestroy);
	}

	public void PulseQueue()
	{
		//IL_003b: Expected I, but got Obj
		//IL_004b: Expected Obj, but got I
		//IL_005b: Expected Obj, but got I
		TicketScannerDisplay ticketScannerDisplay = display;
		TicketScannerQueueView queue = ticketScannerDisplay.queue;
		AttractAnimation pulse = queue.pulse;
		nint num = (nint)pulse;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+180]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rdx_v1 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+188]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v54 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private UniTaskVoid TakeInAsync(Ticket ticket, CancellationToken cancellationToken)
	{
		//IL_0013: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CTakeInAsync_003Ed__62 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private void WaitForScan(Ticket ticket, CancellationToken cancellationToken)
	{
		((Queue<System.__Canon>)(object)waitingTickets).Enqueue((System.__Canon)(object)ticket);
		if (!isScanning)
		{
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
			_003CScanWaitingTicketsAsync_003Ed__65 stateMachine = default;
			asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}
	}

	private float ReserveFlightDuration()
	{
		float time = Time.time;
		float num = pullInDuration + insertHoldDuration;
		float num2 = time + baseFlightDuration;
		float num3 = num + lastSlotArrivalTime;
		if (num2 < num3)
		{
			num2 = num3;
		}
		lastSlotArrivalTime = num2;
		float time2 = Time.time;
		return num2 - time2;
	}

	private UniTaskVoid ScanWaitingTicketsAsync(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CScanWaitingTicketsAsync_003Ed__65 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private void TakeTicketsToScan()
	{
		List<Ticket> list = scannedTickets;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		int num = default;
		object obj = default;
		Queue<Ticket> queue;
		do
		{
			List<System.__Canon> list2 = (List<System.__Canon>)(object)scannedTickets;
			System.__Canon _Canon = ((Queue<System.__Canon>)(object)waitingTickets).Dequeue();
			int version2 = list2._version + 1;
			list2._version = version2;
			System.__Canon[] items = list2._items;
			if (list2._size >= items.Length)
			{
				list2.AddWithResize(_Canon);
			}
			else
			{
				int size = list2._size + 1;
				list2._size = size;
				items[num] = _Canon;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			if ((nint)obj > 0)
			{
				queue = waitingTickets;
				continue;
			}
			break;
		}
		while (queue._size > 0);
	}

	private static TicketTierId FindBestTier(List<Ticket> tickets)
	{
		//IL_00ff: Expected I4, but got Obj
		//IL_005d: Expected Obj, but got I4
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		if (tickets != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rax_v3+48]");
				TicketTierId ticketTierId = TicketTierId.Common;
				object obj2 = 1;
				object obj3 = default;
				object obj4 = default;
				while (true)
				{
					if ((nint)obj2 < tickets._size)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						if (obj3 == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v34 @ rax_v7+48]");
						if ((nint)0 > (nint)ticketTierId)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
							if (obj4 == null)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v9+48]");
							ticketTierId = TicketTierId.Common;
						}
						obj2++;
						continue;
					}
					return ticketTierId;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (TicketTierId)ex;
	}

	private void PayOut(List<Ticket> tickets, TicketTierId bestTier, TicketScannerConfig.ScanMultiplier face)
	{
		throw new Exception("Decompilation failed: Stack state not settling! (500001 blocks already visited)");
	}

	private void OnUpgradePurchased(UpgradeRank rank)
	{
		//IL_0031: Invalid comparison between VT and I4
		//IL_004e: Invalid comparison between VT and I4
		//IL_006b: Invalid comparison between VT and I4
		if ((bool)this)
		{
			if (rank != (UpgradeRank)(object)7)
			{
				if (rank == (UpgradeRank)(object)15 || rank == (UpgradeRank)(object)25)
				{
					faces = null;
				}
			}
			else
			{
				ShowQueueFill();
			}
		}
		else
		{
			Action<UpgradeRank> action = OnUpgradePurchased;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private unsafe void ShowQueueFill()
	{
		//IL_0048: Invalid comparison between VT and I4
		//IL_0200: Expected I4, but got Obj
		//IL_020d: Expected I4, but got Obj
		//IL_00b7: Expected I, but got Obj
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected Obj, but got Unknown
		//IL_0121: Expected VT, but got Obj
		//IL_0079: Expected I, but got Obj
		//IL_009b: Expected VT, but got I4
		//IL_00a9: Expected VT, but got Obj
		//IL_012e: Expected I, but got Obj
		//IL_0246: Expected VT, but got Ref
		List<Ticket> list = queuedTickets;
		TicketScannerDisplay ticketScannerDisplay = display;
		int queueCapacity = QueueCapacity;
		TicketScannerQueueView queue = ticketScannerDisplay.queue;
		Color color = default;
		if ((Color)queue.roomColor == (Color)(object)0)
		{
			TMP_Text fillText = queue.fillText;
			nint num = (nint)fillText;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v293 @ r8_v12 (Il2CppClass<TMPro.TMP_Text>)+290] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DBE0");
			queue.roomColor = (Color?)(object)0;
			_ = 0;
			object obj = default;
			color = (Color)obj;
		}
		TMP_Text fillText2 = queue.fillText;
		object obj2 = default;
		object arg = (int)obj2;
		object obj3 = default;
		object arg2 = (int)obj3;
		string text = string.Format(queue.format, arg, arg2);
		nint num2 = (nint)fillText2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v358 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text fillText3 = queue.fillText;
		if (list._size >= queueCapacity)
		{
			Color fullColor = queue.fullColor;
		}
		else
		{
			object obj4 = queue + 72;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
			object obj5 = default;
			Color fullColor = (Color)obj5;
		}
		nint num3 = (nint)fillText3;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v380 @ r8_v9 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		List<Ticket> list2 = queuedTickets;
		int queueCapacity2 = QueueCapacity;
		TicketScannerSlotGlow ticketScannerSlotGlow = slotGlow;
		if (list2._size >= queueCapacity2)
		{
			if (!ticketScannerSlotGlow.IsOpen__BackingField)
			{
				return;
			}
			ticketScannerSlotGlow.IsOpen__BackingField = false;
		}
		else
		{
			if (ticketScannerSlotGlow.IsOpen__BackingField)
			{
				return;
			}
			ticketScannerSlotGlow.IsOpen__BackingField = true;
		}
		ticketScannerSlotGlow.FadeTo((Color)(&color), ticketScannerSlotGlow.switchDuration);
	}

	public TicketScanner()
	{
		List<Ticket> list = new List<Ticket>();
		queuedTickets = list;
		waitingTickets = new Queue<Ticket>();
		scannedTickets = new List<Ticket>();
		lastSlotArrivalTime = -3.4028235E+38f;
		base._002Ector();
	}
}
