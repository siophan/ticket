using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Tickets;
using GameScripts.Tools;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Endings.WallsAreATicket;

public class WallsAreATicketEnding : VaultEndingContent, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public WallsAreATicketEnding _003C_003E4__this;

		public WallHole pullingHole;

		internal unsafe bool _003CPlayAsync_003Eb__0()
		{
			//IL_0050: Expected I4, but got Obj
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected Ref, but got Unknown
			if ((object)_003C_003E4__this != null)
			{
				return _003C_003E4__this.TryFindPullingHole(out *(WallHole*)(this + 24));
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CPlayAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WallsAreATicketEnding _003C_003E4__this;

		public Player player;

		public CancellationToken cancellationToken;

		private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0032: Expected Obj, but got I4
			//IL_003b: Expected VT, but got I4
			//IL_0081: Expected VT, but got I4
			//IL_0090: Expected I4, but got I8
			//IL_0099: Expected VT, but got I4
			//IL_05ca: Expected I4, but got I8
			//IL_06e7: Invalid comparison between VT and I4
			//IL_03ec: Expected Obj, but got I
			//IL_044f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0454: Expected Obj, but got Unknown
			//IL_0419: Expected Obj, but got I
			//IL_02d2: Expected I4, but got VT
			//IL_0212: Expected Obj, but got I
			//IL_06aa: Invalid comparison between VT and I4
			//IL_06b9: Expected VT, but got I4
			//IL_06ce: Expected VT, but got Obj
			//IL_063c: Invalid comparison between VT and I4
			//IL_064b: Expected Obj, but got I4
			//IL_066a: Expected VT, but got F4
			//IL_0677: Expected VT, but got Obj
			//IL_023f: Expected Obj, but got I
			//IL_0556: Expected VT, but got I4
			//IL_056b: Expected VT, but got Obj
			//IL_0290: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Expected Obj, but got Unknown
			//IL_0314: Expected Obj, but got I4
			//IL_0333: Expected VT, but got F4
			//IL_0340: Expected VT, but got Obj
			//IL_0599: Expected VT, but got Ref
			//IL_05a7: Expected Ref, but got VT
			//IL_036e: Expected VT, but got Ref
			//IL_037c: Expected Ref, but got VT
			WallsAreATicketEnding wallsAreATicketEnding = _003C_003E4__this;
			object obj;
			UniTask.Awaiter awaiter3 = default;
			CancellationToken cancellationToken = default;
			CancellationToken cancellationToken2;
			UniTask.Awaiter awaiter5;
			UniTask.Awaiter awaiter4;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				obj = 0;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				awaiter3 = _003C_003Eu__1;
			}
			else
			{
				UniTask.Awaiter awaiter2;
				if (_003C_003E1__state == 1)
				{
					awaiter4 = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					awaiter2 = (UniTask.Awaiter)0;
					awaiter3 = _003C_003Eu__1;
					goto IL_05b1;
				}
				_003C_003Ec__DisplayClass9_0 obj2 = new _003C_003Ec__DisplayClass9_0();
				_003C_003E8__1 = obj2;
				_003C_003Ec__DisplayClass9_0 obj3 = _003C_003E8__1;
				obj3._003C_003E4__this = _003C_003E4__this;
				_003C_003Ec__DisplayClass9_0 obj4 = _003C_003E8__1;
				obj4.pullingHole = null;
				List<WallHole> openedHoles = wallsAreATicketEnding.openedHoles;
				int version = openedHoles._version + 1;
				openedHoles._version = version;
				openedHoles._size = 0;
				if (openedHoles._size > 0)
				{
					Array.Clear(openedHoles._items, 0, openedHoles._size);
				}
				PlayerScratchTool scratchTool = player.ScratchTool;
				wallsAreATicketEnding.playerTool = scratchTool;
				wallsAreATicketEnding.playerTool.StartScriptedTool(wallsAreATicketEnding.herCoin);
				_003C_003Ec__DisplayClass9_0 obj5 = null;
				WallsAreATicketConfig config = default;
				while (true)
				{
					WallHole[] holes = wallsAreATicketEnding.holes;
					if ((nint)obj5 >= holes.Length)
					{
						break;
					}
					Component component = holes[(object)obj5];
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1195 @ rbx_v35 (UnityEngine.Component)+28]");
					FoilPanel foilPanel;
					if ((bool)(UnityEngine.Object)0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1195 @ rbx_v35 (UnityEngine.Component)+28]");
						foilPanel = (FoilPanel)0;
					}
					else
					{
						FoilPanel component2 = component.GetComponent<FoilPanel>();
						foilPanel = component2;
					}
					config = wallsAreATicketEnding.config;
					foilPanel.EnableScratching(config.StrokeWidth__BackingField);
					obj5 = (_003C_003Ec__DisplayClass9_0)(obj5 + 1);
				}
				Func<bool> predicate = () =>
				{
					//IL_0050: Expected I4, but got Obj
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002a: Expected Ref, but got Unknown
					if ((object)_003C_003E8__1._003C_003E4__this == null)
					{
						NullReferenceException ex = new NullReferenceException();
						return (byte)(int)ex != 0;
					}
					return _003C_003E8__1._003C_003E4__this.TryFindPullingHole(out *(WallHole*)(_003C_003E8__1 + 24));
				};
				UniTask uniTask = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, this.cancellationToken, (byte)(int)cancellationToken != 0);
				bool flag = awaiter3 == (UniTask.Awaiter)(object)0;
				obj = 1;
				cancellationToken2 = this.cancellationToken;
				awaiter5 = awaiter3;
				awaiter2 = (UniTask.Awaiter)config.StrokeWidth__BackingField;
				UniTask.Awaiter awaiter = (UniTask.Awaiter)uniTask.source;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj6 = default;
					bool flag2 = obj6 != null;
					obj = 1;
					cancellationToken2 = this.cancellationToken;
					awaiter5 = awaiter3;
					awaiter2 = (UniTask.Awaiter)config.StrokeWidth__BackingField;
					awaiter = (UniTask.Awaiter)uniTask.source;
					if (!flag2)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter3;
						AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			_003C_003Ec__DisplayClass9_0 obj7 = null;
			while (true)
			{
				WallHole[] holes2 = wallsAreATicketEnding.holes;
				if ((nint)obj7 >= holes2.Length)
				{
					break;
				}
				Component component3 = holes2[(object)obj7];
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ rdi_v24 (UnityEngine.Component)+28]");
				FoilPanel foilPanel2;
				if ((bool)(UnityEngine.Object)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ rdi_v24 (UnityEngine.Component)+28]");
					foilPanel2 = (FoilPanel)0;
				}
				else
				{
					FoilPanel component4 = component3.GetComponent<FoilPanel>();
					foilPanel2 = component4;
				}
				foilPanel2.DisableScratching();
				obj7 = (_003C_003Ec__DisplayClass9_0)(obj7 + 1);
			}
			_003C_003Ec__DisplayClass9_0 obj8 = _003C_003E8__1;
			WallHole pullingHole = obj8.pullingHole;
			wallsAreATicketEnding.pull.StartPull(player, pullingHole.eyesEnd);
			WallsAreATicketConfig config2 = wallsAreATicketEnding.config;
			double value = (double)config2.DarkDuration__BackingField + (double)config2.PullDuration__BackingField;
			TimeSpan delayTimeSpan = TimeSpan.FromSeconds(value);
			if (obj == null)
			{
			}
			bool cancelImmediately = default;
			UniTask uniTask2 = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
			bool flag3 = awaiter3 == (UniTask.Awaiter)(object)0;
			cancellationToken2 = (CancellationToken)8;
			awaiter5 = awaiter3;
			awaiter4 = (UniTask.Awaiter)uniTask2.source;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj9 = default;
				bool flag4 = obj9 != null;
				cancellationToken2 = (CancellationToken)8;
				awaiter5 = awaiter3;
				awaiter4 = (UniTask.Awaiter)uniTask2.source;
				if (!flag4)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter3;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			goto IL_05b1;
			IL_05b1:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private WallHole[] holes;

	private readonly List<WallHole> openedHoles;

	private WallsAreATicketConfig config;

	private AssetReferenceGameObject herCoin;

	private WallHolePull pull;

	private PlayerScratchTool playerTool;

	private void Construct(IConfigsProvider configsProvider)
	{
		//IL_002c: Expected I, but got Obj
		//IL_00c4: Expected Obj, but got I
		//IL_0064: Expected Obj, but got I
		//IL_006d: Expected Obj, but got I4
		//IL_00e9: Expected Obj, but got I
		//IL_0114: Expected Obj, but got I
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		WallsAreATicketConfig wallsAreATicketConfig = default;
		config = wallsAreATicketConfig;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00a4;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ r8_v6+v136 @ rax_v14*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00a4;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ r8_v6+8+v191 @ rdx_v10*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rsi_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_00b3;
		IL_00a4:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00b3;
		IL_00b3:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v192 @ rax_v6+8]");
		ScratchToolsConfig scratchToolsConfig = ((IConfigsProvider)0).GetConfig<ScratchToolsConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v207 @ rax_v7 (GameScripts.Tools.ScratchToolsConfig)+8] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rax_v8+18]");
		herCoin = (AssetReferenceGameObject)0;
	}

	private void Awake()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_0045: Expected Obj, but got I
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		WallHolePull component = GetComponent<WallHolePull>();
		pull = component;
		WallHole[] array = holes;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj3 < array.Length)
		{
			WallHole[] array2 = holes;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rdi_v4+v64 @ rax_v10 (GameScripts.Endings.WallsAreATicket.WallHole[])]");
			GameObject gameObject = ((Component)0).gameObject;
			gameObject.SetActive(value: true);
			array = holes;
			obj2++;
			obj += 8;
			obj3 = obj2;
		}
	}

	private void OnDisable()
	{
		if ((bool)playerTool)
		{
			playerTool.StopScriptedTool();
		}
	}

	public unsafe override UniTask PlayAsync(Player player, CancellationToken cancellationToken)
	{
		//IL_0052: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CPlayAsync_003Ed__9 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private void EnableScratching()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_004e: Expected Obj, but got I
		//IL_0069: Expected Obj, but got I
		//IL_0096: Expected Obj, but got I
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected Obj, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		WallHole[] array = holes;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			WallHole[] array2 = holes;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r14_v4+v47 @ rbx_v5 (GameScripts.Endings.WallsAreATicket.WallHole[])]");
			Component component = (Component)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rbx_v6 (UnityEngine.Component)+28]");
			FoilPanel foilPanel;
			if ((bool)(UnityEngine.Object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rbx_v6 (UnityEngine.Component)+28]");
				foilPanel = (FoilPanel)0;
			}
			else
			{
				FoilPanel component2 = component.GetComponent<FoilPanel>();
				foilPanel = component2;
			}
			WallsAreATicketConfig wallsAreATicketConfig = config;
			foilPanel.EnableScratching(wallsAreATicketConfig.StrokeWidth__BackingField);
			array = holes;
			obj3++;
			obj += 8;
			obj2 = obj3;
		}
	}

	private void DisableScratching()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_004e: Expected Obj, but got I
		//IL_0069: Expected Obj, but got I
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0096: Expected Obj, but got I
		WallHole[] array = holes;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			WallHole[] array2 = holes;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r14_v4+v39 @ rbx_v5 (GameScripts.Endings.WallsAreATicket.WallHole[])]");
			Component component = (Component)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rbx_v6 (UnityEngine.Component)+28]");
			FoilPanel foilPanel;
			if ((bool)(UnityEngine.Object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rbx_v6 (UnityEngine.Component)+28]");
				foilPanel = (FoilPanel)0;
			}
			else
			{
				FoilPanel component2 = component.GetComponent<FoilPanel>();
				foilPanel = component2;
			}
			foilPanel.DisableScratching();
			array = holes;
			obj3++;
			obj += 8;
			obj2 = obj3;
		}
	}

	private unsafe bool TryFindPullingHole(out WallHole pullingHole)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_027c: Expected I4, but got Obj
		//IL_02b5: Expected Obj, but got I4
		//IL_0066: Expected Obj, but got I
		//IL_0226: Expected Obj, but got I4
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected Obj, but got Unknown
		//IL_00dc: Expected Obj, but got I
		//IL_0136: Expected Obj, but got I
		WallHole[] array = holes;
		object obj = 0;
		object obj2 = 32;
		object obj3 = 0;
		object obj6 = default;
		while (true)
		{
			if ((nint)obj3 < array.Length)
			{
				WallHole[] array2 = holes;
				if ((nint)obj >= array2.Length)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rsi_v4+v73 @ rax_v16 (GameScripts.Endings.WallsAreATicket.WallHole[])]");
				FoilPanel foil = ((WallHole)0).Foil;
				if (foil.IsScratchedOpen)
				{
					WallHole[] array3 = holes;
					if ((nint)obj >= array3.Length)
					{
						break;
					}
					List<WallHole> list = openedHoles;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rsi_v4+v65 @ rdx_v10 (GameScripts.Endings.WallsAreATicket.WallHole[])]");
					if (!((List<System.__Canon>)(object)list).Contains((System.__Canon)0))
					{
						WallHole[] array4 = holes;
						if ((nint)obj >= array4.Length)
						{
							break;
						}
						List<WallHole> list2 = openedHoles;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rsi_v4+v66 @ rdx_v12 (GameScripts.Endings.WallsAreATicket.WallHole[])]");
						list2.Add((WallHole)0);
					}
				}
				array = holes;
				obj++;
				obj2 += 8;
				obj3 = obj;
				continue;
			}
			WallsAreATicketConfig wallsAreATicketConfig = config;
			WallHole[] array5 = holes;
			int num = wallsAreATicketConfig.PullingHole__BackingField;
			if (wallsAreATicketConfig.PullingHole__BackingField < 1)
			{
				num = 1;
			}
			else if (wallsAreATicketConfig.PullingHole__BackingField > array5.Length)
			{
				num = array5.Length;
			}
			List<WallHole> list3 = openedHoles;
			object obj4 = num - 1;
			bool flag = list3._size <= (nint)obj4;
			object obj5 = 0;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				obj5 = obj6;
			}
			ref WallHole reference = ref *(WallHole*)obj5;
			return pullingHole != null;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
	}

	public WallsAreATicketEnding()
	{
		List<WallHole> list = new List<WallHole>();
		openedHoles = list;
		((MonoBehaviour)this)._002Ector();
	}
}
