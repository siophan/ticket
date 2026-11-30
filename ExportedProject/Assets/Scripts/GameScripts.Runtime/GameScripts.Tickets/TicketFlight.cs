using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using GameScripts.Effects;
using UnityEngine;

namespace GameScripts.Tickets
{
	public class TicketFlight : MonoBehaviour
	{
		[SerializeField]
		private TrailRenderer trail;

		[SerializeField]
		private ParticleSystem glitter;

		[SerializeField]
		private ParticlesBoxCollision glitterCollision;

		[SerializeField]
		private float arcHeight = 0.35f;

		[SerializeField]
		private float rollDegrees = 60f;

		[SerializeField]
		private Ease flightEase = Ease.InOutSine;

		[SerializeField]
		private Ease slideEase = Ease.InQuad;

		private Ticket ticket;

		private Tween move;

		// [recovered]
		private Ticket Ticket
		{
			get
			{
				if ((bool)ticket)
				{
					return ticket;
				}
				return ticket = GetComponent<Ticket>();
			}
		}

		// [recovered]
		private void Awake()
		{
			glitterCollision.CollideWith(GetComponent<BoxCollider>());
		}

		// [recovered]
		private void OnDestroy()
		{
			if (move != null)
			{
				move.Kill();
			}
		}

		// [recovered] arc apex = midpoint + up * arcHeight; SetEase read as flightEase [recovered:inferred]
		public async UniTask FlyTo(Transform target, Transform newParent, float duration, CancellationToken cancellationToken)
		{
			Ticket.StopMoving();
			base.transform.SetParent(newParent, worldPositionStays: true);
			Vector3 startPosition = base.transform.position;
			Quaternion startRotation = base.transform.rotation;
			Vector3 apex = (startPosition + target.position) * 0.5f + Vector3.up * arcHeight;
			trail.Clear();
			trail.emitting = true;
			glitter.Play();
			if (move != null)
			{
				move.Kill();
			}
			move = DOVirtual.Float(0f, 1f, duration, delegate(float progress)
			{
				PlaceOnArc(progress, startPosition, apex, startRotation, target);
			}).SetEase(flightEase).SetLink(base.gameObject);
			await UniTask.WaitWhile(() => move.IsActive(), PlayerLoopTiming.Update, cancellationToken);
			trail.emitting = false;
			glitter.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
		}

		// [recovered] SetEase read as slideEase [recovered:inferred]
		public async UniTask SlideTo(Transform target, float duration, CancellationToken cancellationToken)
		{
			if (move != null)
			{
				move.Kill();
			}
			move = DOTween.Sequence().Join(base.transform.DOMove(target.position, duration).SetEase(slideEase)).Join(base.transform.DORotateQuaternion(target.rotation, duration).SetEase(slideEase)).SetLink(base.gameObject);
			await UniTask.WaitWhile(() => move.IsActive(), PlayerLoopTiming.Update, cancellationToken);
		}

		// [recovered] quadratic bezier through apex; roll sin(pi*t)*rollDegrees about the flight direction on top of a slerp to the target rotation
		private void PlaceOnArc(float progress, Vector3 start, Vector3 apex, Quaternion startRotation, Transform target)
		{
			float u = 1f - progress;
			Vector3 position = u * u * start + 2f * u * progress * apex + progress * progress * target.position;
			float roll = Mathf.Sin(progress * (float)Math.PI) * rollDegrees;
			Vector3 axis = Vector3.Normalize(target.position - start);
			Quaternion rollRotation = Quaternion.AngleAxis(roll, axis);
			Quaternion rotation = Quaternion.Slerp(startRotation, target.rotation, progress);
			base.transform.SetPositionAndRotation(position, rollRotation * rotation);
		}
	}
}
