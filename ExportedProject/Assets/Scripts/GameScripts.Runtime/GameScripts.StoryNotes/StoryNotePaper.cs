using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.StoryNotes
{
	public class StoryNotePaper : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text message;

		private StoryNoteConfig note;

		// [recovered]
		private void OnDestroy()
		{
			LocalizationSettings.SelectedLocaleChanged -= ShowInLanguage;
		}

		// [recovered]
		public void Show(StoryNoteConfig note)
		{
			this.note = note;
			message.text = note.Message.GetLocalizedStringOrEmpty();
			LocalizationSettings.SelectedLocaleChanged -= ShowInLanguage;
			LocalizationSettings.SelectedLocaleChanged += ShowInLanguage;
		}

		// [recovered]
		private void ShowInLanguage(Locale language)
		{
			message.text = note.Message.GetLocalizedStringOrEmpty();
		}
	}
}
