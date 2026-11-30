using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Endings.ThePress
{
	public class TicketWading : MonoBehaviour, IInjectable
	{
		private const float SilentStepsDepth = 0.02f;

		private const float StandingGap = 0.15f;

		[SerializeField]
		private Transform ticketFloor;

		private ThePressConfig config;

		private TicketFlood flood;

		private Player wader;

		private float floorLevel;

		public bool IsStarted { get; private set; }

		public float Depth { get; private set; }

		// [recovered]
		public bool IsOverEyes
		{
			get
			{
				if (!IsStarted || !wader)
				{
					return false;
				}
				return flood.GetLevelAt(wader.Look.EyePosition) >= wader.Look.EyePosition.y - config.EyeCoverGap;
			}
		}

		// [recovered]
		private TicketFlood Flood
		{
			get
			{
				if (flood)
				{
					return flood;
				}
				return flood = GetComponent<TicketFlood>();
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
			config = configsProvider.GetConfig<ThePressConfig>();
		}

		// [recovered]
		private void Awake()
		{
			if (!IsStarted)
			{
				ticketFloor.gameObject.SetActive(false);
			}
		}

		// [recovered]
		private void Update()
		{
			if (IsStarted)
			{
				FollowTickets();
			}
		}

		// [recovered]
		private void OnDisable()
		{
			StopWading();
		}

		// [recovered]
		public void StartWading(Player player)
		{
			wader = player;
			floorLevel = player.transform.position.y;
			Depth = 0f;
			player.Movement.StartWading();
			ticketFloor.gameObject.SetActive(true);
			IsStarted = true;
			FollowTickets();
		}

		// [recovered]
		public void StopWading()
		{
			if (!IsStarted)
			{
				return;
			}
			IsStarted = false;
			if (ticketFloor)
			{
				ticketFloor.gameObject.SetActive(false);
			}
			if (wader)
			{
				LetGoOf(wader);
			}
			wader = null;
		}

		// [recovered]
		private static void LetGoOf(Player player)
		{
			player.Movement.StopWading();
			player.Movement.EnableJumping();
			player.Footsteps.SetVolumeScale(1f);
		}

		// [recovered]
		private void FollowTickets()
		{
			Vector3 position = wader.transform.position;
			float level = Flood.GetLevelAt(position);
			float previousFloor = floorLevel;
			floorLevel = previousFloor < level ? Mathf.Min(level, previousFloor + Time.deltaTime * config.LiftSpeed) : level;
			float lift = floorLevel - previousFloor;
			if (lift > 0f && wader.Movement.IsGrounded && position.y - previousFloor < StandingGap)
			{
				wader.Movement.Shove(Vector3.up * lift);
				position = wader.transform.position;
			}
			ticketFloor.position = new Vector3(position.x, floorLevel, position.z);
			Depth = Mathf.Max(0f, level - position.y);
			wader.Movement.SetWadingSpeedShare(config.WadingSpeedByDepth.Evaluate(Depth));
			if (Depth > config.JumpDepth)
			{
				wader.Movement.DisableJumping();
			}
			else
			{
				wader.Movement.EnableJumping();
			}
			wader.Footsteps.SetVolumeScale(Depth > SilentStepsDepth ? 0f : 1f);
		}
	}
}
