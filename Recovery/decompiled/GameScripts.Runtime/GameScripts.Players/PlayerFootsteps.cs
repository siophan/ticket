using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerFootsteps : MonoBehaviour, IInjectable
{
	private PlayerMovement movement;

	private IAudioService audioService;

	private PlayerConfig config;

	private float distanceSinceFootstep;

	private bool hasPlayedFootstep;

	private float VolumeScale__BackingField = 1f;

	private Action m_OnStepped;

	public float VolumeScale
	{
		get
		{
			return VolumeScale__BackingField;
		}
		private set
		{
			VolumeScale__BackingField = value;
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
				object obj5 = this + 72;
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
				object obj5 = this + 72;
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

	private void Construct(IAudioService audioService, IConfigsProvider configsProvider)
	{
		this.audioService = audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		PlayerConfig playerConfig = default;
		config = playerConfig;
	}

	private void Awake()
	{
		PlayerMovement component = GetComponent<PlayerMovement>();
		movement = component;
	}

	private void OnEnable()
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		PlayerMovement playerMovement = movement;
		Action<float> b = FollowGroundDistance;
		Delegate obj = playerMovement.OnGroundDistanceMoved;
		float distance = default;
		Action<float> action = default;
		while (true)
		{
			Delegate obj2 = Delegate.Combine(obj, b);
			Action<float> onGroundDistanceMoved;
			if ((object)obj2 == null)
			{
				onGroundDistanceMoved = null;
			}
			else
			{
				((PlayerFootsteps)(object)obj2).FollowGroundDistance(distance);
				bool flag = action == null;
				onGroundDistanceMoved = action;
				if (flag)
				{
					break;
				}
			}
			bool flag2 = (object)obj == playerMovement.OnGroundDistanceMoved;
			Delegate obj3;
			if ((object)obj == playerMovement.OnGroundDistanceMoved)
			{
				playerMovement.OnGroundDistanceMoved = onGroundDistanceMoved;
				obj3 = obj;
			}
			else
			{
				obj3 = playerMovement.OnGroundDistanceMoved;
			}
			PlayerFootsteps playerFootsteps = (PlayerFootsteps)(playerMovement + 136);
			if (!flag2)
			{
				playerFootsteps.FollowGroundDistance(distance);
				obj = obj3;
				continue;
			}
			playerFootsteps.FollowGroundDistance(distance);
			return;
		}
		FollowGroundDistance(distance);
	}

	private void OnDisable()
	{
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		PlayerMovement playerMovement = movement;
		Action<float> value = FollowGroundDistance;
		Delegate obj = playerMovement.OnGroundDistanceMoved;
		float distance = default;
		Action<float> action = default;
		while (true)
		{
			Delegate obj2 = Delegate.Remove(obj, value);
			Action<float> onGroundDistanceMoved;
			if ((object)obj2 == null)
			{
				onGroundDistanceMoved = null;
			}
			else
			{
				((PlayerFootsteps)(object)obj2).FollowGroundDistance(distance);
				bool flag = action == null;
				onGroundDistanceMoved = action;
				if (flag)
				{
					break;
				}
			}
			bool flag2 = (object)obj == playerMovement.OnGroundDistanceMoved;
			Delegate obj3;
			if ((object)obj == playerMovement.OnGroundDistanceMoved)
			{
				playerMovement.OnGroundDistanceMoved = onGroundDistanceMoved;
				obj3 = obj;
			}
			else
			{
				obj3 = playerMovement.OnGroundDistanceMoved;
			}
			PlayerFootsteps playerFootsteps = (PlayerFootsteps)(playerMovement + 136);
			if (!flag2)
			{
				playerFootsteps.FollowGroundDistance(distance);
				obj = obj3;
				continue;
			}
			playerFootsteps.FollowGroundDistance(distance);
			distanceSinceFootstep = 0f;
			hasPlayedFootstep = false;
			return;
		}
		Delegate obj4 = default;
		((PlayerFootsteps)(object)obj4).FollowGroundDistance(distance);
	}

	public void SetVolumeScale(float volumeScale)
	{
		VolumeScale__BackingField = volumeScale;
	}

	private void FollowGroundDistance(float distance)
	{
		//IL_0145: Invalid comparison between I4 and F4
		//IL_00ab: Invalid comparison between I4 and F4
		if (0f < distance)
		{
			float num = distance + distanceSinceFootstep;
			PlayerConfig playerConfig = config;
			distanceSinceFootstep = num;
			float num2 = ((!hasPlayedFootstep) ? playerConfig.FirstFootstepDistance__BackingField : playerConfig.FootstepDistance__BackingField);
			if (num2 > num)
			{
				return;
			}
			float num3 = num - num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BF1B0");
			hasPlayedFootstep = true;
			distanceSinceFootstep = num3;
			if (0f < VolumeScale__BackingField)
			{
				Transform transform = base.transform;
				Vector3 position = transform.position;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015080");
				Action onStepped = this.m_OnStepped;
				if (this.m_OnStepped != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v225.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
				}
			}
		}
		else
		{
			distanceSinceFootstep = 0f;
			hasPlayedFootstep = false;
		}
	}

	private void ResetStride()
	{
		distanceSinceFootstep = 0f;
		hasPlayedFootstep = false;
	}
}
