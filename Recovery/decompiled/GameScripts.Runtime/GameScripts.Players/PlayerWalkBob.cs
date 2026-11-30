using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SettingsService;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerWalkBob : MonoBehaviour, IInjectable
{
	private CinemachineBasicMultiChannelPerlin noise;

	private Player player;

	private PlayerConfig config;

	private ISettingsService settingsService;

	private float bobGain;

	private void Construct(IConfigsProvider configsProvider, ISettingsService settingsService)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		PlayerConfig playerConfig = default;
		config = playerConfig;
		this.settingsService = settingsService;
	}

	private void Awake()
	{
		CinemachineBasicMultiChannelPerlin component = GetComponent<CinemachineBasicMultiChannelPerlin>();
		noise = component;
		Player componentInParent = GetComponentInParent<Player>();
		player = componentInParent;
	}

	private void Update()
	{
		FollowGroundSpeed();
	}

	private void FollowGroundSpeed()
	{
		//IL_00cc: Expected F4, but got I4
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected Obj, but got Unknown
		//IL_0138: Invalid comparison between F4 and Obj
		//IL_0158: Invalid comparison between F4 and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		PlayerMovement movement = player.Movement;
		PlayerConfig playerConfig;
		float num;
		float num2;
		if (!movement.isAirborne)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			object obj = default;
			if (obj != null)
			{
				object obj2 = movement + 88;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
				playerConfig = config;
				object obj3 = default;
				num = (float)obj3 / playerConfig.WalkSpeed__BackingField;
				num2 = bobGain;
				goto IL_00d1;
			}
		}
		playerConfig = config;
		num2 = bobGain;
		num = 0f;
		goto IL_00d1;
		IL_00d1:
		PlayerConfig playerConfig2 = config;
		float deltaTime = Time.deltaTime;
		float num3 = playerConfig.Acceleration__BackingField / playerConfig2.WalkSpeed__BackingField;
		float num4 = deltaTime * num3;
		float num5 = num - num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj4 = num5 & 0;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
		{
			float num6 = ((num5 < 0f) ? (-1f) : 1f);
			float num7 = num6 * num4;
			num = num7 + num2;
		}
		CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = noise;
		bobGain = num;
		cinemachineBasicMultiChannelPerlin.AmplitudeGain = num;
		CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin2 = noise;
		float timeScale = Time.timeScale;
		float frequencyGain = timeScale * bobGain;
		cinemachineBasicMultiChannelPerlin2.FrequencyGain = frequencyGain;
	}
}
