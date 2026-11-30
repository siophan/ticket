using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class GradientTools
	{
		[CompilerGenerated]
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

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CDoAlphaAllKeysCor_003Ed__12(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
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

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CDoAlphaAllKeysCor_003Ed__2(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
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

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CDoAlphaFor3PointGradientCor_003Ed__14(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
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

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CDoAlphaFor3PointGradientCor_003Ed__5(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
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

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CDoColorAndAlphaCor_003Ed__18(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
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

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CDoColorAndAlphaCor_003Ed__9(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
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

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CDoColorCor_003Ed__16(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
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

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CDoColorCor_003Ed__7(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private static Dictionary<Component, Coroutine> coroutines;

		public static void SetAlphaForAllKeys(this TrailRenderer trail, MonoBehaviour coroutineRunner, float alpha, float time = 0f)
		{
		}

		[IteratorStateMachine(typeof(_003CDoAlphaAllKeysCor_003Ed__2))]
		private static IEnumerator DoAlphaAllKeysCor(TrailRenderer trail, float alpha, float time)
		{
			return null;
		}

		public static void SetAlpha(this TrailRenderer trail, MonoBehaviour coroutineRunner, float alpha, float time = 0f)
		{
		}

		public static void SetAlpha(this TrailRenderer trail, float alpha)
		{
		}

		[IteratorStateMachine(typeof(_003CDoAlphaFor3PointGradientCor_003Ed__5))]
		private static IEnumerator DoAlphaFor3PointGradientCor(TrailRenderer trail, float alpha, float time)
		{
			return null;
		}

		public static void SetColor(this TrailRenderer trail, MonoBehaviour coroutineRunner, Color color, float time = 0f)
		{
		}

		[IteratorStateMachine(typeof(_003CDoColorCor_003Ed__7))]
		private static IEnumerator DoColorCor(TrailRenderer trail, Color color, float time)
		{
			return null;
		}

		public static void SetColorAndAlpha(this TrailRenderer trail, MonoBehaviour coroutineRunner, Color color, float alpha, float time = 0f)
		{
		}

		[IteratorStateMachine(typeof(_003CDoColorAndAlphaCor_003Ed__9))]
		private static IEnumerator DoColorAndAlphaCor(TrailRenderer trail, Color color, float alpha, float time)
		{
			return null;
		}

		public static void StopAllColorAlphaCoroutines(this TrailRenderer trail, MonoBehaviour coroutineRunner)
		{
		}

		public static void SetAlphaForAllKeys(this LineRenderer line, MonoBehaviour coroutineRunner, float alpha, float time = 0f)
		{
		}

		[IteratorStateMachine(typeof(_003CDoAlphaAllKeysCor_003Ed__12))]
		private static IEnumerator DoAlphaAllKeysCor(LineRenderer line, float alpha, float time)
		{
			return null;
		}

		public static void SetAlpha(this LineRenderer line, MonoBehaviour coroutineRunner, float alpha, float time = 0f)
		{
		}

		[IteratorStateMachine(typeof(_003CDoAlphaFor3PointGradientCor_003Ed__14))]
		private static IEnumerator DoAlphaFor3PointGradientCor(LineRenderer line, float alpha, float time)
		{
			return null;
		}

		public static void SetColor(this LineRenderer line, MonoBehaviour coroutineRunner, Color color, float time = 0f)
		{
		}

		[IteratorStateMachine(typeof(_003CDoColorCor_003Ed__16))]
		private static IEnumerator DoColorCor(LineRenderer line, Color color, float time)
		{
			return null;
		}

		public static void SetColorAndAlpha(this LineRenderer line, MonoBehaviour coroutineRunner, Color color, float alpha, float time = 0f)
		{
		}

		[IteratorStateMachine(typeof(_003CDoColorAndAlphaCor_003Ed__18))]
		private static IEnumerator DoColorAndAlphaCor(LineRenderer line, Color color, float alpha, float time)
		{
			return null;
		}

		public static void StopAllColorAlphaCoroutines(this LineRenderer trail, MonoBehaviour coroutineRunner)
		{
		}

		public static void Make3PointSolidColorStartEndFade(this Gradient g, Color color, float extremeAlphaPos01)
		{
		}

		public static Gradient Lerp(Gradient a, Gradient b, float t)
		{
			return null;
		}

		public static Gradient LerpNoAlpha(Gradient a, Gradient b, float t)
		{
			return null;
		}

		public static Gradient LerpNoColor(Gradient a, Gradient b, float t)
		{
			return null;
		}

		private static Gradient Lerp(Gradient a, Gradient b, float t, bool noAlpha, bool noColor)
		{
			return null;
		}
	}
}
