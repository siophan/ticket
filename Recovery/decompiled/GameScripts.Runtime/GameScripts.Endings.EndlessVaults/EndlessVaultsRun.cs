using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.Audio;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Endings.EndlessVaults;

public class EndlessVaultsRun : MonoBehaviour, IInjectable
{
	private Volume blur;

	private float widening = 35f;

	private EndlessVaultsConfig config;

	private IAudioService audioService;

	private Vector3 middleLinePoint;

	private Vector3 direction;

	private float startSpeed;

	private float elapsed;

	private SoundHandle wind;

	private bool isWindDying;

	private bool IsStarted__BackingField;

	private Player Runner__BackingField;

	public bool IsStarted
	{
		get
		{
			return IsStarted__BackingField;
		}
		private set
		{
			IsStarted__BackingField = value;
		}
	}

	public Player Runner
	{
		get
		{
			return Runner__BackingField;
		}
		private set
		{
			Runner__BackingField = value;
		}
	}

	private void Construct(IConfigsProvider configsProvider, IAudioService audioService)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		EndlessVaultsConfig endlessVaultsConfig = default;
		config = endlessVaultsConfig;
		this.audioService = audioService;
	}

	private void Update()
	{
		if (IsStarted__BackingField)
		{
			RunOn();
		}
	}

	private unsafe void OnDestroy()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected VT, but got Unknown
		//IL_0029: Expected Ref, but got VT
		if (IsStarted__BackingField)
		{
			SoundHandle soundHandle = (SoundHandle)(this + 96);
			IsStarted__BackingField = false;
			((SoundHandle*)soundHandle)->Stop();
			if ((bool)blur)
			{
				Volume volume = blur;
				volume.weight = 0f;
			}
			if ((bool)Runner__BackingField)
			{
				Player player = Runner__BackingField;
				PlayerMovement movement = Runner__BackingField.Movement;
				movement.StopScriptedMove();
				PlayerMovement movement2 = Runner__BackingField.Movement;
				movement2.EnableMoveInput();
				PlayerLook look = Runner__BackingField.Look;
				look.EnableLookInput();
				player.Zoom__BackingField.StopWidening();
				PlayerFootsteps footsteps = Runner__BackingField.Footsteps;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805B8AF0");
			}
			Runner__BackingField = null;
		}
	}

	public unsafe void StartRun(Player player, Vector3 middleLinePoint, Vector3 direction)
	{
		//IL_03bb: Expected VT, but got F4
		//IL_03d3: Expected I, but got Obj
		//IL_03e3: Expected Obj, but got I
		//IL_03f1: Expected I, but got Obj
		//IL_0401: Expected Obj, but got I
		//IL_041e: Expected Obj, but got I
		//IL_0463: Expected F4, but got Obj
		//IL_047a: Invalid comparison between Obj and F4
		//IL_0153: Expected I, but got Obj
		//IL_0163: Expected Obj, but got I
		//IL_016b: Expected VT, but got Obj
		//IL_017b: Expected F4, but got I
		//IL_0138: Expected VT, but got F4
		//IL_0288: Expected I, but got Obj
		//IL_0325: Expected VT, but got Obj
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Expected VT, but got Unknown
		//IL_033e: Expected Ref, but got VT
		//IL_02c0: Expected Obj, but got I
		//IL_02c9: Expected F4, but got I4
		//IL_0374: Expected Obj, but got I
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Expected Obj, but got Unknown
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Expected Obj, but got Unknown
		//IL_02ee: Invalid comparison between F4 and I
		Runner__BackingField = player;
		this.middleLinePoint = (Vector3)middleLinePoint.x;
		_ = middleLinePoint.z;
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v5 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj = 0;
		nint num2 = (nint)typeof(Mathf);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rax_v6 (Il2CppClass<UnityEngine.Mathf>)+98]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v3+18]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v3+18]");
		object obj3 = num3 * 0;
		float num5 = default;
		float num4 = num5 * num5;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v3+20]");
		float num6 = 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v3+20]");
		float num7 = num6 * 0f;
		float num8 = num4 + (float)obj3;
		float num9 = (float)obj2;
		float num10 = num8 + num7;
		object obj4 = default;
		float num21;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num10))
		{
			float num11 = num5 * (float)obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v3+18]");
			float num12 = 0f * direction.x;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v3+20]");
			float num13 = 0f * direction.z;
			float num14 = num11 + num12;
			float num15 = num14 + num13;
			float num16 = num15 / num10;
			num7 = num16 * num5;
			float num17 = num16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v3+20]");
			float num18 = num17 * 0f;
			float num19 = direction.z - num18;
			float num20 = num5;
			num9 = num5;
			num21 = num19;
		}
		else
		{
			float num20 = direction.x;
			num21 = direction.z;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		Vector3 vector;
		if (num9 > 1E-05f)
		{
			num7 = (float)obj4 / num9;
			float num20 = num21 / num9;
			vector = (Vector3)num5;
			float num22 = num20;
		}
		else
		{
			nint num23 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rax_v40 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj5 = 0;
			vector = (Vector3)obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v169 @ rcx_v29+8]");
			float num22 = 0f;
		}
		this.direction = vector;
		PlayerMovement movement = player.Movement;
		float horizontalSpeed = movement.HorizontalSpeed;
		Volume volume = blur;
		startSpeed = horizontalSpeed;
		elapsed = 0f;
		volume.weight = 0f;
		GameObject gameObject = blur.gameObject;
		gameObject.SetActive(value: true);
		blur.enabled = true;
		PlayerMovement movement2 = player.Movement;
		movement2.DisableMoveInput();
		PlayerLook look = player.Look;
		look.DisableLookInput();
		PlayerMovement movement3 = player.Movement;
		movement3.StartScriptedMove();
		player.Zoom__BackingField.StartWidening();
		IAudioService audioService = this.audioService;
		nint num24 = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v409 @ r9_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0302;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v409 @ r9_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj6 = 0;
		float num25 = 0f;
		while (true)
		{
			float num26 = num25 + num25;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v423 @ r8_v9+v450 @ rax_v32 (System.Single)*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			num25++;
			float num27 = num25;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v409 @ r9_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if (num27 < 0f)
			{
				continue;
			}
			goto IL_0302;
		}
		float num28 = num25 + num25;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v423 @ r8_v9+8+v480 @ rcx_v27 (System.Single)*8]");
		object obj7 = (nint)0 + (nint)8;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num24;
		goto IL_0311;
		IL_0302:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0311;
		IL_0311:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v482 @ rax_v23] (should have been resolved before IL gen)");
		object obj11 = default;
		wind = (SoundHandle)obj11;
		SoundHandle soundHandle = (SoundHandle)(this + 96);
		((SoundHandle*)soundHandle)->SetVolumeScale(0f);
		isWindDying = false;
	}

	public unsafe void StopRun()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected VT, but got Unknown
		//IL_0029: Expected Ref, but got VT
		if (IsStarted__BackingField)
		{
			SoundHandle soundHandle = (SoundHandle)(this + 96);
			IsStarted__BackingField = false;
			((SoundHandle*)soundHandle)->Stop();
			if ((bool)blur)
			{
				Volume volume = blur;
				volume.weight = 0f;
			}
			if ((bool)Runner__BackingField)
			{
				Player player = Runner__BackingField;
				PlayerMovement movement = Runner__BackingField.Movement;
				movement.StopScriptedMove();
				PlayerMovement movement2 = Runner__BackingField.Movement;
				movement2.EnableMoveInput();
				PlayerLook look = Runner__BackingField.Look;
				look.EnableLookInput();
				player.Zoom__BackingField.StopWidening();
				PlayerFootsteps footsteps = Runner__BackingField.Footsteps;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805B8AF0");
			}
			Runner__BackingField = null;
		}
	}

	private static void LetGoOf(Player player)
	{
		PlayerMovement movement = player.Movement;
		movement.StopScriptedMove();
		PlayerMovement movement2 = player.Movement;
		movement2.EnableMoveInput();
		PlayerLook look = player.Look;
		look.EnableLookInput();
		player.Zoom__BackingField.StopWidening();
		PlayerFootsteps footsteps = player.Footsteps;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805B8AF0");
	}

	private unsafe void RunOn()
	{
		//IL_0078: Invalid comparison between I4 and F4
		//IL_0098: Expected F4, but got I4
		//IL_00dc: Invalid comparison between I4 and F4
		//IL_016c: Expected VT, but got Ref
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected Obj, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected Obj, but got Unknown
		//IL_01f0: Expected VT, but got Ref
		//IL_0271: Invalid comparison between I4 and F4
		//IL_0280: Expected F4, but got I4
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Expected VT, but got Unknown
		//IL_0380: Expected Ref, but got VT
		//IL_0363: Expected Ref, but got VT
		float deltaTime = Time.deltaTime;
		EndlessVaultsConfig endlessVaultsConfig = config;
		float num = (elapsed = deltaTime + elapsed) / endlessVaultsConfig.RunDuration__BackingField;
		float lifetimePercentage;
		if (0f > num)
		{
			lifetimePercentage = 0f;
		}
		else
		{
			bool flag = !(1f > num);
			lifetimePercentage = 1f;
			if (!flag)
			{
				lifetimePercentage = num;
			}
		}
		float num2 = DOVirtual.EasedValue(0f, 1f, lifetimePercentage, endlessVaultsConfig.RunEase__BackingField);
		if (0f > num2 || 1f > num2)
		{
		}
		PlayerMovement movement = Runner__BackingField.Movement;
		Vector3 vector = OffMiddleLine();
		EndlessVaultsConfig endlessVaultsConfig2 = config;
		float num3 = vector.y / endlessVaultsConfig2.RunSettleTime__BackingField;
		Vector3 vector2 = default;
		movement.SetScriptedVelocity((Vector3)(&vector2));
		PlayerLook look = Runner__BackingField.Look;
		float deltaTime2 = Time.deltaTime;
		EndlessVaultsConfig endlessVaultsConfig3 = config;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj = deltaTime2 ^ 0;
		object obj2 = obj / endlessVaultsConfig3.RunSettleTime__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C3B60");
		float share = 1f - (float)obj2;
		look.TurnToward((Vector3)(&vector2), share);
		Player player = Runner__BackingField;
		float num4 = num2 * widening;
		player.Zoom__BackingField.SetWidening(num4);
		Volume volume = blur;
		volume.weight = num2;
		EndlessVaultsConfig endlessVaultsConfig4 = config;
		float num5 = elapsed / endlessVaultsConfig4.RunSoundCrossfadeTime__BackingField;
		bool flag2 = 0f > num5;
		float num6 = 0f;
		if (!flag2)
		{
			bool flag3 = !(1f > num5);
			num6 = 1f;
			if (!flag3)
			{
				num6 = num5;
			}
		}
		PlayerFootsteps footsteps = Runner__BackingField.Footsteps;
		float num7 = 1f - num6;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805B8AF0");
		if (!isWindDying)
		{
			EndlessVaultsConfig endlessVaultsConfig5 = config;
			SoundHandle soundHandle = (SoundHandle)(this + 96);
			if (!(endlessVaultsConfig5.RunDuration__BackingField > elapsed))
			{
				((SoundHandle*)soundHandle)->Stop(endlessVaultsConfig5.WindFadeOutTime__BackingField);
				isWindDying = true;
			}
			else
			{
				((SoundHandle*)soundHandle)->SetVolumeScale(num6);
			}
		}
	}

	private unsafe void BlowWind(float volumeScale)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected VT, but got Unknown
		//IL_008e: Expected Ref, but got VT
		//IL_0071: Expected Ref, but got VT
		if (!isWindDying)
		{
			EndlessVaultsConfig endlessVaultsConfig = config;
			SoundHandle soundHandle = (SoundHandle)(this + 96);
			if (!(endlessVaultsConfig.RunDuration__BackingField > elapsed))
			{
				((SoundHandle*)soundHandle)->Stop(endlessVaultsConfig.WindFadeOutTime__BackingField);
				isWindDying = true;
			}
			else
			{
				((SoundHandle*)soundHandle)->SetVolumeScale(volumeScale);
			}
		}
	}

	private unsafe Vector3 OffMiddleLine()
	{
		//IL_0215: Expected VT, but got Obj
		//IL_0090: Expected I, but got Obj
		//IL_00bc: Expected Obj, but got I
		//IL_00ca: Expected I, but got Obj
		//IL_00da: Expected Obj, but got I
		//IL_00f7: Expected Obj, but got I
		//IL_0123: Expected Obj, but got I
		//IL_0149: Invalid comparison between Obj and F4
		//IL_0298: Expected native int or pointer, but got VT
		//IL_02a5: Expected native int or pointer, but got VT
		if ((object)Runner__BackingField != null)
		{
			Transform transform = Runner__BackingField.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				float num = position.x - (float)middleLinePoint;
				float num3 = default;
				float num2 = position.y - num3;
				nint num4 = (nint)typeof(Vector3);
				float num5 = position.z;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Endings.EndlessVaults.EndlessVaultsRun)+48]");
				float num6 = num5 - 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v155 @ rax_v5 (Il2CppClass<UnityEngine.Vector3>)+98]");
				object obj = 0;
				nint num7 = (nint)typeof(Mathf);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ rax_v6 (Il2CppClass<UnityEngine.Mathf>)+98]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ rcx_v3+18]");
				nint num8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ rcx_v3+18]");
				object obj3 = num8 * 0;
				float num9 = num3 * num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ rcx_v3+20]");
				nint num10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ rcx_v3+20]");
				object obj4 = num10 * 0;
				float num11 = num9 + (float)obj3;
				float num12 = num11 + (float)obj4;
				float num21;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num12))
				{
					float num13 = num3 * num2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ rcx_v3+18]");
					float num14 = 0f * num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ rcx_v3+20]");
					float num15 = 0f * num6;
					float num16 = num13 + num14;
					float num17 = num16 + num15;
					float num18 = num17 / num12;
					float num19 = num18;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ rcx_v3+20]");
					float num20 = num19 * 0f;
					num6 -= num20;
					num21 = num3;
				}
				else
				{
					num21 = num3;
				}
				object obj5 = default;
				float num22 = (float)obj5 * num3;
				float num23 = num21 * (float)direction;
				float num24 = num22 + num23;
				float num25 = num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Endings.EndlessVaults.EndlessVaultsRun)+54]");
				float num26 = num25 * 0f;
				float num27 = num24 + num26;
				float num28 = num27;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Endings.EndlessVaults.EndlessVaultsRun)+54]");
				float num29 = num28 * 0f;
				float z = num6 - num29;
				Vector3 vector = default;
				((Vector3*)(nint)vector)->x = num3;
				((Vector3*)(nint)vector)->z = z;
				return vector;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}
}
