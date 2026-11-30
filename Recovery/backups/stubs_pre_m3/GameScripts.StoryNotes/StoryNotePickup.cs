using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.StoryNotes
{
	public class StoryNotePickup : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private bool isExtraNote;

		[SerializeField]
		private int noteIndex;

		[SerializeField]
		private TMP_Text writing;

		[SerializeField]
		private Collider aimCollider;

		[SerializeField]
		[Unit(Units.Second)]
		private float takeDuration;

		private IPlayerProgressService playerProgressService;

		private ICameraService cameraService;

		private StoryNotesConfig config;

		private bool isDemo;

		private Vector3 lyingScale;

		private StoryNotesData Notes => null;

		private StoryNoteConfig Note => null;

		public bool IsTaken => false;

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider, ICameraService cameraService)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void ShowWriting()
		{
		}

		private void ShowWritingInLanguage(Locale language)
		{
		}

		public void Take()
		{
		}
	}
}
