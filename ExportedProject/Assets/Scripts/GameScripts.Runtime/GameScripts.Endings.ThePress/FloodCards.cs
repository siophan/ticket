using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Endings.ThePress
{
	public class FloodCards : MonoBehaviour
	{
		[SerializeField]
		private Mesh cardMesh;

		[SerializeField]
		private Transform cardModelPose;

		[SerializeField]
		private Material[] looks;

		[SerializeField]
		private Vector3 drawBounds = new Vector3(8f, 5f, 11f);

		private List<Matrix4x4>[] posesByLook;

		private Matrix4x4 modelPose;

		// [recovered]
		public int LookCount => looks.Length;

		// [recovered]
		private void Awake()
		{
			posesByLook = new List<Matrix4x4>[looks.Length];
			for (int i = 0; i < looks.Length; i++)
			{
				posesByLook[i] = new List<Matrix4x4>(1024);
			}
			modelPose = Matrix4x4.TRS(cardModelPose.localPosition, cardModelPose.localRotation, cardModelPose.localScale);
		}

		// [recovered]
		private void LateUpdate()
		{
			DrawCards();
			ClearCards();
		}

		// [recovered]
		public void AddCard(Matrix4x4 cardPose, int look)
		{
			posesByLook[look].Add(cardPose * modelPose);
		}

		// [recovered] RenderParams field writes mapped through the 6000.6 RenderParams layout
		private void DrawCards()
		{
			Bounds bounds = new Bounds(transform.position + Vector3.up * (drawBounds.y * 0.5f), drawBounds);
			for (int i = 0; i < looks.Length; i++)
			{
				List<Matrix4x4> poses = posesByLook[i];
				if (poses.Count == 0)
				{
					continue;
				}
				RenderParams renderParams = new RenderParams(looks[i])
				{
					worldBounds = bounds,
					motionVectorMode = MotionVectorGenerationMode.Camera,
					shadowCastingMode = ShadowCastingMode.Off,
					receiveShadows = true,
					lightProbeUsage = LightProbeUsage.BlendProbes,
					layer = gameObject.layer
				};
				Graphics.RenderMeshInstanced(renderParams, cardMesh, 0, poses);
			}
		}

		// [recovered]
		private void ClearCards()
		{
			for (int i = 0; i < posesByLook.Length; i++)
			{
				posesByLook[i].Clear();
			}
		}
	}
}
