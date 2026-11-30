using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.CoroutineRunner;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common;

public class ContentSizeFitterUpdater : MonoBehaviour, IInjectable
{
	private sealed class _003C_003CForceUpdateNextFrame_003Eg__Update_007C8_0_003Ed : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ContentSizeFitterUpdater _003C_003E4__this;

		private int _003Ci_003E5__2;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003C_003CForceUpdateNextFrame_003Eg__Update_007C8_0_003Ed(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			//IL_0031: Expected I4, but got I8
			//IL_007d: Expected I4, but got I8
			//IL_0207: Expected I4, but got Obj
			//IL_025e: Expected Obj, but got I4
			//IL_0267: Expected Obj, but got I4
			//IL_0270: Expected Obj, but got I4
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Expected Obj, but got Unknown
			//IL_015d: Expected Obj, but got I4
			//IL_0120: Expected Obj, but got I4
			if (_003C_003E1__state == 0)
			{
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = _003C_003E1__state;
				goto IL_0207;
			}
			if (_003C_003E1__state != 1)
			{
				goto IL_01eb;
			}
			ContentSizeFitterUpdater contentSizeFitterUpdater = _003C_003E4__this;
			_003C_003E1__state = -1;
			if ((object)_003C_003E4__this != null)
			{
				_003C_003E4__this.Initialize();
				List<RectTransform> rectTransforms = contentSizeFitterUpdater.rectTransforms;
				bool flag = contentSizeFitterUpdater.rectTransforms == null;
				object obj = 0;
				object obj2 = 0;
				object obj3 = 0;
				if (!flag)
				{
					RectTransform rect = default;
					RectTransform layoutRoot = default;
					while ((nint)obj3 < rectTransforms._size)
					{
						if (contentSizeFitterUpdater.rectTransforms != null)
						{
							if (!contentSizeFitterUpdater.forceUpdate)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
								if (obj == null)
								{
									obj = 1;
								}
								LayoutRebuilder.MarkLayoutForRebuild(rect);
							}
							else
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
								if (obj == null)
								{
									obj = 1;
								}
								LayoutRebuilder.ForceRebuildLayoutImmediate(layoutRoot);
							}
							rectTransforms = contentSizeFitterUpdater.rectTransforms;
							obj2++;
							if (contentSizeFitterUpdater.rectTransforms != null)
							{
								obj3 = obj2;
								continue;
							}
						}
						goto IL_01f9;
					}
					int num = _003Ci_003E5__2 + 1;
					_003Ci_003E5__2 = num;
					goto IL_0207;
				}
			}
			goto IL_01f9;
			IL_01f9:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_0207:
			if (_003Ci_003E5__2 < 8)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_01eb;
			IL_01eb:
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
			NotSupportedException ex = new NotSupportedException();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
			throw ex;
		}
	}

	private bool forceUpdate;

	private ICoroutineRunner coroutineRunner;

	private readonly List<RectTransform> rectTransforms;

	private bool isInitialized;

	private void Construct(ICoroutineRunner coroutineRunner)
	{
		this.coroutineRunner = coroutineRunner;
	}

	private void Awake()
	{
		Initialize();
	}

	private void Initialize()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_0036: Expected Obj, but got I4
		//IL_003f: Expected Obj, but got I4
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected Obj, but got Unknown
		if (isInitialized)
		{
			return;
		}
		isInitialized = true;
		ContentSizeFitter[] componentsInChildren = GetComponentsInChildren<ContentSizeFitter>();
		object obj = componentsInChildren + 32;
		object obj2 = 0;
		object obj3 = 0;
		int num = default;
		while ((nint)obj3 < componentsInChildren.Length)
		{
			List<System.__Canon> list = (List<System.__Canon>)(object)rectTransforms;
			RectTransform component = ((Component)obj).GetComponent<RectTransform>();
			int version = list._version + 1;
			list._version = version;
			System.__Canon[] items = list._items;
			if (list._size >= items.Length)
			{
				list.AddWithResize((System.__Canon)(object)component);
				obj2++;
				obj += 8;
				obj3 = obj2;
			}
			else
			{
				int size = list._size + 1;
				list._size = size;
				items[num] = (System.__Canon)(object)component;
				obj2++;
				obj += 8;
				obj3 = obj2;
			}
		}
	}

	public void ForceUpdate()
	{
		//IL_0109: Expected Obj, but got I4
		//IL_0112: Expected Obj, but got I4
		//IL_011b: Expected Obj, but got I4
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00c0: Expected Obj, but got I4
		//IL_0083: Expected Obj, but got I4
		Initialize();
		List<RectTransform> list = rectTransforms;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		RectTransform rect = default;
		RectTransform layoutRoot = default;
		while ((nint)obj3 < list._size)
		{
			if (!forceUpdate)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				if (obj == null)
				{
					obj = 1;
				}
				LayoutRebuilder.MarkLayoutForRebuild(rect);
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				if (obj == null)
				{
					obj = 1;
				}
				LayoutRebuilder.ForceRebuildLayoutImmediate(layoutRoot);
			}
			list = rectTransforms;
			obj2++;
			obj3 = obj2;
		}
	}

	public void ForceUpdateNextFrame()
	{
		//IL_000d: Expected I, but got Obj
		//IL_00ac: Expected Obj, but got I
		//IL_0045: Expected Obj, but got I
		//IL_00c3: Expected Obj, but got I4
		//IL_00d9: Expected Obj, but got I
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected Obj, but got Unknown
		//IL_0115: Expected Obj, but got I4
		ICoroutineRunner coroutineRunner = this.coroutineRunner;
		_003C_003CForceUpdateNextFrame_003Eg__Update_007C8_0_003Ed obj = new _003C_003CForceUpdateNextFrame_003Eg__Update_007C8_0_003Ed(0);
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = 0;
		nint num = (nint)coroutineRunner;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r9_v1 (Il2CppClass<GameScripts.Services.CoroutineRunner.ICoroutineRunner>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r9_v1 (Il2CppClass<GameScripts.Services.CoroutineRunner.ICoroutineRunner>)+90]");
		object obj2 = 0;
		int num2 = 0;
		while (true)
		{
			object obj3 = num2 + num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r8_v5+v88 @ rax_v12*8]");
			if (0 == (nint)typeof(ICoroutineRunner))
			{
				break;
			}
			num2++;
			int num3 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r9_v1 (Il2CppClass<GameScripts.Services.CoroutineRunner.ICoroutineRunner>)+126]");
			if ((nint)num3 < (nint)0)
			{
				continue;
			}
			goto IL_0085;
		}
		goto IL_00b6;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		object obj5 = default;
		object obj4 = obj5;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v141 @ rax_v7+8]");
		object obj6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v156 @ r9_v2 (should have been resolved before IL gen)");
		goto IL_00b6;
		IL_00b6:
		object obj7 = num2 + num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r8_v5+8+v144 @ rcx_v11*8]");
		object obj8 = (nint)0 + (nint)19;
		object obj9 = obj8 << 4;
		obj5 = obj9 + num;
		goto IL_0094;
	}

	public ContentSizeFitterUpdater()
	{
		List<RectTransform> list = new List<RectTransform>();
		rectTransforms = list;
		base._002Ector();
	}

	private IEnumerator _003CForceUpdateNextFrame_003Eg__Update_007C8_0()
	{
		_003C_003CForceUpdateNextFrame_003Eg__Update_007C8_0_003Ed obj = new _003C_003CForceUpdateNextFrame_003Eg__Update_007C8_0_003Ed(0);
		obj._003C_003E1__state = 0;
		obj._003C_003E4__this = this;
		return obj;
	}
}
