using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Endings.ThePress;

public class TicketWading : MonoBehaviour, IInjectable
{
	private const float SilentStepsDepth = 0.02f;

	private const float StandingGap = 0.15f;

	private Transform ticketFloor;

	private ThePressConfig config;

	private TicketFlood flood;

	private Player wader;

	private float floorLevel;

	private bool IsStarted__BackingField;

	private float Depth__BackingField;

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

	public float Depth
	{
		get
		{
			return Depth__BackingField;
		}
		private set
		{
			Depth__BackingField = value;
		}
	}

	public unsafe bool IsOverEyes
	{
		get
		{
			//IL_0188: Expected I4, but got Obj
			//IL_00b8: Expected VT, but got Ref
			if (IsStarted__BackingField && (bool)wader)
			{
				if ((object)wader != null)
				{
					PlayerLook look = wader.Look;
					if ((object)look != null)
					{
						Vector3 eyePosition = look.EyePosition;
						if ((object)flood != null)
						{
							object obj = default;
							float levelAt = flood.GetLevelAt((Vector3)(&obj));
							if ((object)wader != null)
							{
								PlayerLook look2 = wader.Look;
								if ((object)look2 != null)
								{
									Vector3 eyePosition2 = look2.EyePosition;
									ThePressConfig thePressConfig = config;
									if ((object)config != null)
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
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return false;
		}
	}

	private TicketFlood Flood
	{
		get
		{
			if ((bool)flood)
			{
				return flood;
			}
			return flood = GetComponent<TicketFlood>();
		}
	}

	private void Construct(IConfigsProvider configsProvider)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		ThePressConfig thePressConfig = default;
		config = thePressConfig;
	}

	private void Awake()
	{
		if (!IsStarted__BackingField)
		{
			GameObject gameObject = ticketFloor.gameObject;
			gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (IsStarted__BackingField)
		{
			FollowTickets();
		}
	}

	private void OnDisable()
	{
		if (IsStarted__BackingField)
		{
			IsStarted__BackingField = false;
			if ((bool)ticketFloor)
			{
				GameObject gameObject = ticketFloor.gameObject;
				gameObject.SetActive(value: false);
			}
			if ((bool)wader)
			{
				PlayerMovement movement = wader.Movement;
				movement.StopWading();
				PlayerMovement movement2 = wader.Movement;
				movement2.EnableJumping();
				PlayerFootsteps footsteps = wader.Footsteps;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805B8AF0");
			}
			wader = null;
		}
	}

	public void StartWading(Player player)
	{
		wader = player;
		Transform transform = player.transform;
		floorLevel = transform.position.y;
		Depth__BackingField = 0f;
		PlayerMovement movement = player.Movement;
		movement.StartWading();
		GameObject gameObject = ticketFloor.gameObject;
		gameObject.SetActive(value: true);
		IsStarted__BackingField = true;
		FollowTickets();
	}

	public void StopWading()
	{
		if (IsStarted__BackingField)
		{
			IsStarted__BackingField = false;
			if ((bool)ticketFloor)
			{
				GameObject gameObject = ticketFloor.gameObject;
				gameObject.SetActive(value: false);
			}
			if ((bool)wader)
			{
				PlayerMovement movement = wader.Movement;
				movement.StopWading();
				PlayerMovement movement2 = wader.Movement;
				movement2.EnableJumping();
				PlayerFootsteps footsteps = wader.Footsteps;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805B8AF0");
			}
			wader = null;
		}
	}

	private static void LetGoOf(Player player)
	{
		PlayerMovement movement = player.Movement;
		movement.StopWading();
		PlayerMovement movement2 = player.Movement;
		movement2.EnableJumping();
		PlayerFootsteps footsteps = player.Footsteps;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805B8AF0");
	}

	private unsafe void FollowTickets()
	{
		//IL_008b: Expected VT, but got Ref
		//IL_0392: Invalid comparison between F4 and I4
		//IL_0216: Expected VT, but got Ref
		//IL_022e: Invalid comparison between I4 and F4
		//IL_0240: Expected F4, but got I4
		//IL_01d4: Expected VT, but got Ref
		//IL_0342: Expected F4, but got I4
		Transform transform = wader.transform;
		Vector3 position = transform.position;
		TicketFlood ticketFlood = ((!flood) ? (flood = GetComponent<TicketFlood>()) : flood);
		float num = default;
		float levelAt = ticketFlood.GetLevelAt((Vector3)(&num));
		float num2;
		if (!(floorLevel < levelAt))
		{
			num2 = levelAt;
		}
		else
		{
			ThePressConfig thePressConfig = config;
			float deltaTime = Time.deltaTime;
			float num3 = deltaTime * thePressConfig.LiftSpeed__BackingField;
			float num4 = num3 + floorLevel;
			bool flag = !(levelAt > num4);
			num2 = levelAt;
			if (!flag)
			{
				num2 = num4;
			}
		}
		floorLevel = num2;
		float num5 = num2 - floorLevel;
		bool flag2 = !(num5 > 0f);
		num = position.x;
		object obj = default;
		if (!flag2)
		{
			PlayerMovement movement = wader.Movement;
			bool isGrounded = movement.IsGrounded;
			bool flag3 = !isGrounded;
			num = position.x;
			if (!flag3)
			{
				float num6 = (float)obj - floorLevel;
				bool flag4 = !(0.15f > num6);
				num = position.x;
				if (!flag4)
				{
					PlayerMovement movement2 = wader.Movement;
					movement2.Shove((Vector3)(&num));
					Transform transform2 = wader.transform;
					Vector3 position2 = transform2.position;
					float num7 = default;
					num = num7;
				}
			}
		}
		ticketFloor.position = (Vector3)(&num);
		float num8 = levelAt - (float)obj;
		bool flag5 = !(0f < num8);
		float num9 = 0f;
		if (!flag5)
		{
			num9 = num8;
		}
		Depth__BackingField = num9;
		PlayerMovement movement3 = wader.Movement;
		ThePressConfig thePressConfig2 = config;
		float wadingSpeedShare = thePressConfig2.WadingSpeedByDepth__BackingField.Evaluate(Depth__BackingField);
		movement3.SetWadingSpeedShare(wadingSpeedShare);
		ThePressConfig thePressConfig3 = config;
		if (!(Depth__BackingField > thePressConfig3.JumpDepth__BackingField))
		{
			PlayerMovement movement4 = wader.Movement;
			movement4.EnableJumping();
		}
		else
		{
			PlayerMovement movement5 = wader.Movement;
			movement5.DisableJumping();
		}
		PlayerFootsteps footsteps = wader.Footsteps;
		bool flag6 = Depth__BackingField > 0.02f;
		float num10 = 0f;
		if (!flag6)
		{
			num10 = 1f;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805B8AF0");
	}
}
