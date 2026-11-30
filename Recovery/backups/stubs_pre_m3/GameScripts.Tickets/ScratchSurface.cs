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

		private static readonly int ScratchMaskId;

		private static readonly int ScratchMaskTexelSizeId;

		private static readonly int FoilRectId;

		private static readonly int DissolveId;

		private const int CoverageSamplesPerSide = 10;

		[SerializeField]
		private Transform foilArea;

		[SerializeField]
		private int maskWidth;

		[SerializeField]
		private float revealDissolveDuration;

		[SerializeField]
		private Ease revealDissolveEase;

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

		[CompilerGenerated]
		private ScratchedHandler m_OnScratched;

		[CompilerGenerated]
		private Action m_OnRevealed;

		public bool IsRevealed { get; private set; }

		public float ToolSpeed { get; private set; }

		public bool IsUntouched => false;

		public bool IsCodeCover { get; private set; }

		public float Progress => 0f;

		public Vector3 SurfaceNormal => default;

		public Quaternion SurfaceRotation => default;

		public Vector2 FoilWorldSize => default;

		public BoxCollider TicketCollider => null;

		private MeshRenderer CoatingRenderer => null;

		private Material CoatingMaterial => null;

		private float TexelsPerMeter => 0f;

		private float RevealThreshold => 0f;

		public event ScratchedHandler OnScratched
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnRevealed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDestroy()
		{
		}

		public void Grip(float slowdown, float duration)
		{
		}

		public bool TryGetFoilPoint(Ray ray, out Vector2 foilPoint)
		{
			foilPoint = default;
			return false;
		}

		public void CoverCode()
		{
		}

		public void HideFoil(object source)
		{
		}

		public void ShowFoil(object source)
		{
		}

		public void ApplyDrapeSlot(uint userValue)
		{
		}

		public Vector3 GetWorldPoint(Vector2 foilPoint)
		{
			return default;
		}

		public Vector2 ToFoilPoint(Vector3 worldPoint)
		{
			return default;
		}

		public float GetUncoveredShare(Vector2 foilMin, Vector2 foilMax)
		{
			return 0f;
		}

		public bool IsCovered(Vector2 foilPoint)
		{
			return false;
		}

		public float Scratch(Vector2 fromFoilPoint, Vector2 toFoilPoint, float brushRadius, float brushStrength)
		{
			return 0f;
		}

		public byte[] CopyScratches()
		{
			return null;
		}

		public void RestoreScratches(byte[] texels)
		{
		}

		public void RestoreRevealed()
		{
		}

		private Vector2 ToTexel(Vector2 foilPoint)
		{
			return default;
		}

		private void CreateMask()
		{
		}

		private void AddRemovalAlong(Vector2 fromTexel, Vector2 toTexel, float brushRadius, float brushStrength)
		{
		}

		private void UploadMaskIfDirty()
		{
		}

		private void RevealIfScratchedEnough()
		{
		}

		public void Reveal()
		{
		}

		private void ApplyDissolve(float value)
		{
		}

		private void HideCoating()
		{
		}

		private void ApplyCoatingProperties()
		{
		}
	}
}
