using System;

namespace GameScripts.Core.Services
{
	public readonly struct ServiceRegistration
	{
		private readonly Func<ServicesProvider, IService> createService;

		public Type ServiceType { get; }

		public Type ImplementationType { get; }

		public ServiceRegistrationKind Kind { get; }

		public bool HasFactory => false;

		public ServiceRegistration(Type serviceType, Type implementationType, ServiceRegistrationKind kind, Func<ServicesProvider, IService> createService = null)
		{
			this.createService = null;
			ServiceType = null;
			ImplementationType = null;
			Kind = ServiceRegistrationKind.PlainClass;
		}

		internal IService CreateService(ServicesProvider servicesProvider)
		{
			return null;
		}
	}
}
