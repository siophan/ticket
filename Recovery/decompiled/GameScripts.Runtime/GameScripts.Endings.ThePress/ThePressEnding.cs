using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Audio;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Endings.ThePress;

public class ThePressEnding : VaultEndingContent, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CPlayAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ThePressEnding _003C_003E4__this;

		public Player player;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0032: Expected Obj, but got I4
			//IL_0078: Expected VT, but got I4
			//IL_0087: Expected I4, but got I8
			//IL_008f: Expected I4, but got VT
			//IL_00a0: Expected F4, but got I4
			//IL_043c: Expected I4, but got I8
			//IL_04f8: Invalid comparison between VT and I4
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Expected VT, but got Unknown
			//IL_02c7: Expected Ref, but got VT
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Expected VT, but got Unknown
			//IL_02fb: Expected Ref, but got VT
			//IL_0318: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Expected VT, but got Unknown
			//IL_032f: Expected Ref, but got VT
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Expected VT, but got Unknown
			//IL_0370: Expected Ref, but got VT
			//IL_01f1: Expected Obj, but got I4
			//IL_04a9: Expected VT, but got Ref
			//IL_04b7: Expected Ref, but got VT
			//IL_03d9: Expected VT, but got I4
			//IL_0471: Expected VT, but got Ref
			//IL_047f: Expected Ref, but got VT
			ThePressEnding thePressEnding = _003C_003E4__this;
			object obj;
			UniTask.Awaiter awaiter2 = default;
			bool flag2 = default;
			float num;
			PlayerLoopTiming playerLoopTiming;
			bool flag;
			UniTask.Awaiter awaiter3;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				obj = 0;
				awaiter2 = _003C_003Eu__1;
			}
			else
			{
				if (_003C_003E1__state == 1)
				{
					awaiter3 = _003C_003Eu__1;
					_003C_003Eu__1 = (UniTask.Awaiter)0;
					_003C_003E1__state = -1;
					CancellationToken cancellationToken = default;
					playerLoopTiming = (PlayerLoopTiming)cancellationToken;
					PlayerLoopTiming playerLoopTiming2 = default;
					flag = (byte)playerLoopTiming2 != 0;
					num = 0f;
					awaiter2 = _003C_003Eu__1;
					goto IL_0423;
				}
				_003C_003E4__this.StartPress();
				TicketWading wading = thePressEnding.flood.Wading;
				wading.wader = player;
				Transform transform = player.transform;
				wading.floorLevel = transform.position.y;
				wading.Depth__BackingField = 0f;
				PlayerMovement movement = player.Movement;
				movement.StartWading();
				GameObject gameObject = wading.ticketFloor.gameObject;
				gameObject.SetActive(value: true);
				wading.IsStarted__BackingField = true;
				wading.FollowTickets();
				Func<bool> predicate = () =>
				{
					//IL_01ee: Expected I4, but got Obj
					//IL_0112: Expected VT, but got Ref
					if ((object)_003C_003E4__this.flood != null)
					{
						TicketWading wading2 = _003C_003E4__this.flood.Wading;
						if ((object)wading2 != null)
						{
							if (!wading2.IsStarted__BackingField || !wading2.wader)
							{
								return false;
							}
							if ((object)wading2.wader != null)
							{
								PlayerLook look2 = wading2.wader.Look;
								if ((object)look2 != null)
								{
									Vector3 eyePosition = look2.EyePosition;
									if ((object)wading2.flood != null)
									{
										object obj4 = default;
										float levelAt = wading2.flood.GetLevelAt((Vector3)(&obj4));
										if ((object)wading2.wader != null)
										{
											PlayerLook look3 = wading2.wader.Look;
											if ((object)look3 != null)
											{
												Vector3 eyePosition2 = look3.EyePosition;
												ThePressConfig config7 = wading2.config;
												if ((object)wading2.config != null)
												{
													float num2 = eyePosition2.y - config7.EyeCoverGap__BackingField;
													bool flag5 = levelAt < num2;
													return !flag5;
												}
											}
										}
									}
								}
							}
						}
					}
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				};
				UniTask uniTask = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, this.cancellationToken, flag2);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj2 = default;
				bool flag3 = obj2 == null;
				obj = 1;
				UniTask.Awaiter awaiter = awaiter2;
				if (flag3)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter2;
					AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			thePressEnding.buried = player;
			PlayerMovement movement2 = player.Movement;
			movement2.DisableMoveInput();
			PlayerLook look = player.Look;
			look.DisableLookInput();
			ThePressConfig config = thePressEnding.config;
			thePressEnding.cardsOverEyes.Show(player, config.CoverTime__BackingField);
			ThePressConfig config2 = thePressEnding.config;
			SoundHandle soundHandle = (SoundHandle)(_003C_003E4__this + 88);
			((SoundHandle*)soundHandle)->SetVolumeScale(config2.BuriedVolumeShare__BackingField);
			ThePressConfig config3 = thePressEnding.config;
			SoundHandle soundHandle2 = (SoundHandle)(_003C_003E4__this + 88);
			((SoundHandle*)soundHandle2)->Stop(config3.BuriedFadeOutTime__BackingField);
			ThePressConfig config4 = thePressEnding.config;
			SoundHandle soundHandle3 = (SoundHandle)(_003C_003E4__this + 104);
			((SoundHandle*)soundHandle3)->SetVolumeScale(config4.BuriedVolumeShare__BackingField);
			ThePressConfig config5 = thePressEnding.config;
			SoundHandle soundHandle4 = (SoundHandle)(_003C_003E4__this + 104);
			num = config5.BuriedFadeOutTime__BackingField;
			((SoundHandle*)soundHandle4)->Stop(config5.BuriedFadeOutTime__BackingField);
			ThePressConfig config6 = thePressEnding.config;
			TimeSpan delayTimeSpan = TimeSpan.FromSeconds(config6.CoverTime__BackingField);
			if (obj == null)
			{
			}
			bool cancelImmediately = default;
			UniTask uniTask2 = UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, PlayerLoopTiming.Update, (CancellationToken)flag2, cancelImmediately);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
			object obj3 = default;
			bool flag4 = obj3 == null;
			playerLoopTiming = PlayerLoopTiming.Update;
			flag = false;
			awaiter3 = awaiter2;
			if (!flag4)
			{
				goto IL_0423;
			}
			_003C_003E1__state = 1;
			_003C_003Eu__1 = awaiter2;
			AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder2 = (AsyncUniTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncUniTaskMethodBuilder*)asyncUniTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
			return;
			IL_0423:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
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

	private TicketPress press;

	private TicketFlood flood;

	private CardsOverEyes cardsOverEyes;

	private ThePressConfig config;

	private IAudioService audioService;

	private ICameraService cameraService;

	private SoundHandle pressRunning;

	private SoundHandle pouring;

	private Player buried;

	private void Construct(IConfigsProvider configsProvider, IAudioService audioService, ICameraService cameraService)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		ThePressConfig thePressConfig = default;
		config = thePressConfig;
		this.audioService = audioService;
		this.cameraService = cameraService;
	}

	private void Awake()
	{
		GameObject gameObject = press.gameObject;
		gameObject.SetActive(value: true);
	}

	private unsafe void Update()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected VT, but got Unknown
		//IL_0075: Expected Ref, but got VT
		TicketFlood ticketFlood = flood;
		if (ticketFlood.IsStarted__BackingField && !buried)
		{
			TicketFlood ticketFlood2 = flood;
			SoundHandle soundHandle = (SoundHandle)(this + 104);
			((SoundHandle*)soundHandle)->SetVolumeScale(ticketFlood2.FlowShare__BackingField);
		}
	}

	private unsafe void OnDisable()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected VT, but got Unknown
		//IL_0092: Expected Ref, but got VT
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected VT, but got Unknown
		//IL_00ab: Expected Ref, but got VT
		SoundHandle soundHandle = (SoundHandle)(this + 88);
		((SoundHandle*)soundHandle)->Stop();
		SoundHandle soundHandle2 = (SoundHandle)(this + 104);
		((SoundHandle*)soundHandle2)->Stop();
		if ((bool)buried)
		{
			PlayerMovement movement = buried.Movement;
			movement.EnableMoveInput();
			PlayerLook look = buried.Look;
			look.EnableLookInput();
		}
		buried = null;
	}

	public unsafe override UniTask PlayAsync(Player player, CancellationToken cancellationToken)
	{
		//IL_004c: Expected native int or pointer, but got VT
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_003CPlayAsync_003Ed__13 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	private unsafe void StartPress()
	{
		//IL_003e: Expected I, but got Obj
		//IL_0076: Expected Obj, but got I
		//IL_007f: Expected Obj, but got I4
		//IL_00e6: Expected I, but got Obj
		//IL_03da: Expected Obj, but got I
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Expected Obj, but got Unknown
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Expected Obj, but got Unknown
		//IL_011e: Expected Obj, but got I
		//IL_0127: Expected Obj, but got I4
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_01a2: Expected I, but got Obj
		//IL_042b: Expected Obj, but got I
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Expected Obj, but got Unknown
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_023d: Expected VT, but got Obj
		//IL_01da: Expected Obj, but got I
		//IL_01e3: Expected Obj, but got I4
		//IL_025e: Expected I, but got Obj
		//IL_047c: Expected Obj, but got I
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Expected Obj, but got Unknown
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Expected Obj, but got Unknown
		//IL_02f9: Expected VT, but got Obj
		//IL_0296: Expected Obj, but got I
		//IL_029f: Expected Obj, but got I4
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected Obj, but got Unknown
		//IL_04cd: Expected Obj, but got I
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Expected Obj, but got Unknown
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Expected Obj, but got Unknown
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Expected Obj, but got Unknown
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Expected VT, but got Unknown
		//IL_03b6: Expected Ref, but got VT
		Transform transform = press.transform;
		Vector3 position = transform.position;
		IAudioService audioService = this.audioService;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v308 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00b6;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v308 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v324 @ r9_v10+v326 @ rax_v69*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v308 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00b6;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v324 @ r9_v10+8+v383 @ rcx_v52*8]");
		object obj6 = (nint)0 + (nint)7;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00c5;
		IL_0229:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v571 @ rax_v12] (should have been resolved before IL gen)");
		object obj10 = default;
		pressRunning = (SoundHandle)obj10;
		TicketFlood ticketFlood = flood;
		IAudioService audioService2 = this.audioService;
		nint num2 = (nint)audioService2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v596 @ r10_v8 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_02d6;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v596 @ r10_v8 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj11 = 0;
		object obj12 = 0;
		while (true)
		{
			object obj13 = obj12 + obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v611 @ r8_v16+v614 @ rax_v36*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj12++;
			object obj14 = obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v596 @ r10_v8 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj14 < 0)
			{
				continue;
			}
			goto IL_02d6;
		}
		object obj15 = obj12 + obj12;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v611 @ r8_v16+8+v672 @ rcx_v34*8]");
		object obj16 = (nint)0 + (nint)9;
		object obj17 = obj16 + 19;
		object obj18 = obj17 << 4;
		object obj19 = obj18 + num2;
		goto IL_02e5;
		IL_02e5:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v669 @ rax_v17] (should have been resolved before IL gen)");
		object obj20 = default;
		pouring = (SoundHandle)obj20;
		flood.StartFlood();
		Component component = press;
		GameObject gameObject = press.gameObject;
		gameObject.SetActive(value: true);
		_ = flood;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ rbx_v6 (UnityEngine.Component)+48]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ rbx_v6 (UnityEngine.Component)+44]");
			TicketPress.Flight[] array = new TicketPress.Flight[0];
		}
		_ = 0;
		_ = 1;
		TicketFlood ticketFlood2 = flood;
		SoundHandle soundHandle = (SoundHandle)(this + 104);
		((SoundHandle*)soundHandle)->SetVolumeScale(ticketFlood2.FlowShare__BackingField);
		return;
		IL_015e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_016d;
		IL_02d6:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_02e5;
		IL_00b6:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00c5;
		IL_00c5:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v380 @ rax_v6] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		nint num3 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v403 @ r10_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_015e;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v403 @ r10_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj21 = 0;
		object obj22 = 0;
		while (true)
		{
			object obj23 = obj22 + obj22;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v418 @ r8_v22+v421 @ rax_v58*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj22++;
			object obj24 = obj22;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v403 @ r10_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj24 < 0)
			{
				continue;
			}
			goto IL_015e;
		}
		object obj25 = obj22 + obj22;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v418 @ r8_v22+8+v479 @ rcx_v46*8]");
		object obj26 = (nint)0 + (nint)10;
		object obj27 = obj26 + 19;
		object obj28 = obj27 << 4;
		object obj29 = obj28 + num3;
		goto IL_016d;
		IL_016d:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v476 @ rax_v9] (should have been resolved before IL gen)");
		IAudioService audioService3 = this.audioService;
		Transform transform2 = press.transform;
		nint num4 = (nint)audioService3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v498 @ r10_v6 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_021a;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v498 @ r10_v6 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj30 = 0;
		object obj31 = 0;
		while (true)
		{
			object obj32 = obj31 + obj31;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v513 @ r8_v19+v516 @ rax_v47*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj31++;
			object obj33 = obj31;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v498 @ r10_v6 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj33 < 0)
			{
				continue;
			}
			goto IL_021a;
		}
		object obj34 = obj31 + obj31;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v513 @ r8_v19+8+v574 @ rcx_v40*8]");
		object obj35 = (nint)0 + (nint)9;
		object obj36 = obj35 + 19;
		object obj37 = obj36 << 4;
		object obj38 = obj37 + num4;
		goto IL_0229;
		IL_021a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0229;
	}

	private unsafe void CloseOverEyes(Player player)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected VT, but got Unknown
		//IL_0098: Expected Ref, but got VT
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected VT, but got Unknown
		//IL_00c4: Expected Ref, but got VT
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected VT, but got Unknown
		//IL_00f0: Expected Ref, but got VT
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected VT, but got Unknown
		//IL_011c: Expected Ref, but got VT
		buried = player;
		PlayerMovement movement = player.Movement;
		movement.DisableMoveInput();
		PlayerLook look = player.Look;
		look.DisableLookInput();
		ThePressConfig thePressConfig = config;
		cardsOverEyes.Show(player, thePressConfig.CoverTime__BackingField);
		ThePressConfig thePressConfig2 = config;
		SoundHandle soundHandle = (SoundHandle)(this + 88);
		((SoundHandle*)soundHandle)->SetVolumeScale(thePressConfig2.BuriedVolumeShare__BackingField);
		ThePressConfig thePressConfig3 = config;
		SoundHandle soundHandle2 = (SoundHandle)(this + 88);
		((SoundHandle*)soundHandle2)->Stop(thePressConfig3.BuriedFadeOutTime__BackingField);
		ThePressConfig thePressConfig4 = config;
		SoundHandle soundHandle3 = (SoundHandle)(this + 104);
		((SoundHandle*)soundHandle3)->SetVolumeScale(thePressConfig4.BuriedVolumeShare__BackingField);
		ThePressConfig thePressConfig5 = config;
		SoundHandle soundHandle4 = (SoundHandle)(this + 104);
		((SoundHandle*)soundHandle4)->Stop(thePressConfig5.BuriedFadeOutTime__BackingField);
	}

	private unsafe bool _003CPlayAsync_003Eb__13_0()
	{
		//IL_01ee: Expected I4, but got Obj
		//IL_0112: Expected VT, but got Ref
		if ((object)flood != null)
		{
			TicketWading wading = flood.Wading;
			if ((object)wading != null)
			{
				if (!wading.IsStarted__BackingField || !wading.wader)
				{
					return false;
				}
				if ((object)wading.wader != null)
				{
					PlayerLook look = wading.wader.Look;
					if ((object)look != null)
					{
						Vector3 eyePosition = look.EyePosition;
						if ((object)wading.flood != null)
						{
							object obj = default;
							float levelAt = wading.flood.GetLevelAt((Vector3)(&obj));
							if ((object)wading.wader != null)
							{
								PlayerLook look2 = wading.wader.Look;
								if ((object)look2 != null)
								{
									Vector3 eyePosition2 = look2.EyePosition;
									ThePressConfig thePressConfig = wading.config;
									if ((object)wading.config != null)
									{
										float num = eyePosition2.y - thePressConfig.EyeCoverGap__BackingField;
										bool flag = levelAt < num;
										return !flag;
									}
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
