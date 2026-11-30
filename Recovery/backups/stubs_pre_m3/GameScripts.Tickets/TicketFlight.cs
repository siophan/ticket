using System.Diagnostics;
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
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CFlyTo_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TicketFlight _003C_003E4__this;

			public Transform target;

			public Transform newParent;

			public float duration;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSlideTo_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TicketFlight _003C_003E4__this;

			public Transform target;

			public float duration;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		private TrailRenderer trail;

		[SerializeField]
		private ParticleSystem glitter;

		[SerializeField]
		private ParticlesBoxCollision glitterCollision;

		[SerializeField]
		private float arcHeight;

		[SerializeField]
		private float rollDegrees;

		[SerializeField]
		private Ease flightEase;

		[SerializeField]
		private Ease slideEase;

		private Ticket ticket;

		private Tween move;

		private Ticket Ticket => null;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(_003CFlyTo_003Ed__13))]
		public UniTask FlyTo(Transform target, Transform newParent, float duration, CancellationToken cancellationToken)
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CSlideTo_003Ed__14))]
		public UniTask SlideTo(Transform target, float duration, CancellationToken cancellationToken)
		{
			return default;
		}

		private void PlaceOnArc(float progress, Vector3 start, Vector3 apex, Quaternion startRotation, Transform target)
		{
		}
	}
}
