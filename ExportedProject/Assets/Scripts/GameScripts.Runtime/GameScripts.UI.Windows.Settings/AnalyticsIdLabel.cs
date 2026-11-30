using System.Text;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Settings
{
	public class AnalyticsIdLabel : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private TMP_Text label;

		// [recovered] ctor initializer
		[SerializeField]
		private LocalizedString format = new LocalizedString();

		private IAnalyticsService analyticsService;

		[Inject]
		// [recovered]
		private void Construct(IAnalyticsService analyticsService)
		{
			this.analyticsService = analyticsService;
		}

		// [recovered] [recovered:fix] the IL checks analyticsService and the id for null (Analytics is not restored, PlayerId is null)
		private void Start()
		{
			format.Arguments = new object[1] { Grouped(analyticsService?.PlayerId) };
			format.StringChanged += ShowLabel;
		}

		// [recovered]
		private void OnDestroy()
		{
			format.StringChanged -= ShowLabel;
		}

		// [recovered]
		private void ShowLabel(string text)
		{
			label.text = text;
		}

		// [recovered]
		private static string Grouped(string id)
		{
			if (id == null) return string.Empty;
			StringBuilder stringBuilder = new StringBuilder(id.Length + id.Length / 4);
			for (int i = 0; i < id.Length; i++)
			{
				if (i > 0 && i % 4 == 0)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(char.ToUpperInvariant(id[i]));
			}
			return stringBuilder.ToString();
		}
	}
}
