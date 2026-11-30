using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.PaperDrape;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.Services.VibrationsService;
using GameScripts.StoryNotes;
using GameScripts.TicketPiles;
using GameScripts.TicketRooms;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.Upgrades;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerHands : MonoBehaviour, IInjectable
{
	private Transform head;

	private Transform inspectPoint;

	private TicketStack stack;

	private Transform handfulHold;

	private float waitingSpacing = 0.004f;

	private float waitingSettleDuration = 0.3f;

	private float fanSpacing = 0.22f;

	private float fanAngle = 6f;

	private float fanDepth = 0.03f;

	private float fanMaxWidth = 0.55f;

	private readonly RaycastHit[] nearAimHits;

	private readonly Collider[] collidersInSendReach;

	private readonly List<TicketScanner> stackSendTargets;

	private readonly List<PileTicket> cardsBeside;

	private readonly List<Ticket> takenTickets;

	private readonly List<Ticket> fannedTickets;

	private readonly List<Ticket> waitingTickets;

	private IInputService inputService;

	private IUIService uiService;

	private IAudioService audioService;

	private ICameraService cameraService;

	private IVibrationsService vibrationsService;

	private IUpgradesService upgradesService;

	private PlayerConfig config;

	private CameraDepthOfField depthOfField;

	private CameraForeground foreground;

	private Player player;

	private PlayerScratchTool scratchTool;

	private PlayerStreakBreaker streakBreaker;

	private CharacterController characterController;

	private Ticket heldTicket;

	private int heldTicketRevealFrame;

	private float nextFanRevealTime;

	private float stashByItselfTime;

	private bool isDroppingFromPocket;

	private float nextPocketDropTime;

	private TicketScanner aimedTicketScanner;

	private VaultKeypadKey aimedKeypadKey;

	private CodeStandSlot aimedStandSlot;

	private StoryNotePickup aimedNotePickup;

	private FoilPanel aimedFoilPanel;

	private HandsClickTarget aimedClickTarget;

	private FoilPanel scratchedFoilPanel;

	private PileTicket aimedPileTicket;

	private Ticket aimedTicket;

	private TicketTierId? forcedNextTier;

	private int drainTicketsPerFrame;

	private float drainReach;

	private bool IsHoldingNote__BackingField;

	private Action m_OnTookFromPile;

	private Action m_OnNotePutAway;

	private Action<int> m_OnSentTickets;

	private Action<Ticket> m_OnTicketRevealed;

	public bool IsHoldingTicket => heldTicket != null;

	public bool IsDrainingPiles
	{
		get
		{
			int num = drainTicketsPerFrame ^ drainTicketsPerFrame;
			int num2 = drainTicketsPerFrame & num;
			bool flag = num2 < 0;
			bool flag2 = drainTicketsPerFrame < 0;
			bool flag3 = drainTicketsPerFrame == 0;
			bool flag4 = flag2 == flag;
			bool flag5 = !flag3;
			return flag5 & flag4;
		}
	}

	public Collider Body => characterController;

	public int FreeCarryRoom
	{
		get
		{
			//IL_0093: Expected I4, but got Obj
			//IL_0073: Expected Obj, but got I4
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected I4, but got Unknown
			int carryCapacity = CarryCapacity;
			if ((object)stack != null)
			{
				int count = stack.Count;
				List<Ticket> list = waitingTickets;
				if (waitingTickets != null)
				{
					object obj = carryCapacity - list._size;
					return obj - count;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public bool IsHoldingNote
	{
		get
		{
			return IsHoldingNote__BackingField;
		}
		private set
		{
			IsHoldingNote__BackingField = value;
		}
	}

	public bool IsScratchingFoilPanel => scratchedFoilPanel;

	public Ticket HeldTicket => heldTicket;

	public IReadOnlyList<Ticket> StackedTickets
	{
		get
		{
			TicketStack ticketStack = stack;
			if ((object)stack != null)
			{
				return ticketStack.tickets;
			}
			return (IReadOnlyList<Ticket>)new NullReferenceException();
		}
	}

	public bool HasStackedCodeTicket
	{
		get
		{
			//IL_0041: Expected I4, but got Obj
			if ((object)stack != null)
			{
				return stack.HasCodeTicket;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool CanDropTicket
	{
		get
		{
			//IL_009a: Expected I4, but got Obj
			if (heldTicket != null)
			{
				return true;
			}
			if (IsHoldingNote__BackingField)
			{
				return false;
			}
			if ((object)stack != null)
			{
				return stack.HasPrizeTicket;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public HandsClick NextClick
	{
		get
		{
			if (IsHoldingNote__BackingField)
			{
				return HandsClick.PutAway;
			}
			if (heldTicket != null)
			{
				return HeldTicketClick;
			}
			return FreeHandsClick;
		}
	}

	public GameObject AimedTarget
	{
		get
		{
			bool flag = heldTicket != null;
			if (!flag && IsHoldingNote__BackingField == flag)
			{
				return FindAimedTargetObject();
			}
			return null;
		}
	}

	private unsafe Ray AimRay
	{
		get
		{
			//IL_013d: Expected VT, but got Obj
			//IL_006e: Expected VT, but got F4
			//IL_0069: Expected native int or pointer, but got VT
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Expected Obj, but got Unknown
			//IL_0098: Expected VT, but got F4
			//IL_0093: Expected native int or pointer, but got VT
			//IL_00ba: Invalid comparison between Obj and F4
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Expected Obj, but got Unknown
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Expected Obj, but got Unknown
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Expected VT, but got Unknown
			//IL_0145: Expected native int or pointer, but got VT
			//IL_00d7: Expected VT, but got I4
			//IL_00e0: Expected Obj, but got I4
			//IL_00e9: Expected Obj, but got I4
			if ((object)head != null)
			{
				Vector3 position = head.position;
				if ((object)head != null)
				{
					Vector3 forward = head.forward;
					Ray ray = default;
					((Ray*)(nint)ray)->m_Direction = (Vector3)forward.x;
					_ = forward.z;
					object obj = ray + 12;
					((Ray*)(nint)ray)->m_Origin = (Vector3)position.x;
					_ = position.z;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
					object obj2 = default;
					Vector3 direction;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1E-05f))
					{
						direction = (Vector3)0;
						object obj3 = 0;
						object obj4 = 0;
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Ray)+14]");
						object obj3 = 0 / obj2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnBuffer @ rcx (UnityEngine.Ray)+10]");
						object obj4 = 0 / obj2;
						direction = ray.m_Direction / obj2;
					}
					((Ray*)(nint)ray)->m_Direction = direction;
					return ray;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Ray)ex;
		}
	}

	private int CarryCapacity
	{
		get
		{
			//IL_004b: Expected I4, but got Obj
			PlayerConfig playerConfig = config;
			if ((object)config != null && upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
				int result = default;
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	private bool IsStackFull
	{
		get
		{
			//IL_00f8: Expected I4, but got Obj
			//IL_0073: Expected Obj, but got I4
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			int carryCapacity = CarryCapacity;
			if ((object)stack != null)
			{
				int count = stack.Count;
				List<Ticket> list = waitingTickets;
				if (waitingTickets != null)
				{
					object obj = carryCapacity - list._size;
					object obj2 = obj - count;
					object obj3 = obj2 ^ obj2;
					object obj4 = obj2 & obj3;
					bool flag = (nint)obj4 < 0;
					bool flag2 = (nint)obj2 < 0;
					bool flag3 = obj2 == null;
					bool flag4 = flag2 != flag;
					return flag4 | flag3;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private bool IsWholeStackBought
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj2 = default;
				object obj = obj2 ^ obj2;
				object obj3 = obj2 & obj;
				bool flag = (nint)obj3 < 0;
				bool flag2 = (nint)obj2 < 0;
				bool flag3 = obj2 == null;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private bool IsHandfulBought
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj2 = default;
				object obj = obj2 ^ obj2;
				object obj3 = obj2 & obj;
				bool flag = (nint)obj3 < 0;
				bool flag2 = (nint)obj2 < 0;
				bool flag3 = obj2 == null;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private bool IsFanBought
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj2 = default;
				object obj = obj2 ^ obj2;
				object obj3 = obj2 & obj;
				bool flag = (nint)obj3 < 0;
				bool flag2 = (nint)obj2 < 0;
				bool flag3 = obj2 == null;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private bool IsBladeBought
	{
		get
		{
			//IL_008f: Expected I4, but got Obj
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj2 = default;
				object obj = obj2 ^ obj2;
				object obj3 = obj2 & obj;
				bool flag = (nint)obj3 < 0;
				bool flag2 = (nint)obj2 < 0;
				bool flag3 = obj2 == null;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private int HandfulSize
	{
		get
		{
			//IL_003b: Expected I4, but got Obj
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
				int result = default;
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	private HandsClick HeldTicketClick
	{
		get
		{
			//IL_0080: Expected Obj, but got I4
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected I4, but got Unknown
			//IL_00ab: Expected I4, but got Obj
			int frameCount = Time.frameCount;
			if (heldTicketRevealFrame < frameCount)
			{
				bool flag = AreFannedTicketsRevealed();
				object obj = 0 - (flag ? 1 : 0);
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sbb eax,eax\"");
				return (HandsClick)(obj & 3);
			}
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj2 = default;
				bool flag2 = (nint)obj2 <= 0;
				HandsClick result = HandsClick.Scratch;
				if (!flag2)
				{
					result = HandsClick.ClearFoil;
				}
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (HandsClick)ex;
		}
	}

	private HandsClick FreeHandsClick
	{
		get
		{
			//IL_0547: Expected I4, but got Obj
			//IL_0178: Expected Obj, but got I4
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Expected Obj, but got Unknown
			HandsClick result;
			bool flag3;
			HandsClick handsClick;
			HandsClick handsClick2;
			if (aimedTicketScanner == null)
			{
				if (!(aimedKeypadKey == null))
				{
					return HandsClick.PressKey;
				}
				if (aimedStandSlot == null)
				{
					if (!(aimedNotePickup == null))
					{
						return HandsClick.ReadNote;
					}
					if (!(aimedFoilPanel == null))
					{
						return HandsClick.Scratch;
					}
					if (aimedClickTarget == null)
					{
						if (!(aimedPileTicket == null))
						{
							bool isStackFull = IsStackFull;
							bool flag = !isStackFull;
							result = HandsClick.PickUp;
							if (!flag)
							{
								bool flag2 = drainTicketsPerFrame > 0;
								HandsClick result2 = HandsClick.PickUp;
								if (!flag2)
								{
									result2 = HandsClick.RefusedHandsFull;
								}
								return result2;
							}
							goto IL_055a;
						}
						if (!(aimedTicket != null))
						{
							return HandsClick.None;
						}
						Ticket ticket = aimedTicket;
						int carryCapacity = CarryCapacity;
						if ((object)stack != null)
						{
							int count = stack.Count;
							List<Ticket> list = waitingTickets;
							if (waitingTickets != null)
							{
								object obj = carryCapacity - list._size;
								object obj2 = obj - count;
								if ((nint)obj2 <= 0)
								{
									return HandsClick.RefusedHandsFull;
								}
								if ((object)aimedTicket != null)
								{
									ScratchSurface scratchSurface = ticket.ScratchSurface__BackingField;
									if ((object)ticket.ScratchSurface__BackingField != null)
									{
										flag3 = !scratchSurface.IsRevealed__BackingField;
										handsClick = HandsClick.Stash;
										handsClick2 = HandsClick.PickUp;
										goto IL_054c;
									}
								}
							}
						}
					}
					else
					{
						HandsClickTarget handsClickTarget = aimedClickTarget;
						if ((object)aimedClickTarget != null)
						{
							return handsClickTarget.click;
						}
					}
				}
				else if ((object)aimedStandSlot != null)
				{
					CodeStand stand = aimedStandSlot.Stand;
					if ((object)stand != null)
					{
						if (stand.IsTicketLifted)
						{
							if (aimedStandSlot != stand.LiftedSlot__BackingField)
							{
								bool isTaken = aimedStandSlot.IsTaken;
								bool flag4 = !isTaken;
								bool flag5 = !flag4;
								return (HandsClick)((flag5 ? 1 : 0) + 11);
							}
							return HandsClick.PutBack;
						}
						if (aimedStandSlot.IsTaken)
						{
							return HandsClick.Lift;
						}
						if ((object)stack != null)
						{
							bool hasCodeTicket = stack.HasCodeTicket;
							bool flag6 = !hasCodeTicket;
							HandsClick result3 = HandsClick.RefusedNoCodeTicket;
							if (!flag6)
							{
								result3 = HandsClick.Place;
							}
							return result3;
						}
					}
				}
			}
			else if ((object)stack != null)
			{
				if (stack.IsEmpty)
				{
					return HandsClick.RefusedNoTickets;
				}
				if ((object)stack != null)
				{
					if (!stack.HasPrizeTicket)
					{
						return HandsClick.RefusedNotAPrize;
					}
					if (upgradesService != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
						object obj3 = default;
						bool flag7;
						if ((nint)obj3 <= 0)
						{
							if ((object)aimedTicketScanner == null)
							{
								goto IL_0539;
							}
							flag7 = aimedTicketScanner.HasRoom;
							handsClick = HandsClick.Send;
							handsClick2 = HandsClick.RefusedScannerFull;
						}
						else
						{
							flag7 = FindStackSendTargets(aimedTicketScanner);
							handsClick = HandsClick.SendStack;
							handsClick2 = HandsClick.RefusedScannerFull;
						}
						flag3 = !flag7;
						goto IL_054c;
					}
				}
			}
			goto IL_0539;
			IL_054c:
			if (!flag3)
			{
				handsClick2 = handsClick;
			}
			result = handsClick2;
			goto IL_055a;
			IL_0539:
			NullReferenceException ex = new NullReferenceException();
			return (HandsClick)ex;
			IL_055a:
			return result;
		}
	}

	public event Action OnTookFromPile
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnTookFromPile;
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
				bool flag3 = (object)obj == this.m_OnTookFromPile;
				Delegate obj4;
				if ((object)obj == this.m_OnTookFromPile)
				{
					this.m_OnTookFromPile = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnTookFromPile;
				}
				object obj5 = this + 376;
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
			Delegate obj = this.m_OnTookFromPile;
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
				bool flag3 = (object)obj == this.m_OnTookFromPile;
				Delegate obj4;
				if ((object)obj == this.m_OnTookFromPile)
				{
					this.m_OnTookFromPile = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnTookFromPile;
				}
				object obj5 = this + 376;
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

	public event Action OnNotePutAway
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnNotePutAway;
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
				bool flag3 = (object)obj == this.m_OnNotePutAway;
				Delegate obj4;
				if ((object)obj == this.m_OnNotePutAway)
				{
					this.m_OnNotePutAway = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnNotePutAway;
				}
				object obj5 = this + 384;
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
			Delegate obj = this.m_OnNotePutAway;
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
				bool flag3 = (object)obj == this.m_OnNotePutAway;
				Delegate obj4;
				if ((object)obj == this.m_OnNotePutAway)
				{
					this.m_OnNotePutAway = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnNotePutAway;
				}
				object obj5 = this + 384;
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

	public event Action<int> OnSentTickets
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSentTickets;
			Action<int> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<int> onSentTickets;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onSentTickets = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<int>);
					onSentTickets = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnSentTickets;
				Delegate obj3;
				if ((object)obj == this.m_OnSentTickets)
				{
					this.m_OnSentTickets = onSentTickets;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnSentTickets;
				}
				object obj4 = this + 392;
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
			Delegate obj = this.m_OnSentTickets;
			Action<int> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<int> onSentTickets;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onSentTickets = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<int>);
					onSentTickets = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnSentTickets;
				Delegate obj3;
				if ((object)obj == this.m_OnSentTickets)
				{
					this.m_OnSentTickets = onSentTickets;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnSentTickets;
				}
				object obj4 = this + 392;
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

	public event Action<Ticket> OnTicketRevealed
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnTicketRevealed;
			Action<Ticket> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<Ticket> onTicketRevealed;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onTicketRevealed = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<Ticket>);
					onTicketRevealed = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnTicketRevealed;
				Delegate obj3;
				if ((object)obj == this.m_OnTicketRevealed)
				{
					this.m_OnTicketRevealed = onTicketRevealed;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnTicketRevealed;
				}
				object obj4 = this + 400;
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
			Delegate obj = this.m_OnTicketRevealed;
			Action<Ticket> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<Ticket> onTicketRevealed;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onTicketRevealed = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<Ticket>);
					onTicketRevealed = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnTicketRevealed;
				Delegate obj3;
				if ((object)obj == this.m_OnTicketRevealed)
				{
					this.m_OnTicketRevealed = onTicketRevealed;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnTicketRevealed;
				}
				object obj4 = this + 400;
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

	private void Construct(IInputService inputService, IUIService uiService, IAudioService audioService, IVibrationsService vibrationsService, IUpgradesService upgradesService, IConfigsProvider configsProvider, ICameraService cameraService)
	{
		this.inputService = inputService;
		this.uiService = uiService;
		this.audioService = audioService;
		ICameraService cameraService2 = default;
		this.cameraService = cameraService2;
		IVibrationsService vibrationsService2 = default;
		this.vibrationsService = vibrationsService2;
		IUpgradesService upgradesService2 = default;
		this.upgradesService = upgradesService2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		PlayerConfig playerConfig = default;
		config = playerConfig;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		CameraAgent cameraAgent = default;
		CameraDepthOfField cameraDepthOfField = cameraAgent.DepthOfField;
		depthOfField = cameraDepthOfField;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		CameraAgent cameraAgent2 = default;
		CameraForeground cameraForeground = cameraAgent2.Foreground;
		foreground = cameraForeground;
		Action<UpgradeRank> action = RefreshStackCounterForCapacity;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void Awake()
	{
		Player component = GetComponent<Player>();
		player = component;
		CharacterController component2 = GetComponent<CharacterController>();
		characterController = component2;
		PlayerScratchTool component3 = GetComponent<PlayerScratchTool>();
		scratchTool = component3;
		PlayerStreakBreaker component4 = GetComponent<PlayerStreakBreaker>();
		streakBreaker = component4;
	}

	private void Start()
	{
		RefreshStackCounter();
	}

	private void Update()
	{
		if (IsHoldingNote__BackingField)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj == null)
			{
				return;
			}
			IsHoldingNote__BackingField = false;
			PlayerMovement movement = player.Movement;
			movement.IsMoveInputEnabled__BackingField = true;
			PlayerLook look = player.Look;
			look.IsLookInputEnabled__BackingField = true;
			depthOfField.Hide(this);
			Action onNotePutAway = this.m_OnNotePutAway;
			if (this.m_OnNotePutAway == null)
			{
				return;
			}
			IntPtr invoke_impl = ((Delegate)onNotePutAway).invoke_impl;
			IntPtr method = ((Delegate)onNotePutAway).method;
			IntPtr method_code = ((Delegate)onNotePutAway).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v221 @ rax_v8 (System.IntPtr) (should have been resolved before IL gen)");
		}
		if (!(heldTicket != null))
		{
			FollowFreeHandsInput();
		}
		else
		{
			FollowHeldTicketInput();
		}
	}

	private void OnDisable()
	{
		if ((bool)depthOfField)
		{
			depthOfField.HideNow(this);
		}
		if ((bool)foreground)
		{
			foreground.HideAll(this);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		UnityEngine.Object obj = default;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805B5360");
		}
	}

	private void OnDestroy()
	{
		if (upgradesService != null)
		{
			Action<UpgradeRank> action = RefreshStackCounterForCapacity;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void FollowHeldTicketInput()
	{
		//IL_004c: Expected Obj, but got I4
		//IL_0055: Expected Obj, but got I4
		//IL_00a0: Expected Obj, but got I
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Expected Obj, but got Unknown
		//IL_00ed: Expected Obj, but got I
		Ticket ticket = heldTicket;
		ScratchSurface scratchSurface = ticket.ScratchSurface__BackingField;
		if (scratchSurface.IsRevealed__BackingField)
		{
			List<Ticket> list = fannedTickets;
			object obj = 0;
			object obj2 = 0;
			while ((nint)obj2 < list._size)
			{
				float time = Time.time;
				if (time < nextFanRevealTime)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v22+30]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v23+A8]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rax_v26+30]");
					((ScratchSurface)0).Reveal();
					Action<Ticket> onTicketRevealed = this.m_OnTicketRevealed;
					if (this.m_OnTicketRevealed != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v62 @ rsi_v6 (System.Action`1<GameScripts.Tickets.Ticket>)+18] (should have been resolved before IL gen)");
					}
					PlayerConfig playerConfig = config;
					time = playerConfig.FanRevealInterval__BackingField + nextFanRevealTime;
					nextFanRevealTime = time;
				}
				list = fannedTickets;
				obj++;
				obj2 = obj;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj4 = default;
		if (obj4 == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj5 = default;
			if (obj5 != null)
			{
				HandsClick heldTicketClick = HeldTicketClick;
				if (heldTicketClick == HandsClick.Stash)
				{
					goto IL_0292;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			object obj6 = default;
			if ((nint)obj6 > 0)
			{
				int frameCount = Time.frameCount;
				if (heldTicketRevealFrame < frameCount && AreFannedTicketsRevealed())
				{
					float time2 = Time.time;
					if (!(time2 < stashByItselfTime))
					{
						goto IL_0292;
					}
					return;
				}
				return;
			}
			return;
		}
		DropHeldTickets();
		return;
		IL_0292:
		StashHeldTickets();
	}

	private bool IsHeldTicketRevealedBeforeThisFrame()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected I4, but got Unknown
		int frameCount = Time.frameCount;
		object obj = heldTicketRevealFrame - frameCount;
		int num = heldTicketRevealFrame ^ frameCount;
		int num2 = heldTicketRevealFrame ^ obj;
		int num3 = num & num2;
		bool flag = num3 < 0;
		bool flag2 = (nint)obj < 0;
		return flag2 != flag;
	}

	private void FollowHeldNoteInput()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj != null)
		{
			IsHoldingNote__BackingField = false;
			PlayerMovement movement = player.Movement;
			movement.IsMoveInputEnabled__BackingField = true;
			PlayerLook look = player.Look;
			look.IsLookInputEnabled__BackingField = true;
			depthOfField.Hide(this);
			Action onNotePutAway = this.m_OnNotePutAway;
			if (this.m_OnNotePutAway != null)
			{
				IntPtr invoke_impl = ((Delegate)onNotePutAway).invoke_impl;
				IntPtr method = ((Delegate)onNotePutAway).method;
				IntPtr method_code = ((Delegate)onNotePutAway).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v155 @ rax_v9 (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	public void HoldNoteUp()
	{
		ForgetAimedTarget();
		if ((object)scratchedFoilPanel != null)
		{
			scratchedFoilPanel = null;
			scratchTool.StopScratching();
		}
		isDroppingFromPocket = false;
		IsHoldingNote__BackingField = true;
		PlayerMovement movement = player.Movement;
		movement.IsMoveInputEnabled__BackingField = false;
		PlayerLook look = player.Look;
		look.IsLookInputEnabled__BackingField = false;
		depthOfField.Show(this);
	}

	private void PutNoteAway()
	{
		IsHoldingNote__BackingField = false;
		PlayerMovement movement = player.Movement;
		movement.IsMoveInputEnabled__BackingField = true;
		PlayerLook look = player.Look;
		look.IsLookInputEnabled__BackingField = true;
		depthOfField.Hide(this);
		Action onNotePutAway = this.m_OnNotePutAway;
		if (this.m_OnNotePutAway != null)
		{
			IntPtr invoke_impl = ((Delegate)onNotePutAway).invoke_impl;
			IntPtr method = ((Delegate)onNotePutAway).method;
			IntPtr method_code = ((Delegate)onNotePutAway).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v86 @ rax_v6 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private void FollowFreeHandsInput()
	{
		FindAimedTarget();
		if ((object)scratchedFoilPanel != aimedFoilPanel && (object)scratchedFoilPanel != null)
		{
			scratchedFoilPanel = null;
			scratchTool.StopScratching();
		}
		if (aimedFoilPanel != null && (object)scratchedFoilPanel == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null)
			{
				scratchedFoilPanel = aimedFoilPanel;
				FoilPanel foilPanel = aimedFoilPanel;
				PlayerScratchTool playerScratchTool = scratchTool;
				playerScratchTool.aim = head;
				playerScratchTool.aimBrushRadius = foilPanel.BrushRadius__BackingField;
				playerScratchTool.RaiseToolOver(foilPanel.surface);
			}
		}
		FollowPocketDropInput();
		if (drainTicketsPerFrame > 0 && aimedPileTicket != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj2 = default;
			if (obj2 != null)
			{
				TicketPile pile = aimedPileTicket.Pile;
				TicketRoom room = pile.Room;
				room.PayTicketsAround(aimedPileTicket, drainTicketsPerFrame, drainReach);
				ForgetAimedTarget();
			}
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj3 = default;
			if (obj3 != null)
			{
				ClickAimedTarget();
			}
		}
	}

	private void FollowPocketDropInput()
	{
		//IL_0126: Expected I, but got Obj
		//IL_015e: Expected Obj, but got I
		//IL_0167: Expected Obj, but got I4
		//IL_022f: Expected Obj, but got I
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected Obj, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Expected Obj, but got Unknown
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			bool flag = default;
			if (!flag)
			{
				isDroppingFromPocket = flag;
			}
		}
		else
		{
			isDroppingFromPocket = true;
			float time = Time.time;
			nextPocketDropTime = time;
		}
		if (!isDroppingFromPocket)
		{
			return;
		}
		float time2 = Time.time;
		if (nextPocketDropTime > time2 || !stack.HasPrizeTicket)
		{
			return;
		}
		Ticket ticket = stack.TakeTopPrizeTicket();
		ticket.Drop(characterController);
		IAudioService audioService = this.audioService;
		Transform transform = ticket.transform;
		Vector3 position = transform.position;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v354 @ r10_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_019e;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v354 @ r10_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v370 @ r8_v12+v373 @ rax_v23*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj3++;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v354 @ r10_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj5 < 0)
			{
				continue;
			}
			goto IL_019e;
		}
		object obj6 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v370 @ r8_v12+8+v429 @ rcx_v23*8]");
		object obj7 = (nint)0 + (nint)7;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num;
		goto IL_01ad;
		IL_01ad:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v426 @ rax_v13] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		RefreshStackCounter();
		float time3 = Time.time;
		PlayerConfig playerConfig = config;
		float num2 = time3 + playerConfig.PocketDropInterval__BackingField;
		nextPocketDropTime = num2;
		return;
		IL_019e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01ad;
	}

	private void StartDroppingFromPocket()
	{
		isDroppingFromPocket = true;
		float time = Time.time;
		nextPocketDropTime = time;
	}

	private void StopDroppingFromPocket()
	{
		isDroppingFromPocket = false;
	}

	private void DrainAimedPileWhileHeld()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj != null)
		{
			TicketPile pile = aimedPileTicket.Pile;
			TicketRoom room = pile.Room;
			room.PayTicketsAround(aimedPileTicket, drainTicketsPerFrame, drainReach);
			ForgetAimedTarget();
		}
	}

	private void FollowAimedFoilPanel()
	{
		if ((object)scratchedFoilPanel != aimedFoilPanel && (object)scratchedFoilPanel != null)
		{
			scratchedFoilPanel = null;
			scratchTool.StopScratching();
		}
		if (aimedFoilPanel != null && (object)scratchedFoilPanel == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null)
			{
				scratchedFoilPanel = aimedFoilPanel;
				FoilPanel foilPanel = aimedFoilPanel;
				PlayerScratchTool playerScratchTool = scratchTool;
				playerScratchTool.aim = head;
				playerScratchTool.aimBrushRadius = foilPanel.BrushRadius__BackingField;
				playerScratchTool.RaiseToolOver(foilPanel.surface);
			}
		}
	}

	private void PutToolAwayFromFoilPanel()
	{
		if ((object)scratchedFoilPanel != null)
		{
			scratchedFoilPanel = null;
			scratchTool.StopScratching();
		}
	}

	private unsafe void FindAimedTarget()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Ref, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected VT, but got Unknown
		//IL_00c7: Expected I4, but got VT
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected VT, but got Unknown
		//IL_00fb: Expected Ref, but got VT
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected Ref, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Ref, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected VT, but got Unknown
		//IL_018e: Expected I4, but got VT
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected VT, but got Unknown
		//IL_01c2: Expected Ref, but got VT
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected Ref, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected Ref, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected VT, but got Unknown
		//IL_027d: Expected I4, but got VT
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected VT, but got Unknown
		//IL_02b1: Expected Ref, but got VT
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Expected Ref, but got Unknown
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected Ref, but got Unknown
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Expected VT, but got Unknown
		//IL_0344: Expected I4, but got VT
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Expected VT, but got Unknown
		//IL_0378: Expected Ref, but got VT
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Expected Ref, but got Unknown
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Expected Ref, but got Unknown
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Expected VT, but got Unknown
		//IL_043e: Expected I4, but got VT
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Expected VT, but got Unknown
		//IL_0472: Expected Ref, but got VT
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Expected Ref, but got Unknown
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Expected Ref, but got Unknown
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Expected VT, but got Unknown
		//IL_0534: Expected I4, but got VT
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Expected VT, but got Unknown
		//IL_0568: Expected Ref, but got VT
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Expected Ref, but got Unknown
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Expected Ref, but got Unknown
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Expected VT, but got Unknown
		//IL_0641: Expected I4, but got VT
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Expected VT, but got Unknown
		//IL_0675: Expected Ref, but got VT
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Expected Ref, but got Unknown
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Expected Ref, but got Unknown
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Expected VT, but got Unknown
		//IL_0708: Expected I4, but got VT
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Expected Ref, but got Unknown
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Expected VT, but got Unknown
		//IL_073c: Expected Ref, but got VT
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0750: Expected Ref, but got Unknown
		object obj2 = default;
		object obj = obj2 - 95;
		aimedKeypadKey = null;
		aimedStandSlot = null;
		aimedNotePickup = null;
		aimedFoilPanel = null;
		aimedClickTarget = null;
		aimedPileTicket = null;
		aimedTicket = null;
		aimedTicketScanner = null;
		_ = 0;
		_ = 0;
		_ = 0;
		Ray aimRay = AimRay;
		PlayerConfig playerConfig = config;
		ref RaycastHit hitInfo = ref *(RaycastHit*)(obj - 9);
		_ = aimRay.m_Origin;
		Ray ray = (Ray)(obj - 41);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rax_v11 (UnityEngine.Ray)+10]");
		_ = 0;
		QueryTriggerInteraction queryTriggerInteraction = default;
		if (Physics.Raycast(ray, out hitInfo, playerConfig.SendReach__BackingField, (int)playerConfig.ReachMask__BackingField, queryTriggerInteraction))
		{
			RaycastHit raycastHit = (RaycastHit)(obj - 9);
			Collider collider = ((RaycastHit*)raycastHit)->collider;
			if (collider.TryGetComponent<TicketScanner>(out *(TicketScanner*)(this + 280)))
			{
				return;
			}
		}
		aimedKeypadKey = null;
		_ = 0;
		_ = 0;
		_ = 0;
		Ray aimRay2 = AimRay;
		PlayerConfig playerConfig2 = config;
		ref RaycastHit hitInfo2 = ref *(RaycastHit*)(obj - 9);
		_ = aimRay2.m_Origin;
		Ray ray2 = (Ray)(obj - 41);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v331 @ rax_v35 (UnityEngine.Ray)+10]");
		_ = 0;
		if (Physics.Raycast(ray2, out hitInfo2, playerConfig2.Reach__BackingField, (int)playerConfig2.ReachMask__BackingField, queryTriggerInteraction))
		{
			RaycastHit raycastHit2 = (RaycastHit)(obj - 9);
			Collider collider2 = ((RaycastHit*)raycastHit2)->collider;
			if (collider2.TryGetComponent<VaultKeypadKey>(out *(VaultKeypadKey*)(this + 288)) && aimedKeypadKey.IsPressable)
			{
				return;
			}
		}
		aimedStandSlot = null;
		_ = 0;
		_ = 0;
		_ = 0;
		Ray aimRay3 = AimRay;
		PlayerConfig playerConfig3 = config;
		ref RaycastHit hitInfo3 = ref *(RaycastHit*)(obj - 9);
		_ = aimRay3.m_Origin;
		Ray ray3 = (Ray)(obj - 41);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v910 @ rax_v42 (UnityEngine.Ray)+10]");
		_ = 0;
		if (Physics.Raycast(ray3, out hitInfo3, playerConfig3.Reach__BackingField, (int)playerConfig3.ReachMask__BackingField, queryTriggerInteraction))
		{
			RaycastHit raycastHit3 = (RaycastHit)(obj - 9);
			Collider collider3 = ((RaycastHit*)raycastHit3)->collider;
			if (collider3.TryGetComponent<CodeStandSlot>(out *(CodeStandSlot*)(this + 296)))
			{
				return;
			}
		}
		aimedNotePickup = null;
		_ = 0;
		_ = 0;
		_ = 0;
		Ray aimRay4 = AimRay;
		PlayerConfig playerConfig4 = config;
		ref RaycastHit hitInfo4 = ref *(RaycastHit*)(obj - 9);
		_ = aimRay4.m_Origin;
		Ray ray4 = (Ray)(obj - 41);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v996 @ rax_v49 (UnityEngine.Ray)+10]");
		_ = 0;
		if (Physics.Raycast(ray4, out hitInfo4, playerConfig4.Reach__BackingField, (int)playerConfig4.ReachMask__BackingField, queryTriggerInteraction))
		{
			RaycastHit raycastHit4 = (RaycastHit)(obj - 9);
			Collider collider4 = ((RaycastHit*)raycastHit4)->collider;
			if (collider4.TryGetComponent<StoryNotePickup>(out *(StoryNotePickup*)(this + 304)) && !aimedNotePickup.IsTaken)
			{
				return;
			}
		}
		_ = 0;
		_ = 0;
		_ = 0;
		Ray aimRay5 = AimRay;
		PlayerConfig playerConfig5 = config;
		ref RaycastHit hitInfo5 = ref *(RaycastHit*)(obj - 9);
		_ = aimRay5.m_Origin;
		Ray ray5 = (Ray)(obj - 41);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1064 @ rax_v55 (UnityEngine.Ray)+10]");
		_ = 0;
		if (Physics.Raycast(ray5, out hitInfo5, playerConfig5.Reach__BackingField, (int)playerConfig5.ReachMask__BackingField, queryTriggerInteraction))
		{
			RaycastHit raycastHit5 = (RaycastHit)(obj - 9);
			Collider collider5 = ((RaycastHit*)raycastHit5)->collider;
			if (collider5.TryGetComponent<FoilPanel>(out *(FoilPanel*)(this + 312)) && aimedFoilPanel.IsScratchable)
			{
				return;
			}
		}
		aimedFoilPanel = null;
		_ = 0;
		_ = 0;
		_ = 0;
		Ray aimRay6 = AimRay;
		PlayerConfig playerConfig6 = config;
		ref RaycastHit hitInfo6 = ref *(RaycastHit*)(obj - 9);
		_ = aimRay6.m_Origin;
		Ray ray6 = (Ray)(obj - 41);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1136 @ rax_v62 (UnityEngine.Ray)+10]");
		_ = 0;
		if (Physics.Raycast(ray6, out hitInfo6, playerConfig6.Reach__BackingField, (int)playerConfig6.ReachMask__BackingField, queryTriggerInteraction))
		{
			RaycastHit raycastHit6 = (RaycastHit)(obj - 9);
			Collider collider6 = ((RaycastHit*)raycastHit6)->collider;
			if (collider6.TryGetComponent<HandsClickTarget>(out *(HandsClickTarget*)(this + 320)))
			{
				HandsClickTarget handsClickTarget = aimedClickTarget;
				if (handsClickTarget.IsClickable__BackingField)
				{
					return;
				}
			}
		}
		aimedClickTarget = null;
		aimedPileTicket = null;
		_ = 0;
		_ = 0;
		_ = 0;
		Ray aimRay7 = AimRay;
		PlayerConfig playerConfig7 = config;
		ref RaycastHit hitInfo7 = ref *(RaycastHit*)(obj - 9);
		_ = aimRay7.m_Origin;
		Ray ray7 = (Ray)(obj - 41);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1210 @ rax_v70 (UnityEngine.Ray)+10]");
		_ = 0;
		if (Physics.Raycast(ray7, out hitInfo7, playerConfig7.Reach__BackingField, (int)playerConfig7.ReachMask__BackingField, queryTriggerInteraction))
		{
			RaycastHit raycastHit7 = (RaycastHit)(obj - 9);
			Collider collider7 = ((RaycastHit*)raycastHit7)->collider;
			if (collider7.TryGetComponent<PileTicket>(out *(PileTicket*)(this + 336)))
			{
				return;
			}
		}
		aimedTicket = null;
		_ = 0;
		_ = 0;
		_ = 0;
		Ray aimRay8 = AimRay;
		PlayerConfig playerConfig8 = config;
		ref RaycastHit hitInfo8 = ref *(RaycastHit*)(obj - 9);
		_ = aimRay8.m_Origin;
		Ray ray8 = (Ray)(obj - 41);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1270 @ rax_v77 (UnityEngine.Ray)+10]");
		_ = 0;
		if (Physics.Raycast(ray8, out hitInfo8, playerConfig8.Reach__BackingField, (int)playerConfig8.ReachMask__BackingField, queryTriggerInteraction))
		{
			RaycastHit raycastHit8 = (RaycastHit)(obj - 9);
			Collider collider8 = ((RaycastHit*)raycastHit8)->collider;
			if (collider8.TryGetComponent<Ticket>(out *(Ticket*)(this + 344)))
			{
				return;
			}
		}
		bool flag = TryFindTicketNearAim(out *(Ticket*)(this + 344));
	}

	private GameObject FindAimedTargetObject()
	{
		Component component;
		if (aimedTicketScanner == null)
		{
			if (aimedKeypadKey == null)
			{
				if (!(aimedStandSlot == null))
				{
					if ((object)aimedStandSlot != null)
					{
						return aimedStandSlot.OutlineTarget;
					}
					goto IL_0183;
				}
				if (aimedNotePickup == null)
				{
					if (aimedClickTarget == null)
					{
						if (aimedPileTicket == null)
						{
							if (!(aimedTicket != null))
							{
								return null;
							}
							component = aimedTicket;
						}
						else
						{
							component = aimedPileTicket;
						}
					}
					else
					{
						component = aimedClickTarget;
					}
				}
				else
				{
					component = aimedNotePickup;
				}
			}
			else
			{
				component = aimedKeypadKey;
			}
		}
		else
		{
			component = aimedTicketScanner;
		}
		if ((object)component != null)
		{
			return component.gameObject;
		}
		goto IL_0183;
		IL_0183:
		return (GameObject)(object)new NullReferenceException();
	}

	private void ForgetAimedTarget()
	{
		aimedTicketScanner = null;
		aimedKeypadKey = null;
		aimedStandSlot = null;
		aimedNotePickup = null;
		aimedFoilPanel = null;
		aimedClickTarget = null;
		aimedPileTicket = null;
		aimedTicket = null;
	}

	private void ClickAimedTarget()
	{
		bool flag = aimedClickTarget != null;
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 51 Invalid \"Jump target not found in method: 0x1806DC82A\"");
		HandsClick freeHandsClick = FreeHandsClick;
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 69 Invalid \"Jump target not found in method: 0x1806DC5C7\"");
	}

	private unsafe bool TryFindAimedTicketScanner(out TicketScanner ticketScanner)
	{
		//IL_00a1: Expected I4, but got Obj
		//IL_003c: Expected I4, but got VT
		//IL_003c: Expected VT, but got Ref
		ref TicketScanner reference = ref *(TicketScanner*)null;
		Ray aimRay = AimRay;
		PlayerConfig playerConfig = config;
		if ((object)config != null)
		{
			Vector3 vector = default;
			QueryTriggerInteraction queryTriggerInteraction = default;
			bool flag = Physics.Raycast((Ray)(&vector), out var hitInfo, playerConfig.SendReach__BackingField, (int)playerConfig.ReachMask__BackingField, queryTriggerInteraction);
			if (flag)
			{
				Collider collider = hitInfo.collider;
				if ((object)collider == null)
				{
					goto IL_0093;
				}
				flag = collider.TryGetComponent<TicketScanner>(out ticketScanner);
			}
			return flag;
		}
		goto IL_0093;
		IL_0093:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe bool TryFindAimedKeypadKey(out VaultKeypadKey key)
	{
		//IL_00ff: Expected I4, but got Obj
		//IL_003c: Expected I4, but got VT
		//IL_003c: Expected VT, but got Ref
		ref VaultKeypadKey reference = ref *(VaultKeypadKey*)null;
		Ray aimRay = AimRay;
		PlayerConfig playerConfig = config;
		if ((object)config != null)
		{
			Vector3 vector = default;
			QueryTriggerInteraction queryTriggerInteraction = default;
			if (!Physics.Raycast((Ray)(&vector), out var hitInfo, playerConfig.Reach__BackingField, (int)playerConfig.ReachMask__BackingField, queryTriggerInteraction))
			{
				goto IL_00e3;
			}
			Collider collider = hitInfo.collider;
			if ((object)collider != null)
			{
				if (!collider.TryGetComponent<VaultKeypadKey>(out key))
				{
					goto IL_00e3;
				}
				if ((object)key != null)
				{
					return key.IsPressable;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_00e3:
		return false;
	}

	private unsafe bool TryFindAimedStandSlot(out CodeStandSlot slot)
	{
		//IL_00a1: Expected I4, but got Obj
		//IL_003c: Expected I4, but got VT
		//IL_003c: Expected VT, but got Ref
		ref CodeStandSlot reference = ref *(CodeStandSlot*)null;
		Ray aimRay = AimRay;
		PlayerConfig playerConfig = config;
		if ((object)config != null)
		{
			Vector3 vector = default;
			QueryTriggerInteraction queryTriggerInteraction = default;
			bool flag = Physics.Raycast((Ray)(&vector), out var hitInfo, playerConfig.Reach__BackingField, (int)playerConfig.ReachMask__BackingField, queryTriggerInteraction);
			if (flag)
			{
				Collider collider = hitInfo.collider;
				if ((object)collider == null)
				{
					goto IL_0093;
				}
				flag = collider.TryGetComponent<CodeStandSlot>(out slot);
			}
			return flag;
		}
		goto IL_0093;
		IL_0093:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe bool TryFindAimedNotePickup(out StoryNotePickup pickup)
	{
		//IL_0108: Expected I4, but got Obj
		//IL_003c: Expected I4, but got VT
		//IL_003c: Expected VT, but got Ref
		ref StoryNotePickup reference = ref *(StoryNotePickup*)null;
		Ray aimRay = AimRay;
		PlayerConfig playerConfig = config;
		if ((object)config != null)
		{
			Vector3 vector = default;
			QueryTriggerInteraction queryTriggerInteraction = default;
			if (!Physics.Raycast((Ray)(&vector), out var hitInfo, playerConfig.Reach__BackingField, (int)playerConfig.ReachMask__BackingField, queryTriggerInteraction))
			{
				goto IL_00ec;
			}
			Collider collider = hitInfo.collider;
			if ((object)collider != null)
			{
				if (!collider.TryGetComponent<StoryNotePickup>(out pickup))
				{
					goto IL_00ec;
				}
				if ((object)pickup != null)
				{
					bool isTaken = pickup.IsTaken;
					return (byte)((isTaken ? 1u : 0u) ^ 1u) != 0;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_00ec:
		return false;
	}

	private unsafe bool TryFindAimedFoilPanel(out FoilPanel panel)
	{
		//IL_0125: Expected I4, but got Obj
		//IL_003c: Expected I4, but got VT
		//IL_003c: Expected VT, but got Ref
		Ray aimRay = AimRay;
		PlayerConfig playerConfig = config;
		if ((object)config != null)
		{
			Vector3 vector = default;
			QueryTriggerInteraction queryTriggerInteraction = default;
			if (Physics.Raycast((Ray)(&vector), out var hitInfo, playerConfig.Reach__BackingField, (int)playerConfig.ReachMask__BackingField, queryTriggerInteraction))
			{
				Collider collider = hitInfo.collider;
				if ((object)collider == null)
				{
					goto IL_0117;
				}
				if (collider.TryGetComponent<FoilPanel>(out panel))
				{
					if ((object)panel == null)
					{
						goto IL_0117;
					}
					if (panel.IsScratchable)
					{
						return true;
					}
				}
			}
			ref FoilPanel reference = ref *(FoilPanel*)null;
			return false;
		}
		goto IL_0117;
		IL_0117:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe bool TryFindAimedClickTarget(out HandsClickTarget target)
	{
		//IL_0129: Expected I4, but got Obj
		//IL_003c: Expected I4, but got VT
		//IL_003c: Expected VT, but got Ref
		Ray aimRay = AimRay;
		PlayerConfig playerConfig = config;
		if ((object)config != null)
		{
			Vector3 vector = default;
			QueryTriggerInteraction queryTriggerInteraction = default;
			if (Physics.Raycast((Ray)(&vector), out var hitInfo, playerConfig.Reach__BackingField, (int)playerConfig.ReachMask__BackingField, queryTriggerInteraction))
			{
				Collider collider = hitInfo.collider;
				if ((object)collider == null)
				{
					goto IL_011b;
				}
				if (collider.TryGetComponent<HandsClickTarget>(out target))
				{
					HandsClickTarget handsClickTarget = target;
					if ((object)target == null)
					{
						goto IL_011b;
					}
					if (handsClickTarget.IsClickable__BackingField)
					{
						return true;
					}
				}
			}
			ref HandsClickTarget reference = ref *(HandsClickTarget*)null;
			return false;
		}
		goto IL_011b;
		IL_011b:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe bool TryFindAimedPileTicket(out PileTicket card)
	{
		//IL_00a1: Expected I4, but got Obj
		//IL_003c: Expected I4, but got VT
		//IL_003c: Expected VT, but got Ref
		ref PileTicket reference = ref *(PileTicket*)null;
		Ray aimRay = AimRay;
		PlayerConfig playerConfig = config;
		if ((object)config != null)
		{
			Vector3 vector = default;
			QueryTriggerInteraction queryTriggerInteraction = default;
			bool flag = Physics.Raycast((Ray)(&vector), out var hitInfo, playerConfig.Reach__BackingField, (int)playerConfig.ReachMask__BackingField, queryTriggerInteraction);
			if (flag)
			{
				Collider collider = hitInfo.collider;
				if ((object)collider == null)
				{
					goto IL_0093;
				}
				flag = collider.TryGetComponent<PileTicket>(out card);
			}
			return flag;
		}
		goto IL_0093;
		IL_0093:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe bool TryFindTicketInReach(out Ticket ticket)
	{
		//IL_00dc: Expected I4, but got Obj
		//IL_003c: Expected I4, but got VT
		//IL_003c: Expected VT, but got Ref
		ref Ticket reference = ref *(Ticket*)null;
		Ray aimRay = AimRay;
		PlayerConfig playerConfig = config;
		if ((object)config != null)
		{
			Vector3 vector = default;
			QueryTriggerInteraction queryTriggerInteraction = default;
			if (Physics.Raycast((Ray)(&vector), out var hitInfo, playerConfig.Reach__BackingField, (int)playerConfig.ReachMask__BackingField, queryTriggerInteraction))
			{
				Collider collider = hitInfo.collider;
				if ((object)collider == null)
				{
					goto IL_00ce;
				}
				if (collider.TryGetComponent<Ticket>(out ticket))
				{
					return true;
				}
			}
			return TryFindTicketNearAim(out ticket);
		}
		goto IL_00ce;
		IL_00ce:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe bool TryFindAimedTicket(out Ticket ticket)
	{
		//IL_00a1: Expected I4, but got Obj
		//IL_003c: Expected I4, but got VT
		//IL_003c: Expected VT, but got Ref
		ref Ticket reference = ref *(Ticket*)null;
		Ray aimRay = AimRay;
		PlayerConfig playerConfig = config;
		if ((object)config != null)
		{
			Vector3 vector = default;
			QueryTriggerInteraction queryTriggerInteraction = default;
			bool flag = Physics.Raycast((Ray)(&vector), out var hitInfo, playerConfig.Reach__BackingField, (int)playerConfig.ReachMask__BackingField, queryTriggerInteraction);
			if (flag)
			{
				Collider collider = hitInfo.collider;
				if ((object)collider == null)
				{
					goto IL_0093;
				}
				flag = collider.TryGetComponent<Ticket>(out ticket);
			}
			return flag;
		}
		goto IL_0093;
		IL_0093:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe bool TryFindTicketNearAim(out Ticket ticket)
	{
		//IL_0380: Expected I4, but got Obj
		//IL_003d: Expected VT, but got Ref
		//IL_006a: Expected Obj, but got I4
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		//IL_00e5: Expected VT, but got Obj
		//IL_00ee: Expected Ref, but got VT
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Expected Obj, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected Obj, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		//IL_019e: Expected VT, but got Obj
		//IL_01a7: Expected Ref, but got VT
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected Obj, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected Obj, but got Unknown
		//IL_023c: Expected VT, but got Obj
		//IL_0245: Expected Ref, but got VT
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Expected Obj, but got Unknown
		//IL_02a7: Invalid comparison between VT and F4
		//IL_02e6: Expected F4, but got VT
		ref Ticket reference = ref *(Ticket*)null;
		Ray aimRay = AimRay;
		PlayerConfig playerConfig = config;
		if ((object)config != null)
		{
			Vector3 vector = default;
			int layerMask = default;
			QueryTriggerInteraction queryTriggerInteraction = default;
			int num = Physics.SphereCastNonAlloc((Ray)(&vector), playerConfig.AimTolerance__BackingField, nearAimHits, playerConfig.Reach__BackingField, layerMask, queryTriggerInteraction);
			if (num <= 0)
			{
				goto IL_0322;
			}
			object obj = 0;
			vector = aimRay.m_Origin;
			float num2 = 3.4028235E+38f;
			Vector3 origin = aimRay.m_Origin;
			float num3 = playerConfig.AimTolerance__BackingField;
			Vector3 vector2 = default;
			object obj14 = default;
			object obj16 = default;
			Vector3 vector3 = default;
			while (nearAimHits != null)
			{
				object obj2 = nearAimHits + 32;
				object obj3 = obj * 2;
				object obj4 = obj + obj3;
				object obj5 = obj4 << 4;
				RaycastHit raycastHit = (RaycastHit)(obj5 + obj2);
				Collider collider = ((RaycastHit*)raycastHit)->collider;
				if ((object)collider == null)
				{
					break;
				}
				if (collider.TryGetComponent<Ticket>(out var component))
				{
					if (nearAimHits == null)
					{
						break;
					}
					object obj6 = nearAimHits + 32;
					object obj7 = obj * 2;
					object obj8 = obj + obj7;
					object obj9 = obj8 << 4;
					RaycastHit raycastHit2 = (RaycastHit)(obj9 + obj6);
					Collider collider2 = ((RaycastHit*)raycastHit2)->collider;
					if (IsInSight(collider2))
					{
						if (nearAimHits == null)
						{
							break;
						}
						object obj10 = nearAimHits + 32;
						object obj11 = obj * 2;
						object obj12 = obj + obj11;
						object obj13 = obj12 << 4;
						RaycastHit raycastHit3 = (RaycastHit)(obj13 + obj10);
						Collider collider3 = ((RaycastHit*)raycastHit3)->collider;
						if ((object)collider3 == null)
						{
							break;
						}
						Bounds bounds = collider3.bounds;
						num3 = (float)vector2 - (float)obj14;
						object obj15 = vector2 - obj16;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3B60");
						bool flag = vector2 >= (object)num2;
						vector = vector2;
						origin = vector3;
						if (!flag)
						{
							reference = ref *(Ticket*)component;
							vector = vector2;
							num2 = (float)vector2;
							origin = vector3;
						}
					}
				}
				obj++;
				if ((nint)obj < num)
				{
					continue;
				}
				goto IL_0322;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0322:
		return ticket != null;
	}

	private unsafe bool IsInSight(Collider target)
	{
		//IL_00b1: Expected I4, but got Obj
		//IL_00f8: Expected I4, but got VT
		//IL_00f8: Expected VT, but got Ref
		//IL_00f8: Expected VT, but got Ref
		if ((object)head != null)
		{
			Vector3 position = head.position;
			if ((object)target != null)
			{
				Bounds bounds = target.bounds;
				PlayerConfig playerConfig = config;
				if ((object)config != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm1,8\"");
					Vector3 vector = default;
					Vector3 vector2 = default;
					QueryTriggerInteraction queryTriggerInteraction = default;
					if (!Physics.Linecast((Vector3)(&vector), (Vector3)(&vector2), out var hitInfo, (int)playerConfig.ReachMask__BackingField, queryTriggerInteraction))
					{
						return true;
					}
					Collider collider = hitInfo.collider;
					return collider == target;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private HandsClick GetSendClick(TicketScanner ticketScanner)
	{
		//IL_0156: Expected I4, but got Obj
		if ((object)stack != null)
		{
			if (stack.IsEmpty)
			{
				return HandsClick.RefusedNoTickets;
			}
			if ((object)stack != null)
			{
				if (!stack.HasPrizeTicket)
				{
					return HandsClick.RefusedNotAPrize;
				}
				if (upgradesService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					object obj = default;
					if ((nint)obj > 0)
					{
						bool flag = FindStackSendTargets(ticketScanner);
						bool flag2 = !flag;
						HandsClick result = HandsClick.RefusedScannerFull;
						if (!flag2)
						{
							result = HandsClick.SendStack;
						}
						return result;
					}
					if ((object)ticketScanner != null)
					{
						if (ticketScanner.HasRoom)
						{
							return HandsClick.Send;
						}
						return HandsClick.RefusedScannerFull;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (HandsClick)ex;
	}

	private unsafe bool FindStackSendTargets(TicketScanner aimedTicketScanner)
	{
		//IL_01ba: Expected I4, but got VT
		//IL_01e4: Expected I4, but got VT
		//IL_01e4: Expected VT, but got Ref
		//IL_021a: Expected Obj, but got I4
		//IL_05cb: Expected I4, but got Obj
		//IL_0278: Expected Obj, but got I
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Expected Obj, but got Unknown
		List<TicketScanner> list = stackSendTargets;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		if (aimedTicketScanner.HasRoom)
		{
			List<System.__Canon> list2 = (List<System.__Canon>)(object)stackSendTargets;
			int version2 = list2._version + 1;
			list2._version = version2;
			System.__Canon[] items = list2._items;
			if (list2._size >= items.Length)
			{
				list2.AddWithResize((System.__Canon)(object)aimedTicketScanner);
			}
			else
			{
				int size = list2._size + 1;
				list2._size = size;
				if (list2._size >= items.Length)
				{
					goto IL_05bd;
				}
				int num = default;
				items[num] = (System.__Canon)(object)aimedTicketScanner;
			}
		}
		List<TicketScanner> list3 = stackSendTargets;
		Vector3 position = head.position;
		PlayerConfig playerConfig = config;
		float num2 = playerConfig.SendReach__BackingField;
		int num3 = (int)playerConfig.ReachMask__BackingField;
		object obj = default;
		QueryTriggerInteraction queryTriggerInteraction = default;
		int num4 = Physics.OverlapSphereNonAlloc((Vector3)(&obj), playerConfig.SendReach__BackingField, collidersInSendReach, (int)playerConfig.ReachMask__BackingField, queryTriggerInteraction);
		if (num4 <= 0)
		{
			goto IL_0514;
		}
		int num5 = 0;
		object obj2 = 32;
		float num6 = playerConfig.SendReach__BackingField;
		int num7 = 0;
		float x = position.x;
		object obj3 = default;
		Component component2 = default;
		while (true)
		{
			Collider[] array = collidersInSendReach;
			if (num5 >= array.Length)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ r15_v6+v189 @ rax_v19 (UnityEngine.Collider[])]");
			if (((Component)0).TryGetComponent<TicketScanner>(out var component) && component.HasRoom && !((List<System.__Canon>)(object)stackSendTargets).Contains((System.__Canon)(object)component))
			{
				Transform transform = component.transform;
				Vector3 position2 = transform.position;
				float num8 = position2.x - position.x;
				float num9 = position2.y - (float)obj3;
				float num10 = position2.z - position.z;
				num6 = num8 * num8;
				float num11 = num9 * num9;
				x = num10 * num10;
				float num12 = num11 + num6;
				num2 = num12 + x;
				num3 = list3._size;
				while (true)
				{
					List<TicketScanner> list4 = stackSendTargets;
					if (num3 >= list4._size)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Transform transform2 = component2.transform;
					Vector3 position3 = transform2.position;
					float num13 = position3.x - position.x;
					float num14 = position3.y - (float)obj3;
					float num15 = position3.z - position.z;
					num6 = num13 * num13;
					float num16 = num14 * num14;
					x = num15 * num15;
					float num17 = num16 + num6;
					float num18 = num17 + x;
					if (num2 < num18)
					{
						break;
					}
					num3++;
				}
				((List<System.__Canon>)(object)stackSendTargets).Insert(num3, (System.__Canon)(object)component);
			}
			num5++;
			num7++;
			obj2 += 8;
			if (num7 < num4)
			{
				continue;
			}
			goto IL_0514;
		}
		goto IL_05bd;
		IL_05bd:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
		IL_0514:
		List<TicketScanner> list5 = stackSendTargets;
		int num19 = list5._size ^ list5._size;
		int num20 = list5._size & num19;
		bool flag = num20 < 0;
		bool flag2 = list5._size < 0;
		bool flag3 = list5._size == 0;
		bool flag4 = flag2 == flag;
		bool flag5 = !flag3;
		return flag5 & flag4;
	}

	private void InsertByDistance(TicketScanner ticketScanner, Vector3 headPosition, int firstIndex)
	{
		Transform transform = ticketScanner.transform;
		Vector3 position = transform.position;
		float num = position.z - headPosition.z;
		List<TicketScanner> list = stackSendTargets;
		float num2 = position.x - headPosition.x;
		float num3 = num * num;
		object obj2 = default;
		object obj = obj2 - obj2;
		float num4 = num2 * num2;
		object obj3 = obj * obj;
		float num5 = (float)obj3 + num4;
		float num6 = num5 + num3;
		int num7 = firstIndex;
		int num8 = firstIndex;
		Component component = default;
		while (num7 < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Transform transform2 = component.transform;
			Vector3 position2 = transform2.position;
			float num9 = position2.x - headPosition.x;
			float num10 = position2.y - (float)obj2;
			float num11 = position2.z - headPosition.z;
			float num12 = num9 * num9;
			float num13 = num10 * num10;
			float num14 = num11 * num11;
			float num15 = num13 + num12;
			float num16 = num15 + num14;
			if (num6 < num16)
			{
				break;
			}
			list = stackSendTargets;
			num8++;
			num7 = num8;
		}
		((List<System.__Canon>)(object)stackSendTargets).Insert(num8, (System.__Canon)(object)ticketScanner);
	}

	private static float GetSqrDistance(TicketScanner ticketScanner, Vector3 point)
	{
		Transform transform = ticketScanner.transform;
		Vector3 position = transform.position;
		float num = position.x - point.x;
		float num2 = position.z - point.z;
		object obj2 = default;
		object obj = obj2 - obj2;
		float num3 = num * num;
		float num4 = num2 * num2;
		object obj3 = obj * obj;
		float num5 = (float)obj3 + num3;
		return num5 + num4;
	}

	private HandsClick GetStandClick(CodeStandSlot slot)
	{
		//IL_0140: Expected I4, but got Obj
		if ((object)slot != null)
		{
			CodeStand stand = slot.Stand;
			if ((object)stand != null)
			{
				if (stand.IsTicketLifted)
				{
					if (slot != stand.LiftedSlot__BackingField)
					{
						bool isTaken = slot.IsTaken;
						bool flag = !isTaken;
						bool flag2 = !flag;
						return (HandsClick)((flag2 ? 1 : 0) + 11);
					}
					return HandsClick.PutBack;
				}
				if (slot.IsTaken)
				{
					return HandsClick.Lift;
				}
				if ((object)stack != null)
				{
					bool hasCodeTicket = stack.HasCodeTicket;
					bool flag3 = !hasCodeTicket;
					HandsClick result = HandsClick.RefusedNoCodeTicket;
					if (!flag3)
					{
						result = HandsClick.Place;
					}
					return result;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (HandsClick)ex;
	}

	private HandsClick GetTakeClick(Ticket ticket)
	{
		//IL_0139: Expected I4, but got Obj
		//IL_0073: Expected Obj, but got I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		int carryCapacity = CarryCapacity;
		if ((object)stack != null)
		{
			int count = stack.Count;
			List<Ticket> list = waitingTickets;
			if (waitingTickets != null)
			{
				object obj = carryCapacity - list._size;
				object obj2 = obj - count;
				if ((nint)obj2 <= 0)
				{
					return HandsClick.RefusedHandsFull;
				}
				if ((object)ticket != null)
				{
					ScratchSurface scratchSurface = ticket.ScratchSurface__BackingField;
					if ((object)ticket.ScratchSurface__BackingField != null)
					{
						bool flag = !scratchSurface.IsRevealed__BackingField;
						HandsClick result = HandsClick.PickUp;
						if (!flag)
						{
							result = HandsClick.Stash;
						}
						return result;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (HandsClick)ex;
	}

	public unsafe void RestoreHeldTicket(Ticket ticket)
	{
		//IL_005c: Expected VT, but got Ref
		//IL_005c: Expected VT, but got Ref
		if (heldTicket == null)
		{
			Vector3 position = inspectPoint.position;
			Quaternion rotation = inspectPoint.rotation;
			object obj = default;
			object obj2 = default;
			ticket.PlaceAt((Vector3)(&obj), (Quaternion)(&obj2));
			HoldUp(ticket);
		}
		else
		{
			HoldWaiting(ticket);
		}
	}

	public void CollectTicketsInHand(List<Ticket> tickets)
	{
		int version = tickets._version + 1;
		tickets._version = version;
		tickets._size = 0;
		if (tickets._size > 0)
		{
			Array.Clear(tickets._items, 0, tickets._size);
		}
		if (heldTicket != null)
		{
			int version2 = tickets._version + 1;
			tickets._version = version2;
			Ticket[] items = tickets._items;
			int size = tickets._size;
			if (tickets._size >= items.Length)
			{
				((List<System.__Canon>)(object)tickets).AddWithResize((System.__Canon)(object)heldTicket);
			}
			else
			{
				int size2 = tickets._size + 1;
				tickets._size = size2;
				items[size] = heldTicket;
			}
		}
		((List<System.__Canon>)(object)tickets).AddRange((IEnumerable<System.__Canon>)fannedTickets);
		((List<System.__Canon>)(object)tickets).AddRange((IEnumerable<System.__Canon>)waitingTickets);
	}

	public unsafe void RestoreStackedTicket(Ticket ticket)
	{
		//IL_005d: Expected VT, but got Ref
		//IL_005d: Expected VT, but got Ref
		Transform transform = stack.transform;
		Vector3 position = transform.position;
		Transform transform2 = stack.transform;
		Quaternion rotation = transform2.rotation;
		object obj = default;
		object obj2 = default;
		ticket.PlaceAt((Vector3)(&obj), (Quaternion)(&obj2));
		stack.Push(ticket);
		RefreshStackCounter();
	}

	public unsafe void RestoreDroppedTicket(Ticket ticket, Vector3 position, Quaternion rotation)
	{
		//IL_0017: Expected VT, but got Ref
		//IL_0017: Expected VT, but got Ref
		object obj = default;
		object obj2 = default;
		ticket.DropAt((Vector3)(&obj), (Quaternion)(&obj2), characterController);
	}

	public unsafe void DropInFront(Ticket ticket)
	{
		//IL_003f: Expected VT, but got Ref
		//IL_003f: Expected VT, but got Ref
		Vector3 position = inspectPoint.position;
		Quaternion rotation = inspectPoint.rotation;
		object obj = default;
		object obj2 = default;
		ticket.DropAt((Vector3)(&obj), (Quaternion)(&obj2), characterController);
	}

	private void SendTopTicketTo(TicketScanner ticketScanner)
	{
		//IL_0063: Expected I, but got Obj
		//IL_009b: Expected Obj, but got I
		//IL_00a4: Expected Obj, but got I4
		//IL_0160: Expected Obj, but got I
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected Obj, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		Ticket ticket = stack.TakeTopPrizeTicket();
		ticketScanner.Accept(ticket);
		IAudioService audioService = this.audioService;
		Transform transform = stack.transform;
		Vector3 position = transform.position;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00db;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ r9_v5+v214 @ rax_v20*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00db;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ r9_v5+8+v271 @ rcx_v19*8]");
		object obj6 = (nint)0 + (nint)7;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00ea;
		IL_00db:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00ea;
		IL_00ea:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v268 @ rax_v8] (should have been resolved before IL gen)");
		RefreshStackCounter();
		Action<int> onSentTickets = this.m_OnSentTickets;
		if (this.m_OnSentTickets != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v297 @ rcx_v11 (System.Action`1<System.Int32>)+18] (should have been resolved before IL gen)");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
	}

	private void SendWholeStack()
	{
		//IL_0242: Expected Obj, but got I4
		//IL_024b: Expected Obj, but got I4
		//IL_0254: Expected Obj, but got I4
		//IL_00ff: Expected I, but got Obj
		//IL_0137: Expected Obj, but got I
		//IL_0140: Expected Obj, but got I4
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_0201: Expected Obj, but got I
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Expected Obj, but got Unknown
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		List<TicketScanner> list = stackSendTargets;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		TicketScanner ticketScanner = default;
		while ((nint)obj3 < list._size && stack.HasPrizeTicket)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			while (ticketScanner.HasRoom && stack.HasPrizeTicket)
			{
				Ticket ticket = stack.TakeTopPrizeTicket();
				ticketScanner.Accept(ticket);
				obj2++;
			}
			list = stackSendTargets;
			obj++;
			obj3 = obj;
		}
		IAudioService audioService = this.audioService;
		Transform transform = stack.transform;
		Vector3 position = transform.position;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v339 @ r9_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0177;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v339 @ r9_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj4 = 0;
		object obj5 = 0;
		while (true)
		{
			object obj6 = obj5 + obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v373 @ r8_v11+v378 @ rax_v20*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj5++;
			object obj7 = obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v339 @ r9_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj7 < 0)
			{
				continue;
			}
			goto IL_0177;
		}
		object obj8 = obj5 + obj5;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v373 @ r8_v11+8+v442 @ rcx_v18*8]");
		object obj9 = (nint)0 + (nint)7;
		object obj10 = obj9 + 19;
		object obj11 = obj10 << 4;
		object obj12 = obj11 + num;
		goto IL_0186;
		IL_0177:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0186;
		IL_0186:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v439 @ rax_v7] (should have been resolved before IL gen)");
		RefreshStackCounter();
		Action<int> onSentTickets = this.m_OnSentTickets;
		if (this.m_OnSentTickets != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v491 @ rcx_v11 (System.Action`1<System.Int32>)+18] (should have been resolved before IL gen)");
		}
		if ((nint)obj2 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		}
	}

	private void PlaceTopCodeTicketIn(CodeStandSlot slot)
	{
		CodeStand stand = slot.Stand;
		Ticket ticket = stack.TakeTopCodeTicket();
		stand.Place(ticket, slot);
		RefreshStackCounter();
	}

	private void TakeFromPile(PileTicket card)
	{
		//IL_0067: Expected Obj, but got I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Expected I4, but got Unknown
		//IL_01a3: Expected Obj, but got I
		//IL_065d: Expected Obj, but got I
		//IL_046c: Expected Obj, but got I4
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Expected I4, but got Unknown
		//IL_04f1: Expected Obj, but got I4
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Expected I4, but got Unknown
		//IL_02c4: Expected Obj, but got I
		//IL_03ad: Expected I, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si edi,xmm0\"");
		int carryCapacity = CarryCapacity;
		int count = stack.Count;
		List<Ticket> list = waitingTickets;
		object obj = carryCapacity - list._size;
		object obj2 = obj - count;
		PlayerConfig playerConfig = config;
		object obj3 = default;
		List<Ticket> list2 = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
		{
			int count2 = obj2 - 1;
			card.FindOpenCardsBeside(count2, playerConfig.HandfulReach__BackingField, cardsBeside);
			list2 = takenTickets;
		}
		int version = list2._version + 1;
		list2._version = version;
		list2._size = 0;
		if (list2._size > 0)
		{
			Array.Clear(list2._items, 0, list2._size);
		}
		List<System.__Canon> list3 = (List<System.__Canon>)(object)takenTickets;
		Ticket ticket = TakeOffPile(card);
		nint num = 0;
		int version2 = list3._version + 1;
		list3._version = version2;
		System.__Canon[] items = list3._items;
		int size = list3._size;
		nint num2;
		if (list3._size >= items.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ r8_v6 (Il2CppMethodInfo)+38]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v521 @ r8_v31+58]");
			num2 = 0;
			list3.AddWithResize((System.__Canon)(object)ticket);
		}
		else
		{
			int size2 = list3._size + 1;
			list3._size = size2;
			items[size] = (System.__Canon)(object)ticket;
			num2 = 0;
		}
		List<PileTicket> list4 = cardsBeside;
		int num3 = 0;
		Ticket ticket2 = ticket;
		int num4 = 0;
		List<System.__Canon> list5;
		PileTicket card2 = default;
		while (true)
		{
			list5 = (List<System.__Canon>)(object)takenTickets;
			if (num4 >= list4._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Ticket ticket3 = TakeOffPile(card2);
			nint num5 = 0;
			int version3 = list5._version + 1;
			list5._version = version3;
			System.__Canon[] items2 = list5._items;
			int size3 = list5._size;
			if (list5._size >= items2.Length)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ r8_v27 (Il2CppMethodInfo)+38]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v684 @ r8_v29+58]");
				num2 = 0;
				list5.AddWithResize((System.__Canon)(object)ticket3);
			}
			else
			{
				int size4 = list5._size + 1;
				list5._size = size4;
				items2[size3] = (System.__Canon)(object)ticket3;
				num2 = 0;
			}
			list4 = cardsBeside;
			num3++;
			ticket2 = ticket3;
			num4 = num3;
		}
		int num6 = 1;
		int num7 = 1;
		Ticket ticket4 = default;
		System.__Canon value = default;
		System.__Canon _Canon2 = default;
		while (true)
		{
			bool flag = num7 >= list5._size;
			System.__Canon _Canon = (System.__Canon)num2;
			if (flag)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if (!ticket4.IsCodeTicket)
			{
				num6++;
				num2 = unchecked((nint)null);
				num7 = num6;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			list5.set_Item(0, value);
			list5.set_Item(num6, _Canon2);
			_Canon = _Canon2;
			ticket2 = null;
			break;
		}
		Action onTookFromPile = this.m_OnTookFromPile;
		if (this.m_OnTookFromPile != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v654.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
		List<Ticket> list6 = takenTickets;
		object obj6 = list6._size - 1;
		int num8 = list6._size ^ 1;
		int num9 = list6._size ^ obj6;
		int num10 = num8 & num9;
		bool flag2 = num10 < 0;
		bool flag3 = (nint)obj6 < 0;
		bool flag4 = obj6 == null;
		bool flag5 = flag3 == flag2;
		bool flag6 = !flag4;
		object obj7 = flag6 & flag5;
		CameraShakeId shake = (CameraShakeId)(obj7 + 1);
		Ticket ticket5 = default;
		PickUp(ticket5, shake);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		List<Ticket> list7 = takenTickets;
		object obj8 = default;
		if ((nint)obj8 <= 0)
		{
			int num11 = 1;
			int num12 = 1;
			Ticket ticket6 = default;
			bool flag7;
			do
			{
				if (num12 < list7._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					HoldWaiting(ticket6);
					list7 = takenTickets;
					num11++;
					flag7 = takenTickets != null;
					num12 = num11;
					continue;
				}
				return;
			}
			while (flag7);
			throw new NullReferenceException();
		}
		FanOut(takenTickets);
	}

	private static void BringCodeTicketToFront(List<Ticket> tickets)
	{
		int num = 1;
		int num2 = 1;
		Ticket ticket = default;
		System.__Canon value = default;
		System.__Canon value2 = default;
		while (num < tickets._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if (!ticket.IsCodeTicket)
			{
				num2++;
				num = num2;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			((List<System.__Canon>)(object)tickets).set_Item(0, value);
			((List<System.__Canon>)(object)tickets).set_Item(num2, value2);
			break;
		}
	}

	private Ticket TakeOffPile(PileTicket card)
	{
		//IL_0028: Invalid comparison between VT and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_01cb: Expected VT, but got I4
		Ticket ticket;
		TicketTierId ticketsInARowBelowLowestTier;
		TicketPile pile2;
		TicketTierId lowestTier;
		if ((object)card != null)
		{
			if (forcedNextTier != (object)0)
			{
				TicketPile pile = card.Pile;
				object obj = this + 352;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF20");
				if ((object)pile != null)
				{
					TicketTierId tier = default;
					ticket = pile.TakeTicketOfTier(card, characterController, tier);
					ticketsInARowBelowLowestTier = TicketTierId.Common;
					goto IL_01c0;
				}
			}
			else
			{
				pile2 = card.Pile;
				PlayerStreakBreaker playerStreakBreaker = streakBreaker;
				if ((object)streakBreaker != null && playerStreakBreaker.upgradesService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					object obj2 = default;
					if ((nint)obj2 <= 0)
					{
						goto IL_0189;
					}
					if (playerStreakBreaker.upgradesService != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
						object obj3 = default;
						if (playerStreakBreaker.ticketsInARowBelowLowestTier < (nint)obj3)
						{
							goto IL_0189;
						}
						StreakBreakerConfig streakBreakerConfig = playerStreakBreaker.config;
						if ((object)playerStreakBreaker.config != null)
						{
							lowestTier = streakBreakerConfig.LowestTier__BackingField;
							goto IL_02ee;
						}
					}
				}
			}
		}
		goto IL_029c;
		IL_029c:
		return (Ticket)(object)new NullReferenceException();
		IL_0189:
		lowestTier = TicketTierId.Common;
		goto IL_02ee;
		IL_01c0:
		forcedNextTier = (TicketTierId?)(object)0;
		PlayerStreakBreaker playerStreakBreaker2 = streakBreaker;
		if ((object)streakBreaker != null && (object)ticket != null)
		{
			if (!ticket.IsCodeTicket)
			{
				StreakBreakerConfig streakBreakerConfig2 = playerStreakBreaker2.config;
				if ((object)playerStreakBreaker2.config == null)
				{
					goto IL_029c;
				}
				if (ticket.Tier__BackingField < streakBreakerConfig2.LowestTier__BackingField)
				{
					ticketsInARowBelowLowestTier = (TicketTierId)(playerStreakBreaker2.ticketsInARowBelowLowestTier + 1);
				}
				playerStreakBreaker2.ticketsInARowBelowLowestTier = (int)ticketsInARowBelowLowestTier;
			}
			return ticket;
		}
		goto IL_029c;
		IL_02ee:
		if ((object)pile2 != null)
		{
			ticket = pile2.TakeTicket(card, characterController, lowestTier);
			ticketsInARowBelowLowestTier = TicketTierId.Common;
			goto IL_01c0;
		}
		goto IL_029c;
	}

	private unsafe void FanOut(List<Ticket> tickets)
	{
		//IL_01b1: Expected Obj, but got I4
		//IL_003d: Expected Obj, but got I4
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected Obj, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected Obj, but got Unknown
		//IL_0228: Unsupported input type for neg.
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected Obj, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_013d: Expected VT, but got Ref
		//IL_013d: Expected VT, but got Ref
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected Obj, but got Unknown
		//IL_019a: Expected VT, but got I4
		float num;
		float num2;
		if (tickets._size > 1)
		{
			object obj = tickets._size - 1;
			num = (float)obj * fanSpacing;
			num2 = fanMaxWidth / num;
			if (!(num2 > 1f))
			{
				goto IL_0077;
			}
		}
		object obj2 = 1;
		goto IL_0252;
		IL_0252:
		if ((nint)obj2 >= tickets._size)
		{
			return;
		}
		goto IL_0077;
		IL_0077:
		object obj3 = obj2 & 0x80000001L;
		if ((nint)obj2 < tickets._size)
		{
			object obj4 = obj3 - 1;
			object obj5 = obj4 | -2;
			obj3 = obj5 + 1;
		}
		object obj6 = obj2 + 1;
		object obj7 = obj6 >> 31;
		object obj8 = obj6 - obj7;
		object obj9 = obj8 >> 1;
		object obj10 = obj2 + 1;
		object obj11 = obj10 >> 31;
		object obj12 = obj10 - obj11;
		object obj13 = obj12 >> 1;
		object obj14 = 0 - obj13;
		bool flag = (nint)obj3 == 1;
		object obj15 = obj14;
		if (!flag)
		{
			obj15 = obj9;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A9A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
		Ticket item = default;
		fannedTickets.Add(item);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
		num = quaternion.x;
		Ticket ticket = default;
		float num3 = default;
		float x = default;
		ticket.PickUp(inspectPoint, (Vector3)(&num3), (Quaternion)(&x));
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
		Component component = default;
		GameObject target = component.gameObject;
		foreground.Show(target, this);
		obj2++;
		float num4 = default;
		num3 = num4;
		x = quaternion.x;
		euler = (Vector3)0;
		num2 = num4;
		goto IL_0252;
	}

	private unsafe void HoldWaiting(Ticket ticket)
	{
		//IL_0024: Expected VT, but got Ref
		//IL_0024: Expected VT, but got Ref
		object obj = default;
		object obj2 = default;
		float duration = default;
		TweenCallback onArrived = default;
		ticket.Stow(handfulHold, (Vector3)(&obj), (Quaternion)(&obj2), duration, onArrived);
		List<System.__Canon> list = (List<System.__Canon>)(object)waitingTickets;
		int version = list._version + 1;
		list._version = version;
		System.__Canon[] items = list._items;
		if (list._size >= items.Length)
		{
			list.AddWithResize((System.__Canon)(object)ticket);
		}
		else
		{
			int size = list._size + 1;
			list._size = size;
			int num = default;
			items[num] = (System.__Canon)(object)ticket;
		}
		RefreshStackCounter();
	}

	private void BringUpNextWaitingTicket()
	{
		List<Ticket> list = waitingTickets;
		if (list._size != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
			Ticket ticket = default;
			PickUp(ticket);
		}
	}

	private void RevealFannedTicketsInTurn()
	{
		//IL_0056: Expected Obj, but got I4
		//IL_005f: Expected Obj, but got I4
		//IL_00ce: Expected Obj, but got I
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		//IL_011b: Expected Obj, but got I
		Ticket ticket = heldTicket;
		ScratchSurface scratchSurface = ticket.ScratchSurface__BackingField;
		if (!scratchSurface.IsRevealed__BackingField)
		{
			return;
		}
		List<Ticket> list = fannedTickets;
		object obj = 0;
		object obj2 = 0;
		while ((nint)obj < list._size)
		{
			float time = Time.time;
			if (time < nextFanRevealTime)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v187 @ rax_v8+30]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ rax_v9+A8]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rax_v12+30]");
				((ScratchSurface)0).Reveal();
				Action<Ticket> onTicketRevealed = this.m_OnTicketRevealed;
				if (this.m_OnTicketRevealed != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v38 @ rsi_v5 (System.Action`1<GameScripts.Tickets.Ticket>)+18] (should have been resolved before IL gen)");
				}
				PlayerConfig playerConfig = config;
				float num = playerConfig.FanRevealInterval__BackingField + nextFanRevealTime;
				nextFanRevealTime = num;
			}
			list = fannedTickets;
			obj2++;
			obj = obj2;
		}
	}

	private bool AreFannedTicketsRevealed()
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_0139: Expected I4, but got Obj
		//IL_0091: Expected Obj, but got I
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected Obj, but got Unknown
		List<Ticket> list = fannedTickets;
		bool flag = fannedTickets == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			while (true)
			{
				if ((nint)obj < list._size)
				{
					if (fannedTickets == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rax_v4+30]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rax_v4+30]");
					if ((nint)0 == 0)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v5+A8]");
					if ((nint)0 != 0)
					{
						list = fannedTickets;
						obj2++;
						if (fannedTickets == null)
						{
							break;
						}
						obj = obj2;
						continue;
					}
					return false;
				}
				return true;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private bool IsTimeToStashByItself()
	{
		//IL_00b9: Expected I4, but got Obj
		if (upgradesService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			object obj = default;
			if ((nint)obj > 0)
			{
				int frameCount = Time.frameCount;
				if (heldTicketRevealFrame < frameCount && AreFannedTicketsRevealed())
				{
					float time = Time.time;
					bool flag = time < stashByItselfTime;
					return !flag;
				}
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void PickUp(Ticket ticket, CameraShakeId shake = CameraShakeId.TicketPickedUp)
	{
		//IL_001f: Expected I, but got Obj
		//IL_0057: Expected Obj, but got I
		//IL_0060: Expected Obj, but got I4
		//IL_00e3: Expected Obj, but got I
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		HoldUp(ticket);
		IAudioService audioService = this.audioService;
		Transform transform = ticket.transform;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0097;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r8_v8+v161 @ rax_v14*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0097;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r8_v8+8+v219 @ rcx_v13*8]");
		object obj6 = (nint)0 + (nint)9;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00a6;
		IL_0097:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00a6;
		IL_00a6:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v216 @ rax_v6] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
	}

	private void HoldUp(Ticket ticket)
	{
		//IL_0071: Expected I4, but got I8
		ForgetAimedTarget();
		if ((object)scratchedFoilPanel != null)
		{
			scratchedFoilPanel = null;
			scratchTool.StopScratching();
		}
		isDroppingFromPocket = false;
		heldTicket = ticket;
		ScratchSurface scratchSurface = ticket.ScratchSurface__BackingField;
		bool flag = scratchSurface.IsRevealed__BackingField;
		int num = -2147483648;
		if (!flag)
		{
			num = 2147483647;
		}
		heldTicketRevealFrame = num;
		Action value = RememberHeldTicketRevealFrame;
		ticket.ScratchSurface__BackingField.OnRevealed += value;
		ticket.PickUp(inspectPoint);
		GameObject target = ticket.gameObject;
		foreground.Show(target, this);
		PlayerMovement movement = player.Movement;
		movement.IsMoveInputEnabled__BackingField = false;
		PlayerLook look = player.Look;
		look.IsLookInputEnabled__BackingField = false;
		depthOfField.Show(this);
		PlayerScratchTool playerScratchTool = scratchTool;
		playerScratchTool.aim = null;
		playerScratchTool.RaiseToolOver(ticket.ScratchSurface__BackingField);
	}

	private void RememberHeldTicketRevealFrame()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_00f2: Expected Obj, but got I
		//IL_0102: Expected Obj, but got I
		//IL_0112: Expected Obj, but got I
		int frameCount = Time.frameCount;
		heldTicketRevealFrame = frameCount;
		float time = Time.time;
		PlayerConfig playerConfig = config;
		float num = time + playerConfig.FanRevealInterval__BackingField;
		nextFanRevealTime = num;
		float time2 = Time.time;
		PlayerConfig playerConfig2 = config;
		List<Ticket> list = fannedTickets;
		float num2 = time2 + playerConfig2.HandfulStashDelay__BackingField;
		object obj = list._size * playerConfig2.FanRevealInterval__BackingField;
		Action<Ticket> onTicketRevealed = this.m_OnTicketRevealed;
		float num3 = (float)obj + num2;
		stashByItselfTime = num3;
		if (this.m_OnTicketRevealed != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rcx_v6 (System.Action`1<GameScripts.Tickets.Ticket>)+18]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rcx_v6 (System.Action`1<GameScripts.Tickets.Ticket>)+28]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rcx_v6 (System.Action`1<GameScripts.Tickets.Ticket>)+40]");
			object obj4 = 0;
			Ticket ticket = heldTicket;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v93 @ rax_v6 (should have been resolved before IL gen)");
		}
	}

	private void DropHeldTickets()
	{
		//IL_01e8: Expected I, but got Obj
		//IL_0220: Expected Obj, but got I
		//IL_0395: Expected Obj, but got I4
		//IL_02f7: Expected Obj, but got I
		//IL_0304: Expected Obj, but got I4
		//IL_031a: Expected Obj, but got I
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Expected Obj, but got Unknown
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Expected Obj, but got Unknown
		ReleaseHeldTicket();
		heldTicket.Drop(characterController);
		List<Ticket> list = fannedTickets;
		int num = 0;
		int num2 = 0;
		List<Ticket> list2;
		Ticket ticket = default;
		while (true)
		{
			list2 = fannedTickets;
			if (num2 >= list._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			ticket.Drop(characterController);
			list = fannedTickets;
			num++;
			num2 = num;
		}
		int num3 = 0;
		int num4 = 0;
		Component component = default;
		Ticket ticket2 = default;
		while (true)
		{
			List<Ticket> list3 = fannedTickets;
			if (num4 < list2._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				GameObject target = component.gameObject;
				foreground.Hide(target, this);
				list2 = fannedTickets;
				num3++;
				bool flag = fannedTickets != null;
				num4 = num3;
				if (!flag)
				{
					break;
				}
				continue;
			}
			int version = list3._version + 1;
			list3._version = version;
			list3._size = 0;
			if (list3._size > 0)
			{
				Array.Clear(list3._items, 0, list3._size);
			}
			IAudioService audioService = this.audioService;
			Transform transform = heldTicket.transform;
			Vector3 position = transform.position;
			nint num5 = (nint)audioService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v434 @ r9_v4 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0260;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v434 @ r9_v4 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
			object obj = 0;
			int num6 = 0;
			while (true)
			{
				object obj2 = num6 + num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v449 @ rcx_v22+v453 @ rax_v25*8]");
				if (0 == (nint)typeof(IAudioService))
				{
					break;
				}
				num6++;
				int num7 = num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v434 @ r9_v4 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
				if ((nint)num7 < (nint)0)
				{
					continue;
				}
				goto IL_0260;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v434 @ r9_v4 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
			object obj3 = 0;
			object obj4 = num6 + num6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v523 @ rax_v26+8+v508 @ rcx_v24*8]");
			object obj5 = (nint)0 + (nint)7;
			object obj6 = obj5 + 19;
			object obj7 = obj6 << 4;
			object obj8 = obj7 + num5;
			goto IL_026f;
			IL_0260:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_026f;
			IL_026f:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v505 @ rax_v12] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			List<Ticket> list4 = waitingTickets;
			if (list4._size != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
				PickUp(ticket2);
			}
			return;
		}
		throw new NullReferenceException();
	}

	private void DropTopPocketTicket()
	{
		//IL_005e: Expected I, but got Obj
		//IL_0096: Expected Obj, but got I
		//IL_009f: Expected Obj, but got I4
		//IL_012d: Expected Obj, but got I
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		Ticket ticket = stack.TakeTopPrizeTicket();
		ticket.Drop(characterController);
		IAudioService audioService = this.audioService;
		Transform transform = ticket.transform;
		Vector3 position = transform.position;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v181 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00d6;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v181 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v197 @ r8_v9+v200 @ rax_v17*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v181 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00d6;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v197 @ r8_v9+8+v256 @ rcx_v16*8]");
		object obj6 = (nint)0 + (nint)7;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00e5;
		IL_00d6:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00e5;
		IL_00e5:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v253 @ rax_v8] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		RefreshStackCounter();
	}

	private void StashHeldTickets()
	{
		//IL_01f7: Expected I, but got Obj
		//IL_022f: Expected Obj, but got I
		//IL_03a0: Expected Obj, but got I4
		//IL_030c: Expected Obj, but got I
		//IL_0319: Expected Obj, but got I4
		//IL_032f: Expected Obj, but got I
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Expected Obj, but got Unknown
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Expected Obj, but got Unknown
		ReleaseHeldTicket();
		stack.Push(heldTicket);
		List<Ticket> list = fannedTickets;
		int num = 0;
		Ticket ticket = default;
		for (int num2 = 0; num2 < list._size; num2 = num)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			stack.Push(ticket);
			list = fannedTickets;
			num++;
		}
		List<Ticket> list2 = fannedTickets;
		int num3 = 0;
		int num4 = 0;
		Component component = default;
		Ticket ticket2 = default;
		while (true)
		{
			List<Ticket> list3 = fannedTickets;
			if (num4 < list2._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				GameObject target = component.gameObject;
				foreground.Hide(target, this);
				list2 = fannedTickets;
				num3++;
				bool flag = fannedTickets != null;
				num4 = num3;
				if (!flag)
				{
					break;
				}
				continue;
			}
			int version = list3._version + 1;
			list3._version = version;
			list3._size = 0;
			if (list3._size > 0)
			{
				Array.Clear(list3._items, 0, list3._size);
			}
			IAudioService audioService = this.audioService;
			Transform transform = stack.transform;
			Vector3 position = transform.position;
			nint num5 = (nint)audioService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v440 @ r9_v4 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_026f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v440 @ r9_v4 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
			object obj = 0;
			int num6 = 0;
			while (true)
			{
				object obj2 = num6 + num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v455 @ rcx_v23+v459 @ rax_v27*8]");
				if (0 == (nint)typeof(IAudioService))
				{
					break;
				}
				num6++;
				int num7 = num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v440 @ r9_v4 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
				if ((nint)num7 < (nint)0)
				{
					continue;
				}
				goto IL_026f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v440 @ r9_v4 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
			object obj3 = 0;
			object obj4 = num6 + num6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v529 @ rax_v28+8+v514 @ rcx_v25*8]");
			object obj5 = (nint)0 + (nint)7;
			object obj6 = obj5 + 19;
			object obj7 = obj6 << 4;
			object obj8 = obj7 + num5;
			goto IL_027e;
			IL_026f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_027e;
			IL_027e:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v511 @ rax_v13] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			List<Ticket> list4 = waitingTickets;
			if (list4._size != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
				PickUp(ticket2);
			}
			RefreshStackCounter();
			return;
		}
		throw new NullReferenceException();
	}

	private void ReleaseHeldTicket()
	{
		scratchTool.StopScratching();
		Ticket ticket = heldTicket;
		Action value = RememberHeldTicketRevealFrame;
		ticket.ScratchSurface__BackingField.OnRevealed -= value;
		GameObject target = heldTicket.gameObject;
		foreground.Hide(target, this);
		heldTicket = null;
		PlayerMovement movement = player.Movement;
		movement.IsMoveInputEnabled__BackingField = true;
		PlayerLook look = player.Look;
		look.IsLookInputEnabled__BackingField = true;
		depthOfField.Hide(this);
	}

	private void ReleaseFannedTickets()
	{
		//IL_0013: Expected Obj, but got I4
		//IL_001c: Expected Obj, but got I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		List<Ticket> list = fannedTickets;
		object obj = 0;
		object obj2 = 0;
		List<Ticket> list2;
		Component component = default;
		while (true)
		{
			list2 = fannedTickets;
			if ((nint)obj >= list._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			GameObject target = component.gameObject;
			foreground.Hide(target, this);
			list = fannedTickets;
			obj2++;
			obj = obj2;
		}
		int version = list2._version + 1;
		list2._version = version;
		list2._size = 0;
		if (list2._size > 0)
		{
			Array.Clear(list2._items, 0, list2._size);
		}
	}

	private void Stash(Ticket ticket)
	{
		//IL_0051: Expected I, but got Obj
		//IL_0089: Expected Obj, but got I
		//IL_0092: Expected Obj, but got I4
		//IL_0120: Expected Obj, but got I
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected Obj, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		stack.Push(ticket);
		IAudioService audioService = this.audioService;
		Transform transform = stack.transform;
		Vector3 position = transform.position;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v181 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00c9;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v181 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ r8_v9+v201 @ rax_v16*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v181 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00c9;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v198 @ r8_v9+8+v257 @ rcx_v15*8]");
		object obj6 = (nint)0 + (nint)7;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00d8;
		IL_00c9:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00d8;
		IL_00d8:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v254 @ rax_v7] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		RefreshStackCounter();
	}

	private void RefuseStackAction()
	{
		//IL_0025: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+90]");
		((TicketStackCounterView)0).Pulse();
		PlayRefusal();
	}

	private void RefuseFullTicketScanner(TicketScanner ticketScanner)
	{
		ticketScanner.PulseQueue();
		PlayRefusal();
	}

	private void PlayRefusal()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00e0: Expected Obj, but got I
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		IAudioService audioService = this.audioService;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r8_v8+v117 @ rax_v13*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r8_v8+8+v175 @ rcx_v12*8]");
		object obj6 = (nint)0 + (nint)8;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0094;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v172 @ rax_v4] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	private void RefreshStackCounterForCapacity(UpgradeRank rank)
	{
		//IL_0009: Invalid comparison between VT and I4
		if (rank == (UpgradeRank)(object)3)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 13 Invalid \"Jump target not found in method: 0x1806E0220\"");
		}
	}

	private void RefreshStackCounter()
	{
		//IL_0063: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		int count = stack.Count;
		int carryCapacity = CarryCapacity;
		List<Ticket> list = waitingTickets;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v4+90]");
		((TicketStackCounterView)0).Show(count, carryCapacity, list._size);
	}

	public void ForceNextTicketTier(TicketTierId tier)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DB90");
		TicketTierId? ticketTierId = default;
		forcedNextTier = ticketTierId;
	}

	public void StartDrainingPiles(int ticketsPerFrame, float reach)
	{
		drainReach = reach;
		drainTicketsPerFrame = ticketsPerFrame;
	}

	public void StopDrainingPiles()
	{
		drainTicketsPerFrame = 0;
	}

	public unsafe void StackTicket(Ticket ticket)
	{
		//IL_0083: Expected VT, but got Ref
		//IL_0083: Expected VT, but got Ref
		TicketDrape drape = ticket.Drape;
		drape.Straighten(0f, Ease.Linear);
		Transform transform = stack.transform;
		Vector3 position = transform.position;
		Transform transform2 = stack.transform;
		Quaternion rotation = transform2.rotation;
		float num = default;
		object obj = default;
		ticket.PlaceAt((Vector3)(&num), (Quaternion)(&obj));
		stack.Push(ticket);
		RefreshStackCounter();
		RefreshStackCounter();
	}

	public void RevealTicketsInHand()
	{
		//IL_001f: Expected Obj, but got I4
		//IL_0028: Expected Obj, but got I4
		//IL_004c: Expected Obj, but got I
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_0099: Expected Obj, but got I
		CollectTicketsInHand(takenTickets);
		List<Ticket> list = takenTickets;
		object obj = 0;
		object obj2 = 0;
		List<Ticket> list2;
		while (true)
		{
			list2 = takenTickets;
			if ((nint)obj2 >= list._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rax_v6+30]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v126 @ rax_v7+A8]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ rax_v10+30]");
				((ScratchSurface)0).Reveal();
			}
			list = takenTickets;
			obj++;
			obj2 = obj;
		}
		int version = list2._version + 1;
		list2._version = version;
		list2._size = 0;
		if (list2._size > 0)
		{
			Array.Clear(list2._items, 0, list2._size);
		}
	}

	public void LetGoOfPrizeTickets(List<Ticket> prizeTickets)
	{
		List<Ticket> list = new List<Ticket>();
		CollectTicketsInHand(list);
		if (heldTicket != null)
		{
			ReleaseHeldTicket();
		}
		ReleaseFannedTickets();
		List<Ticket> list2 = waitingTickets;
		int version = list2._version + 1;
		list2._version = version;
		list2._size = 0;
		if (list2._size > 0)
		{
			Array.Clear(list2._items, 0, list2._size);
		}
		int version2 = prizeTickets._version + 1;
		prizeTickets._version = version2;
		prizeTickets._size = 0;
		if (prizeTickets._size > 0)
		{
			Array.Clear(prizeTickets._items, 0, prizeTickets._size);
		}
		TicketStack ticketStack = stack;
		int num = default;
		while (ticketStack.HasPrizeTicket)
		{
			Ticket ticket = stack.TakeTopPrizeTicket();
			int version3 = prizeTickets._version + 1;
			prizeTickets._version = version3;
			Ticket[] items = prizeTickets._items;
			if (prizeTickets._size >= items.Length)
			{
				((List<System.__Canon>)(object)prizeTickets).AddWithResize((System.__Canon)(object)ticket);
			}
			else
			{
				int size = prizeTickets._size + 1;
				prizeTickets._size = size;
				items[num] = ticket;
			}
			ticketStack = stack;
		}
		int num2 = 0;
		int num3 = 0;
		Ticket ticket2 = default;
		while (num3 < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if (ticket2.IsCodeTicket)
			{
				if (!IsHoldingTicket)
				{
					HoldUp(ticket2);
					num2++;
					num3 = num2;
				}
				else
				{
					HoldWaiting(ticket2);
					num2++;
					num3 = num2;
				}
			}
			else
			{
				prizeTickets.Add(ticket2);
				num2++;
				num3 = num2;
			}
		}
		RefreshStackCounter();
	}

	public PlayerHands()
	{
		RaycastHit[] array = new RaycastHit[64];
		nearAimHits = array;
		Collider[] array2 = new Collider[32];
		collidersInSendReach = array2;
		stackSendTargets = new List<TicketScanner>();
		cardsBeside = new List<PileTicket>();
		takenTickets = new List<Ticket>();
		fannedTickets = new List<Ticket>();
		waitingTickets = new List<Ticket>();
		base._002Ector();
	}
}
