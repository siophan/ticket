using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.Endings.EndlessVaults;

public class EndlessVaultsEnding : VaultEndingContent, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CPlayAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EndlessVaultsEnding _003C_003E4__this;

		public Player player;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0215: Expected VT, but got I4
			//IL_0224: Expected I4, but got I8
			//IL_0237: Expected Obj, but got I4
			//IL_0240: Expected Obj, but got I4
			//IL_0249: Expected F4, but got I4
			//IL_0026: Expected Obj, but got I4
			//IL_01c7: Expected VT, but got I4
			//IL_01d6: Expected I4, but got I8
			//IL_01e9: Expected Obj, but got I4
			//IL_01f2: Expected Obj, but got I4
			//IL_01fb: Expected F4, but got I4
			//IL_018b: Expected VT, but got I4
			//IL_019a: Expected I4, but got I8
			//IL_01ad: Expected F4, but got I4
			//IL_054d: Expected I4, but got I8
			//IL_02c7: Expected Obj, but got I4
			//IL_0612: Invalid comparison between VT and I4
			//IL_0461: Expected VT, but got Ref
			//IL_0461: Expected VT, but got Ref
			//IL_0116: Expected Obj, but got I4
			//IL_0127: Expected Obj, but got I4
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Expected Obj, but got Unknown
			//IL_03cc: Expected VT, but got Ref
			//IL_03da: Expected Ref, but got VT
			//IL_0361: Expected Obj, but got I4
			//IL_015e: Expected VT, but got Ref
			//IL_016c: Expected Ref, but got VT
			//IL_0582: Expected VT, but got Ref
			//IL_0590: Expected Ref, but got VT
			EndlessVaultsEnding endlessVaultsEnding = _003C_003E4__this;
			bool flag = _003C_003E1__state == 0;
			object obj2;
			object obj3;
			UniTask.Awaiter awaiter2 = default;
			CancellationToken cancellationToken = default;
			bool cancelImmediately = default;
			PlayerLoopTiming playerLoopTiming;
			UniTask.Awaiter awaiter3;
			bool flag3;
			if (!flag)
			{
				object obj = _003C_003E1__state - 1;
				float num;
				if (flag)
				{
					UniTask.Awaiter awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter2 = _003C_003Eu__1;
					obj2 = 0;
					obj3 = 0;
					num = 0f;
					goto IL_039d;
				}
				if ((nint)obj == 1)
				{
					awaiter3 = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter2 = _003C_003Eu__1;
					num = 0f;
					goto IL_0534;
				}
				endlessVaultsEnding.viewer = this.player;
				Player player = this.player;
				num = endlessVaultsEnding.viewDistance;
				player.ViewDistance__BackingField.ExtendViewDistance(endlessVaultsEnding.viewDistance);
				EndlessVaultsConfig config = endlessVaultsEnding.config;
				TimeSpan delayTimeSpan = TimeSpan.FromSeconds(config.BackDoorDelay__BackingField);
				UniTask uniTask = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj4 = default;
				bool flag2 = obj4 != null;
				playerLoopTiming = PlayerLoopTiming.Update;
				obj2 = 1;
				UniTask.Awaiter awaiter4 = awaiter2;
				obj3 = 1;
				flag3 = false;
				if (!flag2)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter2;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
			}
			else
			{
				UniTask.Awaiter awaiter4 = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				awaiter2 = _003C_003Eu__1;
				obj2 = 0;
				obj3 = 0;
				float num = 0f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			EndlessVault[] vaults = endlessVaultsEnding.vaults;
			EndlessVault endlessVault = vaults[0];
			endlessVault.isDoorInUse = true;
			endlessVault.door.Open();
			goto IL_029d;
			IL_0534:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			return;
			IL_039d:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			goto IL_029d;
			IL_029d:
			if (!endlessVaultsEnding.IsRunDue(this.player))
			{
				object obj5 = 0;
				while (true)
				{
					EndlessVault[] vaults2 = endlessVaultsEnding.vaults;
					if ((nint)obj5 >= vaults2.Length)
					{
						break;
					}
					EndlessVaultsConfig config2 = endlessVaultsEnding.config;
					vaults2[obj5].KeepDoorBehind(this.player, config2.DoorShutClearance__BackingField);
					obj5++;
				}
				if (obj2 == null)
				{
					obj2 = 1;
				}
				UniTask uniTask2 = UniTask.NextFrame(this.cancellationToken);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj6 = default;
				bool flag4 = obj6 == null;
				playerLoopTiming = PlayerLoopTiming.Initialization;
				UniTask.Awaiter awaiter = awaiter2;
				flag3 = false;
				if (!flag4)
				{
					goto IL_039d;
				}
				_003C_003E1__state = 1;
				_003C_003Eu__1 = awaiter2;
				AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
				return;
			}
			EndlessVault[] vaults3 = endlessVaultsEnding.vaults;
			Transform transform = vaults3[0].transform;
			Vector3 position = transform.position;
			Transform transform2 = endlessVaultsEnding.transform;
			Vector3 forward = transform2.forward;
			float num2 = default;
			float num3 = default;
			endlessVaultsEnding.run.StartRun(this.player, (Vector3)(&num2), (Vector3)(&num3));
			EndlessVaultsConfig config3 = endlessVaultsEnding.config;
			if (obj3 == null)
			{
			}
			TimeSpan delayTimeSpan2 = TimeSpan.FromSeconds(config3.RunDuration__BackingField);
			if (obj2 == null)
			{
			}
			UniTask uniTask3 = UniTask.Delay(delayTimeSpan2, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj7 = default;
			bool flag5 = obj7 == null;
			playerLoopTiming = PlayerLoopTiming.Update;
			awaiter3 = awaiter2;
			flag3 = false;
			if (!flag5)
			{
				goto IL_0534;
			}
			_003C_003E1__state = 2;
			_003C_003Eu__1 = awaiter2;
			AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder3 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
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

	private EndlessVault[] vaults;

	private Transform rowEnd;

	private float lightsFullWithin = 90f;

	private float lightsOffBeyond = 120f;

	private float viewDistance = 240f;

	private EndlessVaultsConfig config;

	private EndlessVaultsRun run;

	private Player viewer;

	private Vector3 vaultStep;

	private int rearVault;

	private EndlessVault RunFromVault
	{
		get
		{
			//IL_00aa: Expected Obj, but got I4
			EndlessVaultsConfig endlessVaultsConfig = config;
			EndlessVault[] array = vaults;
			int num = endlessVaultsConfig.RunFromVault__BackingField;
			if (endlessVaultsConfig.RunFromVault__BackingField < 1)
			{
				num = 1;
			}
			else if (endlessVaultsConfig.RunFromVault__BackingField > array.Length)
			{
				num = array.Length;
			}
			object obj = num - 1;
			if ((nint)obj < array.Length)
			{
				return array[obj];
			}
			return (EndlessVault)(object)new IndexOutOfRangeException();
		}
	}

	private EndlessVault SelfStartVault
	{
		get
		{
			//IL_00aa: Expected Obj, but got I4
			EndlessVaultsConfig endlessVaultsConfig = config;
			EndlessVault[] array = vaults;
			int num = endlessVaultsConfig.SelfStartVault__BackingField;
			if (endlessVaultsConfig.SelfStartVault__BackingField < 1)
			{
				num = 1;
			}
			else if (endlessVaultsConfig.SelfStartVault__BackingField > array.Length)
			{
				num = array.Length;
			}
			object obj = num - 1;
			if ((nint)obj < array.Length)
			{
				return array[obj];
			}
			return (EndlessVault)(object)new IndexOutOfRangeException();
		}
	}

	private void Construct(IConfigsProvider configsProvider)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		EndlessVaultsConfig endlessVaultsConfig = default;
		config = endlessVaultsConfig;
	}

	private void Awake()
	{
		EndlessVaultsRun component = GetComponent<EndlessVaultsRun>();
		run = component;
	}

	private void Start()
	{
		//IL_00f7: Expected Obj, but got I4
		//IL_0100: Expected Obj, but got I4
		//IL_0109: Expected Obj, but got I4
		//IL_0180: Expected Obj, but got I4
		//IL_0189: Expected Obj, but got I4
		//IL_0192: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I
		//IL_013f: Expected Obj, but got I
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected Obj, but got Unknown
		//IL_01bc: Expected Obj, but got I
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected Obj, but got Unknown
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected Obj, but got Unknown
		EndlessVault[] array = vaults;
		Transform transform = array[1].transform;
		Vector3 position = transform.position;
		EndlessVault[] array2 = vaults;
		Transform transform2 = array2[0].transform;
		Vector3 position2 = transform2.position;
		float num = position.z - position2.z;
		EndlessVault[] array3 = vaults;
		Vector3 vector = default;
		vaultStep = vector;
		EndlessVault endlessVault = array3[0];
		endlessVault.isDoorInUse = false;
		endlessVault.door.ShowClosed();
		EndlessVault[] array4 = vaults;
		object obj = 40;
		object obj2 = 1;
		object obj3 = 1;
		EndlessVault[] array5;
		while (true)
		{
			array5 = vaults;
			if ((nint)obj3 >= array4.Length)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rsi_v4+v419 @ rax_v16 (GameScripts.Endings.EndlessVaults.EndlessVault[])]");
			object obj4 = 0;
			_ = 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rcx_v14+20]");
			((VaultDoor)0).ShowOpen();
			array4 = vaults;
			obj2++;
			obj += 8;
			obj3 = obj2;
		}
		object obj5 = 32;
		object obj6 = 0;
		object obj7 = 0;
		bool flag;
		do
		{
			if ((nint)obj7 < array5.Length)
			{
				EndlessVault[] array6 = vaults;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rsi_v6+v306 @ rax_v17 (GameScripts.Endings.EndlessVaults.EndlessVault[])]");
				((EndlessVault)0).SetLightStrength(0f);
				array5 = vaults;
				obj6++;
				obj5 += 8;
				flag = vaults != null;
				obj7 = obj6;
				continue;
			}
			return;
		}
		while (flag);
		throw new NullReferenceException();
	}

	private unsafe void Update()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_00d6: Expected Obj, but got I4
		//IL_00df: Expected Obj, but got I4
		//IL_00e8: Expected Obj, but got I4
		//IL_010d: Expected Obj, but got I
		//IL_0123: Expected VT, but got Ref
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_01d6: Invalid comparison between I4 and F4
		//IL_0195: Expected F4, but got I4
		//IL_023e: Expected Obj, but got I
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Expected Obj, but got Unknown
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected Obj, but got Unknown
		//IL_01f6: Expected F4, but got I4
		if (!(viewer != null))
		{
			return;
		}
		EndlessVaultsRun endlessVaultsRun = run;
		if (endlessVaultsRun.IsStarted__BackingField)
		{
			Transform runner = viewer.transform;
			MoveVaultBehindAhead(runner);
		}
		Transform transform = viewer.transform;
		Vector3 position = transform.position;
		object obj = this + 96;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		EndlessVault[] array = vaults;
		object obj2 = default;
		float num = (float)obj2 * 0.5f;
		object obj3 = 32;
		object obj4 = 0;
		object obj5 = 0;
		float num2 = default;
		while ((nint)obj5 < array.Length)
		{
			EndlessVault[] array2 = vaults;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ rsi_v5+v216 @ rax_v16 (GameScripts.Endings.EndlessVaults.EndlessVault[])]");
			Transform transform2 = ((Component)0).transform;
			Vector3 vector = transform2.InverseTransformPoint((Vector3)(&num2));
			EndlessVault[] array3 = vaults;
			float num3 = vector.z - num;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj6 = num3 & 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805DB38Fh\"");
			float num4;
			if (lightsOffBeyond == lightsFullWithin)
			{
				num4 = 0f;
			}
			else
			{
				float num5 = (float)obj6 - lightsOffBeyond;
				float num6 = lightsFullWithin - lightsOffBeyond;
				num4 = num5 / num6;
				if (0f > num4)
				{
					num4 = 0f;
				}
				else if (num4 > 1f)
				{
					num4 = 1f;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ rsi_v5+v218 @ rax_v19 (GameScripts.Endings.EndlessVaults.EndlessVault[])]");
			((EndlessVault)0).SetLightStrength(num4);
			array = vaults;
			obj4++;
			obj3 += 8;
			obj5 = obj4;
		}
	}

	private void OnDestroy()
	{
		if ((bool)viewer)
		{
			Player player = viewer;
			player.ViewDistance__BackingField.RestoreViewDistance();
		}
	}

	public unsafe override UniTask PlayAsync(Player player, CancellationToken cancellationToken)
	{
		//IL_004c: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CPlayAsync_003Ed__19 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private unsafe bool IsRunDue(Player player)
	{
		//IL_0339: Expected Obj, but got I4
		//IL_039c: Expected I4, but got Obj
		//IL_00ec: Expected VT, but got Ref
		//IL_0105: Invalid comparison between F4 and I
		//IL_0368: Expected Obj, but got I4
		//IL_01ee: Expected VT, but got Ref
		//IL_0207: Invalid comparison between F4 and I
		Transform transform = player.transform;
		Vector3 position = transform.position;
		EndlessVaultsConfig endlessVaultsConfig = config;
		EndlessVault[] array = vaults;
		bool flag;
		if (endlessVaultsConfig.SelfStartVault__BackingField < 1)
		{
			flag = true;
		}
		else
		{
			bool flag2 = endlessVaultsConfig.SelfStartVault__BackingField <= array.Length;
			flag = (byte)endlessVaultsConfig.SelfStartVault__BackingField != 0;
			if (!flag2)
			{
				flag = (byte)array.Length != 0;
			}
		}
		object obj = (flag ? 1 : 0) - 1;
		if ((nint)obj < array.Length)
		{
			Component component = array[obj];
			Transform transform2 = array[obj].transform;
			float num = default;
			float z = transform2.InverseTransformPoint((Vector3)(&num)).z;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rbp_v4 (UnityEngine.Component)+28]");
			if (z > 0f)
			{
				return true;
			}
			EndlessVaultsConfig endlessVaultsConfig2 = config;
			EndlessVault[] array2 = vaults;
			bool flag3 = endlessVaultsConfig2.RunFromVault__BackingField < 1;
			bool flag4 = true;
			if (!flag3)
			{
				bool flag5 = endlessVaultsConfig2.RunFromVault__BackingField <= array2.Length;
				flag4 = (byte)endlessVaultsConfig2.RunFromVault__BackingField != 0;
				if (!flag5)
				{
					flag4 = (byte)array2.Length != 0;
				}
			}
			object obj2 = (flag4 ? 1 : 0) - 1;
			if ((nint)obj2 < array2.Length)
			{
				Component component2 = array2[obj2];
				Transform transform3 = array2[obj2].transform;
				float z2 = transform3.InverseTransformPoint((Vector3)(&num)).z;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rdi_v9 (UnityEngine.Component)+28]");
				if (z2 > 0f)
				{
					PlayerMovement movement = player.Movement;
					if (movement.IsRunning)
					{
						Transform transform4 = base.transform;
						Vector3 forward = transform4.forward;
						EndlessVaultsConfig endlessVaultsConfig3 = config;
						object obj4 = default;
						object obj5 = default;
						object obj3 = obj4 * obj5;
						float num2 = forward.x * (float)movement.horizontalVelocity;
						float num3 = num2 + (float)obj3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v14 (GameScripts.Players.PlayerMovement)+60]");
						float num4 = 0f * forward.z;
						float num5 = num3 + num4;
						float topRunSpeed = movement.TopRunSpeed;
						float num6 = topRunSpeed * endlessVaultsConfig3.RunTriggerSpeed__BackingField;
						bool flag6 = num5 < num6;
						return !flag6;
					}
				}
				return false;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
	}

	private bool IsRunningFlatOut(PlayerMovement movement)
	{
		//IL_0147: Expected I4, but got Obj
		if ((object)movement != null)
		{
			bool isRunning = movement.IsRunning;
			if (!isRunning)
			{
				return isRunning;
			}
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				Vector3 forward = transform.forward;
				EndlessVaultsConfig endlessVaultsConfig = config;
				if ((object)config != null)
				{
					float num = (float)movement.horizontalVelocity * forward.x;
					object obj2 = default;
					object obj3 = default;
					object obj = obj2 * obj3;
					float num2 = (float)obj + num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [movement @ rdx (GameScripts.Players.PlayerMovement)+60]");
					float num3 = 0f * forward.z;
					float num4 = num2 + num3;
					float topRunSpeed = movement.TopRunSpeed;
					float num5 = topRunSpeed * endlessVaultsConfig.RunTriggerSpeed__BackingField;
					bool flag = num4 < num5;
					return !flag;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void KeepDoorsBehind(Player player)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_0066: Expected Obj, but got I
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		EndlessVault[] array = vaults;
		object obj = 32;
		EndlessVault[] array2 = vaults;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			EndlessVaultsConfig endlessVaultsConfig = config;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rsi_v4+v48 @ rax_v6 (GameScripts.Endings.EndlessVaults.EndlessVault[])]");
			((EndlessVault)0).KeepDoorBehind(player, endlessVaultsConfig.DoorShutClearance__BackingField);
			obj3++;
			obj += 8;
			array = vaults;
			obj2 = obj3;
		}
	}

	private unsafe void MoveVaultBehindAhead(Transform runner)
	{
		//IL_00c3: Invalid comparison between I4 and F4
		//IL_0115: Expected VT, but got Ref
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_0141: Invalid comparison between I4 and F4
		//IL_0174: Expected Obj, but got I4
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected Obj, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected Obj, but got Unknown
		//IL_01ed: Expected VT, but got Ref
		//IL_0231: Expected VT, but got Ref
		//IL_0255: Expected Obj, but got I4
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected I4, but got Unknown
		EndlessVault[] array = vaults;
		int num = rearVault;
		EndlessVault endlessVault = array[num];
		Vector3 forward = runner.forward;
		Transform transform = base.transform;
		Vector3 forward2 = transform.forward;
		float num2 = forward.x * forward2.x;
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 * obj3;
		float num3 = forward.z * forward2.z;
		float num4 = (float)obj + num2;
		float num5 = num4 + num3;
		if (0f < num5)
		{
			Vector3 position = runner.position;
			Transform transform2 = array[num].transform;
			float num6 = default;
			Vector3 vector = transform2.InverseTransformPoint((Vector3)(&num6));
			object obj4 = this + 96;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
			if (!(0f > vector.z))
			{
				EndlessVault[] array2 = vaults;
				object obj5 = rearVault - 1;
				object obj6 = obj5 + array2.Length;
				object obj7 = obj6 % array2.Length;
				Transform transform3 = array[num].transform;
				Transform transform4 = array2[obj7].transform;
				Vector3 position2 = transform4.position;
				transform3.position = (Vector3)(&num6);
				endlessVault.isDoorInUse = true;
				endlessVault.door.ShowOpen();
				Vector3 position3 = rowEnd.position;
				rowEnd.position = (Vector3)(&num6);
				EndlessVault[] array3 = vaults;
				object obj8 = rearVault + 1;
				int num7 = obj8 % array3.Length;
				rearVault = num7;
			}
		}
	}

	private unsafe void LightVaultsAround(Vector3 viewerPosition)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0060: Expected Obj, but got I4
		//IL_0069: Expected Obj, but got I4
		//IL_0072: Expected Obj, but got I4
		//IL_0097: Expected Obj, but got I
		//IL_00ad: Expected VT, but got Ref
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected Obj, but got Unknown
		//IL_0160: Invalid comparison between I4 and F4
		//IL_011f: Expected F4, but got I4
		//IL_01c8: Expected Obj, but got I
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_0180: Expected F4, but got I4
		object obj = this + 96;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		EndlessVault[] array = vaults;
		object obj2 = default;
		float num = (float)obj2 * 0.5f;
		object obj3 = 32;
		object obj4 = 0;
		object obj5 = 0;
		float x = default;
		while ((nint)obj5 < array.Length)
		{
			EndlessVault[] array2 = vaults;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rsi_v4+v164 @ rax_v9 (GameScripts.Endings.EndlessVaults.EndlessVault[])]");
			Transform transform = ((Component)0).transform;
			Vector3 vector = transform.InverseTransformPoint((Vector3)(&x));
			EndlessVault[] array3 = vaults;
			float num2 = vector.z - num;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj6 = num2 & 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805DAB42h\"");
			float num3;
			if (lightsOffBeyond == lightsFullWithin)
			{
				num3 = 0f;
			}
			else
			{
				float num4 = (float)obj6 - lightsOffBeyond;
				float num5 = lightsFullWithin - lightsOffBeyond;
				num3 = num4 / num5;
				if (0f > num3)
				{
					num3 = 0f;
				}
				else if (num3 > 1f)
				{
					num3 = 1f;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rsi_v4+v166 @ rax_v12 (GameScripts.Endings.EndlessVaults.EndlessVault[])]");
			((EndlessVault)0).SetLightStrength(num3);
			array = vaults;
			obj4++;
			obj3 += 8;
			x = viewerPosition.x;
			obj5 = obj4;
		}
	}
}
