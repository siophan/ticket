using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.SettingsService;
using GameScripts.Tickets;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.Tools;

public class ScratchTool : MonoBehaviour, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass121_0
	{
		public ScratchTool _003C_003E4__this;

		public Vector2 fromFoilPoint;

		public Vector2 toFoilPoint;

		internal void _003CTweenCursorAlong_003Eb__0(float progress)
		{
			//IL_0011: Expected Obj, but got VT
			//IL_002e: Expected Obj, but got I
			//IL_0090: Expected VT, but got F4
			object obj = toFoilPoint - fromFoilPoint;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Tools.ScratchTool+<>c__DisplayClass121_0)+24]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Tools.ScratchTool+<>c__DisplayClass121_0)+1C]");
			object obj2 = num - 0;
			ScratchTool scratchTool = _003C_003E4__this;
			float num2 = (float)obj * progress;
			float num3 = (float)obj2 * progress;
			float num4 = num2 + (float)fromFoilPoint;
			float num5 = num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Tools.ScratchTool+<>c__DisplayClass121_0)+1C]");
			float num6 = num5 + 0f;
			scratchTool.cursor = (Vector2)num4;
		}
	}

	private const float MillimetresPerBrushRadius = 2000f;

	private const int CuttingEdgeBrushCount = 12;

	private const float CuttingEdgeBrushRadiusPerSpacing = 0.75f;

	private Transform model;

	private Transform handGrip;

	private float hoverHeight = 0.008f;

	private float pressDuration = 0.08f;

	private float showDuration = 0.18f;

	private float roomFoilScale = 1f;

	private float clearingStrokeDuration;

	private float clearingStrokeWindUpDuration = 0.06f;

	private Vector2 clearingStrokeStart = (Vector2)1056964608;

	private Vector2 clearingStrokeEnd;

	private Transform cuttingEdgeStart;

	private Transform cuttingEdgeEnd;

	private float swipeMoveDuration;

	private readonly Vector2[] cutFoilPoints;

	private IInputService inputService;

	private ISettingsService settingsService;

	private ICameraService cameraService;

	private IUpgradesService upgradesService;

	private CameraForeground foreground;

	private ScratchConfig config;

	private ScratchSurface surface;

	private Ticket surfaceTicket;

	private Transform aim;

	private float aimBrushRadius;

	private Vector3 modelScale;

	private Vector2 cursor;

	private int scratchingStartFrame;

	private float contactBlend;

	private bool isCutting;

	private bool wasTouchpadTouched;

	private Tween press;

	private Tween visibility;

	private Sequence clearingStroke;

	private readonly ScratchSwipePlan swipePlan;

	private ScratchSurface swipePlanSurface;

	private int nextSwipeMove;

	private ScratchSwipePlan.Move swipingMove;

	private Vector2 swipeStart;

	private Tween swipe;

	private bool isSwipeClickHeld;

	private bool IsInContact__BackingField;

	private float RemovalRate__BackingField;

	private Action m_OnRaised;

	private Action m_OnPutAway;

	private Action m_OnCuttingStrokeStarted;

	private Action m_OnSwipeStarted;

	public Transform HandGrip => handGrip;

	public bool IsScratching => surface != null;

	public bool IsLedByAim => aim != null;

	public ScratchSurface Surface => surface;

	public bool IsInContact
	{
		get
		{
			return IsInContact__BackingField;
		}
		private set
		{
			IsInContact__BackingField = value;
		}
	}

	public float RemovalRate
	{
		get
		{
			return RemovalRate__BackingField;
		}
		private set
		{
			RemovalRate__BackingField = value;
		}
	}

	private bool IsClearing
	{
		get
		{
			bool flag = (nint)clearingStroke < 0;
			bool flag2 = clearingStroke == null;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
	}

	private bool IsSwiping
	{
		get
		{
			bool flag = (nint)swipe < 0;
			bool flag2 = swipe == null;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
	}

	private ScratchMode CurrentScratchMode
	{
		get
		{
			//IL_0073: Expected I4, but got Obj
			//IL_0049: Expected Obj, but got I4
			//IL_0060: Expected Obj, but got I4
			if (inputService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				if (settingsService != null)
				{
					object obj = default;
					bool flag = obj != null;
					object obj2 = 65;
					if (!flag)
					{
						obj2 = 13;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					ScratchMode result = default;
					return result;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (ScratchMode)ex;
		}
	}

	private bool IsSwipeModeOn
	{
		get
		{
			ScratchMode currentScratchMode = CurrentScratchMode;
			if (currentScratchMode == ScratchMode.Swipe && aim == null)
			{
				bool isClearingAtOneTouch = IsClearingAtOneTouch;
				return (byte)((isClearingAtOneTouch ? 1u : 0u) ^ 1u) != 0;
			}
			return false;
		}
	}

	private bool IsFollowingSwipeClicks
	{
		get
		{
			//IL_0085: Expected I4, but got Obj
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected Obj, but got Unknown
			if (IsSwipeModeOn)
			{
				if (inputService == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj == null)
				{
					object obj2 = wasTouchpadTouched - obj;
					return obj2 == null;
				}
			}
			return false;
		}
	}

	private bool IsButtonHeldOverReadyFoil
	{
		get
		{
			//IL_00e3: Expected I4, but got Obj
			if (CurrentScratchMode == ScratchMode.Hold)
			{
				if (inputService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj = default;
					if (obj == null)
					{
						goto IL_00cf;
					}
					bool flag = surfaceTicket != null;
					if (!flag)
					{
						return (byte)((flag ? 1u : 0u) ^ 1u) != 0;
					}
					Ticket ticket = surfaceTicket;
					if ((object)surfaceTicket != null)
					{
						bool flag2 = TweenExtensions.IsActive(ticket.bringUp);
						return (byte)((flag2 ? 1u : 0u) ^ 1u) != 0;
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			goto IL_00cf;
			IL_00cf:
			return false;
		}
	}

	private bool IsFoilMovingIntoPlace
	{
		get
		{
			//IL_0076: Expected I4, but got Obj
			bool flag = surfaceTicket != null;
			if (!flag)
			{
				return flag;
			}
			Ticket ticket = surfaceTicket;
			if ((object)surfaceTicket != null)
			{
				return TweenExtensions.IsActive(ticket.bringUp);
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private int BrushPasses
	{
		get
		{
			//IL_0045: Invalid comparison between F8 and I4
			//IL_0056: Expected I4, but got F8
			float brushStrength = BrushStrength;
			float num = 1f / brushStrength;
			float num2 = num - 0.001f;
			double num3 = Math.Ceiling(num2);
			bool flag = !(num3 < 1.0);
			int result = (int)num3;
			if (!flag)
			{
				result = 1;
			}
			return result;
		}
	}

	private bool IsBladeInHand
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

	private bool IsClearingAtOneTouch
	{
		get
		{
			//IL_0068: Expected I4, but got Obj
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj = default;
				if ((nint)obj <= 0)
				{
					return false;
				}
				bool flag = aim != null;
				return (byte)((flag ? 1u : 0u) ^ 1u) != 0;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private bool IsSurfaceGone
	{
		get
		{
			if ((object)surface == null)
			{
				return false;
			}
			bool flag = surface;
			return (byte)((flag ? 1u : 0u) ^ 1u) != 0;
		}
	}

	private float BrushRadius
	{
		get
		{
			//IL_008f: Expected I, but got Obj
			//IL_00c7: Expected Obj, but got I4
			//IL_00e5: Expected Obj, but got I
			//IL_00ee: Expected Obj, but got I4
			//IL_0176: Expected Obj, but got I
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Expected Obj, but got Unknown
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Expected Obj, but got Unknown
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Expected Obj, but got Unknown
			if (aim != null)
			{
				return aimBrushRadius;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			ScratchConfig scratchConfig = config;
			object obj = default;
			if (obj == null)
			{
				return scratchConfig.CoinBrushRadius__BackingField;
			}
			IUpgradesService upgradesService = this.upgradesService;
			nint num = (nint)upgradesService;
			float num2 = scratchConfig.CoinBrushRadius__BackingField * 2000f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r10_v1 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+126]");
			bool flag = (nint)0 >= (nint)0;
			object obj2 = 2;
			if (flag)
			{
				goto IL_0125;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r10_v1 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+90]");
			obj2 = 0;
			object obj3 = 0;
			while (true)
			{
				object obj4 = obj3 + obj3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r9_v5+v237 @ rax_v16*8]");
				if (0 == (nint)typeof(IUpgradesService))
				{
					break;
				}
				obj3++;
				object obj5 = obj3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r10_v1 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+126]");
				if ((nint)obj5 < 0)
				{
					continue;
				}
				goto IL_0125;
			}
			object obj6 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r9_v5+8+v294 @ rcx_v15*8]");
			object obj7 = (nint)0 + (nint)1;
			object obj8 = obj7 + 19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_0134;
			IL_0134:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v291 @ rax_v10] (should have been resolved before IL gen)");
			object obj11 = default;
			return (float)obj11 / 2000f;
			IL_0125:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0134;
		}
	}

	private float TicketBrushRadius
	{
		get
		{
			//IL_005a: Expected I, but got Obj
			//IL_0092: Expected Obj, but got I4
			//IL_00b0: Expected Obj, but got I
			//IL_00b9: Expected Obj, but got I4
			//IL_0141: Expected Obj, but got I
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Expected Obj, but got Unknown
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Expected Obj, but got Unknown
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Expected Obj, but got Unknown
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			ScratchConfig scratchConfig = config;
			object obj = default;
			if (obj == null)
			{
				return scratchConfig.CoinBrushRadius__BackingField;
			}
			IUpgradesService upgradesService = this.upgradesService;
			nint num = (nint)upgradesService;
			float num2 = scratchConfig.CoinBrushRadius__BackingField * 2000f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ r10_v1 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+126]");
			bool flag = (nint)0 >= (nint)0;
			object obj2 = 2;
			if (flag)
			{
				goto IL_00f0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ r10_v1 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+90]");
			obj2 = 0;
			object obj3 = 0;
			while (true)
			{
				object obj4 = obj3 + obj3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ r9_v5+v190 @ rax_v13*8]");
				if (0 == (nint)typeof(IUpgradesService))
				{
					break;
				}
				obj3++;
				object obj5 = obj3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ r10_v1 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+126]");
				if ((nint)obj5 < 0)
				{
					continue;
				}
				goto IL_00f0;
			}
			object obj6 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ r9_v5+8+v247 @ rcx_v12*8]");
			object obj7 = (nint)0 + (nint)1;
			object obj8 = obj7 + 19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_00ff;
			IL_00ff:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v244 @ rax_v7] (should have been resolved before IL gen)");
			object obj11 = default;
			return (float)obj11 / 2000f;
			IL_00f0:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00ff;
		}
	}

	private float BrushStrength
	{
		get
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			object obj = default;
			if (obj == null && !(aim != null))
			{
				ScratchConfig scratchConfig = config;
				return scratchConfig.CoinBrushStrength__BackingField;
			}
			ScratchConfig scratchConfig2 = config;
			return scratchConfig2.ToolBrushStrength__BackingField;
		}
	}

	private bool IsHerCoinInHand
	{
		get
		{
			//IL_0031: Expected I4, but got Obj
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				object obj = default;
				return obj == null;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public event Action OnRaised
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnRaised;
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
				bool flag3 = (object)obj == this.m_OnRaised;
				Delegate obj4;
				if ((object)obj == this.m_OnRaised)
				{
					this.m_OnRaised = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnRaised;
				}
				object obj5 = this + 312;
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
			Delegate obj = this.m_OnRaised;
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
				bool flag3 = (object)obj == this.m_OnRaised;
				Delegate obj4;
				if ((object)obj == this.m_OnRaised)
				{
					this.m_OnRaised = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnRaised;
				}
				object obj5 = this + 312;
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

	public event Action OnPutAway
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPutAway;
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
				bool flag3 = (object)obj == this.m_OnPutAway;
				Delegate obj4;
				if ((object)obj == this.m_OnPutAway)
				{
					this.m_OnPutAway = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPutAway;
				}
				object obj5 = this + 320;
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
			Delegate obj = this.m_OnPutAway;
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
				bool flag3 = (object)obj == this.m_OnPutAway;
				Delegate obj4;
				if ((object)obj == this.m_OnPutAway)
				{
					this.m_OnPutAway = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPutAway;
				}
				object obj5 = this + 320;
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

	public event Action OnCuttingStrokeStarted
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnCuttingStrokeStarted;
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
				bool flag3 = (object)obj == this.m_OnCuttingStrokeStarted;
				Delegate obj4;
				if ((object)obj == this.m_OnCuttingStrokeStarted)
				{
					this.m_OnCuttingStrokeStarted = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnCuttingStrokeStarted;
				}
				object obj5 = this + 328;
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
			Delegate obj = this.m_OnCuttingStrokeStarted;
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
				bool flag3 = (object)obj == this.m_OnCuttingStrokeStarted;
				Delegate obj4;
				if ((object)obj == this.m_OnCuttingStrokeStarted)
				{
					this.m_OnCuttingStrokeStarted = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnCuttingStrokeStarted;
				}
				object obj5 = this + 328;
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

	public event Action OnSwipeStarted
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSwipeStarted;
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
				bool flag3 = (object)obj == this.m_OnSwipeStarted;
				Delegate obj4;
				if ((object)obj == this.m_OnSwipeStarted)
				{
					this.m_OnSwipeStarted = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnSwipeStarted;
				}
				object obj5 = this + 336;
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
			Delegate obj = this.m_OnSwipeStarted;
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
				bool flag3 = (object)obj == this.m_OnSwipeStarted;
				Delegate obj4;
				if ((object)obj == this.m_OnSwipeStarted)
				{
					this.m_OnSwipeStarted = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnSwipeStarted;
				}
				object obj5 = this + 336;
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

	private void Construct(IInputService inputService, ICameraService cameraService, IUpgradesService upgradesService, IConfigsProvider configsProvider, ISettingsService settingsService)
	{
		this.inputService = inputService;
		ISettingsService settingsService2 = default;
		this.settingsService = settingsService2;
		this.cameraService = cameraService;
		this.upgradesService = upgradesService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		CameraAgent cameraAgent = default;
		CameraForeground cameraForeground = cameraAgent.Foreground;
		foreground = cameraForeground;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		ScratchConfig scratchConfig = default;
		config = scratchConfig;
	}

	private void Awake()
	{
		//IL_001e: Expected VT, but got F4
		Vector3 localScale = model.localScale;
		modelScale = (Vector3)localScale.x;
		_ = localScale.z;
		HideModelNow();
	}

	private void Update()
	{
		//IL_01c3: Expected I, but got Obj
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Expected Obj, but got Unknown
		//IL_0189: Expected I, but got Obj
		//IL_0375: Expected F4, but got I4
		//IL_02d2: Invalid comparison between I4 and F4
		if ((object)surface != null && !surface)
		{
			StopScratchingNow();
			return;
		}
		if (!(surface != null) || (nint)clearingStroke > 0)
		{
			return;
		}
		object obj2 = default;
		if ((nint)swipe <= 0 && !IsFollowingSwipeClicks)
		{
			if ((object)swipePlanSurface != null)
			{
				StopSwiping();
			}
			int frameCount = Time.frameCount;
			if (frameCount != scratchingStartFrame)
			{
				if (IsInContact__BackingField)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj = default;
					if (obj == null)
					{
						if ((wasTouchpadTouched ? 1 : 0) == (nint)obj)
						{
							ScratchMode currentScratchMode = CurrentScratchMode;
							IInputService inputService = this.inputService;
							bool flag = currentScratchMode != ScratchMode.Toggle;
							nint num = (nint)typeof(IInputService);
							if (!flag)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
								goto IL_03ea;
							}
						}
						else
						{
							IInputService inputService = this.inputService;
							nint num = (nint)typeof(IInputService);
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						object obj3 = default;
						obj2 = obj3 ^ 1;
						goto IL_03ea;
					}
				}
				else
				{
					TouchFoilOnRequest();
				}
			}
			goto IL_020d;
		}
		FollowSwipeClicks();
		return;
		IL_0411:
		float num2;
		RemovalRate__BackingField = num2;
		return;
		IL_020d:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		bool flag2 = default;
		wasTouchpadTouched = flag2;
		if (!IsScratching || (nint)clearingStroke > 0)
		{
			return;
		}
		if (aim == null)
		{
			MoveCursorByLookInput();
		}
		else
		{
			MoveCursorToAim();
		}
		if (IsInContact__BackingField)
		{
			float deltaTime = Time.deltaTime;
			if (0f < deltaTime)
			{
				float brushRadius = BrushRadius;
				float brushStrength = BrushStrength;
				Vector2 vector = default;
				float brushStrength2 = default;
				float num3 = surface.Scratch(vector, vector, brushRadius, brushStrength2);
				if (surface != null)
				{
					float deltaTime2 = Time.deltaTime;
					num2 = num3 / deltaTime2;
					goto IL_0411;
				}
			}
		}
		num2 = 0f;
		goto IL_0411;
		IL_03ea:
		if (obj2 != null && IsInContact__BackingField)
		{
			IsInContact__BackingField = false;
			TweenContact(0f);
		}
		goto IL_020d;
	}

	private void LateUpdate()
	{
		if (surface != null)
		{
			PlaceOnCursor();
			if (isCutting)
			{
				CutUnderEdge();
			}
		}
	}

	private void OnDisable()
	{
		StopScratchingNow();
	}

	public void StartScratching(ScratchSurface surface)
	{
		//IL_0037: Expected VT, but got I4
		//IL_00e5: Expected Obj, but got I
		//IL_0109: Expected VT, but got I
		if (surface.IsRevealed__BackingField)
		{
			return;
		}
		aim = null;
		cursor = (Vector2)1056964608;
		_ = 1056964608;
		Raise(surface);
		if (IsSwipeModeOn)
		{
			LayOutSwipes();
			ScratchSwipePlan scratchSwipePlan = swipePlan;
			List<ScratchSwipePlan.Move> moves = scratchSwipePlan.moves;
			if (nextSwipeMove < moves._size)
			{
				ScratchSwipePlan scratchSwipePlan2 = swipePlan;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rax_v13+10]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rax_v14+24]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rax_v14+20]");
				cursor = (Vector2)0;
			}
		}
	}

	public void StartScratchingAtAim(ScratchSurface surface, Transform aim, float brushRadius)
	{
		if (!surface.IsRevealed__BackingField)
		{
			this.aim = aim;
			aimBrushRadius = brushRadius;
			Raise(surface);
			MoveCursorToAim();
			IsInContact__BackingField = true;
			TweenContact(1f);
		}
	}

	private unsafe void Raise(ScratchSurface surface)
	{
		//IL_0198: Expected VT, but got Ref
		this.surface = surface;
		Ticket componentInParent = surface.GetComponentInParent<Ticket>();
		surfaceTicket = componentInParent;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		bool flag = default;
		wasTouchpadTouched = flag;
		Action value = PutAwayAfterReveal;
		surface.OnRevealed += value;
		int frameCount = Time.frameCount;
		scratchingStartFrame = frameCount;
		if (visibility != null)
		{
			TweenExtensions.Kill(visibility);
		}
		GameObject gameObject = model.gameObject;
		gameObject.SetActive(value: true);
		GameObject target = base.gameObject;
		foreground.Show(target, this);
		if (aim != null)
		{
		}
		Vector3 vector = default;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(model, (Vector3)(&vector), showDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject2 = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		visibility = tween;
		Action onRaised = this.m_OnRaised;
		if (this.m_OnRaised != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v321.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	public unsafe void StopScratching()
	{
		//IL_00f2: Expected I, but got Obj
		//IL_0102: Expected Obj, but got I
		//IL_0117: Expected VT, but got Ref
		if (surface != null)
		{
			if (clearingStroke != null)
			{
				TweenExtensions.Kill(clearingStroke);
			}
			clearingStroke = null;
			isCutting = false;
			RemovalRate__BackingField = 0f;
			StopSwiping();
			if (IsInContact__BackingField)
			{
				IsInContact__BackingField = false;
				TweenContact(0f);
			}
			ReleaseSurface();
			if (visibility != null)
			{
				TweenExtensions.Kill(visibility);
			}
			nint num = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v191 @ rax_v12 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj = 0;
			object obj2 = default;
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(model, (Vector3)(&obj2), showDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			GameObject gameObject = base.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
			TweenCallback tweenCallback = HideModelNow;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
			Tween tween = default;
			visibility = tween;
			Action onPutAway = this.m_OnPutAway;
			if (this.m_OnPutAway != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v101.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	private void PutAwayAfterReveal()
	{
		if ((nint)clearingStroke <= 0 && (nint)swipe <= 0)
		{
			StopScratching();
		}
	}

	private void ReleaseSurface()
	{
		Action value = PutAwayAfterReveal;
		surface.OnRevealed -= value;
		surface = null;
		surfaceTicket = null;
		aim = null;
		RemovalRate__BackingField = 0f;
	}

	private void StopScratchingNow()
	{
		if (clearingStroke != null)
		{
			TweenExtensions.Kill(clearingStroke);
		}
		clearingStroke = null;
		isCutting = false;
		RemovalRate__BackingField = 0f;
		if (swipe != null)
		{
			TweenExtensions.Kill(swipe);
		}
		swipe = null;
		isSwipeClickHeld = false;
		swipePlanSurface = null;
		RemovalRate__BackingField = 0f;
		if (press != null)
		{
			TweenExtensions.Kill(press);
		}
		IsInContact__BackingField = false;
		contactBlend = 0f;
		if ((object)surface != null)
		{
			ReleaseSurface();
		}
		HideModelNow();
	}

	private void FollowPrimaryAction()
	{
		//IL_00e7: Expected I, but got Obj
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected Obj, but got Unknown
		//IL_00ad: Expected I, but got Obj
		int frameCount = Time.frameCount;
		object obj2 = default;
		if (frameCount != scratchingStartFrame)
		{
			if (IsInContact__BackingField)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj == null)
				{
					if ((wasTouchpadTouched ? 1 : 0) == (nint)obj)
					{
						ScratchMode currentScratchMode = CurrentScratchMode;
						IInputService inputService = this.inputService;
						bool flag = currentScratchMode != ScratchMode.Toggle;
						nint num = (nint)typeof(IInputService);
						if (!flag)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							goto IL_018a;
						}
					}
					else
					{
						IInputService inputService = this.inputService;
						nint num = (nint)typeof(IInputService);
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj3 = default;
					obj2 = obj3 ^ 1;
					goto IL_018a;
				}
			}
			else
			{
				TouchFoilOnRequest();
			}
		}
		goto IL_0131;
		IL_0131:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		bool flag2 = default;
		wasTouchpadTouched = flag2;
		return;
		IL_018a:
		if (obj2 != null && IsInContact__BackingField)
		{
			IsInContact__BackingField = false;
			TweenContact(0f);
		}
		goto IL_0131;
	}

	private void FollowContactRequest()
	{
		//IL_00e2: Expected I, but got Obj
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected Obj, but got Unknown
		//IL_00a8: Expected I, but got Obj
		object obj2 = default;
		if (IsInContact__BackingField)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null)
			{
				return;
			}
			if ((wasTouchpadTouched ? 1 : 0) == (nint)obj)
			{
				ScratchMode currentScratchMode = CurrentScratchMode;
				IInputService inputService = this.inputService;
				bool flag = currentScratchMode != ScratchMode.Toggle;
				nint num = (nint)typeof(IInputService);
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					goto IL_0142;
				}
			}
			else
			{
				IInputService inputService = this.inputService;
				nint num = (nint)typeof(IInputService);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj3 = default;
			obj2 = obj3 ^ 1;
			goto IL_0142;
		}
		TouchFoilOnRequest();
		return;
		IL_0142:
		if (obj2 != null && IsInContact__BackingField)
		{
			IsInContact__BackingField = false;
			TweenContact(0f);
		}
	}

	private void TouchFoilOnRequest()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj2 = default;
			if (obj2 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj3 = default;
				if (obj3 == null)
				{
					if (CurrentScratchMode != ScratchMode.Hold)
					{
						return;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj4 = default;
					if (obj4 == null)
					{
						return;
					}
					if (surfaceTicket != null)
					{
						Ticket ticket = surfaceTicket;
						if (TweenExtensions.IsActive(ticket.bringUp))
						{
							return;
						}
					}
				}
				if (!IsClearingAtOneTouch)
				{
					IsInContact__BackingField = true;
					Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 252 Invalid \"Jump target not found in method: 0x180652E60\"");
				}
				return;
			}
		}
		if (!IsClearingAtOneTouch)
		{
			IsInContact__BackingField = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 279 Invalid \"Jump target not found in method: 0x180652E60\"");
		}
		ClearWholeFoil();
	}

	private void TouchFoil()
	{
		if (!IsClearingAtOneTouch)
		{
			IsInContact__BackingField = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 25 Invalid \"Jump target not found in method: 0x180652E60\"");
		}
		ClearWholeFoil();
	}

	private bool IsContactReleased()
	{
		//IL_0115: Expected I4, but got Obj
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected I4, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected I4, but got Unknown
		if (inputService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null)
			{
				return false;
			}
			if ((wasTouchpadTouched ? 1 : 0) == (nint)obj)
			{
				ScratchMode currentScratchMode = CurrentScratchMode;
				if (inputService != null)
				{
					if (currentScratchMode == ScratchMode.Toggle)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						bool result = default;
						return result;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj2 = default;
					return (byte)(obj2 ^ 1) != 0;
				}
			}
			else if (inputService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj3 = default;
				return (byte)(obj3 ^ 1) != 0;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void StartContact()
	{
		IsInContact__BackingField = true;
		TweenContact(1f);
	}

	private void EndContact()
	{
		if (IsInContact__BackingField)
		{
			IsInContact__BackingField = false;
			TweenContact(0f);
		}
	}

	private void ClearWholeFoil()
	{
		//IL_0149: Invalid comparison between I4 and F4
		if (0f < clearingStrokeDuration)
		{
			IsInContact__BackingField = true;
			TweenContact(1f);
			Sequence s = DOTween.Sequence();
			Vector2 vector = default;
			Tween t = TweenCursorAlong(vector, vector, clearingStrokeWindUpDuration);
			Sequence s2 = TweenSettingsExtensions.Append(s, t);
			TweenCallback callback = StartCutting;
			Sequence s3 = TweenSettingsExtensions.AppendCallback(s2, callback);
			Tween t2 = TweenCursorAlong(vector, vector, clearingStrokeDuration);
			Sequence sequence = TweenSettingsExtensions.Append(s3, t2);
			TweenCallback tweenCallback = FinishClearingStroke;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
			GameObject gameObject = base.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
			Sequence sequence2 = default;
			clearingStroke = sequence2;
		}
		else
		{
			Action onCuttingStrokeStarted = this.m_OnCuttingStrokeStarted;
			if (this.m_OnCuttingStrokeStarted != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v50.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			surface.Reveal();
		}
	}

	private Tween TweenCursorAlong(Vector2 fromFoilPoint, Vector2 toFoilPoint, float duration)
	{
		_003C_003Ec__DisplayClass121_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass121_0();
		if (CS_0024_003C_003E8__locals8 != null)
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			CS_0024_003C_003E8__locals8.fromFoilPoint = fromFoilPoint;
			CS_0024_003C_003E8__locals8.toFoilPoint = toFoilPoint;
			TweenCallback<float> onVirtualUpdate = (float progress) =>
			{
				//IL_0011: Expected Obj, but got VT
				//IL_002e: Expected Obj, but got I
				//IL_0090: Expected VT, but got F4
				object obj = CS_0024_003C_003E8__locals8.toFoilPoint - CS_0024_003C_003E8__locals8.fromFoilPoint;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Tools.ScratchTool+<>c__DisplayClass121_0)+24]");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Tools.ScratchTool+<>c__DisplayClass121_0)+1C]");
				object obj2 = num - 0;
				ScratchTool scratchTool = CS_0024_003C_003E8__locals8._003C_003E4__this;
				float num2 = (float)obj * progress;
				float num3 = (float)obj2 * progress;
				float num4 = num2 + (float)CS_0024_003C_003E8__locals8.fromFoilPoint;
				float num5 = num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Tools.ScratchTool+<>c__DisplayClass121_0)+1C]");
				float num6 = num5 + 0f;
				scratchTool.cursor = (Vector2)num4;
			};
			Tweener tweener = DOVirtual.Float(0f, 1f, duration, onVirtualUpdate);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			Tween result = default;
			return result;
		}
		return (Tween)(object)new NullReferenceException();
	}

	private void StartCutting()
	{
		//IL_000f: Expected Obj, but got I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		PlaceOnCursor();
		object obj = 32;
		int num = 0;
		do
		{
			Vector2[] array = cutFoilPoints;
			Vector2 cuttingEdgeFoilPoint = GetCuttingEdgeFoilPoint(num);
			num++;
			obj += 8;
		}
		while (num < 12);
		Action onCuttingStrokeStarted = this.m_OnCuttingStrokeStarted;
		isCutting = true;
		if (this.m_OnCuttingStrokeStarted != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v111.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private void CutUnderEdge()
	{
		//IL_0012: Invalid comparison between I4 and F4
		//IL_01d7: Expected I, but got Obj
		//IL_00de: Expected Obj, but got I4
		//IL_00e7: Expected F4, but got I4
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected Obj, but got Unknown
		float deltaTime = Time.deltaTime;
		if (0f < deltaTime)
		{
			Vector3 position = cuttingEdgeStart.position;
			Vector3 position2 = cuttingEdgeEnd.position;
			float num = position.x - position2.x;
			object obj2 = default;
			object obj3 = default;
			object obj = obj2 - obj3;
			nint num2 = (nint)typeof(Math);
			float num3 = num * num;
			object obj4 = obj * obj;
			float num4 = position.z - position2.z;
			float num5 = num3 + (float)obj4;
			float num6 = num4 * num4;
			float num7 = num5 + num6;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm7\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v334 @ rcx_v7 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm7\"");
			}
			else
			{
				double num8 = Math.Sqrt(num7);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm7,xmm0\"");
			float num9 = 0f * 0.75f;
			float brushRadius = num9 / 11f;
			int num10 = 0;
			object obj5 = 32;
			float num11 = 0f;
			Vector2 fromFoilPoint = default;
			float brushStrength = default;
			do
			{
				Vector2 cuttingEdgeFoilPoint = GetCuttingEdgeFoilPoint(num10);
				float num12 = surface.Scratch(fromFoilPoint, cuttingEdgeFoilPoint, brushRadius, brushStrength);
				Vector2[] array = cutFoilPoints;
				num11 += num12;
				num10++;
				obj5 += 8;
			}
			while (num10 < 12);
			float deltaTime2 = Time.deltaTime;
			float num13 = num11 / deltaTime2;
			RemovalRate__BackingField = num13;
		}
		else
		{
			RemovalRate__BackingField = 0f;
		}
	}

	private unsafe Vector2 GetCuttingEdgeFoilPoint(int brushIndex)
	{
		//IL_00fa: Expected VT, but got Obj
		//IL_0080: Invalid comparison between I4 and F4
		//IL_00e3: Expected VT, but got Ref
		ScratchSurface scratchSurface = surface;
		if ((object)cuttingEdgeStart != null)
		{
			Vector3 position = cuttingEdgeStart.position;
			if ((object)cuttingEdgeEnd != null)
			{
				Vector3 position2 = cuttingEdgeEnd.position;
				float num = (float)brushIndex / 11f;
				if (((!(0f > num) && 1f > num) || (object)surface != null) && (object)scratchSurface.foilArea != null)
				{
					float num2 = default;
					Vector3 vector = scratchSurface.foilArea.InverseTransformPoint((Vector3)(&num2));
					Vector2 result = default;
					return result;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	private void FinishClearingStroke()
	{
		PlaceOnCursor();
		CutUnderEdge();
		clearingStroke = null;
		ScratchSurface scratchSurface = surface;
		isCutting = false;
		if (!scratchSurface.IsRevealed__BackingField)
		{
			scratchSurface.Reveal();
		}
		else
		{
			StopScratching();
		}
	}

	private void StopClearingStroke()
	{
		if (clearingStroke != null)
		{
			TweenExtensions.Kill(clearingStroke);
		}
		clearingStroke = null;
		isCutting = false;
		RemovalRate__BackingField = 0f;
	}

	private void FollowSwipeClicks()
	{
		//IL_01cf: Expected Obj, but got I4
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected I4, but got Unknown
		if (swipePlanSurface != surface)
		{
			LayOutSwipes();
		}
		if ((nint)swipe <= 0)
		{
			RemovalRate__BackingField = 0f;
		}
		else
		{
			ScratchSurface scratchSurface = surface;
			Tween tween = swipe;
			tween.timeScale = scratchSurface.ToolSpeed__BackingField;
		}
		if (IsSwipeModeOn)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj == null && (wasTouchpadTouched ? 1 : 0) == (nint)obj)
			{
				int frameCount = Time.frameCount;
				if (frameCount == scratchingStartFrame)
				{
					return;
				}
				ScratchSurface scratchSurface2 = surface;
				if (scratchSurface2.IsRevealed__BackingField)
				{
					return;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj2 = default;
				if (obj2 != null)
				{
					if ((nint)swipe <= 0)
					{
						StartNextSwipe();
						return;
					}
					ScratchSwipePlan scratchSwipePlan = swipePlan;
					List<ScratchSwipePlan.Move> moves = scratchSwipePlan.moves;
					object obj3 = nextSwipeMove - moves._size;
					int num = nextSwipeMove ^ moves._size;
					int num2 = nextSwipeMove ^ obj3;
					int num3 = num & num2;
					bool flag = num3 < 0;
					bool flag2 = (nint)obj3 < 0;
					bool flag3 = flag2 != flag;
					isSwipeClickHeld = flag3;
				}
				return;
			}
		}
		isSwipeClickHeld = false;
	}

	private void LayOutSwipes()
	{
		//IL_00b9: Invalid comparison between F8 and I4
		//IL_00ca: Expected I4, but got F8
		ScratchSurface scratchSurface = surface;
		Vector3 lossyScale = scratchSurface.foilArea.lossyScale;
		Vector3 lossyScale2 = scratchSurface.foilArea.lossyScale;
		float brushRadius = BrushRadius;
		float brushStrength = BrushStrength;
		float num = 1f / brushStrength;
		float num2 = num - 0.001f;
		double num3 = Math.Ceiling(num2);
		bool flag = !(num3 < 1.0);
		int passes = (int)num3;
		if (!flag)
		{
			passes = 1;
		}
		float bandWidth = brushRadius + brushRadius;
		Vector2 vector = default;
		float edgeOvershoot = default;
		float turnShare = default;
		swipePlan.Build(vector, bandWidth, passes, edgeOvershoot, turnShare);
		swipePlanSurface = surface;
		ScratchSwipePlan scratchSwipePlan = swipePlan;
		List<ScratchSwipePlan.Move> moves = scratchSwipePlan.moves;
		int num4 = 0;
		int num5 = 0;
		while (true)
		{
			List<ScratchSwipePlan.Move> moves2 = scratchSwipePlan.moves;
			if (num4 < moves._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,dword ptr [rax+20h]\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,dword ptr [rdi+24h]\"");
				float uncoveredShare = surface.GetUncoveredShare(vector, vector);
				if (uncoveredShare < 0.95f)
				{
					break;
				}
				moves = scratchSwipePlan.moves;
				num5++;
				num4 = num5;
				continue;
			}
			num5 = moves2._size;
			break;
		}
		nextSwipeMove = num5;
	}

	private void WaitAtNextSwipe()
	{
		//IL_0070: Expected Obj, but got I
		//IL_0087: Expected VT, but got I
		ScratchSwipePlan scratchSwipePlan = swipePlan;
		List<ScratchSwipePlan.Move> moves = scratchSwipePlan.moves;
		if (nextSwipeMove < moves._size)
		{
			ScratchSwipePlan scratchSwipePlan2 = swipePlan;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rax_v9+10]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ rax_v10+20]");
			cursor = (Vector2)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ rax_v10+24]");
			_ = 0;
		}
	}

	private void StartNextSwipe()
	{
		ScratchSwipePlan scratchSwipePlan = swipePlan;
		List<ScratchSwipePlan.Move> moves = scratchSwipePlan.moves;
		if (nextSwipeMove < moves._size)
		{
			ScratchSwipePlan scratchSwipePlan2 = swipePlan;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			ScratchSwipePlan.Move move = default;
			swipingMove = move;
			int num = nextSwipeMove + 1;
			nextSwipeMove = num;
			swipeStart = cursor;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Tools.ScratchTool)+D4]");
			_ = 0;
			if (!IsInContact__BackingField)
			{
				IsInContact__BackingField = true;
				TweenContact(1f);
			}
			TweenCallback<float> onVirtualUpdate = SwipeAlong;
			Tweener tweener = DOVirtual.Float(0f, 1f, swipeMoveDuration, onVirtualUpdate);
			ScratchConfig scratchConfig = config;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			TweenCallback tweenCallback = FinishSwipe;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
			GameObject gameObject = base.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
			Tween tween = default;
			swipe = tween;
			Action onSwipeStarted = this.m_OnSwipeStarted;
			if (this.m_OnSwipeStarted != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v150.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	private void SwipeAlong(float share)
	{
		//IL_00ac: Invalid comparison between F4 and I4
		//IL_00e9: Expected F4, but got I4
		if ((object)surface == null || (bool)surface)
		{
			Vector2 vector = default;
			Vector2 toFoilPoint = (cursor = swipingMove.GetPointAlong(share, vector));
			float brushRadius = BrushRadius;
			float brushStrength = BrushStrength;
			float brushStrength2 = default;
			float num = surface.Scratch(vector, toFoilPoint, brushRadius, brushStrength2);
			float deltaTime = Time.deltaTime;
			float num2;
			if (deltaTime > 0f)
			{
				float deltaTime2 = Time.deltaTime;
				num2 = num / deltaTime2;
			}
			else
			{
				num2 = 0f;
			}
			RemovalRate__BackingField = num2;
		}
	}

	private void FinishSwipe()
	{
		swipe = null;
		RemovalRate__BackingField = 0f;
		if ((object)surface != null && !surface)
		{
			return;
		}
		ScratchSurface scratchSurface = surface;
		if (!scratchSurface.IsRevealed__BackingField)
		{
			ScratchSwipePlan scratchSwipePlan = swipePlan;
			List<ScratchSwipePlan.Move> moves = scratchSwipePlan.moves;
			if (nextSwipeMove < moves._size)
			{
				if (isSwipeClickHeld)
				{
					isSwipeClickHeld = false;
					StartNextSwipe();
				}
			}
			else
			{
				surface.Reveal();
			}
		}
		else
		{
			StopScratching();
		}
	}

	private void StopSwiping()
	{
		if (swipe != null)
		{
			TweenExtensions.Kill(swipe);
		}
		swipe = null;
		isSwipeClickHeld = false;
		swipePlanSurface = null;
		RemovalRate__BackingField = 0f;
	}

	private void MoveCursorAndScratch()
	{
		//IL_006a: Invalid comparison between I4 and F4
		//IL_010d: Expected F4, but got I4
		if (aim == null)
		{
			MoveCursorByLookInput();
		}
		else
		{
			MoveCursorToAim();
		}
		if (IsInContact__BackingField)
		{
			float deltaTime = Time.deltaTime;
			if (0f < deltaTime)
			{
				float brushRadius = BrushRadius;
				float brushStrength = BrushStrength;
				Vector2 vector = default;
				float brushStrength2 = default;
				float num = surface.Scratch(vector, vector, brushRadius, brushStrength2);
				float num2;
				if (surface != null)
				{
					float deltaTime2 = Time.deltaTime;
					num2 = num / deltaTime2;
				}
				else
				{
					num2 = 0f;
				}
				RemovalRate__BackingField = num2;
				return;
			}
		}
		RemovalRate__BackingField = 0f;
	}

	private unsafe void MoveCursorByLookInput()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_0179: Expected I, but got Obj
		//IL_01b1: Expected Obj, but got I
		//IL_02a9: Expected Obj, but got F4
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Expected Obj, but got Unknown
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Expected Obj, but got Unknown
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected Obj, but got Unknown
		//IL_0301: Expected Obj, but got F4
		//IL_032d: Invalid comparison between F4 and I4
		//IL_03a9: Expected VT, but got Ref
		//IL_03ee: Expected VT, but got Ref
		//IL_0439: Expected VT, but got Ref
		//IL_04c7: Invalid comparison between F4 and I
		//IL_056e: Expected F4, but got I4
		//IL_04b1: Expected F4, but got I4
		//IL_0586: Expected VT, but got F4
		//IL_04f7: Expected F4, but got I
		//IL_050d: Invalid comparison between F4 and I
		//IL_053d: Expected F4, but got I
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		ScratchConfig scratchConfig = config;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+77]");
		object obj3 = 0 * scratchConfig.CursorSensitivity__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+7B]");
		object obj4 = 0 * scratchConfig.CursorSensitivity__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		ScratchConfig scratchConfig2 = config;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+77]");
		object obj5 = 0 * scratchConfig2.CursorTouchpadSensitivity__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+7B]");
		object obj6 = 0 * scratchConfig2.CursorTouchpadSensitivity__BackingField;
		object obj7 = obj5 + obj3;
		object obj8 = obj6 + obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		ScratchConfig scratchConfig3 = config;
		float deltaTime = Time.deltaTime;
		ScratchSurface scratchSurface = surface;
		float num = deltaTime * scratchConfig3.CursorStickSpeed__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+77]");
		float num2 = 0f * num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+7B]");
		float num3 = 0f * num;
		float num4 = num2 + (float)obj7;
		float num5 = num3 + (float)obj8;
		nint num6 = (nint)typeof(Vector2);
		float num7 = num4 * scratchSurface.ToolSpeed__BackingField;
		float num8 = num5 * scratchSurface.ToolSpeed__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ rax_v12 (Il2CppClass<UnityEngine.Vector2>)+98]");
		object obj9 = 0;
		float num9 = num8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v162 @ rcx_v7+4]");
		float num10 = num9 - 0f;
		float num11 = num7 - (float)obj9;
		float num12 = num10 * num10;
		float num13 = num11 * num11;
		float num14 = num13 + num12;
		if (9.9999994E-11f > num14)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		CameraAgent cameraAgent = default;
		Camera camera = cameraAgent.Camera;
		Transform transform = camera.transform;
		Vector3 forward = transform.forward;
		ScratchSurface scratchSurface2 = surface;
		_ = forward.x;
		Vector3 forward2 = scratchSurface2.foilArea.forward;
		_ = forward2.x;
		object obj10 = forward2.x ^ -0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1-59]");
		object obj11 = obj10 * 0;
		object obj13 = default;
		object obj12 = obj13 ^ -0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1-55]");
		object obj14 = obj12 * 0;
		object obj15 = obj14 + obj11;
		object obj16 = forward2.z ^ -0f;
		float num15 = (float)obj16 * forward.z;
		float num16 = (float)obj15 + num15;
		if (!(num16 < 0f))
		{
			return;
		}
		ScratchSurface scratchSurface3 = surface;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Tools.ScratchTool)+D4]");
		float y = 0f - 0.5f;
		float x = (float)cursor - 0.5f;
		float z = default;
		Vector3 vector = scratchSurface3.foilArea.TransformPoint(x, y, z);
		Vector3 position = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 89));
		_ = vector.x;
		_ = vector.z;
		Vector3 vector2 = camera.WorldToScreenPoint(position);
		int pixelHeight = camera.pixelHeight;
		Vector3 pos = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 89));
		_ = vector2.x;
		_ = vector2.z;
		Ray ray = camera.ScreenPointToRay(pos);
		ref Vector2 foilPoint = ref System.Runtime.CompilerServices.Unsafe.As<object, Vector2>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 103));
		Ray ray2 = (Ray)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 41));
		_ = ray.m_Origin;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ rax_v25 (UnityEngine.Ray)+10]");
		_ = 0;
		if (!surface.TryGetFoilPoint(ray2, out foilPoint))
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+67]");
		float num17;
		if ((nint)0 > (nint)0)
		{
			num17 = 0f;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+67]");
			bool flag = !(1f > 0f);
			num17 = 1f;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+67]");
				num17 = 0f;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+6B]");
		bool flag2 = (nint)0 > (nint)0;
		float num18 = 0f;
		if (!flag2)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+6B]");
			bool flag3 = !(1f > 0f);
			num18 = 1f;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rbp_v1+6B]");
				num18 = 0f;
			}
		}
		cursor = (Vector2)num17;
	}

	private unsafe void MoveCursorToAim()
	{
		//IL_006d: Expected VT, but got Ref
		//IL_0093: Invalid comparison between I4 and VT
		//IL_00c1: Invalid comparison between F4 and VT
		//IL_012e: Invalid comparison between I4 and F4
		//IL_013d: Expected F4, but got I4
		//IL_00b3: Expected F4, but got I4
		//IL_0155: Expected VT, but got F4
		//IL_00e9: Expected F4, but got VT
		Vector3 position = aim.position;
		Vector3 forward = aim.forward;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		if (!(forward.x > 1E-05f))
		{
		}
		float num = default;
		if (!surface.TryGetFoilPoint((Ray)(&num), out var foilPoint))
		{
			return;
		}
		float num2;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0) > System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref foilPoint))
		{
			num2 = 0f;
		}
		else
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) <= System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref foilPoint);
			num2 = 1f;
			if (!flag)
			{
				num2 = (float)foilPoint;
			}
		}
		float num3 = default;
		bool flag2 = 0f > num3;
		float num4 = 0f;
		if (!flag2)
		{
			bool flag3 = !(1f > num3);
			num4 = 1f;
			if (!flag3)
			{
				num4 = num3;
			}
		}
		cursor = (Vector2)num2;
	}

	private unsafe void PlaceOnCursor()
	{
		//IL_00d9: Expected VT, but got Ref
		//IL_00d9: Expected VT, but got Ref
		ScratchSurface scratchSurface = surface;
		Vector3 forward = scratchSurface.foilArea.forward;
		Transform transform = base.transform;
		ScratchSurface scratchSurface2 = surface;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Tools.ScratchTool)+D4]");
		float y = 0f - 0.5f;
		float x = (float)cursor - 0.5f;
		float z = default;
		Vector3 vector = scratchSurface2.foilArea.TransformPoint(x, y, z);
		ScratchSurface scratchSurface3 = surface;
		Quaternion rotation = scratchSurface3.foilArea.rotation;
		float num = default;
		float num2 = default;
		transform.SetPositionAndRotation((Vector3)(&num), (Quaternion)(&num2));
	}

	private void TweenContact(float targetContactBlend)
	{
		if (press != null)
		{
			TweenExtensions.Kill(press);
		}
		DOGetter<float> getter = () => contactBlend;
		DOSetter<float> setter = (float value) =>
		{
			contactBlend = value;
		};
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(getter, setter, targetContactBlend, pressDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		press = tween;
	}

	public unsafe void ShowInHand()
	{
		//IL_006a: Expected VT, but got Ref
		if (visibility != null)
		{
			TweenExtensions.Kill(visibility);
		}
		GameObject gameObject = model.gameObject;
		gameObject.SetActive(value: true);
		object obj = default;
		model.localScale = (Vector3)(&obj);
		GameObject target = base.gameObject;
		foreground.Show(target, this);
	}

	public void HideFromHand()
	{
		if (surface == null)
		{
			HideModelNow();
		}
	}

	private unsafe void ShowModel()
	{
		//IL_00e2: Expected VT, but got Ref
		if (visibility != null)
		{
			TweenExtensions.Kill(visibility);
		}
		GameObject gameObject = model.gameObject;
		gameObject.SetActive(value: true);
		GameObject target = base.gameObject;
		foreground.Show(target, this);
		if (aim != null)
		{
		}
		Vector3 vector = default;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(model, (Vector3)(&vector), showDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject2 = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		visibility = tween;
	}

	private unsafe void HideModel()
	{
		//IL_002f: Expected VT, but got Ref
		if (visibility != null)
		{
			TweenExtensions.Kill(visibility);
		}
		object obj = default;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(model, (Vector3)(&obj), showDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		TweenCallback tweenCallback = HideModelNow;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		Tween tween = default;
		visibility = tween;
	}

	private unsafe void HideModelNow()
	{
		//IL_0029: Expected VT, but got Ref
		if (visibility != null)
		{
			TweenExtensions.Kill(visibility);
		}
		object obj = default;
		model.localScale = (Vector3)(&obj);
		GameObject gameObject = model.gameObject;
		gameObject.SetActive(value: false);
		if ((bool)foreground)
		{
			GameObject target = base.gameObject;
			foreground.Hide(target, this);
		}
	}

	public ScratchTool()
	{
		//IL_006b: Expected VT, but got I4
		//IL_007c: Expected VT, but got I4
		_ = 1065353216;
		clearingStrokeEnd = (Vector2)1056964608;
		swipeMoveDuration = 0.4f;
		Vector2[] array = new Vector2[12];
		cutFoilPoints = array;
		ScratchSwipePlan scratchSwipePlan = new ScratchSwipePlan();
		List<ScratchSwipePlan.Move> moves = new List<ScratchSwipePlan.Move>();
		scratchSwipePlan.moves = moves;
		scratchSwipePlan._002Ector();
		swipePlan = scratchSwipePlan;
		base._002Ector();
	}

	private float _003CTweenContact_003Eb__138_0()
	{
		return contactBlend;
	}

	private void _003CTweenContact_003Eb__138_1(float value)
	{
		contactBlend = value;
	}
}
