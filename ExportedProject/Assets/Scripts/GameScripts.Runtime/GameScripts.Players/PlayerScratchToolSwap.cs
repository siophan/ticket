using System;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.UIService;
using GameScripts.Tools;
using GameScripts.UI.Common;
using GameScripts.UI.Windows;
using UnityEngine;

namespace GameScripts.Players
{
	public class PlayerScratchToolSwap : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Transform handPoint;

		[SerializeField]
		private Transform pocketPoint;

		private IUIService uiService;

		private IAudioService audioService;

		private ScratchToolsConfig config;

		private Sequence motion;

		private Sequence lines;

		private ScratchTool pocketedTool;

		private Action<ScratchTool> releasePocketedTool;

		private ScratchTool raisedTool;

		// [recovered]
		[Inject]
		private void Construct(IUIService uiService, IAudioService audioService, IConfigsProvider configsProvider)
		{
			this.uiService = uiService;
			this.audioService = audioService;
			config = configsProvider.GetConfig<ScratchToolsConfig>();
		}

		// [recovered]
		private void OnDestroy()
		{
			if (motion != null)
			{
				motion.Kill();
			}
			if (releasePocketedTool != null)
			{
				Action<ScratchTool> release = releasePocketedTool;
				ScratchTool released = pocketedTool;
				releasePocketedTool = null;
				pocketedTool = null;
				release(released);
			}
			if (lines != null && lines.IsActive())
			{
				lines.Kill();
				HUD hud = uiService?.HUD;
				if ((bool)hud)
				{
					hud.Caption.HideNow();
				}
			}
		}

		// [recovered:inferred] sound id (ScratchToolPocketed) and the caption delays passed to ShowLines were lost
		public void PlayInHand(ScratchTool oldTool, ScratchTool newTool, string pocketLine, string gainLine, Action<ScratchTool> releaseOldTool)
		{
			CutShort();
			pocketedTool = oldTool;
			releasePocketedTool = releaseOldTool;
			raisedTool = newTool;
			motion = DOTween.Sequence()
				.AppendCallback(() => RaiseFromPocket(oldTool))
				.Append(MoveTo(oldTool, handPoint, Ease.OutBack))
				.AppendInterval(config.OldToolShowDuration)
				.AppendCallback(() => audioService.PlayAttached(SoundId.ScratchToolPocketed, oldTool.transform))
				.Append(MoveTo(oldTool, pocketPoint, Ease.InBack))
				.AppendCallback(ReleasePocketedTool)
				.AppendCallback(() => RaiseFromPocket(newTool))
				.Append(MoveTo(newTool, handPoint, Ease.OutBack))
				.AppendInterval(config.NewToolShowDuration)
				.Append(MoveTo(newTool, pocketPoint, Ease.InBack))
				.AppendCallback(PutRaisedToolAway)
				.OnComplete(() => motion = null)
				.SetLink(gameObject);
			float firstDelay = config.SwapMoveDuration + config.OldToolShowDuration;
			ShowLines(pocketLine, firstDelay, gainLine, config.SwapMoveDuration * 2f, config.NewToolShowDuration + config.SwapMoveDuration);
		}

		// [recovered:inferred] ease and the caption delays passed to ShowLines were lost
		public void PlayOffFoil(ScratchTool oldTool, string pocketLine, string gainLine, Action<ScratchTool> releaseOldTool)
		{
			CutShort();
			pocketedTool = oldTool;
			releasePocketedTool = releaseOldTool;
			oldTool.StopScratching();
			oldTool.ShowInHand();
			Transform parent = oldTool.transform.parent;
			Vector3 offset = parent.InverseTransformVector(pocketPoint.position - handPoint.position);
			Vector3 target = oldTool.transform.localPosition + offset;
			motion = DOTween.Sequence()
				.Append(oldTool.transform.DOLocalMove(target, config.SwapMoveDuration).SetEase(Ease.InBack))
				.AppendCallback(ReleasePocketedTool)
				.OnComplete(() => motion = null)
				.SetLink(gameObject);
			ShowLines(pocketLine, 0f, gainLine, config.SwapMoveDuration, config.NewToolShowDuration);
		}

		// [recovered]
		public void CutShort()
		{
			if (motion != null)
			{
				motion.Kill();
			}
			if ((bool)pocketedTool)
			{
				pocketedTool.HideFromHand();
			}
			if (releasePocketedTool != null)
			{
				Action<ScratchTool> release = releasePocketedTool;
				ScratchTool released = pocketedTool;
				releasePocketedTool = null;
				pocketedTool = null;
				release(released);
			}
			raisedTool = null;
		}

		// [recovered:inferred] sound id (ScratchToolRaised) lost; call is PlayAttached by vtable slot
		private void RaiseFromPocket(ScratchTool tool)
		{
			GetPose(tool, pocketPoint, out Vector3 position, out Quaternion rotation);
			tool.transform.SetLocalPositionAndRotation(position, rotation);
			tool.ShowInHand();
			audioService.PlayAttached(SoundId.ScratchToolRaised, tool.transform);
		}

		// [recovered:inferred] the call after DOLocalMove is taken to be SetEase(ease)
		private Tween MoveTo(ScratchTool tool, Transform point, Ease ease)
		{
			GetPose(tool, point, out Vector3 position, out Quaternion _);
			return tool.transform.DOLocalMove(position, config.SwapMoveDuration).SetEase(ease);
		}

		// [recovered:inferred] math garbled; rebuilt as "place the tool so its hand grip sits on point", in parent space
		private static void GetPose(ScratchTool tool, Transform point, out Vector3 position, out Quaternion rotation)
		{
			Transform grip = tool.HandGrip;
			Quaternion worldRotation = point.rotation * Quaternion.Inverse(grip.localRotation);
			Vector3 worldPosition = point.position - worldRotation * grip.localPosition;
			Transform parent = tool.transform.parent;
			position = parent.InverseTransformPoint(worldPosition);
			rotation = Quaternion.Inverse(parent.rotation) * worldRotation;
		}

		// [recovered]
		private void PutRaisedToolAway()
		{
			if ((bool)raisedTool)
			{
				raisedTool.HideFromHand();
			}
			raisedTool = null;
		}

		// [recovered]
		private void ReleasePocketedTool()
		{
			if (releasePocketedTool != null)
			{
				Action<ScratchTool> release = releasePocketedTool;
				ScratchTool released = pocketedTool;
				releasePocketedTool = null;
				pocketedTool = null;
				release(released);
			}
		}

		// [recovered]
		private void ShowLines(string firstLine, float firstDelay, string secondLine, float secondDelay, float hideDelay)
		{
			if (lines != null)
			{
				lines.Kill();
			}
			InteractionPromptView caption = uiService.HUD.Caption;
			lines = DOTween.Sequence()
				.AppendInterval(firstDelay)
				.AppendCallback(() => ShowLine(caption, firstLine))
				.AppendInterval(secondDelay)
				.AppendCallback(() => ShowLine(caption, secondLine))
				.AppendInterval(hideDelay)
				.AppendCallback(caption.Hide)
				.SetLink(gameObject);
		}

		// [recovered]
		private static void ShowLine(InteractionPromptView caption, string line)
		{
			if (!string.IsNullOrEmpty(line))
			{
				caption.ShowCaption(line);
			}
		}
	}
}
