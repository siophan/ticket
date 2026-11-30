using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.AssetsProvider;
using UnityEngine;

namespace GameScripts.Services.ConfigsProvider;

public class ConfigsProvider : IConfigsProvider, IService, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public ConfigsProvider _003C_003E4__this;

		public Action onComplete;

		internal void _003CLoadConfigs_003Eb__0(List<ScriptableObject> assets)
		{
			//IL_0124: Expected Obj, but got I4
			//IL_012d: Expected Obj, but got I4
			//IL_0060: Expected I, but got Obj
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Expected Obj, but got Unknown
			//IL_00c3: Expected I, but got Obj
			object obj = 0;
			object obj2 = 0;
			Dictionary<Type, ScriptableObject> dictionary = default;
			object obj3 = default;
			System.__Canon key = default;
			System.__Canon _Canon = default;
			while ((nint)obj2 < assets._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				dictionary.Add(typeof(IConfig), null);
				bool flag = obj3 == null;
				nint num = unchecked((nint)null);
				if (!flag)
				{
					ConfigsProvider configsProvider = _003C_003E4__this;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_vm_object_is_inst\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					((Dictionary<System.__Canon, System.__Canon>)(object)configsProvider.configs).Add(key, _Canon);
					num = (nint)_Canon;
				}
				obj++;
				obj2 = obj;
			}
			Action action = onComplete;
			if (onComplete != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v165.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CLoadConfigs_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ConfigsProvider _003C_003E4__this;

		private UniTask<List<ScriptableObject>>.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_0010: Expected VT, but got I4
			//IL_0025: Expected I4, but got I8
			//IL_0070: Expected I, but got Obj
			//IL_0102: Expected Obj, but got I
			//IL_00a8: Expected Obj, but got I
			//IL_0401: Expected I4, but got I8
			//IL_0136: Expected Obj, but got I
			//IL_0459: Expected Obj, but got I4
			//IL_0411: Expected VT, but got Ref
			//IL_041a: Expected Ref, but got VT
			//IL_017d: Expected Obj, but got I
			//IL_0186: Invalid comparison between VT and I4
			//IL_03a7: Expected Obj, but got I4
			//IL_03c4: Expected Obj, but got I
			//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d2: Expected Obj, but got Unknown
			//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ed: Expected Obj, but got Unknown
			//IL_01b5: Expected Obj, but got I
			//IL_01fc: Expected Obj, but got I
			//IL_0212: Expected Obj, but got I
			//IL_022c: Expected Obj, but got I4
			//IL_02b0: Expected VT, but got Ref
			//IL_02be: Expected Ref, but got VT
			ConfigsProvider configsProvider = _003C_003E4__this;
			UniTask<List<ScriptableObject>>.Awaiter awaiter;
			if (_003C_003E1__state == 0)
			{
				_003C_003Eu__1 = (UniTask<List<ScriptableObject>>.Awaiter)0;
				_ = 0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				goto IL_02c3;
			}
			Dictionary<Type, ScriptableObject> configs = new Dictionary<Type, ScriptableObject>();
			configsProvider.configs = configs;
			IAssetsProvider assetsProvider = configsProvider.assetsProvider;
			nint num = 0;
			nint num2 = (nint)assetsProvider;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v364 @ r10_v5 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00e8;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v364 @ r10_v5 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+90]");
			object obj = 0;
			int num3 = 0;
			while (true)
			{
				object obj2 = num3 + num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v561 @ r8_v14+v479 @ rax_v54*8]");
				if ((nint)0 == 0)
				{
					break;
				}
				num3++;
				int num4 = num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v364 @ r10_v5 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
				if ((nint)num4 < (nint)0)
				{
					continue;
				}
				goto IL_00e8;
			}
			object obj3 = num3 + num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v561 @ r8_v14+8+v563 @ rdx_v29*8]");
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ r14_v11 (Il2CppMethodInfo)+50]");
			object obj4 = num5 + 0;
			object obj5 = obj4 + 19;
			object obj6 = obj5 << 4;
			object obj7 = obj6 + num2;
			goto IL_0107;
			IL_02c3:
			List<ScriptableObject> result = awaiter.GetResult();
			Dictionary<Type, ScriptableObject> dictionary = default;
			object obj8 = default;
			System.__Canon key = default;
			System.__Canon value = default;
			for (int i = 0; i < result._size; i++)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				dictionary.Add(typeof(IConfig), null);
				if (obj8 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_vm_object_is_inst\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					((Dictionary<System.__Canon, System.__Canon>)(object)configsProvider.configs).Add(key, value);
				}
			}
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetResult();
			return;
			IL_00e8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ r14_v11 (Il2CppMethodInfo)+50]");
			obj = 0;
			goto IL_0107;
			IL_0107:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v580 @ rax_v33 (Il2CppMethodInfo)+8] (should have been resolved before IL gen)");
			nint num6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v626 @ rcx_v28 (Il2CppMethodInfo)+38]");
			object obj9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v626 @ rcx_v28 (Il2CppMethodInfo)+38]");
			if ((nint)0 == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ rax_v37+18]");
			object obj10 = 0;
			UniTask<List<ScriptableObject>>.Awaiter awaiter2 = default;
			bool flag = awaiter2 == (UniTask<List<ScriptableObject>>.Awaiter)(object)0;
			awaiter = awaiter2;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rcx_v29+38]");
				object obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rcx_v29+38]");
				if ((nint)0 == 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v660 @ rax_v39+28]");
				object obj12 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v673 @ rax_v41+12D]");
				object obj13 = (nint)0 & (nint)1;
				bool flag2 = obj13 == null;
				object obj14 = !flag2;
				if (obj14 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A870");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
				object obj15 = default;
				bool flag3 = obj15 != null;
				awaiter = awaiter2;
				if (!flag3)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v611 @ rax_v34+10]");
					_ = 0;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					UniTask<List<ScriptableObject>>.Awaiter awaiter3 = default;
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			goto IL_02c3;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_0010: Expected VT, but got Ref
			//IL_001d: Expected Ref, but got VT
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private IAssetsProvider assetsProvider;

	private Dictionary<Type, ScriptableObject> configs;

	private void Construct(IAssetsProvider assetsProvider)
	{
		this.assetsProvider = assetsProvider;
	}

	public void LoadConfigs(Action onComplete)
	{
		//IL_0070: Expected I, but got Obj
		//IL_0102: Expected Obj, but got I
		//IL_0121: Expected Obj, but got I
		//IL_00a8: Expected Obj, but got I
		//IL_00b1: Expected Obj, but got I4
		//IL_0155: Expected Obj, but got I
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected Obj, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass3_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onComplete = onComplete;
		Dictionary<Type, ScriptableObject> dictionary = new Dictionary<Type, ScriptableObject>();
		configs = dictionary;
		IAssetsProvider assetsProvider = this.assetsProvider;
		Action<List<ScriptableObject>> action = (List<ScriptableObject> assets) =>
		{
			//IL_0124: Expected Obj, but got I4
			//IL_012d: Expected Obj, but got I4
			//IL_0060: Expected I, but got Obj
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Expected Obj, but got Unknown
			//IL_00c3: Expected I, but got Obj
			object obj11 = 0;
			object obj12 = 0;
			Dictionary<Type, ScriptableObject> dictionary2 = default;
			object obj13 = default;
			System.__Canon key = default;
			System.__Canon _Canon = default;
			while ((nint)obj12 < assets._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				dictionary2.Add(typeof(IConfig), null);
				bool flag = obj13 == null;
				nint num4 = unchecked((nint)null);
				if (!flag)
				{
					ConfigsProvider configsProvider = CS_0024_003C_003E8__locals5._003C_003E4__this;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_vm_object_is_inst\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					((Dictionary<System.__Canon, System.__Canon>)(object)configsProvider.configs).Add(key, _Canon);
					num4 = (nint)_Canon;
				}
				obj11++;
				obj12 = obj11;
			}
			Action onComplete2 = CS_0024_003C_003E8__locals5.onComplete;
			if (CS_0024_003C_003E8__locals5.onComplete != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v165.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		};
		nint num = 0;
		nint num2 = (nint)assetsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ r10_v1 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00e8;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ r10_v1 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r8_v3+v180 @ rcx_v19*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ r10_v1 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00e8;
		}
		goto IL_012b;
		IL_00e8:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ rbx_v4 (Il2CppMethodInfo)+50]");
		obj = 0;
		goto IL_0107;
		IL_0107:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v15+8]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v110 @ r10_v2 (should have been resolved before IL gen)");
		goto IL_012b;
		IL_012b:
		object obj6 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r8_v3+8+v233 @ rdx_v14*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ rbx_v4 (Il2CppMethodInfo)+50]");
		object obj7 = num3 + 0;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num2;
		goto IL_0107;
	}

	public Task LoadConfigs()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180B3DFE0");
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = default;
		_003CLoadConfigs_003Ed__4 stateMachine = default;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return asyncTaskMethodBuilder.Task;
	}

	public void LoadConfigsNow()
	{
		//IL_0022: Expected I, but got Obj
		//IL_00b4: Expected Obj, but got I
		//IL_00d9: Expected Obj, but got I4
		//IL_00e2: Expected Obj, but got I4
		//IL_005a: Expected Obj, but got I
		//IL_0063: Expected Obj, but got I4
		//IL_01d4: Expected Obj, but got I
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected Obj, but got Unknown
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected Obj, but got Unknown
		Dictionary<Type, ScriptableObject> dictionary = new Dictionary<Type, ScriptableObject>();
		configs = dictionary;
		IAssetsProvider assetsProvider = this.assetsProvider;
		nint num = 0;
		nint num2 = (nint)assetsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r10_v2 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_009a;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r10_v2 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ r8_v2+v162 @ rax_v24*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r10_v2 (Il2CppClass<GameScripts.Services.AssetsProvider.IAssetsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_009a;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ r8_v2+8+v217 @ rdx_v17*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rsi_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_00b9;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rsi_v2 (Il2CppMethodInfo)+50]");
		obj = 0;
		goto IL_00b9;
		IL_00b9:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v233 @ rax_v8+8] (should have been resolved before IL gen)");
		object obj10 = 0;
		object obj11 = 0;
		Dictionary<Type, ScriptableObject> dictionary2 = default;
		object obj13 = default;
		System.__Canon key = default;
		System.__Canon value = default;
		while (true)
		{
			object obj12 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v283 @ rax_v9+18]");
			if ((nint)obj12 < 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				dictionary2.Add(typeof(IConfig), null);
				if (obj13 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_vm_object_is_inst\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					((Dictionary<System.__Canon, System.__Canon>)(object)configs).Add(key, value);
				}
				obj10++;
				obj11 = obj10;
				continue;
			}
			break;
		}
	}

	public TConfig GetConfig<TConfig>() where TConfig : ScriptableObject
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
		ScriptableObject scriptableObject = configs.get_Item(typeFromHandle);
		bool flag = (object)scriptableObject != null;
		TConfig result = (TConfig)scriptableObject;
		if (flag)
		{
			ScriptableObject scriptableObject2 = ((Dictionary<Type, ScriptableObject>)(object)scriptableObject).get_Item((Type)0);
			if ((object)scriptableObject2 == null)
			{
				IntPtr intPtr = default;
				return (TConfig)((Dictionary<Type, ScriptableObject>)0).get_Item((Type)(nint)intPtr);
			}
			result = (TConfig)scriptableObject2;
		}
		return result;
	}

	public ScriptableObject GetConfig(Type configType)
	{
		if (configs != null)
		{
			return configs.get_Item(configType);
		}
		return (ScriptableObject)(object)new NullReferenceException();
	}
}
