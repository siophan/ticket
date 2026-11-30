using System;
using Cpp2ILInjected;

namespace GameScripts.Core.Services;

public struct ServiceRegistration
{
	private readonly Func<ServicesProvider, IService> createService;

	public Type ServiceType => field;

	public Type ImplementationType => field;

	public ServiceRegistrationKind Kind => field;

	public bool HasFactory
	{
		get
		{
			bool flag = (nint)createService < 0;
			bool flag2 = createService == null;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
	}

	public ServiceRegistration(Type serviceType, Type implementationType, ServiceRegistrationKind kind, Func<ServicesProvider, IService> createService = null)
	{
		ServiceType = serviceType;
		ImplementationType = implementationType;
		Func<ServicesProvider, IService> func = default;
		this.createService = func;
		Kind = kind;
	}

	internal IService CreateService(ServicesProvider servicesProvider)
	{
		//IL_0039: Expected Obj, but got I
		//IL_0049: Expected Obj, but got I
		//IL_0059: Expected Obj, but got I
		Func<ServicesProvider, IService> func = createService;
		if (createService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`2<GameScripts.Core.Services.ServicesProvider, GameScripts.Core.Services.IService>)+18]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`2<GameScripts.Core.Services.ServicesProvider, GameScripts.Core.Services.IService>)+28]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`2<GameScripts.Core.Services.ServicesProvider, GameScripts.Core.Services.IService>)+40]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v2 (should have been resolved before IL gen)");
		}
		return (IService)new NullReferenceException();
	}
}
