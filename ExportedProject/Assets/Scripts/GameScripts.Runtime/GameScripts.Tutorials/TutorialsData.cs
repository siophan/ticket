using System;
using System.Collections.Generic;
using GameScripts.Services.TutorialService;
using UnityEngine;

namespace GameScripts.Tutorials
{
	[Serializable]
	public class TutorialsData
	{
		// [recovered] initializer from .ctor
		[field: SerializeField]
		public List<TutorialId> CompletedTutorials { get; private set; } = new List<TutorialId>();

		// [recovered]
		public bool IsTutorialCompleted(TutorialId id)
		{
			return CompletedTutorials.Contains(id);
		}

		// [recovered]
		public bool AreTutorialsCompleted(TutorialId[] ids)
		{
			for (int i = 0; i < ids.Length; i++)
			{
				if (!CompletedTutorials.Contains(ids[i]))
				{
					return false;
				}
			}
			return true;
		}
	}
}
