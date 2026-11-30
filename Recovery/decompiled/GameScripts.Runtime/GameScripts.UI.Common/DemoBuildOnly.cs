using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.UI.Common;

public class DemoBuildOnly : MonoBehaviour, IInjectable
{
	private void Construct(IConfigsProvider configsProvider)
	{
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
		bool active = default;
		gameObject.SetActive(active);
	}
}
