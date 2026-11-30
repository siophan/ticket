using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Services.CoroutineRunner;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class ContentSizeFitterUpdater : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private bool forceUpdate;

		private ICoroutineRunner coroutineRunner;

		private readonly List<RectTransform> rectTransforms;

		private bool isInitialized;

		[Inject]
		private void Construct(ICoroutineRunner coroutineRunner)
		{
		}

		private void Awake()
		{
		}

		private void Initialize()
		{
		}

		public void ForceUpdate()
		{
		}

		public void ForceUpdateNextFrame()
		{
		}
	}
}
