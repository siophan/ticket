using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using GameScripts.TicketScanners.Common;
using TMPro;
using UnityEngine;

namespace GameScripts.TicketScanners.Display
{
	public class TicketScannerMultiplierReel : MonoBehaviour
	{
		// Color defaults were constants loaded from data (not visible in Cpp2IL) except landedColor (Color.white);
		// serialized values override them.
		[SerializeField]
		private TMP_Text faceText;

		[SerializeField]
		private string faceFormat = "×{0}"; // [recovered]

		[SerializeField]
		private string waitingFace;

		[SerializeField]
		private Color spinningColor;

		[SerializeField]
		private Color landedColor = Color.white; // [recovered]

		[SerializeField]
		private Color goldenSpinningColor;

		[SerializeField]
		private Color goldenLandedColor;

		[SerializeField]
		private Color jackpotColor;

		[SerializeField]
		private int stepCount = 14; // [recovered]

		[SerializeField]
		private float slowdown = 6f; // [recovered]

		[SerializeField]
		private float landedPunch = 0.4f; // [recovered]

		[SerializeField]
		private float landedPunchDuration = 0.4f; // [recovered]

		private CancellationTokenSource spin;

		private Tween punch;

		private TicketScannerConfig.ScanMultiplier shownFace;

		private bool isShownFaceLanded;

		public bool IsGolden { get; private set; }

		public int SmallestMultiplier { get; private set; } = 1; // [recovered]

		public event Action OnStepped;

		public event Action<int> OnLanded;

		// [recovered]
		private void OnDestroy()
		{
			CancelSpin();
			punch?.Kill();
		}

		// [recovered]
		public void Spin(IReadOnlyList<TicketScannerConfig.ScanMultiplier> faces, int resultIndex, float waitDuration, float spinDuration)
		{
			CancelSpin();
			SmallestMultiplier = FindSmallestMultiplier(faces);
			spin = new CancellationTokenSource();
			SpinAsync(faces, resultIndex, waitDuration, spinDuration, spin.Token).Forget();
		}

		// [recovered]
		public void TurnGold()
		{
			IsGolden = true;
			faceText.color = GetShownFaceColor();
		}

		// [recovered] steps start stepCount faces before the result, each step slower (StepWeight), and land on resultIndex.
		private async UniTaskVoid SpinAsync(IReadOnlyList<TicketScannerConfig.ScanMultiplier> faces, int resultIndex, float waitDuration, float duration, CancellationToken cancellationToken)
		{
			if (waitDuration > 0f)
			{
				ShowWaitingFace();
				await UniTask.Delay(TimeSpan.FromSeconds(waitDuration), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
			}
			int count = faces.Count;
			int faceIndex = ((resultIndex - stepCount) % count + count) % count;
			ShowFace(faces[faceIndex], isLanded: false);
			float firstStepSeconds = duration / TotalStepWeight();
			for (int step = 1; step <= stepCount; step++)
			{
				await UniTask.Delay(TimeSpan.FromSeconds(StepWeight(step) * firstStepSeconds), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
				faceIndex = (faceIndex + 1) % count;
				if (step < stepCount)
				{
					ShowFace(faces[faceIndex], isLanded: false);
					OnStepped?.Invoke();
				}
			}
			Land(faces[faceIndex]);
		}

		// [recovered]
		private float StepWeight(int step)
		{
			float t = stepCount > 1 ? (step - 1f) / (stepCount - 1f) : 1f;
			return (slowdown - 1f) * Mathf.Clamp01(t * t) + 1f;
		}

		// [recovered]
		private float TotalStepWeight()
		{
			float total = 0f;
			for (int step = 1; step <= stepCount; step++)
			{
				total += StepWeight(step);
			}
			return total;
		}

		// [recovered] punch vector read from a Vector3 static (one) scaled by landedPunch; elasticity lost, DOTween default 1 used.
		private void Land(TicketScannerConfig.ScanMultiplier face)
		{
			ShowFace(face, isLanded: true);
			punch?.Kill(complete: true);
			punch = faceText.transform.DOPunchScale(Vector3.one * landedPunch, landedPunchDuration, 1, 1f).SetLink(gameObject);
			OnLanded?.Invoke(face.Multiplier);
		}

		// [recovered]
		private void ShowFace(TicketScannerConfig.ScanMultiplier face, bool isLanded)
		{
			shownFace = face;
			isShownFaceLanded = isLanded;
			faceText.text = string.Format(faceFormat, face.Multiplier);
			faceText.color = GetShownFaceColor();
		}

		// [recovered]
		private void ShowWaitingFace()
		{
			shownFace = null;
			isShownFaceLanded = false;
			faceText.text = waitingFace;
			faceText.color = GetShownFaceColor();
		}

		// [recovered]
		private Color GetShownFaceColor()
		{
			if (shownFace != null && shownFace.IsJackpot)
			{
				return jackpotColor;
			}
			if (!isShownFaceLanded)
			{
				return IsGolden ? goldenSpinningColor : spinningColor;
			}
			return IsGolden ? goldenLandedColor : landedColor;
		}

		// [recovered]
		private static int FindSmallestMultiplier(IReadOnlyList<TicketScannerConfig.ScanMultiplier> faces)
		{
			int smallest = int.MaxValue;
			for (int i = 0; i < faces.Count; i++)
			{
				if (faces[i].Multiplier < smallest)
				{
					smallest = faces[i].Multiplier;
				}
			}
			return smallest;
		}

		// [recovered]
		private void CancelSpin()
		{
			if (spin != null)
			{
				spin.Cancel();
				spin.Dispose();
				spin = null;
			}
		}
	}
}
