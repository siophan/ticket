using System;
using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Endings.WallsAreATicket;

public class WallHolePull : MonoBehaviour, IInjectable
{
	private Volume blur;

	private float widening = 25f;

	private float approach = 0.6f;

	private float lookDepth = 1f;

	private WallsAreATicketConfig config;

	private IAudioService audioService;

	private Player pulled;

	private Transform eyesEnd;

	private Vector3 eyesStart;

	private float elapsed;

	private bool IsStarted__BackingField;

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

	private void Construct(IConfigsProvider configsProvider, IAudioService audioService)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		WallsAreATicketConfig wallsAreATicketConfig = default;
		config = wallsAreATicketConfig;
		this.audioService = audioService;
	}

	private void Update()
	{
		if (IsStarted__BackingField)
		{
			PullOn();
		}
	}

	private void OnDisable()
	{
		if (IsStarted__BackingField)
		{
			IsStarted__BackingField = false;
			if ((bool)blur)
			{
				Volume volume = blur;
				volume.weight = 0f;
			}
			if ((bool)pulled)
			{
				Player player = pulled;
				PlayerMovement movement = pulled.Movement;
				movement.StopCarrying();
				PlayerMovement movement2 = pulled.Movement;
				movement2.EnableMoveInput();
				PlayerLook look = pulled.Look;
				look.EnableLookInput();
				player.Zoom__BackingField.StopWidening();
			}
			pulled = null;
		}
	}

	public void StartPull(Player player, Transform eyesEnd)
	{
		//IL_003d: Expected VT, but got F4
		//IL_011c: Expected I, but got Obj
		//IL_0154: Expected Obj, but got I
		//IL_015d: Expected F4, but got I4
		//IL_01e0: Expected Obj, but got I
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected Obj, but got Unknown
		//IL_0182: Invalid comparison between F4 and I
		pulled = player;
		this.eyesEnd = eyesEnd;
		PlayerLook look = player.Look;
		Vector3 eyePosition = look.EyePosition;
		Volume volume = blur;
		eyesStart = (Vector3)eyePosition.x;
		_ = eyePosition.z;
		elapsed = 0f;
		volume.weight = 0f;
		GameObject gameObject = blur.gameObject;
		gameObject.SetActive(value: true);
		blur.enabled = true;
		PlayerMovement movement = player.Movement;
		movement.DisableMoveInput();
		PlayerLook look2 = player.Look;
		look2.DisableLookInput();
		PlayerMovement movement2 = player.Movement;
		movement2.StartCarrying();
		player.Zoom__BackingField.StartWidening();
		IAudioService audioService = this.audioService;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r9_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0196;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r9_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		float num2 = 0f;
		while (true)
		{
			float num3 = num2 + num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ r8_v9+v269 @ rax_v26 (System.Single)*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			num2++;
			float num4 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r9_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if (num4 < 0f)
			{
				continue;
			}
			goto IL_0196;
		}
		float num5 = num2 + num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ r8_v9+8+v325 @ rcx_v23 (System.Single)*8]");
		object obj2 = (nint)0 + (nint)8;
		object obj3 = obj2 + 19;
		object obj4 = obj3 << 4;
		object obj5 = obj4 + num;
		goto IL_01a5;
		IL_0196:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01a5;
		IL_01a5:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v322 @ rax_v19] (should have been resolved before IL gen)");
		IsStarted__BackingField = true;
	}

	public void StopPull()
	{
		if (IsStarted__BackingField)
		{
			IsStarted__BackingField = false;
			if ((bool)blur)
			{
				Volume volume = blur;
				volume.weight = 0f;
			}
			if ((bool)pulled)
			{
				Player player = pulled;
				PlayerMovement movement = pulled.Movement;
				movement.StopCarrying();
				PlayerMovement movement2 = pulled.Movement;
				movement2.EnableMoveInput();
				PlayerLook look = pulled.Look;
				look.EnableLookInput();
				player.Zoom__BackingField.StopWidening();
			}
			pulled = null;
		}
	}

	private static void LetGoOf(Player player)
	{
		PlayerMovement movement = player.Movement;
		movement.StopCarrying();
		PlayerMovement movement2 = player.Movement;
		movement2.EnableMoveInput();
		PlayerLook look = player.Look;
		look.EnableLookInput();
		player.Zoom__BackingField.StopWidening();
	}

	private unsafe void PullOn()
	{
		//IL_007d: Invalid comparison between I4 and F4
		//IL_009d: Expected F4, but got I4
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected Obj, but got Unknown
		//IL_017e: Expected VT, but got Ref
		//IL_01f0: Expected VT, but got Ref
		float deltaTime = Time.deltaTime;
		WallsAreATicketConfig wallsAreATicketConfig = config;
		float num = (elapsed = deltaTime + elapsed) / wallsAreATicketConfig.PullDuration__BackingField;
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
		float num2 = DOVirtual.EasedValue(0f, 1f, lifetimePercentage, wallsAreATicketConfig.PullEase__BackingField);
		Vector3 eyesAt = GetEyesAt(num2);
		Vector3 position = eyesEnd.position;
		Vector3 forward = eyesEnd.forward;
		PlayerLook look = pulled.Look;
		float deltaTime2 = Time.deltaTime;
		WallsAreATicketConfig wallsAreATicketConfig2 = config;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj = deltaTime2 ^ 0;
		object obj2 = obj / wallsAreATicketConfig2.PullTurnTime__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C3B60");
		float share = 1f - (float)obj2;
		object obj3 = default;
		look.TurnToward((Vector3)(&obj3), share);
		PlayerMovement movement = pulled.Movement;
		Transform transform = pulled.transform;
		Vector3 position2 = transform.position;
		PlayerLook look2 = pulled.Look;
		Vector3 eyePosition = look2.EyePosition;
		movement.CarryTo((Vector3)(&obj3));
		Player player = pulled;
		float num3 = num2 * widening;
		player.Zoom__BackingField.SetWidening(num3);
		Volume volume = blur;
		volume.weight = num2;
	}

	private unsafe Vector3 GetEyesAt(float pull)
	{
		//IL_029c: Expected VT, but got Obj
		//IL_00b7: Expected Obj, but got F4
		//IL_00cf: Invalid comparison between F4 and I4
		//IL_00de: Invalid comparison between F4 and I4
		//IL_00ed: Invalid comparison between I4 and F4
		//IL_0130: Expected Obj, but got F4
		//IL_013e: Expected Obj, but got F4
		//IL_0163: Invalid comparison between F4 and I4
		//IL_0172: Invalid comparison between F4 and I4
		//IL_02f2: Expected Obj, but got I4
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Expected Obj, but got Unknown
		//IL_010d: Expected F4, but got I4
		//IL_01da: Expected Obj, but got F4
		//IL_01e8: Expected Obj, but got F4
		//IL_020d: Invalid comparison between F4 and I4
		//IL_021c: Invalid comparison between F4 and I4
		//IL_0358: Expected Obj, but got I4
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Expected Obj, but got Unknown
		//IL_036e: Expected F4, but got I4
		//IL_01b7: Expected F4, but got I4
		//IL_03b1: Expected native int or pointer, but got VT
		//IL_03be: Expected native int or pointer, but got VT
		if ((object)eyesEnd != null)
		{
			Vector3 position = eyesEnd.position;
			if ((object)eyesEnd != null)
			{
				Vector3 forward = eyesEnd.forward;
				float num = approach * forward.z;
				float num2 = position.z - num;
				float num3 = 0f - pull;
				object obj = pull & num3;
				bool flag = (nint)obj < 0;
				bool flag2 = num3 < 0f;
				bool flag3 = num3 == 0f;
				float num4;
				if (0f > pull)
				{
					num4 = 0f;
				}
				else
				{
					float num5 = 1f - pull;
					object obj2 = 1f ^ pull;
					object obj3 = 1f ^ num5;
					object obj4 = obj2 & obj3;
					flag = (nint)obj4 < 0;
					flag2 = num5 < 0f;
					flag3 = num5 == 0f;
					bool flag4 = !(1f > pull);
					num4 = 1f;
					if (!flag4)
					{
						num4 = pull;
					}
				}
				float num6 = num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Endings.WallsAreATicket.WallHolePull)+60]");
				float num7 = num6 - 0f;
				float num8 = num7 * num4;
				float num9 = num8;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Endings.WallsAreATicket.WallHolePull)+60]");
				float num10 = num9 + 0f;
				bool flag5 = flag2 == flag;
				object obj5 = !flag5;
				object obj6 = obj5 | flag3;
				float num11;
				if (obj6 == null)
				{
					num11 = 0f;
				}
				else
				{
					float num12 = 1f - pull;
					object obj7 = 1f ^ pull;
					object obj8 = 1f ^ num12;
					object obj9 = obj7 & obj8;
					flag = (nint)obj9 < 0;
					flag2 = num12 < 0f;
					flag3 = num12 == 0f;
					bool flag6 = !(1f > pull);
					num11 = 1f;
					if (!flag6)
					{
						num11 = pull;
					}
				}
				float num13 = position.z - num2;
				float num14 = num13 * num11;
				float num15 = num14 + num2;
				bool flag7 = flag2 == flag;
				object obj10 = !flag3;
				object obj11 = flag7 & obj10;
				float num16 = 0f;
				if (obj11 == null)
				{
					bool flag8 = !(1f > pull);
					num16 = 1f;
					if (!flag8)
					{
						num16 = pull;
					}
				}
				float num17 = num15 - num10;
				float num18 = num17 * num16;
				float z = num18 + num10;
				Vector3 vector = default;
				float x = default;
				((Vector3*)(nint)vector)->x = x;
				((Vector3*)(nint)vector)->z = z;
				return vector;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}
}
