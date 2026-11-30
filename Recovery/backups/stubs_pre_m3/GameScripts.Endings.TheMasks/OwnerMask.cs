using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using GameScripts.Owners;
using GameScripts.Players;
using UnityEngine;

namespace GameScripts.Endings.TheMasks
{
	[RequireComponent(typeof(HandsClickTarget))]
	public class OwnerMask : MonoBehaviour
	{
		[SerializeField]
		private GameObject model;

		[SerializeField]
		private Collider aimCollider;

		private HandsClickTarget clickTarget;

		[CompilerGenerated]
		private Action<OwnerMask> m_OnPicked;

		[field: SerializeField]
		public OwnerId Owner { get; private set; }

		[field: SerializeField]
		public Sprite EyeHoles { get; private set; }

		private HandsClickTarget ClickTarget => null;

		public event Action<OwnerMask> OnPicked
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

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Show()
		{
		}

		public void EnablePicking()
		{
		}

		public void DisablePicking()
		{
		}

		public void RiseToFace(Vector3 eyePosition, Quaternion eyeRotation, float faceDistance, float duration, Ease ease)
		{
		}

		public void HideModel()
		{
		}

		private void Pick()
		{
		}
	}
}
