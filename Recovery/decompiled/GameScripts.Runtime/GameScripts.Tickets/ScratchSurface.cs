using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using Unity.Collections;
using UnityEngine;

namespace GameScripts.Tickets;

public class ScratchSurface : MonoBehaviour, IInjectable
{
	public delegate void ScratchedHandler(Vector3 strokeStart, Vector3 strokeEnd, float removedFoil);

	private static readonly int ScratchMaskId;

	private static readonly int ScratchMaskTexelSizeId;

	private static readonly int FoilRectId;

	private static readonly int DissolveId;

	private const int CoverageSamplesPerSide = 10;

	private Transform foilArea;

	private int maskWidth = 512;

	private float revealDissolveDuration = 0.6f;

	private Ease revealDissolveEase = Ease.InQuad;

	private readonly HashSet<object> foilHiders;

	private ScratchConfig config;

	private MeshRenderer coatingRenderer;

	private BoxCollider ticketCollider;

	private Material coatingMaterial;

	private Texture2D mask;

	private float[] removal;

	private int maskHeight;

	private double removedTotal;

	private bool isMaskDirty;

	private float dissolve;

	private Tween revealDissolve;

	private Tween grip;

	private ScratchedHandler m_OnScratched;

	private Action m_OnRevealed;

	private bool IsRevealed__BackingField;

	private float ToolSpeed__BackingField;

	private bool IsCodeCover__BackingField;

	public bool IsRevealed
	{
		get
		{
			return IsRevealed__BackingField;
		}
		private set
		{
			IsRevealed__BackingField = value;
		}
	}

	public float ToolSpeed
	{
		get
		{
			return ToolSpeed__BackingField;
		}
		private set
		{
			ToolSpeed__BackingField = value;
		}
	}

	public bool IsUntouched
	{
		get
		{
			if (IsRevealed__BackingField)
			{
				return false;
			}
			return removal == null;
		}
	}

	public bool IsCodeCover
	{
		get
		{
			return IsCodeCover__BackingField;
		}
		private set
		{
			IsCodeCover__BackingField = value;
		}
	}

