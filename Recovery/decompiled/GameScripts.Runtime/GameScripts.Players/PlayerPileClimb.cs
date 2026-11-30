using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketPiles;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerPileClimb : MonoBehaviour, IInjectable
{
	private const float SlopeReadDistance = 0.75f;

	private const float SlopeReadHeight = 3f;

	private const float MinPushIntoStep = 0.5f;

	private static readonly RaycastHit[] SlopeHits;

	private CharacterController characterController;

	private IUpgradesService upgradesService;

	private PlayerConfig config;

	private UpgradesConfig upgradesConfig;

	private int stepTouchFrame = -1;

	private Vector3 stepNormal;

	private CharacterController CharacterController
	{
		get
		{
			if ((bool)characterController)
			{
				return characterController;
			}
			return characterController = GetComponent<CharacterController>();
		}
	}

	private float ClimbSlope
	{
		get
		{
			//IL_006e: Expected F4, but got I4
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			int num = default;
			if (num > 0)
			{
				UpgradeConfig upgradeConfig = upgradesConfig.GetConfig(UpgradeId.JumpHeight);
				UpgradeRankConfig rank = upgradeConfig.GetRank(num);
				return rank.ClimbSlope__BackingField;
			}
			return 0f;
		}
	}

	private void Construct(IUpgradesService upgradesService, IConfigsProvider configsProvider)
	{
		this.upgradesService = upgradesService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		PlayerConfig playerConfig = default;
		config = playerConfig;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		UpgradesConfig upgradesConfig = default;
		this.upgradesConfig = upgradesConfig;
	}

	public unsafe bool CanClimbInto(Vector3 horizontalVelocity)
	{
		//IL_0017: Expected Obj, but got I4
		//IL_02ec: Expected I4, but got Obj
		//IL_0188: Expected F4, but got I4
		//IL_031e: Invalid comparison between I4 and F4
		//IL_01cf: Expected Obj, but got I4
		//IL_01e9: Expected Obj, but got I4
		//IL_025a: Expected I, but got Obj
		//IL_026a: Expected Obj, but got I
		//IL_027a: Expected F4, but got I
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Expected Obj, but got Unknown
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Expected Obj, but got Unknown
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Expected Obj, but got Unknown
		//IL_0295: Expected VT, but got Ref
		int frameCount = Time.frameCount;
		object obj = frameCount - 1;
		float num7;
		if (stepTouchFrame >= (nint)obj)
		{
			float num = horizontalVelocity.x * horizontalVelocity.x;
			float num2 = horizontalVelocity.y * horizontalVelocity.y;
			float num3 = horizontalVelocity.z * horizontalVelocity.z;
			float num4 = num + num2;
			float num5 = num4 + num3;
			if (!(0.01f > num5))
			{
				IUpgradesService upgradesService = this.upgradesService;
				if (this.upgradesService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					int num6 = default;
					if (num6 <= 0)
					{
						num7 = 0f;
						goto IL_0315;
					}
					if ((object)upgradesConfig != null)
					{
						UpgradeConfig upgradeConfig = upgradesConfig.GetConfig(UpgradeId.JumpHeight);
						if (upgradeConfig != null)
						{
							UpgradeRankConfig rank = upgradeConfig.GetRank(num6);
							if (rank != null)
							{
								num7 = rank.ClimbSlope__BackingField;
								upgradesService = null;
								goto IL_0315;
							}
						}
					}
				}
				goto IL_02de;
			}
		}
		goto IL_02d0;
		IL_02de:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_02d0:
		return false;
		IL_0315:
		if (0f < num7)
		{
			CharacterController characterController = CharacterController;
			if ((object)characterController == null)
			{
				goto IL_02de;
			}
			CollisionFlags collisionFlags = characterController.collisionFlags;
			object obj2 = collisionFlags & CollisionFlags.Above;
			bool flag = obj2 == null;
			object obj3 = !flag;
			if (obj3 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
				object obj4;
				object obj5 = default;
				float num9;
				if (0.01f > 1E-05f)
				{
					float num8 = horizontalVelocity.z / 0.01f;
					obj4 = obj5;
					num9 = num8;
				}
				else
				{
					nint num10 = (nint)typeof(Vector3);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v410 @ rax_v17 (Il2CppClass<UnityEngine.Vector3>)+98]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v411 @ rcx_v13+8]");
					num9 = 0f;
					obj4 = obj6;
				}
				object obj7 = stepNormal ^ -0f;
				object obj8 = obj7 * obj4;
				object obj9 = obj5 ^ -0f;
				object obj11 = default;
				object obj10 = obj9 * obj11;
				object obj12 = obj10 + obj8;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Players.PlayerPileClimb)+4C]");
				object obj13 = 0 ^ -0f;
				float num11 = (float)obj13 * num9;
				float num12 = (float)obj12 + num11;
				if (!(0.5f > num12) && TryReadSlopeAhead((Vector3)(&obj4), out var slope))
				{
					bool flag2 = num7 < slope;
					return !flag2;
				}
			}
		}
		goto IL_02d0;
	}

	private unsafe bool TryReadSlopeAhead(Vector3 direction, out float slope)
	{
		//IL_0045: Expected I4, but got VT
		//IL_0045: Expected VT, but got Ref
		//IL_0065: Expected I, but got Obj
		//IL_03ce: Expected Obj, but got I
		//IL_0088: Expected VT, but got Ref
		//IL_0088: Expected VT, but got Ref
		//IL_00ba: Expected I, but got Obj
		//IL_00c8: Expected Obj, but got I4
		//IL_00eb: Expected Obj, but got I4
		//IL_00f4: Expected Obj, but got I4
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Expected Obj, but got Unknown
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Expected Obj, but got Unknown
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Expected Obj, but got Unknown
		//IL_0116: Expected Obj, but got I4
		//IL_03e9: Expected I4, but got Obj
		//IL_021e: Expected Obj, but got I
		//IL_016d: Expected Obj, but got I
		//IL_019e: Expected Obj, but got I
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected Obj, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Expected Obj, but got Unknown
		//IL_0296: Expected VT, but got Obj
		//IL_029f: Expected Ref, but got VT
		//IL_02e0: Expected I, but got Obj
		//IL_02f0: Expected Obj, but got I
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Expected Obj, but got Unknown
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Expected Obj, but got Unknown
		//IL_038a: Expected Ref, but got F4
		ref float reference = ref *(float*)1119092736;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		PlayerConfig playerConfig = config;
		object obj = default;
		if (!Physics.CheckSphere((Vector3)(&obj), 0.05f, (int)playerConfig.PileClimbMask__BackingField, QueryTriggerInteraction.Ignore))
		{
			nint num = (nint)typeof(PlayerPileClimb);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v601 @ rax_v16 (Il2CppClass<GameScripts.Players.PlayerPileClimb>)+98]");
			object obj2 = 0;
			RaycastHit[] array = (RaycastHit[])obj2;
			object obj3 = default;
			int layerMask = default;
			QueryTriggerInteraction queryTriggerInteraction = default;
			int num2 = Physics.RaycastNonAlloc((Vector3)(&obj3), (Vector3)(&obj), (RaycastHit[])obj2, 4f, layerMask, queryTriggerInteraction);
			if (num2 > 0)
			{
				nint num3 = (nint)typeof(PlayerPileClimb);
				PileTicket pileTicket = null;
				PileTicket pileTicket2 = (PileTicket)(-1);
				object obj5 = default;
				object obj4 = obj5;
				PileTicket pileTicket3 = null;
				int num4 = num2;
				PileTicket pileTicket4 = null;
				PileTicket pileTicket5 = (PileTicket)(-48);
				PileTicket pileTicket6 = (PileTicket)(-1);
				object obj17 = default;
				while (true)
				{
					object obj6;
					RaycastHit[] array2;
					int num6;
					if ((nint)pileTicket2 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r10_v5 (Il2CppClass<GameScripts.Players.PlayerPileClimb>)+98]");
						num4 = 0;
						array = (RaycastHit[])((int*)num4)->m_value;
						if ((nint)pileTicket >= array.Length || (nint)pileTicket6 >= array.Length)
						{
							goto IL_03db;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rsi_v8 (GameScripts.TicketPiles.PileTicket)+3C+v657 @ r8_v11 (UnityEngine.RaycastHit[])]");
						obj4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rsi_v8 (GameScripts.TicketPiles.PileTicket)+3C+v657 @ r8_v11 (UnityEngine.RaycastHit[])]");
						nint num5 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ rdx_v10 (GameScripts.TicketPiles.PileTicket)+3C+v657 @ r8_v11 (UnityEngine.RaycastHit[])]");
						bool flag = num5 <= 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rsi_v8 (GameScripts.TicketPiles.PileTicket)+3C+v657 @ r8_v11 (UnityEngine.RaycastHit[])]");
						obj6 = 0;
						array2 = array;
						num6 = num4;
						if (flag)
						{
							goto IL_03e9;
						}
					}
					pileTicket2 = pileTicket4;
					obj6 = obj4;
					array2 = array;
					num6 = num4;
					pileTicket5 = pileTicket3;
					pileTicket6 = pileTicket;
					goto IL_03e9;
					IL_03db:
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					return (byte)(int)ex != 0;
					IL_03e9:
					pileTicket = (PileTicket)(pileTicket + 1);
					pileTicket4 = (PileTicket)(pileTicket4 + 1);
					pileTicket3 = (PileTicket)(pileTicket3 + 48);
					bool flag2 = (nint)pileTicket4 < num2;
					obj4 = obj6;
					array = array2;
					num4 = num6;
					if (flag2)
					{
						continue;
					}
					if ((nint)pileTicket6 < 0)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ r10_v5 (Il2CppClass<GameScripts.Players.PlayerPileClimb>)+98]");
					object obj7 = 0;
					object obj8 = obj7;
					PileTicket pileTicket7 = pileTicket6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v161 @ rdx_v12+18]");
					if ((nint)pileTicket7 < 0)
					{
						object obj9 = obj8 + 32;
						object obj10 = pileTicket6 * 2;
						object obj11 = (object)pileTicket6 + obj10;
						object obj12 = obj11 << 4;
						RaycastHit raycastHit = (RaycastHit)(obj12 + obj9);
						Collider collider = ((RaycastHit*)raycastHit)->collider;
						if (!collider.TryGetComponent<PileTicket>(out var _))
						{
							break;
						}
						nint num7 = (nint)typeof(PlayerPileClimb);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v174 @ rax_v27 (Il2CppClass<GameScripts.Players.PlayerPileClimb>)+98]");
						Component component2 = (Component)0;
						ref PileTicket component3 = ref *(PileTicket*)component2;
						PileTicket pileTicket8 = pileTicket6;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v163 @ rdx_v16 (GameScripts.TicketPiles.PileTicket&)+18]");
						if ((nint)pileTicket8 < 0)
						{
							object obj13 = pileTicket6 * 2;
							object obj14 = (object)pileTicket6 + obj13;
							object obj15 = obj14 + obj14;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v163 @ rdx_v16 (GameScripts.TicketPiles.PileTicket&)+24+v704 @ rax_v30*8]");
							object obj16 = 0 - obj17;
							bool flag3 = component2.TryGetComponent<PileTicket>(out component3);
							float num8 = (float)obj16 * 57.29578f;
							reference = ref *(float*)num8;
							return true;
						}
					}
					goto IL_03db;
				}
			}
		}
		return false;
	}

	private unsafe void OnControllerColliderHit(ControllerColliderHit hit)
	{
		//IL_0048: Invalid comparison between Obj and F4
		//IL_00a2: Expected Obj, but got VT
		//IL_00bf: Expected Obj, but got I
		//IL_00d5: Invalid comparison between F4 and Obj
		//IL_0106: Expected Obj, but got Ref
		//IL_016b: Expected I, but got Obj
		//IL_017b: Expected Obj, but got I
		//IL_0183: Expected VT, but got Obj
		//IL_0193: Expected F4, but got I
		CharacterController characterController = CharacterController;
		float slopeLimit = characterController.slopeLimit;
		float num = slopeLimit * ((float)Math.PI / 180f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE420");
		object obj = default;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num) || !hit.m_Collider.TryGetComponent<PileTicket>(out var _))
		{
			return;
		}
		object obj2 = hit.m_Normal * hit.m_Normal;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [hit @ rdx (UnityEngine.ControllerColliderHit)+34]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [hit @ rdx (UnityEngine.ControllerColliderHit)+34]");
		object obj3 = num2 * 0;
		object obj4 = obj2 + obj3;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.0001f) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
		{
			int frameCount = Time.frameCount;
			stepTouchFrame = frameCount;
			Vector3 vector = default;
			bool flag = ((Component)(&vector)).TryGetComponent<PileTicket>(out *(PileTicket*)null);
			Vector3 vector2;
			if (0.0001f > 1E-05f)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [hit @ rdx (UnityEngine.ControllerColliderHit)+34]");
				float num3 = 0f / 0.0001f;
				Vector3 vector3 = default;
				vector2 = vector3;
				float num4 = num3;
			}
			else
			{
				nint num5 = (nint)typeof(Vector3);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v300 @ rax_v14 (Il2CppClass<UnityEngine.Vector3>)+98]");
				object obj5 = 0;
				vector2 = (Vector3)obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ rcx_v11+8]");
				float num4 = 0f;
			}
			stepNormal = vector2;
		}
	}

	public PlayerPileClimb()
	{
		//IL_000f: Expected I4, but got I8
	}

	static PlayerPileClimb()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		RaycastHit[] array = new RaycastHit[16];
		nint num = (nint)typeof(PlayerPileClimb);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v3 (Il2CppClass<GameScripts.Players.PlayerPileClimb>)+98]");
		object obj = 0;
		obj = array;
	}
}
