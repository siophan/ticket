using System.Collections;
using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Services.CoroutineRunner;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	public class ContentSizeFitterUpdater : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private bool forceUpdate;

		private ICoroutineRunner coroutineRunner;

		private readonly List<RectTransform> rectTransforms = new List<RectTransform>();

		private bool isInitialized;

		[Inject]
		private void Construct(ICoroutineRunner coroutineRunner) // [recovered]
		{
			this.coroutineRunner = coroutineRunner;
		}

		private void Awake() // [recovered]
		{
			Initialize();
		}

		private void Initialize() // [recovered]
		{
			if (isInitialized)
			{
				return;
			}
			isInitialized = true;
			ContentSizeFitter[] fitters = GetComponentsInChildren<ContentSizeFitter>();
			for (int i = 0; i < fitters.Length; i++)
			{
				rectTransforms.Add(fitters[i].GetComponent<RectTransform>());
			}
		}

		public void ForceUpdate() // [recovered]
		{
			Initialize();
			for (int i = 0; i < rectTransforms.Count; i++)
			{
				if (!forceUpdate)
				{
					LayoutRebuilder.MarkLayoutForRebuild(rectTransforms[i]);
				}
				else
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransforms[i]);
				}
			}
		}

		public void ForceUpdateNextFrame() // [recovered]
		{
			coroutineRunner.StartCoroutine(Update());

			IEnumerator Update()
			{
				for (int i = 0; i < 8; i++)
				{
					yield return null;
					ForceUpdate();
				}
			}
		}
	}
}
