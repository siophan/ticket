using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class MenuFocus : MonoBehaviour, IInjectable
	{
		private readonly List<FocusMenu> menus;

		private IInputService inputService;

		private FocusMenu Top => null;

		private static GameObject Selected => null;

		[Inject]
		private void Construct(IInputService inputService)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		public void Open(FocusMenu menu)
		{
		}

		public void Close(FocusMenu menu)
		{
		}

		private void FollowScheme(ControlScheme scheme)
		{
		}
	}
}
