using DG.Tweening;
using GameScripts.Cameras;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Utilities.Extensions;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.StoryNotes
{
	public class StoryNotePickup : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private bool isExtraNote;

		[SerializeField]
		private int noteIndex = 15; // [recovered] initializer from .ctor

		[SerializeField]
		private TMP_Text writing;

		[SerializeField]
		private Collider aimCollider;

		[SerializeField]
		[Unit(Units.Second)]
		private float takeDuration = 0.2f; // [recovered] initializer from .ctor

		private IPlayerProgressService playerProgressService;

		private ICameraService cameraService;

		private StoryNotesConfig config;

		private bool isDemo;

		private Vector3 lyingScale;

		// [recovered]
		private StoryNotesData Notes => playerProgressService.PlayerProgress.StoryNotes;

		// [recovered]
		private StoryNoteConfig Note => (isExtraNote ? config.ExtraNotes : config.Notes)[noteIndex];

		// [recovered]
		public bool IsTaken
		{
			get
			{
				if (isExtraNote)
				{
					return Notes.FoundExtraNotes.Contains(noteIndex);
				}
				return Notes.HandedOutCount > noteIndex;
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider, ICameraService cameraService)
		{
			this.playerProgressService = playerProgressService;
			this.cameraService = cameraService;
			config = configsProvider.GetConfig<StoryNotesConfig>();
			isDemo = configsProvider.GetConfig<GameConfig>().IsDemo;
		}

		// [recovered]
		private void Awake()
		{
			lyingScale = transform.localScale;
		}

		// [recovered]
		private void Start()
		{
			if (IsTaken || (isDemo && !Note.IsInDemo))
			{
				gameObject.SetActive(false);
				return;
			}
			ShowWriting();
			LocalizationSettings.SelectedLocaleChanged += ShowWritingInLanguage;
		}

		// [recovered]
		private void OnDestroy()
		{
			LocalizationSettings.SelectedLocaleChanged -= ShowWritingInLanguage;
		}

		// [recovered]
		private void ShowWriting()
		{
			writing.text = Note.Message.GetLocalizedStringOrEmpty();
		}

		// [recovered]
		private void ShowWritingInLanguage(Locale language)
		{
			ShowWriting();
		}

		// [recovered]
		public void Take()
		{
			aimCollider.enabled = false;
			cameraService.PlayShake(CameraShakeId.StoryNoteFound, transform.position);
			if (!isExtraNote)
			{
				Notes.HandOutThrough(noteIndex);
			}
			else
			{
				Notes.FindExtraNote(noteIndex);
			}
			playerProgressService.Save();
			transform.DOKill();
			transform.DOScale(0f, takeDuration).SetEase(Ease.InCubic).SetLink(gameObject).OnComplete(() => gameObject.SetActive(false));
		}
	}
}
