using System;
using System.Collections.Generic;
using GameScripts.Services.TutorialService;
using UnityEngine;

namespace GameScripts.Tutorials
{
	[Serializable]
	public class TutorialsData
	{
		[field: SerializeField]
		public List<TutorialId> CompletedTutorials { get; private set; }

		public bool IsTutorialCompleted(TutorialId id)
		{
			return false;
		}

		public bool AreTutorialsCompleted(TutorialId[] ids)
		{
			return false;
		}
	}
}
