using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.UI.Buttons
{
	public class FeedbackButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private BaseButton button;

		private string feedbackUrl;

		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
			// [recovered]
			feedbackUrl = configsProvider.GetConfig<GameConfig>().FeedbackUrl;
			enabled = true;
			gameObject.SetActive(!string.IsNullOrWhiteSpace(feedbackUrl));
		}

		private void OnEnable()
		{
			// [recovered]
			button.OnClickUp += OpenFeedbackPage;
		}

		private void OnDisable()
		{
			// [recovered]
			button.OnClickUp -= OpenFeedbackPage;
		}

		private void OpenFeedbackPage()
		{
			// [recovered]
			Application.OpenURL(feedbackUrl);
		}
	}
}
