using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerMovement : MonoBehaviour, IInjectable
{
	private CharacterController characterController;

	private PlayerPileClimb pileClimb;

	private bool hasBeenGrounded;

	private bool isAirborne;

	private float highestHeightSinceGrounded;

	private IInputService inputService;

	private IUpgradesService upgradesService;

	private PlayerConfig config;

	private UpgradesConfig upgradesConfig;

	private Vector3 horizontalVelocity;

	private float verticalSpeed;

	private Vector3 scriptedVelocity;

	private bool isPadRunOn;

	private bool IsMoveInputEnabled__BackingField = true;

	private float SpeedMultiplier__BackingField = 1f;

	private bool IsMoveScripted__BackingField;

	private bool IsCarried__BackingField;

	private bool IsWading__BackingField;

	private float WadingSpeedShare__BackingField = 1f;

	private bool IsJumpingEnabled__BackingField = true;

	private Action<float> m_OnGroundDistanceMoved;

	private Action m_OnJumped;

	private Action m_OnLanded;

	public unsafe Vector3 HorizontalVelocity
	{
		get
		{
			//IL_000f: Expected F4, but got VT
			//IL_000a: Expected native int or pointer, but got VT
			//IL_0024: Expected F4, but got I
			//IL_001f: Expected native int or pointer, but got VT
			Vector3 vector = default;
			((Vector3*)(nint)vector)->x = (float)horizontalVelocity;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Players.PlayerMovement)+60]");
			((Vector3*)(nint)vector)->z = 0f;
			return vector;
		}
	}

	public float HorizontalSpeed
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			object obj = this + 88;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
			float result = default;
			return result;
		}
	}

	public bool IsGrounded => !isAirborne;

	public bool IsMoveInputEnabled
	{
		get
		{
			return IsMoveInputEnabled__BackingField;
		}
		private set
		{
			IsMoveInputEnabled__BackingField = value;
		}
	}

	public bool CanRun
	{
		get
		{
			//IL_0063: Expected I4, but got Obj
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				object obj = default;
				bool flag = (nint)obj < 0;
				bool flag2 = obj == null;
				bool flag3 = !flag;
				bool flag4 = !flag2;
				return flag4 & flag3;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsRunning
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			if (IsMoveInputEnabled__BackingField && CanRun)
			{
				if (inputService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj = default;
					if (obj != null)
					{
						return true;
					}
					return isPadRunOn;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return false;
		}
	}

	public float SpeedMultiplier
	{
		get
		{
			return SpeedMultiplier__BackingField;
		}
		private set
		{
			SpeedMultiplier__BackingField = value;
		}
	}

	public float TopRunSpeed
	{
		get
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
			return 0f * SpeedMultiplier__BackingField;
		}
	}

	public bool IsMoveScripted
	{
		get
		{
			return IsMoveScripted__BackingField;
		}
		private set
		{
			IsMoveScripted__BackingField = value;
		}
	}

	public bool IsCarried
	{
		get
		{
			return IsCarried__BackingField;
		}
		private set
		{
			IsCarried__BackingField = value;
		}
	}

	public bool IsWading
	{
		get
		{
			return IsWading__BackingField;
		}
		private set
		{
			IsWading__BackingField = value;
		}
	}

	public float WadingSpeedShare
	{
		get
		{
			return WadingSpeedShare__BackingField;
		}
		private set
		{
			WadingSpeedShare__BackingField = value;
		}
	}

	public bool IsJumpingEnabled
	{
		get
		{
			return IsJumpingEnabled__BackingField;
		}
		private set
		{
			IsJumpingEnabled__BackingField = value;
		}
	}

	public float Radius => characterController.radius;

	private float RunSpeed
	{
		get
		{
			//IL_0015: Expected F4, but got I4
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
			return 0f;
		}
	}

	private float WalkSpeed
	{
		get
		{
			//IL_00bb: Invalid comparison between F4 and I4
			float result;
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				int num = default;
				if (num <= 0)
				{
					goto IL_00dc;
				}
				if ((object)upgradesConfig != null)
				{
					UpgradeConfig upgradeConfig = upgradesConfig.GetConfig(UpgradeId.RunSpeed);
					if (upgradeConfig != null)
					{
						UpgradeRankConfig rank = upgradeConfig.GetRank(num);
						if (rank != null)
						{
							bool flag = rank.WalkSpeed__BackingField > 0f;
							result = rank.WalkSpeed__BackingField;
							if (!flag)
							{
								goto IL_00dc;
							}
							goto IL_0146;
						}
					}
				}
			}
			goto IL_0117;
			IL_0117:
			throw new NullReferenceException();
			IL_0146:
			return result;
			IL_00dc:
			PlayerConfig playerConfig = config;
			if ((object)config == null)
			{
				goto IL_0117;
			}
			result = playerConfig.WalkSpeed__BackingField;
			goto IL_0146;
		}
	}

	private PlayerPileClimb PileClimb
	{
		get
		{
			if ((bool)pileClimb)
			{
				return pileClimb;
			}
			return pileClimb = GetComponent<PlayerPileClimb>();
		}
	}

	private float JumpHeight
	{
		get
		{
			PlayerConfig playerConfig = config;
			if ((object)config != null && upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				return playerConfig.JumpHeight__BackingField;
			}
			throw new NullReferenceException();
		}
	}

	private float JumpTakeOffSpeed
	{
		get
		{
			//IL_008d: Invalid comparison between I4 and F4
			//IL_00b1: Expected F4, but got I4
			PlayerConfig playerConfig = config;
			if ((object)config != null && upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				PlayerConfig playerConfig2 = config;
				if ((object)config != null)
				{
					float num = playerConfig.JumpHeight__BackingField + playerConfig.JumpHeight__BackingField;
					float num2 = num * playerConfig2.Gravity__BackingField;
					if (!(0f > num2))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
						return 0f;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
					return num2;
				}
			}
			throw new NullReferenceException();
		}
	}

	private float Gravity
	{
		get
		{
			//IL_001a: Invalid comparison between F4 and I4
			PlayerConfig playerConfig = config;
			if (verticalSpeed > 0f)
			{
				return playerConfig.Gravity__BackingField;
			}
			return playerConfig.FallGravityMultiplier__BackingField * playerConfig.Gravity__BackingField;
		}
	}

	private Vector2 MoveAxis
	{
		get
		{
			//IL_0046: Expected VT, but got Obj
			if (IsMoveInputEnabled__BackingField)
			{
				if (inputService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					Vector2 result = default;
					return result;
				}
				NullReferenceException ex = new NullReferenceException();
				return (Vector2)ex;
			}
			Vector2 result2 = default;
			return result2;
		}
	}

	private bool WasJumpPressedThisFrame
	{
		get
		{
			//IL_0088: Expected I4, but got Obj
			if (IsMoveInputEnabled__BackingField && IsJumpingEnabled__BackingField && !IsMoveScripted__BackingField)
			{
				if (inputService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					bool result = default;
					return result;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return false;
		}
	}

	public event Action<float> OnGroundDistanceMoved
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnGroundDistanceMoved;
			Action<float> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<float> onGroundDistanceMoved;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onGroundDistanceMoved = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<float>);
					onGroundDistanceMoved = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnGroundDistanceMoved;
				Delegate obj3;
				if ((object)obj == this.m_OnGroundDistanceMoved)
				{
					this.m_OnGroundDistanceMoved = onGroundDistanceMoved;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnGroundDistanceMoved;
				}
				object obj4 = this + 136;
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
			Delegate obj = this.m_OnGroundDistanceMoved;
			Action<float> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<float> onGroundDistanceMoved;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onGroundDistanceMoved = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<float>);
					onGroundDistanceMoved = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnGroundDistanceMoved;
				Delegate obj3;
				if ((object)obj == this.m_OnGroundDistanceMoved)
				{
					this.m_OnGroundDistanceMoved = onGroundDistanceMoved;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnGroundDistanceMoved;
				}
				object obj4 = this + 136;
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

	public event Action OnJumped
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnJumped;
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
				bool flag3 = (object)obj == this.m_OnJumped;
				Delegate obj4;
				if ((object)obj == this.m_OnJumped)
				{
					this.m_OnJumped = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnJumped;
				}
				object obj5 = this + 144;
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
			Delegate obj = this.m_OnJumped;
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
				bool flag3 = (object)obj == this.m_OnJumped;
				Delegate obj4;
				if ((object)obj == this.m_OnJumped)
				{
					this.m_OnJumped = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnJumped;
				}
				object obj5 = this + 144;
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

	public event Action OnLanded
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnLanded;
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
				bool flag3 = (object)obj == this.m_OnLanded;
				Delegate obj4;
				if ((object)obj == this.m_OnLanded)
				{
					this.m_OnLanded = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnLanded;
				}
				object obj5 = this + 152;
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
			Delegate obj = this.m_OnLanded;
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
				bool flag3 = (object)obj == this.m_OnLanded;
				Delegate obj4;
				if ((object)obj == this.m_OnLanded)
				{
					this.m_OnLanded = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnLanded;
				}
				object obj5 = this + 152;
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

	private void Construct(IInputService inputService, IUpgradesService upgradesService, IConfigsProvider configsProvider)
	{
		this.inputService = inputService;
		this.upgradesService = upgradesService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		PlayerConfig playerConfig = default;
		config = playerConfig;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		UpgradesConfig upgradesConfig = default;
		this.upgradesConfig = upgradesConfig;
	}

	private void Awake()
	{
		CharacterController component = GetComponent<CharacterController>();
		characterController = component;
	}

	private void OnDisable()
	{
		//IL_0039: Expected Obj, but got I
		//IL_0049: Expected Obj, but got I
		//IL_0059: Expected Obj, but got I
		Action<float> onGroundDistanceMoved = this.m_OnGroundDistanceMoved;
		if (this.m_OnGroundDistanceMoved != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Action`1<System.Single>)+18]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Action`1<System.Single>)+28]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Action`1<System.Single>)+40]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (should have been resolved before IL gen)");
		}
	}

	private void Update()
	{
		//IL_012c: Expected I, but got Obj
		//IL_013c: Expected Obj, but got I
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected Obj, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected Obj, but got Unknown
		//IL_018e: Invalid comparison between F4 and Obj
		if (IsCarried__BackingField)
		{
			return;
		}
		Vector2 moveAxis = MoveAxis;
		nint num = (nint)typeof(Vector2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v3 (Il2CppClass<UnityEngine.Vector2>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rcx_v3+4]");
		object obj3 = default;
		object obj2 = obj3 - 0;
		object obj4 = moveAxis - obj;
		object obj5 = obj2 * obj2;
		object obj6 = obj4 * obj4;
		object obj7 = obj6 + obj5;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)9.9999994E-11f) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) && !IsMoveScripted__BackingField)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj8 = default;
			if (obj8 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj9 = default;
				if (obj9 != null && CanRun)
				{
					bool flag = !isPadRunOn;
					isPadRunOn = flag;
				}
			}
		}
		else
		{
			isPadRunOn = false;
		}
		if (!IsMoveScripted__BackingField)
		{
			AccelerateTowardsMoveInput();
		}
		else
		{
			horizontalVelocity = scriptedVelocity;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Players.PlayerMovement)+70]");
			_ = 0;
		}
		UpdateVerticalSpeed();
		MoveCharacter();
	}

	public void EnableMoveInput()
	{
		IsMoveInputEnabled__BackingField = true;
	}

	public void DisableMoveInput()
	{
		IsMoveInputEnabled__BackingField = false;
	}

	public void SetSpeedMultiplier(float multiplier)
	{
		SpeedMultiplier__BackingField = multiplier;
	}

	public void StartScriptedMove()
	{
		scriptedVelocity = horizontalVelocity;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Players.PlayerMovement)+60]");
		_ = 0;
		IsMoveScripted__BackingField = true;
	}

	public void SetScriptedVelocity(Vector3 velocity)
	{
		//IL_000e: Expected I, but got Obj
		//IL_001e: Expected Obj, but got I
		//IL_002c: Expected I, but got Obj
		//IL_003c: Expected Obj, but got I
		//IL_0059: Expected Obj, but got I
		//IL_0094: Expected Obj, but got I
		//IL_00ab: Invalid comparison between Obj and F4
		//IL_019c: Expected VT, but got F4
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj = 0;
		nint num2 = (nint)typeof(Mathf);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rax_v2 (Il2CppClass<UnityEngine.Mathf>)+98]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ r8_v1+18]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ r8_v1+18]");
		object obj3 = num3 * 0;
		float num5 = default;
		float num4 = num5 * num5;
		float num6 = num4 + (float)obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ r8_v1+20]");
		nint num7 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ r8_v1+20]");
		object obj4 = num7 * 0;
		float num8 = num6 + (float)obj4;
		float num18;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num8))
		{
			object obj5 = default;
			float num9 = num5 * (float)obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ r8_v1+18]");
			float num10 = 0f * velocity.x;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ r8_v1+20]");
			float num11 = 0f * velocity.z;
			float num12 = num9 + num10;
			float num13 = num12 + num11;
			float num14 = num13 / num8;
			float num15 = num14;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ r8_v1+20]");
			float num16 = num15 * 0f;
			float num17 = velocity.z - num16;
			num18 = num5;
			float num19 = num17;
		}
		else
		{
			num18 = velocity.x;
			float num19 = velocity.z;
		}
		scriptedVelocity = (Vector3)num18;
	}

	public void StopScriptedMove()
	{
		IsMoveScripted__BackingField = false;
	}

	public void StartWading()
	{
		IsWading__BackingField = true;
		WadingSpeedShare__BackingField = 1f;
	}

	public void SetWadingSpeedShare(float share)
	{
		//IL_0009: Invalid comparison between I4 and F4
		//IL_0018: Expected F4, but got I4
		bool flag = 0f > share;
		float num = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > share);
			num = 1f;
			if (!flag2)
			{
				num = share;
			}
		}
		WadingSpeedShare__BackingField = num;
	}

	public void StopWading()
	{
		IsWading__BackingField = false;
		WadingSpeedShare__BackingField = 1f;
	}

	public void EnableJumping()
	{
		IsJumpingEnabled__BackingField = true;
	}

	public void DisableJumping()
	{
		IsJumpingEnabled__BackingField = false;
	}

	public void StartCarrying()
	{
		//IL_002e: Expected I, but got Obj
		//IL_0048: Expected Obj, but got I
		//IL_0052: Expected VT, but got Obj
		IsCarried__BackingField = true;
		characterController.enabled = false;
		nint num = (nint)typeof(Vector3);
		Action<float> onGroundDistanceMoved = this.m_OnGroundDistanceMoved;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ rax_v3 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj = 0;
		horizontalVelocity = (Vector3)obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v27 @ rdx_v2+8]");
		_ = 0;
		verticalSpeed = 0f;
		if (this.m_OnGroundDistanceMoved != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v26 @ rcx_v2 (System.Action`1<System.Single>)+18] (should have been resolved before IL gen)");
		}
	}

	public unsafe void CarryTo(Vector3 position)
	{
		//IL_001c: Expected VT, but got Ref
		Transform transform = base.transform;
		object obj = default;
		transform.position = (Vector3)(&obj);
	}

	public void StopCarrying()
	{
		IsCarried__BackingField = false;
		characterController.enabled = true;
		hasBeenGrounded = false;
	}

	public unsafe void Shove(Vector3 displacement)
	{
		//IL_000f: Expected VT, but got Ref
		object obj = default;
		CollisionFlags collisionFlags = characterController.Move((Vector3)(&obj));
	}

	public unsafe void TeleportTo(Vector3 position, Quaternion rotation)
	{
		//IL_003c: Expected Ref, but got VT
		//IL_0059: Expected VT, but got Ref
		//IL_0086: Expected VT, but got Ref
		//IL_0086: Expected VT, but got Ref
		//IL_00a8: Expected I, but got Obj
		//IL_00b8: Expected Obj, but got I
		//IL_00cc: Expected VT, but got Obj
		bool flag = characterController.enabled;
		characterController.enabled = false;
		Transform transform = base.transform;
		Vector3 vector = Quaternion.Internal_ToEulerRad(ref *(Quaternion*)rotation);
		object obj = default;
		float num = (float)obj * 57.29578f;
		Vector3 euler = default;
		Vector3 vector2 = Quaternion.Internal_MakePositive((Vector3)(&euler));
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
		float num2 = default;
		transform.SetPositionAndRotation((Vector3)(&euler), (Quaternion)(&num2));
		characterController.enabled = flag;
		nint num3 = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ rax_v13 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj2 = 0;
		Action<float> onGroundDistanceMoved = this.m_OnGroundDistanceMoved;
		horizontalVelocity = (Vector3)obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ rcx_v10+8]");
		_ = 0;
		verticalSpeed = 0f;
		hasBeenGrounded = false;
		if (this.m_OnGroundDistanceMoved != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v239 @ rcx_v11 (System.Action`1<System.Single>)+18] (should have been resolved before IL gen)");
		}
	}

	private void FollowPadRunClicks()
	{
		//IL_00dc: Expected I, but got Obj
		//IL_00ec: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_013e: Invalid comparison between F4 and Obj
		Vector2 moveAxis = MoveAxis;
		nint num = (nint)typeof(Vector2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rax_v3 (Il2CppClass<UnityEngine.Vector2>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v3+4]");
		object obj3 = default;
		object obj2 = obj3 - 0;
		object obj4 = moveAxis - obj;
		object obj5 = obj2 * obj2;
		object obj6 = obj4 * obj4;
		object obj7 = obj6 + obj5;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)9.9999994E-11f) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) && !IsMoveScripted__BackingField)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj8 = default;
			if (obj8 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj9 = default;
				if (obj9 != null && CanRun)
				{
					bool flag = !isPadRunOn;
					isPadRunOn = flag;
				}
			}
		}
		else
		{
			isPadRunOn = false;
		}
	}

	private void FollowScriptedVelocity()
	{
		horizontalVelocity = scriptedVelocity;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Players.PlayerMovement)+70]");
		_ = 0;
	}

	private void AccelerateTowardsMoveInput()
	{
		//IL_015a: Expected Obj, but got I4
		//IL_0118: Invalid comparison between F4 and I4
		//IL_0127: Expected Obj, but got I4
		//IL_009a: Expected Obj, but got I4
		//IL_0196: Expected Obj, but got VT
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected Obj, but got Unknown
		//IL_04cb: Invalid comparison between F4 and Obj
		//IL_02c0: Invalid comparison between F4 and Obj
		//IL_0322: Expected I, but got Obj
		//IL_0373: Expected F8, but got I4
		Vector2 moveAxis = MoveAxis;
		float num;
		object obj2;
		if (IsMoveInputEnabled__BackingField && CanRun)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null || (isPadRunOn ? 1 : 0) != (nint)obj)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				float num2 = default;
				num = num2;
				obj2 = 0;
				goto IL_0402;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		int num3 = default;
		if (num3 > 0)
		{
			UpgradeConfig upgradeConfig = upgradesConfig.GetConfig(UpgradeId.RunSpeed);
			UpgradeRankConfig rank = upgradeConfig.GetRank(num3);
			num = rank.WalkSpeed__BackingField;
			bool flag = rank.WalkSpeed__BackingField > 0f;
			obj2 = 0;
			if (flag)
			{
				goto IL_0402;
			}
		}
		PlayerConfig playerConfig = config;
		num = playerConfig.WalkSpeed__BackingField;
		obj2 = 0;
		goto IL_0402;
		IL_04e9:
		Vector3 vector;
		horizontalVelocity = vector;
		return;
		IL_02ff:
		Vector3 vector2 = default;
		vector = vector2;
		float num5;
		float num4 = num5;
		goto IL_04e9;
		IL_0402:
		float num6 = ((!IsWading__BackingField) ? 1f : WadingSpeedShare__BackingField);
		float num7 = num * SpeedMultiplier__BackingField;
		Transform transform = base.transform;
		Vector3 right = transform.right;
		object obj3 = vector2 * moveAxis;
		float num8 = right.x * (float)moveAxis;
		float num9 = right.z * (float)moveAxis;
		Transform transform2 = base.transform;
		Vector3 forward = transform2.forward;
		float num10 = num7 * num6;
		PlayerConfig playerConfig2 = config;
		object obj5 = default;
		object obj4 = vector2 * obj5;
		float num11 = forward.x * (float)obj5;
		float num12 = forward.z * (float)obj5;
		object obj6 = obj4 + obj3;
		float num13 = num11 + num8;
		float num14 = num12 + num9;
		float num15 = (float)obj6 * num10;
		float num16 = num13 * num10;
		num5 = num14 * num10;
		float deltaTime = Time.deltaTime;
		float num17 = SpeedMultiplier__BackingField * playerConfig2.Acceleration__BackingField;
		float num18 = deltaTime * num17;
		float num19 = num16 - (float)horizontalVelocity;
		object obj7 = default;
		float num20 = num15 - (float)obj7;
		float num21 = num5;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Players.PlayerMovement)+60]");
		float num22 = num21 - 0f;
		float num23 = num19 * num19;
		float num24 = num20 * num20;
		float num25 = num22 * num22;
		float num26 = num24 + num23;
		float num27 = num26 + num25;
		bool flag2 = (object)num27 == obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001806E5655h\"");
		if (flag2)
		{
			goto IL_02ff;
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num18) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
		{
			float num28 = num18 * num18;
			if (!(num28 < num27))
			{
				goto IL_02ff;
			}
		}
		nint num29 = (nint)typeof(Math);
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm9,xmm2\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm9\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v638 @ rcx_v10 (Il2CppClass<System.Math>)+DC]");
		double num30;
		if ((nint)0 <= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm9\"");
			num30 = 0.0;
		}
		else
		{
			num30 = Math.Sqrt(0.0);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
		float num31 = num22 / (float)num30;
		float num32 = num31 * num18;
		float num33 = num32;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Players.PlayerMovement)+60]");
		float num34 = num33 + 0f;
		vector = vector2;
		num4 = num34;
		goto IL_04e9;
	}

	private unsafe void UpdateVerticalSpeed()
	{
		//IL_027b: Invalid comparison between F4 and I4
		//IL_01f3: Expected VT, but got Ref
		//IL_00e9: Invalid comparison between I4 and F4
		//IL_0110: Expected F4, but got I4
		if (characterController.isGrounded)
		{
			if (IsMoveInputEnabled__BackingField && IsJumpingEnabled__BackingField && !IsMoveScripted__BackingField)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					PlayerConfig playerConfig = config;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
					PlayerConfig playerConfig2 = config;
					float num = playerConfig.JumpHeight__BackingField + playerConfig.JumpHeight__BackingField;
					float num2 = num * playerConfig2.Gravity__BackingField;
					float num3;
					if (!(0f > num2))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
						num3 = 0f;
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
						num3 = num2;
					}
					verticalSpeed = num3;
					Action onJumped = this.m_OnJumped;
					isAirborne = true;
					if (this.m_OnJumped != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v240.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
					}
					goto IL_02c2;
				}
			}
			verticalSpeed = 0f;
		}
		goto IL_02c2;
		IL_02c2:
		if (IsMoveInputEnabled__BackingField)
		{
			PlayerPileClimb playerPileClimb = ((!pileClimb) ? (pileClimb = GetComponent<PlayerPileClimb>()) : pileClimb);
			object obj2 = default;
			if (playerPileClimb.CanClimbInto((Vector3)(&obj2)))
			{
				PlayerConfig playerConfig3 = config;
				float num4 = verticalSpeed;
				if (verticalSpeed < playerConfig3.PileClimbSpeed__BackingField)
				{
					num4 = playerConfig3.PileClimbSpeed__BackingField;
				}
				verticalSpeed = num4;
				return;
			}
		}
		PlayerConfig playerConfig4 = config;
		float num5 = ((!(verticalSpeed > 0f)) ? (playerConfig4.FallGravityMultiplier__BackingField * playerConfig4.Gravity__BackingField) : playerConfig4.Gravity__BackingField);
		float deltaTime = Time.deltaTime;
		float num6 = deltaTime * num5;
		float num7 = verticalSpeed - num6;
		verticalSpeed = num7;
	}

	private unsafe void MoveCharacter()
	{
		//IL_003a: Expected VT, but got Ref
		//IL_0055: Invalid comparison between F4 and I4
		//IL_0213: Expected F4, but got I4
		//IL_0249: Expected F4, but got I4
		Transform transform = base.transform;
		Vector3 position = transform.position;
		float deltaTime = Time.deltaTime;
		Vector3 vector = default;
		CollisionFlags collisionFlags = characterController.Move((Vector3)(&vector));
		float deltaTime2 = Time.deltaTime;
		if (deltaTime2 > 0f)
		{
			Transform transform2 = base.transform;
			Vector3 position2 = transform2.position;
			if (characterController.isGrounded)
			{
				if (isAirborne)
				{
					Action onLanded = this.m_OnLanded;
					if (this.m_OnLanded != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v460.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
					}
				}
				highestHeightSinceGrounded = position2.y;
				hasBeenGrounded = true;
			}
			else
			{
				float y = highestHeightSinceGrounded;
				bool flag = highestHeightSinceGrounded == position2.y;
				if (highestHeightSinceGrounded < position2.y)
				{
					y = position2.y;
				}
				highestHeightSinceGrounded = y;
				if (!flag)
				{
					PlayerConfig playerConfig = config;
					float num = y - position2.y;
					if (num > playerConfig.LandingFallHeight__BackingField)
					{
						isAirborne = true;
					}
				}
			}
		}
		Transform transform3 = base.transform;
		Vector3 position3 = transform3.position;
		Action<float> onGroundDistanceMoved = this.m_OnGroundDistanceMoved;
		float num2 = position3.z - position.z;
		if (this.m_OnGroundDistanceMoved == null)
		{
			return;
		}
		float num3 = 0f;
		Transform transform4 = transform3;
		if (!isAirborne)
		{
			bool flag2 = isAirborne != isAirborne;
			num3 = 0f;
			transform4 = transform3;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
				num3 = position.z;
				transform4 = null;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v363 @ rbx_v3 (System.Action`1<System.Single>)+18] (should have been resolved before IL gen)");
	}

	private void FollowGroundContact()
	{
		Transform transform = base.transform;
		Vector3 position = transform.position;
		if (characterController.isGrounded)
		{
			if (isAirborne)
			{
				Action onLanded = this.m_OnLanded;
				if (this.m_OnLanded != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v165.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
				}
			}
			highestHeightSinceGrounded = position.y;
			hasBeenGrounded = true;
			return;
		}
		float y = highestHeightSinceGrounded;
		bool flag = highestHeightSinceGrounded == position.y;
		if (highestHeightSinceGrounded < position.y)
		{
			y = position.y;
		}
		highestHeightSinceGrounded = y;
		if (!flag)
		{
			PlayerConfig playerConfig = config;
			float num = y - position.y;
			if (num > playerConfig.LandingFallHeight__BackingField)
			{
				isAirborne = true;
			}
		}
	}
}
