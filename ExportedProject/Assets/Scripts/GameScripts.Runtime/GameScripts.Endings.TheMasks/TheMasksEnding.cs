using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Owners;
using GameScripts.Players;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.UI.Windows;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Endings.TheMasks
{
	public class TheMasksEnding : VaultEndingContent, IInjectable
	{
		[SerializeField]
		private OwnerMask[] masks;

		[SerializeField]
		private PortraitEyesView portraitView;

		private TheMasksConfig config;

		private IUIService uiService;

		private IAudioService audioService;

		private ICameraService cameraService;

		private ILevelsService levelsService;

		private OwnerMask pickedMask;

		private Player wearer;

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, IUIService uiService, IAudioService audioService, ICameraService cameraService, ILevelsService levelsService)
		{
			config = configsProvider.GetConfig<TheMasksConfig>();
			this.uiService = uiService;
			this.audioService = audioService;
			this.cameraService = cameraService;
			this.levelsService = levelsService;
		}

		// [recovered]
		private void Awake()
		{
			for (int i = 0; i < masks.Length; i++)
			{
				masks[i].Show();
			}
		}

		// [recovered]
		private void OnEnable()
		{
			for (int i = 0; i < masks.Length; i++)
			{
				masks[i].OnPicked += Pick;
			}
		}

		// [recovered]
		private void OnDisable()
		{
			for (int i = 0; i < masks.Length; i++)
			{
				masks[i].OnPicked -= Pick;
			}
			portraitView.GiveBack();
			HUD hud = uiService.HUD;
			if (hud != null)
			{
				hud.EyeHoles.HideNow();
			}
			if ((bool)wearer)
			{
				wearer.Movement.EnableMoveInput();
				wearer.Look.EnableLookInput();
			}
			wearer = null;
		}

		// [recovered]
		public override async UniTask PlayAsync(Player player, CancellationToken cancellationToken)
		{
			pickedMask = null;
			EnablePicking();
			await UniTask.WaitUntil(() => pickedMask != null, PlayerLoopTiming.Update, cancellationToken);
			DisablePicking();
			await PutOnAsync(player, pickedMask, cancellationToken);
			await LookOutOfPortraitAsync(player, pickedMask.Owner, cancellationToken);
		}

		// [recovered]
		private async UniTask PutOnAsync(Player player, OwnerMask mask, CancellationToken cancellationToken)
		{
			wearer = player;
			player.Movement.DisableMoveInput();
			player.Look.DisableLookInput();
			mask.RiseToFace(player.Look.EyePosition, player.Look.EyeRotation, config.FaceDistance, config.RiseDuration, config.RiseEase);
			float closeInDuration = Mathf.Min(config.RiseDuration, config.CloseInDuration);
			await DelayAsync(config.RiseDuration - closeInDuration, cancellationToken);
			uiService.HUD.EyeHoles.Show(mask.EyeHoles, closeInDuration);
			await DelayAsync(closeInDuration, cancellationToken);
			mask.HideModel();
			audioService.PlayAtListener(SoundId.MaskPutOn, 1f);
			await DelayAsync(config.VaultLookTime, cancellationToken);
		}

		// [recovered] interface slots mapped via vtables (LevelsFactory.CurrentLevel, CameraService.MainCamera); lambda reads brain.IsBlending (inferred from the getter shape)
		private async UniTask LookOutOfPortraitAsync(Player player, OwnerId owner, CancellationToken cancellationToken)
		{
			EyeHolesView eyeHoles = uiService.HUD.EyeHoles;
			eyeHoles.ShutHoles(config.BlinkShutDuration);
			await DelayAsync(config.BlinkShutDuration, cancellationToken);
			portraitView.Take(levelsService.CurrentLevel.GetPortrait(owner).Eyes, player.Look, config.TurnYawLimit, config.TurnPitchLimit);
			await DelayAsync(config.DarkTime, cancellationToken);
			CinemachineBrain brain = cameraService.MainCamera.CinemachineBrain;
			await UniTask.WaitWhile(() => brain.IsBlending, PlayerLoopTiming.Update, cancellationToken);
			eyeHoles.OpenHoles(config.BlinkOpenDuration);
			await DelayAsync(config.PortraitViewTime, cancellationToken);
		}

		// [recovered]
		private void EnablePicking()
		{
			for (int i = 0; i < masks.Length; i++)
			{
				masks[i].EnablePicking();
			}
		}

		// [recovered]
		private void DisablePicking()
		{
			for (int i = 0; i < masks.Length; i++)
			{
				masks[i].DisablePicking();
			}
		}

		// [recovered]
		private void Pick(OwnerMask mask)
		{
			if (pickedMask == null)
			{
				pickedMask = mask;
			}
		}

		// [recovered]
		private static UniTask DelayAsync(float seconds, CancellationToken cancellationToken)
		{
			return UniTask.Delay(TimeSpan.FromSeconds(seconds), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
		}
	}
}
