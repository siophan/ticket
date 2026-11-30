using System;
using System.Collections.Generic;
using Cpp2ILInjected;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client;

[Serializable]
public class CubequadSessionEvents
{
	public CubequadSessionEnvelope envelope;

	public List<CubequadEvent> events;

	public CubequadSessionEvents()
	{
		List<CubequadEvent> list = new List<CubequadEvent>();
		events = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
