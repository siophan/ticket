using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.StoryNotes
{
	public class StoryNotePaper : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text message;

		private StoryNoteConfig note;

		private void OnDestroy()
		{
		}

		public void Show(StoryNoteConfig note)
		{
		}

		private void ShowInLanguage(Locale language)
		{
		}
	}
}
