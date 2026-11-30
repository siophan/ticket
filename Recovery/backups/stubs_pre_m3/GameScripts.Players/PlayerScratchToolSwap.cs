using System;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.UIService;
using GameScripts.Tools;
using GameScripts.UI.Common;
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

		[Inject]
		private void Construct(IUIService uiService, IAudioService audioService, IConfigsProvider configsProvider)
		{
		}

		private void OnDestroy()
		{
		}

		public void PlayInHand(ScratchTool oldTool, ScratchTool newTool, string pocketLine, string gainLine, Action<ScratchTool> releaseOldTool)
		{
		}

		public void PlayOffFoil(ScratchTool oldTool, string pocketLine, string gainLine, Action<ScratchTool> releaseOldTool)
		{
		}

		public void CutShort()
		{
		}

		private void RaiseFromPocket(ScratchTool tool)
		{
		}

		private Tween MoveTo(ScratchTool tool, Transform point, Ease ease)
		{
			return null;
		}

		private static void GetPose(ScratchTool tool, Transform point, out Vector3 position, out Quaternion rotation)
		{
			position = default;
			rotation = default;
		}

		private void PutRaisedToolAway()
		{
		}

		private void ReleasePocketedTool()
		{
		}

		private void ShowLines(string firstLine, float firstDelay, string secondLine, float secondDelay, float hideDelay)
		{
		}

		private static void ShowLine(InteractionPromptView caption, string line)
		{
		}
	}
}
