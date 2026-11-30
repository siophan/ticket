using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using GameScripts.TicketScanners.Common;
using TMPro;
using UnityEngine;

namespace GameScripts.TicketScanners.Display
{
	public class TicketScannerMultiplierReel : MonoBehaviour
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSpinAsync_003Ed__33 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public float waitDuration;

			public TicketScannerMultiplierReel _003C_003E4__this;

			public CancellationToken cancellationToken;

			public int resultIndex;

			public IReadOnlyList<TicketScannerConfig.ScanMultiplier> faces;

			public float duration;

			private int _003CfaceIndex_003E5__2;

			private float _003CfirstStepSeconds_003E5__3;

			private UniTask.Awaiter _003C_003Eu__1;

			private int _003Cstep_003E5__4;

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
		private TMP_Text faceText;

		[SerializeField]
		private string faceFormat;

		[SerializeField]
		private string waitingFace;

		[SerializeField]
		private Color spinningColor;

		[SerializeField]
		private Color landedColor;

		[SerializeField]
		private Color goldenSpinningColor;

		[SerializeField]
		private Color goldenLandedColor;

		[SerializeField]
		private Color jackpotColor;

		[SerializeField]
		private int stepCount;

		[SerializeField]
		private float slowdown;

		[SerializeField]
		private float landedPunch;

		[SerializeField]
		private float landedPunchDuration;

		private CancellationTokenSource spin;

		private Tween punch;

		private TicketScannerConfig.ScanMultiplier shownFace;

		private bool isShownFaceLanded;

		[CompilerGenerated]
		private Action m_OnStepped;

		[CompilerGenerated]
		private Action<int> m_OnLanded;

		public bool IsGolden { get; private set; }

		public int SmallestMultiplier { get; private set; }

		public event Action OnStepped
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

		public event Action<int> OnLanded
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

		private void OnDestroy()
		{
		}

		public void Spin(IReadOnlyList<TicketScannerConfig.ScanMultiplier> faces, int resultIndex, float waitDuration, float spinDuration)
		{
		}

		public void TurnGold()
		{
		}

		[AsyncStateMachine(typeof(_003CSpinAsync_003Ed__33))]
		private UniTaskVoid SpinAsync(IReadOnlyList<TicketScannerConfig.ScanMultiplier> faces, int resultIndex, float waitDuration, float duration, CancellationToken cancellationToken)
		{
			return default;
		}

		private float StepWeight(int step)
		{
			return 0f;
		}

		private float TotalStepWeight()
		{
			return 0f;
		}

		private void Land(TicketScannerConfig.ScanMultiplier face)
		{
		}

		private void ShowFace(TicketScannerConfig.ScanMultiplier face, bool isLanded)
		{
		}

		private void ShowWaitingFace()
		{
		}

		private Color GetShownFaceColor()
		{
			return default;
		}

		private static int FindSmallestMultiplier(IReadOnlyList<TicketScannerConfig.ScanMultiplier> faces)
		{
			return 0;
		}

		private void CancelSpin()
		{
		}
	}
}
