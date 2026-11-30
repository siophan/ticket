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

		// [recovered]
		private HandsClickTarget ClickTarget => (bool)clickTarget ? clickTarget : (clickTarget = GetComponent<HandsClickTarget>());

		public event Action<OwnerMask> OnPicked
		{
			[CompilerGenerated]
			add
			{
				m_OnPicked = (Action<OwnerMask>)Delegate.Combine(m_OnPicked, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnPicked = (Action<OwnerMask>)Delegate.Remove(m_OnPicked, value);
			}
		}

		// [recovered]
		private void OnEnable()
		{
			ClickTarget.OnPressed += Pick;
		}

		// [recovered]
		private void OnDisable()
		{
			ClickTarget.OnPressed -= Pick;
		}

		// [recovered]
		public void Show()
		{
			gameObject.SetActive(true);
			model.SetActive(true);
			aimCollider.enabled = true;
		}

		// [recovered]
		public void EnablePicking()
		{
			ClickTarget.EnableClicking();
		}

		// [recovered]
		public void DisablePicking()
		{
			ClickTarget.DisableClicking();
		}

		// [recovered]
		public void RiseToFace(Vector3 eyePosition, Quaternion eyeRotation, float faceDistance, float duration, Ease ease)
		{
			aimCollider.enabled = false;
			transform.DOKill();
			transform.DOMove(eyePosition + eyeRotation * Vector3.forward * faceDistance, duration).SetEase(ease).SetLink(gameObject);
			transform.DORotateQuaternion(eyeRotation, duration).SetEase(ease).SetLink(gameObject);
		}

		// [recovered]
		public void HideModel()
		{
			model.SetActive(false);
		}

		// [recovered]
		private void Pick()
		{
			m_OnPicked?.Invoke(this);
		}
	}
}
