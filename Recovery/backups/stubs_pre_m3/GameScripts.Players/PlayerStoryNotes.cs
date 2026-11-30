using System;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;
using GameScripts.StoryNotes;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(PlayerHands))]
	public class PlayerStoryNotes : MonoBehaviour, IInjectable
	{
		private IPlayerProgressService playerProgressService;

		private IInputService inputService;

		private IUIService uiService;

		private IAudioService audioService;

		private ICameraService cameraService;

		private GameStateMachine gameStateMachine;

		private StoryNotesConfig config;

		private PlayerHands hands;

		private int shownExtraNote;

		[CompilerGenerated]
		private Action m_OnNoteRead;

		private StoryNotesData Notes => null;

		private bool CanBringUpNote => false;

		public event Action OnNoteRead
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
		private void Construct(IPlayerProgressService playerProgressService, IInputService inputService, IUIService uiService, IAudioService audioService, ICameraService cameraService, GameStateMachine gameStateMachine, IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void BringUpNextUnreadNote()
		{
		}

		private void ReadShownNote()
		{
		}

		private void ReadShownExtraNote()
		{
		}
	}
}
