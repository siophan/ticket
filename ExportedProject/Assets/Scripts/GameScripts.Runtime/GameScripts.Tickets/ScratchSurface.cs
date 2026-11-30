using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Tickets
{
	[RequireComponent(typeof(MeshRenderer))]
	public class ScratchSurface : MonoBehaviour, IInjectable
	{
		public delegate void ScratchedHandler(Vector3 strokeStart, Vector3 strokeEnd, float removedFoil);

		private static readonly int ScratchMaskId = Shader.PropertyToID("_ScratchMask");

		private static readonly int ScratchMaskTexelSizeId = Shader.PropertyToID("_ScratchMask_TexelSize");

		private static readonly int FoilRectId = Shader.PropertyToID("_FoilRect");

		private static readonly int DissolveId = Shader.PropertyToID("_Dissolve");

		private const int CoverageSamplesPerSide = 10;

		[SerializeField]
		private Transform foilArea;

		[SerializeField]
		private int maskWidth = 512;

		[SerializeField]
		private float revealDissolveDuration = 0.6f;

		[SerializeField]
		private Ease revealDissolveEase = Ease.InQuad;

		private readonly HashSet<object> foilHiders = new HashSet<object>();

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

		[CompilerGenerated]
		private ScratchedHandler m_OnScratched;

		[CompilerGenerated]
		private Action m_OnRevealed;

		public bool IsRevealed { get; private set; }

		public float ToolSpeed { get; private set; } = 1f;

		// [recovered]
		public bool IsUntouched
		{
			get
			{
				if (IsRevealed)
				{
					return false;
				}
				return removal == null;
			}
		}

		public bool IsCodeCover { get; private set; }

		// [recovered] removed share of all mask texels (0..1)
		public float Progress
		{
			get
			{
				if (removal != null)
				{
					return (float)(removedTotal / (double)removal.Length);
				}
				return 0f;
			}
		}

		// [recovered]
		public Vector3 SurfaceNormal => -foilArea.forward;

		// [recovered]
		public Quaternion SurfaceRotation => foilArea.rotation;

		// [recovered] both components are absolute values (andps with the abs mask in the binary)
		public Vector2 FoilWorldSize
		{
			get
			{
				Vector3 lossyScale = foilArea.lossyScale;
				return new Vector2(Mathf.Abs(lossyScale.x), Mathf.Abs(foilArea.lossyScale.y));
			}
		}

		// [recovered]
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

		// [recovered]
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

		// [recovered]
		private Material CoatingMaterial
		{
			get
			{
				if ((bool)coatingMaterial)
				{
					return coatingMaterial;
				}
				return coatingMaterial = CoatingRenderer.material;
			}
		}

		// [recovered] mask texels per metre of foil width
		private float TexelsPerMeter => (float)maskWidth / foilArea.lossyScale.x;

		// [recovered]
		private float RevealThreshold
		{
			get
			{
				if (IsCodeCover)
				{
					return config.CodeRevealThreshold;
				}
				return config.RevealThreshold;
			}
		}

		public event ScratchedHandler OnScratched
		{
			[CompilerGenerated]
			add
			{
				m_OnScratched = (ScratchedHandler)Delegate.Combine(m_OnScratched, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnScratched = (ScratchedHandler)Delegate.Remove(m_OnScratched, value);
			}
		}

		public event Action OnRevealed
		{
			[CompilerGenerated]
			add
			{
				m_OnRevealed = (Action)Delegate.Combine(m_OnRevealed, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnRevealed = (Action)Delegate.Remove(m_OnRevealed, value);
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
			config = configsProvider.GetConfig<ScratchConfig>();
		}

		// [recovered]
		private void LateUpdate()
		{
			if (isMaskDirty)
			{
				isMaskDirty = false;
				mask.Apply(updateMipmaps: true, makeNoLongerReadable: false);
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			if (revealDissolve != null)
			{
				revealDissolve.Kill();
			}
			if (grip != null)
			{
				grip.Kill();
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

		// [recovered] SetEase argument unresolved (default ease used) [recovered:inferred]
		public void Grip(float slowdown, float duration)
		{
			if (grip != null)
			{
				grip.Kill();
			}
			float speed = ToolSpeed;
			float gripped = 1f - slowdown;
			if (ToolSpeed > gripped)
			{
				speed = gripped;
			}
			ToolSpeed = speed;
			grip = DOTween.To(() => ToolSpeed, delegate(float value)
			{
				ToolSpeed = value;
			}, 1f, duration).SetLink(base.gameObject);
		}

		// [recovered] ray vs foil plane (Plane.Raycast inlined)
		public bool TryGetFoilPoint(Ray ray, out Vector2 foilPoint)
		{
			foilPoint = default;
			Plane plane = new Plane(foilArea.forward, foilArea.position);
			if (plane.Raycast(ray, out float enter))
			{
				Vector3 local = foilArea.InverseTransformPoint(ray.GetPoint(enter));
				foilPoint = new Vector2(local.x + 0.5f, local.y + 0.5f);
				return true;
			}
			return false;
		}

		// [recovered]
		public void CoverCode()
		{
			IsCodeCover = true;
		}

		// [recovered]
		public void HideFoil(object source)
		{
			foilHiders.Add(source);
			CoatingRenderer.forceRenderingOff = true;
		}

		// [recovered]
		public void ShowFoil(object source)
		{
			if (foilHiders.Remove(source) && foilHiders.Count <= 0)
			{
				CoatingRenderer.forceRenderingOff = false;
			}
		}

		// [recovered]
		public void ApplyDrapeSlot(uint userValue)
		{
			CoatingRenderer.SetShaderUserValue(userValue);
		}

		// [recovered] foil point (0..1, origin bottom-left) -> world
		public Vector3 GetWorldPoint(Vector2 foilPoint)
		{
			return foilArea.TransformPoint(foilPoint.x - 0.5f, foilPoint.y - 0.5f, 0f);
		}

		// [recovered]
		public Vector2 ToFoilPoint(Vector3 worldPoint)
		{
			Vector3 local = foilArea.InverseTransformPoint(worldPoint);
			return new Vector2(local.x + 0.5f, local.y + 0.5f);
		}

		// [recovered] 10x10 sample grid over the foil rect
		public float GetUncoveredShare(Vector2 foilMin, Vector2 foilMax)
		{
			if (removal == null)
			{
				return 0f;
			}
			int uncovered = 0;
			for (int i = 0; i < CoverageSamplesPerSide; i++)
			{
				float v = ((float)i + 0.5f) / 10f;
				for (int j = 0; j < CoverageSamplesPerSide; j++)
				{
					float u = ((float)j + 0.5f) / 10f;
					Vector2 foilPoint = new Vector2(Mathf.Lerp(foilMin.x, foilMax.x, u), Mathf.Lerp(foilMin.y, foilMax.y, v));
					if (!IsCovered(foilPoint))
					{
						uncovered++;
					}
				}
			}
			return (float)uncovered / 100f;
		}

		// [recovered] covered = removal below 0.5
		public bool IsCovered(Vector2 foilPoint)
		{
			if (removal == null)
			{
				return true;
			}
			Vector2 texel = ToTexel(foilPoint);
			int x = (int)texel.x;
			if (x < 0)
			{
				x = 0;
			}
			else if (x > maskWidth - 1)
			{
				x = maskWidth - 1;
			}
			int y = (int)texel.y;
			if (y < 0)
			{
				y = 0;
			}
			else if (y > maskHeight - 1)
			{
				y = maskHeight - 1;
			}
			return removal[y * maskWidth + x] < 0.5f;
		}

		// [recovered] returns the share of the foil removed by this stroke
		public float Scratch(Vector2 fromFoilPoint, Vector2 toFoilPoint, float brushRadius, float brushStrength)
		{
			if (fromFoilPoint == toFoilPoint)
			{
				return 0f;
			}
			if (removal == null)
			{
				CreateMask();
			}
			double removedBefore = removedTotal;
			AddRemovalAlong(ToTexel(fromFoilPoint), ToTexel(toFoilPoint), brushRadius * TexelsPerMeter, brushStrength);
			float removedShare = (float)((removedTotal - removedBefore) / (double)removal.Length);
			if (!(0f < removedShare))
			{
				return 0f;
			}
			isMaskDirty = true;
			if (m_OnScratched != null)
			{
				m_OnScratched(GetWorldPoint(fromFoilPoint), GetWorldPoint(toFoilPoint), removedShare);
			}
			RevealIfScratchedEnough();
			return removedShare;
		}

		// [recovered]
		public byte[] CopyScratches()
		{
			if (removal == null)
			{
				return null;
			}
			return mask.GetPixelData<byte>(0).ToArray();
		}

		// [recovered]
		public void RestoreScratches(byte[] texels)
		{
			if (removal == null)
			{
				CreateMask();
			}
			if (texels.Length == removal.Length)
			{
				removedTotal = 0.0;
				for (int i = 0; i < texels.Length; i++)
				{
					float value = (float)(int)texels[i] / 255f;
					removal[i] = value;
					removedTotal += value;
				}
				mask.SetPixelData(texels, 0);
				isMaskDirty = true;
			}
			else
			{
				Debug.LogWarning(base.name + " was saved with a foil of another size, so its scratches are lost.", this);
			}
		}

		// [recovered]
		public void RestoreRevealed()
		{
			IsRevealed = true;
			dissolve = 1f;
			CoatingRenderer.enabled = false;
		}

		// [recovered:inferred] body lost; foil point 0..1 scaled to mask texels
		private Vector2 ToTexel(Vector2 foilPoint)
		{
			return new Vector2(foilPoint.x * (float)maskWidth, foilPoint.y * (float)maskHeight);
		}

		// [recovered] mask height follows the foil aspect; R8 texture, 0 = covered, 255 = scratched (mipChain/linear flags [recovered:inferred])
		private void CreateMask()
		{
			Vector3 lossyScale = foilArea.lossyScale;
			double height = Math.Round((double)((float)maskWidth * lossyScale.y / lossyScale.x));
			if (height < 1.0)
			{
				height = 1.0;
			}
			maskHeight = (int)height;
			removal = new float[(int)(height * (double)maskWidth)];
			Texture2D texture2D = new Texture2D(maskWidth, maskHeight, TextureFormat.R8, mipChain: true, linear: true);
			texture2D.name = base.name + "Mask";
			texture2D.wrapMode = TextureWrapMode.Clamp;
			texture2D.filterMode = FilterMode.Trilinear;
			mask = texture2D;
			byte[] cleared = new byte[maskHeight * maskWidth];
			mask.SetPixelData(cleared, 0);
			mask.Apply(updateMipmaps: true, makeNoLongerReadable: false);
			ApplyCoatingProperties();
		}

		// [recovered] capsule brush: each texel gains strength * (chord of the stroke inside the brush circle) / diameter
		private void AddRemovalAlong(Vector2 fromTexel, Vector2 toTexel, float brushRadius, float brushStrength)
		{
			float deltaX = toTexel.x - fromTexel.x;
			float deltaY = toTexel.y - fromTexel.y;
			float length = (float)Math.Sqrt((double)deltaY * (double)deltaY + (double)deltaX * (double)deltaX);
			float diameter = brushRadius + brushRadius;
			float dirX = deltaX / length;
			float strengthPerTexel = brushStrength / diameter;
			float radiusSqr = brushRadius * brushRadius;
			float dirY = deltaY / length;
			double minX = Math.Floor(Mathf.Min(fromTexel.x, toTexel.x) - brushRadius);
			if (minX < 0.0)
			{
				minX = 0.0;
			}
			double maxX = Math.Ceiling(Mathf.Max(fromTexel.x, toTexel.x) + brushRadius);
			if (maxX > (double)maskWidth - 1.0)
			{
				maxX = (double)maskWidth - 1.0;
			}
			double minY = Math.Floor(Mathf.Min(fromTexel.y, toTexel.y) - brushRadius);
			if (minY < 0.0)
			{
				minY = 0.0;
			}
			double maxY = Math.Ceiling(Mathf.Max(fromTexel.y, toTexel.y) + brushRadius);
			if (maxY > (double)maskHeight - 1.0)
			{
				maxY = (double)maskHeight - 1.0;
			}
			Unity.Collections.NativeArray<byte> pixels = mask.GetPixelData<byte>(0);
			for (int y = (int)minY; y <= (int)maxY; y++)
			{
				float py = (float)y + 0.5f - fromTexel.y;
				float pyAlongCross = dirX * py;
				float pyAlong = dirY * py;
				for (int x = (int)minX; x <= (int)maxX; x++)
				{
					float px = (float)x + 0.5f - fromTexel.x;
					float cross = dirY * px - pyAlongCross;
					float along = dirX * px + pyAlong;
					float halfChordSqr = radiusSqr - cross * cross;
					if (!(0f < halfChordSqr))
					{
						continue;
					}
					float halfChord = Mathf.Sqrt(halfChordSqr);
					float end = halfChord + along;
					if (end > length)
					{
						end = length;
					}
					float start = along - halfChord;
					if (0f > start)
					{
						start = 0f;
					}
					float covered = end - start;
					if (0f < covered)
					{
						int index = y * maskWidth + x;
						float value = covered * strengthPerTexel + removal[index];
						if (value > 1f)
						{
							value = 1f;
						}
						float added = value - removal[index];
						removal[index] = value;
						pixels[index] = (byte)(int)(value * 255f + 0.5f);
						removedTotal += (double)added;
					}
				}
			}
		}

		// [recovered]
		private void UploadMaskIfDirty()
		{
			if (isMaskDirty)
			{
				isMaskDirty = false;
				mask.Apply(updateMipmaps: true, makeNoLongerReadable: false);
			}
		}

		// [recovered]
		private void RevealIfScratchedEnough()
		{
			if (!(RevealThreshold > Progress))
			{
				Reveal();
			}
		}

		// [recovered]
		public void Reveal()
		{
			if (!IsRevealed)
			{
				IsRevealed = true;
				m_OnRevealed?.Invoke();
				if (revealDissolve != null)
				{
					revealDissolve.Kill();
				}
				revealDissolve = DOTween.To(() => dissolve, ApplyDissolve, 1f, revealDissolveDuration).SetEase(revealDissolveEase).SetLink(base.gameObject).OnComplete(HideCoating);
			}
		}

		// [recovered]
		private void ApplyDissolve(float value)
		{
			dissolve = value;
			ApplyCoatingProperties();
		}

		// [recovered]
		private void HideCoating()
		{
			CoatingRenderer.enabled = false;
		}

		// [recovered] _ScratchMask_TexelSize packing (1/w, 1/h, w, h) [recovered:inferred]; _FoilRect = foil centre.xy, size.xy (local)
		private void ApplyCoatingProperties()
		{
			if ((bool)mask)
			{
				CoatingMaterial.SetTexture(ScratchMaskId, mask);
				CoatingMaterial.SetVector(ScratchMaskTexelSizeId, new Vector4(1f / (float)maskWidth, 1f / (float)maskHeight, maskWidth, maskHeight));
			}
			Vector3 localPosition = foilArea.localPosition;
			Vector3 localScale = foilArea.localScale;
			CoatingMaterial.SetVector(FoilRectId, new Vector4(localPosition.x, localPosition.y, localScale.x, localScale.y));
			CoatingMaterial.SetFloat(DissolveId, dissolve);
		}
	}
}
