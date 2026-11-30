using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using UnityEngine;

namespace GameScripts.Core.Services
{
	public class ServicesProvider : MonoBehaviour, IService, IInjectable
	{
		private static readonly ServiceRegistration[] serviceRegistrations;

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
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private static ServiceRegistration Plain<TService, TImplementation>(Func<TImplementation> createService) where TService : class, IService where TImplementation : class, TService
		{
			return default;
		}

		private static ServiceRegistration MonoBehaviour<TService, TImplementation>() where TService : class, IService where TImplementation : MonoBehaviour, TService
		{
			return default;
		}

		private static ServiceRegistration Existing<TService, TImplementation>(Func<ServicesProvider, TImplementation> getService) where TService : class, IService where TImplementation : class, TService
		{
			return default;
		}

		public void Initialize(GameStateMachine gameStateMachine)
		{
		}

		private void RegisterServices()
		{
		}

		private void InitializeConfigsProvider()
		{
		}

		private void RegisterService(ServiceRegistration registration)
		{
		}

		private void RegisterService(Type serviceType, IService implementation)
		{
		}

		private IService RegisterServiceMonoBehaviour(ServiceRegistration registration)
		{
			return null;
		}

		public TService GetService<TService>() where TService : class, IService
		{
			return null;
		}

		public IService GetService(Type serviceType)
		{
			return null;
		}

		private void TryToInjectParametersForEachService()
		{
		}

		private void LoadAllServicesData()
		{
		}

		public void SaveAllServicesData()
		{
		}
	}
}
