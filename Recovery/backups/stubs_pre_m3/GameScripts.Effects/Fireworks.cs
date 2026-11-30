using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GameScripts.Effects
{
	[ExecuteInEditMode]
	public class Fireworks : MonoBehaviour
	{
		[Serializable]
		public struct Vector2Random
		{
			public float xMin;

			public float xMax;

			public float yMin;

			public float yMax;
		}

		[CompilerGenerated]
		private sealed class _003CFireworksCor_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Fireworks _003C_003E4__this;

			public int count;

			private int _003CcurrentCount_003E5__2;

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
			public _003CFireworksCor_003Ed__20(int _003C_003E1__state)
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

		[SerializeField]
		private float delay;

		[SerializeField]
		private Camera camera;

		[SerializeField]
		private float distanceFromCamera;

		[SerializeField]
		private Vector2Random[] optinalRules;

		[SerializeField]
		[Tooltip("0 - inf")]
		private int count;

		[SerializeField]
		private Vector2 viewportScale;

		[SerializeField]
		private Vector2 viewportOffset;

		[SerializeField]
		private float worldRadius;

		private Coroutine fireworksCor;

		private ParticleSystem fireworksPS;

		private Vector3 initialPosition;

		[CompilerGenerated]
		private Action m_OnPlay;

		public event Action OnPlay
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		public void Initialize(Camera camera)
		{
		}

		[ContextMenu("StartFireworks")]
		public void StartFireworks()
		{
		}

		[ContextMenu("StartFireworks")]
		public void StartFireworksWorld()
		{
		}

		[ContextMenu("StopFireworks")]
		public void StopFireworks()
		{
		}

		[ContextMenu("StopFireworksNow")]
		public void StopFireworksNow()
		{
		}

		[IteratorStateMachine(typeof(_003CFireworksCor_003Ed__20))]
		private IEnumerator FireworksCor(int count)
		{
			return null;
		}

		public void PlayAtViewportPosition(Vector2Random viewportPosition)
		{
		}

		public void PlayRandom()
		{
		}
	}
}
