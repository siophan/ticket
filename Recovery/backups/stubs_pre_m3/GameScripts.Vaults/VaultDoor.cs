using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Vaults
{
	public class VaultDoor : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCloseAsync_003Ed__39 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public VaultDoor _003C_003E4__this;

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
		private Transform wheel;

		[SerializeField]
		private float wheelTurn;

		[SerializeField]
		private float wheelTurnDuration;

		[SerializeField]
		private float openAngle;

		[SerializeField]
		private float swingDuration;

		[SerializeField]
		private Ease swingEase;

		[SerializeField]
		private float shutSwingDuration;

		[SerializeField]
		private Ease shutSwingEase;

		private IAudioService audioService;

		private ICameraService cameraService;

		private Quaternion closedRotation;

		private Quaternion wheelClosedRotation;

		private Sequence opening;

		private Mesh leaf;

		[CompilerGenerated]
		private Action m_OnSwingOpenStarted;

		public bool IsOpen { get; private set; }

		public bool IsSwingingOpen { get; private set; }

		public bool IsShutting { get; private set; }

		private Quaternion OpenRotation => default;

		private Mesh Leaf => null;

		public event Action OnSwingOpenStarted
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
		private void Construct(IAudioService audioService, ICameraService cameraService)
		{
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void Open()
		{
		}

		public void ShowOpen()
		{
		}

		public void Close()
		{
		}

		[AsyncStateMachine(typeof(_003CCloseAsync_003Ed__39))]
		public UniTask CloseAsync(CancellationToken cancellationToken)
		{
			return default;
		}

		public void ShowClosed()
		{
		}

		public Vector3 GetPushOut(Vector3 position, float radius)
		{
			return default;
		}

		private static Vector3 Flat(Vector3 vector)
		{
			return default;
		}

		private void ShakeLoose()
		{
		}

		private void StandOpen()
		{
		}

		private void PlaySwingStartFeedback()
		{
		}

		private void Slam()
		{
		}

		private void PlayShutFeedback()
		{
		}
	}
}
