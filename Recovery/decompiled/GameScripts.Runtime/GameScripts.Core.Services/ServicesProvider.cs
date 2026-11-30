using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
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

namespace GameScripts.Core.Services;

public class ServicesProvider : MonoBehaviour, IService, IInjectable
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal GameStateMachine _003C_002Ecctor_003Eb__25_0(ServicesProvider servicesProvider)
		{
			if ((object)servicesProvider != null)
			{
				return servicesProvider.gameStateMachine;
			}
			return (GameStateMachine)(object)new NullReferenceException();
		}

		internal SceneLoader _003C_002Ecctor_003Eb__25_1()
		{
			return new SceneLoader();
		}

		internal PlayerProgressService _003C_002Ecctor_003Eb__25_2()
		{
			return new PlayerProgressService();
		}

		internal GraphicsSettingsService _003C_002Ecctor_003Eb__25_3()
		{
			return new GraphicsSettingsService();
		}

		internal CameraService _003C_002Ecctor_003Eb__25_4()
		{
			return new CameraService();
		}

		internal CurrencyService _003C_002Ecctor_003Eb__25_5()
		{
			return new CurrencyService();
		}

		internal UpgradesService _003C_002Ecctor_003Eb__25_6()
		{
			return new UpgradesService();
		}

		internal AssetsProvider _003C_002Ecctor_003Eb__25_7()
		{
			return new AssetsProvider();
		}

		internal UIService _003C_002Ecctor_003Eb__25_8()
		{
			return new UIService();
		}

		internal TutorialService _003C_002Ecctor_003Eb__25_9()
		{
			return new TutorialService();
		}

		internal LevelsFactory _003C_002Ecctor_003Eb__25_10()
		{
			return new LevelsFactory();
		}

		internal TimeService _003C_002Ecctor_003Eb__25_11()
		{
			return new TimeService();
		}

		internal FlyingItemsFactory _003C_002Ecctor_003Eb__25_12()
		{
			return new FlyingItemsFactory();
		}

		internal ConfigsProvider _003C_002Ecctor_003Eb__25_13()
		{
			return new ConfigsProvider();
		}

		internal PaperDrapeService _003C_002Ecctor_003Eb__25_14()
		{
			return new PaperDrapeService();
		}

		internal SettingsService _003C_002Ecctor_003Eb__25_15()
		{
			return new SettingsService();
		}

		internal BugReportService _003C_002Ecctor_003Eb__25_16()
		{
			BugReportService bugReportService = new BugReportService();
			Dictionary<string, int> cheatsUsed = new Dictionary<string, int>();
			bugReportService.cheatsUsed = cheatsUsed;
			List<LogEntry> entries = new List<LogEntry>();
			bugReportService.entries = entries;
			bugReportService._002Ector();
			return bugReportService;
		}

		internal AnalyticsService _003C_002Ecctor_003Eb__25_17()
		{
			return new AnalyticsService();
		}

		internal LocalizationService _003C_002Ecctor_003Eb__25_18()
		{
			return new LocalizationService();
		}

		internal SteamService _003C_002Ecctor_003Eb__25_19()
		{
			return new SteamService();
		}

		internal AchievementsService _003C_002Ecctor_003Eb__25_20()
		{
			return new AchievementsService();
		}
	}

	private sealed class _003C_003Ec__DisplayClass10_0<TService, TImplementation> where TService : class, IService where TImplementation : class, TService
	{
		public Func<TImplementation> createService;

		internal IService _003CPlain_003Eb__0(ServicesProvider _)
		{
			//IL_0039: Expected Obj, but got I
			//IL_0049: Expected Obj, but got I
			//IL_0059: Expected Obj, but got I
			Func<TImplementation> func = createService;
			if (createService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`1<TImplementation>)+18]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`1<TImplementation>)+28]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`1<TImplementation>)+40]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v2 (should have been resolved before IL gen)");
			}
			return (IService)new NullReferenceException();
		}
	}

	private sealed class _003C_003Ec__DisplayClass12_0<TService, TImplementation> where TService : class, IService where TImplementation : class, TService
	{
		public Func<ServicesProvider, TImplementation> getService;

		internal IService _003CExisting_003Eb__0(ServicesProvider servicesProvider)
		{
			//IL_0039: Expected Obj, but got I
			//IL_0049: Expected Obj, but got I
			//IL_0059: Expected Obj, but got I
			Func<ServicesProvider, TImplementation> func = getService;
			if (getService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`2<GameScripts.Core.Services.ServicesProvider, TImplementation>)+18]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`2<GameScripts.Core.Services.ServicesProvider, TImplementation>)+28]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`2<GameScripts.Core.Services.ServicesProvider, TImplementation>)+40]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v2 (should have been resolved before IL gen)");
			}
			return (IService)new NullReferenceException();
		}
	}

	private static readonly ServiceRegistration[] serviceRegistrations;

	private Dictionary<Type, IService> services;

	private GameStateMachine gameStateMachine;

	private Action m_OnAllServicesLoaded;

	public static ServicesProvider Instance
	{
		get
		{
			//IL_0013: Expected I, but got Obj
			//IL_0028: Expected Obj, but got I
			//IL_0035: Expected Obj, but got I
			nint num = (nint)typeof(ServicesProvider);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rax_v3 (Il2CppClass<GameScripts.Core.Services.ServicesProvider>)+98]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rax_v4+8]");
			return (ServicesProvider)0;
		}
		private set
		{
			//IL_0013: Expected I, but got Obj
			//IL_0028: Expected Obj, but got I
			nint num = (nint)typeof(ServicesProvider);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rax_v3 (Il2CppClass<GameScripts.Core.Services.ServicesProvider>)+98]");
			object obj = 0;
		}
	}

	public event Action OnAllServicesLoaded
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnAllServicesLoaded;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnAllServicesLoaded;
				Delegate obj4;
				if ((object)obj == this.m_OnAllServicesLoaded)
				{
					this.m_OnAllServicesLoaded = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnAllServicesLoaded;
				}
				object obj5 = this + 48;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnAllServicesLoaded;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnAllServicesLoaded;
				Delegate obj4;
				if ((object)obj == this.m_OnAllServicesLoaded)
				{
					this.m_OnAllServicesLoaded = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnAllServicesLoaded;
				}
				object obj5 = this + 48;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private unsafe static ServiceRegistration Plain<TService, TImplementation>(Func<TImplementation> createService) where TService : class, IService where TImplementation : class, TService
	{
		//IL_00dd: Expected VT, but got Obj
		//IL_006f: Expected VT, but got I
		//IL_007a: Expected VT, but got I
		//IL_00a1: Expected native int or pointer, but got VT
		//IL_00ab: Expected native int or pointer, but got VT
		//IL_00c5: Expected native int or pointer, but got VT
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ r8 (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		object CS_0024_003C_003E8__locals3 = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F3A20");
		if (CS_0024_003C_003E8__locals3 != null)
		{
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			Func<ServicesProvider, IService> func = (ServicesProvider _) =>
			{
				//IL_0039: Expected Obj, but got I
				//IL_0049: Expected Obj, but got I
				//IL_0059: Expected Obj, but got I
				Func<TImplementation> createService3 = ((_003C_003Ec__DisplayClass10_0<TService, TImplementation>)CS_0024_003C_003E8__locals3).createService;
				if (((_003C_003Ec__DisplayClass10_0<TService, TImplementation>)CS_0024_003C_003E8__locals3).createService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`1<TImplementation>)+18]");
					object obj = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`1<TImplementation>)+28]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`1<TImplementation>)+40]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v2 (should have been resolved before IL gen)");
				}
				return (IService)new NullReferenceException();
			};
			ServiceRegistration serviceRegistration = default;
			System.Runtime.CompilerServices.Unsafe.Write(&((ServiceRegistration*)(nint)serviceRegistration)->createService, null);
			System.Runtime.CompilerServices.Unsafe.Write(&((ServiceRegistration*)(nint)serviceRegistration)->ImplementationType__BackingField, null);
			Func<ServicesProvider, IService> createService2 = default;
			System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)serviceRegistration, new ServiceRegistration(typeFromHandle, typeFromHandle2, ServiceRegistrationKind.PlainClass, createService2));
			return serviceRegistration;
		}
		NullReferenceException ex = new NullReferenceException();
		return (ServiceRegistration)ex;
	}

	private unsafe static ServiceRegistration MonoBehaviour<TService, TImplementation>() where TService : class, IService where TImplementation : MonoBehaviour, TService
	{
		//IL_0011: Expected VT, but got I
		//IL_001c: Expected VT, but got I
		//IL_002a: Expected native int or pointer, but got VT
		//IL_0034: Expected native int or pointer, but got VT
		//IL_004e: Expected native int or pointer, but got VT
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		ServiceRegistration serviceRegistration = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((ServiceRegistration*)(nint)serviceRegistration)->createService, null);
		System.Runtime.CompilerServices.Unsafe.Write(&((ServiceRegistration*)(nint)serviceRegistration)->ImplementationType__BackingField, null);
		Func<ServicesProvider, IService> createService = default;
		System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)serviceRegistration, new ServiceRegistration(typeFromHandle, typeFromHandle2, ServiceRegistrationKind.MonoBehaviour, createService));
		return serviceRegistration;
	}

	private unsafe static ServiceRegistration Existing<TService, TImplementation>(Func<ServicesProvider, TImplementation> getService) where TService : class, IService where TImplementation : class, TService
	{
		//IL_00dd: Expected VT, but got Obj
		//IL_006f: Expected VT, but got I
		//IL_007a: Expected VT, but got I
		//IL_00a1: Expected native int or pointer, but got VT
		//IL_00ab: Expected native int or pointer, but got VT
		//IL_00c5: Expected native int or pointer, but got VT
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ r8 (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		object CS_0024_003C_003E8__locals3 = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F3A20");
		if (CS_0024_003C_003E8__locals3 != null)
		{
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			Type typeFromHandle2 = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			Func<ServicesProvider, IService> func = (ServicesProvider servicesProvider) =>
			{
				//IL_0039: Expected Obj, but got I
				//IL_0049: Expected Obj, but got I
				//IL_0059: Expected Obj, but got I
				Func<ServicesProvider, TImplementation> getService2 = ((_003C_003Ec__DisplayClass12_0<TService, TImplementation>)CS_0024_003C_003E8__locals3).getService;
				if (((_003C_003Ec__DisplayClass12_0<TService, TImplementation>)CS_0024_003C_003E8__locals3).getService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`2<GameScripts.Core.Services.ServicesProvider, TImplementation>)+18]");
					object obj = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`2<GameScripts.Core.Services.ServicesProvider, TImplementation>)+28]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rcx_v1 (System.Func`2<GameScripts.Core.Services.ServicesProvider, TImplementation>)+40]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v2 (should have been resolved before IL gen)");
				}
				return (IService)new NullReferenceException();
			};
			ServiceRegistration serviceRegistration = default;
			System.Runtime.CompilerServices.Unsafe.Write(&((ServiceRegistration*)(nint)serviceRegistration)->createService, null);
			System.Runtime.CompilerServices.Unsafe.Write(&((ServiceRegistration*)(nint)serviceRegistration)->ImplementationType__BackingField, null);
			Func<ServicesProvider, IService> createService = default;
			System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)serviceRegistration, new ServiceRegistration(typeFromHandle, typeFromHandle2, ServiceRegistrationKind.ExistingInstance, createService));
			return serviceRegistration;
		}
		NullReferenceException ex = new NullReferenceException();
		return (ServiceRegistration)ex;
	}

	public void Initialize(GameStateMachine gameStateMachine)
	{
		//IL_005b: Expected I, but got Obj
		//IL_0075: Expected Obj, but got I
		this.gameStateMachine = gameStateMachine;
		nint num = (nint)typeof(ServicesProvider);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rax_v6 (Il2CppClass<GameScripts.Core.Services.ServicesProvider>)+98]");
		object obj = 0;
		Dictionary<Type, IService> dictionary = new Dictionary<Type, IService>();
		services = dictionary;
		RegisterServices();
		IConfigsProvider service = GetService<IConfigsProvider>();
		ServicesInjector.TryInjectConstructorForTypeHierarchy((object)service);
		IConfigsProvider service2 = GetService<IConfigsProvider>();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		TryToInjectParametersForEachService();
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 164 Invalid \"Jump target not found in method: 0x180601210\"");
		throw new NullReferenceException();
	}

	private void RegisterServices()
	{
		//IL_01e7: Expected Obj, but got I4
		//IL_01f0: Expected Obj, but got I4
		//IL_01f9: Expected Obj, but got I4
		//IL_026a: Expected I, but got Obj
		//IL_02b7: Expected Obj, but got I
		//IL_0013: Expected I, but got Obj
		//IL_0207: Expected Obj, but got I4
		//IL_021c: Expected Obj, but got I
		//IL_0074: Expected Obj, but got I
		//IL_0114: Expected Obj, but got I
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected Obj, but got Unknown
		//IL_0135: Expected I, but got Obj
		//IL_0232: Expected Obj, but got I4
		//IL_00bc: Expected Obj, but got I
		//IL_028a: Expected Obj, but got I
		//IL_016c: Expected Obj, but got I
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected Obj, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected Obj, but got Unknown
		//IL_01ce: Expected Obj, but got I
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		Type key;
		System.__Canon _Canon = default;
		IService value = default;
		IService service = default;
		while (true)
		{
			bool flag = obj != null;
			nint num = (nint)typeof(ServicesProvider);
			if (!flag)
			{
				num = (nint)typeof(ServicesProvider);
				obj = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ rcx_v27 (Il2CppClass<GameScripts.Core.Services.ServicesProvider>)+98]");
			object obj4 = 0;
			object obj5 = obj4;
			object obj6 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rdx_v2+18]");
			if ((nint)obj6 >= 0)
			{
				return;
			}
			if (obj == null)
			{
				obj = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ rcx_v27 (Il2CppClass<GameScripts.Core.Services.ServicesProvider>)+98]");
			object obj7 = 0;
			object obj8 = obj7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rsi_v2+20+v196 @ rcx_v7]");
			Type type = (Type)0;
			key = (Type)(object)(obj2 + obj8);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rsi_v2+38+v196 @ rcx_v7]");
			bool flag2 = (nint)0 == 0;
			nint num2;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rsi_v2+38+v196 @ rcx_v7]");
				object obj9 = -1;
				if (flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rdx_v5 (System.Type)+30]");
					Component componentInChildren = GetComponentInChildren((Type)0);
					((Dictionary<Type, IService>)(object)componentInChildren).Add(typeof(IService), (IService)null);
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
					Dictionary<Type, IService> dictionary = services;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rsi_v2+20+v196 @ rcx_v7]");
					((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Add((System.__Canon)0, _Canon);
					obj3++;
					obj2 += 32;
					num2 = 0;
					value = (IService)_Canon;
					continue;
				}
				if ((nint)obj9 != 1)
				{
					break;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v68 @ xmm1_v4 (System.Type)+18] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rsi_v2+20+v196 @ rcx_v7]");
			RegisterService((Type)0, service);
			obj3++;
			obj2 += 32;
			num2 = unchecked((nint)null);
			value = service;
		}
		((Dictionary<Type, IService>)(object)typeof(ArgumentOutOfRangeException)).Add(key, value);
		ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException();
		((Dictionary<Type, IService>)0).Add(null, value);
		throw ex;
	}

	private void InitializeConfigsProvider()
	{
		IConfigsProvider service = GetService<IConfigsProvider>();
		ServicesInjector.TryInjectConstructorForTypeHierarchy((object)service);
		IConfigsProvider service2 = GetService<IConfigsProvider>();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	private void RegisterService(ServiceRegistration registration)
	{
		//IL_0156: Expected I4, but got Obj
		ServiceRegistrationKind serviceRegistrationKind = registration.Kind__BackingField;
		bool flag = registration.Kind__BackingField == ServiceRegistrationKind.PlainClass;
		if (!flag)
		{
			serviceRegistrationKind--;
			if (flag)
			{
				Component componentInChildren = GetComponentInChildren(registration.ImplementationType__BackingField);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				bool flag2 = services == null;
				serviceRegistrationKind = (ServiceRegistrationKind)typeof(IService);
				if (!flag2)
				{
					System.__Canon value = default;
					((Dictionary<System.__Canon, System.__Canon>)(object)services).Add((System.__Canon)(object)registration.ServiceType__BackingField, value);
					return;
				}
				goto IL_00db;
			}
			if (serviceRegistrationKind != ServiceRegistrationKind.MonoBehaviour)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException();
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				throw ex;
			}
		}
		Func<ServicesProvider, IService> createService = registration.createService;
		if (registration.createService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v46 @ rcx_v8 (System.Func`2<GameScripts.Core.Services.ServicesProvider, GameScripts.Core.Services.IService>)+18] (should have been resolved before IL gen)");
			IService implementation = default;
			RegisterService(registration.ServiceType__BackingField, implementation);
			return;
		}
		goto IL_00db;
		IL_00db:
		throw new NullReferenceException();
	}

	private void RegisterService(Type serviceType, IService implementation)
	{
		((Dictionary<System.__Canon, System.__Canon>)(object)services).Add((System.__Canon)(object)serviceType, (System.__Canon)implementation);
	}

	private IService RegisterServiceMonoBehaviour(ServiceRegistration registration)
	{
		Component componentInChildren = GetComponentInChildren(registration.ImplementationType__BackingField);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
		if (services != null)
		{
			System.__Canon _Canon = default;
			((Dictionary<System.__Canon, System.__Canon>)(object)services).Add((System.__Canon)(object)registration.ServiceType__BackingField, _Canon);
			return (IService)_Canon;
		}
		return (IService)new NullReferenceException();
	}

	public TService GetService<TService>() where TService : class, IService
	{
		//IL_0039: Expected VT, but got I
		//IL_008d: Expected Obj, but got I
		//IL_00c6: Expected Obj, but got I
		//IL_00c6: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ rdx (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		IService service = services.get_Item(typeFromHandle);
		bool flag = service != null;
		TService result = (TService)service;
		if (flag)
		{
			IService service2 = ((Dictionary<Type, IService>)service).get_Item((Type)0);
			if (service2 == null)
			{
				IntPtr intPtr = default;
				return (TService)((Dictionary<Type, IService>)0).get_Item((Type)(nint)intPtr);
			}
			result = (TService)service2;
		}
		return result;
	}

	public IService GetService(Type serviceType)
	{
		if (services != null)
		{
			return services.get_Item(serviceType);
		}
		return (IService)new NullReferenceException();
	}

	private void TryToInjectParametersForEachService()
	{
		Dictionary<Type, IService>.ValueCollection values = services.Values;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
		object obj = default;
		object runtimeObject = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
			if (obj == null)
			{
				break;
			}
			ServicesInjector.TryInjectConstructorForTypeHierarchy(runtimeObject);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private void LoadAllServicesData()
	{
		//IL_002c: Expected Obj, but got I4
		Dictionary<Type, IService>.ValueCollection values = services.Values;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
		object obj = 0;
		object obj2 = default;
		object obj3 = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
			if (obj2 == null)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
			if (obj3 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				obj = obj3;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	public unsafe void SaveAllServicesData()
	{
		//IL_0044: Expected Obj, but got I4
		//IL_004d: Expected Obj, but got I4
		//IL_014a: Expected Obj, but got Ref
		if (services != null)
		{
			Dictionary<Type, IService>.ValueCollection values = services.Values;
			if (values != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
				object obj = 0;
				object obj2 = 0;
				object obj3 = default;
				object obj4 = default;
				object obj5 = default;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					if (obj4 == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						if (obj5 != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
							obj2 = obj5;
						}
					}
					else
					{
						obj = obj4;
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				bool flag = obj == null;
				object obj6 = default;
				Dictionary<Type, IService> dictionary = (Dictionary<Type, IService>)(&obj6);
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
					return;
				}
			}
		}
		throw new NullReferenceException();
	}

	static ServicesProvider()
	{
		//IL_002d: Expected I, but got Obj
		//IL_09a0: Expected Obj, but got I
		//IL_00aa: Expected I, but got Obj
		//IL_00ba: Expected Obj, but got I
		//IL_0135: Expected I, but got Obj
		//IL_0145: Expected Obj, but got I
		//IL_0198: Expected I, but got Obj
		//IL_01a8: Expected Obj, but got I
		//IL_0223: Expected I, but got Obj
		//IL_0233: Expected Obj, but got I
		//IL_0286: Expected I, but got Obj
		//IL_0296: Expected Obj, but got I
		//IL_02e9: Expected I, but got Obj
		//IL_02f9: Expected Obj, but got I
		//IL_034c: Expected I, but got Obj
		//IL_035c: Expected Obj, but got I
		//IL_0427: Expected I, but got Obj
		//IL_0437: Expected Obj, but got I
		//IL_04b2: Expected I, but got Obj
		//IL_04c2: Expected Obj, but got I
		//IL_0515: Expected I, but got Obj
		//IL_0525: Expected Obj, but got I
		//IL_0578: Expected I, but got Obj
		//IL_0588: Expected Obj, but got I
		//IL_05db: Expected I, but got Obj
		//IL_05eb: Expected Obj, but got I
		//IL_063e: Expected I, but got Obj
		//IL_064e: Expected Obj, but got I
		//IL_06a1: Expected I, but got Obj
		//IL_06b1: Expected Obj, but got I
		//IL_0704: Expected I, but got Obj
		//IL_0714: Expected Obj, but got I
		//IL_0767: Expected I, but got Obj
		//IL_0777: Expected Obj, but got I
		//IL_07ca: Expected I, but got Obj
		//IL_07da: Expected Obj, but got I
		//IL_082d: Expected I, but got Obj
		//IL_083d: Expected Obj, but got I
		//IL_0890: Expected I, but got Obj
		//IL_08a0: Expected Obj, but got I
		//IL_08f3: Expected I, but got Obj
		//IL_0903: Expected Obj, but got I
		//IL_0956: Expected I, but got Obj
		//IL_0966: Expected Obj, but got I
		ServiceRegistration[] array = new ServiceRegistration[30];
		ServiceRegistration serviceRegistration = MonoBehaviour<ServicesProvider, ServicesProvider>();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v668 @ rax_v9 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Func<ServicesProvider, GameStateMachine> getService = (ServicesProvider servicesProvider) => (GameStateMachine)(((object)servicesProvider != null) ? ((object)servicesProvider.gameStateMachine) : ((object)new NullReferenceException()));
		ServiceRegistration serviceRegistration2 = Existing<GameStateMachine, GameStateMachine>(getService);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		ServiceRegistration serviceRegistration3 = MonoBehaviour<ICoroutineRunner, CoroutineRunner>();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		ServiceRegistration serviceRegistration4 = MonoBehaviour<IUpdateProvider, UpdateProvider>();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num2 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v744 @ rax_v19 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals1 = 0;
		Func<SceneLoader> createService = () => new SceneLoader();
		ServiceRegistration serviceRegistration5 = Plain<ISceneLoader, SceneLoader>(createService);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		ServiceRegistration serviceRegistration6 = MonoBehaviour<SaveGameService, SaveGameService>();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num3 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v775 @ rax_v26 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals2 = 0;
		Func<PlayerProgressService> createService2 = () => new PlayerProgressService();
		ServiceRegistration serviceRegistration7 = Plain<IPlayerProgressService, PlayerProgressService>(createService2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num4 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v796 @ rax_v31 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals3 = 0;
		Func<GraphicsSettingsService> createService3 = () => new GraphicsSettingsService();
		ServiceRegistration serviceRegistration8 = Plain<IGraphicsSettingsService, GraphicsSettingsService>(createService3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		ServiceRegistration serviceRegistration9 = MonoBehaviour<IInputService, InputService>();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num5 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v827 @ rax_v38 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals4 = 0;
		Func<CameraService> createService4 = () => new CameraService();
		ServiceRegistration serviceRegistration10 = Plain<ICameraService, CameraService>(createService4);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num6 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v848 @ rax_v43 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals5 = 0;
		Func<CurrencyService> createService5 = () => new CurrencyService();
		ServiceRegistration serviceRegistration11 = Plain<ICurrencyService, CurrencyService>(createService5);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num7 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v869 @ rax_v48 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals6 = 0;
		Func<UpgradesService> createService6 = () => new UpgradesService();
		ServiceRegistration serviceRegistration12 = Plain<IUpgradesService, UpgradesService>(createService6);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num8 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v890 @ rax_v53 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals7 = 0;
		Func<AssetsProvider> createService7 = () => new AssetsProvider();
		ServiceRegistration serviceRegistration13 = Plain<IAssetsProvider, AssetsProvider>(createService7);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		ServiceRegistration serviceRegistration14 = MonoBehaviour<IVibrationsService, VibrationsService>();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		ServiceRegistration serviceRegistration15 = MonoBehaviour<IAudioService, AudioService>();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		ServiceRegistration serviceRegistration16 = MonoBehaviour<IEffectsFactory, EffectsFactory>();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num9 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v941 @ rax_v64 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals8 = 0;
		Func<UIService> createService8 = () => new UIService();
		ServiceRegistration serviceRegistration17 = Plain<IUIService, UIService>(createService8);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		ServiceRegistration serviceRegistration18 = MonoBehaviour<ILoadingCurtainService, LoadingCurtainService>();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num10 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v968 @ rax_v71 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals9 = 0;
		Func<TutorialService> createService9 = () => new TutorialService();
		ServiceRegistration serviceRegistration19 = Plain<ITutorialService, TutorialService>(createService9);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num11 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v979 @ rax_v76 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals10 = 0;
		Func<LevelsFactory> createService10 = () => new LevelsFactory();
		ServiceRegistration serviceRegistration20 = Plain<ILevelsService, LevelsFactory>(createService10);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num12 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v990 @ rax_v81 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals11 = 0;
		Func<TimeService> createService11 = () => new TimeService();
		ServiceRegistration serviceRegistration21 = Plain<ITimeService, TimeService>(createService11);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num13 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1001 @ rax_v86 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals12 = 0;
		Func<FlyingItemsFactory> createService12 = () => new FlyingItemsFactory();
		ServiceRegistration serviceRegistration22 = Plain<IFlyingItemsFactory, FlyingItemsFactory>(createService12);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num14 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1012 @ rax_v91 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals13 = 0;
		Func<ConfigsProvider> createService13 = () => new ConfigsProvider();
		ServiceRegistration serviceRegistration23 = Plain<IConfigsProvider, ConfigsProvider>(createService13);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num15 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1023 @ rax_v96 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals14 = 0;
		Func<PaperDrapeService> createService14 = () => new PaperDrapeService();
		ServiceRegistration serviceRegistration24 = Plain<IPaperDrapeService, PaperDrapeService>(createService14);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num16 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1034 @ rax_v101 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals15 = 0;
		Func<SettingsService> createService15 = () => new SettingsService();
		ServiceRegistration serviceRegistration25 = Plain<ISettingsService, SettingsService>(createService15);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num17 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1045 @ rax_v106 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals16 = 0;
		Func<BugReportService> createService16 = () =>
		{
			BugReportService bugReportService = new BugReportService();
			Dictionary<string, int> cheatsUsed = new Dictionary<string, int>();
			bugReportService.cheatsUsed = cheatsUsed;
			List<LogEntry> entries = new List<LogEntry>();
			bugReportService.entries = entries;
			bugReportService._002Ector();
			return bugReportService;
		};
		ServiceRegistration serviceRegistration26 = Plain<IBugReportService, BugReportService>(createService16);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num18 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1056 @ rax_v111 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals17 = 0;
		Func<AnalyticsService> createService17 = () => new AnalyticsService();
		ServiceRegistration serviceRegistration27 = Plain<IAnalyticsService, AnalyticsService>(createService17);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num19 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1067 @ rax_v116 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals18 = 0;
		Func<LocalizationService> createService18 = () => new LocalizationService();
		ServiceRegistration serviceRegistration28 = Plain<ILocalizationService, LocalizationService>(createService18);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num20 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1078 @ rax_v121 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals19 = 0;
		Func<SteamService> createService19 = () => new SteamService();
		ServiceRegistration serviceRegistration29 = Plain<ISteamService, SteamService>(createService19);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num21 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1089 @ rax_v126 (Il2CppClass<GameScripts.Core.Services.ServicesProvider+<>c>)+98]");
		object CS_0024_003C_003E8__locals20 = 0;
		Func<AchievementsService> createService20 = () => new AchievementsService();
		ServiceRegistration serviceRegistration30 = Plain<IAchievementsService, AchievementsService>(createService20);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rsp-10]");
		_ = 0;
		nint num22 = (nint)typeof(ServicesProvider);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1100 @ rax_v131 (Il2CppClass<GameScripts.Core.Services.ServicesProvider>)+98]");
		object obj = 0;
		obj = array;
	}
}
