using System;

namespace GameScripts.Core.Services
{
	public readonly struct ServiceRegistration
	{
		private readonly Func<ServicesProvider, IService> createService;

		public Type ServiceType { get; }

		public Type ImplementationType { get; }

		public ServiceRegistrationKind Kind { get; }

		// [recovered]
		public bool HasFactory => createService != null;

		// [recovered]
		public ServiceRegistration(Type serviceType, Type implementationType, ServiceRegistrationKind kind, Func<ServicesProvider, IService> createService = null)
		{
			this.createService = createService;
			ServiceType = serviceType;
			ImplementationType = implementationType;
			Kind = kind;
		}

		// [recovered]
		internal IService CreateService(ServicesProvider servicesProvider)
		{
			return createService(servicesProvider);
		}
	}
}
