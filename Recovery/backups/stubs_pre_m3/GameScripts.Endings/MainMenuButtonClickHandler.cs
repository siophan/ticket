using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.Endings
{
	public class MainMenuButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private BaseButton button;

		private GameStateMachine gameStateMachine;

		[Inject]
		private void Construct(GameStateMachine gameStateMachine)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnClick()
		{
		}
	}
}