	public float Progress
	{
		get
		{
			//IL_0028: Expected F4, but got I4
			if (removal != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"divsd xmm1,xmm0\"");
				return (float)removedTotal;
			}
			return 0f;
		}
	}

	public unsafe Vector3 SurfaceNormal
	{
		get
		{
			//IL_006e: Expected VT, but got Obj
			//IL_0049: Expected native int or pointer, but got VT
			//IL_0056: Expected native int or pointer, but got VT
			if ((object)foilArea != null)
			{
				float z = foilArea.forward.z ^ -0f;
				Vector3 vector = default;
				float x = default;
				((Vector3*)(nint)vector)->x = x;
				((Vector3*)(nint)vector)->z = z;
				return vector;
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
	}

	public unsafe Quaternion SurfaceRotation
	{
		get
		{
			//IL_0053: Expected VT, but got Obj
			//IL_003b: Expected native int or pointer, but got VT
			if ((object)foilArea != null)
			{
				Quaternion quaternion = default;
				((Quaternion*)(nint)quaternion)->x = foilArea.rotation.x;
				return quaternion;
			}
			NullReferenceException ex = new NullReferenceException();
			return (Quaternion)ex;
		}
	}

	public Vector2 FoilWorldSize
	{
		get
		{
			//IL_006f: Expected VT, but got Obj
			if ((object)foilArea != null)
			{
				Vector3 lossyScale = foilArea.lossyScale;
				if ((object)foilArea != null)
				{
					Vector3 lossyScale2 = foilArea.lossyScale;
					Vector2 result = default;
					return result;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector2)ex;
		}
	}

	public BoxCollider TicketCollider
	{
		get
		{
			if ((bool)ticketCollider)
			{
				return ticketCollider;
			}
			return ticketCollider = GetComponentInParent<BoxCollider>();
		}
	}

	private MeshRenderer CoatingRenderer
	{
		get
		{
			if ((bool)coatingRenderer)
			{
				return coatingRenderer;
			}
			return coatingRenderer = GetComponent<MeshRenderer>();
		}
	}

	private Material CoatingMaterial
	{
		get
		{
			if ((bool)coatingMaterial)
			{
				return coatingMaterial;
			}
			MeshRenderer meshRenderer = CoatingRenderer;
			if ((object)meshRenderer != null)
			{
				return coatingMaterial = ((Renderer)meshRenderer).GetMaterial();
			}
			return (Material)(object)new NullReferenceException();
		}
	}

	private float TexelsPerMeter
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected I4, but got Unknown
			//IL_0028: Expected F4, but got I4
			Vector3 lossyScale = foilArea.lossyScale;
			int num = (int)(maskWidth / lossyScale.x);
			return num;
		}
	}

	private float RevealThreshold
	{
		get
		{
			ScratchConfig scratchConfig = config;
			if (IsCodeCover__BackingField)
			{
				return scratchConfig.CodeRevealThreshold__BackingField;
			}
			return scratchConfig.RevealThreshold__BackingField;
		}
	}

	public event ScratchedHandler OnScratched
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnScratched;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(ScratchedHandler);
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
				bool flag3 = (object)obj == this.m_OnScratched;
				Delegate obj4;
				if ((object)obj == this.m_OnScratched)
				{
					this.m_OnScratched = (ScratchedHandler)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnScratched;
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
			Delegate obj = this.m_OnScratched;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(ScratchedHandler);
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
				bool flag3 = (object)obj == this.m_OnScratched;
				Delegate obj4;
				if ((object)obj == this.m_OnScratched)
				{
					this.m_OnScratched = (ScratchedHandler)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnScratched;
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

	public event Action OnRevealed
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnRevealed;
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
				bool flag3 = (object)obj == this.m_OnRevealed;
				Delegate obj4;
				if ((object)obj == this.m_OnRevealed)
				{
					this.m_OnRevealed = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnRevealed;
				}
				object obj5 = this + 160;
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
			Delegate obj = this.m_OnRevealed;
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
				bool flag3 = (object)obj == this.m_OnRevealed;
				Delegate obj4;
				if ((object)obj == this.m_OnRevealed)
				{
					this.m_OnRevealed = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnRevealed;
				}
				object obj5 = this + 160;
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

	private void Construct(IConfigsProvider configsProvider)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		ScratchConfig scratchConfig = default;
		config = scratchConfig;
	}

	private void LateUpdate()
	{
		if (isMaskDirty)
		{
			isMaskDirty = false;
			mask.Apply(updateMipmaps: true, makeNoLongerReadable: false);
		}
	}

	private void OnDestroy()
	{
		if (revealDissolve != null)
		{
			TweenExtensions.Kill(revealDissolve);
		}
		if (grip != null)
		{
			TweenExtensions.Kill(grip);
		}
		if ((bool)mask)
		{
			UnityEngine.Object.Destroy(mask);
		}
		if ((bool)coatingMaterial)
		{
			UnityEngine.Object.Destroy(coatingMaterial);
		}
	}

	public unsafe void Grip(float slowdown, float duration)
	{
		if (grip != null)
		{
			TweenExtensions.Kill(grip);
		}
		float num = ToolSpeed__BackingField;
		float num2 = 1f - slowdown;
		if (ToolSpeed__BackingField > num2)
		{
			num = num2;
		}
		ToolSpeed__BackingField = num;
		DOGetter<float> getter = () => ToolSpeed__BackingField;
		DOSetter<float> dOSetter = (float speed) =>
		{
			ToolSpeed__BackingField = speed;
		};
		dOSetter._002Ector((object)this, (IntPtr)(nint)__ldftn(ScratchSurface._003CGrip_003Eb__64_1));
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(getter, dOSetter, 1f, duration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		grip = tween;
	}

	public unsafe bool TryGetFoilPoint(Ray ray, out Vector2 foilPoint)
	{
		//IL_0257: Expected I4, but got Obj
		//IL_0265: Expected I, but got Obj
		//IL_0289: Expected Obj, but got I
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Expected Obj, but got Unknown
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Expected Obj, but got Unknown
		//IL_00cd: Expected F4, but got I4
		//IL_00d6: Expected F4, but got I4
		//IL_00df: Expected F4, but got I4
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Expected Obj, but got Unknown
		//IL_03d5: Invalid comparison between F4 and I
		//IL_0387: Invalid comparison between F4 and Obj
		//IL_0138: Expected Obj, but got I4
		//IL_014d: Expected F4, but got I
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected Obj, but got Unknown
		//IL_01dc: Invalid comparison between F4 and I4
		//IL_0221: Expected VT, but got Ref
		_ = 0;
		ref Vector2 reference = ref *(Vector2*)null;
		if ((object)foilArea != null)
		{
			Vector3 forward = foilArea.forward;
			if ((object)foilArea != null)
			{
				Vector3 position = foilArea.position;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
				float num;
				float num2;
				float num3;
				if (!(position.x > 1E-05f))
				{
					num = 0f;
					num2 = 0f;
					num3 = 0f;
				}
				else
				{
					num3 = forward.x / position.x;
					object obj = default;
					num2 = (float)obj / position.x;
					num = forward.z / position.x;
				}
				nint num4 = (nint)typeof(Mathf);
				float num5 = position.x * num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v138 @ rax_v8 (Il2CppClass<UnityEngine.Mathf>)+98]");
				object obj2 = 0;
				object obj3 = default;
				float num6 = (float)obj3 * num2;
				float num7 = num6 + num5;
				float num8 = position.z * num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [ray @ rdx (UnityEngine.Ray)+10]");
				float num9 = 0f * num2;
				float num10 = num7 + num8;
				object obj4 = default;
				float num11 = (float)obj4 * num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [ray @ rdx (UnityEngine.Ray)+14]");
				float num12 = 0f * num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
				object obj5 = num10 ^ 0;
				float num13 = num9 + num11;
				float num14 = num13 + num12;
				float num15 = 0f - num14;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj6 = num14 & 0;
				if ((nint)obj6 < 0)
				{
					obj6 = 0;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj7 = num15 & 0;
				float num16 = (float)obj6 * 1E-06f;
				float num17 = num16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rcx_v5+4]");
				if (num17 < 0f)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rcx_v5+4]");
					num16 = 0f;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num16) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7))
				{
					float num18 = (float)obj4 * num2;
					float num19 = (float)ray.m_Origin * num3;
					float num20 = (float)obj4 * num;
					float num21 = num18 + num19;
					float num22 = num21 + num20;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
					object obj8 = num22 ^ 0;
					object obj9 = obj8 - obj5;
					float num23 = (float)obj9 / num14;
					if (num23 > 0f)
					{
						if ((object)foilArea != null)
						{
							float num24 = default;
							Vector3 vector = foilArea.InverseTransformPoint((Vector3)(&num24));
							reference = ref *(Vector2*)obj4;
							return true;
						}
						goto IL_0249;
					}
				}
				return false;
			}
		}
		goto IL_0249;
		IL_0249:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public void CoverCode()
	{
		IsCodeCover__BackingField = true;
	}

	public void HideFoil(object source)
	{
		bool flag = foilHiders.Add(source);
		MeshRenderer meshRenderer = CoatingRenderer;
		meshRenderer.forceRenderingOff = true;
	}

	public void ShowFoil(object source)
	{
		if (((HashSet<System.__Canon>)(object)foilHiders).Remove((System.__Canon)source))
		{
			HashSet<object> hashSet = foilHiders;
			if (hashSet._count <= 0)
			{
				MeshRenderer meshRenderer = CoatingRenderer;
				meshRenderer.forceRenderingOff = false;
			}
		}
	}

	public void ApplyDrapeSlot(uint userValue)
	{
		MeshRenderer meshRenderer = CoatingRenderer;
		meshRenderer.Internal_SetShaderUserValueUInt(userValue);
	}

	public unsafe Vector3 GetWorldPoint(Vector2 foilPoint)
	{
		//IL_0091: Expected VT, but got Obj
		//IL_0067: Expected native int or pointer, but got VT
		//IL_0079: Expected native int or pointer, but got VT
		if ((object)foilArea != null)
		{
			object obj = default;
			float y = (float)obj - 0.5f;
			float x = (float)foilPoint - 0.5f;
			float z = default;
			Vector3 vector = foilArea.TransformPoint(x, y, z);
			Vector3 vector2 = default;
			((Vector3*)(nint)vector2)->x = vector.x;
			((Vector3*)(nint)vector2)->z = vector.z;
			return vector2;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	public unsafe Vector2 ToFoilPoint(Vector3 worldPoint)
	{
		//IL_0045: Expected VT, but got Obj
		//IL_002e: Expected VT, but got Ref
		if ((object)foilArea != null)
		{
			object obj = default;
			Vector3 vector = foilArea.InverseTransformPoint((Vector3)(&obj));
			Vector2 result = default;
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	public float GetUncoveredShare(Vector2 foilMin, Vector2 foilMax)
	{
		//IL_0113: Expected F4, but got I4
		//IL_0055: Expected Obj, but got I4
		//IL_005e: Expected Obj, but got I4
		//IL_01c4: Expected Obj, but got I4
		//IL_01f2: Invalid comparison between I4 and F4
		//IL_011c: Invalid comparison between I4 and F4
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		if (removal != null)
		{
			object obj = 0;
			object obj2 = 0;
			Vector2 foilPoint = default;
			bool flag4;
			do
			{
				float num = (float)obj + 0.5f;
				float num2 = num / 10f;
				object obj3 = 0;
				object obj4;
				bool flag3;
				do
				{
					float num3 = (float)obj3 + 0.5f;
					float num4 = num3 / 10f;
					if ((!(0f > num4) && num4 > 1f) || 0f > num2 || num2 > 1f)
					{
					}
					bool flag = IsCovered(foilPoint);
					bool flag2 = !flag;
					obj4 = obj2 + 1;
					if (!flag2)
					{
						obj4 = obj2;
					}
					obj3++;
					flag3 = (nint)obj3 < 10;
					obj2 = obj4;
				}
				while (flag3);
				obj++;
				flag4 = (nint)obj < 10;
				obj2 = obj4;
			}
			while (flag4);
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,ecx\"");
			return 0f / 100f;
		}
		return 0f;
	}

	public bool IsCovered(Vector2 foilPoint)
	{
		//IL_0162: Expected I, but got Obj
		//IL_004e: Expected I, but got Obj
		//IL_017f: Expected Obj, but got I
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected Obj, but got Unknown
		//IL_0144: Expected I4, but got Obj
		//IL_0102: Invalid comparison between F4 and I4
		if (removal != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si r9d,xmm0\"");
			nint num = default;
			if (num < 0)
			{
				num = unchecked((nint)null);
			}
			else
			{
				nint num2 = maskWidth - 1;
				if (num > num2)
				{
					num = num2;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si r8d,xmm1\"");
			IntPtr intPtr = default;
			bool flag = (nint)intPtr < 0;
			nint num3 = unchecked((nint)null);
			if (!flag)
			{
				num3 = maskHeight - 1;
				if ((nint)intPtr <= num3)
				{
					num3 = intPtr;
				}
			}
			object obj = num3 * maskWidth;
			float[] array = removal;
			object obj2 = obj + num;
			if ((nint)obj2 < array.Length)
			{
				bool flag2 = 0.5f < array[obj2];
				float num4 = 0.5f - array[obj2];
				bool flag3 = num4 == 0f;
				bool flag4 = !flag2;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (byte)(int)ex != 0;
		}
		return true;
	}

	public float Scratch(Vector2 fromFoilPoint, Vector2 toFoilPoint, float brushRadius, float brushStrength)
	{
		//IL_0035: Expected Obj, but got VT
		//IL_0072: Invalid comparison between F4 and Obj
		//IL_0362: Expected F4, but got I4
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected Obj, but got Unknown
		//IL_019f: Expected F4, but got I4
		//IL_01b4: Invalid comparison between I4 and F8
		//IL_038c: Expected F8, but got I4
		//IL_02e3: Expected F4, but got I4
		object obj = fromFoilPoint - toFoilPoint;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		object obj5 = obj * obj;
		object obj6 = obj2 * obj2;
		object obj7 = obj5 + obj6;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)9.9999994E-11f) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7))
		{
			goto IL_0359;
		}
		if (removal == null)
		{
			CreateMask();
		}
		float num = (float)removedTotal;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm7,dword ptr [rbx+28h]\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm10,dword ptr [rbx+70h]\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm11,dword ptr [rbx+28h]\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm12,dword ptr [rbx+70h]\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm15,dword ptr [rbx+28h]\"");
		if ((object)foilArea != null)
		{
			object obj8 = 0 / foilArea.lossyScale.x;
			object obj9 = default;
			float brushRadius2 = (float)obj8 * (float)obj9;
			Vector2 vector = default;
			float num2 = default;
			AddRemovalAlong(vector, vector, brushRadius2, num2);
			float[] array = removal;
			bool flag = removal == null;
			float num3 = default;
			num = num3;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm1,qword ptr [rsp+40h]\"");
				num = array.Length;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"divsd xmm1,xmm0\"");
				if (!(0.0 < removedTotal))
				{
					goto IL_0359;
				}
				ScratchedHandler onScratched = this.m_OnScratched;
				isMaskDirty = true;
				if (this.m_OnScratched == null)
				{
					goto IL_0372;
				}
				if ((object)foilArea != null)
				{
					float y = (float)obj3 - 0.5f;
					float x = (float)fromFoilPoint - 0.5f;
					Vector3 vector2 = foilArea.TransformPoint(x, y, num2);
					if ((object)foilArea != null)
					{
						float y2 = (float)obj4 - 0.5f;
						float x2 = (float)toFoilPoint - 0.5f;
						num = foilArea.TransformPoint(x2, y2, num2).x;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v172.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
						goto IL_0372;
					}
				}
			}
		}
		goto IL_0367;
		IL_0372:
		bool flag2 = removal == null;
		double num4 = 0.0;
		if (!flag2)
		{
			float[] array2 = removal;
			num = array2.Length;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"divsd xmm1,xmm0\"");
			num4 = removedTotal;
		}
		ScratchConfig scratchConfig = config;
		if ((object)config != null)
		{
			float num5 = ((!IsCodeCover__BackingField) ? scratchConfig.RevealThreshold__BackingField : scratchConfig.CodeRevealThreshold__BackingField);
			if (!((double)num5 > num4))
			{
				Reveal();
			}
			return (float)removedTotal;
		}
		goto IL_0367;
		IL_0359:
		return 0f;
		IL_0367:
		throw new NullReferenceException();
	}

	public byte[] CopyScratches()
	{
		if (removal == null)
		{
			return null;
		}
		if ((object)mask != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A62E80");
			NativeArray<byte> nativeArray = default;
			return nativeArray.ToArray();
		}
		return (byte[])(object)new NullReferenceException();
	}

	public void RestoreScratches(byte[] texels)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_0072: Expected Obj, but got I4
		//IL_007b: Expected F8, but got I4
		//IL_0164: Invalid comparison between F8 and I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_00ec: Expected F8, but got I
		if (removal == null)
		{
			CreateMask();
		}
		float[] array = removal;
		if (texels.Length == array.Length)
		{
			float[] array2 = removal;
			object obj = texels + 32;
			removedTotal = 0.0;
			object obj2 = 32;
			double num = 0.0;
			while (num < (double)texels.Length)
			{
				float num2 = (float)obj / 255f;
				array2 = removal;
				num++;
				obj2 += 4;
				obj++;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,qword ptr [rbx+78h]\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ r8_v6+v82 @ rdx_v8 (System.Single[])]");
				removedTotal = 0.0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A63A60");
			isMaskDirty = true;
		}
		else
		{
			string text = name;
			string message = text + " was saved with a foil of another size, so its scratches are lost.";
			Debug.LogWarning(message, this);
		}
	}

	public void RestoreRevealed()
	{
		IsRevealed__BackingField = true;
		dissolve = 1f;
		MeshRenderer meshRenderer = CoatingRenderer;
		meshRenderer.enabled = false;
	}

	private Vector2 ToTexel(Vector2 foilPoint)
	{
		Vector2 result = default;
		return result;
	}

	private void CreateMask()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_02e0: Expected I, but got Obj
		//IL_01d0: Invalid comparison between F8 and I4
		//IL_01df: Expected F8, but got I4
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected Obj, but got Unknown
		//IL_02ef: Expected I4, but got F8
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_0290: Expected Obj, but got I4
		Vector3 lossyScale = foilArea.lossyScale;
		object obj2 = default;
		object obj = maskWidth * obj2;
		float num = (float)obj / lossyScale.x;
		nint num2 = (nint)typeof(Math);
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm6,xmm0\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ rcx_v5 (Il2CppClass<System.Math>)+DC]");
		double num3 = default;
		double num4;
		if ((nint)0 >= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE010");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm1\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018064C6F7h\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ rcx_v5 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 == 0)
			{
				object obj3 = num3 & 1;
				bool flag = obj3 == null;
				num4 = num3;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,qword ptr [182F533D0h]\"");
					num4 = num3;
				}
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm6,xmm1\"");
				num4 = Math.Floor(num);
			}
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BE010");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,qword ptr [182F47BF8h]\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018064C72Fh\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v186 @ rcx_v5 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 == 0)
			{
				object obj4 = num3 & 1;
				bool flag2 = obj4 == null;
				num4 = num3;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm0,qword ptr [182F533D0h]\"");
					num4 = num3;
				}
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm6,qword ptr [182F47BC8h]\"");
				num4 = Math.Ceiling(num);
			}
		}
		bool flag3 = num4 < 1.0;
		double num5 = 1.0;
		if (!flag3)
		{
			num5 = num4;
		}
		maskHeight = (int)num5;
		double num6 = num5 * (double)maskWidth;
		float[] array = new float[num6];
		removal = array;
		bool mipChain = default;
		bool linear = default;
		Texture2D texture2D = new Texture2D(maskWidth, maskHeight, TextureFormat.R8, mipChain, linear);
		texture2D._002Ector(maskWidth, maskHeight, TextureFormat.R8, mipChain, linear);
		string text = name;
		string text2 = text + "Mask";
		texture2D.name = text2;
		texture2D.wrapMode = TextureWrapMode.Clamp;
		texture2D.filterMode = FilterMode.Trilinear;
		mask = texture2D;
		object obj5 = maskHeight * maskWidth;
		byte[] array2 = new byte[obj5];
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A63A60");
		mask.Apply(updateMipmaps: true, makeNoLongerReadable: false);
		ApplyCoatingProperties();
	}

	private unsafe void AddRemovalAlong(Vector2 fromTexel, Vector2 toTexel, float brushRadius, float brushStrength)
	{
		//IL_0354: Expected Obj, but got VT
		//IL_05c6: Expected I, but got Obj
		//IL_03bf: Invalid comparison between F8 and I4
		//IL_03ce: Expected F8, but got I4
		//IL_0451: Invalid comparison between F8 and I4
		//IL_0460: Expected F8, but got I4
		//IL_01be: Expected native int or pointer, but got F8
		//IL_01cf: Expected Obj, but got Ref
		//IL_06fa: Invalid comparison between I4 and F4
		//IL_0227: Invalid comparison between I4 and F4
		//IL_0282: Invalid comparison between F4 and I4
		//IL_024e: Expected F4, but got I4
		//IL_0510: Invalid comparison between I4 and F4
		//IL_0729: Invalid comparison between I4 and F4
		//IL_02a2: Expected F4, but got I4
		//IL_02b0: Expected F4, but got I4
		//IL_05aa: Expected Obj, but got F8
		//IL_05b3: Expected F4, but got I4
		object obj = toTexel - fromTexel;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		nint num = (nint)typeof(Math);
		object obj5 = obj2 * obj2;
		object obj6 = obj * obj;
		double d = (double)obj5 + (double)obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm9\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ rbx_v1 (Il2CppClass<System.Math>)+DC]");
		if ((nint)0 <= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm9\"");
		}
		else
		{
			double num2 = Math.Sqrt(d);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm10,xmm0\"");
		float num3 = brushRadius + brushRadius;
		float num4 = (float)obj / 0f;
		object obj7 = default;
		float num5 = (float)obj7 / num3;
		float num6 = brushRadius * brushRadius;
		float num7 = (float)obj2 / 0f;
		Vector2 vector = ((toTexel <= fromTexel) ? toTexel : fromTexel);
		float num8 = (float)vector - brushRadius;
		double num9 = Math.Floor(num8);
		bool flag = num9 < 0.0;
		double num10 = 0.0;
		if (!flag)
		{
			num10 = num9;
		}
		bool flag2 = fromTexel <= toTexel;
		Vector2 vector2 = toTexel;
		if (!flag2)
		{
			vector2 = fromTexel;
		}
		float num11 = (float)vector2 + brushRadius;
		double num12 = Math.Ceiling(num11);
		double num13 = (double)maskWidth - 1.0;
		if (!(num13 < num12))
		{
			num13 = num12;
		}
		object obj8 = ((System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4)) ? obj3 : obj4);
		float num14 = (float)obj8 - brushRadius;
		double num15 = Math.Floor(num14);
		bool flag3 = num15 < 0.0;
		double num16 = 0.0;
		if (!flag3)
		{
			num16 = num15;
		}
		bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
		object obj9 = obj3;
		if (!flag4)
		{
			obj9 = obj4;
		}
		float num17 = (float)obj9 + brushRadius;
		double num18 = Math.Ceiling(num17);
		double num19 = (double)maskHeight - 1.0;
		Texture2D texture2D = mask;
		if (!(num19 < num18))
		{
			num19 = num18;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A62E80");
		if (num16 > num19)
		{
			return;
		}
		object obj10 = obj4;
		float num20 = num17;
		float num21 = num5;
		double num23 = default;
		float num22 = (float)((double*)(nint)num23)->m_value;
		Vector2 vector3 = default;
		float[] array = (float[])(&vector3);
		do
		{
			if (!(num10 > num13))
			{
				double num24 = num16 + 0.5;
				double num25 = num24 - (double)obj10;
				double num26 = (double)num7 * num25;
				double num27 = (double)num4 * num25;
				double num28 = num10;
				do
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm1,ebx\"");
					float num29 = 0.5f - (float)fromTexel;
					float num30 = num7 * num29;
					float num31 = num4 * num29;
					float num32 = num30 - (float)num27;
					num20 = num31 + (float)num26;
					num22 = num32 * num32;
					num21 = num6 - num22;
					if (0f < num21)
					{
						if (!(0f > num21))
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtss xmm0,xmm1\"");
							num22 = 0f;
						}
						else
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0610");
							num22 = num21;
						}
						float num33 = num22 + num20;
						if (num33 > 0f)
						{
							num33 = 0f;
						}
						num20 -= num22;
						if (0f > num20)
						{
							num20 = 0f;
						}
						float num34 = num33 - num20;
						if (0f < num34)
						{
							array = removal;
							double num35 = num16 * (double)maskWidth;
							double num36 = num35 + num28;
							float num37 = num34 * num5;
							float num38 = num37 + array[num36];
							if (num38 > 1f)
							{
								num38 = 1f;
							}
							num22 = num38 - array[num36];
							array[num36] = num38;
							float num39 = num38 * 255f;
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm1,xmm0\"");
							num34 = num39 + 0.5f;
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm1,qword ptr [rdi+78h]\"");
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si ecx,xmm2\"");
							removedTotal = 0.0;
							texture2D = (Texture2D)num36;
							num21 = 0f;
						}
					}
					num28++;
				}
				while (!(num28 > num13));
				obj10 = obj4;
			}
			num16++;
		}
		while (!(num16 > num19));
	}

	private void UploadMaskIfDirty()
	{
		if (isMaskDirty)
		{
			isMaskDirty = false;
			mask.Apply(updateMipmaps: true, makeNoLongerReadable: false);
		}
	}

	private void RevealIfScratchedEnough()
	{
		//IL_002b: Expected F8, but got I4
		double num;
		if (removal == null)
		{
			num = 0.0;
		}
		else
		{
			num = removedTotal;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"divsd xmm1,xmm0\"");
		}
		ScratchConfig scratchConfig = config;
		float num2 = ((!IsCodeCover__BackingField) ? scratchConfig.RevealThreshold__BackingField : scratchConfig.CodeRevealThreshold__BackingField);
		if (!((double)num2 > num))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 63 Invalid \"Jump target not found in method: 0x18064D0C0\"");
		}
	}

	public void Reveal()
	{
		if (!IsRevealed__BackingField)
		{
			Action onRevealed = this.m_OnRevealed;
			IsRevealed__BackingField = true;
			if (this.m_OnRevealed != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v48.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			if (revealDissolve != null)
			{
				TweenExtensions.Kill(revealDissolve);
			}
			DOGetter<float> getter = () => dissolve;
			DOSetter<float> setter = ApplyDissolve;
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(getter, setter, 1f, revealDissolveDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			GameObject gameObject = base.gameObject;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
			TweenCallback tweenCallback = HideCoating;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
			Tween tween = default;
			revealDissolve = tween;
		}
	}

	private void ApplyDissolve(float value)
	{
		dissolve = value;
		ApplyCoatingProperties();
	}

	private void HideCoating()
	{
		MeshRenderer meshRenderer = CoatingRenderer;
		meshRenderer.enabled = false;
	}

	private unsafe void ApplyCoatingProperties()
	{
		//IL_0028: Expected Obj, but got I4
		//IL_004e: Expected I, but got Obj
		//IL_013b: Expected I, but got Obj
		//IL_0063: Expected Obj, but got I
		//IL_0076: Expected I4, but got Obj
		//IL_016c: Expected Obj, but got I
		//IL_0185: Expected VT, but got Ref
		//IL_01a2: Expected I, but got Obj
		//IL_01b2: Expected Obj, but got I
		//IL_0157: Expected I, but got Obj
		//IL_00aa: Expected I, but got Obj
		//IL_00ba: Expected Obj, but got I
		//IL_00d3: Expected VT, but got Ref
		//IL_00dc: Expected Obj, but got I4
		bool flag = mask;
		bool flag2 = !flag;
		object obj = 0;
		float num4 = default;
		if (!flag2)
		{
			Material material = CoatingMaterial;
			nint num = (nint)typeof(ScratchSurface);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ rdx_v17 (Il2CppClass<GameScripts.Tickets.ScratchSurface>)+98]");
			object obj2 = 0;
			material.SetTextureImpl((int)obj2, (Texture)mask);
			Material material2 = CoatingMaterial;
			float num2 = 1f / (float)maskWidth;
			nint num3 = (nint)typeof(ScratchSurface);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v324 @ rax_v19 (Il2CppClass<GameScripts.Tickets.ScratchSurface>)+98]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v325 @ rdx_v21+4]");
			material2.SetVector(0, (Vector4)(&num4));
			obj = 1;
			num4 = num2;
		}
		Vector3 localPosition = foilArea.localPosition;
		Vector3 localScale = foilArea.localScale;
		Material material3 = CoatingMaterial;
		bool flag3 = obj != null;
		nint num5 = (nint)typeof(ScratchSurface);
		if (!flag3)
		{
			num5 = (nint)typeof(ScratchSurface);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ rdx_v8 (Il2CppClass<GameScripts.Tickets.ScratchSurface>)+98]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v357 @ rdx_v9+8]");
		material3.SetVector(0, (Vector4)(&num4));
		Material material4 = CoatingMaterial;
		nint num6 = (nint)typeof(ScratchSurface);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ rcx_v12 (Il2CppClass<GameScripts.Tickets.ScratchSurface>)+98]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v361 @ rdx_v12+C]");
		material4.SetFloatImpl(0, dissolve);
	}

	public ScratchSurface()
	{
		HashSet<object> hashSet = (HashSet<object>)(object)new HashSet<System.__Canon>();
		foilHiders = hashSet;
		ToolSpeed__BackingField = 1f;
		base._002Ector();
	}

	static ScratchSurface()
	{
		//IL_0076: Expected I, but got Obj
		//IL_0086: Expected Obj, but got I
		//IL_008e: Expected Obj, but got I4
		//IL_00aa: Expected I, but got Obj
		//IL_00ba: Expected Obj, but got I
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		//IL_0044: Expected I, but got Obj
		//IL_0054: Expected Obj, but got I
		int num = Shader.PropertyToID("_ScratchMask");
		nint num2 = (nint)typeof(ScratchSurface);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rcx_v3 (Il2CppClass<GameScripts.Tickets.ScratchSurface>)+98]");
		object obj = 0;
		obj = num;
		int num3 = Shader.PropertyToID("_ScratchMask_TexelSize");
		nint num4 = (nint)typeof(ScratchSurface);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rcx_v5 (Il2CppClass<GameScripts.Tickets.ScratchSurface>)+98]");
		object obj2 = 0;
		int num5 = Shader.PropertyToID("_FoilRect");
		nint num6 = (nint)typeof(ScratchSurface);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rcx_v7 (Il2CppClass<GameScripts.Tickets.ScratchSurface>)+98]");
		object obj3 = 0;
		int num7 = Shader.PropertyToID("_Dissolve");
		nint num8 = (nint)typeof(ScratchSurface);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rcx_v9 (Il2CppClass<GameScripts.Tickets.ScratchSurface>)+98]");
		object obj4 = 0;
	}

	private float _003CGrip_003Eb__64_0()
	{
		return ToolSpeed__BackingField;
	}

	private void _003CGrip_003Eb__64_1(float speed)
	{
		ToolSpeed__BackingField = speed;
	}

	private float _003CReveal_003Eb__83_0()
	{
		return dissolve;
	}
}
