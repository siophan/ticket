using GameScripts.Core.Services;
using GameScripts.Core.States;
using GameScripts.Services.LocalizationService;
using UnityEngine;

namespace GameScripts.Core.Common
{
	public class Bootstrapper : MonoBehaviour
	{
		[SerializeField]
		private GameStateMachine gameStateMachine;

		[SerializeField]
		private ServicesProvider servicesProvider;

		private static Bootstrapper Instance { get; set; }

		// [recovered] a second Bootstrapper (Initial scene reloaded) only injects its own scene and dies.
		private void Awake()
		{
			if (Instance != null)
			{
				ServicesInjector.InjectAllGameObjectsInScene(gameObject.scene);
				Destroy(gameObject);
				return;
			}
			Instance = this;
			DontDestroyOnLoad(gameObject);
			servicesProvider.Initialize(gameStateMachine);
			ServicesInjector.InjectAllGameObjectsInScene(gameObject.scene);
			gameStateMachine.Initialize();
		}

		// [recovered]
		private void Start()
		{
			if (Instance != this)
			{
				return;
			}
			servicesProvider.GetService<ILocalizationService>().Initialize();
			gameStateMachine.Enter<BootstrapState>();
		}
	}
}
