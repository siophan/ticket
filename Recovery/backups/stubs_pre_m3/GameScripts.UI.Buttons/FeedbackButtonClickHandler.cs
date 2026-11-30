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
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OpenFeedbackPage()
		{
		}
	}
}
