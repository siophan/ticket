using System.Collections.Generic;
using UnityEngine;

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
		private Vector3 drawBounds;

		private List<Matrix4x4>[] posesByLook;

		private Matrix4x4 modelPose;

		public int LookCount => 0;

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}

		public void AddCard(Matrix4x4 cardPose, int look)
		{
		}

		private void DrawCards()
		{
		}

		private void ClearCards()
		{
		}
	}
}
