using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class GradientTools
{
	private sealed class _003CDoAlphaAllKeysCor_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LineRenderer line;

		public float time;

		public float alpha;

		private Gradient _003Cgradient_003E5__2;

		private GradientAlphaKey[] _003CalphaKeys_003E5__3;

		private List<GradientAlphaKey> _003CfromAlphaKeys_003E5__4;

		private float _003CcurrentTime_003E5__5;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CDoAlphaAllKeysCor_003Ed__12(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			//IL_0014: Expected I4, but got I8
			//IL_00b5: Expected I4, but got I8
			//IL_02cf: Expected I, but got Obj
			//IL_03a2: Expected Obj, but got I
			//IL_00f8: Invalid comparison between I4 and F4
			//IL_0118: Expected F4, but got I4
			//IL_0154: Expected Obj, but got I4
			//IL_0196: Invalid comparison between I4 and F4
			//IL_01b6: Expected F4, but got I4
			//IL_03b5: Expected I4, but got Obj
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Expected Obj, but got Unknown
			if (_003C_003E1__state == 0)
			{
				_003C_003E1__state = -1;
				Gradient colorGradient = line.colorGradient;
				_003Cgradient_003E5__2 = colorGradient;
				GradientAlphaKey[] alphaKeys = _003Cgradient_003E5__2.alphaKeys;
				_003CalphaKeys_003E5__3 = alphaKeys;
				List<GradientAlphaKey> list = new List<GradientAlphaKey>(_003CalphaKeys_003E5__3);
				_003CfromAlphaKeys_003E5__4 = list;
				_003CcurrentTime_003E5__5 = 0f;
			}
			else
			{
				if (_003C_003E1__state != 1)
				{
					goto IL_02ec;
				}
				_003C_003E1__state = -1;
			}
			if (!(time < _003CcurrentTime_003E5__5))
			{
				float deltaTime = Time.deltaTime;
				float num = (_003CcurrentTime_003E5__5 = deltaTime + _003CcurrentTime_003E5__5) / time;
				if (0f > num)
				{
					num = 0f;
				}
				else if (num > 1f)
				{
					num = 1f;
				}
				GradientAlphaKey[] array = _003CalphaKeys_003E5__3;
				object obj = 32;
				int num2 = 0;
				int num3 = 0;
				while (true)
				{
					if (num3 < array.Length)
					{
						GradientAlphaKey[] array2 = _003CalphaKeys_003E5__3;
						GradientAlphaKey gradientAlphaKey = _003CfromAlphaKeys_003E5__4.get_Item(num2);
						float num4;
						if (0f > num)
						{
							num4 = 0f;
						}
						else
						{
							num4 = ((!(num > 1f)) ? num : 1f);
						}
						if (num2 >= array2.Length)
						{
							break;
						}
						float num5 = alpha - (float)gradientAlphaKey;
						num2++;
						float num6 = num5 * num4;
						float num7 = num6 + (float)gradientAlphaKey;
						obj += 8;
						array = _003CalphaKeys_003E5__3;
						num3 = num2;
						continue;
					}
					GradientColorKey[] colorKeys = _003Cgradient_003E5__2.colorKeys;
					_003Cgradient_003E5__2.SetKeys(colorKeys, _003CalphaKeys_003E5__3);
					line.colorGradient = _003Cgradient_003E5__2;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (byte)(int)ex != 0;
			}
			nint num8 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v427 @ rax_v8 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj2 = 0;
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)obj2).Remove((System.__Canon)(object)line);
			goto IL_02ec;
			IL_02ec:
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

	private sealed class _003CDoAlphaAllKeysCor_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TrailRenderer trail;

		public float time;

		public float alpha;

		private Gradient _003Cgradient_003E5__2;

		private GradientAlphaKey[] _003CalphaKeys_003E5__3;

		private List<GradientAlphaKey> _003CfromAlphaKeys_003E5__4;

		private float _003CcurrentTime_003E5__5;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CDoAlphaAllKeysCor_003Ed__2(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			//IL_0014: Expected I4, but got I8
			//IL_00b5: Expected I4, but got I8
			//IL_02cf: Expected I, but got Obj
			//IL_03a2: Expected Obj, but got I
			//IL_00f8: Invalid comparison between I4 and F4
			//IL_0118: Expected F4, but got I4
			//IL_0154: Expected Obj, but got I4
			//IL_0196: Invalid comparison between I4 and F4
			//IL_01b6: Expected F4, but got I4
			//IL_03b5: Expected I4, but got Obj
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Expected Obj, but got Unknown
			if (_003C_003E1__state == 0)
			{
				_003C_003E1__state = -1;
				Gradient colorGradient = trail.colorGradient;
				_003Cgradient_003E5__2 = colorGradient;
				GradientAlphaKey[] alphaKeys = _003Cgradient_003E5__2.alphaKeys;
				_003CalphaKeys_003E5__3 = alphaKeys;
				List<GradientAlphaKey> list = new List<GradientAlphaKey>(_003CalphaKeys_003E5__3);
				_003CfromAlphaKeys_003E5__4 = list;
				_003CcurrentTime_003E5__5 = 0f;
			}
			else
			{
				if (_003C_003E1__state != 1)
				{
					goto IL_02ec;
				}
				_003C_003E1__state = -1;
			}
			if (!(time < _003CcurrentTime_003E5__5))
			{
				float deltaTime = Time.deltaTime;
				float num = (_003CcurrentTime_003E5__5 = deltaTime + _003CcurrentTime_003E5__5) / time;
				if (0f > num)
				{
					num = 0f;
				}
				else if (num > 1f)
				{
					num = 1f;
				}
				GradientAlphaKey[] array = _003CalphaKeys_003E5__3;
				object obj = 32;
				int num2 = 0;
				int num3 = 0;
				while (true)
				{
					if (num3 < array.Length)
					{
						GradientAlphaKey[] array2 = _003CalphaKeys_003E5__3;
						GradientAlphaKey gradientAlphaKey = _003CfromAlphaKeys_003E5__4.get_Item(num2);
						float num4;
						if (0f > num)
						{
							num4 = 0f;
						}
						else
						{
							num4 = ((!(num > 1f)) ? num : 1f);
						}
						if (num2 >= array2.Length)
						{
							break;
						}
						float num5 = alpha - (float)gradientAlphaKey;
						num2++;
						float num6 = num5 * num4;
						float num7 = num6 + (float)gradientAlphaKey;
						obj += 8;
						array = _003CalphaKeys_003E5__3;
						num3 = num2;
						continue;
					}
					GradientColorKey[] colorKeys = _003Cgradient_003E5__2.colorKeys;
					_003Cgradient_003E5__2.SetKeys(colorKeys, _003CalphaKeys_003E5__3);
					trail.colorGradient = _003Cgradient_003E5__2;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (byte)(int)ex != 0;
			}
			nint num8 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v427 @ rax_v8 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj2 = 0;
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)obj2).Remove((System.__Canon)(object)trail);
			goto IL_02ec;
			IL_02ec:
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

	private sealed class _003CDoAlphaFor3PointGradientCor_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LineRenderer line;

		public float time;

		public float alpha;

		private Gradient _003Cgradient_003E5__2;

		private GradientAlphaKey[] _003CalphaKeys_003E5__3;

		private float _003CfromAlpha_003E5__4;

		private float _003CcurrentTime_003E5__5;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CDoAlphaFor3PointGradientCor_003Ed__14(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			//IL_0014: Expected I4, but got I8
			//IL_00d9: Expected I4, but got I8
			//IL_02e3: Expected I, but got Obj
			//IL_0397: Expected Obj, but got I
			//IL_011c: Invalid comparison between I4 and F4
			//IL_0336: Expected I4, but got Obj
			//IL_013c: Expected F4, but got I4
			//IL_0098: Expected F4, but got I
			//IL_01b7: Invalid comparison between I4 and F4
			//IL_01c6: Expected F4, but got I4
			if (_003C_003E1__state == 0)
			{
				_003C_003E1__state = -1;
				Gradient colorGradient = line.colorGradient;
				_003Cgradient_003E5__2 = colorGradient;
				GradientAlphaKey[] alphaKeys = _003Cgradient_003E5__2.alphaKeys;
				_003CalphaKeys_003E5__3 = alphaKeys;
				GradientAlphaKey[] array = _003CalphaKeys_003E5__3;
				if (array.Length <= 1)
				{
					goto IL_0328;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ rax_v28 (UnityEngine.GradientAlphaKey[])+28]");
				_003CfromAlpha_003E5__4 = 0f;
				_003CcurrentTime_003E5__5 = 0f;
			}
			else
			{
				if (_003C_003E1__state != 1)
				{
					goto IL_0300;
				}
				_003C_003E1__state = -1;
			}
			if (!(time < _003CcurrentTime_003E5__5))
			{
				float deltaTime = Time.deltaTime;
				float num = (_003CcurrentTime_003E5__5 = deltaTime + _003CcurrentTime_003E5__5) / time;
				float num2;
				if (0f > num)
				{
					num2 = 0f;
				}
				else
				{
					bool flag = !(1f > num);
					num2 = 1f;
					if (!flag)
					{
						num2 = num;
					}
				}
				GradientAlphaKey[] array2 = _003CalphaKeys_003E5__3;
				if (array2.Length > 0)
				{
					_ = 0;
					GradientAlphaKey[] array3 = _003CalphaKeys_003E5__3;
					bool flag2 = 0f > num2;
					float num3 = 0f;
					if (!flag2)
					{
						bool flag3 = !(1f > num2);
						num3 = 1f;
						if (!flag3)
						{
							num3 = num2;
						}
					}
					if (array3.Length > 1)
					{
						float num4 = alpha - _003CfromAlpha_003E5__4;
						float num5 = num4 * num3;
						float num6 = num5 + _003CfromAlpha_003E5__4;
						GradientAlphaKey[] array4 = _003CalphaKeys_003E5__3;
						if (array4.Length > 2)
						{
							_ = 0;
							GradientColorKey[] colorKeys = _003Cgradient_003E5__2.colorKeys;
							_003Cgradient_003E5__2.SetKeys(colorKeys, _003CalphaKeys_003E5__3);
							line.colorGradient = _003Cgradient_003E5__2;
							_003C_003E2__current = null;
							_003C_003E1__state = 1;
							return true;
						}
					}
				}
				goto IL_0328;
			}
			nint num7 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v395 @ rax_v5 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj = 0;
			bool flag4 = ((Dictionary<System.__Canon, System.__Canon>)obj).Remove((System.__Canon)(object)line);
			goto IL_0300;
			IL_0328:
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (byte)(int)ex != 0;
			IL_0300:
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

	private sealed class _003CDoAlphaFor3PointGradientCor_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TrailRenderer trail;

		public float time;

		public float alpha;

		private Gradient _003Cgradient_003E5__2;

		private GradientAlphaKey[] _003CalphaKeys_003E5__3;

		private float _003CfromAlpha_003E5__4;

		private float _003CcurrentTime_003E5__5;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CDoAlphaFor3PointGradientCor_003Ed__5(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			//IL_0014: Expected I4, but got I8
			//IL_00d9: Expected I4, but got I8
			//IL_02e3: Expected I, but got Obj
			//IL_0397: Expected Obj, but got I
			//IL_011c: Invalid comparison between I4 and F4
			//IL_0336: Expected I4, but got Obj
			//IL_013c: Expected F4, but got I4
			//IL_0098: Expected F4, but got I
			//IL_01b7: Invalid comparison between I4 and F4
			//IL_01c6: Expected F4, but got I4
			if (_003C_003E1__state == 0)
			{
				_003C_003E1__state = -1;
				Gradient colorGradient = trail.colorGradient;
				_003Cgradient_003E5__2 = colorGradient;
				GradientAlphaKey[] alphaKeys = _003Cgradient_003E5__2.alphaKeys;
				_003CalphaKeys_003E5__3 = alphaKeys;
				GradientAlphaKey[] array = _003CalphaKeys_003E5__3;
				if (array.Length <= 1)
				{
					goto IL_0328;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ rax_v28 (UnityEngine.GradientAlphaKey[])+28]");
				_003CfromAlpha_003E5__4 = 0f;
				_003CcurrentTime_003E5__5 = 0f;
			}
			else
			{
				if (_003C_003E1__state != 1)
				{
					goto IL_0300;
				}
				_003C_003E1__state = -1;
			}
			if (!(time < _003CcurrentTime_003E5__5))
			{
				float deltaTime = Time.deltaTime;
				float num = (_003CcurrentTime_003E5__5 = deltaTime + _003CcurrentTime_003E5__5) / time;
				float num2;
				if (0f > num)
				{
					num2 = 0f;
				}
				else
				{
					bool flag = !(1f > num);
					num2 = 1f;
					if (!flag)
					{
						num2 = num;
					}
				}
				GradientAlphaKey[] array2 = _003CalphaKeys_003E5__3;
				if (array2.Length > 0)
				{
					_ = 0;
					GradientAlphaKey[] array3 = _003CalphaKeys_003E5__3;
					bool flag2 = 0f > num2;
					float num3 = 0f;
					if (!flag2)
					{
						bool flag3 = !(1f > num2);
						num3 = 1f;
						if (!flag3)
						{
							num3 = num2;
						}
					}
					if (array3.Length > 1)
					{
						float num4 = alpha - _003CfromAlpha_003E5__4;
						float num5 = num4 * num3;
						float num6 = num5 + _003CfromAlpha_003E5__4;
						GradientAlphaKey[] array4 = _003CalphaKeys_003E5__3;
						if (array4.Length > 2)
						{
							_ = 0;
							GradientColorKey[] colorKeys = _003Cgradient_003E5__2.colorKeys;
							_003Cgradient_003E5__2.SetKeys(colorKeys, _003CalphaKeys_003E5__3);
							trail.colorGradient = _003Cgradient_003E5__2;
							_003C_003E2__current = null;
							_003C_003E1__state = 1;
							return true;
						}
					}
				}
				goto IL_0328;
			}
			nint num7 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v395 @ rax_v5 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj = 0;
			bool flag4 = ((Dictionary<System.__Canon, System.__Canon>)obj).Remove((System.__Canon)(object)trail);
			goto IL_0300;
			IL_0328:
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (byte)(int)ex != 0;
			IL_0300:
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

	private sealed class _003CDoColorAndAlphaCor_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LineRenderer line;

		public float time;

		public float alpha;

		public Color color;

		private Gradient _003Cgradient_003E5__2;

		private GradientAlphaKey[] _003CalphaKeys_003E5__3;

		private float _003CfromAlpha_003E5__4;

		private GradientColorKey[] _003CcolorKeys_003E5__5;

		private List<GradientColorKey> _003CfromColorKeys_003E5__6;

		private float _003CcurrentTime_003E5__7;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CDoColorAndAlphaCor_003Ed__18(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			//IL_0014: Expected I4, but got I8
			//IL_011b: Expected I4, but got I8
			//IL_0412: Expected I, but got Obj
			//IL_0542: Expected Obj, but got I
			//IL_015e: Invalid comparison between I4 and F4
			//IL_046d: Expected I4, but got Obj
			//IL_017e: Expected F4, but got I4
			//IL_0098: Expected F4, but got I
			//IL_01f1: Invalid comparison between I4 and F4
			//IL_0211: Expected F4, but got I4
			//IL_02d8: Expected F4, but got I4
			//IL_02e1: Expected F4, but got I4
			//IL_02ea: Expected F4, but got I4
			//IL_0516: Invalid comparison between F4 and I4
			//IL_0311: Invalid comparison between I4 and F4
			//IL_0331: Expected F4, but got I4
			//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cd: Expected Obj, but got Unknown
			//IL_04f5: Invalid comparison between F4 and I4
			if (_003C_003E1__state == 0)
			{
				_003C_003E1__state = -1;
				Gradient colorGradient = line.colorGradient;
				_003Cgradient_003E5__2 = colorGradient;
				GradientAlphaKey[] alphaKeys = _003Cgradient_003E5__2.alphaKeys;
				_003CalphaKeys_003E5__3 = alphaKeys;
				GradientAlphaKey[] array = _003CalphaKeys_003E5__3;
				if (array.Length <= 1)
				{
					goto IL_045f;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v181 @ rax_v33 (UnityEngine.GradientAlphaKey[])+28]");
				_003CfromAlpha_003E5__4 = 0f;
				GradientColorKey[] colorKeys = _003Cgradient_003E5__2.colorKeys;
				_003CcolorKeys_003E5__5 = colorKeys;
				List<GradientColorKey> list = new List<GradientColorKey>(_003CcolorKeys_003E5__5);
				_003CfromColorKeys_003E5__6 = list;
				_003CcurrentTime_003E5__7 = 0f;
			}
			else
			{
				if (_003C_003E1__state != 1)
				{
					goto IL_042f;
				}
				_003C_003E1__state = -1;
			}
			if (!(time < _003CcurrentTime_003E5__7))
			{
				float deltaTime = Time.deltaTime;
				float num = (_003CcurrentTime_003E5__7 = deltaTime + _003CcurrentTime_003E5__7) / time;
				if (0f > num)
				{
					num = 0f;
				}
				else if (num > 1f)
				{
					num = 1f;
				}
				GradientAlphaKey[] array2 = _003CalphaKeys_003E5__3;
				if (array2.Length > 0)
				{
					_ = 0;
					GradientAlphaKey[] array3 = _003CalphaKeys_003E5__3;
					float num2;
					if (0f > num)
					{
						num2 = 0f;
					}
					else
					{
						num2 = ((!(num > 1f)) ? num : 1f);
					}
					if (array3.Length > 1)
					{
						float num3 = alpha - _003CfromAlpha_003E5__4;
						float num4 = num3 * num2;
						float num5 = num4 + _003CfromAlpha_003E5__4;
						GradientAlphaKey[] array4 = _003CalphaKeys_003E5__3;
						if (array4.Length > 2)
						{
							_ = 0;
							GradientColorKey[] array5 = _003CcolorKeys_003E5__5;
							float num6 = 0f;
							float num7 = 0f;
							float num8 = 0f;
							object obj2 = default;
							while (true)
							{
								if (num8 < (float)array5.Length)
								{
									GradientColorKey[] array6 = _003CcolorKeys_003E5__5;
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C00CC0");
									float num9;
									if (0f > num)
									{
										num9 = 0f;
									}
									else
									{
										num9 = ((!(num > 1f)) ? num : 1f);
									}
									object obj = color - obj2;
									float num10 = (float)obj * num9;
									float num11 = num10 + (float)obj2;
									if (!(num7 < (float)array6.Length))
									{
										break;
									}
									num7++;
									array5 = _003CcolorKeys_003E5__5;
									num6 += 20f;
									num8 = num7;
									continue;
								}
								_003Cgradient_003E5__2.SetKeys(_003CcolorKeys_003E5__5, _003CalphaKeys_003E5__3);
								line.colorGradient = _003Cgradient_003E5__2;
								_003C_003E2__current = null;
								_003C_003E1__state = 1;
								return true;
							}
						}
					}
				}
				goto IL_045f;
			}
			nint num12 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v618 @ rax_v6 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj3 = 0;
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)obj3).Remove((System.__Canon)(object)line);
			goto IL_042f;
			IL_045f:
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (byte)(int)ex != 0;
			IL_042f:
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

	private sealed class _003CDoColorAndAlphaCor_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TrailRenderer trail;

		public float time;

		public float alpha;

		public Color color;

		private Gradient _003Cgradient_003E5__2;

		private GradientAlphaKey[] _003CalphaKeys_003E5__3;

		private float _003CfromAlpha_003E5__4;

		private GradientColorKey[] _003CcolorKeys_003E5__5;

		private List<GradientColorKey> _003CfromColorKeys_003E5__6;

		private float _003CcurrentTime_003E5__7;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CDoColorAndAlphaCor_003Ed__9(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			//IL_0014: Expected I4, but got I8
			//IL_011b: Expected I4, but got I8
			//IL_0412: Expected I, but got Obj
			//IL_0542: Expected Obj, but got I
			//IL_015e: Invalid comparison between I4 and F4
			//IL_046d: Expected I4, but got Obj
			//IL_017e: Expected F4, but got I4
			//IL_0098: Expected F4, but got I
			//IL_01f1: Invalid comparison between I4 and F4
			//IL_0211: Expected F4, but got I4
			//IL_02d8: Expected F4, but got I4
			//IL_02e1: Expected F4, but got I4
			//IL_02ea: Expected F4, but got I4
			//IL_0516: Invalid comparison between F4 and I4
			//IL_0311: Invalid comparison between I4 and F4
			//IL_0331: Expected F4, but got I4
			//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cd: Expected Obj, but got Unknown
			//IL_04f5: Invalid comparison between F4 and I4
			if (_003C_003E1__state == 0)
			{
				_003C_003E1__state = -1;
				Gradient colorGradient = trail.colorGradient;
				_003Cgradient_003E5__2 = colorGradient;
				GradientAlphaKey[] alphaKeys = _003Cgradient_003E5__2.alphaKeys;
				_003CalphaKeys_003E5__3 = alphaKeys;
				GradientAlphaKey[] array = _003CalphaKeys_003E5__3;
				if (array.Length <= 1)
				{
					goto IL_045f;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v181 @ rax_v33 (UnityEngine.GradientAlphaKey[])+28]");
				_003CfromAlpha_003E5__4 = 0f;
				GradientColorKey[] colorKeys = _003Cgradient_003E5__2.colorKeys;
				_003CcolorKeys_003E5__5 = colorKeys;
				List<GradientColorKey> list = new List<GradientColorKey>(_003CcolorKeys_003E5__5);
				_003CfromColorKeys_003E5__6 = list;
				_003CcurrentTime_003E5__7 = 0f;
			}
			else
			{
				if (_003C_003E1__state != 1)
				{
					goto IL_042f;
				}
				_003C_003E1__state = -1;
			}
			if (!(time < _003CcurrentTime_003E5__7))
			{
				float deltaTime = Time.deltaTime;
				float num = (_003CcurrentTime_003E5__7 = deltaTime + _003CcurrentTime_003E5__7) / time;
				if (0f > num)
				{
					num = 0f;
				}
				else if (num > 1f)
				{
					num = 1f;
				}
				GradientAlphaKey[] array2 = _003CalphaKeys_003E5__3;
				if (array2.Length > 0)
				{
					_ = 0;
					GradientAlphaKey[] array3 = _003CalphaKeys_003E5__3;
					float num2;
					if (0f > num)
					{
						num2 = 0f;
					}
					else
					{
						num2 = ((!(num > 1f)) ? num : 1f);
					}
					if (array3.Length > 1)
					{
						float num3 = alpha - _003CfromAlpha_003E5__4;
						float num4 = num3 * num2;
						float num5 = num4 + _003CfromAlpha_003E5__4;
						GradientAlphaKey[] array4 = _003CalphaKeys_003E5__3;
						if (array4.Length > 2)
						{
							_ = 0;
							GradientColorKey[] array5 = _003CcolorKeys_003E5__5;
							float num6 = 0f;
							float num7 = 0f;
							float num8 = 0f;
							object obj2 = default;
							while (true)
							{
								if (num8 < (float)array5.Length)
								{
									GradientColorKey[] array6 = _003CcolorKeys_003E5__5;
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C00CC0");
									float num9;
									if (0f > num)
									{
										num9 = 0f;
									}
									else
									{
										num9 = ((!(num > 1f)) ? num : 1f);
									}
									object obj = color - obj2;
									float num10 = (float)obj * num9;
									float num11 = num10 + (float)obj2;
									if (!(num7 < (float)array6.Length))
									{
										break;
									}
									num7++;
									array5 = _003CcolorKeys_003E5__5;
									num6 += 20f;
									num8 = num7;
									continue;
								}
								_003Cgradient_003E5__2.SetKeys(_003CcolorKeys_003E5__5, _003CalphaKeys_003E5__3);
								trail.colorGradient = _003Cgradient_003E5__2;
								_003C_003E2__current = null;
								_003C_003E1__state = 1;
								return true;
							}
						}
					}
				}
				goto IL_045f;
			}
			nint num12 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v618 @ rax_v6 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj3 = 0;
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)obj3).Remove((System.__Canon)(object)trail);
			goto IL_042f;
			IL_045f:
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (byte)(int)ex != 0;
			IL_042f:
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

	private sealed class _003CDoColorCor_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LineRenderer line;

		public float time;

		public Color color;

		private Gradient _003Cgradient_003E5__2;

		private GradientColorKey[] _003CcolorKeys_003E5__3;

		private List<GradientColorKey> _003CfromColorKeys_003E5__4;

		private float _003CcurrentTime_003E5__5;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CDoColorCor_003Ed__16(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			//IL_0014: Expected I4, but got I8
			//IL_00c7: Expected I4, but got I8
			//IL_0298: Expected I, but got Obj
			//IL_03a2: Expected Obj, but got I
			//IL_010a: Invalid comparison between I4 and F4
			//IL_012a: Expected F4, but got I4
			//IL_0166: Expected Obj, but got I4
			//IL_016f: Expected Obj, but got I4
			//IL_0178: Expected Obj, but got I4
			//IL_0190: Invalid comparison between I4 and F4
			//IL_01b0: Expected F4, but got I4
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Expected Obj, but got Unknown
			//IL_03b5: Expected I4, but got Obj
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Expected Obj, but got Unknown
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Expected Obj, but got Unknown
			if (_003C_003E1__state == 0)
			{
				_003C_003E1__state = -1;
				Gradient colorGradient = line.colorGradient;
				_003Cgradient_003E5__2 = colorGradient;
				GradientColorKey[] colorKeys = _003Cgradient_003E5__2.colorKeys;
				_003CcolorKeys_003E5__3 = colorKeys;
				GradientColorKey[] colorKeys2 = _003Cgradient_003E5__2.colorKeys;
				List<GradientColorKey> list = new List<GradientColorKey>(colorKeys2);
				_003CfromColorKeys_003E5__4 = list;
				_003CcurrentTime_003E5__5 = 0f;
			}
			else
			{
				if (_003C_003E1__state != 1)
				{
					goto IL_02b5;
				}
				_003C_003E1__state = -1;
			}
			if (!(time < _003CcurrentTime_003E5__5))
			{
				float deltaTime = Time.deltaTime;
				float num = (_003CcurrentTime_003E5__5 = deltaTime + _003CcurrentTime_003E5__5) / time;
				if (0f > num)
				{
					num = 0f;
				}
				else if (num > 1f)
				{
					num = 1f;
				}
				GradientColorKey[] array = _003CcolorKeys_003E5__3;
				object obj = 0;
				object obj2 = 0;
				object obj3 = 0;
				object obj5 = default;
				while (true)
				{
					GradientColorKey[] array2 = _003CcolorKeys_003E5__3;
					if ((nint)obj3 < array.Length)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C00CC0");
						float num2;
						if (0f > num)
						{
							num2 = 0f;
						}
						else
						{
							num2 = ((!(num > 1f)) ? num : 1f);
						}
						object obj4 = color - obj5;
						float num3 = (float)obj4 * num2;
						float num4 = num3 + (float)obj5;
						if ((nint)obj2 >= array2.Length)
						{
							break;
						}
						obj2++;
						array = _003CcolorKeys_003E5__3;
						obj += 20;
						obj3 = obj2;
						continue;
					}
					GradientAlphaKey[] alphaKeys = _003Cgradient_003E5__2.alphaKeys;
					_003Cgradient_003E5__2.SetKeys(array2, alphaKeys);
					line.colorGradient = _003Cgradient_003E5__2;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (byte)(int)ex != 0;
			}
			nint num5 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ rax_v8 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj6 = 0;
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)obj6).Remove((System.__Canon)(object)line);
			goto IL_02b5;
			IL_02b5:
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

	private sealed class _003CDoColorCor_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TrailRenderer trail;

		public float time;

		public Color color;

		private Gradient _003Cgradient_003E5__2;

		private GradientColorKey[] _003CcolorKeys_003E5__3;

		private List<GradientColorKey> _003CfromColorKeys_003E5__4;

		private float _003CcurrentTime_003E5__5;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CDoColorCor_003Ed__7(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			//IL_0014: Expected I4, but got I8
			//IL_00c7: Expected I4, but got I8
			//IL_0298: Expected I, but got Obj
			//IL_03a2: Expected Obj, but got I
			//IL_010a: Invalid comparison between I4 and F4
			//IL_012a: Expected F4, but got I4
			//IL_0166: Expected Obj, but got I4
			//IL_016f: Expected Obj, but got I4
			//IL_0178: Expected Obj, but got I4
			//IL_0190: Invalid comparison between I4 and F4
			//IL_01b0: Expected F4, but got I4
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Expected Obj, but got Unknown
			//IL_03b5: Expected I4, but got Obj
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Expected Obj, but got Unknown
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Expected Obj, but got Unknown
			if (_003C_003E1__state == 0)
			{
				_003C_003E1__state = -1;
				Gradient colorGradient = trail.colorGradient;
				_003Cgradient_003E5__2 = colorGradient;
				GradientColorKey[] colorKeys = _003Cgradient_003E5__2.colorKeys;
				_003CcolorKeys_003E5__3 = colorKeys;
				GradientColorKey[] colorKeys2 = _003Cgradient_003E5__2.colorKeys;
				List<GradientColorKey> list = new List<GradientColorKey>(colorKeys2);
				_003CfromColorKeys_003E5__4 = list;
				_003CcurrentTime_003E5__5 = 0f;
			}
			else
			{
				if (_003C_003E1__state != 1)
				{
					goto IL_02b5;
				}
				_003C_003E1__state = -1;
			}
			if (!(time < _003CcurrentTime_003E5__5))
			{
				float deltaTime = Time.deltaTime;
				float num = (_003CcurrentTime_003E5__5 = deltaTime + _003CcurrentTime_003E5__5) / time;
				if (0f > num)
				{
					num = 0f;
				}
				else if (num > 1f)
				{
					num = 1f;
				}
				GradientColorKey[] array = _003CcolorKeys_003E5__3;
				object obj = 0;
				object obj2 = 0;
				object obj3 = 0;
				object obj5 = default;
				while (true)
				{
					GradientColorKey[] array2 = _003CcolorKeys_003E5__3;
					if ((nint)obj3 < array.Length)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C00CC0");
						float num2;
						if (0f > num)
						{
							num2 = 0f;
						}
						else
						{
							num2 = ((!(num > 1f)) ? num : 1f);
						}
						object obj4 = color - obj5;
						float num3 = (float)obj4 * num2;
						float num4 = num3 + (float)obj5;
						if ((nint)obj2 >= array2.Length)
						{
							break;
						}
						obj2++;
						array = _003CcolorKeys_003E5__3;
						obj += 20;
						obj3 = obj2;
						continue;
					}
					GradientAlphaKey[] alphaKeys = _003Cgradient_003E5__2.alphaKeys;
					_003Cgradient_003E5__2.SetKeys(array2, alphaKeys);
					trail.colorGradient = _003Cgradient_003E5__2;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (byte)(int)ex != 0;
			}
			nint num5 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ rax_v8 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj6 = 0;
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)obj6).Remove((System.__Canon)(object)trail);
			goto IL_02b5;
			IL_02b5:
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

	private static Dictionary<Component, Coroutine> coroutines;

	public static void SetAlphaForAllKeys(TrailRenderer trail, MonoBehaviour coroutineRunner, float alpha, float time = 0f)
	{
		//IL_0025: Invalid comparison between F4 and I4
		//IL_00d1: Invalid comparison between F4 and I4
		//IL_00f6: Expected I, but got Obj
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_0065: Expected Obj, but got I4
		//IL_006e: Expected Obj, but got I4
		//IL_0211: Expected Obj, but got I
		//IL_0180: Expected I, but got Obj
		//IL_0190: Expected Obj, but got I
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_0089: Expected Obj, but got F4
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_0134: Expected I, but got Obj
		//IL_0144: Expected Obj, but got I
		Gradient colorGradient = trail.colorGradient;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 0000000180593997h\"");
		if (time == 0f)
		{
			GradientAlphaKey[] alphaKeys = colorGradient.alphaKeys;
			object obj = alphaKeys + 32;
			object obj2 = 0;
			object obj3 = 0;
			while ((nint)obj2 < alphaKeys.Length)
			{
				obj3++;
				obj = alpha;
				obj += 8;
				obj2 = obj3;
			}
			GradientColorKey[] colorKeys = colorGradient.colorKeys;
			colorGradient.SetKeys(colorKeys, alphaKeys);
		}
		else if (time > 0f)
		{
			nint num = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rax_v8 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj4 = 0;
			if (((Dictionary<Component, Coroutine>)obj4).ContainsKey((Component)trail))
			{
				nint num2 = (nint)typeof(GradientTools);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v21 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
				object obj5 = 0;
				Coroutine routine = ((Dictionary<Component, Coroutine>)obj5).get_Item((Component)trail);
				coroutineRunner.StopCoroutine(routine);
			}
			nint num3 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v378 @ rax_v12 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj6 = 0;
			_003CDoAlphaAllKeysCor_003Ed__2 obj7 = new _003CDoAlphaAllKeysCor_003Ed__2(0);
			obj7.trail = trail;
			obj7._003C_003E1__state = 0;
			obj7.alpha = alpha;
			obj7.time = time;
			Coroutine value = coroutineRunner.StartCoroutine(obj7);
			((Dictionary<System.__Canon, System.__Canon>)obj6).set_Item((System.__Canon)(object)trail, (System.__Canon)(object)value);
		}
	}

	private static IEnumerator DoAlphaAllKeysCor(TrailRenderer trail, float alpha, float time)
	{
		_003CDoAlphaAllKeysCor_003Ed__2 obj = new _003CDoAlphaAllKeysCor_003Ed__2(0);
		obj._003C_003E1__state = 0;
		obj.trail = trail;
		obj.alpha = alpha;
		obj.time = time;
		return obj;
	}

	public static void SetAlpha(TrailRenderer trail, MonoBehaviour coroutineRunner, float alpha, float time = 0f)
	{
		//IL_005e: Invalid comparison between F4 and I4
		//IL_00cf: Invalid comparison between F4 and I4
		//IL_00f4: Expected I, but got Obj
		//IL_01ee: Expected Obj, but got I
		//IL_017e: Expected I, but got Obj
		//IL_018e: Expected Obj, but got I
		//IL_0132: Expected I, but got Obj
		//IL_0142: Expected Obj, but got I
		Gradient colorGradient = trail.colorGradient;
		GradientAlphaKey[] alphaKeys = colorGradient.alphaKeys;
		if (alphaKeys.Length != 3)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 0000000180593BF2h\"");
		if (time == 0f)
		{
			_ = 0;
			_ = 0;
			GradientColorKey[] colorKeys = colorGradient.colorKeys;
			colorGradient.SetKeys(colorKeys, alphaKeys);
			trail.colorGradient = colorGradient;
		}
		else if (time > 0f)
		{
			nint num = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v340 @ rax_v10 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj = 0;
			if (((Dictionary<Component, Coroutine>)obj).ContainsKey((Component)trail))
			{
				nint num2 = (nint)typeof(GradientTools);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rax_v23 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
				object obj2 = 0;
				Coroutine routine = ((Dictionary<Component, Coroutine>)obj2).get_Item((Component)trail);
				coroutineRunner.StopCoroutine(routine);
			}
			nint num3 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v388 @ rax_v14 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj3 = 0;
			_003CDoAlphaFor3PointGradientCor_003Ed__5 obj4 = new _003CDoAlphaFor3PointGradientCor_003Ed__5(0);
			obj4.trail = trail;
			obj4._003C_003E1__state = 0;
			obj4.alpha = alpha;
			obj4.time = time;
			Coroutine value = coroutineRunner.StartCoroutine(obj4);
			((Dictionary<System.__Canon, System.__Canon>)obj3).set_Item((System.__Canon)(object)trail, (System.__Canon)(object)value);
		}
	}

	public static void SetAlpha(TrailRenderer trail, float alpha)
	{
		Gradient colorGradient = trail.colorGradient;
		GradientAlphaKey[] alphaKeys = colorGradient.alphaKeys;
		if (alphaKeys.Length == 3)
		{
			_ = 0;
			_ = 0;
			GradientColorKey[] colorKeys = colorGradient.colorKeys;
			colorGradient.SetKeys(colorKeys, alphaKeys);
			trail.colorGradient = colorGradient;
		}
	}

	private static IEnumerator DoAlphaFor3PointGradientCor(TrailRenderer trail, float alpha, float time)
	{
		_003CDoAlphaFor3PointGradientCor_003Ed__5 obj = new _003CDoAlphaFor3PointGradientCor_003Ed__5(0);
		obj._003C_003E1__state = 0;
		obj.trail = trail;
		obj.alpha = alpha;
		obj.time = time;
		return obj;
	}

	public static void SetColor(TrailRenderer trail, MonoBehaviour coroutineRunner, Color color, float time = 0f)
	{
		//IL_0037: Invalid comparison between F4 and I4
		//IL_00e8: Invalid comparison between F4 and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_0065: Expected Obj, but got I4
		//IL_006e: Expected Obj, but got I4
		//IL_010d: Expected I, but got Obj
		//IL_022d: Expected Obj, but got I
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_008e: Expected Obj, but got F4
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		//IL_0197: Expected I, but got Obj
		//IL_01a7: Expected Obj, but got I
		//IL_014b: Expected I, but got Obj
		//IL_015b: Expected Obj, but got I
		//IL_01cb: Expected VT, but got F4
		Gradient colorGradient = trail.colorGradient;
		GradientColorKey[] colorKeys = colorGradient.colorKeys;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805948EAh\"");
		if (time == 0f)
		{
			object obj = colorKeys + 32;
			object obj2 = 0;
			object obj3 = 0;
			while ((nint)obj2 < colorKeys.Length)
			{
				obj3++;
				obj = color.r;
				obj += 20;
				obj2 = obj3;
			}
			GradientAlphaKey[] alphaKeys = colorGradient.alphaKeys;
			colorGradient.SetKeys(colorKeys, alphaKeys);
			trail.colorGradient = colorGradient;
		}
		else if (time > 0f)
		{
			nint num = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v334 @ rax_v9 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj4 = 0;
			if (((Dictionary<Component, Coroutine>)obj4).ContainsKey((Component)trail))
			{
				nint num2 = (nint)typeof(GradientTools);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rax_v22 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
				object obj5 = 0;
				Coroutine routine = ((Dictionary<Component, Coroutine>)obj5).get_Item((Component)trail);
				coroutineRunner.StopCoroutine(routine);
			}
			nint num3 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rax_v13 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj6 = 0;
			_003CDoColorCor_003Ed__7 obj7 = new _003CDoColorCor_003Ed__7(0);
			obj7.trail = trail;
			obj7._003C_003E1__state = 0;
			obj7.time = time;
			obj7.color = (Color)color.r;
			Coroutine value = coroutineRunner.StartCoroutine(obj7);
			((Dictionary<System.__Canon, System.__Canon>)obj6).set_Item((System.__Canon)(object)trail, (System.__Canon)(object)value);
		}
	}

	private static IEnumerator DoColorCor(TrailRenderer trail, Color color, float time)
	{
		//IL_0024: Expected VT, but got F4
		_003CDoColorCor_003Ed__7 obj = new _003CDoColorCor_003Ed__7(0);
		obj._003C_003E1__state = 0;
		obj.trail = trail;
		obj.time = time;
		obj.color = (Color)color.r;
		return obj;
	}

	public static void SetColorAndAlpha(TrailRenderer trail, MonoBehaviour coroutineRunner, Color color, float alpha, float time = 0f)
	{
		//IL_006b: Invalid comparison between F4 and I4
		//IL_012a: Invalid comparison between F4 and I4
		//IL_014f: Expected I, but got Obj
		//IL_027c: Expected Obj, but got I
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_00b9: Expected Obj, but got I4
		//IL_00c2: Expected Obj, but got I4
		//IL_01d9: Expected I, but got Obj
		//IL_01e9: Expected Obj, but got I
		//IL_018d: Expected I, but got Obj
		//IL_019d: Expected Obj, but got I
		//IL_021a: Expected VT, but got F4
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		//IL_00e2: Expected Obj, but got F4
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		Gradient colorGradient = trail.colorGradient;
		GradientAlphaKey[] alphaKeys = colorGradient.alphaKeys;
		GradientColorKey[] colorKeys = colorGradient.colorKeys;
		if (alphaKeys.Length != 3)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp near ptr 0000000180594192h\"");
		float num = default;
		if (num == 0f)
		{
			_ = 0;
			_ = 0;
			object obj = colorKeys + 32;
			object obj2 = 0;
			object obj3 = 0;
			while ((nint)obj2 < colorKeys.Length)
			{
				obj3++;
				obj = color.r;
				obj += 20;
				obj2 = obj3;
			}
			colorGradient.SetKeys(colorKeys, alphaKeys);
			trail.colorGradient = colorGradient;
		}
		else if (num > 0f)
		{
			nint num2 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v391 @ rax_v11 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj4 = 0;
			if (((Dictionary<Component, Coroutine>)obj4).ContainsKey((Component)trail))
			{
				nint num3 = (nint)typeof(GradientTools);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v24 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
				object obj5 = 0;
				Coroutine routine = ((Dictionary<Component, Coroutine>)obj5).get_Item((Component)trail);
				coroutineRunner.StopCoroutine(routine);
			}
			nint num4 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v449 @ rax_v15 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj6 = 0;
			_003CDoColorAndAlphaCor_003Ed__9 obj7 = new _003CDoColorAndAlphaCor_003Ed__9(0);
			obj7.trail = trail;
			obj7._003C_003E1__state = 0;
			obj7.alpha = alpha;
			obj7.time = num;
			obj7.color = (Color)color.r;
			Coroutine value = coroutineRunner.StartCoroutine(obj7);
			((Dictionary<System.__Canon, System.__Canon>)obj6).set_Item((System.__Canon)(object)trail, (System.__Canon)(object)value);
		}
	}

	private static IEnumerator DoColorAndAlphaCor(TrailRenderer trail, Color color, float alpha, float time)
	{
		//IL_0031: Expected VT, but got F4
		_003CDoColorAndAlphaCor_003Ed__9 obj = new _003CDoColorAndAlphaCor_003Ed__9(0);
		obj._003C_003E1__state = 0;
		obj.trail = trail;
		obj.alpha = alpha;
		obj.time = time;
		obj.color = (Color)color.r;
		return obj;
	}

	public static void StopAllColorAlphaCoroutines(TrailRenderer trail, MonoBehaviour coroutineRunner)
	{
		//IL_00bd: Expected I, but got Obj
		//IL_00d2: Expected Obj, but got I
		//IL_003d: Expected I, but got Obj
		//IL_004d: Expected Obj, but got I
		//IL_0083: Expected I, but got Obj
		//IL_0093: Expected Obj, but got I
		nint num = (nint)typeof(GradientTools);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v3 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
		object obj = 0;
		if (((Dictionary<Component, Coroutine>)obj).ContainsKey((Component)trail))
		{
			nint num2 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rax_v9 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj2 = 0;
			Coroutine routine = ((Dictionary<Component, Coroutine>)obj2).get_Item((Component)trail);
			coroutineRunner.StopCoroutine(routine);
			nint num3 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v12 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj3 = 0;
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)obj3).Remove((System.__Canon)(object)trail);
		}
	}

	public static void SetAlphaForAllKeys(LineRenderer line, MonoBehaviour coroutineRunner, float alpha, float time = 0f)
	{
		//IL_0025: Invalid comparison between F4 and I4
		//IL_00e3: Invalid comparison between F4 and I4
		//IL_0108: Expected I, but got Obj
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_0065: Expected Obj, but got I4
		//IL_006e: Expected Obj, but got I4
		//IL_0223: Expected Obj, but got I
		//IL_0192: Expected I, but got Obj
		//IL_01a2: Expected Obj, but got I
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_0089: Expected Obj, but got F4
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_0146: Expected I, but got Obj
		//IL_0156: Expected Obj, but got I
		Gradient colorGradient = line.colorGradient;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp near ptr 0000000180593754h\"");
		if (time == 0f)
		{
			GradientAlphaKey[] alphaKeys = colorGradient.alphaKeys;
			object obj = alphaKeys + 32;
			object obj2 = 0;
			object obj3 = 0;
			while ((nint)obj2 < alphaKeys.Length)
			{
				obj3++;
				obj = alpha;
				obj += 8;
				obj2 = obj3;
			}
			GradientColorKey[] colorKeys = colorGradient.colorKeys;
			colorGradient.SetKeys(colorKeys, alphaKeys);
			line.colorGradient = colorGradient;
		}
		else if (time > 0f)
		{
			nint num = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v292 @ rax_v8 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj4 = 0;
			if (((Dictionary<Component, Coroutine>)obj4).ContainsKey((Component)line))
			{
				nint num2 = (nint)typeof(GradientTools);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rax_v21 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
				object obj5 = 0;
				Coroutine routine = ((Dictionary<Component, Coroutine>)obj5).get_Item((Component)line);
				coroutineRunner.StopCoroutine(routine);
			}
			nint num3 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v375 @ rax_v12 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj6 = 0;
			_003CDoAlphaAllKeysCor_003Ed__12 obj7 = new _003CDoAlphaAllKeysCor_003Ed__12(0);
			obj7.line = line;
			obj7._003C_003E1__state = 0;
			obj7.alpha = alpha;
			obj7.time = time;
			Coroutine value = coroutineRunner.StartCoroutine(obj7);
			((Dictionary<System.__Canon, System.__Canon>)obj6).set_Item((System.__Canon)(object)line, (System.__Canon)(object)value);
		}
	}

	private static IEnumerator DoAlphaAllKeysCor(LineRenderer line, float alpha, float time)
	{
		_003CDoAlphaAllKeysCor_003Ed__12 obj = new _003CDoAlphaAllKeysCor_003Ed__12(0);
		obj._003C_003E1__state = 0;
		obj.line = line;
		obj.alpha = alpha;
		obj.time = time;
		return obj;
	}

	public static void SetAlpha(LineRenderer line, MonoBehaviour coroutineRunner, float alpha, float time = 0f)
	{
		//IL_005e: Invalid comparison between F4 and I4
		//IL_00cf: Invalid comparison between F4 and I4
		//IL_00f4: Expected I, but got Obj
		//IL_01ee: Expected Obj, but got I
		//IL_017e: Expected I, but got Obj
		//IL_018e: Expected Obj, but got I
		//IL_0132: Expected I, but got Obj
		//IL_0142: Expected Obj, but got I
		Gradient colorGradient = line.colorGradient;
		GradientAlphaKey[] alphaKeys = colorGradient.alphaKeys;
		if (alphaKeys.Length != 3)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 0000000180593EF2h\"");
		if (time == 0f)
		{
			_ = 0;
			_ = 0;
			GradientColorKey[] colorKeys = colorGradient.colorKeys;
			colorGradient.SetKeys(colorKeys, alphaKeys);
			line.colorGradient = colorGradient;
		}
		else if (time > 0f)
		{
			nint num = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v340 @ rax_v10 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj = 0;
			if (((Dictionary<Component, Coroutine>)obj).ContainsKey((Component)line))
			{
				nint num2 = (nint)typeof(GradientTools);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rax_v23 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
				object obj2 = 0;
				Coroutine routine = ((Dictionary<Component, Coroutine>)obj2).get_Item((Component)line);
				coroutineRunner.StopCoroutine(routine);
			}
			nint num3 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v388 @ rax_v14 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj3 = 0;
			_003CDoAlphaFor3PointGradientCor_003Ed__14 obj4 = new _003CDoAlphaFor3PointGradientCor_003Ed__14(0);
			obj4.line = line;
			obj4._003C_003E1__state = 0;
			obj4.alpha = alpha;
			obj4.time = time;
			Coroutine value = coroutineRunner.StartCoroutine(obj4);
			((Dictionary<System.__Canon, System.__Canon>)obj3).set_Item((System.__Canon)(object)line, (System.__Canon)(object)value);
		}
	}

	private static IEnumerator DoAlphaFor3PointGradientCor(LineRenderer line, float alpha, float time)
	{
		_003CDoAlphaFor3PointGradientCor_003Ed__14 obj = new _003CDoAlphaFor3PointGradientCor_003Ed__14(0);
		obj._003C_003E1__state = 0;
		obj.line = line;
		obj.alpha = alpha;
		obj.time = time;
		return obj;
	}

	public static void SetColor(LineRenderer line, MonoBehaviour coroutineRunner, Color color, float time = 0f)
	{
		//IL_0037: Invalid comparison between F4 and I4
		//IL_00e8: Invalid comparison between F4 and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_0065: Expected Obj, but got I4
		//IL_006e: Expected Obj, but got I4
		//IL_010d: Expected I, but got Obj
		//IL_022d: Expected Obj, but got I
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_008e: Expected Obj, but got F4
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		//IL_0197: Expected I, but got Obj
		//IL_01a7: Expected Obj, but got I
		//IL_014b: Expected I, but got Obj
		//IL_015b: Expected Obj, but got I
		//IL_01cb: Expected VT, but got F4
		Gradient colorGradient = line.colorGradient;
		GradientColorKey[] colorKeys = colorGradient.colorKeys;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018059469Ah\"");
		if (time == 0f)
		{
			object obj = colorKeys + 32;
			object obj2 = 0;
			object obj3 = 0;
			while ((nint)obj2 < colorKeys.Length)
			{
				obj3++;
				obj = color.r;
				obj += 20;
				obj2 = obj3;
			}
			GradientAlphaKey[] alphaKeys = colorGradient.alphaKeys;
			colorGradient.SetKeys(colorKeys, alphaKeys);
			line.colorGradient = colorGradient;
		}
		else if (time > 0f)
		{
			nint num = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v334 @ rax_v9 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj4 = 0;
			if (((Dictionary<Component, Coroutine>)obj4).ContainsKey((Component)line))
			{
				nint num2 = (nint)typeof(GradientTools);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rax_v22 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
				object obj5 = 0;
				Coroutine routine = ((Dictionary<Component, Coroutine>)obj5).get_Item((Component)line);
				coroutineRunner.StopCoroutine(routine);
			}
			nint num3 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rax_v13 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj6 = 0;
			_003CDoColorCor_003Ed__16 obj7 = new _003CDoColorCor_003Ed__16(0);
			obj7.line = line;
			obj7._003C_003E1__state = 0;
			obj7.time = time;
			obj7.color = (Color)color.r;
			Coroutine value = coroutineRunner.StartCoroutine(obj7);
			((Dictionary<System.__Canon, System.__Canon>)obj6).set_Item((System.__Canon)(object)line, (System.__Canon)(object)value);
		}
	}

	private static IEnumerator DoColorCor(LineRenderer line, Color color, float time)
	{
		//IL_0024: Expected VT, but got F4
		_003CDoColorCor_003Ed__16 obj = new _003CDoColorCor_003Ed__16(0);
		obj._003C_003E1__state = 0;
		obj.line = line;
		obj.time = time;
		obj.color = (Color)color.r;
		return obj;
	}

	public static void SetColorAndAlpha(LineRenderer line, MonoBehaviour coroutineRunner, Color color, float alpha, float time = 0f)
	{
		//IL_006b: Invalid comparison between F4 and I4
		//IL_012a: Invalid comparison between F4 and I4
		//IL_014f: Expected I, but got Obj
		//IL_027c: Expected Obj, but got I
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_00b9: Expected Obj, but got I4
		//IL_00c2: Expected Obj, but got I4
		//IL_01d9: Expected I, but got Obj
		//IL_01e9: Expected Obj, but got I
		//IL_018d: Expected I, but got Obj
		//IL_019d: Expected Obj, but got I
		//IL_021a: Expected VT, but got F4
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		//IL_00e2: Expected Obj, but got F4
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		Gradient colorGradient = line.colorGradient;
		GradientAlphaKey[] alphaKeys = colorGradient.alphaKeys;
		GradientColorKey[] colorKeys = colorGradient.colorKeys;
		if (alphaKeys.Length != 3)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp near ptr 0000000180594442h\"");
		float num = default;
		if (num == 0f)
		{
			_ = 0;
			_ = 0;
			object obj = colorKeys + 32;
			object obj2 = 0;
			object obj3 = 0;
			while ((nint)obj2 < colorKeys.Length)
			{
				obj3++;
				obj = color.r;
				obj += 20;
				obj2 = obj3;
			}
			colorGradient.SetKeys(colorKeys, alphaKeys);
			line.colorGradient = colorGradient;
		}
		else if (num > 0f)
		{
			nint num2 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v391 @ rax_v11 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj4 = 0;
			if (((Dictionary<Component, Coroutine>)obj4).ContainsKey((Component)line))
			{
				nint num3 = (nint)typeof(GradientTools);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v24 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
				object obj5 = 0;
				Coroutine routine = ((Dictionary<Component, Coroutine>)obj5).get_Item((Component)line);
				coroutineRunner.StopCoroutine(routine);
			}
			nint num4 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v449 @ rax_v15 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj6 = 0;
			_003CDoColorAndAlphaCor_003Ed__18 obj7 = new _003CDoColorAndAlphaCor_003Ed__18(0);
			obj7.line = line;
			obj7._003C_003E1__state = 0;
			obj7.alpha = alpha;
			obj7.time = num;
			obj7.color = (Color)color.r;
			Coroutine value = coroutineRunner.StartCoroutine(obj7);
			((Dictionary<System.__Canon, System.__Canon>)obj6).set_Item((System.__Canon)(object)line, (System.__Canon)(object)value);
		}
	}

	private static IEnumerator DoColorAndAlphaCor(LineRenderer line, Color color, float alpha, float time)
	{
		//IL_0031: Expected VT, but got F4
		_003CDoColorAndAlphaCor_003Ed__18 obj = new _003CDoColorAndAlphaCor_003Ed__18(0);
		obj._003C_003E1__state = 0;
		obj.line = line;
		obj.alpha = alpha;
		obj.time = time;
		obj.color = (Color)color.r;
		return obj;
	}

	public static void StopAllColorAlphaCoroutines(LineRenderer trail, MonoBehaviour coroutineRunner)
	{
		//IL_00bd: Expected I, but got Obj
		//IL_00d2: Expected Obj, but got I
		//IL_003d: Expected I, but got Obj
		//IL_004d: Expected Obj, but got I
		//IL_0083: Expected I, but got Obj
		//IL_0093: Expected Obj, but got I
		nint num = (nint)typeof(GradientTools);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rax_v3 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
		object obj = 0;
		if (((Dictionary<Component, Coroutine>)obj).ContainsKey((Component)trail))
		{
			nint num2 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rax_v9 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj2 = 0;
			Coroutine routine = ((Dictionary<Component, Coroutine>)obj2).get_Item((Component)trail);
			coroutineRunner.StopCoroutine(routine);
			nint num3 = (nint)typeof(GradientTools);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v12 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
			object obj3 = 0;
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)obj3).Remove((System.__Canon)(object)trail);
		}
	}

	public static void Make3PointSolidColorStartEndFade(Gradient g, Color color, float extremeAlphaPos01)
	{
		GradientColorKey[] colorKeys = new GradientColorKey[2];
		_ = color.r;
		_ = 0;
		_ = color.r;
		_ = 1065353216;
		GradientAlphaKey[] alphaKeys = new GradientAlphaKey[3];
		_ = 0;
		_ = 0;
		_ = 1065353216;
		_ = 0;
		_ = 1065353216;
		g.SetKeys(colorKeys, alphaKeys);
	}

	public static Gradient Lerp(Gradient a, Gradient b, float t)
	{
		bool noColor = default;
		return Lerp(a, b, t, noAlpha: false, noColor);
	}

	public static Gradient LerpNoAlpha(Gradient a, Gradient b, float t)
	{
		bool noColor = default;
		return Lerp(a, b, t, noAlpha: true, noColor);
	}

	public static Gradient LerpNoColor(Gradient a, Gradient b, float t)
	{
		bool noColor = default;
		return Lerp(a, b, t, noAlpha: false, noColor);
	}

	private unsafe static Gradient Lerp(Gradient a, Gradient b, float t, bool noAlpha, bool noColor)
	{
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Expected Obj, but got Unknown
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Expected Obj, but got Unknown
		//IL_006d: Expected F4, but got I
		//IL_0324: Expected F4, but got I
		//IL_00a4: Expected Obj, but got I
		//IL_05a1: Invalid comparison between I4 and F4
		//IL_035b: Expected Obj, but got I
		//IL_01c2: Expected F4, but got I
		//IL_00b9: Expected Obj, but got I
		//IL_0478: Expected F4, but got I
		//IL_0370: Expected Obj, but got I
		//IL_013c: Expected Obj, but got I
		//IL_05c1: Expected F4, but got I4
		//IL_03f3: Expected Obj, but got I
		//IL_01f9: Expected Obj, but got I
		//IL_00fc: Expected F4, but got I
		//IL_082b: Expected VT, but got Ref
		//IL_04a1: Expected F4, but got I
		//IL_03b3: Expected F4, but got I
		//IL_020e: Expected Obj, but got I
		//IL_0291: Expected Obj, but got I
		//IL_060a: Expected Obj, but got I4
		//IL_0251: Expected F4, but got I
		//IL_064e: Expected Obj, but got I4
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Expected Obj, but got Unknown
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Expected Obj, but got Unknown
		//IL_0680: Expected VT, but got I4
		//IL_0689: Expected Obj, but got I4
		List<float> list = new List<float>();
		object obj = default;
		if (obj == null)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			while (true)
			{
				GradientColorKey[] colorKeys = a.colorKeys;
				if (num2 >= colorKeys.Length)
				{
					break;
				}
				GradientColorKey[] colorKeys2 = a.colorKeys;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r15_v19 (System.Int32)+30+v268 @ rax_v50 (UnityEngine.GradientColorKey[])]");
				if (!list.Contains(0f))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+1C]");
					_ = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+10]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+18]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+18]");
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v256 @ rdx_v34+18]");
					if (num4 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r15_v19 (System.Int32)+30+v268 @ rax_v50 (UnityEngine.GradientColorKey[])]");
						list.AddWithResize(0f);
						num3++;
						num += 20;
						num2 = num3;
						continue;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+18]");
					object obj4 = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r15_v19 (System.Int32)+30+v268 @ rax_v50 (UnityEngine.GradientColorKey[])]");
					_ = 0;
				}
				num3++;
				num += 20;
				num2 = num3;
			}
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			while (true)
			{
				GradientColorKey[] colorKeys3 = b.colorKeys;
				if (num6 >= colorKeys3.Length)
				{
					break;
				}
				GradientColorKey[] colorKeys4 = b.colorKeys;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ r15_v21 (System.Int32)+30+v270 @ rax_v45 (UnityEngine.GradientColorKey[])]");
				if (!list.Contains(0f))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+1C]");
					_ = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+10]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+18]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+18]");
					nint num8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ rdx_v31+18]");
					if (num8 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ r15_v21 (System.Int32)+30+v270 @ rax_v45 (UnityEngine.GradientColorKey[])]");
						list.AddWithResize(0f);
						num7++;
						num5 += 20;
						num6 = num7;
						continue;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+18]");
					object obj7 = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ r15_v21 (System.Int32)+30+v270 @ rax_v45 (UnityEngine.GradientColorKey[])]");
					_ = 0;
				}
				num7++;
				num5 += 20;
				num6 = num7;
			}
		}
		if (!noAlpha)
		{
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			while (true)
			{
				GradientAlphaKey[] alphaKeys = a.alphaKeys;
				if (num10 >= alphaKeys.Length)
				{
					break;
				}
				GradientAlphaKey[] alphaKeys2 = a.alphaKeys;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r15_v12 (System.Int32)+24+v273 @ rax_v36 (UnityEngine.GradientAlphaKey[])]");
				if (!list.Contains(0f))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+1C]");
					_ = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+10]");
					object obj8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+18]");
					object obj9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+18]");
					nint num12 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ rdx_v24+18]");
					if (num12 >= 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r15_v12 (System.Int32)+24+v273 @ rax_v36 (UnityEngine.GradientAlphaKey[])]");
						list.AddWithResize(0f);
						num11++;
						num9 += 8;
						num10 = num11;
						continue;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+18]");
					object obj10 = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ r15_v12 (System.Int32)+24+v273 @ rax_v36 (UnityEngine.GradientAlphaKey[])]");
					_ = 0;
				}
				num11++;
				num9 += 8;
				num10 = num11;
			}
			int num13 = 0;
			int num14 = 0;
			int num15 = 0;
			while (true)
			{
				GradientAlphaKey[] alphaKeys3 = b.alphaKeys;
				if (num14 >= alphaKeys3.Length)
				{
					break;
				}
				GradientAlphaKey[] alphaKeys4 = b.alphaKeys;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r15_v14 (System.Int32)+24+v276 @ rax_v32 (UnityEngine.GradientAlphaKey[])]");
				if (!list.Contains(0f))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v228 @ r15_v14 (System.Int32)+24+v276 @ rax_v32 (UnityEngine.GradientAlphaKey[])]");
					list.Add(0f);
				}
				num15++;
				num13 += 8;
				num14 = num15;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+18]");
		GradientColorKey[] array = new GradientColorKey[0];
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+18]");
		GradientAlphaKey[] array2 = new GradientAlphaKey[0];
		object obj11 = array + 32;
		object obj12 = array2 + 32;
		int num16 = 0;
		object obj14 = default;
		float num24 = default;
		while (true)
		{
			int num17 = num16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v2 (System.Collections.Generic.List`1<System.Single>)+18]");
			if ((nint)num17 < (nint)0)
			{
				float time = list.get_Item(num16);
				if (a == null)
				{
					break;
				}
				Color color = a.Evaluate(time);
				if (b == null)
				{
					break;
				}
				Color color2 = b.Evaluate(time);
				float num18;
				if (0f > t)
				{
					num18 = 0f;
				}
				else
				{
					num18 = ((!(t > 1f)) ? t : 1f);
				}
				object obj13 = obj14 - obj14;
				float num19 = (float)obj13 * num18;
				float num20 = num19 + (float)obj14;
				float num21 = color2.r - color.r;
				float num22 = num21 * num18;
				float num23 = num22 + color.r;
				GradientColorKey gradientColorKey = new GradientColorKey((Color)(&num24), time);
				if (array == null)
				{
					break;
				}
				obj11 = 0;
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1812E67B0");
				if (array2 == null)
				{
					break;
				}
				num16++;
				obj12 = 0;
				obj12 += 8;
				obj11 += 20;
				num24 = num23;
				gradientColorKey = (GradientColorKey)0;
				object obj15 = 0;
				continue;
			}
			Gradient gradient = new Gradient();
			gradient.SetKeys(array, array2);
			return gradient;
		}
		return (Gradient)(object)new NullReferenceException();
	}

	static GradientTools()
	{
		//IL_001e: Expected I, but got Obj
		//IL_002e: Expected Obj, but got I
		Dictionary<Component, Coroutine> dictionary = new Dictionary<Component, Coroutine>();
		nint num = (nint)typeof(GradientTools);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v4 (Il2CppClass<GameScripts.Utilities.Extensions.GradientTools>)+98]");
		object obj = 0;
		obj = dictionary;
	}
}
