using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.Achievements;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CoroutineRunner;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.EffectsFactory;
using GameScripts.Services.FlyingItemsFactory;
using GameScripts.Services.GraphicsSettingsService;
using GameScripts.Services.InputService;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.LoadingCurtainService;
using GameScripts.Services.LocalizationService;
using GameScripts.Services.PaperDrapeService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SaveGameService;
using GameScripts.Services.SceneLoader;
using GameScripts.Services.SettingsService;
using GameScripts.Services.SteamService;
using GameScripts.Services.TimeService;
using GameScripts.Services.TutorialService;
using GameScripts.Services.UIService;
using GameScripts.Services.UpdateProvider;
using GameScripts.Services.VibrationsService;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.Core.Services
{
	public class ServicesProvider : MonoBehaviour, IService, IInjectable
	{
		// [recovered] static ctor: creation/registration order of every service (30 entries).
		private static readonly ServiceRegistration[] serviceRegistrations = new ServiceRegistration[]
		{
			MonoBehaviour<ServicesProvider, ServicesProvider>(),
			Existing<GameStateMachine, GameStateMachine>(servicesProvider => servicesProvider.gameStateMachine),
			MonoBehaviour<ICoroutineRunner, CoroutineRunner>(),
			MonoBehaviour<IUpdateProvider, UpdateProvider>(),
			Plain<ISceneLoader, SceneLoader>(() => new SceneLoader()),
			MonoBehaviour<SaveGameService, SaveGameService>(),
			Plain<IPlayerProgressService, PlayerProgressService>(() => new PlayerProgressService()),
			Plain<IGraphicsSettingsService, GraphicsSettingsService>(() => new GraphicsSettingsService()),
			MonoBehaviour<IInputService, InputService>(),
			Plain<ICameraService, CameraService>(() => new CameraService()),
			Plain<ICurrencyService, CurrencyService>(() => new CurrencyService()),
			Plain<IUpgradesService, UpgradesService>(() => new UpgradesService()),
			Plain<IAssetsProvider, AssetsProvider>(() => new AssetsProvider()),
			MonoBehaviour<IVibrationsService, VibrationsService>(),
			MonoBehaviour<IAudioService, AudioService>(),
			MonoBehaviour<IEffectsFactory, EffectsFactory>(),
			Plain<IUIService, UIService>(() => new UIService()),
			MonoBehaviour<ILoadingCurtainService, LoadingCurtainService>(),
			Plain<ITutorialService, TutorialService>(() => new TutorialService()),
			Plain<ILevelsService, LevelsFactory>(() => new LevelsFactory()),
			Plain<ITimeService, TimeService>(() => new TimeService()),
			Plain<IFlyingItemsFactory, FlyingItemsFactory>(() => new FlyingItemsFactory()),
			Plain<IConfigsProvider, ConfigsProvider>(() => new ConfigsProvider()),
			Plain<IPaperDrapeService, PaperDrapeService>(() => new PaperDrapeService()),
			Plain<ISettingsService, SettingsService>(() => new SettingsService()),
			Plain<IBugReportService, BugReportService>(() => new BugReportService()),
			Plain<IAnalyticsService, AnalyticsService>(() => new AnalyticsService()),
			Plain<ILocalizationService, LocalizationService>(() => new LocalizationService()),
			Plain<ISteamService, SteamService>(() => new SteamService()),
			Plain<IAchievementsService, AchievementsService>(() => new AchievementsService())
		};

		private Dictionary<Type, IService> services;

		private GameStateMachine gameStateMachine;

		[CompilerGenerated]
		private Action m_OnAllServicesLoaded;

		public static ServicesProvider Instance { get; private set; }

		public event Action OnAllServicesLoaded
		{
			[CompilerGenerated]
			add
			{
				m_OnAllServicesLoaded = (Action)Delegate.Combine(m_OnAllServicesLoaded, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnAllServicesLoaded = (Action)Delegate.Remove(m_OnAllServicesLoaded, value);
			}
		}

		// [recovered]
		private static ServiceRegistration Plain<TService, TImplementation>(Func<TImplementation> createService) where TService : class, IService where TImplementation : class, TService
		{
			return new ServiceRegistration(typeof(TService), typeof(TImplementation), ServiceRegistrationKind.PlainClass, _ => createService());
		}

		// [recovered]
		private static ServiceRegistration MonoBehaviour<TService, TImplementation>() where TService : class, IService where TImplementation : MonoBehaviour, TService
		{
			return new ServiceRegistration(typeof(TService), typeof(TImplementation), ServiceRegistrationKind.MonoBehaviour);
		}

		// [recovered]
		private static ServiceRegistration Existing<TService, TImplementation>(Func<ServicesProvider, TImplementation> getService) where TService : class, IService where TImplementation : class, TService
		{
			return new ServiceRegistration(typeof(TService), typeof(TImplementation), ServiceRegistrationKind.ExistingInstance, servicesProvider => getService(servicesProvider));
		}

		// [recovered]
		public void Initialize(GameStateMachine gameStateMachine)
		{
			this.gameStateMachine = gameStateMachine;
			Instance = this;
			services = new Dictionary<Type, IService>();
			RegisterServices();
			InitializeConfigsProvider();
			TryToInjectParametersForEachService();
			LoadAllServicesData();
		}

		// [recovered]
		private void RegisterServices()
		{
			for (int i = 0; i < serviceRegistrations.Length; i++)
			{
				RegisterService(serviceRegistrations[i]);
			}
		}

		// [recovered] configs must be injected and loaded synchronously before any other service is constructed.
		private void InitializeConfigsProvider()
		{
			ServicesInjector.TryInjectConstructorForTypeHierarchy(GetService<IConfigsProvider>());
			GetService<IConfigsProvider>().LoadConfigsNow();
		}

		// [recovered]
		private void RegisterService(ServiceRegistration registration)
		{
			switch (registration.Kind)
			{
			case ServiceRegistrationKind.PlainClass:
			case ServiceRegistrationKind.ExistingInstance:
				RegisterService(registration.ServiceType, registration.CreateService(this));
				break;
			case ServiceRegistrationKind.MonoBehaviour:
				RegisterServiceMonoBehaviour(registration);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// [recovered]
		private void RegisterService(Type serviceType, IService implementation)
		{
			services.Add(serviceType, implementation);
		}

		// [recovered] MonoBehaviour services live as components on the ServicesProvider prefab hierarchy.
		private IService RegisterServiceMonoBehaviour(ServiceRegistration registration)
		{
			IService service = GetComponentInChildren(registration.ImplementationType) as IService;
			services.Add(registration.ServiceType, service);
			return service;
		}

		// [recovered]
		public TService GetService<TService>() where TService : class, IService
		{
			return (TService)services[typeof(TService)];
		}

		// [recovered]
		public IService GetService(Type serviceType)
		{
			return services[serviceType];
		}

		// [recovered]
		private void TryToInjectParametersForEachService()
		{
			foreach (IService service in services.Values)
			{
				ServicesInjector.TryInjectConstructorForTypeHierarchy(service);
			}
		}

		// [recovered]
		private void LoadAllServicesData()
		{
			foreach (IService service in services.Values)
			{
				if (service is ISaveable saveable)
				{
					saveable.Load();
				}
			}
		}

		// [recovered] player progress is saved last, after every other ISaveable has written into it.
		public void SaveAllServicesData()
		{
			ISaveable playerProgressService = null;
			foreach (IService service in services.Values)
			{
				if (service is IPlayerProgressService)
				{
					playerProgressService = (ISaveable)service;
				}
				else if (service is ISaveable saveable)
				{
					saveable.Save();
				}
			}
			playerProgressService?.Save();
		}
	}
}
