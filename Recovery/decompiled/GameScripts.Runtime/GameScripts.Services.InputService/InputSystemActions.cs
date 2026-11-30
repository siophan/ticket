using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace GameScripts.Services.InputService;

public class InputSystemActions : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
{
	public struct PlayerActions(InputSystemActions wrapper)
	{
		private InputSystemActions m_Wrapper = wrapper;

		public InputAction Move
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Player_Move;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Look
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Player_Look;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction PrimaryAction
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Player_PrimaryAction;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Zoom
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Player_Zoom;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Drop
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Player_Drop;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Interact
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Player_Interact;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Crouch
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Player_Crouch;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Jump
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Player_Jump;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Previous
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Player_Previous;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Next
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Player_Next;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Sprint
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Player_Sprint;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public bool enabled
		{
			get
			{
				//IL_0070: Expected I4, but got Obj
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null && wrapper.m_Player != null)
				{
					return wrapper.m_Player.enabled;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
		}

		public InputActionMap Get()
		{
			InputSystemActions wrapper = m_Wrapper;
			if (m_Wrapper != null)
			{
				return wrapper.m_Player;
			}
			return (InputActionMap)(object)new NullReferenceException();
		}

		public void Enable()
		{
			InputSystemActions wrapper = m_Wrapper;
			wrapper.m_Player.Enable();
		}

		public void Disable()
		{
			InputSystemActions wrapper = m_Wrapper;
			wrapper.m_Player.Disable();
		}

		public static implicit operator InputActionMap(PlayerActions set)
		{
			//IL_0009: Invalid comparison between VT and I4
			//IL_002a: Expected Obj, but got I
			if (set != (PlayerActions)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [set @ rcx (GameScripts.Services.InputService.InputSystemActions+PlayerActions)+18]");
				return (InputActionMap)0;
			}
			return (InputActionMap)(object)new NullReferenceException();
		}

		public void AddCallbacks(IPlayerActions instance)
		{
			//IL_0114: Expected I, but got Obj
			//IL_014c: Expected Obj, but got I
			//IL_0155: Expected Obj, but got I4
			//IL_01e3: Expected I, but got Obj
			//IL_1bd4: Expected Obj, but got I
			//IL_1bea: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bef: Expected Obj, but got Unknown
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Expected Obj, but got Unknown
			//IL_021b: Expected Obj, but got I
			//IL_0224: Expected Obj, but got I4
			//IL_02b2: Expected I, but got Obj
			//IL_1c17: Expected Obj, but got I
			//IL_1c2d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c32: Expected Obj, but got Unknown
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Expected Obj, but got Unknown
			//IL_02ea: Expected Obj, but got I
			//IL_02f3: Expected Obj, but got I4
			//IL_0381: Expected I, but got Obj
			//IL_1c5a: Expected Obj, but got I
			//IL_1c70: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c75: Expected Obj, but got Unknown
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Expected Obj, but got Unknown
			//IL_03b9: Expected Obj, but got I
			//IL_03c2: Expected Obj, but got I4
			//IL_0450: Expected I, but got Obj
			//IL_1c9d: Expected Obj, but got I
			//IL_1ca6: Unknown result type (might be due to invalid IL or missing references)
			//IL_1cab: Expected Obj, but got Unknown
			//IL_1cc1: Unknown result type (might be due to invalid IL or missing references)
			//IL_1cc6: Expected Obj, but got Unknown
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Expected Obj, but got Unknown
			//IL_0488: Expected Obj, but got I
			//IL_0491: Expected Obj, but got I4
			//IL_051f: Expected I, but got Obj
			//IL_1cee: Expected Obj, but got I
			//IL_1cf7: Unknown result type (might be due to invalid IL or missing references)
			//IL_1cfc: Expected Obj, but got Unknown
			//IL_1d12: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d17: Expected Obj, but got Unknown
			//IL_049f: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Expected Obj, but got Unknown
			//IL_0557: Expected Obj, but got I
			//IL_0560: Expected Obj, but got I4
			//IL_05ee: Expected I, but got Obj
			//IL_1d3f: Expected Obj, but got I
			//IL_1d48: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d4d: Expected Obj, but got Unknown
			//IL_1d63: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d68: Expected Obj, but got Unknown
			//IL_056e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0573: Expected Obj, but got Unknown
			//IL_0626: Expected Obj, but got I
			//IL_062f: Expected Obj, but got I4
			//IL_06bd: Expected I, but got Obj
			//IL_1d90: Expected Obj, but got I
			//IL_1d99: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d9e: Expected Obj, but got Unknown
			//IL_1db4: Unknown result type (might be due to invalid IL or missing references)
			//IL_1db9: Expected Obj, but got Unknown
			//IL_063d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0642: Expected Obj, but got Unknown
			//IL_06f5: Expected Obj, but got I
			//IL_06fe: Expected Obj, but got I4
			//IL_078c: Expected I, but got Obj
			//IL_1de1: Expected Obj, but got I
			//IL_1dea: Unknown result type (might be due to invalid IL or missing references)
			//IL_1def: Expected Obj, but got Unknown
			//IL_1e05: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e0a: Expected Obj, but got Unknown
			//IL_070c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0711: Expected Obj, but got Unknown
			//IL_07c4: Expected Obj, but got I
			//IL_07cd: Expected Obj, but got I4
			//IL_085b: Expected I, but got Obj
			//IL_1e32: Expected Obj, but got I
			//IL_1e3b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e40: Expected Obj, but got Unknown
			//IL_1e56: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e5b: Expected Obj, but got Unknown
			//IL_07db: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e0: Expected Obj, but got Unknown
			//IL_0893: Expected Obj, but got I
			//IL_089c: Expected Obj, but got I4
			//IL_092a: Expected I, but got Obj
			//IL_1e83: Expected Obj, but got I
			//IL_1e8c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e91: Expected Obj, but got Unknown
			//IL_1ea7: Unknown result type (might be due to invalid IL or missing references)
			//IL_1eac: Expected Obj, but got Unknown
			//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_08af: Expected Obj, but got Unknown
			//IL_0962: Expected Obj, but got I
			//IL_096b: Expected Obj, but got I4
			//IL_09f9: Expected I, but got Obj
			//IL_1ed4: Expected Obj, but got I
			//IL_1edd: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ee2: Expected Obj, but got Unknown
			//IL_1ef8: Unknown result type (might be due to invalid IL or missing references)
			//IL_1efd: Expected Obj, but got Unknown
			//IL_0979: Unknown result type (might be due to invalid IL or missing references)
			//IL_097e: Expected Obj, but got Unknown
			//IL_0a31: Expected Obj, but got I
			//IL_0a3a: Expected Obj, but got I4
			//IL_0ac8: Expected I, but got Obj
			//IL_1f25: Expected Obj, but got I
			//IL_1f2e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f33: Expected Obj, but got Unknown
			//IL_1f49: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f4e: Expected Obj, but got Unknown
			//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a4d: Expected Obj, but got Unknown
			//IL_0b00: Expected Obj, but got I
			//IL_0b09: Expected Obj, but got I4
			//IL_0b97: Expected I, but got Obj
			//IL_1f76: Expected Obj, but got I
			//IL_1f7f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f84: Expected Obj, but got Unknown
			//IL_1f9a: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f9f: Expected Obj, but got Unknown
			//IL_0b17: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b1c: Expected Obj, but got Unknown
			//IL_0bcf: Expected Obj, but got I
			//IL_0bd8: Expected Obj, but got I4
			//IL_0c66: Expected I, but got Obj
			//IL_1fc7: Expected Obj, but got I
			//IL_1fd0: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fd5: Expected Obj, but got Unknown
			//IL_1feb: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ff0: Expected Obj, but got Unknown
			//IL_0be6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0beb: Expected Obj, but got Unknown
			//IL_0c9e: Expected Obj, but got I
			//IL_0ca7: Expected Obj, but got I4
			//IL_0d35: Expected I, but got Obj
			//IL_2018: Expected Obj, but got I
			//IL_2021: Unknown result type (might be due to invalid IL or missing references)
			//IL_2026: Expected Obj, but got Unknown
			//IL_203c: Unknown result type (might be due to invalid IL or missing references)
			//IL_2041: Expected Obj, but got Unknown
			//IL_0cb5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cba: Expected Obj, but got Unknown
			//IL_0d6d: Expected Obj, but got I
			//IL_0d76: Expected Obj, but got I4
			//IL_0e04: Expected I, but got Obj
			//IL_2069: Expected Obj, but got I
			//IL_2072: Unknown result type (might be due to invalid IL or missing references)
			//IL_2077: Expected Obj, but got Unknown
			//IL_208d: Unknown result type (might be due to invalid IL or missing references)
			//IL_2092: Expected Obj, but got Unknown
			//IL_0d84: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d89: Expected Obj, but got Unknown
			//IL_0e3c: Expected Obj, but got I
			//IL_0e45: Expected Obj, but got I4
			//IL_0ed3: Expected I, but got Obj
			//IL_20ba: Expected Obj, but got I
			//IL_20c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_20c8: Expected Obj, but got Unknown
			//IL_20de: Unknown result type (might be due to invalid IL or missing references)
			//IL_20e3: Expected Obj, but got Unknown
			//IL_0e53: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e58: Expected Obj, but got Unknown
			//IL_0f0b: Expected Obj, but got I
			//IL_0f14: Expected Obj, but got I4
			//IL_0fa2: Expected I, but got Obj
			//IL_210b: Expected Obj, but got I
			//IL_2114: Unknown result type (might be due to invalid IL or missing references)
			//IL_2119: Expected Obj, but got Unknown
			//IL_212f: Unknown result type (might be due to invalid IL or missing references)
			//IL_2134: Expected Obj, but got Unknown
			//IL_0f22: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f27: Expected Obj, but got Unknown
			//IL_0fda: Expected Obj, but got I
			//IL_0fe3: Expected Obj, but got I4
			//IL_1071: Expected I, but got Obj
			//IL_215c: Expected Obj, but got I
			//IL_2165: Unknown result type (might be due to invalid IL or missing references)
			//IL_216a: Expected Obj, but got Unknown
			//IL_2180: Unknown result type (might be due to invalid IL or missing references)
			//IL_2185: Expected Obj, but got Unknown
			//IL_0ff1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ff6: Expected Obj, but got Unknown
			//IL_10a9: Expected Obj, but got I
			//IL_10b2: Expected Obj, but got I4
			//IL_1140: Expected I, but got Obj
			//IL_21ad: Expected Obj, but got I
			//IL_21b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_21bb: Expected Obj, but got Unknown
			//IL_21d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_21d6: Expected Obj, but got Unknown
			//IL_10c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_10c5: Expected Obj, but got Unknown
			//IL_1178: Expected Obj, but got I
			//IL_1181: Expected Obj, but got I4
			//IL_120f: Expected I, but got Obj
			//IL_21fe: Expected Obj, but got I
			//IL_2207: Unknown result type (might be due to invalid IL or missing references)
			//IL_220c: Expected Obj, but got Unknown
			//IL_2222: Unknown result type (might be due to invalid IL or missing references)
			//IL_2227: Expected Obj, but got Unknown
			//IL_118f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1194: Expected Obj, but got Unknown
			//IL_1247: Expected Obj, but got I
			//IL_1250: Expected Obj, but got I4
			//IL_12de: Expected I, but got Obj
			//IL_224f: Expected Obj, but got I
			//IL_2258: Unknown result type (might be due to invalid IL or missing references)
			//IL_225d: Expected Obj, but got Unknown
			//IL_2273: Unknown result type (might be due to invalid IL or missing references)
			//IL_2278: Expected Obj, but got Unknown
			//IL_125e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1263: Expected Obj, but got Unknown
			//IL_1316: Expected Obj, but got I
			//IL_131f: Expected Obj, but got I4
			//IL_13ad: Expected I, but got Obj
			//IL_22a0: Expected Obj, but got I
			//IL_22a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_22ae: Expected Obj, but got Unknown
			//IL_22c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_22c9: Expected Obj, but got Unknown
			//IL_132d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1332: Expected Obj, but got Unknown
			//IL_13e5: Expected Obj, but got I
			//IL_13ee: Expected Obj, but got I4
			//IL_147c: Expected I, but got Obj
			//IL_22f1: Expected Obj, but got I
			//IL_22fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_22ff: Expected Obj, but got Unknown
			//IL_2315: Unknown result type (might be due to invalid IL or missing references)
			//IL_231a: Expected Obj, but got Unknown
			//IL_13fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_1401: Expected Obj, but got Unknown
			//IL_14b4: Expected Obj, but got I
			//IL_14bd: Expected Obj, but got I4
			//IL_154b: Expected I, but got Obj
			//IL_2342: Expected Obj, but got I
			//IL_234b: Unknown result type (might be due to invalid IL or missing references)
			//IL_2350: Expected Obj, but got Unknown
			//IL_2366: Unknown result type (might be due to invalid IL or missing references)
			//IL_236b: Expected Obj, but got Unknown
			//IL_14cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_14d0: Expected Obj, but got Unknown
			//IL_1583: Expected Obj, but got I
			//IL_158c: Expected Obj, but got I4
			//IL_161a: Expected I, but got Obj
			//IL_2393: Expected Obj, but got I
			//IL_239c: Unknown result type (might be due to invalid IL or missing references)
			//IL_23a1: Expected Obj, but got Unknown
			//IL_23b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_23bc: Expected Obj, but got Unknown
			//IL_159a: Unknown result type (might be due to invalid IL or missing references)
			//IL_159f: Expected Obj, but got Unknown
			//IL_1652: Expected Obj, but got I
			//IL_165b: Expected Obj, but got I4
			//IL_16e9: Expected I, but got Obj
			//IL_23e4: Expected Obj, but got I
			//IL_23ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_23f2: Expected Obj, but got Unknown
			//IL_2408: Unknown result type (might be due to invalid IL or missing references)
			//IL_240d: Expected Obj, but got Unknown
			//IL_1669: Unknown result type (might be due to invalid IL or missing references)
			//IL_166e: Expected Obj, but got Unknown
			//IL_1721: Expected Obj, but got I
			//IL_172a: Expected Obj, but got I4
			//IL_17b8: Expected I, but got Obj
			//IL_2435: Expected Obj, but got I
			//IL_243e: Unknown result type (might be due to invalid IL or missing references)
			//IL_2443: Expected Obj, but got Unknown
			//IL_2459: Unknown result type (might be due to invalid IL or missing references)
			//IL_245e: Expected Obj, but got Unknown
			//IL_1738: Unknown result type (might be due to invalid IL or missing references)
			//IL_173d: Expected Obj, but got Unknown
			//IL_17f0: Expected Obj, but got I
			//IL_17f9: Expected Obj, but got I4
			//IL_1887: Expected I, but got Obj
			//IL_2486: Expected Obj, but got I
			//IL_248f: Unknown result type (might be due to invalid IL or missing references)
			//IL_2494: Expected Obj, but got Unknown
			//IL_24aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_24af: Expected Obj, but got Unknown
			//IL_1807: Unknown result type (might be due to invalid IL or missing references)
			//IL_180c: Expected Obj, but got Unknown
			//IL_18bf: Expected Obj, but got I
			//IL_18c8: Expected Obj, but got I4
			//IL_1956: Expected I, but got Obj
			//IL_24d7: Expected Obj, but got I
			//IL_24e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_24e5: Expected Obj, but got Unknown
			//IL_24fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_2500: Expected Obj, but got Unknown
			//IL_18d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_18db: Expected Obj, but got Unknown
			//IL_198e: Expected Obj, but got I
			//IL_1997: Expected Obj, but got I4
			//IL_1a25: Expected I, but got Obj
			//IL_2528: Expected Obj, but got I
			//IL_2531: Unknown result type (might be due to invalid IL or missing references)
			//IL_2536: Expected Obj, but got Unknown
			//IL_254c: Unknown result type (might be due to invalid IL or missing references)
			//IL_2551: Expected Obj, but got Unknown
			//IL_19a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_19aa: Expected Obj, but got Unknown
			//IL_1a5d: Expected Obj, but got I
			//IL_1a66: Expected Obj, but got I4
			//IL_1af4: Expected I, but got Obj
			//IL_2579: Expected Obj, but got I
			//IL_2582: Unknown result type (might be due to invalid IL or missing references)
			//IL_2587: Expected Obj, but got Unknown
			//IL_259d: Unknown result type (might be due to invalid IL or missing references)
			//IL_25a2: Expected Obj, but got Unknown
			//IL_1a74: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a79: Expected Obj, but got Unknown
			//IL_1b2c: Expected Obj, but got I
			//IL_1b35: Expected Obj, but got I4
			//IL_25ca: Expected Obj, but got I
			//IL_25d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_25d8: Expected Obj, but got Unknown
			//IL_25ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_25f3: Expected Obj, but got Unknown
			//IL_1b43: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b48: Expected Obj, but got Unknown
			if (instance == null)
			{
				return;
			}
			InputSystemActions wrapper = m_Wrapper;
			if (((List<System.__Canon>)(object)wrapper.m_PlayerActionsCallbackInterfaces).Contains((System.__Canon)instance))
			{
				return;
			}
			InputSystemActions wrapper2 = m_Wrapper;
			List<System.__Canon> playerActionsCallbackInterfaces = (List<System.__Canon>)(object)wrapper2.m_PlayerActionsCallbackInterfaces;
			int version = playerActionsCallbackInterfaces._version + 1;
			playerActionsCallbackInterfaces._version = version;
			System.__Canon[] items = playerActionsCallbackInterfaces._items;
			if (playerActionsCallbackInterfaces._size >= items.Length)
			{
				playerActionsCallbackInterfaces.AddWithResize((System.__Canon)instance);
			}
			else
			{
				int size = playerActionsCallbackInterfaces._size + 1;
				playerActionsCallbackInterfaces._size = size;
				int num = default;
				items[num] = (System.__Canon)instance;
			}
			InputSystemActions wrapper3 = m_Wrapper;
			nint num2 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_018c;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1439 @ r8_v205+v1442 @ rax_v528*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_018c;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1439 @ r8_v205+8+v1500 @ rcx_v368*8]");
			object obj6 = (nint)0 + (nint)19;
			object obj7 = obj6 << 4;
			object obj8 = obj7 + num2;
			goto IL_019b;
			IL_11b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_11c7;
			IL_11c7:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3391 @ rax_v112+8]");
			Action<InputAction.CallbackContext> value = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper4;
			wrapper4.m_Player_Crouch.canceled += value;
			InputSystemActions wrapper5 = m_Wrapper;
			nint num3 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v256 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1287;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v256 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj9 = 0;
			object obj10 = 0;
			while (true)
			{
				object obj11 = obj10 + obj10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3428 @ r8_v142+v3431 @ rax_v301*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj10++;
				object obj12 = obj10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v256 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj12 < 0)
				{
					continue;
				}
				goto IL_1287;
			}
			object obj13 = obj10 + obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3428 @ r8_v142+8+v3489 @ rcx_v242*8]");
			object obj14 = (nint)0 + (nint)7;
			object obj15 = obj14 + 19;
			object obj16 = obj15 << 4;
			object obj17 = obj16 + num3;
			goto IL_1296;
			IL_09b1:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2441 @ rax_v62+8]");
			Action<InputAction.CallbackContext> value2 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper6;
			wrapper6.m_Player_Zoom.performed += value2;
			InputSystemActions wrapper7 = m_Wrapper;
			nint num4 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v246 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0a71;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v246 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj18 = 0;
			object obj19 = 0;
			while (true)
			{
				object obj20 = obj19 + obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2478 @ r8_v172+v2481 @ rax_v411*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj19++;
				object obj21 = obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v246 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj21 < 0)
				{
					continue;
				}
				goto IL_0a71;
			}
			object obj22 = obj19 + obj19;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2478 @ r8_v172+8+v2539 @ rcx_v302*8]");
			object obj23 = (nint)0 + (nint)3;
			object obj24 = obj23 + 19;
			object obj25 = obj24 << 4;
			object obj26 = obj25 + num4;
			goto IL_0a80;
			IL_09a2:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_09b1;
			IL_15c3:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_15d2;
			IL_1356:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1365;
			IL_0e7c:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0e8b;
			IL_0e8b:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3011 @ rax_v92+8]");
			Action<InputAction.CallbackContext> value3 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper8;
			wrapper8.m_Player_Interact.performed += value3;
			InputSystemActions wrapper9 = m_Wrapper;
			nint num5 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0f4b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj27 = 0;
			object obj28 = 0;
			while (true)
			{
				object obj29 = obj28 + obj28;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3048 @ r8_v154+v3051 @ rax_v345*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj28++;
				object obj30 = obj28;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj30 < 0)
				{
					continue;
				}
				goto IL_0f4b;
			}
			object obj31 = obj28 + obj28;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3048 @ r8_v154+8+v3109 @ rcx_v266*8]");
			object obj32 = (nint)0 + (nint)5;
			object obj33 = obj32 + 19;
			object obj34 = obj33 << 4;
			object obj35 = obj34 + num5;
			goto IL_0f5a;
			IL_1b6c:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1b7b;
			IL_018c:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_019b;
			IL_019b:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1497 @ rax_v12+8]");
			Action<InputAction.CallbackContext> value4 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper3.m_Player_Move.started += value4;
			InputSystemActions wrapper10 = m_Wrapper;
			nint num6 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_025b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj36 = 0;
			object obj37 = 0;
			while (true)
			{
				object obj38 = obj37 + obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1532 @ r8_v202+v1535 @ rax_v519*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj37++;
				object obj39 = obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj39 < 0)
				{
					continue;
				}
				goto IL_025b;
			}
			object obj40 = obj37 + obj37;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1532 @ r8_v202+8+v1593 @ rcx_v362*8]");
			object obj41 = (nint)0 + (nint)19;
			object obj42 = obj41 << 4;
			object obj43 = obj42 + num6;
			goto IL_026a;
			IL_15d2:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3866 @ rax_v137+8]");
			Action<InputAction.CallbackContext> value5 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper11;
			wrapper11.m_Player_Previous.performed += value5;
			InputSystemActions wrapper12 = m_Wrapper;
			nint num7 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ r10_v31 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1692;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ r10_v31 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj44 = 0;
			object obj45 = 0;
			while (true)
			{
				object obj46 = obj45 + obj45;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3903 @ r8_v127+v3906 @ rax_v246*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj45++;
				object obj47 = obj45;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ r10_v31 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj47 < 0)
				{
					continue;
				}
				goto IL_1692;
			}
			object obj48 = obj45 + obj45;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3903 @ r8_v127+8+v3964 @ rcx_v212*8]");
			object obj49 = (nint)0 + (nint)8;
			object obj50 = obj49 + 19;
			object obj51 = obj50 << 4;
			object obj52 = obj51 + num7;
			goto IL_16a1;
			IL_0a71:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0a80;
			IL_0a80:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2536 @ rax_v67+8]");
			Action<InputAction.CallbackContext> value6 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper7.m_Player_Zoom.canceled += value6;
			InputSystemActions wrapper13 = m_Wrapper;
			nint num8 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0b40;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj53 = 0;
			object obj54 = 0;
			while (true)
			{
				object obj55 = obj54 + obj54;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2573 @ r8_v169+v2576 @ rax_v400*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj54++;
				object obj56 = obj54;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj56 < 0)
				{
					continue;
				}
				goto IL_0b40;
			}
			object obj57 = obj54 + obj54;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2573 @ r8_v169+8+v2634 @ rcx_v296*8]");
			object obj58 = (nint)0 + (nint)4;
			object obj59 = obj58 + 19;
			object obj60 = obj59 << 4;
			object obj61 = obj60 + num8;
			goto IL_0b4f;
			IL_1761:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1770;
			IL_025b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_026a;
			IL_026a:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1590 @ rax_v17+8]");
			Action<InputAction.CallbackContext> value7 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper10.m_Player_Move.performed += value7;
			InputSystemActions wrapper14 = m_Wrapper;
			nint num9 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_032a;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj62 = 0;
			object obj63 = 0;
			while (true)
			{
				object obj64 = obj63 + obj63;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1625 @ r8_v199+v1628 @ rax_v510*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj63++;
				object obj65 = obj63;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj65 < 0)
				{
					continue;
				}
				goto IL_032a;
			}
			object obj66 = obj63 + obj63;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1625 @ r8_v199+8+v1686 @ rcx_v356*8]");
			object obj67 = (nint)0 + (nint)19;
			object obj68 = obj67 << 4;
			object obj69 = obj68 + num9;
			goto IL_0339;
			IL_19ce:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_19dd;
			IL_10e9:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_10f8;
			IL_10f8:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3296 @ rax_v107+8]");
			Action<InputAction.CallbackContext> value8 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper15;
			wrapper15.m_Player_Crouch.performed += value8;
			wrapper4 = m_Wrapper;
			nint num10 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_11b8;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj70 = 0;
			object obj71 = 0;
			while (true)
			{
				object obj72 = obj71 + obj71;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3333 @ r8_v145+v3336 @ rax_v312*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj71++;
				object obj73 = obj71;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj73 < 0)
				{
					continue;
				}
				goto IL_11b8;
			}
			object obj74 = obj71 + obj71;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3333 @ r8_v145+8+v3394 @ rcx_v248*8]");
			object obj75 = (nint)0 + (nint)6;
			object obj76 = obj75 + 19;
			object obj77 = obj76 << 4;
			object obj78 = obj77 + num10;
			goto IL_11c7;
			IL_1770:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4056 @ rax_v147+8]");
			Action<InputAction.CallbackContext> value9 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper16;
			wrapper16.m_Player_Next.started += value9;
			InputSystemActions wrapper17 = m_Wrapper;
			nint num11 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ r10_v33 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1830;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ r10_v33 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj79 = 0;
			object obj80 = 0;
			while (true)
			{
				object obj81 = obj80 + obj80;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4093 @ r8_v121+v4096 @ rax_v224*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj80++;
				object obj82 = obj80;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ r10_v33 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj82 < 0)
				{
					continue;
				}
				goto IL_1830;
			}
			object obj83 = obj80 + obj80;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4093 @ r8_v121+8+v4154 @ rcx_v200*8]");
			object obj84 = (nint)0 + (nint)9;
			object obj85 = obj84 + 19;
			object obj86 = obj85 << 4;
			object obj87 = obj86 + num11;
			goto IL_183f;
			IL_032a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0339;
			IL_0339:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1683 @ rax_v22+8]");
			Action<InputAction.CallbackContext> value10 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper14.m_Player_Move.canceled += value10;
			InputSystemActions wrapper18 = m_Wrapper;
			nint num12 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_03f9;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj88 = 0;
			object obj89 = 0;
			while (true)
			{
				object obj90 = obj89 + obj89;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1718 @ r8_v196+v1721 @ rax_v499*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj89++;
				object obj91 = obj89;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj91 < 0)
				{
					continue;
				}
				goto IL_03f9;
			}
			object obj92 = obj89 + obj89;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1718 @ r8_v196+8+v1779 @ rcx_v350*8]");
			object obj93 = (nint)0 + (nint)1;
			object obj94 = obj93 + 19;
			object obj95 = obj94 << 4;
			object obj96 = obj95 + num12;
			goto IL_0408;
			IL_1503:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3771 @ rax_v132+8]");
			Action<InputAction.CallbackContext> value11 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper19;
			wrapper19.m_Player_Previous.started += value11;
			wrapper11 = m_Wrapper;
			nint num13 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v260 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_15c3;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v260 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj97 = 0;
			object obj98 = 0;
			while (true)
			{
				object obj99 = obj98 + obj98;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3808 @ r8_v130+v3811 @ rax_v257*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj98++;
				object obj100 = obj98;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v260 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj100 < 0)
				{
					continue;
				}
				goto IL_15c3;
			}
			object obj101 = obj98 + obj98;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3808 @ r8_v130+8+v3869 @ rcx_v218*8]");
			object obj102 = (nint)0 + (nint)8;
			object obj103 = obj102 + 19;
			object obj104 = obj103 << 4;
			object obj105 = obj104 + num13;
			goto IL_15d2;
			IL_0b40:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0b4f;
			IL_0b4f:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2631 @ rax_v72+8]");
			Action<InputAction.CallbackContext> value12 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper13.m_Player_Drop.started += value12;
			InputSystemActions wrapper20 = m_Wrapper;
			nint num14 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0c0f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj106 = 0;
			object obj107 = 0;
			while (true)
			{
				object obj108 = obj107 + obj107;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2668 @ r8_v166+v2671 @ rax_v389*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj107++;
				object obj109 = obj107;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj109 < 0)
				{
					continue;
				}
				goto IL_0c0f;
			}
			object obj110 = obj107 + obj107;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2668 @ r8_v166+8+v2729 @ rcx_v290*8]");
			object obj111 = (nint)0 + (nint)4;
			object obj112 = obj111 + 19;
			object obj113 = obj112 << 4;
			object obj114 = obj113 + num14;
			goto IL_0c1e;
			IL_16a1:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3961 @ rax_v142+8]");
			Action<InputAction.CallbackContext> value13 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper12.m_Player_Previous.canceled += value13;
			wrapper16 = m_Wrapper;
			nint num15 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ r10_v32 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1761;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ r10_v32 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj115 = 0;
			object obj116 = 0;
			while (true)
			{
				object obj117 = obj116 + obj116;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3998 @ r8_v124+v4001 @ rax_v235*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj116++;
				object obj118 = obj116;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ r10_v32 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj118 < 0)
				{
					continue;
				}
				goto IL_1761;
			}
			object obj119 = obj116 + obj116;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3998 @ r8_v124+8+v4059 @ rcx_v206*8]");
			object obj120 = (nint)0 + (nint)9;
			object obj121 = obj120 + 19;
			object obj122 = obj121 << 4;
			object obj123 = obj122 + num15;
			goto IL_1770;
			IL_03f9:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0408;
			IL_0408:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1776 @ rax_v27+8]");
			Action<InputAction.CallbackContext> value14 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper18.m_Player_Look.started += value14;
			InputSystemActions wrapper21 = m_Wrapper;
			nint num16 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_04c8;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj124 = 0;
			object obj125 = 0;
			while (true)
			{
				object obj126 = obj125 + obj125;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1813 @ r8_v193+v1816 @ rax_v488*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj125++;
				object obj127 = obj125;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj127 < 0)
				{
					continue;
				}
				goto IL_04c8;
			}
			object obj128 = obj125 + obj125;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1813 @ r8_v193+8+v1874 @ rcx_v344*8]");
			object obj129 = (nint)0 + (nint)1;
			object obj130 = obj129 + 19;
			object obj131 = obj130 << 4;
			object obj132 = obj131 + num16;
			goto IL_04d7;
			IL_1365:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3581 @ rax_v122+8]");
			Action<InputAction.CallbackContext> value15 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper22;
			wrapper22.m_Player_Jump.performed += value15;
			InputSystemActions wrapper23 = m_Wrapper;
			nint num17 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1425;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj133 = 0;
			object obj134 = 0;
			while (true)
			{
				object obj135 = obj134 + obj134;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3618 @ r8_v136+v3621 @ rax_v279*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj134++;
				object obj136 = obj134;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj136 < 0)
				{
					continue;
				}
				goto IL_1425;
			}
			object obj137 = obj134 + obj134;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3618 @ r8_v136+8+v3679 @ rcx_v230*8]");
			object obj138 = (nint)0 + (nint)7;
			object obj139 = obj138 + 19;
			object obj140 = obj139 << 4;
			object obj141 = obj140 + num17;
			goto IL_1434;
			IL_0f4b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0f5a;
			IL_0f5a:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3106 @ rax_v97+8]");
			Action<InputAction.CallbackContext> value16 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper9.m_Player_Interact.canceled += value16;
			InputSystemActions wrapper24 = m_Wrapper;
			nint num18 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_101a;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj142 = 0;
			object obj143 = 0;
			while (true)
			{
				object obj144 = obj143 + obj143;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3143 @ r8_v151+v3146 @ rax_v334*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj143++;
				object obj145 = obj143;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj145 < 0)
				{
					continue;
				}
				goto IL_101a;
			}
			object obj146 = obj143 + obj143;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3143 @ r8_v151+8+v3204 @ rcx_v260*8]");
			object obj147 = (nint)0 + (nint)6;
			object obj148 = obj147 + 19;
			object obj149 = obj148 << 4;
			object obj150 = obj149 + num18;
			goto IL_1029;
			IL_1425:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1434;
			IL_04c8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_04d7;
			IL_04d7:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1871 @ rax_v32+8]");
			Action<InputAction.CallbackContext> value17 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper21.m_Player_Look.performed += value17;
			InputSystemActions wrapper25 = m_Wrapper;
			nint num19 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0597;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj151 = 0;
			object obj152 = 0;
			while (true)
			{
				object obj153 = obj152 + obj152;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1908 @ r8_v190+v1911 @ rax_v477*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj152++;
				object obj154 = obj152;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj154 < 0)
				{
					continue;
				}
				goto IL_0597;
			}
			object obj155 = obj152 + obj152;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1908 @ r8_v190+8+v1969 @ rcx_v338*8]");
			object obj156 = (nint)0 + (nint)1;
			object obj157 = obj156 + 19;
			object obj158 = obj157 << 4;
			object obj159 = obj158 + num19;
			goto IL_05a6;
			IL_18ff:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_190e;
			IL_0c0f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0c1e;
			IL_0c1e:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2726 @ rax_v77+8]");
			Action<InputAction.CallbackContext> value18 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper20.m_Player_Drop.performed += value18;
			InputSystemActions wrapper26 = m_Wrapper;
			nint num20 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0cde;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj160 = 0;
			object obj161 = 0;
			while (true)
			{
				object obj162 = obj161 + obj161;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2763 @ r8_v163+v2766 @ rax_v378*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj161++;
				object obj163 = obj161;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj163 < 0)
				{
					continue;
				}
				goto IL_0cde;
			}
			object obj164 = obj161 + obj161;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2763 @ r8_v163+8+v2824 @ rcx_v284*8]");
			object obj165 = (nint)0 + (nint)4;
			object obj166 = obj165 + 19;
			object obj167 = obj166 << 4;
			object obj168 = obj167 + num20;
			goto IL_0ced;
			IL_1434:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3676 @ rax_v127+8]");
			Action<InputAction.CallbackContext> value19 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper23.m_Player_Jump.canceled += value19;
			wrapper19 = m_Wrapper;
			nint num21 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_14f4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj169 = 0;
			object obj170 = 0;
			while (true)
			{
				object obj171 = obj170 + obj170;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3713 @ r8_v133+v3716 @ rax_v268*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj170++;
				object obj172 = obj170;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj172 < 0)
				{
					continue;
				}
				goto IL_14f4;
			}
			object obj173 = obj170 + obj170;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3713 @ r8_v133+8+v3774 @ rcx_v224*8]");
			object obj174 = (nint)0 + (nint)8;
			object obj175 = obj174 + 19;
			object obj176 = obj175 << 4;
			object obj177 = obj176 + num21;
			goto IL_1503;
			IL_0597:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_05a6;
			IL_05a6:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1966 @ rax_v37+8]");
			Action<InputAction.CallbackContext> value20 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper25.m_Player_Look.canceled += value20;
			InputSystemActions wrapper27 = m_Wrapper;
			nint num22 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0666;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj178 = 0;
			object obj179 = 0;
			while (true)
			{
				object obj180 = obj179 + obj179;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2003 @ r8_v187+v2006 @ rax_v466*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj179++;
				object obj181 = obj179;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj181 < 0)
				{
					continue;
				}
				goto IL_0666;
			}
			object obj182 = obj179 + obj179;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2003 @ r8_v187+8+v2064 @ rcx_v332*8]");
			object obj183 = (nint)0 + (nint)2;
			object obj184 = obj183 + 19;
			object obj185 = obj184 << 4;
			object obj186 = obj185 + num22;
			goto IL_0675;
			IL_1aac:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4436 @ rax_v167+8]");
			Action<InputAction.CallbackContext> value21 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper28;
			wrapper28.m_Player_Sprint.performed += value21;
			InputSystemActions wrapper29 = m_Wrapper;
			nint num23 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4459 @ r9_v70 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1b6c;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4459 @ r9_v70 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj187 = 0;
			object obj188 = 0;
			while (true)
			{
				object obj189 = obj188 + obj188;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4473 @ r8_v109+v4478 @ rax_v180*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj188++;
				object obj190 = obj188;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4459 @ r9_v70 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj190 < 0)
				{
					continue;
				}
				goto IL_1b6c;
			}
			object obj191 = obj188 + obj188;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4473 @ r8_v109+8+v4532 @ rcx_v177*8]");
			object obj192 = (nint)0 + (nint)10;
			object obj193 = obj192 + 19;
			object obj194 = obj193 << 4;
			object obj195 = obj194 + num23;
			goto IL_1b7b;
			IL_1287:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1296;
			IL_1296:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3486 @ rax_v117+8]");
			Action<InputAction.CallbackContext> value22 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper5.m_Player_Jump.started += value22;
			wrapper22 = m_Wrapper;
			nint num24 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1356;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj196 = 0;
			object obj197 = 0;
			while (true)
			{
				object obj198 = obj197 + obj197;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3523 @ r8_v139+v3526 @ rax_v290*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj197++;
				object obj199 = obj197;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj199 < 0)
				{
					continue;
				}
				goto IL_1356;
			}
			object obj200 = obj197 + obj197;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3523 @ r8_v139+8+v3584 @ rcx_v236*8]");
			object obj201 = (nint)0 + (nint)7;
			object obj202 = obj201 + 19;
			object obj203 = obj202 << 4;
			object obj204 = obj203 + num24;
			goto IL_1365;
			IL_14f4:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1503;
			IL_0666:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0675;
			IL_0675:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2061 @ rax_v42+8]");
			Action<InputAction.CallbackContext> value23 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper27.m_Player_PrimaryAction.started += value23;
			InputSystemActions wrapper30 = m_Wrapper;
			nint num25 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0735;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj205 = 0;
			object obj206 = 0;
			while (true)
			{
				object obj207 = obj206 + obj206;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2098 @ r8_v184+v2101 @ rax_v455*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj206++;
				object obj208 = obj206;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj208 < 0)
				{
					continue;
				}
				goto IL_0735;
			}
			object obj209 = obj206 + obj206;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2098 @ r8_v184+8+v2159 @ rcx_v326*8]");
			object obj210 = (nint)0 + (nint)2;
			object obj211 = obj210 + 19;
			object obj212 = obj211 << 4;
			object obj213 = obj212 + num25;
			goto IL_0744;
			IL_190e:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4246 @ rax_v157+8]");
			Action<InputAction.CallbackContext> value24 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper31;
			wrapper31.m_Player_Next.canceled += value24;
			InputSystemActions wrapper32 = m_Wrapper;
			nint num26 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v265 @ r10_v35 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_19ce;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v265 @ r10_v35 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj214 = 0;
			object obj215 = 0;
			while (true)
			{
				object obj216 = obj215 + obj215;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4283 @ r8_v115+v4286 @ rax_v202*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj215++;
				object obj217 = obj215;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v265 @ r10_v35 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj217 < 0)
				{
					continue;
				}
				goto IL_19ce;
			}
			object obj218 = obj215 + obj215;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4283 @ r8_v115+8+v4344 @ rcx_v188*8]");
			object obj219 = (nint)0 + (nint)10;
			object obj220 = obj219 + 19;
			object obj221 = obj220 << 4;
			object obj222 = obj221 + num26;
			goto IL_19dd;
			IL_0cde:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0ced;
			IL_0ced:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2821 @ rax_v82+8]");
			Action<InputAction.CallbackContext> value25 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper26.m_Player_Drop.canceled += value25;
			InputSystemActions wrapper33 = m_Wrapper;
			nint num27 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0dad;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj223 = 0;
			object obj224 = 0;
			while (true)
			{
				object obj225 = obj224 + obj224;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2858 @ r8_v160+v2861 @ rax_v367*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj224++;
				object obj226 = obj224;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj226 < 0)
				{
					continue;
				}
				goto IL_0dad;
			}
			object obj227 = obj224 + obj224;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2858 @ r8_v160+8+v2919 @ rcx_v278*8]");
			object obj228 = (nint)0 + (nint)5;
			object obj229 = obj228 + 19;
			object obj230 = obj229 << 4;
			object obj231 = obj230 + num27;
			goto IL_0dbc;
			IL_1830:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_183f;
			IL_0735:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0744;
			IL_0744:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2156 @ rax_v47+8]");
			Action<InputAction.CallbackContext> value26 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper30.m_Player_PrimaryAction.performed += value26;
			InputSystemActions wrapper34 = m_Wrapper;
			nint num28 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0804;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj232 = 0;
			object obj233 = 0;
			while (true)
			{
				object obj234 = obj233 + obj233;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2193 @ r8_v181+v2196 @ rax_v444*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj233++;
				object obj235 = obj233;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj235 < 0)
				{
					continue;
				}
				goto IL_0804;
			}
			object obj236 = obj233 + obj233;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2193 @ r8_v181+8+v2254 @ rcx_v320*8]");
			object obj237 = (nint)0 + (nint)2;
			object obj238 = obj237 + 19;
			object obj239 = obj238 << 4;
			object obj240 = obj239 + num28;
			goto IL_0813;
			IL_1b7b:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4529 @ rax_v172+8]");
			Action<InputAction.CallbackContext> value27 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper29.m_Player_Sprint.canceled += value27;
			return;
			IL_101a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1029;
			IL_1029:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3201 @ rax_v102+8]");
			Action<InputAction.CallbackContext> value28 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper24.m_Player_Crouch.started += value28;
			wrapper15 = m_Wrapper;
			nint num29 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_10e9;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj241 = 0;
			object obj242 = 0;
			while (true)
			{
				object obj243 = obj242 + obj242;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3238 @ r8_v148+v3241 @ rax_v323*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj242++;
				object obj244 = obj242;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj244 < 0)
				{
					continue;
				}
				goto IL_10e9;
			}
			object obj245 = obj242 + obj242;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3238 @ r8_v148+8+v3299 @ rcx_v254*8]");
			object obj246 = (nint)0 + (nint)6;
			object obj247 = obj246 + 19;
			object obj248 = obj247 << 4;
			object obj249 = obj248 + num29;
			goto IL_10f8;
			IL_183f:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4151 @ rax_v152+8]");
			Action<InputAction.CallbackContext> value29 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper17.m_Player_Next.performed += value29;
			wrapper31 = m_Wrapper;
			nint num30 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v264 @ r10_v34 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_18ff;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v264 @ r10_v34 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj250 = 0;
			object obj251 = 0;
			while (true)
			{
				object obj252 = obj251 + obj251;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4188 @ r8_v118+v4191 @ rax_v213*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj251++;
				object obj253 = obj251;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v264 @ r10_v34 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj253 < 0)
				{
					continue;
				}
				goto IL_18ff;
			}
			object obj254 = obj251 + obj251;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4188 @ r8_v118+8+v4249 @ rcx_v194*8]");
			object obj255 = (nint)0 + (nint)9;
			object obj256 = obj255 + 19;
			object obj257 = obj256 << 4;
			object obj258 = obj257 + num30;
			goto IL_190e;
			IL_0804:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0813;
			IL_0813:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2251 @ rax_v52+8]");
			Action<InputAction.CallbackContext> value30 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper34.m_Player_PrimaryAction.canceled += value30;
			InputSystemActions wrapper35 = m_Wrapper;
			nint num31 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_08d3;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj259 = 0;
			object obj260 = 0;
			while (true)
			{
				object obj261 = obj260 + obj260;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2288 @ r8_v178+v2291 @ rax_v433*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj260++;
				object obj262 = obj260;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj262 < 0)
				{
					continue;
				}
				goto IL_08d3;
			}
			object obj263 = obj260 + obj260;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2288 @ r8_v178+8+v2349 @ rcx_v314*8]");
			object obj264 = (nint)0 + (nint)3;
			object obj265 = obj264 + 19;
			object obj266 = obj265 << 4;
			object obj267 = obj266 + num31;
			goto IL_08e2;
			IL_1692:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_16a1;
			IL_0dad:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0dbc;
			IL_0dbc:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2916 @ rax_v87+8]");
			Action<InputAction.CallbackContext> value31 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper33.m_Player_Interact.started += value31;
			wrapper8 = m_Wrapper;
			nint num32 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0e7c;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj268 = 0;
			object obj269 = 0;
			while (true)
			{
				object obj270 = obj269 + obj269;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2953 @ r8_v157+v2956 @ rax_v356*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj269++;
				object obj271 = obj269;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj271 < 0)
				{
					continue;
				}
				goto IL_0e7c;
			}
			object obj272 = obj269 + obj269;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2953 @ r8_v157+8+v3014 @ rcx_v272*8]");
			object obj273 = (nint)0 + (nint)5;
			object obj274 = obj273 + 19;
			object obj275 = obj274 << 4;
			object obj276 = obj275 + num32;
			goto IL_0e8b;
			IL_1a9d:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1aac;
			IL_08d3:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_08e2;
			IL_08e2:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2346 @ rax_v57+8]");
			Action<InputAction.CallbackContext> value32 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper35.m_Player_Zoom.started += value32;
			wrapper6 = m_Wrapper;
			nint num33 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_09a2;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj277 = 0;
			object obj278 = 0;
			while (true)
			{
				object obj279 = obj278 + obj278;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2383 @ r8_v175+v2386 @ rax_v422*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj278++;
				object obj280 = obj278;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj280 < 0)
				{
					continue;
				}
				goto IL_09a2;
			}
			object obj281 = obj278 + obj278;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2383 @ r8_v175+8+v2444 @ rcx_v308*8]");
			object obj282 = (nint)0 + (nint)3;
			object obj283 = obj282 + 19;
			object obj284 = obj283 << 4;
			object obj285 = obj284 + num33;
			goto IL_09b1;
			IL_19dd:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4341 @ rax_v162+8]");
			Action<InputAction.CallbackContext> value33 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper32.m_Player_Sprint.started += value33;
			wrapper28 = m_Wrapper;
			nint num34 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ r10_v36 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1a9d;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ r10_v36 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj286 = 0;
			object obj287 = 0;
			while (true)
			{
				object obj288 = obj287 + obj287;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4378 @ r8_v112+v4381 @ rax_v191*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj287++;
				object obj289 = obj287;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ r10_v36 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj289 < 0)
				{
					continue;
				}
				goto IL_1a9d;
			}
			object obj290 = obj287 + obj287;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4378 @ r8_v112+8+v4439 @ rcx_v182*8]");
			object obj291 = (nint)0 + (nint)10;
			object obj292 = obj291 + 19;
			object obj293 = obj292 << 4;
			object obj294 = obj293 + num34;
			goto IL_1aac;
		}

		private void UnregisterCallbacks(IPlayerActions instance)
		{
			//IL_000d: Expected I, but got Obj
			//IL_0045: Expected Obj, but got I
			//IL_004e: Expected Obj, but got I4
			//IL_00dc: Expected I, but got Obj
			//IL_1ac9: Expected Obj, but got I
			//IL_1adf: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ae4: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected Obj, but got Unknown
			//IL_0114: Expected Obj, but got I
			//IL_011d: Expected Obj, but got I4
			//IL_01ab: Expected I, but got Obj
			//IL_1b0c: Expected Obj, but got I
			//IL_1b22: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b27: Expected Obj, but got Unknown
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Expected Obj, but got Unknown
			//IL_01e3: Expected Obj, but got I
			//IL_01ec: Expected Obj, but got I4
			//IL_027a: Expected I, but got Obj
			//IL_1b4f: Expected Obj, but got I
			//IL_1b65: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b6a: Expected Obj, but got Unknown
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Expected Obj, but got Unknown
			//IL_02b2: Expected Obj, but got I
			//IL_02bb: Expected Obj, but got I4
			//IL_0349: Expected I, but got Obj
			//IL_1b92: Expected Obj, but got I
			//IL_1b9b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ba0: Expected Obj, but got Unknown
			//IL_1bb6: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bbb: Expected Obj, but got Unknown
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Expected Obj, but got Unknown
			//IL_0381: Expected Obj, but got I
			//IL_038a: Expected Obj, but got I4
			//IL_0418: Expected I, but got Obj
			//IL_1be3: Expected Obj, but got I
			//IL_1bec: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bf1: Expected Obj, but got Unknown
			//IL_1c07: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c0c: Expected Obj, but got Unknown
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_039d: Expected Obj, but got Unknown
			//IL_0450: Expected Obj, but got I
			//IL_0459: Expected Obj, but got I4
			//IL_04e7: Expected I, but got Obj
			//IL_1c34: Expected Obj, but got I
			//IL_1c3d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c42: Expected Obj, but got Unknown
			//IL_1c58: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c5d: Expected Obj, but got Unknown
			//IL_0467: Unknown result type (might be due to invalid IL or missing references)
			//IL_046c: Expected Obj, but got Unknown
			//IL_051f: Expected Obj, but got I
			//IL_0528: Expected Obj, but got I4
			//IL_05b6: Expected I, but got Obj
			//IL_1c85: Expected Obj, but got I
			//IL_1c8e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c93: Expected Obj, but got Unknown
			//IL_1ca9: Unknown result type (might be due to invalid IL or missing references)
			//IL_1cae: Expected Obj, but got Unknown
			//IL_0536: Unknown result type (might be due to invalid IL or missing references)
			//IL_053b: Expected Obj, but got Unknown
			//IL_05ee: Expected Obj, but got I
			//IL_05f7: Expected Obj, but got I4
			//IL_0685: Expected I, but got Obj
			//IL_1cd6: Expected Obj, but got I
			//IL_1cdf: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ce4: Expected Obj, but got Unknown
			//IL_1cfa: Unknown result type (might be due to invalid IL or missing references)
			//IL_1cff: Expected Obj, but got Unknown
			//IL_0605: Unknown result type (might be due to invalid IL or missing references)
			//IL_060a: Expected Obj, but got Unknown
			//IL_06bd: Expected Obj, but got I
			//IL_06c6: Expected Obj, but got I4
			//IL_0754: Expected I, but got Obj
			//IL_1d27: Expected Obj, but got I
			//IL_1d30: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d35: Expected Obj, but got Unknown
			//IL_1d4b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d50: Expected Obj, but got Unknown
			//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d9: Expected Obj, but got Unknown
			//IL_078c: Expected Obj, but got I
			//IL_0795: Expected Obj, but got I4
			//IL_0823: Expected I, but got Obj
			//IL_1d78: Expected Obj, but got I
			//IL_1d81: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d86: Expected Obj, but got Unknown
			//IL_1d9c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1da1: Expected Obj, but got Unknown
			//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_07a8: Expected Obj, but got Unknown
			//IL_085b: Expected Obj, but got I
			//IL_0864: Expected Obj, but got I4
			//IL_08f2: Expected I, but got Obj
			//IL_1dc9: Expected Obj, but got I
			//IL_1dd2: Unknown result type (might be due to invalid IL or missing references)
			//IL_1dd7: Expected Obj, but got Unknown
			//IL_1ded: Unknown result type (might be due to invalid IL or missing references)
			//IL_1df2: Expected Obj, but got Unknown
			//IL_0872: Unknown result type (might be due to invalid IL or missing references)
			//IL_0877: Expected Obj, but got Unknown
			//IL_092a: Expected Obj, but got I
			//IL_0933: Expected Obj, but got I4
			//IL_09c1: Expected I, but got Obj
			//IL_1e1a: Expected Obj, but got I
			//IL_1e23: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e28: Expected Obj, but got Unknown
			//IL_1e3e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e43: Expected Obj, but got Unknown
			//IL_0941: Unknown result type (might be due to invalid IL or missing references)
			//IL_0946: Expected Obj, but got Unknown
			//IL_09f9: Expected Obj, but got I
			//IL_0a02: Expected Obj, but got I4
			//IL_0a90: Expected I, but got Obj
			//IL_1e6b: Expected Obj, but got I
			//IL_1e74: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e79: Expected Obj, but got Unknown
			//IL_1e8f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e94: Expected Obj, but got Unknown
			//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a15: Expected Obj, but got Unknown
			//IL_0ac8: Expected Obj, but got I
			//IL_0ad1: Expected Obj, but got I4
			//IL_0b5f: Expected I, but got Obj
			//IL_1ebc: Expected Obj, but got I
			//IL_1ec5: Unknown result type (might be due to invalid IL or missing references)
			//IL_1eca: Expected Obj, but got Unknown
			//IL_1ee0: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ee5: Expected Obj, but got Unknown
			//IL_0adf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ae4: Expected Obj, but got Unknown
			//IL_0b97: Expected Obj, but got I
			//IL_0ba0: Expected Obj, but got I4
			//IL_0c2e: Expected I, but got Obj
			//IL_1f0d: Expected Obj, but got I
			//IL_1f16: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f1b: Expected Obj, but got Unknown
			//IL_1f31: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f36: Expected Obj, but got Unknown
			//IL_0bae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bb3: Expected Obj, but got Unknown
			//IL_0c66: Expected Obj, but got I
			//IL_0c6f: Expected Obj, but got I4
			//IL_0cfd: Expected I, but got Obj
			//IL_1f5e: Expected Obj, but got I
			//IL_1f67: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f6c: Expected Obj, but got Unknown
			//IL_1f82: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f87: Expected Obj, but got Unknown
			//IL_0c7d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c82: Expected Obj, but got Unknown
			//IL_0d35: Expected Obj, but got I
			//IL_0d3e: Expected Obj, but got I4
			//IL_0dcc: Expected I, but got Obj
			//IL_1faf: Expected Obj, but got I
			//IL_1fb8: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fbd: Expected Obj, but got Unknown
			//IL_1fd3: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fd8: Expected Obj, but got Unknown
			//IL_0d4c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d51: Expected Obj, but got Unknown
			//IL_0e04: Expected Obj, but got I
			//IL_0e0d: Expected Obj, but got I4
			//IL_0e9b: Expected I, but got Obj
			//IL_2000: Expected Obj, but got I
			//IL_2009: Unknown result type (might be due to invalid IL or missing references)
			//IL_200e: Expected Obj, but got Unknown
			//IL_2024: Unknown result type (might be due to invalid IL or missing references)
			//IL_2029: Expected Obj, but got Unknown
			//IL_0e1b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e20: Expected Obj, but got Unknown
			//IL_0ed3: Expected Obj, but got I
			//IL_0edc: Expected Obj, but got I4
			//IL_0f6a: Expected I, but got Obj
			//IL_2051: Expected Obj, but got I
			//IL_205a: Unknown result type (might be due to invalid IL or missing references)
			//IL_205f: Expected Obj, but got Unknown
			//IL_2075: Unknown result type (might be due to invalid IL or missing references)
			//IL_207a: Expected Obj, but got Unknown
			//IL_0eea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0eef: Expected Obj, but got Unknown
			//IL_0fa2: Expected Obj, but got I
			//IL_0fab: Expected Obj, but got I4
			//IL_1039: Expected I, but got Obj
			//IL_20a2: Expected Obj, but got I
			//IL_20ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_20b0: Expected Obj, but got Unknown
			//IL_20c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_20cb: Expected Obj, but got Unknown
			//IL_0fb9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fbe: Expected Obj, but got Unknown
			//IL_1071: Expected Obj, but got I
			//IL_107a: Expected Obj, but got I4
			//IL_1108: Expected I, but got Obj
			//IL_20f3: Expected Obj, but got I
			//IL_20fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_2101: Expected Obj, but got Unknown
			//IL_2117: Unknown result type (might be due to invalid IL or missing references)
			//IL_211c: Expected Obj, but got Unknown
			//IL_1088: Unknown result type (might be due to invalid IL or missing references)
			//IL_108d: Expected Obj, but got Unknown
			//IL_1140: Expected Obj, but got I
			//IL_1149: Expected Obj, but got I4
			//IL_11d7: Expected I, but got Obj
			//IL_2144: Expected Obj, but got I
			//IL_214d: Unknown result type (might be due to invalid IL or missing references)
			//IL_2152: Expected Obj, but got Unknown
			//IL_2168: Unknown result type (might be due to invalid IL or missing references)
			//IL_216d: Expected Obj, but got Unknown
			//IL_1157: Unknown result type (might be due to invalid IL or missing references)
			//IL_115c: Expected Obj, but got Unknown
			//IL_120f: Expected Obj, but got I
			//IL_1218: Expected Obj, but got I4
			//IL_12a6: Expected I, but got Obj
			//IL_2195: Expected Obj, but got I
			//IL_219e: Unknown result type (might be due to invalid IL or missing references)
			//IL_21a3: Expected Obj, but got Unknown
			//IL_21b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_21be: Expected Obj, but got Unknown
			//IL_1226: Unknown result type (might be due to invalid IL or missing references)
			//IL_122b: Expected Obj, but got Unknown
			//IL_12de: Expected Obj, but got I
			//IL_12e7: Expected Obj, but got I4
			//IL_1375: Expected I, but got Obj
			//IL_21e6: Expected Obj, but got I
			//IL_21ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_21f4: Expected Obj, but got Unknown
			//IL_220a: Unknown result type (might be due to invalid IL or missing references)
			//IL_220f: Expected Obj, but got Unknown
			//IL_12f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_12fa: Expected Obj, but got Unknown
			//IL_13ad: Expected Obj, but got I
			//IL_13b6: Expected Obj, but got I4
			//IL_1444: Expected I, but got Obj
			//IL_2237: Expected Obj, but got I
			//IL_2240: Unknown result type (might be due to invalid IL or missing references)
			//IL_2245: Expected Obj, but got Unknown
			//IL_225b: Unknown result type (might be due to invalid IL or missing references)
			//IL_2260: Expected Obj, but got Unknown
			//IL_13c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_13c9: Expected Obj, but got Unknown
			//IL_147c: Expected Obj, but got I
			//IL_1485: Expected Obj, but got I4
			//IL_1513: Expected I, but got Obj
			//IL_2288: Expected Obj, but got I
			//IL_2291: Unknown result type (might be due to invalid IL or missing references)
			//IL_2296: Expected Obj, but got Unknown
			//IL_22ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_22b1: Expected Obj, but got Unknown
			//IL_1493: Unknown result type (might be due to invalid IL or missing references)
			//IL_1498: Expected Obj, but got Unknown
			//IL_154b: Expected Obj, but got I
			//IL_1554: Expected Obj, but got I4
			//IL_15e2: Expected I, but got Obj
			//IL_22d9: Expected Obj, but got I
			//IL_22e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_22e7: Expected Obj, but got Unknown
			//IL_22fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_2302: Expected Obj, but got Unknown
			//IL_1562: Unknown result type (might be due to invalid IL or missing references)
			//IL_1567: Expected Obj, but got Unknown
			//IL_161a: Expected Obj, but got I
			//IL_1623: Expected Obj, but got I4
			//IL_16b1: Expected I, but got Obj
			//IL_232a: Expected Obj, but got I
			//IL_2333: Unknown result type (might be due to invalid IL or missing references)
			//IL_2338: Expected Obj, but got Unknown
			//IL_234e: Unknown result type (might be due to invalid IL or missing references)
			//IL_2353: Expected Obj, but got Unknown
			//IL_1631: Unknown result type (might be due to invalid IL or missing references)
			//IL_1636: Expected Obj, but got Unknown
			//IL_16e9: Expected Obj, but got I
			//IL_16f2: Expected Obj, but got I4
			//IL_1780: Expected I, but got Obj
			//IL_237b: Expected Obj, but got I
			//IL_2384: Unknown result type (might be due to invalid IL or missing references)
			//IL_2389: Expected Obj, but got Unknown
			//IL_239f: Unknown result type (might be due to invalid IL or missing references)
			//IL_23a4: Expected Obj, but got Unknown
			//IL_1700: Unknown result type (might be due to invalid IL or missing references)
			//IL_1705: Expected Obj, but got Unknown
			//IL_17b8: Expected Obj, but got I
			//IL_17c1: Expected Obj, but got I4
			//IL_184f: Expected I, but got Obj
			//IL_23cc: Expected Obj, but got I
			//IL_23d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_23da: Expected Obj, but got Unknown
			//IL_23f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_23f5: Expected Obj, but got Unknown
			//IL_17cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_17d4: Expected Obj, but got Unknown
			//IL_1887: Expected Obj, but got I
			//IL_1890: Expected Obj, but got I4
			//IL_191e: Expected I, but got Obj
			//IL_241d: Expected Obj, but got I
			//IL_2426: Unknown result type (might be due to invalid IL or missing references)
			//IL_242b: Expected Obj, but got Unknown
			//IL_2441: Unknown result type (might be due to invalid IL or missing references)
			//IL_2446: Expected Obj, but got Unknown
			//IL_189e: Unknown result type (might be due to invalid IL or missing references)
			//IL_18a3: Expected Obj, but got Unknown
			//IL_1956: Expected Obj, but got I
			//IL_195f: Expected Obj, but got I4
			//IL_19ed: Expected I, but got Obj
			//IL_246e: Expected Obj, but got I
			//IL_2477: Unknown result type (might be due to invalid IL or missing references)
			//IL_247c: Expected Obj, but got Unknown
			//IL_2492: Unknown result type (might be due to invalid IL or missing references)
			//IL_2497: Expected Obj, but got Unknown
			//IL_196d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1972: Expected Obj, but got Unknown
			//IL_1a25: Expected Obj, but got I
			//IL_1a2e: Expected Obj, but got I4
			//IL_24bf: Expected Obj, but got I
			//IL_24c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_24cd: Expected Obj, but got Unknown
			//IL_24e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_24e8: Expected Obj, but got Unknown
			//IL_1a3c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a41: Expected Obj, but got Unknown
			InputSystemActions wrapper = m_Wrapper;
			nint num = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1208 @ r9_v68+v1210 @ rax_v521*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1208 @ r9_v68+8+v1300 @ rcx_v361*8]");
			object obj6 = (nint)0 + (nint)19;
			object obj7 = obj6 << 4;
			object obj8 = obj7 + num;
			goto IL_0094;
			IL_124f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_125e;
			IL_0d75:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0d84;
			IL_0d84:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2811 @ rax_v85+8]");
			Action<InputAction.CallbackContext> value = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper2;
			wrapper2.m_Player_Interact.performed -= value;
			InputSystemActions wrapper3 = m_Wrapper;
			nint num2 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0e44;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj9 = 0;
			object obj10 = 0;
			while (true)
			{
				object obj11 = obj10 + obj10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2848 @ r8_v149+v2851 @ rax_v338*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj10++;
				object obj12 = obj10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj12 < 0)
				{
					continue;
				}
				goto IL_0e44;
			}
			object obj13 = obj10 + obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2848 @ r8_v149+8+v2909 @ rcx_v259*8]");
			object obj14 = (nint)0 + (nint)5;
			object obj15 = obj14 + 19;
			object obj16 = obj15 << 4;
			object obj17 = obj16 + num2;
			goto IL_0e53;
			IL_1a65:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1a74;
			IL_0085:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0094;
			IL_0094:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1297 @ rax_v5+8]");
			Action<InputAction.CallbackContext> value2 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper.m_Player_Move.started -= value2;
			InputSystemActions wrapper4 = m_Wrapper;
			nint num3 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0154;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj18 = 0;
			object obj19 = 0;
			while (true)
			{
				object obj20 = obj19 + obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ r8_v197+v1335 @ rax_v512*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj19++;
				object obj21 = obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj21 < 0)
				{
					continue;
				}
				goto IL_0154;
			}
			object obj22 = obj19 + obj19;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ r8_v197+8+v1393 @ rcx_v355*8]");
			object obj23 = (nint)0 + (nint)19;
			object obj24 = obj23 << 4;
			object obj25 = obj24 + num3;
			goto IL_0163;
			IL_14cb:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3666 @ rax_v130+8]");
			Action<InputAction.CallbackContext> value3 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper5;
			wrapper5.m_Player_Previous.performed -= value3;
			InputSystemActions wrapper6 = m_Wrapper;
			nint num4 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_158b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj26 = 0;
			object obj27 = 0;
			while (true)
			{
				object obj28 = obj27 + obj27;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3703 @ r8_v122+v3706 @ rax_v239*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj27++;
				object obj29 = obj27;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj29 < 0)
				{
					continue;
				}
				goto IL_158b;
			}
			object obj30 = obj27 + obj27;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3703 @ r8_v122+8+v3764 @ rcx_v205*8]");
			object obj31 = (nint)0 + (nint)8;
			object obj32 = obj31 + 19;
			object obj33 = obj32 << 4;
			object obj34 = obj33 + num4;
			goto IL_159a;
			IL_096a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0979;
			IL_0979:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2336 @ rax_v60+8]");
			Action<InputAction.CallbackContext> value4 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper7;
			wrapper7.m_Player_Zoom.canceled -= value4;
			InputSystemActions wrapper8 = m_Wrapper;
			nint num5 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0a39;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj35 = 0;
			object obj36 = 0;
			while (true)
			{
				object obj37 = obj36 + obj36;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2373 @ r8_v164+v2376 @ rax_v393*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj36++;
				object obj38 = obj36;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj38 < 0)
				{
					continue;
				}
				goto IL_0a39;
			}
			object obj39 = obj36 + obj36;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2373 @ r8_v164+8+v2434 @ rcx_v289*8]");
			object obj40 = (nint)0 + (nint)4;
			object obj41 = obj40 + 19;
			object obj42 = obj41 << 4;
			object obj43 = obj42 + num5;
			goto IL_0a48;
			IL_165a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1669;
			IL_0154:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0163;
			IL_0163:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1390 @ rax_v10+8]");
			Action<InputAction.CallbackContext> value5 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper4.m_Player_Move.performed -= value5;
			InputSystemActions wrapper9 = m_Wrapper;
			nint num6 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v4 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0223;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v4 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj44 = 0;
			object obj45 = 0;
			while (true)
			{
				object obj46 = obj45 + obj45;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1425 @ r8_v194+v1428 @ rax_v503*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj45++;
				object obj47 = obj45;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v4 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj47 < 0)
				{
					continue;
				}
				goto IL_0223;
			}
			object obj48 = obj45 + obj45;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1425 @ r8_v194+8+v1486 @ rcx_v349*8]");
			object obj49 = (nint)0 + (nint)19;
			object obj50 = obj49 << 4;
			object obj51 = obj50 + num6;
			goto IL_0232;
			IL_18c7:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_18d6;
			IL_0fe2:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0ff1;
			IL_0ff1:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3096 @ rax_v100+8]");
			Action<InputAction.CallbackContext> value6 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper10;
			wrapper10.m_Player_Crouch.performed -= value6;
			InputSystemActions wrapper11 = m_Wrapper;
			nint num7 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v256 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_10b1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v256 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj52 = 0;
			object obj53 = 0;
			while (true)
			{
				object obj54 = obj53 + obj53;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3133 @ r8_v140+v3136 @ rax_v305*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj53++;
				object obj55 = obj53;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v256 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj55 < 0)
				{
					continue;
				}
				goto IL_10b1;
			}
			object obj56 = obj53 + obj53;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3133 @ r8_v140+8+v3194 @ rcx_v241*8]");
			object obj57 = (nint)0 + (nint)6;
			object obj58 = obj57 + 19;
			object obj59 = obj58 << 4;
			object obj60 = obj59 + num7;
			goto IL_10c0;
			IL_1669:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3856 @ rax_v140+8]");
			Action<InputAction.CallbackContext> value7 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper12;
			wrapper12.m_Player_Next.started -= value7;
			InputSystemActions wrapper13 = m_Wrapper;
			nint num8 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v264 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1729;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v264 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj61 = 0;
			object obj62 = 0;
			while (true)
			{
				object obj63 = obj62 + obj62;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3893 @ r8_v116+v3896 @ rax_v217*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj62++;
				object obj64 = obj62;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v264 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj64 < 0)
				{
					continue;
				}
				goto IL_1729;
			}
			object obj65 = obj62 + obj62;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3893 @ r8_v116+8+v3954 @ rcx_v193*8]");
			object obj66 = (nint)0 + (nint)9;
			object obj67 = obj66 + 19;
			object obj68 = obj67 << 4;
			object obj69 = obj68 + num8;
			goto IL_1738;
			IL_0223:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0232;
			IL_0232:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1483 @ rax_v15+8]");
			Action<InputAction.CallbackContext> value8 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper9.m_Player_Move.canceled -= value8;
			InputSystemActions wrapper14 = m_Wrapper;
			nint num9 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_02f2;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj70 = 0;
			object obj71 = 0;
			while (true)
			{
				object obj72 = obj71 + obj71;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1518 @ r8_v191+v1521 @ rax_v492*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj71++;
				object obj73 = obj71;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj73 < 0)
				{
					continue;
				}
				goto IL_02f2;
			}
			object obj74 = obj71 + obj71;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1518 @ r8_v191+8+v1579 @ rcx_v343*8]");
			object obj75 = (nint)0 + (nint)1;
			object obj76 = obj75 + 19;
			object obj77 = obj76 << 4;
			object obj78 = obj77 + num9;
			goto IL_0301;
			IL_13fc:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3571 @ rax_v125+8]");
			Action<InputAction.CallbackContext> value9 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper15;
			wrapper15.m_Player_Previous.started -= value9;
			wrapper5 = m_Wrapper;
			nint num10 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_14bc;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj79 = 0;
			object obj80 = 0;
			while (true)
			{
				object obj81 = obj80 + obj80;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3608 @ r8_v125+v3611 @ rax_v250*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj80++;
				object obj82 = obj80;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj82 < 0)
				{
					continue;
				}
				goto IL_14bc;
			}
			object obj83 = obj80 + obj80;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3608 @ r8_v125+8+v3669 @ rcx_v211*8]");
			object obj84 = (nint)0 + (nint)8;
			object obj85 = obj84 + 19;
			object obj86 = obj85 << 4;
			object obj87 = obj86 + num10;
			goto IL_14cb;
			IL_0a39:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0a48;
			IL_0a48:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2431 @ rax_v65+8]");
			Action<InputAction.CallbackContext> value10 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper8.m_Player_Drop.started -= value10;
			InputSystemActions wrapper16 = m_Wrapper;
			nint num11 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0b08;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj88 = 0;
			object obj89 = 0;
			while (true)
			{
				object obj90 = obj89 + obj89;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2468 @ r8_v161+v2471 @ rax_v382*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj89++;
				object obj91 = obj89;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj91 < 0)
				{
					continue;
				}
				goto IL_0b08;
			}
			object obj92 = obj89 + obj89;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2468 @ r8_v161+8+v2529 @ rcx_v283*8]");
			object obj93 = (nint)0 + (nint)4;
			object obj94 = obj93 + 19;
			object obj95 = obj94 << 4;
			object obj96 = obj95 + num11;
			goto IL_0b17;
			IL_159a:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3761 @ rax_v135+8]");
			Action<InputAction.CallbackContext> value11 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper6.m_Player_Previous.canceled -= value11;
			wrapper12 = m_Wrapper;
			nint num12 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_165a;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj97 = 0;
			object obj98 = 0;
			while (true)
			{
				object obj99 = obj98 + obj98;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3798 @ r8_v119+v3801 @ rax_v228*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj98++;
				object obj100 = obj98;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj100 < 0)
				{
					continue;
				}
				goto IL_165a;
			}
			object obj101 = obj98 + obj98;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3798 @ r8_v119+8+v3859 @ rcx_v199*8]");
			object obj102 = (nint)0 + (nint)9;
			object obj103 = obj102 + 19;
			object obj104 = obj103 << 4;
			object obj105 = obj104 + num12;
			goto IL_1669;
			IL_02f2:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0301;
			IL_0301:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1576 @ rax_v20+8]");
			Action<InputAction.CallbackContext> value12 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper14.m_Player_Look.started -= value12;
			InputSystemActions wrapper17 = m_Wrapper;
			nint num13 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_03c1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj106 = 0;
			object obj107 = 0;
			while (true)
			{
				object obj108 = obj107 + obj107;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1613 @ r8_v188+v1616 @ rax_v481*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj107++;
				object obj109 = obj107;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj109 < 0)
				{
					continue;
				}
				goto IL_03c1;
			}
			object obj110 = obj107 + obj107;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1613 @ r8_v188+8+v1674 @ rcx_v337*8]");
			object obj111 = (nint)0 + (nint)1;
			object obj112 = obj111 + 19;
			object obj113 = obj112 << 4;
			object obj114 = obj113 + num13;
			goto IL_03d0;
			IL_125e:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3381 @ rax_v115+8]");
			Action<InputAction.CallbackContext> value13 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper18;
			wrapper18.m_Player_Jump.performed -= value13;
			InputSystemActions wrapper19 = m_Wrapper;
			nint num14 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_131e;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj115 = 0;
			object obj116 = 0;
			while (true)
			{
				object obj117 = obj116 + obj116;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3418 @ r8_v131+v3421 @ rax_v272*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj116++;
				object obj118 = obj116;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj118 < 0)
				{
					continue;
				}
				goto IL_131e;
			}
			object obj119 = obj116 + obj116;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3418 @ r8_v131+8+v3479 @ rcx_v223*8]");
			object obj120 = (nint)0 + (nint)7;
			object obj121 = obj120 + 19;
			object obj122 = obj121 << 4;
			object obj123 = obj122 + num14;
			goto IL_132d;
			IL_0e44:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0e53;
			IL_0e53:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2906 @ rax_v90+8]");
			Action<InputAction.CallbackContext> value14 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper3.m_Player_Interact.canceled -= value14;
			InputSystemActions wrapper20 = m_Wrapper;
			nint num15 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0f13;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj124 = 0;
			object obj125 = 0;
			while (true)
			{
				object obj126 = obj125 + obj125;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2943 @ r8_v146+v2946 @ rax_v327*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj125++;
				object obj127 = obj125;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj127 < 0)
				{
					continue;
				}
				goto IL_0f13;
			}
			object obj128 = obj125 + obj125;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2943 @ r8_v146+8+v3004 @ rcx_v253*8]");
			object obj129 = (nint)0 + (nint)6;
			object obj130 = obj129 + 19;
			object obj131 = obj130 << 4;
			object obj132 = obj131 + num15;
			goto IL_0f22;
			IL_131e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_132d;
			IL_03c1:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_03d0;
			IL_03d0:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1671 @ rax_v25+8]");
			Action<InputAction.CallbackContext> value15 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper17.m_Player_Look.performed -= value15;
			InputSystemActions wrapper21 = m_Wrapper;
			nint num16 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0490;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj133 = 0;
			object obj134 = 0;
			while (true)
			{
				object obj135 = obj134 + obj134;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1708 @ r8_v185+v1711 @ rax_v470*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj134++;
				object obj136 = obj134;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj136 < 0)
				{
					continue;
				}
				goto IL_0490;
			}
			object obj137 = obj134 + obj134;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1708 @ r8_v185+8+v1769 @ rcx_v331*8]");
			object obj138 = (nint)0 + (nint)1;
			object obj139 = obj138 + 19;
			object obj140 = obj139 << 4;
			object obj141 = obj140 + num16;
			goto IL_049f;
			IL_17f8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1807;
			IL_0b08:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0b17;
			IL_0b17:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2526 @ rax_v70+8]");
			Action<InputAction.CallbackContext> value16 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper16.m_Player_Drop.performed -= value16;
			InputSystemActions wrapper22 = m_Wrapper;
			nint num17 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0bd7;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj142 = 0;
			object obj143 = 0;
			while (true)
			{
				object obj144 = obj143 + obj143;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2563 @ r8_v158+v2566 @ rax_v371*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj143++;
				object obj145 = obj143;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj145 < 0)
				{
					continue;
				}
				goto IL_0bd7;
			}
			object obj146 = obj143 + obj143;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2563 @ r8_v158+8+v2624 @ rcx_v277*8]");
			object obj147 = (nint)0 + (nint)4;
			object obj148 = obj147 + 19;
			object obj149 = obj148 << 4;
			object obj150 = obj149 + num17;
			goto IL_0be6;
			IL_132d:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3476 @ rax_v120+8]");
			Action<InputAction.CallbackContext> value17 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper19.m_Player_Jump.canceled -= value17;
			wrapper15 = m_Wrapper;
			nint num18 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v260 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_13ed;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v260 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj151 = 0;
			object obj152 = 0;
			while (true)
			{
				object obj153 = obj152 + obj152;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3513 @ r8_v128+v3516 @ rax_v261*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj152++;
				object obj154 = obj152;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v260 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj154 < 0)
				{
					continue;
				}
				goto IL_13ed;
			}
			object obj155 = obj152 + obj152;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3513 @ r8_v128+8+v3574 @ rcx_v217*8]");
			object obj156 = (nint)0 + (nint)8;
			object obj157 = obj156 + 19;
			object obj158 = obj157 << 4;
			object obj159 = obj158 + num18;
			goto IL_13fc;
			IL_0490:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_049f;
			IL_049f:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1766 @ rax_v30+8]");
			Action<InputAction.CallbackContext> value18 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper21.m_Player_Look.canceled -= value18;
			InputSystemActions wrapper23 = m_Wrapper;
			nint num19 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_055f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj160 = 0;
			object obj161 = 0;
			while (true)
			{
				object obj162 = obj161 + obj161;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1803 @ r8_v182+v1806 @ rax_v459*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj161++;
				object obj163 = obj161;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj163 < 0)
				{
					continue;
				}
				goto IL_055f;
			}
			object obj164 = obj161 + obj161;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1803 @ r8_v182+8+v1864 @ rcx_v325*8]");
			object obj165 = (nint)0 + (nint)2;
			object obj166 = obj165 + 19;
			object obj167 = obj166 << 4;
			object obj168 = obj167 + num19;
			goto IL_056e;
			IL_19a5:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4236 @ rax_v160+8]");
			Action<InputAction.CallbackContext> value19 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper24;
			wrapper24.m_Player_Sprint.performed -= value19;
			InputSystemActions wrapper25 = m_Wrapper;
			nint num20 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4259 @ r9_v66 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1a65;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4259 @ r9_v66 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj169 = 0;
			object obj170 = 0;
			while (true)
			{
				object obj171 = obj170 + obj170;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4273 @ r8_v104+v4278 @ rax_v173*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj170++;
				object obj172 = obj170;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4259 @ r9_v66 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj172 < 0)
				{
					continue;
				}
				goto IL_1a65;
			}
			object obj173 = obj170 + obj170;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4273 @ r8_v104+8+v4332 @ rcx_v170*8]");
			object obj174 = (nint)0 + (nint)10;
			object obj175 = obj174 + 19;
			object obj176 = obj175 << 4;
			object obj177 = obj176 + num20;
			goto IL_1a74;
			IL_1180:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_118f;
			IL_118f:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3286 @ rax_v110+8]");
			Action<InputAction.CallbackContext> value20 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper26;
			wrapper26.m_Player_Jump.started -= value20;
			wrapper18 = m_Wrapper;
			nint num21 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_124f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj178 = 0;
			object obj179 = 0;
			while (true)
			{
				object obj180 = obj179 + obj179;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3323 @ r8_v134+v3326 @ rax_v283*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj179++;
				object obj181 = obj179;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj181 < 0)
				{
					continue;
				}
				goto IL_124f;
			}
			object obj182 = obj179 + obj179;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3323 @ r8_v134+8+v3384 @ rcx_v229*8]");
			object obj183 = (nint)0 + (nint)7;
			object obj184 = obj183 + 19;
			object obj185 = obj184 << 4;
			object obj186 = obj185 + num21;
			goto IL_125e;
			IL_13ed:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_13fc;
			IL_055f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_056e;
			IL_056e:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1861 @ rax_v35+8]");
			Action<InputAction.CallbackContext> value21 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper23.m_Player_PrimaryAction.started -= value21;
			InputSystemActions wrapper27 = m_Wrapper;
			nint num22 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_062e;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj187 = 0;
			object obj188 = 0;
			while (true)
			{
				object obj189 = obj188 + obj188;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1898 @ r8_v179+v1901 @ rax_v448*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj188++;
				object obj190 = obj188;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj190 < 0)
				{
					continue;
				}
				goto IL_062e;
			}
			object obj191 = obj188 + obj188;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1898 @ r8_v179+8+v1959 @ rcx_v319*8]");
			object obj192 = (nint)0 + (nint)2;
			object obj193 = obj192 + 19;
			object obj194 = obj193 << 4;
			object obj195 = obj194 + num22;
			goto IL_063d;
			IL_1807:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4046 @ rax_v150+8]");
			Action<InputAction.CallbackContext> value22 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper28;
			wrapper28.m_Player_Next.canceled -= value22;
			InputSystemActions wrapper29 = m_Wrapper;
			nint num23 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ r10_v32 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_18c7;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ r10_v32 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj196 = 0;
			object obj197 = 0;
			while (true)
			{
				object obj198 = obj197 + obj197;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4083 @ r8_v110+v4086 @ rax_v195*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj197++;
				object obj199 = obj197;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ r10_v32 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj199 < 0)
				{
					continue;
				}
				goto IL_18c7;
			}
			object obj200 = obj197 + obj197;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4083 @ r8_v110+8+v4144 @ rcx_v181*8]");
			object obj201 = (nint)0 + (nint)10;
			object obj202 = obj201 + 19;
			object obj203 = obj202 << 4;
			object obj204 = obj203 + num23;
			goto IL_18d6;
			IL_0bd7:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0be6;
			IL_0be6:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2621 @ rax_v75+8]");
			Action<InputAction.CallbackContext> value23 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper22.m_Player_Drop.canceled -= value23;
			InputSystemActions wrapper30 = m_Wrapper;
			nint num24 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0ca6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj205 = 0;
			object obj206 = 0;
			while (true)
			{
				object obj207 = obj206 + obj206;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2658 @ r8_v155+v2661 @ rax_v360*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj206++;
				object obj208 = obj206;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj208 < 0)
				{
					continue;
				}
				goto IL_0ca6;
			}
			object obj209 = obj206 + obj206;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2658 @ r8_v155+8+v2719 @ rcx_v271*8]");
			object obj210 = (nint)0 + (nint)5;
			object obj211 = obj210 + 19;
			object obj212 = obj211 << 4;
			object obj213 = obj212 + num24;
			goto IL_0cb5;
			IL_1729:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1738;
			IL_062e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_063d;
			IL_063d:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1956 @ rax_v40+8]");
			Action<InputAction.CallbackContext> value24 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper27.m_Player_PrimaryAction.performed -= value24;
			InputSystemActions wrapper31 = m_Wrapper;
			nint num25 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_06fd;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj214 = 0;
			object obj215 = 0;
			while (true)
			{
				object obj216 = obj215 + obj215;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1993 @ r8_v176+v1996 @ rax_v437*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj215++;
				object obj217 = obj215;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj217 < 0)
				{
					continue;
				}
				goto IL_06fd;
			}
			object obj218 = obj215 + obj215;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1993 @ r8_v176+8+v2054 @ rcx_v313*8]");
			object obj219 = (nint)0 + (nint)2;
			object obj220 = obj219 + 19;
			object obj221 = obj220 << 4;
			object obj222 = obj221 + num25;
			goto IL_070c;
			IL_1a74:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4329 @ rax_v165+8]");
			Action<InputAction.CallbackContext> value25 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper25.m_Player_Sprint.canceled -= value25;
			return;
			IL_0f13:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0f22;
			IL_0f22:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3001 @ rax_v95+8]");
			Action<InputAction.CallbackContext> value26 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper20.m_Player_Crouch.started -= value26;
			wrapper10 = m_Wrapper;
			nint num26 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0fe2;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj223 = 0;
			object obj224 = 0;
			while (true)
			{
				object obj225 = obj224 + obj224;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3038 @ r8_v143+v3041 @ rax_v316*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj224++;
				object obj226 = obj224;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj226 < 0)
				{
					continue;
				}
				goto IL_0fe2;
			}
			object obj227 = obj224 + obj224;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3038 @ r8_v143+8+v3099 @ rcx_v247*8]");
			object obj228 = (nint)0 + (nint)6;
			object obj229 = obj228 + 19;
			object obj230 = obj229 << 4;
			object obj231 = obj230 + num26;
			goto IL_0ff1;
			IL_1738:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3951 @ rax_v145+8]");
			Action<InputAction.CallbackContext> value27 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper13.m_Player_Next.performed -= value27;
			wrapper28 = m_Wrapper;
			nint num27 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v265 @ r10_v31 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_17f8;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v265 @ r10_v31 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj232 = 0;
			object obj233 = 0;
			while (true)
			{
				object obj234 = obj233 + obj233;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3988 @ r8_v113+v3991 @ rax_v206*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj233++;
				object obj235 = obj233;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v265 @ r10_v31 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj235 < 0)
				{
					continue;
				}
				goto IL_17f8;
			}
			object obj236 = obj233 + obj233;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3988 @ r8_v113+8+v4049 @ rcx_v187*8]");
			object obj237 = (nint)0 + (nint)9;
			object obj238 = obj237 + 19;
			object obj239 = obj238 << 4;
			object obj240 = obj239 + num27;
			goto IL_1807;
			IL_06fd:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_070c;
			IL_070c:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2051 @ rax_v45+8]");
			Action<InputAction.CallbackContext> value28 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper31.m_Player_PrimaryAction.canceled -= value28;
			InputSystemActions wrapper32 = m_Wrapper;
			nint num28 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_07cc;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj241 = 0;
			object obj242 = 0;
			while (true)
			{
				object obj243 = obj242 + obj242;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2088 @ r8_v173+v2091 @ rax_v426*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj242++;
				object obj244 = obj242;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj244 < 0)
				{
					continue;
				}
				goto IL_07cc;
			}
			object obj245 = obj242 + obj242;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2088 @ r8_v173+8+v2149 @ rcx_v307*8]");
			object obj246 = (nint)0 + (nint)3;
			object obj247 = obj246 + 19;
			object obj248 = obj247 << 4;
			object obj249 = obj248 + num28;
			goto IL_07db;
			IL_158b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_159a;
			IL_0ca6:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0cb5;
			IL_0cb5:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2716 @ rax_v80+8]");
			Action<InputAction.CallbackContext> value29 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper30.m_Player_Interact.started -= value29;
			wrapper2 = m_Wrapper;
			nint num29 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0d75;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj250 = 0;
			object obj251 = 0;
			while (true)
			{
				object obj252 = obj251 + obj251;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2753 @ r8_v152+v2756 @ rax_v349*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj251++;
				object obj253 = obj251;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj253 < 0)
				{
					continue;
				}
				goto IL_0d75;
			}
			object obj254 = obj251 + obj251;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2753 @ r8_v152+8+v2814 @ rcx_v265*8]");
			object obj255 = (nint)0 + (nint)5;
			object obj256 = obj255 + 19;
			object obj257 = obj256 << 4;
			object obj258 = obj257 + num29;
			goto IL_0d84;
			IL_1996:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_19a5;
			IL_07cc:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_07db;
			IL_07db:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2146 @ rax_v50+8]");
			Action<InputAction.CallbackContext> value30 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper32.m_Player_Zoom.started -= value30;
			InputSystemActions wrapper33 = m_Wrapper;
			nint num30 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v246 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_089b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v246 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj259 = 0;
			object obj260 = 0;
			while (true)
			{
				object obj261 = obj260 + obj260;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2183 @ r8_v170+v2186 @ rax_v415*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj260++;
				object obj262 = obj260;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v246 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj262 < 0)
				{
					continue;
				}
				goto IL_089b;
			}
			object obj263 = obj260 + obj260;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2183 @ r8_v170+8+v2244 @ rcx_v301*8]");
			object obj264 = (nint)0 + (nint)3;
			object obj265 = obj264 + 19;
			object obj266 = obj265 << 4;
			object obj267 = obj266 + num30;
			goto IL_08aa;
			IL_18d6:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4141 @ rax_v155+8]");
			Action<InputAction.CallbackContext> value31 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper29.m_Player_Sprint.started -= value31;
			wrapper24 = m_Wrapper;
			nint num31 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ r10_v33 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1996;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ r10_v33 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj268 = 0;
			object obj269 = 0;
			while (true)
			{
				object obj270 = obj269 + obj269;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4178 @ r8_v107+v4181 @ rax_v184*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj269++;
				object obj271 = obj269;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ r10_v33 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj271 < 0)
				{
					continue;
				}
				goto IL_1996;
			}
			object obj272 = obj269 + obj269;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4178 @ r8_v107+8+v4239 @ rcx_v175*8]");
			object obj273 = (nint)0 + (nint)10;
			object obj274 = obj273 + 19;
			object obj275 = obj274 << 4;
			object obj276 = obj275 + num31;
			goto IL_19a5;
			IL_10b1:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_10c0;
			IL_10c0:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3191 @ rax_v105+8]");
			Action<InputAction.CallbackContext> value32 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper11.m_Player_Crouch.canceled -= value32;
			wrapper26 = m_Wrapper;
			nint num32 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1180;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj277 = 0;
			object obj278 = 0;
			while (true)
			{
				object obj279 = obj278 + obj278;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3228 @ r8_v137+v3231 @ rax_v294*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj278++;
				object obj280 = obj278;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj280 < 0)
				{
					continue;
				}
				goto IL_1180;
			}
			object obj281 = obj278 + obj278;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3228 @ r8_v137+8+v3289 @ rcx_v235*8]");
			object obj282 = (nint)0 + (nint)7;
			object obj283 = obj282 + 19;
			object obj284 = obj283 << 4;
			object obj285 = obj284 + num32;
			goto IL_118f;
			IL_14bc:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_14cb;
			IL_089b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_08aa;
			IL_08aa:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2241 @ rax_v55+8]");
			Action<InputAction.CallbackContext> value33 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper33.m_Player_Zoom.performed -= value33;
			wrapper7 = m_Wrapper;
			nint num33 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_096a;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+90]");
			object obj286 = 0;
			object obj287 = 0;
			while (true)
			{
				object obj288 = obj287 + obj287;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2278 @ r8_v167+v2281 @ rax_v404*8]");
				if (0 == (nint)typeof(IPlayerActions))
				{
					break;
				}
				obj287++;
				object obj289 = obj287;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IPlayerActions>)+126]");
				if ((nint)obj289 < 0)
				{
					continue;
				}
				goto IL_096a;
			}
			object obj290 = obj287 + obj287;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2278 @ r8_v167+8+v2339 @ rcx_v295*8]");
			object obj291 = (nint)0 + (nint)3;
			object obj292 = obj291 + 19;
			object obj293 = obj292 << 4;
			object obj294 = obj293 + num33;
			goto IL_0979;
		}

		public void RemoveCallbacks(IPlayerActions instance)
		{
			InputSystemActions wrapper = m_Wrapper;
			if (((List<System.__Canon>)(object)wrapper.m_PlayerActionsCallbackInterfaces).Remove((System.__Canon)instance))
			{
				UnregisterCallbacks(instance);
			}
		}

		public unsafe void SetCallbacks(IPlayerActions instance)
		{
			//IL_0020: Expected VT, but got Ref
			//IL_0047: Expected VT, but got Ref
			//IL_0068: Expected Obj, but got I4
			//IL_0178: Expected VT, but got Obj
			//IL_0080: Expected Obj, but got I4
			//IL_00a4: Expected VT, but got I
			//IL_012c: Expected Obj, but got I
			InputSystemActions wrapper = m_Wrapper;
			bool flag = m_Wrapper == null;
			PlayerActions playerActions = (PlayerActions)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			if (!flag)
			{
				bool flag2 = wrapper.m_PlayerActionsCallbackInterfaces == null;
				playerActions = (PlayerActions)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BEF130");
					object obj = 0;
					List<System.__Canon>.Enumerator enumerator = default;
					IPlayerActions instance2 = default;
					while (enumerator.MoveNext())
					{
						UnregisterCallbacks(instance2);
						obj = 0;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					playerActions = (PlayerActions)m_Wrapper;
					if (m_Wrapper != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+PlayerActions)+20]");
						playerActions = (PlayerActions)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+PlayerActions)+20]");
						if ((nint)0 != 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+PlayerActions)+1C]");
							_ = (nint)0 + (nint)1;
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+PlayerActions)+18]");
							if ((nint)0 > (nint)0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+PlayerActions)+10]");
								nint num = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+PlayerActions)+18]");
								Array.Clear((Array)num, 0, 0);
							}
							AddCallbacks(instance);
							return;
						}
					}
				}
			}
			throw new NullReferenceException();
		}
	}

	public struct UIActions(InputSystemActions wrapper)
	{
		private InputSystemActions m_Wrapper = wrapper;

		public InputAction Navigate
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_UI_Navigate;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Submit
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_UI_Submit;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Cancel
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_UI_Cancel;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Point
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_UI_Point;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Click
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_UI_Click;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction RightClick
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_UI_RightClick;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction MiddleClick
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_UI_MiddleClick;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction ScrollWheel
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_UI_ScrollWheel;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction TrackedDevicePosition
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_UI_TrackedDevicePosition;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction TrackedDeviceOrientation
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_UI_TrackedDeviceOrientation;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public bool enabled
		{
			get
			{
				//IL_0070: Expected I4, but got Obj
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null && wrapper.m_UI != null)
				{
					return wrapper.m_UI.enabled;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
		}

		public InputActionMap Get()
		{
			InputSystemActions wrapper = m_Wrapper;
			if (m_Wrapper != null)
			{
				return wrapper.m_UI;
			}
			return (InputActionMap)(object)new NullReferenceException();
		}

		public void Enable()
		{
			InputSystemActions wrapper = m_Wrapper;
			wrapper.m_UI.Enable();
		}

		public void Disable()
		{
			InputSystemActions wrapper = m_Wrapper;
			wrapper.m_UI.Disable();
		}

		public static implicit operator InputActionMap(UIActions set)
		{
			//IL_0009: Invalid comparison between VT and I4
			//IL_002a: Expected Obj, but got I
			if (set != (UIActions)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [set @ rcx (GameScripts.Services.InputService.InputSystemActions+UIActions)+80]");
				return (InputActionMap)0;
			}
			return (InputActionMap)(object)new NullReferenceException();
		}

		public void AddCallbacks(IUIActions instance)
		{
			//IL_0114: Expected I, but got Obj
			//IL_014c: Expected Obj, but got I
			//IL_0155: Expected Obj, but got I4
			//IL_01e3: Expected I, but got Obj
			//IL_1967: Expected Obj, but got I
			//IL_197d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1982: Expected Obj, but got Unknown
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Expected Obj, but got Unknown
			//IL_021b: Expected Obj, but got I
			//IL_0224: Expected Obj, but got I4
			//IL_02b2: Expected I, but got Obj
			//IL_19aa: Expected Obj, but got I
			//IL_19c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_19c5: Expected Obj, but got Unknown
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Expected Obj, but got Unknown
			//IL_02ea: Expected Obj, but got I
			//IL_02f3: Expected Obj, but got I4
			//IL_0381: Expected I, but got Obj
			//IL_19ed: Expected Obj, but got I
			//IL_1a03: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a08: Expected Obj, but got Unknown
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Expected Obj, but got Unknown
			//IL_03b9: Expected Obj, but got I
			//IL_03c2: Expected Obj, but got I4
			//IL_0450: Expected I, but got Obj
			//IL_1a30: Expected Obj, but got I
			//IL_1a39: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a3e: Expected Obj, but got Unknown
			//IL_1a54: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a59: Expected Obj, but got Unknown
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Expected Obj, but got Unknown
			//IL_0488: Expected Obj, but got I
			//IL_0491: Expected Obj, but got I4
			//IL_051f: Expected I, but got Obj
			//IL_1a81: Expected Obj, but got I
			//IL_1a8a: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a8f: Expected Obj, but got Unknown
			//IL_1aa5: Unknown result type (might be due to invalid IL or missing references)
			//IL_1aaa: Expected Obj, but got Unknown
			//IL_049f: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Expected Obj, but got Unknown
			//IL_0557: Expected Obj, but got I
			//IL_0560: Expected Obj, but got I4
			//IL_05ee: Expected I, but got Obj
			//IL_1ad2: Expected Obj, but got I
			//IL_1adb: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ae0: Expected Obj, but got Unknown
			//IL_1af6: Unknown result type (might be due to invalid IL or missing references)
			//IL_1afb: Expected Obj, but got Unknown
			//IL_056e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0573: Expected Obj, but got Unknown
			//IL_0626: Expected Obj, but got I
			//IL_062f: Expected Obj, but got I4
			//IL_06bd: Expected I, but got Obj
			//IL_1b23: Expected Obj, but got I
			//IL_1b2c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b31: Expected Obj, but got Unknown
			//IL_1b47: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b4c: Expected Obj, but got Unknown
			//IL_063d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0642: Expected Obj, but got Unknown
			//IL_06f5: Expected Obj, but got I
			//IL_06fe: Expected Obj, but got I4
			//IL_078c: Expected I, but got Obj
			//IL_1b74: Expected Obj, but got I
			//IL_1b7d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b82: Expected Obj, but got Unknown
			//IL_1b98: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b9d: Expected Obj, but got Unknown
			//IL_070c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0711: Expected Obj, but got Unknown
			//IL_07c4: Expected Obj, but got I
			//IL_07cd: Expected Obj, but got I4
			//IL_085b: Expected I, but got Obj
			//IL_1bc5: Expected Obj, but got I
			//IL_1bce: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bd3: Expected Obj, but got Unknown
			//IL_1be9: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bee: Expected Obj, but got Unknown
			//IL_07db: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e0: Expected Obj, but got Unknown
			//IL_0893: Expected Obj, but got I
			//IL_089c: Expected Obj, but got I4
			//IL_092a: Expected I, but got Obj
			//IL_1c16: Expected Obj, but got I
			//IL_1c1f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c24: Expected Obj, but got Unknown
			//IL_1c3a: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c3f: Expected Obj, but got Unknown
			//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_08af: Expected Obj, but got Unknown
			//IL_0962: Expected Obj, but got I
			//IL_096b: Expected Obj, but got I4
			//IL_09f9: Expected I, but got Obj
			//IL_1c67: Expected Obj, but got I
			//IL_1c70: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c75: Expected Obj, but got Unknown
			//IL_1c8b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c90: Expected Obj, but got Unknown
			//IL_0979: Unknown result type (might be due to invalid IL or missing references)
			//IL_097e: Expected Obj, but got Unknown
			//IL_0a31: Expected Obj, but got I
			//IL_0a3a: Expected Obj, but got I4
			//IL_0ac8: Expected I, but got Obj
			//IL_1cb8: Expected Obj, but got I
			//IL_1cc1: Unknown result type (might be due to invalid IL or missing references)
			//IL_1cc6: Expected Obj, but got Unknown
			//IL_1cdc: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ce1: Expected Obj, but got Unknown
			//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a4d: Expected Obj, but got Unknown
			//IL_0b00: Expected Obj, but got I
			//IL_0b09: Expected Obj, but got I4
			//IL_0b97: Expected I, but got Obj
			//IL_1d09: Expected Obj, but got I
			//IL_1d12: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d17: Expected Obj, but got Unknown
			//IL_1d2d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d32: Expected Obj, but got Unknown
			//IL_0b17: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b1c: Expected Obj, but got Unknown
			//IL_0bcf: Expected Obj, but got I
			//IL_0bd8: Expected Obj, but got I4
			//IL_0c66: Expected I, but got Obj
			//IL_1d5a: Expected Obj, but got I
			//IL_1d63: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d68: Expected Obj, but got Unknown
			//IL_1d7e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d83: Expected Obj, but got Unknown
			//IL_0be6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0beb: Expected Obj, but got Unknown
			//IL_0c9e: Expected Obj, but got I
			//IL_0ca7: Expected Obj, but got I4
			//IL_0d35: Expected I, but got Obj
			//IL_1dab: Expected Obj, but got I
			//IL_1db4: Unknown result type (might be due to invalid IL or missing references)
			//IL_1db9: Expected Obj, but got Unknown
			//IL_1dcf: Unknown result type (might be due to invalid IL or missing references)
			//IL_1dd4: Expected Obj, but got Unknown
			//IL_0cb5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cba: Expected Obj, but got Unknown
			//IL_0d6d: Expected Obj, but got I
			//IL_0d76: Expected Obj, but got I4
			//IL_0e04: Expected I, but got Obj
			//IL_1dfc: Expected Obj, but got I
			//IL_1e05: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e0a: Expected Obj, but got Unknown
			//IL_1e20: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e25: Expected Obj, but got Unknown
			//IL_0d84: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d89: Expected Obj, but got Unknown
			//IL_0e3c: Expected Obj, but got I
			//IL_0e45: Expected Obj, but got I4
			//IL_0ed3: Expected I, but got Obj
			//IL_1e4d: Expected Obj, but got I
			//IL_1e56: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e5b: Expected Obj, but got Unknown
			//IL_1e71: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e76: Expected Obj, but got Unknown
			//IL_0e53: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e58: Expected Obj, but got Unknown
			//IL_0f0b: Expected Obj, but got I
			//IL_0f14: Expected Obj, but got I4
			//IL_0fa2: Expected I, but got Obj
			//IL_1e9e: Expected Obj, but got I
			//IL_1ea7: Unknown result type (might be due to invalid IL or missing references)
			//IL_1eac: Expected Obj, but got Unknown
			//IL_1ec2: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ec7: Expected Obj, but got Unknown
			//IL_0f22: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f27: Expected Obj, but got Unknown
			//IL_0fda: Expected Obj, but got I
			//IL_0fe3: Expected Obj, but got I4
			//IL_1071: Expected I, but got Obj
			//IL_1eef: Expected Obj, but got I
			//IL_1ef8: Unknown result type (might be due to invalid IL or missing references)
			//IL_1efd: Expected Obj, but got Unknown
			//IL_1f13: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f18: Expected Obj, but got Unknown
			//IL_0ff1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ff6: Expected Obj, but got Unknown
			//IL_10a9: Expected Obj, but got I
			//IL_10b2: Expected Obj, but got I4
			//IL_1140: Expected I, but got Obj
			//IL_1f40: Expected Obj, but got I
			//IL_1f49: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f4e: Expected Obj, but got Unknown
			//IL_1f64: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f69: Expected Obj, but got Unknown
			//IL_10c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_10c5: Expected Obj, but got Unknown
			//IL_1178: Expected Obj, but got I
			//IL_1181: Expected Obj, but got I4
			//IL_120f: Expected I, but got Obj
			//IL_1f91: Expected Obj, but got I
			//IL_1f9a: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f9f: Expected Obj, but got Unknown
			//IL_1fb5: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fba: Expected Obj, but got Unknown
			//IL_118f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1194: Expected Obj, but got Unknown
			//IL_1247: Expected Obj, but got I
			//IL_1250: Expected Obj, but got I4
			//IL_12de: Expected I, but got Obj
			//IL_1fe2: Expected Obj, but got I
			//IL_1feb: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ff0: Expected Obj, but got Unknown
			//IL_2006: Unknown result type (might be due to invalid IL or missing references)
			//IL_200b: Expected Obj, but got Unknown
			//IL_125e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1263: Expected Obj, but got Unknown
			//IL_1316: Expected Obj, but got I
			//IL_131f: Expected Obj, but got I4
			//IL_13ad: Expected I, but got Obj
			//IL_2033: Expected Obj, but got I
			//IL_203c: Unknown result type (might be due to invalid IL or missing references)
			//IL_2041: Expected Obj, but got Unknown
			//IL_2057: Unknown result type (might be due to invalid IL or missing references)
			//IL_205c: Expected Obj, but got Unknown
			//IL_132d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1332: Expected Obj, but got Unknown
			//IL_13e5: Expected Obj, but got I
			//IL_13ee: Expected Obj, but got I4
			//IL_147c: Expected I, but got Obj
			//IL_2084: Expected Obj, but got I
			//IL_208d: Unknown result type (might be due to invalid IL or missing references)
			//IL_2092: Expected Obj, but got Unknown
			//IL_20a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_20ad: Expected Obj, but got Unknown
			//IL_13fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_1401: Expected Obj, but got Unknown
			//IL_14b4: Expected Obj, but got I
			//IL_14bd: Expected Obj, but got I4
			//IL_154b: Expected I, but got Obj
			//IL_20d5: Expected Obj, but got I
			//IL_20de: Unknown result type (might be due to invalid IL or missing references)
			//IL_20e3: Expected Obj, but got Unknown
			//IL_20f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_20fe: Expected Obj, but got Unknown
			//IL_14cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_14d0: Expected Obj, but got Unknown
			//IL_1583: Expected Obj, but got I
			//IL_158c: Expected Obj, but got I4
			//IL_161a: Expected I, but got Obj
			//IL_2126: Expected Obj, but got I
			//IL_212f: Unknown result type (might be due to invalid IL or missing references)
			//IL_2134: Expected Obj, but got Unknown
			//IL_214a: Unknown result type (might be due to invalid IL or missing references)
			//IL_214f: Expected Obj, but got Unknown
			//IL_159a: Unknown result type (might be due to invalid IL or missing references)
			//IL_159f: Expected Obj, but got Unknown
			//IL_1652: Expected Obj, but got I
			//IL_165b: Expected Obj, but got I4
			//IL_16e9: Expected I, but got Obj
			//IL_2177: Expected Obj, but got I
			//IL_2180: Unknown result type (might be due to invalid IL or missing references)
			//IL_2185: Expected Obj, but got Unknown
			//IL_219b: Unknown result type (might be due to invalid IL or missing references)
			//IL_21a0: Expected Obj, but got Unknown
			//IL_1669: Unknown result type (might be due to invalid IL or missing references)
			//IL_166e: Expected Obj, but got Unknown
			//IL_1721: Expected Obj, but got I
			//IL_172a: Expected Obj, but got I4
			//IL_17b8: Expected I, but got Obj
			//IL_21c8: Expected Obj, but got I
			//IL_21d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_21d6: Expected Obj, but got Unknown
			//IL_21ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_21f1: Expected Obj, but got Unknown
			//IL_1738: Unknown result type (might be due to invalid IL or missing references)
			//IL_173d: Expected Obj, but got Unknown
			//IL_17f0: Expected Obj, but got I
			//IL_17f9: Expected Obj, but got I4
			//IL_1887: Expected I, but got Obj
			//IL_2219: Expected Obj, but got I
			//IL_2222: Unknown result type (might be due to invalid IL or missing references)
			//IL_2227: Expected Obj, but got Unknown
			//IL_223d: Unknown result type (might be due to invalid IL or missing references)
			//IL_2242: Expected Obj, but got Unknown
			//IL_1807: Unknown result type (might be due to invalid IL or missing references)
			//IL_180c: Expected Obj, but got Unknown
			//IL_18bf: Expected Obj, but got I
			//IL_18c8: Expected Obj, but got I4
			//IL_226a: Expected Obj, but got I
			//IL_2273: Unknown result type (might be due to invalid IL or missing references)
			//IL_2278: Expected Obj, but got Unknown
			//IL_228e: Unknown result type (might be due to invalid IL or missing references)
			//IL_2293: Expected Obj, but got Unknown
			//IL_18d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_18db: Expected Obj, but got Unknown
			if (instance == null)
			{
				return;
			}
			InputSystemActions wrapper = m_Wrapper;
			if (((List<System.__Canon>)(object)wrapper.m_UIActionsCallbackInterfaces).Contains((System.__Canon)instance))
			{
				return;
			}
			InputSystemActions wrapper2 = m_Wrapper;
			List<System.__Canon> uIActionsCallbackInterfaces = (List<System.__Canon>)(object)wrapper2.m_UIActionsCallbackInterfaces;
			int version = uIActionsCallbackInterfaces._version + 1;
			uIActionsCallbackInterfaces._version = version;
			System.__Canon[] items = uIActionsCallbackInterfaces._items;
			if (uIActionsCallbackInterfaces._size >= items.Length)
			{
				uIActionsCallbackInterfaces.AddWithResize((System.__Canon)instance);
			}
			else
			{
				int size = uIActionsCallbackInterfaces._size + 1;
				uIActionsCallbackInterfaces._size = size;
				int num = default;
				items[num] = (System.__Canon)instance;
			}
			InputSystemActions wrapper3 = m_Wrapper;
			nint num2 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_018c;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1337 @ r8_v187+v1340 @ rax_v480*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_018c;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1337 @ r8_v187+8+v1398 @ rcx_v335*8]");
			object obj6 = (nint)0 + (nint)19;
			object obj7 = obj6 << 4;
			object obj8 = obj7 + num2;
			goto IL_019b;
			IL_0cde:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0ced;
			IL_0ced:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2719 @ rax_v82+8]");
			Action<InputAction.CallbackContext> value = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper4;
			wrapper4.m_UI_Click.canceled += value;
			InputSystemActions wrapper5 = m_Wrapper;
			nint num3 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0dad;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj9 = 0;
			object obj10 = 0;
			while (true)
			{
				object obj11 = obj10 + obj10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2756 @ r8_v142+v2759 @ rax_v319*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj10++;
				object obj12 = obj10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj12 < 0)
				{
					continue;
				}
				goto IL_0dad;
			}
			object obj13 = obj10 + obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2756 @ r8_v142+8+v2817 @ rcx_v245*8]");
			object obj14 = (nint)0 + (nint)5;
			object obj15 = obj14 + 19;
			object obj16 = obj15 << 4;
			object obj17 = obj16 + num3;
			goto IL_0dbc;
			IL_08e2:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2244 @ rax_v57+8]");
			Action<InputAction.CallbackContext> value2 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper6;
			wrapper6.m_UI_Point.started += value2;
			InputSystemActions wrapper7 = m_Wrapper;
			nint num4 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_09a2;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj18 = 0;
			object obj19 = 0;
			while (true)
			{
				object obj20 = obj19 + obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2281 @ r8_v157+v2284 @ rax_v374*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj19++;
				object obj21 = obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj21 < 0)
				{
					continue;
				}
				goto IL_09a2;
			}
			object obj22 = obj19 + obj19;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2281 @ r8_v157+8+v2342 @ rcx_v275*8]");
			object obj23 = (nint)0 + (nint)3;
			object obj24 = obj23 + 19;
			object obj25 = obj24 << 4;
			object obj26 = obj25 + num4;
			goto IL_09b1;
			IL_08d3:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_08e2;
			IL_1503:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3669 @ rax_v132+8]");
			Action<InputAction.CallbackContext> value3 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper8;
			wrapper8.m_UI_TrackedDevicePosition.started += value3;
			InputSystemActions wrapper9 = m_Wrapper;
			nint num5 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_15c3;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj27 = 0;
			object obj28 = 0;
			while (true)
			{
				object obj29 = obj28 + obj28;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3706 @ r8_v112+v3709 @ rax_v209*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj28++;
				object obj30 = obj28;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj30 < 0)
				{
					continue;
				}
				goto IL_15c3;
			}
			object obj31 = obj28 + obj28;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3706 @ r8_v112+8+v3767 @ rcx_v185*8]");
			object obj32 = (nint)0 + (nint)8;
			object obj33 = obj32 + 19;
			object obj34 = obj33 << 4;
			object obj35 = obj34 + num5;
			goto IL_15d2;
			IL_1770:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3954 @ rax_v147+8]");
			Action<InputAction.CallbackContext> value4 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper10;
			wrapper10.m_UI_TrackedDeviceOrientation.started += value4;
			InputSystemActions wrapper11 = m_Wrapper;
			nint num6 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ r10_v33 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1830;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ r10_v33 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj36 = 0;
			object obj37 = 0;
			while (true)
			{
				object obj38 = obj37 + obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3991 @ r8_v103+v3994 @ rax_v176*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj37++;
				object obj39 = obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ r10_v33 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj39 < 0)
				{
					continue;
				}
				goto IL_1830;
			}
			object obj40 = obj37 + obj37;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3991 @ r8_v103+8+v4052 @ rcx_v167*8]");
			object obj41 = (nint)0 + (nint)9;
			object obj42 = obj41 + 19;
			object obj43 = obj42 << 4;
			object obj44 = obj43 + num6;
			goto IL_183f;
			IL_0f4b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0f5a;
			IL_0f5a:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3004 @ rax_v97+8]");
			Action<InputAction.CallbackContext> value5 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper12;
			wrapper12.m_UI_RightClick.canceled += value5;
			InputSystemActions wrapper13 = m_Wrapper;
			nint num7 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_101a;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj45 = 0;
			object obj46 = 0;
			while (true)
			{
				object obj47 = obj46 + obj46;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3041 @ r8_v133+v3044 @ rax_v286*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj46++;
				object obj48 = obj46;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj48 < 0)
				{
					continue;
				}
				goto IL_101a;
			}
			object obj49 = obj46 + obj46;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3041 @ r8_v133+8+v3102 @ rcx_v227*8]");
			object obj50 = (nint)0 + (nint)6;
			object obj51 = obj50 + 19;
			object obj52 = obj51 << 4;
			object obj53 = obj52 + num7;
			goto IL_1029;
			IL_1830:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_183f;
			IL_018c:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_019b;
			IL_019b:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1395 @ rax_v12+8]");
			Action<InputAction.CallbackContext> value6 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper3.m_UI_Navigate.started += value6;
			InputSystemActions wrapper14 = m_Wrapper;
			nint num8 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_025b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj54 = 0;
			object obj55 = 0;
			while (true)
			{
				object obj56 = obj55 + obj55;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1430 @ r8_v184+v1433 @ rax_v471*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj55++;
				object obj57 = obj55;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj57 < 0)
				{
					continue;
				}
				goto IL_025b;
			}
			object obj58 = obj55 + obj55;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1430 @ r8_v184+8+v1491 @ rcx_v329*8]");
			object obj59 = (nint)0 + (nint)19;
			object obj60 = obj59 << 4;
			object obj61 = obj60 + num8;
			goto IL_026a;
			IL_1692:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_16a1;
			IL_09a2:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_09b1;
			IL_09b1:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2339 @ rax_v62+8]");
			Action<InputAction.CallbackContext> value7 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper7.m_UI_Point.performed += value7;
			InputSystemActions wrapper15 = m_Wrapper;
			nint num9 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0a71;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj62 = 0;
			object obj63 = 0;
			while (true)
			{
				object obj64 = obj63 + obj63;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2376 @ r8_v154+v2379 @ rax_v363*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj63++;
				object obj65 = obj63;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj65 < 0)
				{
					continue;
				}
				goto IL_0a71;
			}
			object obj66 = obj63 + obj63;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2376 @ r8_v154+8+v2437 @ rcx_v269*8]");
			object obj67 = (nint)0 + (nint)3;
			object obj68 = obj67 + 19;
			object obj69 = obj68 << 4;
			object obj70 = obj69 + num9;
			goto IL_0a80;
			IL_1356:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1365;
			IL_025b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_026a;
			IL_026a:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1488 @ rax_v17+8]");
			Action<InputAction.CallbackContext> value8 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper14.m_UI_Navigate.performed += value8;
			InputSystemActions wrapper16 = m_Wrapper;
			nint num10 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_032a;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj71 = 0;
			object obj72 = 0;
			while (true)
			{
				object obj73 = obj72 + obj72;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1523 @ r8_v181+v1526 @ rax_v462*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj72++;
				object obj74 = obj72;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj74 < 0)
				{
					continue;
				}
				goto IL_032a;
			}
			object obj75 = obj72 + obj72;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1523 @ r8_v181+8+v1584 @ rcx_v323*8]");
			object obj76 = (nint)0 + (nint)19;
			object obj77 = obj76 << 4;
			object obj78 = obj77 + num10;
			goto IL_0339;
			IL_190e:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4142 @ rax_v157+8]");
			Action<InputAction.CallbackContext> value9 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper17;
			wrapper17.m_UI_TrackedDeviceOrientation.canceled += value9;
			return;
			IL_0dad:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0dbc;
			IL_0dbc:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2814 @ rax_v87+8]");
			Action<InputAction.CallbackContext> value10 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper5.m_UI_RightClick.started += value10;
			InputSystemActions wrapper18 = m_Wrapper;
			nint num11 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0e7c;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj79 = 0;
			object obj80 = 0;
			while (true)
			{
				object obj81 = obj80 + obj80;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2851 @ r8_v139+v2854 @ rax_v308*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj80++;
				object obj82 = obj80;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj82 < 0)
				{
					continue;
				}
				goto IL_0e7c;
			}
			object obj83 = obj80 + obj80;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2851 @ r8_v139+8+v2912 @ rcx_v239*8]");
			object obj84 = (nint)0 + (nint)5;
			object obj85 = obj84 + 19;
			object obj86 = obj85 << 4;
			object obj87 = obj86 + num11;
			goto IL_0e8b;
			IL_1365:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3479 @ rax_v122+8]");
			Action<InputAction.CallbackContext> value11 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper19;
			wrapper19.m_UI_ScrollWheel.performed += value11;
			InputSystemActions wrapper20 = m_Wrapper;
			nint num12 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1425;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj88 = 0;
			object obj89 = 0;
			while (true)
			{
				object obj90 = obj89 + obj89;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3516 @ r8_v118+v3519 @ rax_v231*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj89++;
				object obj91 = obj89;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj91 < 0)
				{
					continue;
				}
				goto IL_1425;
			}
			object obj92 = obj89 + obj89;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3516 @ r8_v118+8+v3577 @ rcx_v197*8]");
			object obj93 = (nint)0 + (nint)7;
			object obj94 = obj93 + 19;
			object obj95 = obj94 << 4;
			object obj96 = obj95 + num12;
			goto IL_1434;
			IL_032a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0339;
			IL_0339:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1581 @ rax_v22+8]");
			Action<InputAction.CallbackContext> value12 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper16.m_UI_Navigate.canceled += value12;
			InputSystemActions wrapper21 = m_Wrapper;
			nint num13 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_03f9;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj97 = 0;
			object obj98 = 0;
			while (true)
			{
				object obj99 = obj98 + obj98;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1616 @ r8_v178+v1619 @ rax_v451*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj98++;
				object obj100 = obj98;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj100 < 0)
				{
					continue;
				}
				goto IL_03f9;
			}
			object obj101 = obj98 + obj98;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1616 @ r8_v178+8+v1677 @ rcx_v317*8]");
			object obj102 = (nint)0 + (nint)1;
			object obj103 = obj102 + 19;
			object obj104 = obj103 << 4;
			object obj105 = obj104 + num13;
			goto IL_0408;
			IL_16a1:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3859 @ rax_v142+8]");
			Action<InputAction.CallbackContext> value13 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper22;
			wrapper22.m_UI_TrackedDevicePosition.canceled += value13;
			wrapper10 = m_Wrapper;
			nint num14 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ r10_v32 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1761;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ r10_v32 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj106 = 0;
			object obj107 = 0;
			while (true)
			{
				object obj108 = obj107 + obj107;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3896 @ r8_v106+v3899 @ rax_v187*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj107++;
				object obj109 = obj107;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v253 @ r10_v32 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj109 < 0)
				{
					continue;
				}
				goto IL_1761;
			}
			object obj110 = obj107 + obj107;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3896 @ r8_v106+8+v3957 @ rcx_v173*8]");
			object obj111 = (nint)0 + (nint)9;
			object obj112 = obj111 + 19;
			object obj113 = obj112 << 4;
			object obj114 = obj113 + num14;
			goto IL_1770;
			IL_0a71:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0a80;
			IL_0a80:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2434 @ rax_v67+8]");
			Action<InputAction.CallbackContext> value14 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper15.m_UI_Point.canceled += value14;
			InputSystemActions wrapper23 = m_Wrapper;
			nint num15 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0b40;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj115 = 0;
			object obj116 = 0;
			while (true)
			{
				object obj117 = obj116 + obj116;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2471 @ r8_v151+v2474 @ rax_v352*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj116++;
				object obj118 = obj116;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj118 < 0)
				{
					continue;
				}
				goto IL_0b40;
			}
			object obj119 = obj116 + obj116;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2471 @ r8_v151+8+v2532 @ rcx_v263*8]");
			object obj120 = (nint)0 + (nint)4;
			object obj121 = obj120 + 19;
			object obj122 = obj121 << 4;
			object obj123 = obj122 + num15;
			goto IL_0b4f;
			IL_14f4:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1503;
			IL_03f9:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0408;
			IL_0408:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1674 @ rax_v27+8]");
			Action<InputAction.CallbackContext> value15 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper21.m_UI_Submit.started += value15;
			InputSystemActions wrapper24 = m_Wrapper;
			nint num16 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_04c8;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj124 = 0;
			object obj125 = 0;
			while (true)
			{
				object obj126 = obj125 + obj125;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1711 @ r8_v175+v1714 @ rax_v440*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj125++;
				object obj127 = obj125;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj127 < 0)
				{
					continue;
				}
				goto IL_04c8;
			}
			object obj128 = obj125 + obj125;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1711 @ r8_v175+8+v1772 @ rcx_v311*8]");
			object obj129 = (nint)0 + (nint)1;
			object obj130 = obj129 + 19;
			object obj131 = obj130 << 4;
			object obj132 = obj131 + num16;
			goto IL_04d7;
			IL_11b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_11c7;
			IL_10e9:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_10f8;
			IL_10f8:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3194 @ rax_v107+8]");
			Action<InputAction.CallbackContext> value16 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper25;
			wrapper25.m_UI_MiddleClick.performed += value16;
			InputSystemActions wrapper26 = m_Wrapper;
			nint num17 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v246 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_11b8;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v246 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj133 = 0;
			object obj134 = 0;
			while (true)
			{
				object obj135 = obj134 + obj134;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3231 @ r8_v127+v3234 @ rax_v264*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj134++;
				object obj136 = obj134;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v246 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj136 < 0)
				{
					continue;
				}
				goto IL_11b8;
			}
			object obj137 = obj134 + obj134;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3231 @ r8_v127+8+v3292 @ rcx_v215*8]");
			object obj138 = (nint)0 + (nint)6;
			object obj139 = obj138 + 19;
			object obj140 = obj139 << 4;
			object obj141 = obj140 + num17;
			goto IL_11c7;
			IL_15c3:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_15d2;
			IL_04c8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_04d7;
			IL_04d7:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1769 @ rax_v32+8]");
			Action<InputAction.CallbackContext> value17 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper24.m_UI_Submit.performed += value17;
			InputSystemActions wrapper27 = m_Wrapper;
			nint num18 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0597;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj142 = 0;
			object obj143 = 0;
			while (true)
			{
				object obj144 = obj143 + obj143;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1806 @ r8_v172+v1809 @ rax_v429*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj143++;
				object obj145 = obj143;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj145 < 0)
				{
					continue;
				}
				goto IL_0597;
			}
			object obj146 = obj143 + obj143;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1806 @ r8_v172+8+v1867 @ rcx_v305*8]");
			object obj147 = (nint)0 + (nint)1;
			object obj148 = obj147 + 19;
			object obj149 = obj148 << 4;
			object obj150 = obj149 + num18;
			goto IL_05a6;
			IL_183f:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4049 @ rax_v152+8]");
			Action<InputAction.CallbackContext> value18 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper11.m_UI_TrackedDeviceOrientation.performed += value18;
			wrapper17 = m_Wrapper;
			nint num19 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4072 @ r9_v64 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_18ff;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4072 @ r9_v64 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj151 = 0;
			object obj152 = 0;
			while (true)
			{
				object obj153 = obj152 + obj152;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4086 @ r8_v100+v4091 @ rax_v165*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj152++;
				object obj154 = obj152;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4072 @ r9_v64 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj154 < 0)
				{
					continue;
				}
				goto IL_18ff;
			}
			object obj155 = obj152 + obj152;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4086 @ r8_v100+8+v4145 @ rcx_v162*8]");
			object obj156 = (nint)0 + (nint)9;
			object obj157 = obj156 + 19;
			object obj158 = obj157 << 4;
			object obj159 = obj158 + num19;
			goto IL_190e;
			IL_0b40:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0b4f;
			IL_0b4f:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2529 @ rax_v72+8]");
			Action<InputAction.CallbackContext> value19 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper23.m_UI_Click.started += value19;
			InputSystemActions wrapper28 = m_Wrapper;
			nint num20 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0c0f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj160 = 0;
			object obj161 = 0;
			while (true)
			{
				object obj162 = obj161 + obj161;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2566 @ r8_v148+v2569 @ rax_v341*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj161++;
				object obj163 = obj161;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj163 < 0)
				{
					continue;
				}
				goto IL_0c0f;
			}
			object obj164 = obj161 + obj161;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2566 @ r8_v148+8+v2627 @ rcx_v257*8]");
			object obj165 = (nint)0 + (nint)4;
			object obj166 = obj165 + 19;
			object obj167 = obj166 << 4;
			object obj168 = obj167 + num20;
			goto IL_0c1e;
			IL_15d2:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3764 @ rax_v137+8]");
			Action<InputAction.CallbackContext> value20 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper9.m_UI_TrackedDevicePosition.performed += value20;
			wrapper22 = m_Wrapper;
			nint num21 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r10_v31 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1692;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r10_v31 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj169 = 0;
			object obj170 = 0;
			while (true)
			{
				object obj171 = obj170 + obj170;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3801 @ r8_v109+v3804 @ rax_v198*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj170++;
				object obj172 = obj170;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v252 @ r10_v31 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj172 < 0)
				{
					continue;
				}
				goto IL_1692;
			}
			object obj173 = obj170 + obj170;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3801 @ r8_v109+8+v3862 @ rcx_v179*8]");
			object obj174 = (nint)0 + (nint)8;
			object obj175 = obj174 + 19;
			object obj176 = obj175 << 4;
			object obj177 = obj176 + num21;
			goto IL_16a1;
			IL_0597:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_05a6;
			IL_05a6:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1864 @ rax_v37+8]");
			Action<InputAction.CallbackContext> value21 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper27.m_UI_Submit.canceled += value21;
			InputSystemActions wrapper29 = m_Wrapper;
			nint num22 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0666;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj178 = 0;
			object obj179 = 0;
			while (true)
			{
				object obj180 = obj179 + obj179;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1901 @ r8_v169+v1904 @ rax_v418*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj179++;
				object obj181 = obj179;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj181 < 0)
				{
					continue;
				}
				goto IL_0666;
			}
			object obj182 = obj179 + obj179;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1901 @ r8_v169+8+v1962 @ rcx_v299*8]");
			object obj183 = (nint)0 + (nint)2;
			object obj184 = obj183 + 19;
			object obj185 = obj184 << 4;
			object obj186 = obj185 + num22;
			goto IL_0675;
			IL_1761:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1770;
			IL_0e7c:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0e8b;
			IL_0e8b:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2909 @ rax_v92+8]");
			Action<InputAction.CallbackContext> value22 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper18.m_UI_RightClick.performed += value22;
			wrapper12 = m_Wrapper;
			nint num23 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0f4b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj187 = 0;
			object obj188 = 0;
			while (true)
			{
				object obj189 = obj188 + obj188;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2946 @ r8_v136+v2949 @ rax_v297*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj188++;
				object obj190 = obj188;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj190 < 0)
				{
					continue;
				}
				goto IL_0f4b;
			}
			object obj191 = obj188 + obj188;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2946 @ r8_v136+8+v3007 @ rcx_v233*8]");
			object obj192 = (nint)0 + (nint)5;
			object obj193 = obj192 + 19;
			object obj194 = obj193 << 4;
			object obj195 = obj194 + num23;
			goto IL_0f5a;
			IL_18ff:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_190e;
			IL_0666:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0675;
			IL_0675:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1959 @ rax_v42+8]");
			Action<InputAction.CallbackContext> value23 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper29.m_UI_Cancel.started += value23;
			InputSystemActions wrapper30 = m_Wrapper;
			nint num24 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0735;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj196 = 0;
			object obj197 = 0;
			while (true)
			{
				object obj198 = obj197 + obj197;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1996 @ r8_v166+v1999 @ rax_v407*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj197++;
				object obj199 = obj197;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj199 < 0)
				{
					continue;
				}
				goto IL_0735;
			}
			object obj200 = obj197 + obj197;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1996 @ r8_v166+8+v2057 @ rcx_v293*8]");
			object obj201 = (nint)0 + (nint)2;
			object obj202 = obj201 + 19;
			object obj203 = obj202 << 4;
			object obj204 = obj203 + num24;
			goto IL_0744;
			IL_1425:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1434;
			IL_0c0f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0c1e;
			IL_0c1e:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2624 @ rax_v77+8]");
			Action<InputAction.CallbackContext> value24 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper28.m_UI_Click.performed += value24;
			wrapper4 = m_Wrapper;
			nint num25 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0cde;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj205 = 0;
			object obj206 = 0;
			while (true)
			{
				object obj207 = obj206 + obj206;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2661 @ r8_v145+v2664 @ rax_v330*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj206++;
				object obj208 = obj206;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj208 < 0)
				{
					continue;
				}
				goto IL_0cde;
			}
			object obj209 = obj206 + obj206;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2661 @ r8_v145+8+v2722 @ rcx_v251*8]");
			object obj210 = (nint)0 + (nint)4;
			object obj211 = obj210 + 19;
			object obj212 = obj211 << 4;
			object obj213 = obj212 + num25;
			goto IL_0ced;
			IL_1287:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1296;
			IL_0735:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0744;
			IL_0744:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2054 @ rax_v47+8]");
			Action<InputAction.CallbackContext> value25 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper30.m_UI_Cancel.performed += value25;
			InputSystemActions wrapper31 = m_Wrapper;
			nint num26 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0804;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj214 = 0;
			object obj215 = 0;
			while (true)
			{
				object obj216 = obj215 + obj215;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2091 @ r8_v163+v2094 @ rax_v396*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj215++;
				object obj217 = obj215;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj217 < 0)
				{
					continue;
				}
				goto IL_0804;
			}
			object obj218 = obj215 + obj215;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2091 @ r8_v163+8+v2152 @ rcx_v287*8]");
			object obj219 = (nint)0 + (nint)2;
			object obj220 = obj219 + 19;
			object obj221 = obj220 << 4;
			object obj222 = obj221 + num26;
			goto IL_0813;
			IL_11c7:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3289 @ rax_v112+8]");
			Action<InputAction.CallbackContext> value26 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper26.m_UI_MiddleClick.canceled += value26;
			InputSystemActions wrapper32 = m_Wrapper;
			nint num27 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1287;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj223 = 0;
			object obj224 = 0;
			while (true)
			{
				object obj225 = obj224 + obj224;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3326 @ r8_v124+v3329 @ rax_v253*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj224++;
				object obj226 = obj224;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj226 < 0)
				{
					continue;
				}
				goto IL_1287;
			}
			object obj227 = obj224 + obj224;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3326 @ r8_v124+8+v3387 @ rcx_v209*8]");
			object obj228 = (nint)0 + (nint)7;
			object obj229 = obj228 + 19;
			object obj230 = obj229 << 4;
			object obj231 = obj230 + num27;
			goto IL_1296;
			IL_101a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1029;
			IL_1029:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3099 @ rax_v102+8]");
			Action<InputAction.CallbackContext> value27 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper13.m_UI_MiddleClick.started += value27;
			wrapper25 = m_Wrapper;
			nint num28 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_10e9;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj232 = 0;
			object obj233 = 0;
			while (true)
			{
				object obj234 = obj233 + obj233;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3136 @ r8_v130+v3139 @ rax_v275*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj233++;
				object obj235 = obj233;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj235 < 0)
				{
					continue;
				}
				goto IL_10e9;
			}
			object obj236 = obj233 + obj233;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3136 @ r8_v130+8+v3197 @ rcx_v221*8]");
			object obj237 = (nint)0 + (nint)6;
			object obj238 = obj237 + 19;
			object obj239 = obj238 << 4;
			object obj240 = obj239 + num28;
			goto IL_10f8;
			IL_1296:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3384 @ rax_v117+8]");
			Action<InputAction.CallbackContext> value28 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper32.m_UI_ScrollWheel.started += value28;
			wrapper19 = m_Wrapper;
			nint num29 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1356;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj241 = 0;
			object obj242 = 0;
			while (true)
			{
				object obj243 = obj242 + obj242;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3421 @ r8_v121+v3424 @ rax_v242*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj242++;
				object obj244 = obj242;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj244 < 0)
				{
					continue;
				}
				goto IL_1356;
			}
			object obj245 = obj242 + obj242;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3421 @ r8_v121+8+v3482 @ rcx_v203*8]");
			object obj246 = (nint)0 + (nint)7;
			object obj247 = obj246 + 19;
			object obj248 = obj247 << 4;
			object obj249 = obj248 + num29;
			goto IL_1365;
			IL_0804:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0813;
			IL_0813:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2149 @ rax_v52+8]");
			Action<InputAction.CallbackContext> value29 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper31.m_UI_Cancel.canceled += value29;
			wrapper6 = m_Wrapper;
			nint num30 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_08d3;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj250 = 0;
			object obj251 = 0;
			while (true)
			{
				object obj252 = obj251 + obj251;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2186 @ r8_v160+v2189 @ rax_v385*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj251++;
				object obj253 = obj251;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj253 < 0)
				{
					continue;
				}
				goto IL_08d3;
			}
			object obj254 = obj251 + obj251;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2186 @ r8_v160+8+v2247 @ rcx_v281*8]");
			object obj255 = (nint)0 + (nint)3;
			object obj256 = obj255 + 19;
			object obj257 = obj256 << 4;
			object obj258 = obj257 + num30;
			goto IL_08e2;
			IL_1434:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3574 @ rax_v127+8]");
			Action<InputAction.CallbackContext> value30 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper20.m_UI_ScrollWheel.canceled += value30;
			wrapper8 = m_Wrapper;
			nint num31 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_14f4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj259 = 0;
			object obj260 = 0;
			while (true)
			{
				object obj261 = obj260 + obj260;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3611 @ r8_v115+v3614 @ rax_v220*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj260++;
				object obj262 = obj260;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj262 < 0)
				{
					continue;
				}
				goto IL_14f4;
			}
			object obj263 = obj260 + obj260;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3611 @ r8_v115+8+v3672 @ rcx_v191*8]");
			object obj264 = (nint)0 + (nint)8;
			object obj265 = obj264 + 19;
			object obj266 = obj265 << 4;
			object obj267 = obj266 + num31;
			goto IL_1503;
		}

		private void UnregisterCallbacks(IUIActions instance)
		{
			//IL_000d: Expected I, but got Obj
			//IL_0045: Expected Obj, but got I
			//IL_004e: Expected Obj, but got I4
			//IL_00dc: Expected I, but got Obj
			//IL_185c: Expected Obj, but got I
			//IL_1872: Unknown result type (might be due to invalid IL or missing references)
			//IL_1877: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected Obj, but got Unknown
			//IL_0114: Expected Obj, but got I
			//IL_011d: Expected Obj, but got I4
			//IL_01ab: Expected I, but got Obj
			//IL_189f: Expected Obj, but got I
			//IL_18b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_18ba: Expected Obj, but got Unknown
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Expected Obj, but got Unknown
			//IL_01e3: Expected Obj, but got I
			//IL_01ec: Expected Obj, but got I4
			//IL_027a: Expected I, but got Obj
			//IL_18e2: Expected Obj, but got I
			//IL_18f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_18fd: Expected Obj, but got Unknown
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Expected Obj, but got Unknown
			//IL_02b2: Expected Obj, but got I
			//IL_02bb: Expected Obj, but got I4
			//IL_0349: Expected I, but got Obj
			//IL_1925: Expected Obj, but got I
			//IL_192e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1933: Expected Obj, but got Unknown
			//IL_1949: Unknown result type (might be due to invalid IL or missing references)
			//IL_194e: Expected Obj, but got Unknown
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Expected Obj, but got Unknown
			//IL_0381: Expected Obj, but got I
			//IL_038a: Expected Obj, but got I4
			//IL_0418: Expected I, but got Obj
			//IL_1976: Expected Obj, but got I
			//IL_197f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1984: Expected Obj, but got Unknown
			//IL_199a: Unknown result type (might be due to invalid IL or missing references)
			//IL_199f: Expected Obj, but got Unknown
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_039d: Expected Obj, but got Unknown
			//IL_0450: Expected Obj, but got I
			//IL_0459: Expected Obj, but got I4
			//IL_04e7: Expected I, but got Obj
			//IL_19c7: Expected Obj, but got I
			//IL_19d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_19d5: Expected Obj, but got Unknown
			//IL_19eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_19f0: Expected Obj, but got Unknown
			//IL_0467: Unknown result type (might be due to invalid IL or missing references)
			//IL_046c: Expected Obj, but got Unknown
			//IL_051f: Expected Obj, but got I
			//IL_0528: Expected Obj, but got I4
			//IL_05b6: Expected I, but got Obj
			//IL_1a18: Expected Obj, but got I
			//IL_1a21: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a26: Expected Obj, but got Unknown
			//IL_1a3c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a41: Expected Obj, but got Unknown
			//IL_0536: Unknown result type (might be due to invalid IL or missing references)
			//IL_053b: Expected Obj, but got Unknown
			//IL_05ee: Expected Obj, but got I
			//IL_05f7: Expected Obj, but got I4
			//IL_0685: Expected I, but got Obj
			//IL_1a69: Expected Obj, but got I
			//IL_1a72: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a77: Expected Obj, but got Unknown
			//IL_1a8d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a92: Expected Obj, but got Unknown
			//IL_0605: Unknown result type (might be due to invalid IL or missing references)
			//IL_060a: Expected Obj, but got Unknown
			//IL_06bd: Expected Obj, but got I
			//IL_06c6: Expected Obj, but got I4
			//IL_0754: Expected I, but got Obj
			//IL_1aba: Expected Obj, but got I
			//IL_1ac3: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ac8: Expected Obj, but got Unknown
			//IL_1ade: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ae3: Expected Obj, but got Unknown
			//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d9: Expected Obj, but got Unknown
			//IL_078c: Expected Obj, but got I
			//IL_0795: Expected Obj, but got I4
			//IL_0823: Expected I, but got Obj
			//IL_1b0b: Expected Obj, but got I
			//IL_1b14: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b19: Expected Obj, but got Unknown
			//IL_1b2f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b34: Expected Obj, but got Unknown
			//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_07a8: Expected Obj, but got Unknown
			//IL_085b: Expected Obj, but got I
			//IL_0864: Expected Obj, but got I4
			//IL_08f2: Expected I, but got Obj
			//IL_1b5c: Expected Obj, but got I
			//IL_1b65: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b6a: Expected Obj, but got Unknown
			//IL_1b80: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b85: Expected Obj, but got Unknown
			//IL_0872: Unknown result type (might be due to invalid IL or missing references)
			//IL_0877: Expected Obj, but got Unknown
			//IL_092a: Expected Obj, but got I
			//IL_0933: Expected Obj, but got I4
			//IL_09c1: Expected I, but got Obj
			//IL_1bad: Expected Obj, but got I
			//IL_1bb6: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bbb: Expected Obj, but got Unknown
			//IL_1bd1: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bd6: Expected Obj, but got Unknown
			//IL_0941: Unknown result type (might be due to invalid IL or missing references)
			//IL_0946: Expected Obj, but got Unknown
			//IL_09f9: Expected Obj, but got I
			//IL_0a02: Expected Obj, but got I4
			//IL_0a90: Expected I, but got Obj
			//IL_1bfe: Expected Obj, but got I
			//IL_1c07: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c0c: Expected Obj, but got Unknown
			//IL_1c22: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c27: Expected Obj, but got Unknown
			//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a15: Expected Obj, but got Unknown
			//IL_0ac8: Expected Obj, but got I
			//IL_0ad1: Expected Obj, but got I4
			//IL_0b5f: Expected I, but got Obj
			//IL_1c4f: Expected Obj, but got I
			//IL_1c58: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c5d: Expected Obj, but got Unknown
			//IL_1c73: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c78: Expected Obj, but got Unknown
			//IL_0adf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ae4: Expected Obj, but got Unknown
			//IL_0b97: Expected Obj, but got I
			//IL_0ba0: Expected Obj, but got I4
			//IL_0c2e: Expected I, but got Obj
			//IL_1ca0: Expected Obj, but got I
			//IL_1ca9: Unknown result type (might be due to invalid IL or missing references)
			//IL_1cae: Expected Obj, but got Unknown
			//IL_1cc4: Unknown result type (might be due to invalid IL or missing references)
			//IL_1cc9: Expected Obj, but got Unknown
			//IL_0bae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bb3: Expected Obj, but got Unknown
			//IL_0c66: Expected Obj, but got I
			//IL_0c6f: Expected Obj, but got I4
			//IL_0cfd: Expected I, but got Obj
			//IL_1cf1: Expected Obj, but got I
			//IL_1cfa: Unknown result type (might be due to invalid IL or missing references)
			//IL_1cff: Expected Obj, but got Unknown
			//IL_1d15: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d1a: Expected Obj, but got Unknown
			//IL_0c7d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c82: Expected Obj, but got Unknown
			//IL_0d35: Expected Obj, but got I
			//IL_0d3e: Expected Obj, but got I4
			//IL_0dcc: Expected I, but got Obj
			//IL_1d42: Expected Obj, but got I
			//IL_1d4b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d50: Expected Obj, but got Unknown
			//IL_1d66: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d6b: Expected Obj, but got Unknown
			//IL_0d4c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d51: Expected Obj, but got Unknown
			//IL_0e04: Expected Obj, but got I
			//IL_0e0d: Expected Obj, but got I4
			//IL_0e9b: Expected I, but got Obj
			//IL_1d93: Expected Obj, but got I
			//IL_1d9c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1da1: Expected Obj, but got Unknown
			//IL_1db7: Unknown result type (might be due to invalid IL or missing references)
			//IL_1dbc: Expected Obj, but got Unknown
			//IL_0e1b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e20: Expected Obj, but got Unknown
			//IL_0ed3: Expected Obj, but got I
			//IL_0edc: Expected Obj, but got I4
			//IL_0f6a: Expected I, but got Obj
			//IL_1de4: Expected Obj, but got I
			//IL_1ded: Unknown result type (might be due to invalid IL or missing references)
			//IL_1df2: Expected Obj, but got Unknown
			//IL_1e08: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e0d: Expected Obj, but got Unknown
			//IL_0eea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0eef: Expected Obj, but got Unknown
			//IL_0fa2: Expected Obj, but got I
			//IL_0fab: Expected Obj, but got I4
			//IL_1039: Expected I, but got Obj
			//IL_1e35: Expected Obj, but got I
			//IL_1e3e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e43: Expected Obj, but got Unknown
			//IL_1e59: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e5e: Expected Obj, but got Unknown
			//IL_0fb9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fbe: Expected Obj, but got Unknown
			//IL_1071: Expected Obj, but got I
			//IL_107a: Expected Obj, but got I4
			//IL_1108: Expected I, but got Obj
			//IL_1e86: Expected Obj, but got I
			//IL_1e8f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e94: Expected Obj, but got Unknown
			//IL_1eaa: Unknown result type (might be due to invalid IL or missing references)
			//IL_1eaf: Expected Obj, but got Unknown
			//IL_1088: Unknown result type (might be due to invalid IL or missing references)
			//IL_108d: Expected Obj, but got Unknown
			//IL_1140: Expected Obj, but got I
			//IL_1149: Expected Obj, but got I4
			//IL_11d7: Expected I, but got Obj
			//IL_1ed7: Expected Obj, but got I
			//IL_1ee0: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ee5: Expected Obj, but got Unknown
			//IL_1efb: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f00: Expected Obj, but got Unknown
			//IL_1157: Unknown result type (might be due to invalid IL or missing references)
			//IL_115c: Expected Obj, but got Unknown
			//IL_120f: Expected Obj, but got I
			//IL_1218: Expected Obj, but got I4
			//IL_12a6: Expected I, but got Obj
			//IL_1f28: Expected Obj, but got I
			//IL_1f31: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f36: Expected Obj, but got Unknown
			//IL_1f4c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f51: Expected Obj, but got Unknown
			//IL_1226: Unknown result type (might be due to invalid IL or missing references)
			//IL_122b: Expected Obj, but got Unknown
			//IL_12de: Expected Obj, but got I
			//IL_12e7: Expected Obj, but got I4
			//IL_1375: Expected I, but got Obj
			//IL_1f79: Expected Obj, but got I
			//IL_1f82: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f87: Expected Obj, but got Unknown
			//IL_1f9d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fa2: Expected Obj, but got Unknown
			//IL_12f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_12fa: Expected Obj, but got Unknown
			//IL_13ad: Expected Obj, but got I
			//IL_13b6: Expected Obj, but got I4
			//IL_1444: Expected I, but got Obj
			//IL_1fca: Expected Obj, but got I
			//IL_1fd3: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fd8: Expected Obj, but got Unknown
			//IL_1fee: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ff3: Expected Obj, but got Unknown
			//IL_13c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_13c9: Expected Obj, but got Unknown
			//IL_147c: Expected Obj, but got I
			//IL_1485: Expected Obj, but got I4
			//IL_1513: Expected I, but got Obj
			//IL_201b: Expected Obj, but got I
			//IL_2024: Unknown result type (might be due to invalid IL or missing references)
			//IL_2029: Expected Obj, but got Unknown
			//IL_203f: Unknown result type (might be due to invalid IL or missing references)
			//IL_2044: Expected Obj, but got Unknown
			//IL_1493: Unknown result type (might be due to invalid IL or missing references)
			//IL_1498: Expected Obj, but got Unknown
			//IL_154b: Expected Obj, but got I
			//IL_1554: Expected Obj, but got I4
			//IL_15e2: Expected I, but got Obj
			//IL_206c: Expected Obj, but got I
			//IL_2075: Unknown result type (might be due to invalid IL or missing references)
			//IL_207a: Expected Obj, but got Unknown
			//IL_2090: Unknown result type (might be due to invalid IL or missing references)
			//IL_2095: Expected Obj, but got Unknown
			//IL_1562: Unknown result type (might be due to invalid IL or missing references)
			//IL_1567: Expected Obj, but got Unknown
			//IL_161a: Expected Obj, but got I
			//IL_1623: Expected Obj, but got I4
			//IL_16b1: Expected I, but got Obj
			//IL_20bd: Expected Obj, but got I
			//IL_20c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_20cb: Expected Obj, but got Unknown
			//IL_20e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_20e6: Expected Obj, but got Unknown
			//IL_1631: Unknown result type (might be due to invalid IL or missing references)
			//IL_1636: Expected Obj, but got Unknown
			//IL_16e9: Expected Obj, but got I
			//IL_16f2: Expected Obj, but got I4
			//IL_1780: Expected I, but got Obj
			//IL_210e: Expected Obj, but got I
			//IL_2117: Unknown result type (might be due to invalid IL or missing references)
			//IL_211c: Expected Obj, but got Unknown
			//IL_2132: Unknown result type (might be due to invalid IL or missing references)
			//IL_2137: Expected Obj, but got Unknown
			//IL_1700: Unknown result type (might be due to invalid IL or missing references)
			//IL_1705: Expected Obj, but got Unknown
			//IL_17b8: Expected Obj, but got I
			//IL_17c1: Expected Obj, but got I4
			//IL_215f: Expected Obj, but got I
			//IL_2168: Unknown result type (might be due to invalid IL or missing references)
			//IL_216d: Expected Obj, but got Unknown
			//IL_2183: Unknown result type (might be due to invalid IL or missing references)
			//IL_2188: Expected Obj, but got Unknown
			//IL_17cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_17d4: Expected Obj, but got Unknown
			InputSystemActions wrapper = m_Wrapper;
			nint num = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1106 @ r9_v62+v1108 @ rax_v473*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1106 @ r9_v62+8+v1198 @ rcx_v328*8]");
			object obj6 = (nint)0 + (nint)19;
			object obj7 = obj6 << 4;
			object obj8 = obj7 + num;
			goto IL_0094;
			IL_1669:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3754 @ rax_v140+8]");
			Action<InputAction.CallbackContext> value = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper2;
			wrapper2.m_UI_TrackedDeviceOrientation.started -= value;
			InputSystemActions wrapper3 = m_Wrapper;
			nint num2 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1729;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj9 = 0;
			object obj10 = 0;
			while (true)
			{
				object obj11 = obj10 + obj10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3791 @ r8_v98+v3794 @ rax_v169*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj10++;
				object obj12 = obj10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj12 < 0)
				{
					continue;
				}
				goto IL_1729;
			}
			object obj13 = obj10 + obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3791 @ r8_v98+8+v3852 @ rcx_v160*8]");
			object obj14 = (nint)0 + (nint)9;
			object obj15 = obj14 + 19;
			object obj16 = obj15 << 4;
			object obj17 = obj16 + num2;
			goto IL_1738;
			IL_0e44:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0e53;
			IL_0e53:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2804 @ rax_v90+8]");
			Action<InputAction.CallbackContext> value2 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper4;
			wrapper4.m_UI_RightClick.canceled -= value2;
			InputSystemActions wrapper5 = m_Wrapper;
			nint num3 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0f13;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj18 = 0;
			object obj19 = 0;
			while (true)
			{
				object obj20 = obj19 + obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2841 @ r8_v128+v2844 @ rax_v279*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj19++;
				object obj21 = obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj21 < 0)
				{
					continue;
				}
				goto IL_0f13;
			}
			object obj22 = obj19 + obj19;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2841 @ r8_v128+8+v2902 @ rcx_v220*8]");
			object obj23 = (nint)0 + (nint)6;
			object obj24 = obj23 + 19;
			object obj25 = obj24 << 4;
			object obj26 = obj25 + num3;
			goto IL_0f22;
			IL_1729:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1738;
			IL_0085:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0094;
			IL_0094:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1195 @ rax_v5+8]");
			Action<InputAction.CallbackContext> value3 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper.m_UI_Navigate.started -= value3;
			InputSystemActions wrapper6 = m_Wrapper;
			nint num4 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0154;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj27 = 0;
			object obj28 = 0;
			while (true)
			{
				object obj29 = obj28 + obj28;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1230 @ r8_v179+v1233 @ rax_v464*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj28++;
				object obj30 = obj28;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj30 < 0)
				{
					continue;
				}
				goto IL_0154;
			}
			object obj31 = obj28 + obj28;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1230 @ r8_v179+8+v1291 @ rcx_v322*8]");
			object obj32 = (nint)0 + (nint)19;
			object obj33 = obj32 << 4;
			object obj34 = obj33 + num4;
			goto IL_0163;
			IL_158b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_159a;
			IL_089b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_08aa;
			IL_08aa:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2139 @ rax_v55+8]");
			Action<InputAction.CallbackContext> value4 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper7;
			wrapper7.m_UI_Point.performed -= value4;
			InputSystemActions wrapper8 = m_Wrapper;
			nint num5 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_096a;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj35 = 0;
			object obj36 = 0;
			while (true)
			{
				object obj37 = obj36 + obj36;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2176 @ r8_v149+v2179 @ rax_v356*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj36++;
				object obj38 = obj36;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj38 < 0)
				{
					continue;
				}
				goto IL_096a;
			}
			object obj39 = obj36 + obj36;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2176 @ r8_v149+8+v2237 @ rcx_v262*8]");
			object obj40 = (nint)0 + (nint)3;
			object obj41 = obj40 + 19;
			object obj42 = obj41 << 4;
			object obj43 = obj42 + num5;
			goto IL_0979;
			IL_124f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_125e;
			IL_0154:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0163;
			IL_0163:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1288 @ rax_v10+8]");
			Action<InputAction.CallbackContext> value5 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper6.m_UI_Navigate.performed -= value5;
			InputSystemActions wrapper9 = m_Wrapper;
			nint num6 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v223 @ r10_v4 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0223;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v223 @ r10_v4 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj44 = 0;
			object obj45 = 0;
			while (true)
			{
				object obj46 = obj45 + obj45;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1323 @ r8_v176+v1326 @ rax_v455*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj45++;
				object obj47 = obj45;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v223 @ r10_v4 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj47 < 0)
				{
					continue;
				}
				goto IL_0223;
			}
			object obj48 = obj45 + obj45;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1323 @ r8_v176+8+v1384 @ rcx_v316*8]");
			object obj49 = (nint)0 + (nint)19;
			object obj50 = obj49 << 4;
			object obj51 = obj50 + num6;
			goto IL_0232;
			IL_1807:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3942 @ rax_v150+8]");
			Action<InputAction.CallbackContext> value6 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper10;
			wrapper10.m_UI_TrackedDeviceOrientation.canceled -= value6;
			return;
			IL_0ca6:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0cb5;
			IL_0cb5:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2614 @ rax_v80+8]");
			Action<InputAction.CallbackContext> value7 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper11;
			wrapper11.m_UI_RightClick.started -= value7;
			InputSystemActions wrapper12 = m_Wrapper;
			nint num7 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0d75;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj52 = 0;
			object obj53 = 0;
			while (true)
			{
				object obj54 = obj53 + obj53;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2651 @ r8_v134+v2654 @ rax_v301*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj53++;
				object obj55 = obj53;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj55 < 0)
				{
					continue;
				}
				goto IL_0d75;
			}
			object obj56 = obj53 + obj53;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2651 @ r8_v134+8+v2712 @ rcx_v232*8]");
			object obj57 = (nint)0 + (nint)5;
			object obj58 = obj57 + 19;
			object obj59 = obj58 << 4;
			object obj60 = obj59 + num7;
			goto IL_0d84;
			IL_125e:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3279 @ rax_v115+8]");
			Action<InputAction.CallbackContext> value8 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper13;
			wrapper13.m_UI_ScrollWheel.performed -= value8;
			InputSystemActions wrapper14 = m_Wrapper;
			nint num8 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_131e;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj61 = 0;
			object obj62 = 0;
			while (true)
			{
				object obj63 = obj62 + obj62;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3316 @ r8_v113+v3319 @ rax_v224*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj62++;
				object obj64 = obj62;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj64 < 0)
				{
					continue;
				}
				goto IL_131e;
			}
			object obj65 = obj62 + obj62;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3316 @ r8_v113+8+v3377 @ rcx_v190*8]");
			object obj66 = (nint)0 + (nint)7;
			object obj67 = obj66 + 19;
			object obj68 = obj67 << 4;
			object obj69 = obj68 + num8;
			goto IL_132d;
			IL_0223:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0232;
			IL_0232:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1381 @ rax_v15+8]");
			Action<InputAction.CallbackContext> value9 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper9.m_UI_Navigate.canceled -= value9;
			InputSystemActions wrapper15 = m_Wrapper;
			nint num9 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_02f2;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj70 = 0;
			object obj71 = 0;
			while (true)
			{
				object obj72 = obj71 + obj71;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1416 @ r8_v173+v1419 @ rax_v444*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj71++;
				object obj73 = obj71;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj73 < 0)
				{
					continue;
				}
				goto IL_02f2;
			}
			object obj74 = obj71 + obj71;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1416 @ r8_v173+8+v1477 @ rcx_v310*8]");
			object obj75 = (nint)0 + (nint)1;
			object obj76 = obj75 + 19;
			object obj77 = obj76 << 4;
			object obj78 = obj77 + num9;
			goto IL_0301;
			IL_159a:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3659 @ rax_v135+8]");
			Action<InputAction.CallbackContext> value10 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper16;
			wrapper16.m_UI_TrackedDevicePosition.canceled -= value10;
			wrapper2 = m_Wrapper;
			nint num10 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_165a;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj79 = 0;
			object obj80 = 0;
			while (true)
			{
				object obj81 = obj80 + obj80;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3696 @ r8_v101+v3699 @ rax_v180*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj80++;
				object obj82 = obj80;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj82 < 0)
				{
					continue;
				}
				goto IL_165a;
			}
			object obj83 = obj80 + obj80;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3696 @ r8_v101+8+v3757 @ rcx_v166*8]");
			object obj84 = (nint)0 + (nint)9;
			object obj85 = obj84 + 19;
			object obj86 = obj85 << 4;
			object obj87 = obj86 + num10;
			goto IL_1669;
			IL_096a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0979;
			IL_0979:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2234 @ rax_v60+8]");
			Action<InputAction.CallbackContext> value11 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper8.m_UI_Point.canceled -= value11;
			InputSystemActions wrapper17 = m_Wrapper;
			nint num11 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0a39;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj88 = 0;
			object obj89 = 0;
			while (true)
			{
				object obj90 = obj89 + obj89;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2271 @ r8_v146+v2274 @ rax_v345*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj89++;
				object obj91 = obj89;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj91 < 0)
				{
					continue;
				}
				goto IL_0a39;
			}
			object obj92 = obj89 + obj89;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2271 @ r8_v146+8+v2332 @ rcx_v256*8]");
			object obj93 = (nint)0 + (nint)4;
			object obj94 = obj93 + 19;
			object obj95 = obj94 << 4;
			object obj96 = obj95 + num11;
			goto IL_0a48;
			IL_13ed:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_13fc;
			IL_02f2:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0301;
			IL_0301:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1474 @ rax_v20+8]");
			Action<InputAction.CallbackContext> value12 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper15.m_UI_Submit.started -= value12;
			InputSystemActions wrapper18 = m_Wrapper;
			nint num12 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_03c1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj97 = 0;
			object obj98 = 0;
			while (true)
			{
				object obj99 = obj98 + obj98;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1511 @ r8_v170+v1514 @ rax_v433*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj98++;
				object obj100 = obj98;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj100 < 0)
				{
					continue;
				}
				goto IL_03c1;
			}
			object obj101 = obj98 + obj98;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1511 @ r8_v170+8+v1572 @ rcx_v304*8]");
			object obj102 = (nint)0 + (nint)1;
			object obj103 = obj102 + 19;
			object obj104 = obj103 << 4;
			object obj105 = obj104 + num12;
			goto IL_03d0;
			IL_10b1:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_10c0;
			IL_0fe2:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0ff1;
			IL_0ff1:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2994 @ rax_v100+8]");
			Action<InputAction.CallbackContext> value13 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper19;
			wrapper19.m_UI_MiddleClick.performed -= value13;
			InputSystemActions wrapper20 = m_Wrapper;
			nint num13 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_10b1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj106 = 0;
			object obj107 = 0;
			while (true)
			{
				object obj108 = obj107 + obj107;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3031 @ r8_v122+v3034 @ rax_v257*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj107++;
				object obj109 = obj107;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj109 < 0)
				{
					continue;
				}
				goto IL_10b1;
			}
			object obj110 = obj107 + obj107;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3031 @ r8_v122+8+v3092 @ rcx_v208*8]");
			object obj111 = (nint)0 + (nint)6;
			object obj112 = obj111 + 19;
			object obj113 = obj112 << 4;
			object obj114 = obj113 + num13;
			goto IL_10c0;
			IL_14bc:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_14cb;
			IL_03c1:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_03d0;
			IL_03d0:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1569 @ rax_v25+8]");
			Action<InputAction.CallbackContext> value14 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper18.m_UI_Submit.performed -= value14;
			InputSystemActions wrapper21 = m_Wrapper;
			nint num14 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0490;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj115 = 0;
			object obj116 = 0;
			while (true)
			{
				object obj117 = obj116 + obj116;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1606 @ r8_v167+v1609 @ rax_v422*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj116++;
				object obj118 = obj116;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj118 < 0)
				{
					continue;
				}
				goto IL_0490;
			}
			object obj119 = obj116 + obj116;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1606 @ r8_v167+8+v1667 @ rcx_v298*8]");
			object obj120 = (nint)0 + (nint)1;
			object obj121 = obj120 + 19;
			object obj122 = obj121 << 4;
			object obj123 = obj122 + num14;
			goto IL_049f;
			IL_1738:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3849 @ rax_v145+8]");
			Action<InputAction.CallbackContext> value15 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper3.m_UI_TrackedDeviceOrientation.performed -= value15;
			wrapper10 = m_Wrapper;
			nint num15 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3872 @ r9_v60 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_17f8;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3872 @ r9_v60 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj124 = 0;
			object obj125 = 0;
			while (true)
			{
				object obj126 = obj125 + obj125;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3886 @ r8_v95+v3891 @ rax_v158*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj125++;
				object obj127 = obj125;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3872 @ r9_v60 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj127 < 0)
				{
					continue;
				}
				goto IL_17f8;
			}
			object obj128 = obj125 + obj125;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3886 @ r8_v95+8+v3945 @ rcx_v155*8]");
			object obj129 = (nint)0 + (nint)9;
			object obj130 = obj129 + 19;
			object obj131 = obj130 << 4;
			object obj132 = obj131 + num15;
			goto IL_1807;
			IL_0a39:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0a48;
			IL_0a48:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2329 @ rax_v65+8]");
			Action<InputAction.CallbackContext> value16 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper17.m_UI_Click.started -= value16;
			InputSystemActions wrapper22 = m_Wrapper;
			nint num16 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0b08;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj133 = 0;
			object obj134 = 0;
			while (true)
			{
				object obj135 = obj134 + obj134;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2366 @ r8_v143+v2369 @ rax_v334*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj134++;
				object obj136 = obj134;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj136 < 0)
				{
					continue;
				}
				goto IL_0b08;
			}
			object obj137 = obj134 + obj134;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2366 @ r8_v143+8+v2427 @ rcx_v250*8]");
			object obj138 = (nint)0 + (nint)4;
			object obj139 = obj138 + 19;
			object obj140 = obj139 << 4;
			object obj141 = obj140 + num16;
			goto IL_0b17;
			IL_14cb:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3564 @ rax_v130+8]");
			Action<InputAction.CallbackContext> value17 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper23;
			wrapper23.m_UI_TrackedDevicePosition.performed -= value17;
			wrapper16 = m_Wrapper;
			nint num17 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_158b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj142 = 0;
			object obj143 = 0;
			while (true)
			{
				object obj144 = obj143 + obj143;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3601 @ r8_v104+v3604 @ rax_v191*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj143++;
				object obj145 = obj143;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj145 < 0)
				{
					continue;
				}
				goto IL_158b;
			}
			object obj146 = obj143 + obj143;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3601 @ r8_v104+8+v3662 @ rcx_v172*8]");
			object obj147 = (nint)0 + (nint)8;
			object obj148 = obj147 + 19;
			object obj149 = obj148 << 4;
			object obj150 = obj149 + num17;
			goto IL_159a;
			IL_0490:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_049f;
			IL_049f:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1664 @ rax_v30+8]");
			Action<InputAction.CallbackContext> value18 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper21.m_UI_Submit.canceled -= value18;
			InputSystemActions wrapper24 = m_Wrapper;
			nint num18 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_055f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj151 = 0;
			object obj152 = 0;
			while (true)
			{
				object obj153 = obj152 + obj152;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1701 @ r8_v164+v1704 @ rax_v411*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj152++;
				object obj154 = obj152;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj154 < 0)
				{
					continue;
				}
				goto IL_055f;
			}
			object obj155 = obj152 + obj152;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1701 @ r8_v164+8+v1762 @ rcx_v292*8]");
			object obj156 = (nint)0 + (nint)2;
			object obj157 = obj156 + 19;
			object obj158 = obj157 << 4;
			object obj159 = obj158 + num18;
			goto IL_056e;
			IL_165a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1669;
			IL_0d75:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0d84;
			IL_0d84:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2709 @ rax_v85+8]");
			Action<InputAction.CallbackContext> value19 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper12.m_UI_RightClick.performed -= value19;
			wrapper4 = m_Wrapper;
			nint num19 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0e44;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj160 = 0;
			object obj161 = 0;
			while (true)
			{
				object obj162 = obj161 + obj161;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2746 @ r8_v131+v2749 @ rax_v290*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj161++;
				object obj163 = obj161;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj163 < 0)
				{
					continue;
				}
				goto IL_0e44;
			}
			object obj164 = obj161 + obj161;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2746 @ r8_v131+8+v2807 @ rcx_v226*8]");
			object obj165 = (nint)0 + (nint)5;
			object obj166 = obj165 + 19;
			object obj167 = obj166 << 4;
			object obj168 = obj167 + num19;
			goto IL_0e53;
			IL_17f8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1807;
			IL_055f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_056e;
			IL_056e:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1759 @ rax_v35+8]");
			Action<InputAction.CallbackContext> value20 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper24.m_UI_Cancel.started -= value20;
			InputSystemActions wrapper25 = m_Wrapper;
			nint num20 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_062e;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj169 = 0;
			object obj170 = 0;
			while (true)
			{
				object obj171 = obj170 + obj170;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1796 @ r8_v161+v1799 @ rax_v400*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj170++;
				object obj172 = obj170;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj172 < 0)
				{
					continue;
				}
				goto IL_062e;
			}
			object obj173 = obj170 + obj170;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1796 @ r8_v161+8+v1857 @ rcx_v286*8]");
			object obj174 = (nint)0 + (nint)2;
			object obj175 = obj174 + 19;
			object obj176 = obj175 << 4;
			object obj177 = obj176 + num20;
			goto IL_063d;
			IL_131e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_132d;
			IL_0b08:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0b17;
			IL_0b17:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2424 @ rax_v70+8]");
			Action<InputAction.CallbackContext> value21 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper22.m_UI_Click.performed -= value21;
			InputSystemActions wrapper26 = m_Wrapper;
			nint num21 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0bd7;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj178 = 0;
			object obj179 = 0;
			while (true)
			{
				object obj180 = obj179 + obj179;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2461 @ r8_v140+v2464 @ rax_v323*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj179++;
				object obj181 = obj179;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj181 < 0)
				{
					continue;
				}
				goto IL_0bd7;
			}
			object obj182 = obj179 + obj179;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2461 @ r8_v140+8+v2522 @ rcx_v244*8]");
			object obj183 = (nint)0 + (nint)4;
			object obj184 = obj183 + 19;
			object obj185 = obj184 << 4;
			object obj186 = obj185 + num21;
			goto IL_0be6;
			IL_1180:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_118f;
			IL_062e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_063d;
			IL_063d:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1854 @ rax_v40+8]");
			Action<InputAction.CallbackContext> value22 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper25.m_UI_Cancel.performed -= value22;
			InputSystemActions wrapper27 = m_Wrapper;
			nint num22 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_06fd;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj187 = 0;
			object obj188 = 0;
			while (true)
			{
				object obj189 = obj188 + obj188;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1891 @ r8_v158+v1894 @ rax_v389*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj188++;
				object obj190 = obj188;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj190 < 0)
				{
					continue;
				}
				goto IL_06fd;
			}
			object obj191 = obj188 + obj188;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1891 @ r8_v158+8+v1952 @ rcx_v280*8]");
			object obj192 = (nint)0 + (nint)2;
			object obj193 = obj192 + 19;
			object obj194 = obj193 << 4;
			object obj195 = obj194 + num22;
			goto IL_070c;
			IL_10c0:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3089 @ rax_v105+8]");
			Action<InputAction.CallbackContext> value23 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper20.m_UI_MiddleClick.canceled -= value23;
			InputSystemActions wrapper28 = m_Wrapper;
			nint num23 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1180;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj196 = 0;
			object obj197 = 0;
			while (true)
			{
				object obj198 = obj197 + obj197;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3126 @ r8_v119+v3129 @ rax_v246*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj197++;
				object obj199 = obj197;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj199 < 0)
				{
					continue;
				}
				goto IL_1180;
			}
			object obj200 = obj197 + obj197;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3126 @ r8_v119+8+v3187 @ rcx_v202*8]");
			object obj201 = (nint)0 + (nint)7;
			object obj202 = obj201 + 19;
			object obj203 = obj202 << 4;
			object obj204 = obj203 + num23;
			goto IL_118f;
			IL_0f13:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0f22;
			IL_0f22:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2899 @ rax_v95+8]");
			Action<InputAction.CallbackContext> value24 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper5.m_UI_MiddleClick.started -= value24;
			wrapper19 = m_Wrapper;
			nint num24 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0fe2;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj205 = 0;
			object obj206 = 0;
			while (true)
			{
				object obj207 = obj206 + obj206;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2936 @ r8_v125+v2939 @ rax_v268*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj206++;
				object obj208 = obj206;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj208 < 0)
				{
					continue;
				}
				goto IL_0fe2;
			}
			object obj209 = obj206 + obj206;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2936 @ r8_v125+8+v2997 @ rcx_v214*8]");
			object obj210 = (nint)0 + (nint)6;
			object obj211 = obj210 + 19;
			object obj212 = obj211 << 4;
			object obj213 = obj212 + num24;
			goto IL_0ff1;
			IL_118f:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3184 @ rax_v110+8]");
			Action<InputAction.CallbackContext> value25 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper28.m_UI_ScrollWheel.started -= value25;
			wrapper13 = m_Wrapper;
			nint num25 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_124f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj214 = 0;
			object obj215 = 0;
			while (true)
			{
				object obj216 = obj215 + obj215;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3221 @ r8_v116+v3224 @ rax_v235*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj215++;
				object obj217 = obj215;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v243 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj217 < 0)
				{
					continue;
				}
				goto IL_124f;
			}
			object obj218 = obj215 + obj215;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3221 @ r8_v116+8+v3282 @ rcx_v196*8]");
			object obj219 = (nint)0 + (nint)7;
			object obj220 = obj219 + 19;
			object obj221 = obj220 << 4;
			object obj222 = obj221 + num25;
			goto IL_125e;
			IL_06fd:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_070c;
			IL_070c:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1949 @ rax_v45+8]");
			Action<InputAction.CallbackContext> value26 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper27.m_UI_Cancel.canceled -= value26;
			InputSystemActions wrapper29 = m_Wrapper;
			nint num26 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_07cc;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj223 = 0;
			object obj224 = 0;
			while (true)
			{
				object obj225 = obj224 + obj224;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1986 @ r8_v155+v1989 @ rax_v378*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj224++;
				object obj226 = obj224;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj226 < 0)
				{
					continue;
				}
				goto IL_07cc;
			}
			object obj227 = obj224 + obj224;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1986 @ r8_v155+8+v2047 @ rcx_v274*8]");
			object obj228 = (nint)0 + (nint)3;
			object obj229 = obj228 + 19;
			object obj230 = obj229 << 4;
			object obj231 = obj230 + num26;
			goto IL_07db;
			IL_132d:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3374 @ rax_v120+8]");
			Action<InputAction.CallbackContext> value27 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper14.m_UI_ScrollWheel.canceled -= value27;
			InputSystemActions wrapper30 = m_Wrapper;
			nint num27 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_13ed;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj232 = 0;
			object obj233 = 0;
			while (true)
			{
				object obj234 = obj233 + obj233;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3411 @ r8_v110+v3414 @ rax_v213*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj233++;
				object obj235 = obj233;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj235 < 0)
				{
					continue;
				}
				goto IL_13ed;
			}
			object obj236 = obj233 + obj233;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3411 @ r8_v110+8+v3472 @ rcx_v184*8]");
			object obj237 = (nint)0 + (nint)8;
			object obj238 = obj237 + 19;
			object obj239 = obj238 << 4;
			object obj240 = obj239 + num27;
			goto IL_13fc;
			IL_0bd7:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0be6;
			IL_0be6:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2519 @ rax_v75+8]");
			Action<InputAction.CallbackContext> value28 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper26.m_UI_Click.canceled -= value28;
			wrapper11 = m_Wrapper;
			nint num28 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0ca6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj241 = 0;
			object obj242 = 0;
			while (true)
			{
				object obj243 = obj242 + obj242;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2556 @ r8_v137+v2559 @ rax_v312*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj242++;
				object obj244 = obj242;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj244 < 0)
				{
					continue;
				}
				goto IL_0ca6;
			}
			object obj245 = obj242 + obj242;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2556 @ r8_v137+8+v2617 @ rcx_v238*8]");
			object obj246 = (nint)0 + (nint)5;
			object obj247 = obj246 + 19;
			object obj248 = obj247 << 4;
			object obj249 = obj248 + num28;
			goto IL_0cb5;
			IL_13fc:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3469 @ rax_v125+8]");
			Action<InputAction.CallbackContext> value29 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper30.m_UI_TrackedDevicePosition.started -= value29;
			wrapper23 = m_Wrapper;
			nint num29 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v246 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_14bc;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v246 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj250 = 0;
			object obj251 = 0;
			while (true)
			{
				object obj252 = obj251 + obj251;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3506 @ r8_v107+v3509 @ rax_v202*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj251++;
				object obj253 = obj251;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v246 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj253 < 0)
				{
					continue;
				}
				goto IL_14bc;
			}
			object obj254 = obj251 + obj251;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3506 @ r8_v107+8+v3567 @ rcx_v178*8]");
			object obj255 = (nint)0 + (nint)8;
			object obj256 = obj255 + 19;
			object obj257 = obj256 << 4;
			object obj258 = obj257 + num29;
			goto IL_14cb;
			IL_07cc:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_07db;
			IL_07db:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2044 @ rax_v50+8]");
			Action<InputAction.CallbackContext> value30 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper29.m_UI_Point.started -= value30;
			wrapper7 = m_Wrapper;
			nint num30 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_089b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+90]");
			object obj259 = 0;
			object obj260 = 0;
			while (true)
			{
				object obj261 = obj260 + obj260;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2081 @ r8_v152+v2084 @ rax_v367*8]");
				if (0 == (nint)typeof(IUIActions))
				{
					break;
				}
				obj260++;
				object obj262 = obj260;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IUIActions>)+126]");
				if ((nint)obj262 < 0)
				{
					continue;
				}
				goto IL_089b;
			}
			object obj263 = obj260 + obj260;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2081 @ r8_v152+8+v2142 @ rcx_v268*8]");
			object obj264 = (nint)0 + (nint)3;
			object obj265 = obj264 + 19;
			object obj266 = obj265 << 4;
			object obj267 = obj266 + num30;
			goto IL_08aa;
		}

		public void RemoveCallbacks(IUIActions instance)
		{
			InputSystemActions wrapper = m_Wrapper;
			if (((List<System.__Canon>)(object)wrapper.m_UIActionsCallbackInterfaces).Remove((System.__Canon)instance))
			{
				UnregisterCallbacks(instance);
			}
		}

		public unsafe void SetCallbacks(IUIActions instance)
		{
			//IL_0020: Expected VT, but got Ref
			//IL_0047: Expected VT, but got Ref
			//IL_0068: Expected Obj, but got I4
			//IL_0178: Expected VT, but got Obj
			//IL_0080: Expected Obj, but got I4
			//IL_00a4: Expected VT, but got I
			//IL_012c: Expected Obj, but got I
			InputSystemActions wrapper = m_Wrapper;
			bool flag = m_Wrapper == null;
			UIActions uIActions = (UIActions)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			if (!flag)
			{
				bool flag2 = wrapper.m_UIActionsCallbackInterfaces == null;
				uIActions = (UIActions)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BEF130");
					object obj = 0;
					List<System.__Canon>.Enumerator enumerator = default;
					IUIActions instance2 = default;
					while (enumerator.MoveNext())
					{
						UnregisterCallbacks(instance2);
						obj = 0;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					uIActions = (UIActions)m_Wrapper;
					if (m_Wrapper != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+UIActions)+88]");
						uIActions = (UIActions)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+UIActions)+88]");
						if ((nint)0 != 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+UIActions)+1C]");
							_ = (nint)0 + (nint)1;
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+UIActions)+18]");
							if ((nint)0 > (nint)0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+UIActions)+10]");
								nint num = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+UIActions)+18]");
								Array.Clear((Array)num, 0, 0);
							}
							AddCallbacks(instance);
							return;
						}
					}
				}
			}
			throw new NullReferenceException();
		}
	}

	public struct GameplayActions(InputSystemActions wrapper)
	{
		private InputSystemActions m_Wrapper = wrapper;

		public InputAction Position
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Gameplay_Position;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Press
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Gameplay_Press;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Delta
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Gameplay_Delta;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Pause
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Gameplay_Pause;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction UpgradeBoard
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Gameplay_UpgradeBoard;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction Back
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Gameplay_Back;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction PreviousTab
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Gameplay_PreviousTab;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction NextTab
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Gameplay_NextTab;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public InputAction DebugMenu
		{
			get
			{
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null)
				{
					return wrapper.m_Gameplay_DebugMenu;
				}
				return (InputAction)(object)new NullReferenceException();
			}
		}

		public bool enabled
		{
			get
			{
				//IL_0070: Expected I4, but got Obj
				InputSystemActions wrapper = m_Wrapper;
				if (m_Wrapper != null && wrapper.m_Gameplay != null)
				{
					return wrapper.m_Gameplay.enabled;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
		}

		public InputActionMap Get()
		{
			InputSystemActions wrapper = m_Wrapper;
			if (m_Wrapper != null)
			{
				return wrapper.m_Gameplay;
			}
			return (InputActionMap)(object)new NullReferenceException();
		}

		public void Enable()
		{
			InputSystemActions wrapper = m_Wrapper;
			wrapper.m_Gameplay.Enable();
		}

		public void Disable()
		{
			InputSystemActions wrapper = m_Wrapper;
			wrapper.m_Gameplay.Disable();
		}

		public static implicit operator InputActionMap(GameplayActions set)
		{
			//IL_0009: Invalid comparison between VT and I4
			//IL_002a: Expected Obj, but got I
			if (set != (GameplayActions)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [set @ rcx (GameScripts.Services.InputService.InputSystemActions+GameplayActions)+E0]");
				return (InputActionMap)0;
			}
			return (InputActionMap)(object)new NullReferenceException();
		}

		public void AddCallbacks(IGameplayActions instance)
		{
			//IL_0114: Expected I, but got Obj
			//IL_014c: Expected Obj, but got I
			//IL_0155: Expected Obj, but got I4
			//IL_01e3: Expected I, but got Obj
			//IL_16fa: Expected Obj, but got I
			//IL_1710: Unknown result type (might be due to invalid IL or missing references)
			//IL_1715: Expected Obj, but got Unknown
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Expected Obj, but got Unknown
			//IL_021b: Expected Obj, but got I
			//IL_0224: Expected Obj, but got I4
			//IL_02b2: Expected I, but got Obj
			//IL_173d: Expected Obj, but got I
			//IL_1753: Unknown result type (might be due to invalid IL or missing references)
			//IL_1758: Expected Obj, but got Unknown
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Expected Obj, but got Unknown
			//IL_02ea: Expected Obj, but got I
			//IL_02f3: Expected Obj, but got I4
			//IL_0381: Expected I, but got Obj
			//IL_1780: Expected Obj, but got I
			//IL_1796: Unknown result type (might be due to invalid IL or missing references)
			//IL_179b: Expected Obj, but got Unknown
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Expected Obj, but got Unknown
			//IL_03b9: Expected Obj, but got I
			//IL_03c2: Expected Obj, but got I4
			//IL_0450: Expected I, but got Obj
			//IL_17c3: Expected Obj, but got I
			//IL_17cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_17d1: Expected Obj, but got Unknown
			//IL_17e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_17ec: Expected Obj, but got Unknown
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Expected Obj, but got Unknown
			//IL_0488: Expected Obj, but got I
			//IL_0491: Expected Obj, but got I4
			//IL_051f: Expected I, but got Obj
			//IL_1814: Expected Obj, but got I
			//IL_181d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1822: Expected Obj, but got Unknown
			//IL_1838: Unknown result type (might be due to invalid IL or missing references)
			//IL_183d: Expected Obj, but got Unknown
			//IL_049f: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Expected Obj, but got Unknown
			//IL_0557: Expected Obj, but got I
			//IL_0560: Expected Obj, but got I4
			//IL_05ee: Expected I, but got Obj
			//IL_1865: Expected Obj, but got I
			//IL_186e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1873: Expected Obj, but got Unknown
			//IL_1889: Unknown result type (might be due to invalid IL or missing references)
			//IL_188e: Expected Obj, but got Unknown
			//IL_056e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0573: Expected Obj, but got Unknown
			//IL_0626: Expected Obj, but got I
			//IL_062f: Expected Obj, but got I4
			//IL_06bd: Expected I, but got Obj
			//IL_18b6: Expected Obj, but got I
			//IL_18bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_18c4: Expected Obj, but got Unknown
			//IL_18da: Unknown result type (might be due to invalid IL or missing references)
			//IL_18df: Expected Obj, but got Unknown
			//IL_063d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0642: Expected Obj, but got Unknown
			//IL_06f5: Expected Obj, but got I
			//IL_06fe: Expected Obj, but got I4
			//IL_078c: Expected I, but got Obj
			//IL_1907: Expected Obj, but got I
			//IL_1910: Unknown result type (might be due to invalid IL or missing references)
			//IL_1915: Expected Obj, but got Unknown
			//IL_192b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1930: Expected Obj, but got Unknown
			//IL_070c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0711: Expected Obj, but got Unknown
			//IL_07c4: Expected Obj, but got I
			//IL_07cd: Expected Obj, but got I4
			//IL_085b: Expected I, but got Obj
			//IL_1958: Expected Obj, but got I
			//IL_1961: Unknown result type (might be due to invalid IL or missing references)
			//IL_1966: Expected Obj, but got Unknown
			//IL_197c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1981: Expected Obj, but got Unknown
			//IL_07db: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e0: Expected Obj, but got Unknown
			//IL_0893: Expected Obj, but got I
			//IL_089c: Expected Obj, but got I4
			//IL_092a: Expected I, but got Obj
			//IL_19a9: Expected Obj, but got I
			//IL_19b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_19b7: Expected Obj, but got Unknown
			//IL_19cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_19d2: Expected Obj, but got Unknown
			//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_08af: Expected Obj, but got Unknown
			//IL_0962: Expected Obj, but got I
			//IL_096b: Expected Obj, but got I4
			//IL_09f9: Expected I, but got Obj
			//IL_19fa: Expected Obj, but got I
			//IL_1a03: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a08: Expected Obj, but got Unknown
			//IL_1a1e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a23: Expected Obj, but got Unknown
			//IL_0979: Unknown result type (might be due to invalid IL or missing references)
			//IL_097e: Expected Obj, but got Unknown
			//IL_0a31: Expected Obj, but got I
			//IL_0a3a: Expected Obj, but got I4
			//IL_0ac8: Expected I, but got Obj
			//IL_1a4b: Expected Obj, but got I
			//IL_1a54: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a59: Expected Obj, but got Unknown
			//IL_1a6f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a74: Expected Obj, but got Unknown
			//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a4d: Expected Obj, but got Unknown
			//IL_0b00: Expected Obj, but got I
			//IL_0b09: Expected Obj, but got I4
			//IL_0b97: Expected I, but got Obj
			//IL_1a9c: Expected Obj, but got I
			//IL_1aa5: Unknown result type (might be due to invalid IL or missing references)
			//IL_1aaa: Expected Obj, but got Unknown
			//IL_1ac0: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ac5: Expected Obj, but got Unknown
			//IL_0b17: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b1c: Expected Obj, but got Unknown
			//IL_0bcf: Expected Obj, but got I
			//IL_0bd8: Expected Obj, but got I4
			//IL_0c66: Expected I, but got Obj
			//IL_1aed: Expected Obj, but got I
			//IL_1af6: Unknown result type (might be due to invalid IL or missing references)
			//IL_1afb: Expected Obj, but got Unknown
			//IL_1b11: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b16: Expected Obj, but got Unknown
			//IL_0be6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0beb: Expected Obj, but got Unknown
			//IL_0c9e: Expected Obj, but got I
			//IL_0ca7: Expected Obj, but got I4
			//IL_0d35: Expected I, but got Obj
			//IL_1b3e: Expected Obj, but got I
			//IL_1b47: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b4c: Expected Obj, but got Unknown
			//IL_1b62: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b67: Expected Obj, but got Unknown
			//IL_0cb5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0cba: Expected Obj, but got Unknown
			//IL_0d6d: Expected Obj, but got I
			//IL_0d76: Expected Obj, but got I4
			//IL_0e04: Expected I, but got Obj
			//IL_1b8f: Expected Obj, but got I
			//IL_1b98: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b9d: Expected Obj, but got Unknown
			//IL_1bb3: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bb8: Expected Obj, but got Unknown
			//IL_0d84: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d89: Expected Obj, but got Unknown
			//IL_0e3c: Expected Obj, but got I
			//IL_0e45: Expected Obj, but got I4
			//IL_0ed3: Expected I, but got Obj
			//IL_1be0: Expected Obj, but got I
			//IL_1be9: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bee: Expected Obj, but got Unknown
			//IL_1c04: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c09: Expected Obj, but got Unknown
			//IL_0e53: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e58: Expected Obj, but got Unknown
			//IL_0f0b: Expected Obj, but got I
			//IL_0f14: Expected Obj, but got I4
			//IL_0fa2: Expected I, but got Obj
			//IL_1c31: Expected Obj, but got I
			//IL_1c3a: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c3f: Expected Obj, but got Unknown
			//IL_1c55: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c5a: Expected Obj, but got Unknown
			//IL_0f22: Unknown result type (might be due to invalid IL or missing references)
			//IL_0f27: Expected Obj, but got Unknown
			//IL_0fda: Expected Obj, but got I
			//IL_0fe3: Expected Obj, but got I4
			//IL_1071: Expected I, but got Obj
			//IL_1c82: Expected Obj, but got I
			//IL_1c8b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c90: Expected Obj, but got Unknown
			//IL_1ca6: Unknown result type (might be due to invalid IL or missing references)
			//IL_1cab: Expected Obj, but got Unknown
			//IL_0ff1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ff6: Expected Obj, but got Unknown
			//IL_10a9: Expected Obj, but got I
			//IL_10b2: Expected Obj, but got I4
			//IL_1140: Expected I, but got Obj
			//IL_1cd3: Expected Obj, but got I
			//IL_1cdc: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ce1: Expected Obj, but got Unknown
			//IL_1cf7: Unknown result type (might be due to invalid IL or missing references)
			//IL_1cfc: Expected Obj, but got Unknown
			//IL_10c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_10c5: Expected Obj, but got Unknown
			//IL_1178: Expected Obj, but got I
			//IL_1181: Expected Obj, but got I4
			//IL_120f: Expected I, but got Obj
			//IL_1d24: Expected Obj, but got I
			//IL_1d2d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d32: Expected Obj, but got Unknown
			//IL_1d48: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d4d: Expected Obj, but got Unknown
			//IL_118f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1194: Expected Obj, but got Unknown
			//IL_1247: Expected Obj, but got I
			//IL_1250: Expected Obj, but got I4
			//IL_12de: Expected I, but got Obj
			//IL_1d75: Expected Obj, but got I
			//IL_1d7e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d83: Expected Obj, but got Unknown
			//IL_1d99: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d9e: Expected Obj, but got Unknown
			//IL_125e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1263: Expected Obj, but got Unknown
			//IL_1316: Expected Obj, but got I
			//IL_131f: Expected Obj, but got I4
			//IL_13ad: Expected I, but got Obj
			//IL_1dc6: Expected Obj, but got I
			//IL_1dcf: Unknown result type (might be due to invalid IL or missing references)
			//IL_1dd4: Expected Obj, but got Unknown
			//IL_1dea: Unknown result type (might be due to invalid IL or missing references)
			//IL_1def: Expected Obj, but got Unknown
			//IL_132d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1332: Expected Obj, but got Unknown
			//IL_13e5: Expected Obj, but got I
			//IL_13ee: Expected Obj, but got I4
			//IL_147c: Expected I, but got Obj
			//IL_1e17: Expected Obj, but got I
			//IL_1e20: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e25: Expected Obj, but got Unknown
			//IL_1e3b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e40: Expected Obj, but got Unknown
			//IL_13fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_1401: Expected Obj, but got Unknown
			//IL_14b4: Expected Obj, but got I
			//IL_14bd: Expected Obj, but got I4
			//IL_154b: Expected I, but got Obj
			//IL_1e68: Expected Obj, but got I
			//IL_1e71: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e76: Expected Obj, but got Unknown
			//IL_1e8c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e91: Expected Obj, but got Unknown
			//IL_14cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_14d0: Expected Obj, but got Unknown
			//IL_1583: Expected Obj, but got I
			//IL_158c: Expected Obj, but got I4
			//IL_161a: Expected I, but got Obj
			//IL_1eb9: Expected Obj, but got I
			//IL_1ec2: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ec7: Expected Obj, but got Unknown
			//IL_1edd: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ee2: Expected Obj, but got Unknown
			//IL_159a: Unknown result type (might be due to invalid IL or missing references)
			//IL_159f: Expected Obj, but got Unknown
			//IL_1652: Expected Obj, but got I
			//IL_165b: Expected Obj, but got I4
			//IL_1f0a: Expected Obj, but got I
			//IL_1f13: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f18: Expected Obj, but got Unknown
			//IL_1f2e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f33: Expected Obj, but got Unknown
			//IL_1669: Unknown result type (might be due to invalid IL or missing references)
			//IL_166e: Expected Obj, but got Unknown
			if (instance == null)
			{
				return;
			}
			InputSystemActions wrapper = m_Wrapper;
			if (((List<System.__Canon>)(object)wrapper.m_GameplayActionsCallbackInterfaces).Contains((System.__Canon)instance))
			{
				return;
			}
			InputSystemActions wrapper2 = m_Wrapper;
			List<System.__Canon> gameplayActionsCallbackInterfaces = (List<System.__Canon>)(object)wrapper2.m_GameplayActionsCallbackInterfaces;
			int version = gameplayActionsCallbackInterfaces._version + 1;
			gameplayActionsCallbackInterfaces._version = version;
			System.__Canon[] items = gameplayActionsCallbackInterfaces._items;
			if (gameplayActionsCallbackInterfaces._size >= items.Length)
			{
				gameplayActionsCallbackInterfaces.AddWithResize((System.__Canon)instance);
			}
			else
			{
				int size = gameplayActionsCallbackInterfaces._size + 1;
				gameplayActionsCallbackInterfaces._size = size;
				int num = default;
				items[num] = (System.__Canon)instance;
			}
			InputSystemActions wrapper3 = m_Wrapper;
			nint num2 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_018c;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1235 @ r8_v169+v1238 @ rax_v432*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_018c;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1235 @ r8_v169+8+v1296 @ rcx_v302*8]");
			object obj6 = (nint)0 + (nint)19;
			object obj7 = obj6 << 4;
			object obj8 = obj7 + num2;
			goto IL_019b;
			IL_0dad:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0dbc;
			IL_0dbc:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2712 @ rax_v87+8]");
			Action<InputAction.CallbackContext> value = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper4;
			wrapper4.m_Gameplay_Back.started += value;
			InputSystemActions wrapper5 = m_Wrapper;
			nint num3 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0e7c;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj9 = 0;
			object obj10 = 0;
			while (true)
			{
				object obj11 = obj10 + obj10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2749 @ r8_v121+v2752 @ rax_v260*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj10++;
				object obj12 = obj10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj12 < 0)
				{
					continue;
				}
				goto IL_0e7c;
			}
			object obj13 = obj10 + obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2749 @ r8_v121+8+v2810 @ rcx_v206*8]");
			object obj14 = (nint)0 + (nint)5;
			object obj15 = obj14 + 19;
			object obj16 = obj15 << 4;
			object obj17 = obj16 + num3;
			goto IL_0e8b;
			IL_0813:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2047 @ rax_v52+8]");
			Action<InputAction.CallbackContext> value2 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper6;
			wrapper6.m_Gameplay_Delta.canceled += value2;
			InputSystemActions wrapper7 = m_Wrapper;
			nint num4 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_08d3;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj18 = 0;
			object obj19 = 0;
			while (true)
			{
				object obj20 = obj19 + obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2084 @ r8_v142+v2087 @ rax_v337*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj19++;
				object obj21 = obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj21 < 0)
				{
					continue;
				}
				goto IL_08d3;
			}
			object obj22 = obj19 + obj19;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2084 @ r8_v142+8+v2145 @ rcx_v248*8]");
			object obj23 = (nint)0 + (nint)3;
			object obj24 = obj23 + 19;
			object obj25 = obj24 << 4;
			object obj26 = obj25 + num4;
			goto IL_08e2;
			IL_0804:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0813;
			IL_1434:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3472 @ rax_v127+8]");
			Action<InputAction.CallbackContext> value3 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper8;
			wrapper8.m_Gameplay_NextTab.canceled += value3;
			InputSystemActions wrapper9 = m_Wrapper;
			nint num5 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_14f4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj27 = 0;
			object obj28 = 0;
			while (true)
			{
				object obj29 = obj28 + obj28;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3509 @ r8_v97+v3512 @ rax_v172*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj28++;
				object obj30 = obj28;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v241 @ r10_v29 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj30 < 0)
				{
					continue;
				}
				goto IL_14f4;
			}
			object obj31 = obj28 + obj28;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3509 @ r8_v97+8+v3570 @ rcx_v158*8]");
			object obj32 = (nint)0 + (nint)8;
			object obj33 = obj32 + 19;
			object obj34 = obj33 << 4;
			object obj35 = obj34 + num5;
			goto IL_1503;
			IL_14f4:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1503;
			IL_0c0f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0c1e;
			IL_0c1e:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2522 @ rax_v77+8]");
			Action<InputAction.CallbackContext> value4 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper10;
			wrapper10.m_Gameplay_UpgradeBoard.performed += value4;
			InputSystemActions wrapper11 = m_Wrapper;
			nint num6 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0cde;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj36 = 0;
			object obj37 = 0;
			while (true)
			{
				object obj38 = obj37 + obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2559 @ r8_v127+v2562 @ rax_v282*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj37++;
				object obj39 = obj37;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj39 < 0)
				{
					continue;
				}
				goto IL_0cde;
			}
			object obj40 = obj37 + obj37;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2559 @ r8_v127+8+v2620 @ rcx_v218*8]");
			object obj41 = (nint)0 + (nint)4;
			object obj42 = obj41 + 19;
			object obj43 = obj42 << 4;
			object obj44 = obj43 + num6;
			goto IL_0ced;
			IL_101a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1029;
			IL_018c:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_019b;
			IL_019b:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1293 @ rax_v12+8]");
			Action<InputAction.CallbackContext> value5 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper3.m_Gameplay_Position.started += value5;
			InputSystemActions wrapper12 = m_Wrapper;
			nint num7 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_025b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj45 = 0;
			object obj46 = 0;
			while (true)
			{
				object obj47 = obj46 + obj46;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1328 @ r8_v166+v1331 @ rax_v423*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj46++;
				object obj48 = obj46;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj48 < 0)
				{
					continue;
				}
				goto IL_025b;
			}
			object obj49 = obj46 + obj46;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1328 @ r8_v166+8+v1389 @ rcx_v296*8]");
			object obj50 = (nint)0 + (nint)19;
			object obj51 = obj50 << 4;
			object obj52 = obj51 + num7;
			goto IL_026a;
			IL_15c3:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_15d2;
			IL_08d3:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_08e2;
			IL_08e2:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2142 @ rax_v57+8]");
			Action<InputAction.CallbackContext> value6 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper7.m_Gameplay_Pause.started += value6;
			InputSystemActions wrapper13 = m_Wrapper;
			nint num8 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_09a2;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj53 = 0;
			object obj54 = 0;
			while (true)
			{
				object obj55 = obj54 + obj54;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2179 @ r8_v139+v2182 @ rax_v326*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj54++;
				object obj56 = obj54;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj56 < 0)
				{
					continue;
				}
				goto IL_09a2;
			}
			object obj57 = obj54 + obj54;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2179 @ r8_v139+8+v2240 @ rcx_v242*8]");
			object obj58 = (nint)0 + (nint)3;
			object obj59 = obj58 + 19;
			object obj60 = obj59 << 4;
			object obj61 = obj60 + num8;
			goto IL_09b1;
			IL_1356:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1365;
			IL_025b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_026a;
			IL_026a:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1386 @ rax_v17+8]");
			Action<InputAction.CallbackContext> value7 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper12.m_Gameplay_Position.performed += value7;
			InputSystemActions wrapper14 = m_Wrapper;
			nint num9 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_032a;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj62 = 0;
			object obj63 = 0;
			while (true)
			{
				object obj64 = obj63 + obj63;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1421 @ r8_v163+v1424 @ rax_v414*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj63++;
				object obj65 = obj63;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj65 < 0)
				{
					continue;
				}
				goto IL_032a;
			}
			object obj66 = obj63 + obj63;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1421 @ r8_v163+8+v1482 @ rcx_v290*8]");
			object obj67 = (nint)0 + (nint)19;
			object obj68 = obj67 << 4;
			object obj69 = obj68 + num9;
			goto IL_0339;
			IL_1296:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3282 @ rax_v117+8]");
			Action<InputAction.CallbackContext> value8 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper15;
			wrapper15.m_Gameplay_NextTab.started += value8;
			InputSystemActions wrapper16 = m_Wrapper;
			nint num10 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1356;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj70 = 0;
			object obj71 = 0;
			while (true)
			{
				object obj72 = obj71 + obj71;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3319 @ r8_v103+v3322 @ rax_v194*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj71++;
				object obj73 = obj71;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj73 < 0)
				{
					continue;
				}
				goto IL_1356;
			}
			object obj74 = obj71 + obj71;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3319 @ r8_v103+8+v3380 @ rcx_v170*8]");
			object obj75 = (nint)0 + (nint)7;
			object obj76 = obj75 + 19;
			object obj77 = obj76 << 4;
			object obj78 = obj77 + num10;
			goto IL_1365;
			IL_0f4b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0f5a;
			IL_0f5a:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2902 @ rax_v97+8]");
			Action<InputAction.CallbackContext> value9 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper17;
			wrapper17.m_Gameplay_Back.canceled += value9;
			InputSystemActions wrapper18 = m_Wrapper;
			nint num11 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_101a;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj79 = 0;
			object obj80 = 0;
			while (true)
			{
				object obj81 = obj80 + obj80;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2939 @ r8_v115+v2942 @ rax_v238*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj80++;
				object obj82 = obj80;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj82 < 0)
				{
					continue;
				}
				goto IL_101a;
			}
			object obj83 = obj80 + obj80;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2939 @ r8_v115+8+v3000 @ rcx_v194*8]");
			object obj84 = (nint)0 + (nint)6;
			object obj85 = obj84 + 19;
			object obj86 = obj85 << 4;
			object obj87 = obj86 + num11;
			goto IL_1029;
			IL_1365:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3377 @ rax_v122+8]");
			Action<InputAction.CallbackContext> value10 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper16.m_Gameplay_NextTab.performed += value10;
			wrapper8 = m_Wrapper;
			nint num12 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1425;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj88 = 0;
			object obj89 = 0;
			while (true)
			{
				object obj90 = obj89 + obj89;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3414 @ r8_v100+v3417 @ rax_v183*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj89++;
				object obj91 = obj89;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v240 @ r10_v28 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj91 < 0)
				{
					continue;
				}
				goto IL_1425;
			}
			object obj92 = obj89 + obj89;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3414 @ r8_v100+8+v3475 @ rcx_v164*8]");
			object obj93 = (nint)0 + (nint)7;
			object obj94 = obj93 + 19;
			object obj95 = obj94 << 4;
			object obj96 = obj95 + num12;
			goto IL_1434;
			IL_032a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0339;
			IL_0339:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1479 @ rax_v22+8]");
			Action<InputAction.CallbackContext> value11 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper14.m_Gameplay_Position.canceled += value11;
			InputSystemActions wrapper19 = m_Wrapper;
			nint num13 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_03f9;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj97 = 0;
			object obj98 = 0;
			while (true)
			{
				object obj99 = obj98 + obj98;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1514 @ r8_v160+v1517 @ rax_v403*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj98++;
				object obj100 = obj98;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj100 < 0)
				{
					continue;
				}
				goto IL_03f9;
			}
			object obj101 = obj98 + obj98;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1514 @ r8_v160+8+v1575 @ rcx_v284*8]");
			object obj102 = (nint)0 + (nint)1;
			object obj103 = obj102 + 19;
			object obj104 = obj103 << 4;
			object obj105 = obj104 + num13;
			goto IL_0408;
			IL_10e9:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_10f8;
			IL_09a2:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_09b1;
			IL_09b1:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2237 @ rax_v62+8]");
			Action<InputAction.CallbackContext> value12 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper13.m_Gameplay_Pause.performed += value12;
			InputSystemActions wrapper20 = m_Wrapper;
			nint num14 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0a71;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj106 = 0;
			object obj107 = 0;
			while (true)
			{
				object obj108 = obj107 + obj107;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2274 @ r8_v136+v2277 @ rax_v315*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj107++;
				object obj109 = obj107;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj109 < 0)
				{
					continue;
				}
				goto IL_0a71;
			}
			object obj110 = obj107 + obj107;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2274 @ r8_v136+8+v2335 @ rcx_v236*8]");
			object obj111 = (nint)0 + (nint)3;
			object obj112 = obj111 + 19;
			object obj113 = obj112 << 4;
			object obj114 = obj113 + num14;
			goto IL_0a80;
			IL_15d2:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3662 @ rax_v137+8]");
			Action<InputAction.CallbackContext> value13 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper21;
			wrapper21.m_Gameplay_DebugMenu.performed += value13;
			InputSystemActions wrapper22 = m_Wrapper;
			nint num15 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3685 @ r9_v58 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1692;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3685 @ r9_v58 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj115 = 0;
			object obj116 = 0;
			while (true)
			{
				object obj117 = obj116 + obj116;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3699 @ r8_v91+v3704 @ rax_v150*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj116++;
				object obj118 = obj116;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3685 @ r9_v58 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj118 < 0)
				{
					continue;
				}
				goto IL_1692;
			}
			object obj119 = obj116 + obj116;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3699 @ r8_v91+8+v3758 @ rcx_v147*8]");
			object obj120 = (nint)0 + (nint)8;
			object obj121 = obj120 + 19;
			object obj122 = obj121 << 4;
			object obj123 = obj122 + num15;
			goto IL_16a1;
			IL_03f9:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0408;
			IL_0408:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1572 @ rax_v27+8]");
			Action<InputAction.CallbackContext> value14 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper19.m_Gameplay_Press.started += value14;
			InputSystemActions wrapper23 = m_Wrapper;
			nint num16 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_04c8;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj124 = 0;
			object obj125 = 0;
			while (true)
			{
				object obj126 = obj125 + obj125;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1609 @ r8_v157+v1612 @ rax_v392*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj125++;
				object obj127 = obj125;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj127 < 0)
				{
					continue;
				}
				goto IL_04c8;
			}
			object obj128 = obj125 + obj125;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1609 @ r8_v157+8+v1670 @ rcx_v278*8]");
			object obj129 = (nint)0 + (nint)1;
			object obj130 = obj129 + 19;
			object obj131 = obj130 << 4;
			object obj132 = obj131 + num16;
			goto IL_04d7;
			IL_1503:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3567 @ rax_v132+8]");
			Action<InputAction.CallbackContext> value15 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper9.m_Gameplay_DebugMenu.started += value15;
			wrapper21 = m_Wrapper;
			nint num17 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_15c3;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj133 = 0;
			object obj134 = 0;
			while (true)
			{
				object obj135 = obj134 + obj134;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3604 @ r8_v94+v3607 @ rax_v161*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj134++;
				object obj136 = obj134;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ r10_v30 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj136 < 0)
				{
					continue;
				}
				goto IL_15c3;
			}
			object obj137 = obj134 + obj134;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3604 @ r8_v94+8+v3665 @ rcx_v152*8]");
			object obj138 = (nint)0 + (nint)8;
			object obj139 = obj138 + 19;
			object obj140 = obj139 << 4;
			object obj141 = obj140 + num17;
			goto IL_15d2;
			IL_0cde:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0ced;
			IL_0ced:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2617 @ rax_v82+8]");
			Action<InputAction.CallbackContext> value16 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper11.m_Gameplay_UpgradeBoard.canceled += value16;
			wrapper4 = m_Wrapper;
			nint num18 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0dad;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj142 = 0;
			object obj143 = 0;
			while (true)
			{
				object obj144 = obj143 + obj143;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2654 @ r8_v124+v2657 @ rax_v271*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj143++;
				object obj145 = obj143;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj145 < 0)
				{
					continue;
				}
				goto IL_0dad;
			}
			object obj146 = obj143 + obj143;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2654 @ r8_v124+8+v2715 @ rcx_v212*8]");
			object obj147 = (nint)0 + (nint)5;
			object obj148 = obj147 + 19;
			object obj149 = obj148 << 4;
			object obj150 = obj149 + num18;
			goto IL_0dbc;
			IL_11b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_11c7;
			IL_04c8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_04d7;
			IL_04d7:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1667 @ rax_v32+8]");
			Action<InputAction.CallbackContext> value17 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper23.m_Gameplay_Press.performed += value17;
			InputSystemActions wrapper24 = m_Wrapper;
			nint num19 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0597;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj151 = 0;
			object obj152 = 0;
			while (true)
			{
				object obj153 = obj152 + obj152;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1704 @ r8_v154+v1707 @ rax_v381*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj152++;
				object obj154 = obj152;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj154 < 0)
				{
					continue;
				}
				goto IL_0597;
			}
			object obj155 = obj152 + obj152;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1704 @ r8_v154+8+v1765 @ rcx_v272*8]");
			object obj156 = (nint)0 + (nint)1;
			object obj157 = obj156 + 19;
			object obj158 = obj157 << 4;
			object obj159 = obj158 + num19;
			goto IL_05a6;
			IL_10f8:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3092 @ rax_v107+8]");
			Action<InputAction.CallbackContext> value18 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper25;
			wrapper25.m_Gameplay_PreviousTab.performed += value18;
			InputSystemActions wrapper26 = m_Wrapper;
			nint num20 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_11b8;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj160 = 0;
			object obj161 = 0;
			while (true)
			{
				object obj162 = obj161 + obj161;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3129 @ r8_v109+v3132 @ rax_v216*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj161++;
				object obj163 = obj161;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj163 < 0)
				{
					continue;
				}
				goto IL_11b8;
			}
			object obj164 = obj161 + obj161;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3129 @ r8_v109+8+v3190 @ rcx_v182*8]");
			object obj165 = (nint)0 + (nint)6;
			object obj166 = obj165 + 19;
			object obj167 = obj166 << 4;
			object obj168 = obj167 + num20;
			goto IL_11c7;
			IL_0a71:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0a80;
			IL_0a80:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2332 @ rax_v67+8]");
			Action<InputAction.CallbackContext> value19 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper20.m_Gameplay_Pause.canceled += value19;
			InputSystemActions wrapper27 = m_Wrapper;
			nint num21 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0b40;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj169 = 0;
			object obj170 = 0;
			while (true)
			{
				object obj171 = obj170 + obj170;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2369 @ r8_v133+v2372 @ rax_v304*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj170++;
				object obj172 = obj170;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj172 < 0)
				{
					continue;
				}
				goto IL_0b40;
			}
			object obj173 = obj170 + obj170;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2369 @ r8_v133+8+v2430 @ rcx_v230*8]");
			object obj174 = (nint)0 + (nint)4;
			object obj175 = obj174 + 19;
			object obj176 = obj175 << 4;
			object obj177 = obj176 + num21;
			goto IL_0b4f;
			IL_11c7:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3187 @ rax_v112+8]");
			Action<InputAction.CallbackContext> value20 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper26.m_Gameplay_PreviousTab.canceled += value20;
			wrapper15 = m_Wrapper;
			nint num22 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1287;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj178 = 0;
			object obj179 = 0;
			while (true)
			{
				object obj180 = obj179 + obj179;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3224 @ r8_v106+v3227 @ rax_v205*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj179++;
				object obj181 = obj179;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj181 < 0)
				{
					continue;
				}
				goto IL_1287;
			}
			object obj182 = obj179 + obj179;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3224 @ r8_v106+8+v3285 @ rcx_v176*8]");
			object obj183 = (nint)0 + (nint)7;
			object obj184 = obj183 + 19;
			object obj185 = obj184 << 4;
			object obj186 = obj185 + num22;
			goto IL_1296;
			IL_0597:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_05a6;
			IL_05a6:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1762 @ rax_v37+8]");
			Action<InputAction.CallbackContext> value21 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper24.m_Gameplay_Press.canceled += value21;
			InputSystemActions wrapper28 = m_Wrapper;
			nint num23 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v223 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0666;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v223 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj187 = 0;
			object obj188 = 0;
			while (true)
			{
				object obj189 = obj188 + obj188;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1799 @ r8_v151+v1802 @ rax_v370*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj188++;
				object obj190 = obj188;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v223 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj190 < 0)
				{
					continue;
				}
				goto IL_0666;
			}
			object obj191 = obj188 + obj188;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1799 @ r8_v151+8+v1860 @ rcx_v266*8]");
			object obj192 = (nint)0 + (nint)2;
			object obj193 = obj192 + 19;
			object obj194 = obj193 << 4;
			object obj195 = obj194 + num23;
			goto IL_0675;
			IL_1287:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1296;
			IL_0e7c:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0e8b;
			IL_0e8b:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2807 @ rax_v92+8]");
			Action<InputAction.CallbackContext> value22 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper5.m_Gameplay_Back.performed += value22;
			wrapper17 = m_Wrapper;
			nint num24 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0f4b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj196 = 0;
			object obj197 = 0;
			while (true)
			{
				object obj198 = obj197 + obj197;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2844 @ r8_v118+v2847 @ rax_v249*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj197++;
				object obj199 = obj197;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj199 < 0)
				{
					continue;
				}
				goto IL_0f4b;
			}
			object obj200 = obj197 + obj197;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2844 @ r8_v118+8+v2905 @ rcx_v200*8]");
			object obj201 = (nint)0 + (nint)5;
			object obj202 = obj201 + 19;
			object obj203 = obj202 << 4;
			object obj204 = obj203 + num24;
			goto IL_0f5a;
			IL_1029:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2997 @ rax_v102+8]");
			Action<InputAction.CallbackContext> value23 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper18.m_Gameplay_PreviousTab.started += value23;
			wrapper25 = m_Wrapper;
			nint num25 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_10e9;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj205 = 0;
			object obj206 = 0;
			while (true)
			{
				object obj207 = obj206 + obj206;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3034 @ r8_v112+v3037 @ rax_v227*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj206++;
				object obj208 = obj206;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj208 < 0)
				{
					continue;
				}
				goto IL_10e9;
			}
			object obj209 = obj206 + obj206;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3034 @ r8_v112+8+v3095 @ rcx_v188*8]");
			object obj210 = (nint)0 + (nint)6;
			object obj211 = obj210 + 19;
			object obj212 = obj211 << 4;
			object obj213 = obj212 + num25;
			goto IL_10f8;
			IL_0666:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0675;
			IL_0675:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1857 @ rax_v42+8]");
			Action<InputAction.CallbackContext> value24 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper28.m_Gameplay_Delta.started += value24;
			InputSystemActions wrapper29 = m_Wrapper;
			nint num26 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0735;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj214 = 0;
			object obj215 = 0;
			while (true)
			{
				object obj216 = obj215 + obj215;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1894 @ r8_v148+v1897 @ rax_v359*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj215++;
				object obj217 = obj215;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj217 < 0)
				{
					continue;
				}
				goto IL_0735;
			}
			object obj218 = obj215 + obj215;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1894 @ r8_v148+8+v1955 @ rcx_v260*8]");
			object obj219 = (nint)0 + (nint)2;
			object obj220 = obj219 + 19;
			object obj221 = obj220 << 4;
			object obj222 = obj221 + num26;
			goto IL_0744;
			IL_16a1:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3755 @ rax_v142+8]");
			Action<InputAction.CallbackContext> value25 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper22.m_Gameplay_DebugMenu.canceled += value25;
			return;
			IL_0b40:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0b4f;
			IL_0b4f:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2427 @ rax_v72+8]");
			Action<InputAction.CallbackContext> value26 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper27.m_Gameplay_UpgradeBoard.started += value26;
			wrapper10 = m_Wrapper;
			nint num27 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0c0f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj223 = 0;
			object obj224 = 0;
			while (true)
			{
				object obj225 = obj224 + obj224;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2464 @ r8_v130+v2467 @ rax_v293*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj224++;
				object obj226 = obj224;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj226 < 0)
				{
					continue;
				}
				goto IL_0c0f;
			}
			object obj227 = obj224 + obj224;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2464 @ r8_v130+8+v2525 @ rcx_v224*8]");
			object obj228 = (nint)0 + (nint)4;
			object obj229 = obj228 + 19;
			object obj230 = obj229 << 4;
			object obj231 = obj230 + num27;
			goto IL_0c1e;
			IL_1425:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_1434;
			IL_0735:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0744;
			IL_0744:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1952 @ rax_v47+8]");
			Action<InputAction.CallbackContext> value27 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper29.m_Gameplay_Delta.performed += value27;
			wrapper6 = m_Wrapper;
			nint num28 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0804;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj232 = 0;
			object obj233 = 0;
			while (true)
			{
				object obj234 = obj233 + obj233;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1989 @ r8_v145+v1992 @ rax_v348*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj233++;
				object obj235 = obj233;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj235 < 0)
				{
					continue;
				}
				goto IL_0804;
			}
			object obj236 = obj233 + obj233;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1989 @ r8_v145+8+v2050 @ rcx_v254*8]");
			object obj237 = (nint)0 + (nint)2;
			object obj238 = obj237 + 19;
			object obj239 = obj238 << 4;
			object obj240 = obj239 + num28;
			goto IL_0813;
			IL_1692:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_16a1;
		}

		private void UnregisterCallbacks(IGameplayActions instance)
		{
			//IL_000d: Expected I, but got Obj
			//IL_0045: Expected Obj, but got I
			//IL_004e: Expected Obj, but got I4
			//IL_00dc: Expected I, but got Obj
			//IL_15ef: Expected Obj, but got I
			//IL_1605: Unknown result type (might be due to invalid IL or missing references)
			//IL_160a: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected Obj, but got Unknown
			//IL_0114: Expected Obj, but got I
			//IL_011d: Expected Obj, but got I4
			//IL_01ab: Expected I, but got Obj
			//IL_1632: Expected Obj, but got I
			//IL_1648: Unknown result type (might be due to invalid IL or missing references)
			//IL_164d: Expected Obj, but got Unknown
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Expected Obj, but got Unknown
			//IL_01e3: Expected Obj, but got I
			//IL_01ec: Expected Obj, but got I4
			//IL_027a: Expected I, but got Obj
			//IL_1675: Expected Obj, but got I
			//IL_168b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1690: Expected Obj, but got Unknown
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Expected Obj, but got Unknown
			//IL_02b2: Expected Obj, but got I
			//IL_02bb: Expected Obj, but got I4
			//IL_0349: Expected I, but got Obj
			//IL_16b8: Expected Obj, but got I
			//IL_16c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_16c6: Expected Obj, but got Unknown
			//IL_16dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_16e1: Expected Obj, but got Unknown
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Expected Obj, but got Unknown
			//IL_0381: Expected Obj, but got I
			//IL_038a: Expected Obj, but got I4
			//IL_0418: Expected I, but got Obj
			//IL_1709: Expected Obj, but got I
			//IL_1712: Unknown result type (might be due to invalid IL or missing references)
			//IL_1717: Expected Obj, but got Unknown
			//IL_172d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1732: Expected Obj, but got Unknown
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_039d: Expected Obj, but got Unknown
			//IL_0450: Expected Obj, but got I
			//IL_0459: Expected Obj, but got I4
			//IL_04e7: Expected I, but got Obj
			//IL_175a: Expected Obj, but got I
			//IL_1763: Unknown result type (might be due to invalid IL or missing references)
			//IL_1768: Expected Obj, but got Unknown
			//IL_177e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1783: Expected Obj, but got Unknown
			//IL_0467: Unknown result type (might be due to invalid IL or missing references)
			//IL_046c: Expected Obj, but got Unknown
			//IL_051f: Expected Obj, but got I
			//IL_0528: Expected Obj, but got I4
			//IL_05b6: Expected I, but got Obj
			//IL_17ab: Expected Obj, but got I
			//IL_17b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_17b9: Expected Obj, but got Unknown
			//IL_17cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_17d4: Expected Obj, but got Unknown
			//IL_0536: Unknown result type (might be due to invalid IL or missing references)
			//IL_053b: Expected Obj, but got Unknown
			//IL_05ee: Expected Obj, but got I
			//IL_05f7: Expected Obj, but got I4
			//IL_0685: Expected I, but got Obj
			//IL_17fc: Expected Obj, but got I
			//IL_1805: Unknown result type (might be due to invalid IL or missing references)
			//IL_180a: Expected Obj, but got Unknown
			//IL_1820: Unknown result type (might be due to invalid IL or missing references)
			//IL_1825: Expected Obj, but got Unknown
			//IL_0605: Unknown result type (might be due to invalid IL or missing references)
			//IL_060a: Expected Obj, but got Unknown
			//IL_06bd: Expected Obj, but got I
			//IL_06c6: Expected Obj, but got I4
			//IL_0754: Expected I, but got Obj
			//IL_184d: Expected Obj, but got I
			//IL_1856: Unknown result type (might be due to invalid IL or missing references)
			//IL_185b: Expected Obj, but got Unknown
			//IL_1871: Unknown result type (might be due to invalid IL or missing references)
			//IL_1876: Expected Obj, but got Unknown
			//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d9: Expected Obj, but got Unknown
			//IL_078c: Expected Obj, but got I
			//IL_0795: Expected Obj, but got I4
			//IL_0823: Expected I, but got Obj
			//IL_189e: Expected Obj, but got I
			//IL_18a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_18ac: Expected Obj, but got Unknown
			//IL_18c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_18c7: Expected Obj, but got Unknown
			//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_07a8: Expected Obj, but got Unknown
			//IL_085b: Expected Obj, but got I
			//IL_0864: Expected Obj, but got I4
			//IL_08f2: Expected I, but got Obj
			//IL_18ef: Expected Obj, but got I
			//IL_18f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_18fd: Expected Obj, but got Unknown
			//IL_1913: Unknown result type (might be due to invalid IL or missing references)
			//IL_1918: Expected Obj, but got Unknown
			//IL_0872: Unknown result type (might be due to invalid IL or missing references)
			//IL_0877: Expected Obj, but got Unknown
			//IL_092a: Expected Obj, but got I
			//IL_0933: Expected Obj, but got I4
			//IL_09c1: Expected I, but got Obj
			//IL_1940: Expected Obj, but got I
			//IL_1949: Unknown result type (might be due to invalid IL or missing references)
			//IL_194e: Expected Obj, but got Unknown
			//IL_1964: Unknown result type (might be due to invalid IL or missing references)
			//IL_1969: Expected Obj, but got Unknown
			//IL_0941: Unknown result type (might be due to invalid IL or missing references)
			//IL_0946: Expected Obj, but got Unknown
			//IL_09f9: Expected Obj, but got I
			//IL_0a02: Expected Obj, but got I4
			//IL_0a90: Expected I, but got Obj
			//IL_1991: Expected Obj, but got I
			//IL_199a: Unknown result type (might be due to invalid IL or missing references)
			//IL_199f: Expected Obj, but got Unknown
			//IL_19b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_19ba: Expected Obj, but got Unknown
			//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a15: Expected Obj, but got Unknown
			//IL_0ac8: Expected Obj, but got I
			//IL_0ad1: Expected Obj, but got I4
			//IL_0b5f: Expected I, but got Obj
			//IL_19e2: Expected Obj, but got I
			//IL_19eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_19f0: Expected Obj, but got Unknown
			//IL_1a06: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a0b: Expected Obj, but got Unknown
			//IL_0adf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ae4: Expected Obj, but got Unknown
			//IL_0b97: Expected Obj, but got I
			//IL_0ba0: Expected Obj, but got I4
			//IL_0c2e: Expected I, but got Obj
			//IL_1a33: Expected Obj, but got I
			//IL_1a3c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a41: Expected Obj, but got Unknown
			//IL_1a57: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a5c: Expected Obj, but got Unknown
			//IL_0bae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bb3: Expected Obj, but got Unknown
			//IL_0c66: Expected Obj, but got I
			//IL_0c6f: Expected Obj, but got I4
			//IL_0cfd: Expected I, but got Obj
			//IL_1a84: Expected Obj, but got I
			//IL_1a8d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a92: Expected Obj, but got Unknown
			//IL_1aa8: Unknown result type (might be due to invalid IL or missing references)
			//IL_1aad: Expected Obj, but got Unknown
			//IL_0c7d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c82: Expected Obj, but got Unknown
			//IL_0d35: Expected Obj, but got I
			//IL_0d3e: Expected Obj, but got I4
			//IL_0dcc: Expected I, but got Obj
			//IL_1ad5: Expected Obj, but got I
			//IL_1ade: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ae3: Expected Obj, but got Unknown
			//IL_1af9: Unknown result type (might be due to invalid IL or missing references)
			//IL_1afe: Expected Obj, but got Unknown
			//IL_0d4c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d51: Expected Obj, but got Unknown
			//IL_0e04: Expected Obj, but got I
			//IL_0e0d: Expected Obj, but got I4
			//IL_0e9b: Expected I, but got Obj
			//IL_1b26: Expected Obj, but got I
			//IL_1b2f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b34: Expected Obj, but got Unknown
			//IL_1b4a: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b4f: Expected Obj, but got Unknown
			//IL_0e1b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e20: Expected Obj, but got Unknown
			//IL_0ed3: Expected Obj, but got I
			//IL_0edc: Expected Obj, but got I4
			//IL_0f6a: Expected I, but got Obj
			//IL_1b77: Expected Obj, but got I
			//IL_1b80: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b85: Expected Obj, but got Unknown
			//IL_1b9b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ba0: Expected Obj, but got Unknown
			//IL_0eea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0eef: Expected Obj, but got Unknown
			//IL_0fa2: Expected Obj, but got I
			//IL_0fab: Expected Obj, but got I4
			//IL_1039: Expected I, but got Obj
			//IL_1bc8: Expected Obj, but got I
			//IL_1bd1: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bd6: Expected Obj, but got Unknown
			//IL_1bec: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bf1: Expected Obj, but got Unknown
			//IL_0fb9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0fbe: Expected Obj, but got Unknown
			//IL_1071: Expected Obj, but got I
			//IL_107a: Expected Obj, but got I4
			//IL_1108: Expected I, but got Obj
			//IL_1c19: Expected Obj, but got I
			//IL_1c22: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c27: Expected Obj, but got Unknown
			//IL_1c3d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c42: Expected Obj, but got Unknown
			//IL_1088: Unknown result type (might be due to invalid IL or missing references)
			//IL_108d: Expected Obj, but got Unknown
			//IL_1140: Expected Obj, but got I
			//IL_1149: Expected Obj, but got I4
			//IL_11d7: Expected I, but got Obj
			//IL_1c6a: Expected Obj, but got I
			//IL_1c73: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c78: Expected Obj, but got Unknown
			//IL_1c8e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c93: Expected Obj, but got Unknown
			//IL_1157: Unknown result type (might be due to invalid IL or missing references)
			//IL_115c: Expected Obj, but got Unknown
			//IL_120f: Expected Obj, but got I
			//IL_1218: Expected Obj, but got I4
			//IL_12a6: Expected I, but got Obj
			//IL_1cbb: Expected Obj, but got I
			//IL_1cc4: Unknown result type (might be due to invalid IL or missing references)
			//IL_1cc9: Expected Obj, but got Unknown
			//IL_1cdf: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ce4: Expected Obj, but got Unknown
			//IL_1226: Unknown result type (might be due to invalid IL or missing references)
			//IL_122b: Expected Obj, but got Unknown
			//IL_12de: Expected Obj, but got I
			//IL_12e7: Expected Obj, but got I4
			//IL_1375: Expected I, but got Obj
			//IL_1d0c: Expected Obj, but got I
			//IL_1d15: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d1a: Expected Obj, but got Unknown
			//IL_1d30: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d35: Expected Obj, but got Unknown
			//IL_12f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_12fa: Expected Obj, but got Unknown
			//IL_13ad: Expected Obj, but got I
			//IL_13b6: Expected Obj, but got I4
			//IL_1444: Expected I, but got Obj
			//IL_1d5d: Expected Obj, but got I
			//IL_1d66: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d6b: Expected Obj, but got Unknown
			//IL_1d81: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d86: Expected Obj, but got Unknown
			//IL_13c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_13c9: Expected Obj, but got Unknown
			//IL_147c: Expected Obj, but got I
			//IL_1485: Expected Obj, but got I4
			//IL_1513: Expected I, but got Obj
			//IL_1dae: Expected Obj, but got I
			//IL_1db7: Unknown result type (might be due to invalid IL or missing references)
			//IL_1dbc: Expected Obj, but got Unknown
			//IL_1dd2: Unknown result type (might be due to invalid IL or missing references)
			//IL_1dd7: Expected Obj, but got Unknown
			//IL_1493: Unknown result type (might be due to invalid IL or missing references)
			//IL_1498: Expected Obj, but got Unknown
			//IL_154b: Expected Obj, but got I
			//IL_1554: Expected Obj, but got I4
			//IL_1dff: Expected Obj, but got I
			//IL_1e08: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e0d: Expected Obj, but got Unknown
			//IL_1e23: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e28: Expected Obj, but got Unknown
			//IL_1562: Unknown result type (might be due to invalid IL or missing references)
			//IL_1567: Expected Obj, but got Unknown
			InputSystemActions wrapper = m_Wrapper;
			nint num = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v206 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v206 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1004 @ r9_v56+v1006 @ rax_v425*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v206 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1004 @ r9_v56+8+v1096 @ rcx_v295*8]");
			object obj6 = (nint)0 + (nint)19;
			object obj7 = obj6 << 4;
			object obj8 = obj7 + num;
			goto IL_0094;
			IL_13ed:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_13fc;
			IL_0b08:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0b17;
			IL_0b17:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2322 @ rax_v70+8]");
			Action<InputAction.CallbackContext> value = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper2;
			wrapper2.m_Gameplay_UpgradeBoard.performed -= value;
			InputSystemActions wrapper3 = m_Wrapper;
			nint num2 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0bd7;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj9 = 0;
			object obj10 = 0;
			while (true)
			{
				object obj11 = obj10 + obj10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2359 @ r8_v122+v2362 @ rax_v275*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj10++;
				object obj12 = obj10;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ r10_v16 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj12 < 0)
				{
					continue;
				}
				goto IL_0bd7;
			}
			object obj13 = obj10 + obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2359 @ r8_v122+8+v2420 @ rcx_v211*8]");
			object obj14 = (nint)0 + (nint)4;
			object obj15 = obj14 + 19;
			object obj16 = obj15 << 4;
			object obj17 = obj16 + num2;
			goto IL_0be6;
			IL_0f13:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0f22;
			IL_0085:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0094;
			IL_0094:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1093 @ rax_v5+8]");
			Action<InputAction.CallbackContext> value2 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper.m_Gameplay_Position.started -= value2;
			InputSystemActions wrapper4 = m_Wrapper;
			nint num3 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0154;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj18 = 0;
			object obj19 = 0;
			while (true)
			{
				object obj20 = obj19 + obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1128 @ r8_v161+v1131 @ rax_v416*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj19++;
				object obj21 = obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r10_v3 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj21 < 0)
				{
					continue;
				}
				goto IL_0154;
			}
			object obj22 = obj19 + obj19;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1128 @ r8_v161+8+v1189 @ rcx_v289*8]");
			object obj23 = (nint)0 + (nint)19;
			object obj24 = obj23 << 4;
			object obj25 = obj24 + num3;
			goto IL_0163;
			IL_14bc:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_14cb;
			IL_07cc:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_07db;
			IL_07db:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1942 @ rax_v50+8]");
			Action<InputAction.CallbackContext> value3 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper5;
			wrapper5.m_Gameplay_Pause.started -= value3;
			InputSystemActions wrapper6 = m_Wrapper;
			nint num4 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v216 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_089b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v216 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj26 = 0;
			object obj27 = 0;
			while (true)
			{
				object obj28 = obj27 + obj27;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1979 @ r8_v134+v1982 @ rax_v319*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj27++;
				object obj29 = obj27;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v216 @ r10_v12 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj29 < 0)
				{
					continue;
				}
				goto IL_089b;
			}
			object obj30 = obj27 + obj27;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1979 @ r8_v134+8+v2040 @ rcx_v235*8]");
			object obj31 = (nint)0 + (nint)3;
			object obj32 = obj31 + 19;
			object obj33 = obj32 << 4;
			object obj34 = obj33 + num4;
			goto IL_08aa;
			IL_124f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_125e;
			IL_0154:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0163;
			IL_0163:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1186 @ rax_v10+8]");
			Action<InputAction.CallbackContext> value4 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper4.m_Gameplay_Position.performed -= value4;
			InputSystemActions wrapper7 = m_Wrapper;
			nint num5 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v208 @ r10_v4 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0223;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v208 @ r10_v4 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj35 = 0;
			object obj36 = 0;
			while (true)
			{
				object obj37 = obj36 + obj36;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1221 @ r8_v158+v1224 @ rax_v407*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj36++;
				object obj38 = obj36;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v208 @ r10_v4 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj38 < 0)
				{
					continue;
				}
				goto IL_0223;
			}
			object obj39 = obj36 + obj36;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1221 @ r8_v158+8+v1282 @ rcx_v283*8]");
			object obj40 = (nint)0 + (nint)19;
			object obj41 = obj40 << 4;
			object obj42 = obj41 + num5;
			goto IL_0232;
			IL_118f:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3082 @ rax_v110+8]");
			Action<InputAction.CallbackContext> value5 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper8;
			wrapper8.m_Gameplay_NextTab.started -= value5;
			InputSystemActions wrapper9 = m_Wrapper;
			nint num6 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_124f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj43 = 0;
			object obj44 = 0;
			while (true)
			{
				object obj45 = obj44 + obj44;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3119 @ r8_v98+v3122 @ rax_v187*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj44++;
				object obj46 = obj44;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r10_v24 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj46 < 0)
				{
					continue;
				}
				goto IL_124f;
			}
			object obj47 = obj44 + obj44;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3119 @ r8_v98+8+v3180 @ rcx_v163*8]");
			object obj48 = (nint)0 + (nint)7;
			object obj49 = obj48 + 19;
			object obj50 = obj49 << 4;
			object obj51 = obj50 + num6;
			goto IL_125e;
			IL_0e44:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0e53;
			IL_0e53:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2702 @ rax_v90+8]");
			Action<InputAction.CallbackContext> value6 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper10;
			wrapper10.m_Gameplay_Back.canceled -= value6;
			InputSystemActions wrapper11 = m_Wrapper;
			nint num7 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0f13;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj52 = 0;
			object obj53 = 0;
			while (true)
			{
				object obj54 = obj53 + obj53;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2739 @ r8_v110+v2742 @ rax_v231*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj53++;
				object obj55 = obj53;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v224 @ r10_v20 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj55 < 0)
				{
					continue;
				}
				goto IL_0f13;
			}
			object obj56 = obj53 + obj53;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2739 @ r8_v110+8+v2800 @ rcx_v187*8]");
			object obj57 = (nint)0 + (nint)6;
			object obj58 = obj57 + 19;
			object obj59 = obj58 << 4;
			object obj60 = obj59 + num7;
			goto IL_0f22;
			IL_125e:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3177 @ rax_v115+8]");
			Action<InputAction.CallbackContext> value7 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper9.m_Gameplay_NextTab.performed -= value7;
			InputSystemActions wrapper12 = m_Wrapper;
			nint num8 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_131e;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj61 = 0;
			object obj62 = 0;
			while (true)
			{
				object obj63 = obj62 + obj62;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3214 @ r8_v95+v3217 @ rax_v176*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj62++;
				object obj64 = obj62;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r10_v25 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj64 < 0)
				{
					continue;
				}
				goto IL_131e;
			}
			object obj65 = obj62 + obj62;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3214 @ r8_v95+8+v3275 @ rcx_v157*8]");
			object obj66 = (nint)0 + (nint)7;
			object obj67 = obj66 + 19;
			object obj68 = obj67 << 4;
			object obj69 = obj68 + num8;
			goto IL_132d;
			IL_0223:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0232;
			IL_0232:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1279 @ rax_v15+8]");
			Action<InputAction.CallbackContext> value8 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper7.m_Gameplay_Position.canceled -= value8;
			InputSystemActions wrapper13 = m_Wrapper;
			nint num9 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v209 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_02f2;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v209 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj70 = 0;
			object obj71 = 0;
			while (true)
			{
				object obj72 = obj71 + obj71;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1314 @ r8_v155+v1317 @ rax_v396*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj71++;
				object obj73 = obj71;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v209 @ r10_v5 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj73 < 0)
				{
					continue;
				}
				goto IL_02f2;
			}
			object obj74 = obj71 + obj71;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1314 @ r8_v155+8+v1375 @ rcx_v277*8]");
			object obj75 = (nint)0 + (nint)1;
			object obj76 = obj75 + 19;
			object obj77 = obj76 << 4;
			object obj78 = obj77 + num9;
			goto IL_0301;
			IL_0fe2:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0ff1;
			IL_089b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_08aa;
			IL_08aa:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2037 @ rax_v55+8]");
			Action<InputAction.CallbackContext> value9 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper6.m_Gameplay_Pause.performed -= value9;
			InputSystemActions wrapper14 = m_Wrapper;
			nint num10 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_096a;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj79 = 0;
			object obj80 = 0;
			while (true)
			{
				object obj81 = obj80 + obj80;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2074 @ r8_v131+v2077 @ rax_v308*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj80++;
				object obj82 = obj80;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ r10_v13 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj82 < 0)
				{
					continue;
				}
				goto IL_096a;
			}
			object obj83 = obj80 + obj80;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2074 @ r8_v131+8+v2135 @ rcx_v229*8]");
			object obj84 = (nint)0 + (nint)3;
			object obj85 = obj84 + 19;
			object obj86 = obj85 << 4;
			object obj87 = obj86 + num10;
			goto IL_0979;
			IL_14cb:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3462 @ rax_v130+8]");
			Action<InputAction.CallbackContext> value10 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper15;
			wrapper15.m_Gameplay_DebugMenu.performed -= value10;
			InputSystemActions wrapper16 = m_Wrapper;
			nint num11 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3485 @ r9_v54 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_158b;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3485 @ r9_v54 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj88 = 0;
			object obj89 = 0;
			while (true)
			{
				object obj90 = obj89 + obj89;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3499 @ r8_v86+v3504 @ rax_v143*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj89++;
				object obj91 = obj89;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3485 @ r9_v54 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj91 < 0)
				{
					continue;
				}
				goto IL_158b;
			}
			object obj92 = obj89 + obj89;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3499 @ r8_v86+8+v3558 @ rcx_v140*8]");
			object obj93 = (nint)0 + (nint)8;
			object obj94 = obj93 + 19;
			object obj95 = obj94 << 4;
			object obj96 = obj95 + num11;
			goto IL_159a;
			IL_02f2:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0301;
			IL_0301:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1372 @ rax_v20+8]");
			Action<InputAction.CallbackContext> value11 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper13.m_Gameplay_Press.started -= value11;
			InputSystemActions wrapper17 = m_Wrapper;
			nint num12 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_03c1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj97 = 0;
			object obj98 = 0;
			while (true)
			{
				object obj99 = obj98 + obj98;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1409 @ r8_v152+v1412 @ rax_v385*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj98++;
				object obj100 = obj98;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r10_v6 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj100 < 0)
				{
					continue;
				}
				goto IL_03c1;
			}
			object obj101 = obj98 + obj98;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1409 @ r8_v152+8+v1470 @ rcx_v271*8]");
			object obj102 = (nint)0 + (nint)1;
			object obj103 = obj102 + 19;
			object obj104 = obj103 << 4;
			object obj105 = obj104 + num12;
			goto IL_03d0;
			IL_13fc:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3367 @ rax_v125+8]");
			Action<InputAction.CallbackContext> value12 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper18;
			wrapper18.m_Gameplay_DebugMenu.started -= value12;
			wrapper15 = m_Wrapper;
			nint num13 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_14bc;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj106 = 0;
			object obj107 = 0;
			while (true)
			{
				object obj108 = obj107 + obj107;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3404 @ r8_v89+v3407 @ rax_v154*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj107++;
				object obj109 = obj107;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r10_v27 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj109 < 0)
				{
					continue;
				}
				goto IL_14bc;
			}
			object obj110 = obj107 + obj107;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3404 @ r8_v89+8+v3465 @ rcx_v145*8]");
			object obj111 = (nint)0 + (nint)8;
			object obj112 = obj111 + 19;
			object obj113 = obj112 << 4;
			object obj114 = obj113 + num13;
			goto IL_14cb;
			IL_0bd7:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0be6;
			IL_0be6:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2417 @ rax_v75+8]");
			Action<InputAction.CallbackContext> value13 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper3.m_Gameplay_UpgradeBoard.canceled -= value13;
			InputSystemActions wrapper19 = m_Wrapper;
			nint num14 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0ca6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj115 = 0;
			object obj116 = 0;
			while (true)
			{
				object obj117 = obj116 + obj116;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2454 @ r8_v119+v2457 @ rax_v264*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj116++;
				object obj118 = obj116;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v221 @ r10_v17 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj118 < 0)
				{
					continue;
				}
				goto IL_0ca6;
			}
			object obj119 = obj116 + obj116;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2454 @ r8_v119+8+v2515 @ rcx_v205*8]");
			object obj120 = (nint)0 + (nint)5;
			object obj121 = obj120 + 19;
			object obj122 = obj121 << 4;
			object obj123 = obj122 + num14;
			goto IL_0cb5;
			IL_10b1:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_10c0;
			IL_03c1:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_03d0;
			IL_03d0:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1467 @ rax_v25+8]");
			Action<InputAction.CallbackContext> value14 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper17.m_Gameplay_Press.performed -= value14;
			InputSystemActions wrapper20 = m_Wrapper;
			nint num15 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0490;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj124 = 0;
			object obj125 = 0;
			while (true)
			{
				object obj126 = obj125 + obj125;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1504 @ r8_v149+v1507 @ rax_v374*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj125++;
				object obj127 = obj125;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ r10_v7 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj127 < 0)
				{
					continue;
				}
				goto IL_0490;
			}
			object obj128 = obj125 + obj125;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1504 @ r8_v149+8+v1565 @ rcx_v265*8]");
			object obj129 = (nint)0 + (nint)1;
			object obj130 = obj129 + 19;
			object obj131 = obj130 << 4;
			object obj132 = obj131 + num15;
			goto IL_049f;
			IL_0ff1:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2892 @ rax_v100+8]");
			Action<InputAction.CallbackContext> value15 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper21;
			wrapper21.m_Gameplay_PreviousTab.performed -= value15;
			InputSystemActions wrapper22 = m_Wrapper;
			nint num16 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_10b1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj133 = 0;
			object obj134 = 0;
			while (true)
			{
				object obj135 = obj134 + obj134;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2929 @ r8_v104+v2932 @ rax_v209*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj134++;
				object obj136 = obj134;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r10_v22 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj136 < 0)
				{
					continue;
				}
				goto IL_10b1;
			}
			object obj137 = obj134 + obj134;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2929 @ r8_v104+8+v2990 @ rcx_v175*8]");
			object obj138 = (nint)0 + (nint)6;
			object obj139 = obj138 + 19;
			object obj140 = obj139 << 4;
			object obj141 = obj140 + num16;
			goto IL_10c0;
			IL_096a:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0979;
			IL_0979:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2132 @ rax_v60+8]");
			Action<InputAction.CallbackContext> value16 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper14.m_Gameplay_Pause.canceled -= value16;
			InputSystemActions wrapper23 = m_Wrapper;
			nint num17 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0a39;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj142 = 0;
			object obj143 = 0;
			while (true)
			{
				object obj144 = obj143 + obj143;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2169 @ r8_v128+v2172 @ rax_v297*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj143++;
				object obj145 = obj143;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ r10_v14 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj145 < 0)
				{
					continue;
				}
				goto IL_0a39;
			}
			object obj146 = obj143 + obj143;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2169 @ r8_v128+8+v2230 @ rcx_v223*8]");
			object obj147 = (nint)0 + (nint)4;
			object obj148 = obj147 + 19;
			object obj149 = obj148 << 4;
			object obj150 = obj149 + num17;
			goto IL_0a48;
			IL_10c0:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2987 @ rax_v105+8]");
			Action<InputAction.CallbackContext> value17 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper22.m_Gameplay_PreviousTab.canceled -= value17;
			wrapper8 = m_Wrapper;
			nint num18 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_1180;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj151 = 0;
			object obj152 = 0;
			while (true)
			{
				object obj153 = obj152 + obj152;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3024 @ r8_v101+v3027 @ rax_v198*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj152++;
				object obj154 = obj152;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r10_v23 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj154 < 0)
				{
					continue;
				}
				goto IL_1180;
			}
			object obj155 = obj152 + obj152;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3024 @ r8_v101+8+v3085 @ rcx_v169*8]");
			object obj156 = (nint)0 + (nint)7;
			object obj157 = obj156 + 19;
			object obj158 = obj157 << 4;
			object obj159 = obj158 + num18;
			goto IL_118f;
			IL_0490:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_049f;
			IL_049f:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1562 @ rax_v30+8]");
			Action<InputAction.CallbackContext> value18 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper20.m_Gameplay_Press.canceled -= value18;
			InputSystemActions wrapper24 = m_Wrapper;
			nint num19 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_055f;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj160 = 0;
			object obj161 = 0;
			while (true)
			{
				object obj162 = obj161 + obj161;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1599 @ r8_v146+v1602 @ rax_v363*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj161++;
				object obj163 = obj161;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ r10_v8 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj163 < 0)
				{
					continue;
				}
				goto IL_055f;
			}
			object obj164 = obj161 + obj161;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1599 @ r8_v146+8+v1660 @ rcx_v259*8]");
			object obj165 = (nint)0 + (nint)2;
			object obj166 = obj165 + 19;
			object obj167 = obj166 << 4;
			object obj168 = obj167 + num19;
			goto IL_056e;
			IL_1180:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_118f;
			IL_0d75:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0d84;
			IL_0d84:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2607 @ rax_v85+8]");
			Action<InputAction.CallbackContext> value19 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			InputSystemActions wrapper25;
			wrapper25.m_Gameplay_Back.performed -= value19;
			wrapper10 = m_Wrapper;
			nint num20 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v223 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0e44;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v223 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj169 = 0;
			object obj170 = 0;
			while (true)
			{
				object obj171 = obj170 + obj170;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2644 @ r8_v113+v2647 @ rax_v242*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj170++;
				object obj172 = obj170;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v223 @ r10_v19 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj172 < 0)
				{
					continue;
				}
				goto IL_0e44;
			}
			object obj173 = obj170 + obj170;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2644 @ r8_v113+8+v2705 @ rcx_v193*8]");
			object obj174 = (nint)0 + (nint)5;
			object obj175 = obj174 + 19;
			object obj176 = obj175 << 4;
			object obj177 = obj176 + num20;
			goto IL_0e53;
			IL_0f22:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2797 @ rax_v95+8]");
			Action<InputAction.CallbackContext> value20 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper11.m_Gameplay_PreviousTab.started -= value20;
			wrapper21 = m_Wrapper;
			nint num21 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0fe2;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj178 = 0;
			object obj179 = 0;
			while (true)
			{
				object obj180 = obj179 + obj179;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2834 @ r8_v107+v2837 @ rax_v220*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj179++;
				object obj181 = obj179;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ r10_v21 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj181 < 0)
				{
					continue;
				}
				goto IL_0fe2;
			}
			object obj182 = obj179 + obj179;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2834 @ r8_v107+8+v2895 @ rcx_v181*8]");
			object obj183 = (nint)0 + (nint)6;
			object obj184 = obj183 + 19;
			object obj185 = obj184 << 4;
			object obj186 = obj185 + num21;
			goto IL_0ff1;
			IL_055f:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_056e;
			IL_056e:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1657 @ rax_v35+8]");
			Action<InputAction.CallbackContext> value21 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper24.m_Gameplay_Delta.started -= value21;
			InputSystemActions wrapper26 = m_Wrapper;
			nint num22 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v213 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_062e;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v213 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj187 = 0;
			object obj188 = 0;
			while (true)
			{
				object obj189 = obj188 + obj188;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1694 @ r8_v143+v1697 @ rax_v352*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj188++;
				object obj190 = obj188;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v213 @ r10_v9 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj190 < 0)
				{
					continue;
				}
				goto IL_062e;
			}
			object obj191 = obj188 + obj188;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1694 @ r8_v143+8+v1755 @ rcx_v253*8]");
			object obj192 = (nint)0 + (nint)2;
			object obj193 = obj192 + 19;
			object obj194 = obj193 << 4;
			object obj195 = obj194 + num22;
			goto IL_063d;
			IL_159a:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3555 @ rax_v135+8]");
			Action<InputAction.CallbackContext> value22 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper16.m_Gameplay_DebugMenu.canceled -= value22;
			return;
			IL_0a39:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0a48;
			IL_0a48:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2227 @ rax_v65+8]");
			Action<InputAction.CallbackContext> value23 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper23.m_Gameplay_UpgradeBoard.started -= value23;
			wrapper2 = m_Wrapper;
			nint num23 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0b08;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj196 = 0;
			object obj197 = 0;
			while (true)
			{
				object obj198 = obj197 + obj197;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2264 @ r8_v125+v2267 @ rax_v286*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj197++;
				object obj199 = obj197;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ r10_v15 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj199 < 0)
				{
					continue;
				}
				goto IL_0b08;
			}
			object obj200 = obj197 + obj197;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2264 @ r8_v125+8+v2325 @ rcx_v217*8]");
			object obj201 = (nint)0 + (nint)4;
			object obj202 = obj201 + 19;
			object obj203 = obj202 << 4;
			object obj204 = obj203 + num23;
			goto IL_0b17;
			IL_131e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_132d;
			IL_062e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_063d;
			IL_063d:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1752 @ rax_v40+8]");
			Action<InputAction.CallbackContext> value24 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper26.m_Gameplay_Delta.performed -= value24;
			InputSystemActions wrapper27 = m_Wrapper;
			nint num24 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_06fd;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj205 = 0;
			object obj206 = 0;
			while (true)
			{
				object obj207 = obj206 + obj206;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1789 @ r8_v140+v1792 @ rax_v341*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj206++;
				object obj208 = obj206;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ r10_v10 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj208 < 0)
				{
					continue;
				}
				goto IL_06fd;
			}
			object obj209 = obj206 + obj206;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1789 @ r8_v140+8+v1850 @ rcx_v247*8]");
			object obj210 = (nint)0 + (nint)2;
			object obj211 = obj210 + 19;
			object obj212 = obj211 << 4;
			object obj213 = obj212 + num24;
			goto IL_070c;
			IL_158b:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_159a;
			IL_0ca6:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0cb5;
			IL_0cb5:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2512 @ rax_v80+8]");
			Action<InputAction.CallbackContext> value25 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper19.m_Gameplay_Back.started -= value25;
			wrapper25 = m_Wrapper;
			nint num25 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0d75;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj214 = 0;
			object obj215 = 0;
			while (true)
			{
				object obj216 = obj215 + obj215;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2549 @ r8_v116+v2552 @ rax_v253*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj215++;
				object obj217 = obj215;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r10_v18 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj217 < 0)
				{
					continue;
				}
				goto IL_0d75;
			}
			object obj218 = obj215 + obj215;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2549 @ r8_v116+8+v2610 @ rcx_v199*8]");
			object obj219 = (nint)0 + (nint)5;
			object obj220 = obj219 + 19;
			object obj221 = obj220 << 4;
			object obj222 = obj221 + num25;
			goto IL_0d84;
			IL_132d:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3272 @ rax_v120+8]");
			Action<InputAction.CallbackContext> value26 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper12.m_Gameplay_NextTab.canceled -= value26;
			wrapper18 = m_Wrapper;
			nint num26 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_13ed;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj223 = 0;
			object obj224 = 0;
			while (true)
			{
				object obj225 = obj224 + obj224;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3309 @ r8_v92+v3312 @ rax_v165*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj224++;
				object obj226 = obj224;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r10_v26 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj226 < 0)
				{
					continue;
				}
				goto IL_13ed;
			}
			object obj227 = obj224 + obj224;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3309 @ r8_v92+8+v3370 @ rcx_v151*8]");
			object obj228 = (nint)0 + (nint)8;
			object obj229 = obj228 + 19;
			object obj230 = obj229 << 4;
			object obj231 = obj230 + num26;
			goto IL_13fc;
			IL_06fd:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_070c;
			IL_070c:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1847 @ rax_v45+8]");
			Action<InputAction.CallbackContext> value27 = new Action<InputAction.CallbackContext>(instance, (IntPtr)0);
			wrapper27.m_Gameplay_Delta.canceled -= value27;
			wrapper5 = m_Wrapper;
			nint num27 = (nint)instance;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_07cc;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+90]");
			object obj232 = 0;
			object obj233 = 0;
			while (true)
			{
				object obj234 = obj233 + obj233;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1884 @ r8_v137+v1887 @ rax_v330*8]");
				if (0 == (nint)typeof(IGameplayActions))
				{
					break;
				}
				obj233++;
				object obj235 = obj233;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ r10_v11 (Il2CppClass<GameScripts.Services.InputService.InputSystemActions+IGameplayActions>)+126]");
				if ((nint)obj235 < 0)
				{
					continue;
				}
				goto IL_07cc;
			}
			object obj236 = obj233 + obj233;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1884 @ r8_v137+8+v1945 @ rcx_v241*8]");
			object obj237 = (nint)0 + (nint)3;
			object obj238 = obj237 + 19;
			object obj239 = obj238 << 4;
			object obj240 = obj239 + num27;
			goto IL_07db;
		}

		public void RemoveCallbacks(IGameplayActions instance)
		{
			InputSystemActions wrapper = m_Wrapper;
			if (((List<System.__Canon>)(object)wrapper.m_GameplayActionsCallbackInterfaces).Remove((System.__Canon)instance))
			{
				UnregisterCallbacks(instance);
			}
		}

		public unsafe void SetCallbacks(IGameplayActions instance)
		{
			//IL_0020: Expected VT, but got Ref
			//IL_0047: Expected VT, but got Ref
			//IL_0068: Expected Obj, but got I4
			//IL_0178: Expected VT, but got Obj
			//IL_0080: Expected Obj, but got I4
			//IL_00a4: Expected VT, but got I
			//IL_012c: Expected Obj, but got I
			InputSystemActions wrapper = m_Wrapper;
			bool flag = m_Wrapper == null;
			GameplayActions gameplayActions = (GameplayActions)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			if (!flag)
			{
				bool flag2 = wrapper.m_GameplayActionsCallbackInterfaces == null;
				gameplayActions = (GameplayActions)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BEF130");
					object obj = 0;
					List<System.__Canon>.Enumerator enumerator = default;
					IGameplayActions instance2 = default;
					while (enumerator.MoveNext())
					{
						UnregisterCallbacks(instance2);
						obj = 0;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					gameplayActions = (GameplayActions)m_Wrapper;
					if (m_Wrapper != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+GameplayActions)+E8]");
						gameplayActions = (GameplayActions)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+GameplayActions)+E8]");
						if ((nint)0 != 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+GameplayActions)+1C]");
							_ = (nint)0 + (nint)1;
							_ = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+GameplayActions)+18]");
							if ((nint)0 > (nint)0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+GameplayActions)+10]");
								nint num = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rcx_v1 (GameScripts.Services.InputService.InputSystemActions+GameplayActions)+18]");
								Array.Clear((Array)num, 0, 0);
							}
							AddCallbacks(instance);
							return;
						}
					}
				}
			}
			throw new NullReferenceException();
		}
	}

	public interface IPlayerActions
	{
		void OnMove(InputAction.CallbackContext context);

		void OnLook(InputAction.CallbackContext context);

		void OnPrimaryAction(InputAction.CallbackContext context);

		void OnZoom(InputAction.CallbackContext context);

		void OnDrop(InputAction.CallbackContext context);

		void OnInteract(InputAction.CallbackContext context);

		void OnCrouch(InputAction.CallbackContext context);

		void OnJump(InputAction.CallbackContext context);

		void OnPrevious(InputAction.CallbackContext context);

		void OnNext(InputAction.CallbackContext context);

		void OnSprint(InputAction.CallbackContext context);
	}

	public interface IUIActions
	{
		void OnNavigate(InputAction.CallbackContext context);

		void OnSubmit(InputAction.CallbackContext context);

		void OnCancel(InputAction.CallbackContext context);

		void OnPoint(InputAction.CallbackContext context);

		void OnClick(InputAction.CallbackContext context);

		void OnRightClick(InputAction.CallbackContext context);

		void OnMiddleClick(InputAction.CallbackContext context);

		void OnScrollWheel(InputAction.CallbackContext context);

		void OnTrackedDevicePosition(InputAction.CallbackContext context);

		void OnTrackedDeviceOrientation(InputAction.CallbackContext context);
	}

	public interface IGameplayActions
	{
		void OnPosition(InputAction.CallbackContext context);

		void OnPress(InputAction.CallbackContext context);

		void OnDelta(InputAction.CallbackContext context);

		void OnPause(InputAction.CallbackContext context);

		void OnUpgradeBoard(InputAction.CallbackContext context);

		void OnBack(InputAction.CallbackContext context);

		void OnPreviousTab(InputAction.CallbackContext context);

		void OnNextTab(InputAction.CallbackContext context);

		void OnDebugMenu(InputAction.CallbackContext context);
	}

	private readonly InputActionAsset asset__BackingField;

	private readonly InputActionMap m_Player;

	private List<IPlayerActions> m_PlayerActionsCallbackInterfaces;

	private readonly InputAction m_Player_Move;

	private readonly InputAction m_Player_Look;

	private readonly InputAction m_Player_PrimaryAction;

	private readonly InputAction m_Player_Zoom;

	private readonly InputAction m_Player_Drop;

	private readonly InputAction m_Player_Interact;

	private readonly InputAction m_Player_Crouch;

	private readonly InputAction m_Player_Jump;

	private readonly InputAction m_Player_Previous;

	private readonly InputAction m_Player_Next;

	private readonly InputAction m_Player_Sprint;

	private readonly InputActionMap m_UI;

	private List<IUIActions> m_UIActionsCallbackInterfaces;

	private readonly InputAction m_UI_Navigate;

	private readonly InputAction m_UI_Submit;

	private readonly InputAction m_UI_Cancel;

	private readonly InputAction m_UI_Point;

	private readonly InputAction m_UI_Click;

	private readonly InputAction m_UI_RightClick;

	private readonly InputAction m_UI_MiddleClick;

	private readonly InputAction m_UI_ScrollWheel;

	private readonly InputAction m_UI_TrackedDevicePosition;

	private readonly InputAction m_UI_TrackedDeviceOrientation;

	private readonly InputActionMap m_Gameplay;

	private List<IGameplayActions> m_GameplayActionsCallbackInterfaces;

	private readonly InputAction m_Gameplay_Position;

	private readonly InputAction m_Gameplay_Press;

	private readonly InputAction m_Gameplay_Delta;

	private readonly InputAction m_Gameplay_Pause;

	private readonly InputAction m_Gameplay_UpgradeBoard;

	private readonly InputAction m_Gameplay_Back;

	private readonly InputAction m_Gameplay_PreviousTab;

	private readonly InputAction m_Gameplay_NextTab;

	private readonly InputAction m_Gameplay_DebugMenu;

	private int m_KeyboardMouseSchemeIndex;

	private int m_GamepadSchemeIndex;

	private int m_TouchSchemeIndex;

	private int m_JoystickSchemeIndex;

	private int m_XRSchemeIndex;

	public InputActionAsset asset => asset__BackingField;

	public InputBinding? bindingMask
	{
		get
		{
			//IL_0010: Expected Obj, but got I
			//IL_00af: Expected VT, but got Obj
			//IL_0045: Expected Obj, but got I
			//IL_0057: Expected Obj, but got I
			//IL_0069: Expected Obj, but got I
			//IL_007b: Expected Obj, but got I
			//IL_008d: Expected Obj, but got I
			//IL_009f: Expected Obj, but got I
			//IL_00a1: Expected VT, but got Obj
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ rdx (Il2CppMethodInfo)+10]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ rdx (Il2CppMethodInfo)+10]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1+38]");
				InputSystemActions inputSystemActions = (InputSystemActions)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1+48]");
				asset__BackingField = (InputActionAsset)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1+58]");
				m_PlayerActionsCallbackInterfaces = (List<IPlayerActions>)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1+68]");
				m_Player_Look = (InputAction)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1+78]");
				m_Player_Zoom = (InputAction)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1+88]");
				m_Player_Interact = (InputAction)0;
				return (InputBinding?)(object)this;
			}
			NullReferenceException ex = new NullReferenceException();
			return (InputBinding?)(object)ex;
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected VT, but got Unknown
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [value @ rdx (System.Nullable`1<UnityEngine.InputSystem.InputBinding>)+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [value @ rdx (System.Nullable`1<UnityEngine.InputSystem.InputBinding>)+20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [value @ rdx (System.Nullable`1<UnityEngine.InputSystem.InputBinding>)+30]");
			_ = 0;
			object obj = default;
			InputBinding? inputBinding = (InputBinding?)(object)(obj - 104);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [value @ rdx (System.Nullable`1<UnityEngine.InputSystem.InputBinding>)+40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [value @ rdx (System.Nullable`1<UnityEngine.InputSystem.InputBinding>)+50]");
			_ = 0;
			asset__BackingField.bindingMask = inputBinding;
		}
	}

	public unsafe ReadOnlyArray<InputDevice>? devices
	{
		get
		{
			//IL_005c: Expected VT, but got Obj
			//IL_002e: Expected Obj, but got Ref
			//IL_003a: Expected Obj, but got VT
			//IL_004c: Expected Obj, but got I
			//IL_004e: Expected VT, but got Obj
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ rdx (Il2CppMethodInfo)+10]");
			if ((nint)0 != 0)
			{
				object obj = default;
				ReadOnlyArray<InputDevice>? readOnlyArray = ((InputActionAsset)(&obj)).devices;
				InputSystemActions inputSystemActions = (InputSystemActions)readOnlyArray;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v19 @ rax_v2 (System.Nullable`1<UnityEngine.InputSystem.Utilities.ReadOnlyArray`1<UnityEngine.InputSystem.InputDevice>>)+10]");
				asset__BackingField = (InputActionAsset)0;
				return (ReadOnlyArray<InputDevice>?)(object)this;
			}
			NullReferenceException ex = new NullReferenceException();
			return (ReadOnlyArray<InputDevice>?)(object)ex;
		}
		set
		{
			//IL_000f: Expected VT, but got Ref
			object obj = default;
			asset__BackingField.devices = (ReadOnlyArray<InputDevice>?)(object)(&obj);
		}
	}

	public unsafe ReadOnlyArray<InputControlScheme> controlSchemes
	{
		get
		{
			//IL_004a: Expected VT, but got Obj
			//IL_002e: Expected Obj, but got Ref
			//IL_003a: Expected Obj, but got VT
			//IL_003c: Expected VT, but got Obj
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ rdx (Il2CppMethodInfo)+10]");
			if ((nint)0 != 0)
			{
				object obj = default;
				ReadOnlyArray<InputControlScheme> readOnlyArray = ((InputActionAsset)(&obj)).controlSchemes;
				InputSystemActions inputSystemActions = (InputSystemActions)readOnlyArray;
				return (ReadOnlyArray<InputControlScheme>)this;
			}
			NullReferenceException ex = new NullReferenceException();
			return (ReadOnlyArray<InputControlScheme>)ex;
		}
	}

	public IEnumerable<InputBinding> bindings
	{
		get
		{
			if ((object)asset__BackingField != null)
			{
				return asset__BackingField.bindings;
			}
			return (IEnumerable<InputBinding>)new NullReferenceException();
		}
	}

	public PlayerActions Player
	{
		get
		{
			PlayerActions result = default;
			return result;
		}
	}

	public UIActions UI
	{
		get
		{
			UIActions result = default;
			return result;
		}
	}

	public GameplayActions Gameplay
	{
		get
		{
			GameplayActions result = default;
			return result;
		}
	}

	public unsafe InputControlScheme KeyboardMouseScheme
	{
		get
		{
			//IL_00a3: Expected VT, but got Obj
			//IL_0050: Expected Obj, but got Ref
			//IL_0079: Expected native int or pointer, but got VT
			//IL_008b: Expected native int or pointer, but got VT
			if (m_KeyboardMouseSchemeIndex == -1)
			{
				if ((object)asset__BackingField == null)
				{
					goto IL_0095;
				}
				int keyboardMouseSchemeIndex = asset__BackingField.FindControlSchemeIndex("Keyboard&Mouse");
				m_KeyboardMouseSchemeIndex = keyboardMouseSchemeIndex;
			}
			if ((object)asset__BackingField != null)
			{
				object obj = default;
				ReadOnlyArray<InputControlScheme> readOnlyArray = ((InputActionAsset)(&obj)).controlSchemes;
				ReadOnlyArray<InputControlScheme> readOnlyArray2 = default;
				InputControlScheme inputControlScheme = readOnlyArray2.get_Item(m_KeyboardMouseSchemeIndex);
				InputControlScheme inputControlScheme2 = default;
				System.Runtime.CompilerServices.Unsafe.Write(&((InputControlScheme*)(nint)inputControlScheme2)->m_Name, inputControlScheme.m_Name);
				System.Runtime.CompilerServices.Unsafe.Write(&((InputControlScheme*)(nint)inputControlScheme2)->m_DeviceRequirements, inputControlScheme.m_DeviceRequirements);
				return inputControlScheme2;
			}
			goto IL_0095;
			IL_0095:
			NullReferenceException ex = new NullReferenceException();
			return (InputControlScheme)ex;
		}
	}

	public unsafe InputControlScheme GamepadScheme
	{
		get
		{
			//IL_00a3: Expected VT, but got Obj
			//IL_0050: Expected Obj, but got Ref
			//IL_0079: Expected native int or pointer, but got VT
			//IL_008b: Expected native int or pointer, but got VT
			if (m_GamepadSchemeIndex == -1)
			{
				if ((object)asset__BackingField == null)
				{
					goto IL_0095;
				}
				int gamepadSchemeIndex = asset__BackingField.FindControlSchemeIndex("Gamepad");
				m_GamepadSchemeIndex = gamepadSchemeIndex;
			}
			if ((object)asset__BackingField != null)
			{
				object obj = default;
				ReadOnlyArray<InputControlScheme> readOnlyArray = ((InputActionAsset)(&obj)).controlSchemes;
				ReadOnlyArray<InputControlScheme> readOnlyArray2 = default;
				InputControlScheme inputControlScheme = readOnlyArray2.get_Item(m_GamepadSchemeIndex);
				InputControlScheme inputControlScheme2 = default;
				System.Runtime.CompilerServices.Unsafe.Write(&((InputControlScheme*)(nint)inputControlScheme2)->m_Name, inputControlScheme.m_Name);
				System.Runtime.CompilerServices.Unsafe.Write(&((InputControlScheme*)(nint)inputControlScheme2)->m_DeviceRequirements, inputControlScheme.m_DeviceRequirements);
				return inputControlScheme2;
			}
			goto IL_0095;
			IL_0095:
			NullReferenceException ex = new NullReferenceException();
			return (InputControlScheme)ex;
		}
	}

	public unsafe InputControlScheme TouchScheme
	{
		get
		{
			//IL_00a3: Expected VT, but got Obj
			//IL_0050: Expected Obj, but got Ref
			//IL_0079: Expected native int or pointer, but got VT
			//IL_008b: Expected native int or pointer, but got VT
			if (m_TouchSchemeIndex == -1)
			{
				if ((object)asset__BackingField == null)
				{
					goto IL_0095;
				}
				int touchSchemeIndex = asset__BackingField.FindControlSchemeIndex("Touch");
				m_TouchSchemeIndex = touchSchemeIndex;
			}
			if ((object)asset__BackingField != null)
			{
				object obj = default;
				ReadOnlyArray<InputControlScheme> readOnlyArray = ((InputActionAsset)(&obj)).controlSchemes;
				ReadOnlyArray<InputControlScheme> readOnlyArray2 = default;
				InputControlScheme inputControlScheme = readOnlyArray2.get_Item(m_TouchSchemeIndex);
				InputControlScheme inputControlScheme2 = default;
				System.Runtime.CompilerServices.Unsafe.Write(&((InputControlScheme*)(nint)inputControlScheme2)->m_Name, inputControlScheme.m_Name);
				System.Runtime.CompilerServices.Unsafe.Write(&((InputControlScheme*)(nint)inputControlScheme2)->m_DeviceRequirements, inputControlScheme.m_DeviceRequirements);
				return inputControlScheme2;
			}
			goto IL_0095;
			IL_0095:
			NullReferenceException ex = new NullReferenceException();
			return (InputControlScheme)ex;
		}
	}

	public unsafe InputControlScheme JoystickScheme
	{
		get
		{
			//IL_00a3: Expected VT, but got Obj
			//IL_0050: Expected Obj, but got Ref
			//IL_0079: Expected native int or pointer, but got VT
			//IL_008b: Expected native int or pointer, but got VT
			if (m_JoystickSchemeIndex == -1)
			{
				if ((object)asset__BackingField == null)
				{
					goto IL_0095;
				}
				int joystickSchemeIndex = asset__BackingField.FindControlSchemeIndex("Joystick");
				m_JoystickSchemeIndex = joystickSchemeIndex;
			}
			if ((object)asset__BackingField != null)
			{
				object obj = default;
				ReadOnlyArray<InputControlScheme> readOnlyArray = ((InputActionAsset)(&obj)).controlSchemes;
				ReadOnlyArray<InputControlScheme> readOnlyArray2 = default;
				InputControlScheme inputControlScheme = readOnlyArray2.get_Item(m_JoystickSchemeIndex);
				InputControlScheme inputControlScheme2 = default;
				System.Runtime.CompilerServices.Unsafe.Write(&((InputControlScheme*)(nint)inputControlScheme2)->m_Name, inputControlScheme.m_Name);
				System.Runtime.CompilerServices.Unsafe.Write(&((InputControlScheme*)(nint)inputControlScheme2)->m_DeviceRequirements, inputControlScheme.m_DeviceRequirements);
				return inputControlScheme2;
			}
			goto IL_0095;
			IL_0095:
			NullReferenceException ex = new NullReferenceException();
			return (InputControlScheme)ex;
		}
	}

	public unsafe InputControlScheme XRScheme
	{
		get
		{
			//IL_00a3: Expected VT, but got Obj
			//IL_0050: Expected Obj, but got Ref
			//IL_0079: Expected native int or pointer, but got VT
			//IL_008b: Expected native int or pointer, but got VT
			if (m_XRSchemeIndex == -1)
			{
				if ((object)asset__BackingField == null)
				{
					goto IL_0095;
				}
				int xRSchemeIndex = asset__BackingField.FindControlSchemeIndex("XR");
				m_XRSchemeIndex = xRSchemeIndex;
			}
			if ((object)asset__BackingField != null)
			{
				object obj = default;
				ReadOnlyArray<InputControlScheme> readOnlyArray = ((InputActionAsset)(&obj)).controlSchemes;
				ReadOnlyArray<InputControlScheme> readOnlyArray2 = default;
				InputControlScheme inputControlScheme = readOnlyArray2.get_Item(m_XRSchemeIndex);
				InputControlScheme inputControlScheme2 = default;
				System.Runtime.CompilerServices.Unsafe.Write(&((InputControlScheme*)(nint)inputControlScheme2)->m_Name, inputControlScheme.m_Name);
				System.Runtime.CompilerServices.Unsafe.Write(&((InputControlScheme*)(nint)inputControlScheme2)->m_DeviceRequirements, inputControlScheme.m_DeviceRequirements);
				return inputControlScheme2;
			}
			goto IL_0095;
			IL_0095:
			NullReferenceException ex = new NullReferenceException();
			return (InputControlScheme)ex;
		}
	}

	public InputSystemActions()
	{
		//IL_0061: Expected I4, but got I8
		List<IPlayerActions> playerActionsCallbackInterfaces = new List<IPlayerActions>();
		m_PlayerActionsCallbackInterfaces = playerActionsCallbackInterfaces;
		List<IUIActions> uIActionsCallbackInterfaces = new List<IUIActions>();
		m_UIActionsCallbackInterfaces = uIActionsCallbackInterfaces;
		List<IGameplayActions> gameplayActionsCallbackInterfaces = new List<IGameplayActions>();
		m_GameplayActionsCallbackInterfaces = gameplayActionsCallbackInterfaces;
		m_KeyboardMouseSchemeIndex = -1;
		m_TouchSchemeIndex = -1;
		m_XRSchemeIndex = -1;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		InputActionAsset inputActionAsset = InputActionAsset.FromJson("{\r\n    \"version\": 1,\r\n    \"name\": \"InputSystemActions\",\r\n    \"maps\": [\r\n        {\r\n            \"name\": \"Player\",\r\n            \"id\": \"df70fa95-8a34-4494-b137-73ab6b9c7d37\",\r\n            \"actions\": [\r\n                {\r\n                    \"name\": \"Move\",\r\n                    \"type\": \"Value\",\r\n                    \"id\": \"351f2ccd-1f9f-44bf-9bec-d62ac5c5f408\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": true,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Look\",\r\n                    \"type\": \"Value\",\r\n                    \"id\": \"6b444451-8a00-4d00-a97e-f47457f736a8\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": true,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"PrimaryAction\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"6c2ab1b8-8984-453a-af3d-a3c78ae1679a\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Zoom\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"a3b40743-852b-470f-bbe9-02bd6e349907\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Drop\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"f7c532f1-a2be-4d83-bd7e-66eae6ada228\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Interact\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"852140f2-7766-474d-8707-702459ba45f3\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"Hold\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Crouch\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"27c5f898-bc57-4ee1-8800-db469aca5fe3\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Jump\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"f1ba0d36-48eb-4cd5-b651-1c94a6531f70\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Previous\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"2776c80d-3c14-4091-8c56-d04ced07a2b0\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Next\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"b7230bb6-fc9b-4f52-8b25-f5e19cb2c2ba\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Sprint\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"641cd816-40e6-41b4-8c3d-04687c349290\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                }\r\n            ],\r\n            \"bindings\": [\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"978bfe49-cc26-4a3d-ab7b-7d7a29327403\",\r\n                    \"path\": \"<Gamepad>/leftStick\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"WASD\",\r\n                    \"id\": \"00ca640b-d935-4593-8157-c05846ea39b3\",\r\n                    \"path\": \"Dpad\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": true,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"e2062cb9-1b15-46a2-838c-2f8d72a0bdd9\",\r\n                    \"path\": \"<Keyboard>/w\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"8180e8bd-4097-4f4e-ab88-4523101a6ce9\",\r\n                    \"path\": \"<Keyboard>/upArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"320bffee-a40b-4347-ac70-c210eb8bc73a\",\r\n                    \"path\": \"<Keyboard>/s\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"1c5327b5-f71c-4f60-99c7-4e737386f1d1\",\r\n                    \"path\": \"<Keyboard>/downArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"d2581a9b-1d11-4566-b27d-b92aff5fabbc\",\r\n                    \"path\": \"<Keyboard>/a\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"2e46982e-44cc-431b-9f0b-c11910bf467a\",\r\n                    \"path\": \"<Keyboard>/leftArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"fcfe95b8-67b9-4526-84b5-5d0bc98d6400\",\r\n                    \"path\": \"<Keyboard>/d\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"77bff152-3580-4b21-b6de-dcd0c7e41164\",\r\n                    \"path\": \"<Keyboard>/rightArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"1635d3fe-58b6-4ba9-a4e2-f4b964f6b5c8\",\r\n                    \"path\": \"<XRController>/{Primary2DAxis}\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"XR\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"3ea4d645-4504-4529-b061-ab81934c3752\",\r\n                    \"path\": \"<Joystick>/stick\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Joystick\",\r\n                    \"action\": \"Move\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"c1f7a91b-d0fd-4a62-997e-7fb9b69bf235\",\r\n                    \"path\": \"<Gamepad>/rightStick\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Look\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"8c8e490b-c610-4785-884f-f04217b23ca4\",\r\n                    \"path\": \"<Pointer>/delta\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse;Touch\",\r\n                    \"action\": \"Look\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"3e5f5442-8668-4b27-a940-df99bad7e831\",\r\n                    \"path\": \"<Joystick>/{Hatswitch}\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Joystick\",\r\n                    \"action\": \"Look\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"143bb1cd-cc10-4eca-a2f0-a3664166fe91\",\r\n                    \"path\": \"<Gamepad>/rightTrigger\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"PrimaryAction\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"05f6913d-c316-48b2-a6bb-e225f14c7960\",\r\n                    \"path\": \"<Mouse>/leftButton\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"PrimaryAction\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"886e731e-7071-4ae4-95c0-e61739dad6fd\",\r\n                    \"path\": \"<Touchscreen>/primaryTouch/tap\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Touch\",\r\n                    \"action\": \"PrimaryAction\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"ee3d0cd2-254e-47a7-a8cb-bc94d9658c54\",\r\n                    \"path\": \"<Joystick>/trigger\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Joystick\",\r\n                    \"action\": \"PrimaryAction\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"8255d333-5683-4943-a58a-ccb207ff1dce\",\r\n                    \"path\": \"<XRController>/{PrimaryAction}\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"XR\",\r\n                    \"action\": \"PrimaryAction\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"b3c1c7f0-bd20-4ee7-a0f1-899b24bca6d7\",\r\n                    \"path\": \"<Keyboard>/enter\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"PrimaryAction\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"9e0ab97f-52db-47ea-81b0-ec597bf61b3e\",\r\n                    \"path\": \"<Mouse>/rightButton\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Zoom\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"ef17a228-f7f2-44d1-bf36-858697deacfe\",\r\n                    \"path\": \"<Keyboard>/r\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Drop\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"4cac2b78-3b1f-41c7-847a-3f6fe2d10c7c\",\r\n                    \"path\": \"<Gamepad>/buttonEast\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Drop\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"cbac6039-9c09-46a1-b5f2-4e5124ccb5ed\",\r\n                    \"path\": \"<Keyboard>/2\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Next\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"e15ca19d-e649-4852-97d5-7fe8ccc44e94\",\r\n                    \"path\": \"<Gamepad>/dpad/right\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Next\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"f2e9ba44-c423-42a7-ad56-f20975884794\",\r\n                    \"path\": \"<Keyboard>/leftShift\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Sprint\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"8cbb2f4b-a784-49cc-8d5e-c010b8c7f4e6\",\r\n                    \"path\": \"<Gamepad>/leftStickPress\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Sprint\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"d8bf24bf-3f2f-4160-a97c-38ec1eb520ba\",\r\n                    \"path\": \"<XRController>/trigger\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"XR\",\r\n                    \"action\": \"Sprint\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"eb40bb66-4559-4dfa-9a2f-820438abb426\",\r\n                    \"path\": \"<Keyboard>/space\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Jump\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"daba33a1-ad0c-4742-a909-43ad1cdfbeb6\",\r\n                    \"path\": \"<Gamepad>/buttonSouth\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Jump\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"603f3daf-40bd-4854-8724-93e8017f59e3\",\r\n                    \"path\": \"<XRController>/secondaryButton\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"XR\",\r\n                    \"action\": \"Jump\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"1534dc16-a6aa-499d-9c3a-22b47347b52a\",\r\n                    \"path\": \"<Keyboard>/1\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Previous\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"25060bbd-a3a6-476e-8fba-45ae484aad05\",\r\n                    \"path\": \"<Gamepad>/dpad/left\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Previous\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"1c04ea5f-b012-41d1-a6f7-02e963b52893\",\r\n                    \"path\": \"<Keyboard>/e\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Interact\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"b3f66d0b-7751-423f-908b-a11c5bd95930\",\r\n                    \"path\": \"<Gamepad>/buttonNorth\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Interact\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"36e52cba-0905-478e-a818-f4bfcb9f3b9a\",\r\n                    \"path\": \"<Keyboard>/c\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Crouch\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"fab8446a-6e18-42ba-b5d5-16d6240e4d59\",\r\n                    \"path\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Jump\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"1a11cc86-6572-435c-b1fd-d9efa330605a\",\r\n                    \"path\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Sprint\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"3054927b-6ea2-46d5-b14d-236844b0da7a\",\r\n                    \"path\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Zoom\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"88856564-0a5a-4b01-a2da-aeccb2fe22b6\",\r\n                    \"path\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Drop\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"80bac984-aa5a-4487-a30b-72374d3466b4\",\r\n                    \"path\": \"<Gamepad>/leftTrigger\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Zoom\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"UI\",\r\n            \"id\": \"272f6d14-89ba-496f-b7ff-215263d3219f\",\r\n            \"actions\": [\r\n                {\r\n                    \"name\": \"Navigate\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"c95b2375-e6d9-4b88-9c4c-c5e76515df4b\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Submit\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"7607c7b6-cd76-4816-beef-bd0341cfe950\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Cancel\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"15cef263-9014-4fd5-94d9-4e4a6234a6ef\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Point\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"32b35790-4ed0-4e9a-aa41-69ac6d629449\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": true,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Click\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"3c7022bf-7922-4f7c-a998-c437916075ad\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": true,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"RightClick\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"44b200b1-1557-4083-816c-b22cbdf77ddf\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"MiddleClick\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"dad70c86-b58c-4b17-88ad-f5e53adf419e\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"ScrollWheel\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"0489e84a-4833-4c40-bfae-cea84b696689\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"TrackedDevicePosition\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"24908448-c609-4bc3-a128-ea258674378a\",\r\n                    \"expectedControlType\": \"Vector3\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"TrackedDeviceOrientation\",\r\n                    \"type\": \"PassThrough\",\r\n                    \"id\": \"9caa3d8a-6b2f-4e8e-8bad-6ede561bd9be\",\r\n                    \"expectedControlType\": \"Quaternion\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                }\r\n            ],\r\n            \"bindings\": [\r\n                {\r\n                    \"name\": \"Gamepad\",\r\n                    \"id\": \"809f371f-c5e2-4e7a-83a1-d867598f40dd\",\r\n                    \"path\": \"2DVector\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": true,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"14a5d6e8-4aaf-4119-a9ef-34b8c2c548bf\",\r\n                    \"path\": \"<Gamepad>/leftStick/up\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"9144cbe6-05e1-4687-a6d7-24f99d23dd81\",\r\n                    \"path\": \"<Gamepad>/rightStick/up\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"2db08d65-c5fb-421b-983f-c71163608d67\",\r\n                    \"path\": \"<Gamepad>/leftStick/down\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"58748904-2ea9-4a80-8579-b500e6a76df8\",\r\n                    \"path\": \"<Gamepad>/rightStick/down\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"8ba04515-75aa-45de-966d-393d9bbd1c14\",\r\n                    \"path\": \"<Gamepad>/leftStick/left\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"712e721c-bdfb-4b23-a86c-a0d9fcfea921\",\r\n                    \"path\": \"<Gamepad>/rightStick/left\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"fcd248ae-a788-4676-a12e-f4d81205600b\",\r\n                    \"path\": \"<Gamepad>/leftStick/right\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"1f04d9bc-c50b-41a1-bfcc-afb75475ec20\",\r\n                    \"path\": \"<Gamepad>/rightStick/right\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"fb8277d4-c5cd-4663-9dc7-ee3f0b506d90\",\r\n                    \"path\": \"<Gamepad>/dpad\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Gamepad\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"Joystick\",\r\n                    \"id\": \"e25d9774-381c-4a61-b47c-7b6b299ad9f9\",\r\n                    \"path\": \"2DVector\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": true,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"3db53b26-6601-41be-9887-63ac74e79d19\",\r\n                    \"path\": \"<Joystick>/stick/up\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Joystick\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"0cb3e13e-3d90-4178-8ae6-d9c5501d653f\",\r\n                    \"path\": \"<Joystick>/stick/down\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Joystick\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"0392d399-f6dd-4c82-8062-c1e9c0d34835\",\r\n                    \"path\": \"<Joystick>/stick/left\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Joystick\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"942a66d9-d42f-43d6-8d70-ecb4ba5363bc\",\r\n                    \"path\": \"<Joystick>/stick/right\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Joystick\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"Keyboard\",\r\n                    \"id\": \"ff527021-f211-4c02-933e-5976594c46ed\",\r\n                    \"path\": \"2DVector\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": true,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"563fbfdd-0f09-408d-aa75-8642c4f08ef0\",\r\n                    \"path\": \"<Keyboard>/w\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"up\",\r\n                    \"id\": \"eb480147-c587-4a33-85ed-eb0ab9942c43\",\r\n                    \"path\": \"<Keyboard>/upArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"2bf42165-60bc-42ca-8072-8c13ab40239b\",\r\n                    \"path\": \"<Keyboard>/s\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"down\",\r\n                    \"id\": \"85d264ad-e0a0-4565-b7ff-1a37edde51ac\",\r\n                    \"path\": \"<Keyboard>/downArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"74214943-c580-44e4-98eb-ad7eebe17902\",\r\n                    \"path\": \"<Keyboard>/a\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"left\",\r\n                    \"id\": \"cea9b045-a000-445b-95b8-0c171af70a3b\",\r\n                    \"path\": \"<Keyboard>/leftArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"8607c725-d935-4808-84b1-8354e29bab63\",\r\n                    \"path\": \"<Keyboard>/d\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"right\",\r\n                    \"id\": \"4cda81dc-9edd-4e03-9d7c-a71a14345d0b\",\r\n                    \"path\": \"<Keyboard>/rightArrow\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Navigate\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"9e92bb26-7e3b-4ec4-b06b-3c8f8e498ddc\",\r\n                    \"path\": \"*/{Submit}\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse;Gamepad;Touch;Joystick;XR\",\r\n                    \"action\": \"Submit\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"82627dcc-3b13-4ba9-841d-e4b746d6553e\",\r\n                    \"path\": \"*/{Cancel}\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse;Gamepad;Touch;Joystick;XR\",\r\n                    \"action\": \"Cancel\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"c52c8e0b-8179-41d3-b8a1-d149033bbe86\",\r\n                    \"path\": \"<Mouse>/position\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Point\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"e1394cbc-336e-44ce-9ea8-6007ed6193f7\",\r\n                    \"path\": \"<Pen>/position\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Point\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"5693e57a-238a-46ed-b5ae-e64e6e574302\",\r\n                    \"path\": \"<Touchscreen>/touch*/position\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Touch\",\r\n                    \"action\": \"Point\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"4faf7dc9-b979-4210-aa8c-e808e1ef89f5\",\r\n                    \"path\": \"<Mouse>/leftButton\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Click\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"8d66d5ba-88d7-48e6-b1cd-198bbfef7ace\",\r\n                    \"path\": \"<Pen>/tip\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"Click\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"47c2a644-3ebc-4dae-a106-589b7ca75b59\",\r\n                    \"path\": \"<Touchscreen>/touch*/press\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Touch\",\r\n                    \"action\": \"Click\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"bb9e6b34-44bf-4381-ac63-5aa15d19f677\",\r\n                    \"path\": \"<XRController>/trigger\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"XR\",\r\n                    \"action\": \"Click\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"38c99815-14ea-4617-8627-164d27641299\",\r\n                    \"path\": \"<Mouse>/scroll\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \";Keyboard&Mouse\",\r\n                    \"action\": \"ScrollWheel\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"4c191405-5738-4d4b-a523-c6a301dbf754\",\r\n                    \"path\": \"<Mouse>/rightButton\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"RightClick\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"24066f69-da47-44f3-a07e-0015fb02eb2e\",\r\n                    \"path\": \"<Mouse>/middleButton\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"MiddleClick\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"7236c0d9-6ca3-47cf-a6ee-a97f5b59ea77\",\r\n                    \"path\": \"<XRController>/devicePosition\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"XR\",\r\n                    \"action\": \"TrackedDevicePosition\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"23e01e3a-f935-4948-8d8b-9bcac77714fb\",\r\n                    \"path\": \"<XRController>/deviceRotation\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"XR\",\r\n                    \"action\": \"TrackedDeviceOrientation\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"Gameplay\",\r\n            \"id\": \"a1000000-0000-4000-8000-000000000001\",\r\n            \"actions\": [\r\n                {\r\n                    \"name\": \"Position\",\r\n                    \"type\": \"Value\",\r\n                    \"id\": \"a1000000-0000-4000-8000-000000000002\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": true,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Press\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"a1000000-0000-4000-8000-000000000003\",\r\n                    \"expectedControlType\": \"Button\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Delta\",\r\n                    \"type\": \"Value\",\r\n                    \"id\": \"a1000000-0000-4000-8000-000000000004\",\r\n                    \"expectedControlType\": \"Vector2\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": true,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Pause\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"8e6325f1-28ce-4b24-9889-2fa4bc258163\",\r\n                    \"expectedControlType\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"UpgradeBoard\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"8777d090-eb1a-4e3b-b3ea-ab191b8b4074\",\r\n                    \"expectedControlType\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"Back\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"fa499f6e-4707-4c77-99e1-cde98f107d74\",\r\n                    \"expectedControlType\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"PreviousTab\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"f44dc94d-f3fd-4067-a224-fe36e81c56fa\",\r\n                    \"expectedControlType\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"NextTab\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"edd7f6fc-9027-43ca-b55d-0734f9cb7b7c\",\r\n                    \"expectedControlType\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                },\r\n                {\r\n                    \"name\": \"DebugMenu\",\r\n                    \"type\": \"Button\",\r\n                    \"id\": \"c75c0ab2-d8e1-4e9b-9bcf-0914544af8d4\",\r\n                    \"expectedControlType\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"initialStateCheck\": false,\r\n                    \"priority\": 0\r\n                }\r\n            ],\r\n            \"bindings\": [\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"a1000000-0000-4000-8000-000000000005\",\r\n                    \"path\": \"<Pointer>/position\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Position\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"a1000000-0000-4000-8000-000000000006\",\r\n                    \"path\": \"<Pointer>/press\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Press\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"a1000000-0000-4000-8000-000000000007\",\r\n                    \"path\": \"<Pointer>/delta\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"Delta\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"8d38be51-a4c7-4ede-90e7-4be6265249f2\",\r\n                    \"path\": \"<Keyboard>/escape\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"Pause\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"4b9e2818-4b3e-4922-8714-7cd10b8b2463\",\r\n                    \"path\": \"<Keyboard>/tab\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"UpgradeBoard\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"44541903-adf6-4bd5-9aa4-efef58b093e7\",\r\n                    \"path\": \"\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"UpgradeBoard\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"5aee77ab-3c31-4ec1-9f77-fbd5beaede1e\",\r\n                    \"path\": \"<Gamepad>/start\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Pause\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"fbd21c15-d494-4d0c-9df2-07ac7cd5d9a4\",\r\n                    \"path\": \"<Gamepad>/select\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"UpgradeBoard\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"be804f14-c5fd-4d59-9806-3ed034cd7f82\",\r\n                    \"path\": \"<Gamepad>/buttonEast\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"Back\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"79d4bc2a-b415-4eda-8f4a-27c930e415b6\",\r\n                    \"path\": \"<Gamepad>/leftShoulder\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"PreviousTab\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"\",\r\n                    \"id\": \"a091d4b4-169f-4df6-b627-39dea45606dc\",\r\n                    \"path\": \"<Gamepad>/rightShoulder\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Gamepad\",\r\n                    \"action\": \"NextTab\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"Q+F+J\",\r\n                    \"id\": \"537c38de-5de5-4616-86b8-cd1593791dbb\",\r\n                    \"path\": \"ButtonWithTwoModifiers(modifiersOrder=2)\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"\",\r\n                    \"action\": \"DebugMenu\",\r\n                    \"isComposite\": true,\r\n                    \"isPartOfComposite\": false\r\n                },\r\n                {\r\n                    \"name\": \"modifier1\",\r\n                    \"id\": \"a9aaa120-72be-4a52-9691-d77e3d25440d\",\r\n                    \"path\": \"<Keyboard>/q\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"DebugMenu\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"modifier2\",\r\n                    \"id\": \"6d74f03c-57fb-43ad-8bde-85f7add5d5ee\",\r\n                    \"path\": \"<Keyboard>/f\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"DebugMenu\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                },\r\n                {\r\n                    \"name\": \"button\",\r\n                    \"id\": \"5f21e49b-b018-446e-ac9a-90b3c7400b53\",\r\n                    \"path\": \"<Keyboard>/j\",\r\n                    \"interactions\": \"\",\r\n                    \"processors\": \"\",\r\n                    \"groups\": \"Keyboard&Mouse\",\r\n                    \"action\": \"DebugMenu\",\r\n                    \"isComposite\": false,\r\n                    \"isPartOfComposite\": true\r\n                }\r\n            ]\r\n        }\r\n    ],\r\n    \"controlSchemes\": [\r\n        {\r\n            \"name\": \"Keyboard&Mouse\",\r\n            \"bindingGroup\": \"Keyboard&Mouse\",\r\n            \"devices\": [\r\n                {\r\n                    \"devicePath\": \"<Keyboard>\",\r\n                    \"isOptional\": false,\r\n                    \"isOR\": false\r\n                },\r\n                {\r\n                    \"devicePath\": \"<Mouse>\",\r\n                    \"isOptional\": false,\r\n                    \"isOR\": false\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"Gamepad\",\r\n            \"bindingGroup\": \"Gamepad\",\r\n            \"devices\": [\r\n                {\r\n                    \"devicePath\": \"<Gamepad>\",\r\n                    \"isOptional\": false,\r\n                    \"isOR\": false\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"Touch\",\r\n            \"bindingGroup\": \"Touch\",\r\n            \"devices\": [\r\n                {\r\n                    \"devicePath\": \"<Touchscreen>\",\r\n                    \"isOptional\": false,\r\n                    \"isOR\": false\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"Joystick\",\r\n            \"bindingGroup\": \"Joystick\",\r\n            \"devices\": [\r\n                {\r\n                    \"devicePath\": \"<Joystick>\",\r\n                    \"isOptional\": false,\r\n                    \"isOR\": false\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"XR\",\r\n            \"bindingGroup\": \"XR\",\r\n            \"devices\": [\r\n                {\r\n                    \"devicePath\": \"<XRController>\",\r\n                    \"isOptional\": false,\r\n                    \"isOR\": false\r\n                }\r\n            ]\r\n        }\r\n    ]\r\n}");
		asset__BackingField = inputActionAsset;
		InputActionMap player = asset__BackingField.FindActionMap("Player", throwIfNotFound: true);
		m_Player = player;
		InputAction player_Move = m_Player.FindAction("Move", throwIfNotFound: true);
		m_Player_Move = player_Move;
		InputAction player_Look = m_Player.FindAction("Look", throwIfNotFound: true);
		m_Player_Look = player_Look;
		InputAction player_PrimaryAction = m_Player.FindAction("PrimaryAction", throwIfNotFound: true);
		m_Player_PrimaryAction = player_PrimaryAction;
		InputAction player_Zoom = m_Player.FindAction("Zoom", throwIfNotFound: true);
		m_Player_Zoom = player_Zoom;
		InputAction player_Drop = m_Player.FindAction("Drop", throwIfNotFound: true);
		m_Player_Drop = player_Drop;
		InputAction player_Interact = m_Player.FindAction("Interact", throwIfNotFound: true);
		m_Player_Interact = player_Interact;
		InputAction player_Crouch = m_Player.FindAction("Crouch", throwIfNotFound: true);
		m_Player_Crouch = player_Crouch;
		InputAction player_Jump = m_Player.FindAction("Jump", throwIfNotFound: true);
		m_Player_Jump = player_Jump;
		InputAction player_Previous = m_Player.FindAction("Previous", throwIfNotFound: true);
		m_Player_Previous = player_Previous;
		InputAction player_Next = m_Player.FindAction("Next", throwIfNotFound: true);
		m_Player_Next = player_Next;
		InputAction player_Sprint = m_Player.FindAction("Sprint", throwIfNotFound: true);
		m_Player_Sprint = player_Sprint;
		InputActionMap uI = asset__BackingField.FindActionMap("UI", throwIfNotFound: true);
		m_UI = uI;
		InputAction uI_Navigate = m_UI.FindAction("Navigate", throwIfNotFound: true);
		m_UI_Navigate = uI_Navigate;
		InputAction uI_Submit = m_UI.FindAction("Submit", throwIfNotFound: true);
		m_UI_Submit = uI_Submit;
		InputAction uI_Cancel = m_UI.FindAction("Cancel", throwIfNotFound: true);
		m_UI_Cancel = uI_Cancel;
		InputAction uI_Point = m_UI.FindAction("Point", throwIfNotFound: true);
		m_UI_Point = uI_Point;
		InputAction uI_Click = m_UI.FindAction("Click", throwIfNotFound: true);
		m_UI_Click = uI_Click;
		InputAction uI_RightClick = m_UI.FindAction("RightClick", throwIfNotFound: true);
		m_UI_RightClick = uI_RightClick;
		InputAction uI_MiddleClick = m_UI.FindAction("MiddleClick", throwIfNotFound: true);
		m_UI_MiddleClick = uI_MiddleClick;
		InputAction uI_ScrollWheel = m_UI.FindAction("ScrollWheel", throwIfNotFound: true);
		m_UI_ScrollWheel = uI_ScrollWheel;
		InputAction uI_TrackedDevicePosition = m_UI.FindAction("TrackedDevicePosition", throwIfNotFound: true);
		m_UI_TrackedDevicePosition = uI_TrackedDevicePosition;
		InputAction uI_TrackedDeviceOrientation = m_UI.FindAction("TrackedDeviceOrientation", throwIfNotFound: true);
		m_UI_TrackedDeviceOrientation = uI_TrackedDeviceOrientation;
		InputActionMap gameplay = asset__BackingField.FindActionMap("Gameplay", throwIfNotFound: true);
		m_Gameplay = gameplay;
		InputAction gameplay_Position = m_Gameplay.FindAction("Position", throwIfNotFound: true);
		m_Gameplay_Position = gameplay_Position;
		InputAction gameplay_Press = m_Gameplay.FindAction("Press", throwIfNotFound: true);
		m_Gameplay_Press = gameplay_Press;
		InputAction gameplay_Delta = m_Gameplay.FindAction("Delta", throwIfNotFound: true);
		m_Gameplay_Delta = gameplay_Delta;
		InputAction gameplay_Pause = m_Gameplay.FindAction("Pause", throwIfNotFound: true);
		m_Gameplay_Pause = gameplay_Pause;
		InputAction gameplay_UpgradeBoard = m_Gameplay.FindAction("UpgradeBoard", throwIfNotFound: true);
		m_Gameplay_UpgradeBoard = gameplay_UpgradeBoard;
		InputAction gameplay_Back = m_Gameplay.FindAction("Back", throwIfNotFound: true);
		m_Gameplay_Back = gameplay_Back;
		InputAction gameplay_PreviousTab = m_Gameplay.FindAction("PreviousTab", throwIfNotFound: true);
		m_Gameplay_PreviousTab = gameplay_PreviousTab;
		InputAction gameplay_NextTab = m_Gameplay.FindAction("NextTab", throwIfNotFound: true);
		m_Gameplay_NextTab = gameplay_NextTab;
		InputAction gameplay_DebugMenu = m_Gameplay.FindAction("DebugMenu", throwIfNotFound: true);
		m_Gameplay_DebugMenu = gameplay_DebugMenu;
	}

	~InputSystemActions()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	public void Dispose()
	{
		UnityEngine.Object.Destroy(asset__BackingField);
	}

	public bool Contains(InputAction action)
	{
		//IL_0045: Expected I4, but got Obj
		if ((object)asset__BackingField != null)
		{
			return asset__BackingField.Contains(action);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public IEnumerator<InputAction> GetEnumerator()
	{
		if ((object)asset__BackingField != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1824BDE40");
			IEnumerator<InputAction> result = default;
			return result;
		}
		return (IEnumerator<InputAction>)new NullReferenceException();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		if ((object)asset__BackingField != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1824BDE40");
			IEnumerator result = default;
			return result;
		}
		return (IEnumerator)new NullReferenceException();
	}

	public void Enable()
	{
		asset__BackingField.Enable();
	}

	public void Disable()
	{
		asset__BackingField.Disable();
	}

	public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
	{
		if ((object)asset__BackingField != null)
		{
			return asset__BackingField.FindAction(actionNameOrId, throwIfNotFound);
		}
		return (InputAction)(object)new NullReferenceException();
	}

	public int FindBinding(InputBinding bindingMask, out InputAction action)
	{
		//IL_0093: Expected I4, but got Obj
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected VT, but got Unknown
		if ((object)asset__BackingField != null)
		{
			_ = bindingMask.m_Name;
			_ = bindingMask.m_Path;
			_ = bindingMask.m_Processors;
			_ = bindingMask.m_Action;
			object obj = default;
			InputBinding mask = (InputBinding)(obj - 104);
			_ = bindingMask.m_OverridePath;
			_ = bindingMask.m_OverrideProcessors;
			return asset__BackingField.FindBinding(mask, out action);
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}
}
