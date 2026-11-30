using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Utilities.Common;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace GameScripts.Services.ConfigsProvider;

public class ConfigsContainerDictionary<TConfig, TId> : ScriptableObject, IConfig
{
	[Serializable]
	public class ConfigsDictionary : UnitySerializedDictionary<TId, TConfig>
	{
		public ConfigsDictionary()
		{
			((UnitySerializedDictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)this)._002Ector();
		}
	}

	public ConfigsDictionary Configs
	{
		get
		{
			//IL_000d: Expected Obj, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<TConfig, TId>)+18]");
			return (ConfigsDictionary)0;
		}
		private set
		{
		}
	}

	public TConfig GetConfig(TId configId)
	{
		//IL_0016: Expected I4, but got VT
		//IL_0016: Expected Obj, but got I
		//IL_001a: Expected VT, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<TConfig, TId>)+18]");
		return (TConfig)CollectionExtensions.GetValueOrDefault((IReadOnlyDictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)0, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)configId);
	}

	public bool Contains(TId configId)
	{
		//IL_0052: Expected I4, but got Obj
		//IL_003b: Expected I4, but got VT
		//IL_003b: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<TConfig, TId>)+18]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<TConfig, TId>)+18]");
			return ((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)0).ContainsKey((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)configId);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public bool Contains(TConfig config)
	{
		//IL_0048: Expected I4, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<TConfig, TId>)+18]");
		if ((nint)0 != 0)
		{
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181558D40");
			bool result = default;
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
